namespace UnityEngine.Rendering.Universal
{
	internal class UniversalRenderPipelineGlobalSettings : RenderPipelineGlobalSettings, ISerializationCallbackReceiver, IShaderVariantSettings
	{
		[SerializeField]
		private int k_AssetVersion = 3;

		private static UniversalRenderPipelineGlobalSettings cachedInstance = null;

		public static readonly string defaultAssetName = "UniversalRenderPipelineGlobalSettings";

		[SerializeField]
		private string[] m_RenderingLayerNames = new string[1] { "Default" };

		[NonSerialized]
		private string[] m_PrefixedRenderingLayerNames;

		[SerializeField]
		private uint m_ValidRenderingLayers;

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName0;

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName1;

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName2;

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName3;

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName4;

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName5;

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName6;

		[Obsolete("This is obsolete, please use renderingLayerNames instead.", false)]
		public string lightLayerName7;

		[SerializeField]
		private bool m_StripDebugVariants = true;

		[SerializeField]
		private bool m_StripUnusedPostProcessingVariants;

		[SerializeField]
		private bool m_StripUnusedVariants = true;

		[SerializeField]
		private bool m_StripUnusedLODCrossFadeVariants = true;

		[SerializeField]
		private bool m_StripScreenCoordOverrideVariants = true;

		[Obsolete("Please use stripRuntimeDebugShaders instead.", false)]
		public bool supportRuntimeDebugDisplay;

		[SerializeField]
		internal UnityEngine.Rendering.ShaderVariantLogLevel m_ShaderVariantLogLevel;

		[SerializeField]
		internal bool m_ExportShaderVariants = true;

