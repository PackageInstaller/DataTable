namespace UnityEngine.Rendering.Universal
{
	public class VRSRenderFeature : ScriptableRendererFeature
	{
		public static VRSRenderFeature featureInstance;

		[Header("VRS 模式")]
		[Tooltip("全局默认 VRS 档位（运行时可通过 VRSController 动态修改）")]
		public VariableRateShadingMode defaultMode = VariableRateShadingMode.kVRSMode1x1;

		public static VariableRateShadingMode CurrentGlobalVRSMode = VariableRateShadingMode.kVRSMode1x1;

		[Tooltip("在哪个渲染阶段插入 AddVRSPass（开启 VRS）")]
		[Header("AddVRSPass 设置")]
		public RenderPassEvent addEvent = RenderPassEvent.BeforeRenderingOpaques;

		[Tooltip("在哪个渲染阶段插入 RemoveVRSPass（恢复 1x1）")]
		public RenderPassEvent removeEvent = RenderPassEvent.AfterRenderingTransparents;

		private VRSEnablePass _mPass;

		private VRSDisablePass m_RemovePass;

		private VRSDisablePass m_FinalResetPass;

		private static bool _enableVRS = true;

		public static bool GMMuteVRS = false;

		private static bool? _vrsHardwareSupportedCache = null;

		public static bool EnableVRS
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2081))
				{
					return WrappersManagerImpl.GetPatch(2081).__Gen_Wrap_40();
				}
				return _enableVRS;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2186))
				{
					WrappersManagerImpl.GetPatch(2186).__Gen_Wrap_52(value);
					return;
				}
				_enableVRS = value;
				if (!IsVRSSupported())
				{
					RestoreSRPBatcher();
				}
			}
		}

		public override void Create()
		{
			if (WrappersManagerImpl.IsPatched(2183))
			{
				WrappersManagerImpl.GetPatch(2183).__Gen_Wrap_1(this);
				return;
			}
			_mPass = new VRSEnablePass
			{
				renderPassEvent = addEvent
			};
			m_RemovePass = new VRSDisablePass
			{
				renderPassEvent = removeEvent
			};
			m_FinalResetPass = new VRSDisablePass
			{
				renderPassEvent = RenderPassEvent.AfterRendering
			};
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2184))
			{
				WrappersManagerImpl.GetPatch(2184).__Gen_Wrap_29(this, renderer, ref renderingData);
				return;
			}
			if (!IsVRSSupported())
			{
				RestoreSRPBatcher();
				return;
			}
			if (featureInstance == null)
			{
				featureInstance = this;
			}
			if (renderingData.cameraData.cameraType == CameraType.Game)
			{
				_mPass.renderPassEvent = addEvent;
				m_RemovePass.renderPassEvent = removeEvent;
				_mPass.SetMode(defaultMode);
				CurrentGlobalVRSMode = defaultMode;
				renderer.EnqueuePass(_mPass);
				renderer.EnqueuePass(m_RemovePass);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(2185))
			{
				WrappersManagerImpl.GetPatch(2185).__Gen_Wrap_30(this, disposing);
				return;
			}
			_mPass?.Cleanup();
			m_RemovePass?.Cleanup();
			m_FinalResetPass?.Cleanup();
		}

		public static void RestoreSRPBatcher()
		{
			if (WrappersManagerImpl.IsPatched(2086))
			{
				WrappersManagerImpl.GetPatch(2086).__Gen_Wrap_262();
			}
			else if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset universalRenderPipelineAsset)
			{
				GraphicsSettings.useScriptableRenderPipelineBatching = universalRenderPipelineAsset.useSRPBatcher;
			}
		}

		public static bool IsVRSSupported()
		{
			if (WrappersManagerImpl.IsPatched(2080))
			{
				return WrappersManagerImpl.GetPatch(2080).__Gen_Wrap_40();
			}
			if (GMMuteVRS)
			{
				return false;
			}
			if (!EnableVRS)
			{
				return false;
			}
			if (!_vrsHardwareSupportedCache.HasValue)
			{
				bool supportsVRS = SystemInfo.supportsVRS;
				_vrsHardwareSupportedCache = supportsVRS;
			}
			if (!_vrsHardwareSupportedCache.Value)
			{
				return false;
			}
			return true;
		}

		public void <>iFixBaseProxy_Dispose(bool P0)
		{
			base.Dispose(P0);
		}
	}
}
