namespace UnityEngine.Rendering.Universal
{
	public abstract class ScriptableRendererData : ScriptableObject
	{
		[Serializable]
		[ReloadGroup]
		public sealed class DebugShaderResources
		{
			[Reload("Shaders/Debug/DebugReplacement.shader", ReloadAttribute.Package.Root)]
			public Shader debugReplacementPS;

			[Reload("Shaders/Debug/HDRDebugView.shader", ReloadAttribute.Package.Root)]
			public Shader hdrDebugViewPS;
		}

		public DebugShaderResources debugShaders;

		[SerializeField]
		internal List<ScriptableRendererFeature> m_RendererFeatures = new List<ScriptableRendererFeature>(10);

		[SerializeField]
		internal List<long> m_RendererFeatureMap = new List<long>(10);

		[SerializeField]
		private bool m_UseNativeRenderPass;

		internal bool isInvalidated { get; set; }

		public List<ScriptableRendererFeature> rendererFeatures
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2190))
				{
					return WrappersManagerImpl.GetPatch(2190).__Gen_Wrap_314(this);
				}
				return m_RendererFeatures;
			}
		}

		public bool useNativeRenderPass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2236))
				{
					return WrappersManagerImpl.GetPatch(2236).__Gen_Wrap_0(this);
				}
				return m_UseNativeRenderPass;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2237))
				{
					WrappersManagerImpl.GetPatch(2237).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_UseNativeRenderPass = value;
			}
		}

		protected abstract ScriptableRenderer Create();

		public new void SetDirty()
		{
			if (WrappersManagerImpl.IsPatched(852))
			{
				WrappersManagerImpl.GetPatch(852).__Gen_Wrap_1(this);
			}
			else
			{
				isInvalidated = true;
			}
		}

		internal ScriptableRenderer InternalCreateRenderer()
		{
			if (WrappersManagerImpl.IsPatched(799))
			{
				return WrappersManagerImpl.GetPatch(799).__Gen_Wrap_316(this);
			}
			isInvalidated = false;
			return Create();
		}

		protected virtual void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(2235))
			{
				WrappersManagerImpl.GetPatch(2235).__Gen_Wrap_1(this);
			}
			else
			{
				SetDirty();
			}
		}

		protected virtual void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(851))
			{
				WrappersManagerImpl.GetPatch(851).__Gen_Wrap_1(this);
			}
			else
			{
				SetDirty();
			}
		}

		internal bool TryGetRendererFeature<T>(out T rendererFeature) where T : ScriptableRendererFeature
		{
			foreach (ScriptableRendererFeature rendererFeature2 in rendererFeatures)
			{
				if (rendererFeature2.GetType() == typeof(T))
				{
					rendererFeature = rendererFeature2 as T;
					return true;
				}
			}
			rendererFeature = null;
			return false;
		}
	}
}
