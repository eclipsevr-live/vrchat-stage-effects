Shader "Eclipse/StageDissolve"
{
    Properties {
        _MainTex ("Texture", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Edge ("Edge color", Color) = (1,0.6,0.25,1)
        _Cut ("Dissolve", Range(0,1)) = 0
    }
    SubShader {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Pass {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Tint, _Edge;
            float _Cut;
            struct Input { float4 vertex:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 clipPosition:SV_POSITION; float2 uv:TEXCOORD0; float3 local:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            Varyings Vert(Input v) {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Varyings, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.clipPosition = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.local = v.vertex.xyz;
                return o;
            }
            fixed4 Frag(Varyings i):SV_Target {
                fixed4 color = tex2D(_MainTex, i.uv) * _Tint;
                clip(color.a - 0.5);
                clip(0.9999 - _Cut);
                float3 cell = floor(i.local * 55);
                float noise = frac(sin(dot(cell, float3(31.41, 79.17, 19.23))) * 27463.13);
                clip(noise - _Cut);
                float edge = (1 - smoothstep(0, 0.07, noise - _Cut)) * step(0.001, _Cut);
                return fixed4(lerp(color.rgb, _Edge.rgb, edge), 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