		public static UniversalRenderPipelineGlobalSettings instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1118))
				{
					return WrappersManagerImpl.GetPatch(1118).__Gen_Wrap_408();
				}
				if (cachedInstance == null)
				{
					cachedInstance = GraphicsSettings.GetSettingsForRenderPipeline<UniversalRenderPipeline>() as UniversalRenderPipelineGlobalSettings;
				}
				return cachedInstance;
			}
		}

		private string[] renderingLayerNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1120))
				{
					return WrappersManagerImpl.GetPatch(1120).__Gen_Wrap_409(this);
				}
				if (m_RenderingLayerNames == null)
				{
					UpdateRenderingLayerNames();
				}
				return m_RenderingLayerNames;
			}
		}

		private string[] prefixedRenderingLayerNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1125))
				{
					return WrappersManagerImpl.GetPatch(1125).__Gen_Wrap_409(this);
				}
				if (m_PrefixedRenderingLayerNames == null)
				{
					UpdateRenderingLayerNames();
				}
				return m_PrefixedRenderingLayerNames;
			}
		}

		public string[] renderingLayerMaskNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1119))
				{
					return WrappersManagerImpl.GetPatch(1119).__Gen_Wrap_409(this);
				}
				return renderingLayerNames;
			}
		}

		public string[] prefixedRenderingLayerMaskNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1124))
				{
					return WrappersManagerImpl.GetPatch(1124).__Gen_Wrap_409(this);
				}
				return prefixedRenderingLayerNames;
			}
		}

		public uint validRenderingLayers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1532))
				{
					return WrappersManagerImpl.GetPatch(1532).__Gen_Wrap_289(this);
				}
				if (m_PrefixedRenderingLayerNames == null)
				{
					UpdateRenderingLayerNames();
				}
				return m_ValidRenderingLayers;
			}
		}

		[Obsolete("This is obsolete, please use prefixedRenderingLayerMaskNames instead.", false)]
		public string[] prefixedLightLayerNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2830))
				{
					return WrappersManagerImpl.GetPatch(2830).__Gen_Wrap_409(this);
				}
				return new string[0];
			}
		}

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string[] lightLayerNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2831))
				{
					return WrappersManagerImpl.GetPatch(2831).__Gen_Wrap_409(this);
				}
				return new string[0];
			}
		}

		public bool stripDebugVariants
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1151))
				{
					return WrappersManagerImpl.GetPatch(1151).__Gen_Wrap_0(this);
				}
				return m_StripDebugVariants;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2833))
				{
					WrappersManagerImpl.GetPatch(2833).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_StripDebugVariants = value;
				}
			}
		}

		public bool stripUnusedPostProcessingVariants
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2834))
				{
					return WrappersManagerImpl.GetPatch(2834).__Gen_Wrap_0(this);
				}
				return m_StripUnusedPostProcessingVariants;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2835))
				{
					WrappersManagerImpl.GetPatch(2835).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_StripUnusedPostProcessingVariants = value;
				}
			}
		}

		public bool stripUnusedVariants
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2836))
				{
					return WrappersManagerImpl.GetPatch(2836).__Gen_Wrap_0(this);
				}
				return m_StripUnusedVariants;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2837))
				{
					WrappersManagerImpl.GetPatch(2837).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_StripUnusedVariants = value;
				}
			}
		}

		[Obsolete("No longer used as Shader Prefiltering automatically strips out unused LOD Crossfade variants. Please use the LOD Crossfade setting in the URP Asset to disable the feature if not used.", false)]
		public bool stripUnusedLODCrossFadeVariants
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2838))
				{
					return WrappersManagerImpl.GetPatch(2838).__Gen_Wrap_0(this);
				}
				return m_StripUnusedLODCrossFadeVariants;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2839))
				{
					WrappersManagerImpl.GetPatch(2839).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_StripUnusedLODCrossFadeVariants = value;
				}
			}
		}

		public bool stripScreenCoordOverrideVariants
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2840))
				{
					return WrappersManagerImpl.GetPatch(2840).__Gen_Wrap_0(this);
				}
				return m_StripScreenCoordOverrideVariants;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2841))
				{
					WrappersManagerImpl.GetPatch(2841).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_StripScreenCoordOverrideVariants = value;
				}
			}
		}

		public UnityEngine.Rendering.ShaderVariantLogLevel shaderVariantLogLevel
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1136))
				{
					return WrappersManagerImpl.GetPatch(1136).__Gen_Wrap_413(this);
				}
				return m_ShaderVariantLogLevel;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1138))
				{
					WrappersManagerImpl.GetPatch(1138).__Gen_Wrap_415(this, value);
				}
				else
				{
					m_ShaderVariantLogLevel = value;
				}
			}
		}

		public bool exportShaderVariants
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2842))
				{
					return WrappersManagerImpl.GetPatch(2842).__Gen_Wrap_0(this);
				}
				return m_ExportShaderVariants;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2843))
				{
					WrappersManagerImpl.GetPatch(2843).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_ExportShaderVariants = true;
				}
			}
		}

		public void OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(2826))
			{
				WrappersManagerImpl.GetPatch(2826).__Gen_Wrap_1(this);
			}
		}

		public void OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(2827))
			{
				WrappersManagerImpl.GetPatch(2827).__Gen_Wrap_1(this);
			}
		}

		internal static void UpdateGraphicsSettings(UniversalRenderPipelineGlobalSettings newSettings)
		{
			if (WrappersManagerImpl.IsPatched(2828))
			{
				WrappersManagerImpl.GetPatch(2828).__Gen_Wrap_1(newSettings);
			}
			else if (!(newSettings == cachedInstance))
			{
				if (newSettings != null)
				{
					GraphicsSettings.RegisterRenderPipelineSettings<UniversalRenderPipeline>(newSettings);
				}
				else
				{
					GraphicsSettings.UnregisterRenderPipelineSettings<UniversalRenderPipeline>();
				}
				cachedInstance = newSettings;
			}
		}

		private void Reset()
		{
			if (WrappersManagerImpl.IsPatched(2829))
			{
				WrappersManagerImpl.GetPatch(2829).__Gen_Wrap_1(this);
			}
			else
			{
				UpdateRenderingLayerNames();
			}
		}

		internal void UpdateRenderingLayerNames()
		{
			if (WrappersManagerImpl.IsPatched(1121))
			{
				WrappersManagerImpl.GetPatch(1121).__Gen_Wrap_1(this);
				return;
			}
			if (m_PrefixedRenderingLayerNames == null)
			{
				m_PrefixedRenderingLayerNames = new string[32];
			}
			for (int i = 0; i < m_PrefixedRenderingLayerNames.Length; i++)
			{
				uint num = (uint)(1 << i);
				m_ValidRenderingLayers = ((i < m_RenderingLayerNames.Length) ? (m_ValidRenderingLayers | num) : (m_ValidRenderingLayers & ~num));
				m_PrefixedRenderingLayerNames[i] = ((i < m_RenderingLayerNames.Length) ? m_RenderingLayerNames[i] : $"Unused Layer {i}");
			}
			DecalProjector.UpdateAllDecalProperties();
		}

		internal void ResetRenderingLayerNames()
		{
			if (WrappersManagerImpl.IsPatched(2832))
			{
				WrappersManagerImpl.GetPatch(2832).__Gen_Wrap_1(this);
				return;
			}
			m_RenderingLayerNames = new string[1] { "Default" };
		}
	}
}
