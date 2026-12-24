namespace UnityEngine.Rendering.Universal
{
	public static class UpscalerManager
	{
		private struct RegisteredUpscaler
		{
			public int priority;

			public IExternalUpscaler upscaler;
		}

		private static readonly List<RegisteredUpscaler> s_Upscalers = new List<RegisteredUpscaler>(4);

		private const int k_IdleFramesBeforeRelease = 60;

		private static readonly Dictionary<IExternalUpscaler, int> s_LastActiveFrame = new Dictionary<IExternalUpscaler, int>(4);

		public static void Register(IExternalUpscaler upscaler, int priority = 100)
		{
			if (WrappersManagerImpl.IsPatched(2861))
			{
				WrappersManagerImpl.GetPatch(2861).__Gen_Wrap_14(upscaler, priority);
			}
			else
			{
				if (upscaler == null)
				{
					return;
				}
				for (int i = 0; i < s_Upscalers.Count; i++)
				{
					if (s_Upscalers[i].upscaler == upscaler)
					{
						return;
					}
				}
				int index = s_Upscalers.Count;
				for (int j = 0; j < s_Upscalers.Count; j++)
				{
					if (priority < s_Upscalers[j].priority)
					{
						index = j;
						break;
					}
				}
				s_Upscalers.Insert(index, new RegisteredUpscaler
				{
					priority = priority,
					upscaler = upscaler
				});
			}
		}

		public static void NotifyPipelineSetup()
		{
			if (WrappersManagerImpl.IsPatched(2800))
			{
				WrappersManagerImpl.GetPatch(2800).__Gen_Wrap_262();
				return;
			}
			for (int i = 0; i < s_Upscalers.Count; i++)
			{
				s_Upscalers[i].upscaler.OnPipelineSetup();
			}
		}

		public static IExternalUpscaler Resolve(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2772))
			{
				return WrappersManagerImpl.GetPatch(2772).__Gen_Wrap_880(ref cameraData);
			}
			for (int i = 0; i < s_Upscalers.Count; i++)
			{
				if (s_Upscalers[i].upscaler.CanHandle(ref cameraData))
				{
					return s_Upscalers[i].upscaler;
				}
			}
			return null;
		}

		public static void Bind(UniversalAdditionalCameraData additionalCameraData, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2771))
			{
				WrappersManagerImpl.GetPatch(2771).__Gen_Wrap_592(additionalCameraData, ref cameraData);
				return;
			}
			cameraData.activeUpscaler = Resolve(ref cameraData);
			cameraData.upscalerReadinessEvaluated = false;
			cameraData.upscalerReady = false;
			cameraData.activeUpscaler?.OnCameraDataInitialize(additionalCameraData, ref cameraData);
		}

		private static bool EnsureReadiness(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(236))
			{
				return WrappersManagerImpl.GetPatch(236).__Gen_Wrap_73(ref cameraData);
			}
			if (cameraData.upscalerReadinessEvaluated)
			{
				return cameraData.upscalerReady;
			}
			cameraData.upscalerReadinessEvaluated = true;
			cameraData.upscalerReady = cameraData.activeUpscaler != null && cameraData.activeUpscaler.IsReady(ref cameraData);
			if (cameraData.upscalerReady)
			{
				s_LastActiveFrame[cameraData.activeUpscaler] = Time.frameCount;
			}
			return cameraData.upscalerReady;
		}

		public static void ReleaseIdleResources()
		{
			if (WrappersManagerImpl.IsPatched(2760))
			{
				WrappersManagerImpl.GetPatch(2760).__Gen_Wrap_262();
			}
			else
			{
				if (s_LastActiveFrame.Count == 0)
				{
					return;
				}
				int frameCount = Time.frameCount;
				for (int i = 0; i < s_Upscalers.Count; i++)
				{
					IExternalUpscaler upscaler = s_Upscalers[i].upscaler;
					if (s_LastActiveFrame.TryGetValue(upscaler, out var value) && frameCount - value > 60)
					{
						s_LastActiveFrame.Remove(upscaler);
						upscaler.ReleaseResources();
						Debug.Log($"[UpscalerManager] {upscaler.Name} 已连续 {frameCount - value} 帧未生效，释放其 RT 资源");
					}
				}
			}
		}

		public static bool IsActive(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(235))
			{
				return WrappersManagerImpl.GetPatch(235).__Gen_Wrap_73(ref cameraData);
			}
			return EnsureReadiness(ref cameraData);
		}

		public static bool NeedsTemporalInputs(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1928))
			{
				return WrappersManagerImpl.GetPatch(1928).__Gen_Wrap_73(ref cameraData);
			}
			if (EnsureReadiness(ref cameraData))
			{
				return cameraData.activeUpscaler.NeedsTemporalInputs(ref cameraData);
			}
			return false;
		}

		public static bool NeedsLowResRendering(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2533))
			{
				return WrappersManagerImpl.GetPatch(2533).__Gen_Wrap_73(ref cameraData);
			}
			if (EnsureReadiness(ref cameraData))
			{
				return cameraData.activeUpscaler.NeedsLowResRendering(ref cameraData);
			}
			return false;
		}

		public static bool ApplyShaderGlobals(CommandBuffer cmd, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(234))
			{
				return WrappersManagerImpl.GetPatch(234).__Gen_Wrap_76(cmd, ref cameraData);
			}
			if (!IsActive(ref cameraData))
			{
				return false;
			}
			cameraData.activeUpscaler.ApplyShaderGlobals(cmd, ref cameraData);
			return true;
		}

		public static bool ClearShaderGlobals(CommandBuffer cmd, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(259))
			{
				return WrappersManagerImpl.GetPatch(259).__Gen_Wrap_76(cmd, ref cameraData);
			}
			if (!IsActive(ref cameraData))
			{
				return false;
			}
			cameraData.activeUpscaler.ClearShaderGlobals(cmd, ref cameraData);
			return true;
		}

		public static void NotifyBeforePostProcess(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1958))
			{
				WrappersManagerImpl.GetPatch(1958).__Gen_Wrap_1(cmd);
				return;
			}
			for (int i = 0; i < s_Upscalers.Count; i++)
			{
				s_Upscalers[i].upscaler.OnBeforePostProcess(cmd);
			}
		}
	}
}
