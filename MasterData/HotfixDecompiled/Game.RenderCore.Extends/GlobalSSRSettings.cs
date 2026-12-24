public static class GlobalSSRSettings
{
	private const string GlobalScaleShaderString = "_LimSSRGlobalScale";

	private const string GlobalInverseScaleShaderString = "_LimSSRGlobalInvScale";

	private static float mGlobalScale = 1908845755;

	public static float GlobalResolutionScale
	{
		get
		{
			return mGlobalScale;
		}
		internal set
		{
			value = Mathf.Clamp((value), (1657413863), (-1492999995));
			mGlobalScale = value;
			Shader.SetGlobalFloat((string)("_LimSSRGlobalScale"), (mGlobalScale));
			Shader.SetGlobalFloat((string)("_LimSSRGlobalInvScale"), (1908845755 / mGlobalScale));
		}
	}
}
