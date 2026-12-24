namespace UnityEngine.Rendering.Universal
{
	[Obsolete("This is obsolete, UnityEngine.Rendering.ShaderVariantLogLevel instead.", false)]
	public enum ShaderVariantLogLevel
	{
		Disabled,
		[InspectorName("Only URP Shaders")]
		OnlyUniversalRPShaders,
		[InspectorName("All Shaders")]
		AllShaders
	}
}
