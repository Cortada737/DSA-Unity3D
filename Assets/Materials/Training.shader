Shader "DSA/Training" {
 Properties {
  _Color ("Color", Color) = (1,1,1,1)
  _Lit ("Ombrejat", Range(0,1)) = 1
  _Grid ("Paviment", Float) = 0
 }
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Data { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; };
   fixed4 _Color;
   float _Lit, _Grid;
   Data vert(appdata_base input) {
    Data o;
    o.pos = UnityObjectToClipPos(input.vertex);
    o.world = mul(unity_ObjectToWorld, input.vertex).xyz;
    o.normal = UnityObjectToWorldNormal(input.normal);
    return o;
   }
   fixed4 frag(Data i) : SV_Target {
    float3 n = normalize(i.normal);
    float diffuse = saturate(dot(n,normalize(float3(-.5,1,-.38))));
    float shade = .64 + .36 * diffuse + .07*n.y;
    float2 tile = abs(frac(i.world.xz * .5 + .5)-.5);
    float2 aa = max(fwidth(i.world.xz),.001);
    float2 seam = 1-smoothstep(float2(0,0), aa*.7+.008, tile);
    float3 base = _Color.rgb * lerp(1, shade, _Lit) * (1-.18*_Grid*max(seam.x,seam.y));
    return float4(lerp(base, float3(.66,.8,.89), saturate((distance(i.world,_WorldSpaceCameraPos)-13)*.014)),1);
   }
   ENDCG
  }
 }
}
