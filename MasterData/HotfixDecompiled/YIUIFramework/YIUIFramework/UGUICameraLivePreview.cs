namespace YIUIFramework
{
	[RequireComponent(typeof(RawImage))]
	public class UGUICameraLivePreview : MonoBehaviour
	{
		[Header("由Manager自动赋值，无需手动配置")]
		public Camera targetCamera;

		public RawImage previewRawImage;

		public bool disableCameraScreenRender = true;

		private RenderTexture _tempRenderTexture;

		private bool _isInited;

		public void InitFromManager(Camera camera, RawImage rawImage, bool disableScreenRender)
		{
			if (WrappersManagerImpl.IsPatched(2201))
			{
				WrappersManagerImpl.GetPatch(2201).__Gen_Wrap_395(this, camera, rawImage, disableScreenRender);
				return;
			}
			targetCamera = camera;
			previewRawImage = rawImage;
			disableCameraScreenRender = disableScreenRender;
			InitTargetCamera();
			InitTemporaryRenderTexture();
			_isInited = true;
			UnityEngine.Debug.Log($"UGUICameraLivePreview：初始化成功 | RawImage尺寸={GetRawImageSize()}");
		}

		private void InitTargetCamera()
		{
			if (WrappersManagerImpl.IsPatched(2202))
			{
				WrappersManagerImpl.GetPatch(2202).__Gen_Wrap_11(this);
				return;
			}
			if (disableCameraScreenRender)
			{
				targetCamera.targetDisplay = 1;
			}
			targetCamera.enabled = true;
		}

		private Vector2Int GetRawImageSize()
		{
			if (WrappersManagerImpl.IsPatched(2204))
			{
				return WrappersManagerImpl.GetPatch(2204).__Gen_Wrap_394(this);
			}
			Vector2 size = previewRawImage.rectTransform.rect.size;
			int a = Mathf.ClosestPowerOfTwo(Mathf.RoundToInt(size.x));
			int a2 = Mathf.ClosestPowerOfTwo(Mathf.RoundToInt(size.y));
			a = Mathf.Max(a, 64);
			a2 = Mathf.Max(a2, 64);
			return new Vector2Int(a, a2);
		}

		[Patch]
		private void InitTemporaryRenderTexture()
		{
			if (WrappersManagerImpl.IsPatched(2203))
			{
				WrappersManagerImpl.GetPatch(2203).__Gen_Wrap_11(this);
				return;
			}
			if (_tempRenderTexture != null)
			{
				if (targetCamera != null && targetCamera.targetTexture == _tempRenderTexture)
				{
					targetCamera.targetTexture = null;
				}
				RenderTexture.ReleaseTemporary(_tempRenderTexture);
				_tempRenderTexture = null;
			}
			Vector2Int rawImageSize = GetRawImageSize();
			RenderTextureDescriptor desc = new RenderTextureDescriptor(rawImageSize.x, rawImageSize.y, RenderTextureFormat.ARGB32, 24);
			desc.useMipMap = false;
			desc.autoGenerateMips = false;
			desc.sRGB = true;
			_tempRenderTexture = RenderTexture.GetTemporary(desc);
			_tempRenderTexture.name = $"TempRT_Preview_{rawImageSize.x}x{rawImageSize.y}_{gameObject.name}";
			targetCamera.targetTexture = _tempRenderTexture;
			previewRawImage.texture = _tempRenderTexture;
		}

		public void RefreshRenderTexture()
		{
			if (WrappersManagerImpl.IsPatched(2212))
			{
				WrappersManagerImpl.GetPatch(2212).__Gen_Wrap_11(this);
			}
			else if (_isInited)
			{
				InitTemporaryRenderTexture();
			}
		}

		public void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(2206))
			{
				WrappersManagerImpl.GetPatch(2206).__Gen_Wrap_11(this);
				return;
			}
			if (targetCamera != null)
			{
				targetCamera.targetTexture = null;
				if (disableCameraScreenRender)
				{
					targetCamera.targetDisplay = 0;
				}
			}
			if (_tempRenderTexture != null)
			{
				RenderTexture.ReleaseTemporary(_tempRenderTexture);
				_tempRenderTexture = null;
			}
			if (previewRawImage != null)
			{
				previewRawImage.texture = null;
			}
			_isInited = false;
			UnityEngine.Debug.Log("UGUICameraLivePreview：清理资源成功 | " + gameObject.name);
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2213))
			{
				WrappersManagerImpl.GetPatch(2213).__Gen_Wrap_11(this);
			}
			else
			{
				Cleanup();
			}
		}
	}
}
