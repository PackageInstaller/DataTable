namespace YIUIFramework
{
	[RequireComponent(typeof(Camera))]
	public class YIUICameraMotionBlur : MonoBehaviour
	{
		[Range(0f, 0.9f)]
		public float blurAmount = 0.5f;

		private RenderTexture historyTexture;

		private Material material;

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(2714))
			{
				WrappersManagerImpl.GetPatch(2714).__Gen_Wrap_11(this);
				return;
			}
			material = new Material(Shader.Find("YIUIShader/YIUICameraMotionBlur"));
			material.hideFlags = HideFlags.DontSave;
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(2715))
			{
				WrappersManagerImpl.GetPatch(2715).__Gen_Wrap_11(this);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(historyTexture);
			}
		}

		private void OnRenderImage(RenderTexture src, RenderTexture dest)
		{
			if (WrappersManagerImpl.IsPatched(2716))
			{
				WrappersManagerImpl.GetPatch(2716).__Gen_Wrap_0(this, src, dest);
			}
			else if (material != null)
			{
				if (historyTexture == null || historyTexture.width != src.width || historyTexture.height != src.height)
				{
					UnityEngine.Object.DestroyImmediate(historyTexture);
					historyTexture = new RenderTexture(src.width, src.height, 0);
					historyTexture.hideFlags = HideFlags.HideAndDontSave;
					Graphics.Blit(src, historyTexture);
				}
				material.SetFloat("_BlurAmount", 1f - blurAmount);
				Graphics.Blit(src, historyTexture, material);
				Graphics.Blit(historyTexture, dest);
			}
			else
			{
				Graphics.Blit(src, dest);
			}
		}
	}
}
