
Shader "Custom/DroneSimulationGroundGrid"
{
    Properties
    {
        _BaseColor ("Ground Color", Color) = (0.392, 0.455, 0.545, 1)
        _GridColor ("Grid Color", Color) = (0.65, 0.76, 0.84, 1)
        _MajorGridColor ("Major Grid Color", Color) = (0.45, 0.65, 0.75, 1)

        _CellSize ("Grid Cell Size", Float) = 1.0
        _LineWidth ("Grid Line Width", Range(0.005, 0.1)) = 0.015
        _MajorInterval ("Major Grid Interval", Float) = 5.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "GroundGrid"

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _GridColor;
                float4 _MajorGridColor;
                float _CellSize;
                float _LineWidth;
                float _MajorInterval;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(input.positionOS.xyz);

                output.positionHCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;

                return output;
            }

            float GridLine(float2 coordinates, float width)
            {
                float2 derivative = fwidth(coordinates);

                float2 distanceToLine =
                    abs(frac(coordinates - 0.5) - 0.5);

                float2 lineMask = 1.0 -
                    smoothstep(
                        width,
                        width + derivative,
                        distanceToLine
                    );

                return max(lineMask.x, lineMask.y);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 worldCoordinates = input.positionWS.xz;

                float2 gridCoordinates =
                    worldCoordinates / max(_CellSize, 0.001);

                float minorGrid = GridLine(
                    gridCoordinates,
                    _LineWidth
                );

                float2 majorCoordinates =
                    gridCoordinates / max(_MajorInterval, 1.0);

                float majorGrid = GridLine(
                    majorCoordinates,
                    _LineWidth * 1.5
                );

                float3 groundColor = _BaseColor.rgb;

                groundColor = lerp(
                    groundColor,
                    _GridColor.rgb,
                    minorGrid * 0.65
                );

                groundColor = lerp(
                    groundColor,
                    _MajorGridColor.rgb,
                    majorGrid * 0.8
                );

                return half4(groundColor, 1.0);
            }

            ENDHLSL
        }
    }

    FallBack Off
}
