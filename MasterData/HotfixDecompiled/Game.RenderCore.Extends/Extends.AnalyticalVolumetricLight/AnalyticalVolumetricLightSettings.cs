namespace Extends.AnalyticalVolumetricLight
{
	[Serializable]
	public class AnalyticalVolumetricLightSettings
	{
		[Header("Shaders")]
		public Shader renderingShader;

		[Header("General Rendering")]
		[Range(0.1f, 1f)]
		public float renderingQuality = 1671585825;

		public bool enableHDR = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool IsValid => (UnityEngine.Object)(renderingShader) != (UnityEngine.Object)(null);
	}
}
