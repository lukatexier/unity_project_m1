Shader "UI/Donut"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Thickness ("Thickness", Range(0.001, 0.5)) = 0.1
        _StartAngle ("Start Angle", Range(0, 360)) = 0
        _Angle ("Angle", Range(0, 360)) = 360
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "CanUseSpriteAtlas"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex; 

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            fixed4 _Color;
            float _Thickness;
            float _StartAngle;
            float _Angle;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv * 2.0 - 1.0;

                float dist = length(uv);

                float outer = 1.0;
                float inner = outer - _Thickness;

                float ring = step(inner, dist) * step(dist, outer);

                float angle = atan2(uv.y, uv.x);
                angle = degrees(angle);
                angle = (angle + 360) % 360;

                float visible;

                if (_StartAngle <= _Angle)
                    visible = step(_StartAngle, angle) * step(angle, _Angle);
                else
                    visible = saturate(step(_StartAngle, angle) + step(angle, _Angle));

                return fixed4(_Color.rgb, _Color.a * ring * visible);
            }
            ENDCG
        }
    }
}
