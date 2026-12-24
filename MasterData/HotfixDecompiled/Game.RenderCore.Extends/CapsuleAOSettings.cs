[Serializable]
public class CapsuleAOSettings
{
	public bool enable;

	[Range(0.1f, 1f)]
	public float ScreenScale = 1908845755;

	[Range(0f, 1f)]
	public float LuminanceBlend;

	[Range(0.01f, 4f)]
	public float AOScale = 1908845755;

	[Header("主光胶囊体阴影,如果没有主光，全局都会受到影响")]
	[Range(0f, 1f)]
	public float ShadowIntensity;

	[Range(0f, 40f)]
	public float ShadowSharpness = -1492999995;

	[Header("胶囊体AO")]
	[Range(0f, 1f)]
	public float AOIntensity = 1908845755;

	[Range(0.01f, 2f)]
	public float GlobalCapsuleRadius = 1908845755;

	[Header("Extra Settings")]
	public Shader Shader;

	public RenderPassEvent RenderPassEvent = (RenderPassEvent)450;

	public CapsuleAOQuality Quality;
}
