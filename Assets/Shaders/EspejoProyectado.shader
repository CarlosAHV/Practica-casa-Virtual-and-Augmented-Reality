Shader "Casa/EspejoProyectado" {
 Properties { _MainTex ("Reflejo", 2D) = "black" {} }
 SubShader { Tags { "RenderType"="Opaque" } Pass { Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex; float4x4 _ReflectionVP;
 struct v2f { float4 pos:SV_POSITION; float4 uv:TEXCOORD0; };
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=mul(_ReflectionVP,mul(unity_ObjectToWorld,v.vertex));return o;}
 fixed4 frag(v2f i):SV_Target {float2 uv=i.uv.xy/i.uv.w*.5+.5;uv.y=1.0-uv.y;return tex2D(_MainTex,saturate(uv));}
 ENDCG
 } } }
