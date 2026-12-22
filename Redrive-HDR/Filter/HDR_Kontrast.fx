texture Frame : COLOR;
sampler ScreenTex { Texture = Frame; };
void FullScreen(uint id : SV_VertexID, out float4 pos : SV_Position, out float2 uv : TEXCOORD)
{
    uv = float2((id << 1) & 2, id & 2);
    pos = float4(uv.x * 2.0 - 1.0, 1.0 - uv.y * 2.0, 0.0, 1.0);
}
#include "Display.fxh"
#if BUFFER_COLOR_SPACE == 2 && BUFFER_COLOR_BIT_DEPTH == 16
uniform bool ManualPeak < ui_label = "Override automatic display peak"; > = false;
uniform float PeakNits < ui_type = "slider"; ui_label = "Manual peak (nits)"; ui_min = 100.0; ui_max = 10000.0; ui_step = 10.0; > = 1000.0;
float4 ExpandLight(float4 pos : SV_Position, float2 uv : TEXCOORD) : SV_Target
{
    float Peak = ManualPeak ? PeakNits : HP2_PEAK;
    float4 c = tex2D(ScreenTex, uv);
    float y = dot(c.rgb, float3(0.212639, 0.715169, 0.072192)) * 80.0;
    if (y <= HP2_WHITE || Peak <= HP2_WHITE) return c;
    // In v0.18 the brightest neutral scene pixel arrives at 2.25 times SDR white.
    float sourceMax = min(2.25 * HP2_WHITE, Peak);
    float x = saturate((y - HP2_WHITE) / (sourceMax - HP2_WHITE));
    float goal = HP2_WHITE + x * (Peak - HP2_WHITE);
    float outY = min(Peak, lerp(y,goal, x));
    float3 rgb = c.rgb * (outY / y);
    // Compress only out-of-range colour towards equal-luminance grey.
    float m = max(rgb.r,max(rgb.g,rgb.b));
    float grey = outY / 80.0;
    if (m > Peak / 80.0) rgb = lerp(grey.xxx, rgb, saturate((Peak/80.0-grey)/max(m-grey,0.00001)));
    return float4(rgb,c.a);
}
technique HDR_Kontrast < ui_label = "Redrive highlights (scRGB)"; >
{
    pass { VertexShader = FullScreen; PixelShader = ExpandLight; }
}
#else
#error 16-bit scRGB required. Check Windows HDR and game HDR.
#endif
