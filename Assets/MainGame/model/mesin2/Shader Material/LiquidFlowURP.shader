Shader "Custom/LiquidFlowURP"
{
    Properties
    {
        _PipeColor ("Pipe Color (Silver)", Color) = (0.75, 0.75, 0.75, 1.0)
        _LiquidColor ("Liquid Color (White)", Color) = (1.0, 1.0, 1.0, 1.0)
        _Fill ("Fill Amount", Range(0.0, 1.0)) = 0.0
        _FlowSpeed ("Flow Speed", Float) = 2.0
        _WaveAmplitude ("Wave Amplitude", Range(0, 0.05)) = 0.02
        _WaveFrequency ("Wave Frequency", Float) = 8.0
        _Smoothness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.8
        _EdgeSoftness ("Edge Softness", Range(0.001, 0.1)) = 0.02
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType"="Opaque" 
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Geometry"
        }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags {"LightMode" = "UniversalForward"}

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            // Unity 6 URP keywords
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DYNAMICLIGHTMAP_ON
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float4 tangentOS    : TANGENT;
                float2 uv           : TEXCOORD0;
                float2 staticLightmapUV : TEXCOORD1;
                float2 dynamicLightmapUV : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionHCS  : SV_POSITION;
                float3 normalWS     : TEXCOORD0;
                float2 uv           : TEXCOORD1;
                float3 positionWS   : TEXCOORD2;
                float4 shadowCoord  : TEXCOORD3;
                DECLARE_LIGHTMAP_OR_SH(staticLightmapUV, vertexSH, 4);
                #ifdef DYNAMICLIGHTMAP_ON
                float2 dynamicLightmapUV : TEXCOORD5;
                #endif
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _PipeColor;
                float4 _LiquidColor;
                float _Fill;
                float _FlowSpeed;
                float _WaveAmplitude;
                float _WaveFrequency;
                float _Metallic;
                float _Smoothness;
                float _EdgeSoftness;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                
                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionHCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                
                VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);
                output.normalWS = normalInputs.normalWS;
                
                output.uv = input.uv;
                output.shadowCoord = GetShadowCoord(positionInputs);
                
                OUTPUT_LIGHTMAP_UV(input.staticLightmapUV, unity_LightmapST, output.staticLightmapUV);
                OUTPUT_SH(output.normalWS.xyz, output.vertexSH);
                
                #ifdef DYNAMICLIGHTMAP_ON
                output.dynamicLightmapUV = input.dynamicLightmapUV.xy * unity_DynamicLightmapST.xy + unity_DynamicLightmapST.zw;
                #endif
                
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Early exit if no fill
                if (_Fill <= 0.0)
                {
                    // Just show silver pipe color
                    SurfaceData surfaceData = (SurfaceData)0;
                    surfaceData.albedo = _PipeColor.rgb;
                    surfaceData.metallic = _Metallic;
                    surfaceData.specular = half3(0.0, 0.0, 0.0);
                    surfaceData.smoothness = _Smoothness;
                    surfaceData.normalTS = half3(0.0, 0.0, 1.0);
                    surfaceData.occlusion = 1.0;
                    surfaceData.emission = half3(0, 0, 0);
                    surfaceData.alpha = 1.0;

                    InputData inputData = (InputData)0;
                    inputData.positionWS = input.positionWS;
                    inputData.normalWS = normalize(input.normalWS);
                    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                    inputData.shadowCoord = input.shadowCoord;
                    
                    inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.vertexSH, inputData.normalWS);
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionHCS);
                    inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);
                    
                    return UniversalFragmentPBR(inputData, surfaceData);
                }
                
                // Create flowing milk animation
                float time = _Time.y * _FlowSpeed;
                
                // Horizontal flow effect (milk moving through pipe)
                float flowOffset = frac(input.uv.x * 2.0 + time);
                
                // Wave effect for realistic liquid surface
                float wave = sin((input.uv.x * _WaveFrequency + time * 3.0)) * _WaveAmplitude;
                
                // Calculate fill level with wave
                float fillLevel = _Fill + wave;
                
                // Create smooth transition between pipe and liquid
                float liquidMask = smoothstep(fillLevel - _EdgeSoftness, fillLevel + _EdgeSoftness, input.uv.y);
                liquidMask = 1.0 - liquidMask;
                
                // Add flowing effect only to the liquid part
                float flowMask = liquidMask;
                
                // Create flowing liquid pattern
                float flowPattern = sin(flowOffset * 6.28318) * 0.5 + 0.5;
                flowPattern = pow(flowPattern, 2.0); // Make flow more prominent
                
                // Mix between pipe and liquid colors
                float3 baseColor = lerp(_PipeColor.rgb, _LiquidColor.rgb, liquidMask);
                
                // Add subtle flow highlight to white liquid
                float3 finalColor = baseColor;
                if (liquidMask > 0.1)
                {
                    // Add flowing highlight to the white liquid
                    float3 flowHighlight = _LiquidColor.rgb * 1.2; // Slightly brighter white
                    finalColor = lerp(baseColor, flowHighlight, flowPattern * liquidMask * 0.3);
                }

                // Setup surface data for PBR lighting
                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo = finalColor;
                surfaceData.metallic = lerp(_Metallic, _Metallic * 0.5, liquidMask); // Less metallic for liquid
                surfaceData.specular = half3(0.0, 0.0, 0.0);
                surfaceData.smoothness = lerp(_Smoothness, _Smoothness * 1.2, liquidMask); // Smoother liquid
                surfaceData.normalTS = half3(0.0, 0.0, 1.0);
                surfaceData.occlusion = 1.0;
                surfaceData.emission = half3(0, 0, 0);
                surfaceData.alpha = 1.0;

                // Setup input data for lighting
                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalWS = normalize(input.normalWS);
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = input.shadowCoord;
                
                // Handle Unity 6 lightmaps and SH lighting
                inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.vertexSH, inputData.normalWS);
                #ifdef DYNAMICLIGHTMAP_ON
                inputData.bakedGI += SAMPLE_GI(input.dynamicLightmapUV, inputData.normalWS);
                #endif
                
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionHCS);
                inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);
                
                // Calculate final color using Unity 6 URP's PBR lighting
                half4 color = UniversalFragmentPBR(inputData, surfaceData);
                return color;
            }
            ENDHLSL
        }
        
        // Shadow Caster Pass
        Pass
        {
            Name "ShadowCaster"
            Tags{"LightMode" = "ShadowCaster"}

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment

            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }
        
        // Depth Only Pass
        Pass
        {
            Name "DepthOnly"
            Tags{"LightMode" = "DepthOnly"}

            ZWrite On
            ColorMask R
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment

            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }

        // Depth Normals Pass
        Pass
        {
            Name "DepthNormals"
            Tags{"LightMode" = "DepthNormals"}

            ZWrite On
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment

            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}