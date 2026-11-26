using UnityEngine;

namespace GPUSkinInstancing;

public static class ShaderConstants
{
	public static int _GPUSkinAnimClipParams = Shader.PropertyToID("_GPUSkinAnimClipParams");

	public static int _GPUSkinAnimPlayInfo = Shader.PropertyToID("_GPUSkinAnimPlayInfo");

	public static int _GPUSkinAnimTransition = Shader.PropertyToID("_GPUSkinAnimTransition");

	public static readonly int _GPUSkinAnimTexture = Shader.PropertyToID("_GPUSkinAnimTexture");
}
