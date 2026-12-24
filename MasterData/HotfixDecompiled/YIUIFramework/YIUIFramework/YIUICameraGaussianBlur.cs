namespace YIUIFramework
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	public class YIUICameraGaussianBlur : MonoBehaviour
	{
		[Range(0f, 4f)]
		public int iterations = 3;

		[Range(0.2f, 3f)]
		public float blurSpread = 0.6f;

		[Range(1f, 8f)]
		public int downSample = 2;

		private Material material;

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(2712))
			{
				WrappersManagerImpl.GetPatch(2712).__Gen_Wrap_11(this);
				return;
			}
			material = new Material(Shader.Find("YIUIShader/YIUICameraGaussianBlur"));
			material.hideFlags = HideFlags.DontSave;
		}

		private void OnRenderImage(RenderTexture src, RenderTexture dest)
		{
			if (WrappersManagerImpl.IsPatched(2713))
			{
				WrappersManagerImpl.GetPatch(2713).__Gen_Wrap_0(this, src, dest);
			}
			else if (material != null)
			{
				int width = src.width / downSample;
				int height = src.height / downSample;
				RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 0);
				renderTexture.filterMode = FilterMode.Bilinear;
				Graphics.Blit(src, renderTexture);
				for (int i = 0; i < iterations; i++)
				{
					material.SetFloat("_BlurSize", 1f + (float)i * blurSpread);
					RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0);
					Graphics.Blit(renderTexture, temporary, material, 0);
					RenderTexture.ReleaseTemporary(renderTexture);
					renderTexture = temporary;
					temporary = RenderTexture.GetTemporary(width, height, 0);
					Graphics.Blit(renderTexture, temporary, material, 1);
					RenderTexture.ReleaseTemporary(renderTexture);
					renderTexture = temporary;
				}
				Graphics.Blit(renderTexture, dest);
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			else
			{
				Graphics.Blit(src, dest);
			}
		}
	}
}
