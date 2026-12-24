namespace VGame.Mono.VFX
{
	[ExecuteAlways]
	public class GlobalLUT : MonoBehaviour
	{
		private int global_LUT_ID;

		public Texture2D LUT;

		private void OnEnable()
		{
			Shader.EnableKeyword((string)("USE_LUT"));
			global_LUT_ID = Shader.PropertyToID((string)("global_LUT"));
		}

		private void Update()
		{
			Shader.SetGlobalTexture((global_LUT_ID), (Texture)(LUT));
		}

		private void OnDisable()
		{
			Shader.DisableKeyword((string)("USE_LUT"));
		}
	}
}
