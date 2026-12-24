namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	internal class PixelPerfectCameraInternal : ISerializationCallbackReceiver
	{
		[NonSerialized]
		private IPixelPerfectCamera m_Component;

		private PixelPerfectCamera m_SerializableComponent;

		internal float originalOrthoSize;

		internal bool hasPostProcessLayer;

		internal bool cropFrameXAndY;

		internal bool cropFrameXOrY;

		internal bool useStretchFill;

		internal int zoom = 1;

		internal bool useOffscreenRT;

		internal int offscreenRTWidth;

		internal int offscreenRTHeight;

		internal Rect pixelRect = Rect.zero;

		internal float orthoSize = 1f;

		internal float unitsPerPixel;

		internal int cinemachineVCamZoom = 1;

		internal bool requiresUpscaling;

		internal PixelPerfectCameraInternal(IPixelPerfectCamera component)
		{
			m_Component = component;
		}

		public void OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(736))
			{
				WrappersManagerImpl.GetPatch(736).__Gen_Wrap_1(this);
			}
			else
			{
				m_SerializableComponent = m_Component as PixelPerfectCamera;
			}
		}

		public void OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(737))
			{
				WrappersManagerImpl.GetPatch(737).__Gen_Wrap_1(this);
			}
			else if (m_SerializableComponent != null)
			{
				m_Component = m_SerializableComponent;
			}
		}

		internal void CalculateCameraProperties(int screenWidth, int screenHeight)
		{
			if (WrappersManagerImpl.IsPatched(210))
			{
				WrappersManagerImpl.GetPatch(210).__Gen_Wrap_63(this, screenWidth, screenHeight);
				return;
			}
			int assetsPPU = m_Component.assetsPPU;
			int refResolutionX = m_Component.refResolutionX;
			int refResolutionY = m_Component.refResolutionY;
			bool upscaleRT = m_Component.upscaleRT;
			bool pixelSnapping = m_Component.pixelSnapping;
			bool cropFrameX = m_Component.cropFrameX;
			bool cropFrameY = m_Component.cropFrameY;
			bool stretchFill = m_Component.stretchFill;
			cropFrameXAndY = cropFrameY & cropFrameX;
			cropFrameXOrY = cropFrameY | cropFrameX;
			useStretchFill = cropFrameXAndY & stretchFill;
			requiresUpscaling = useStretchFill;
			int val = screenHeight / refResolutionY;
			int val2 = screenWidth / refResolutionX;
			zoom = Math.Max(1, Math.Min(val, val2));
			useOffscreenRT = false;
			offscreenRTWidth = 0;
			offscreenRTHeight = 0;
			if (cropFrameXOrY)
			{
				useOffscreenRT = true;
				if (!upscaleRT)
				{
					if (cropFrameXAndY)
					{
						offscreenRTWidth = zoom * refResolutionX;
						offscreenRTHeight = zoom * refResolutionY;
					}
					else if (cropFrameY)
					{
						offscreenRTWidth = screenWidth;
						offscreenRTHeight = zoom * refResolutionY;
					}
					else
					{
						offscreenRTWidth = zoom * refResolutionX;
						offscreenRTHeight = screenHeight;
					}
				}
				else if (cropFrameXAndY)
				{
					offscreenRTWidth = refResolutionX;
					offscreenRTHeight = refResolutionY;
				}
				else if (cropFrameY)
				{
					offscreenRTWidth = screenWidth / zoom / 2 * 2;
					offscreenRTHeight = refResolutionY;
				}
				else
				{
					offscreenRTWidth = refResolutionX;
					offscreenRTHeight = screenHeight / zoom / 2 * 2;
				}
			}
			else if (upscaleRT && zoom > 1)
			{
				useOffscreenRT = true;
				offscreenRTWidth = screenWidth / zoom / 2 * 2;
				offscreenRTHeight = screenHeight / zoom / 2 * 2;
			}
			if (useOffscreenRT)
			{
				pixelRect = new Rect(0f, 0f, offscreenRTWidth, offscreenRTHeight);
			}
			else
			{
				pixelRect = Rect.zero;
			}
			if (cropFrameY)
			{
				orthoSize = (float)refResolutionY * 0.5f / (float)assetsPPU;
			}
			else if (cropFrameX)
			{
				float num = ((pixelRect == Rect.zero) ? ((float)screenWidth / (float)screenHeight) : (pixelRect.width / pixelRect.height));
				orthoSize = (float)refResolutionX / num * 0.5f / (float)assetsPPU;
			}
			else if (upscaleRT && zoom > 1)
			{
				orthoSize = (float)offscreenRTHeight * 0.5f / (float)assetsPPU;
			}
			else
			{
				float num2 = ((pixelRect == Rect.zero) ? ((float)screenHeight) : pixelRect.height);
				orthoSize = num2 * 0.5f / (float)(zoom * assetsPPU);
			}
			if (upscaleRT || (!upscaleRT & pixelSnapping))
			{
				unitsPerPixel = 1f / (float)assetsPPU;
			}
			else
			{
				unitsPerPixel = 1f / (float)(zoom * assetsPPU);
			}
		}

		internal Rect CalculateFinalBlitPixelRect(int screenWidth, int screenHeight)
		{
			if (WrappersManagerImpl.IsPatched(211))
			{
				return WrappersManagerImpl.GetPatch(211).__Gen_Wrap_64(this, screenWidth, screenHeight);
			}
			Rect result = default;
			if (useStretchFill)
			{
				float num = (float)screenWidth / (float)screenHeight;
				float num2 = (float)m_Component.refResolutionX / (float)m_Component.refResolutionY;
				if (num > num2)
				{
					result.height = screenHeight;
					result.width = (float)screenHeight * num2;
					result.x = (screenWidth - (int)result.width) / 2;
					result.y = 0f;
				}
				else
				{
					result.width = screenWidth;
					result.height = (float)screenWidth / num2;
					result.y = (screenHeight - (int)result.height) / 2;
					result.x = 0f;
				}
				if (screenWidth % m_Component.refResolutionX == 0)
				{
					requiresUpscaling = num2 < num;
				}
				else if (screenHeight % m_Component.refResolutionY == 0)
				{
					requiresUpscaling = num2 > num;
				}
			}
			else
			{
				if (m_Component.upscaleRT)
				{
					result.height = zoom * offscreenRTHeight;
					result.width = zoom * offscreenRTWidth;
				}
				else
				{
					result.height = offscreenRTHeight;
					result.width = offscreenRTWidth;
				}
				result.x = (screenWidth - (int)result.width) / 2;
				result.y = (screenHeight - (int)result.height) / 2;
			}
			return result;
		}

		internal float CorrectCinemachineOrthoSize(float targetOrthoSize)
		{
			if (WrappersManagerImpl.IsPatched(203))
			{
				return WrappersManagerImpl.GetPatch(203).__Gen_Wrap_60(this, targetOrthoSize);
			}
			float result;
			if (m_Component.upscaleRT)
			{
				cinemachineVCamZoom = Math.Max(1, Mathf.RoundToInt(orthoSize / targetOrthoSize));
				result = orthoSize / (float)cinemachineVCamZoom;
			}
			else
			{
				cinemachineVCamZoom = Math.Max(1, Mathf.RoundToInt((float)zoom * orthoSize / targetOrthoSize));
				result = (float)zoom * orthoSize / (float)cinemachineVCamZoom;
			}
			if (!m_Component.upscaleRT && !m_Component.pixelSnapping)
			{
				unitsPerPixel = 1f / (float)(cinemachineVCamZoom * m_Component.assetsPPU);
			}
			return result;
		}
	}
}
