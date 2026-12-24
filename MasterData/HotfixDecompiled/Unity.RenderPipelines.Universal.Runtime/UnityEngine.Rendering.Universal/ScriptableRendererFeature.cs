namespace UnityEngine.Rendering.Universal
{
	[ExcludeFromPreset]
	public abstract class ScriptableRendererFeature : ScriptableObject, IDisposable
	{
		[SerializeField]
		[HideInInspector]
		public bool m_Active = true;

		public bool isActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1701))
				{
					return WrappersManagerImpl.GetPatch(1701).__Gen_Wrap_0(this);
				}
				return m_Active;
			}
		}

		public abstract void Create();

		public virtual void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1733))
			{
				WrappersManagerImpl.GetPatch(1733).__Gen_Wrap_539(this, renderer, ref cameraData);
			}
		}

		public abstract void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData);

		public virtual void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1702))
			{
				WrappersManagerImpl.GetPatch(1702).__Gen_Wrap_516(this, renderer, ref renderingData);
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2238))
			{
				WrappersManagerImpl.GetPatch(2238).__Gen_Wrap_1(this);
			}
			else
			{
				Create();
			}
		}

		private void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(2239))
			{
				WrappersManagerImpl.GetPatch(2239).__Gen_Wrap_1(this);
			}
			else
			{
				Create();
			}
		}

		internal virtual bool SupportsNativeRenderPass()
		{
			if (WrappersManagerImpl.IsPatched(1735))
			{
				return WrappersManagerImpl.GetPatch(1735).__Gen_Wrap_0(this);
			}
			return false;
		}

		internal virtual bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out RenderingLayerUtils.Event atEvent, out RenderingLayerUtils.MaskSize maskSize)
		{
			if (WrappersManagerImpl.IsPatched(2191))
			{
				return WrappersManagerImpl.GetPatch(2191).__Gen_Wrap_35(this, isDeferred, needsGBufferAccurateNormals, out atEvent, out maskSize);
			}
			atEvent = RenderingLayerUtils.Event.DepthNormalPrePass;
			maskSize = RenderingLayerUtils.MaskSize.Bits8;
			return false;
		}

		public void SetActive(bool active)
		{
			if (WrappersManagerImpl.IsPatched(2240))
			{
				WrappersManagerImpl.GetPatch(2240).__Gen_Wrap_30(this, active);
			}
			else
			{
				m_Active = active;
			}
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(796))
			{
				WrappersManagerImpl.GetPatch(796).__Gen_Wrap_1(this);
				return;
			}
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		[IDTag(0)]
		protected virtual void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(797))
			{
				WrappersManagerImpl.GetPatch(797).__Gen_Wrap_30(this, disposing);
			}
		}
	}
}
