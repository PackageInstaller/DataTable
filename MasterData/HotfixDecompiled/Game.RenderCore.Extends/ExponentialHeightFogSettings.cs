[Serializable]
public class ExponentialHeightFogSettings
{
	public bool enable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

	public RenderPassEvent renderPassEvent = (RenderPassEvent)450;

	public Shader exponentialHeightFogShader;
}
