[Serializable]
public class LightShaftSettings
{
	public bool enable;

	public SampleQuality sampleQuality = (SampleQuality)2;

	public Texture2D dither;

	public RenderPassEvent _event = (RenderPassEvent)500;

	public Shader lightShaftShader;
}
