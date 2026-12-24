namespace UnityEngine.Rendering.Universal
{
	public abstract class ExternalUpscalerBase : IExternalUpscaler
	{
		private ProfilingSampler m_Sampler;

		public abstract string Name { get; }

		public virtual ProfilingSampler Sampler
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2844))
				{
					return WrappersManagerImpl.GetPatch(2844).__Gen_Wrap_888(this);
				}
				return m_Sampler ?? (m_Sampler = new ProfilingSampler(Name));
			}
		}

		public virtual UpscalerInputSource InputSource
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2845))
				{
					return WrappersManagerImpl.GetPatch(2845).__Gen_Wrap_905(this);
				}
				return UpscalerInputSource.DrivenByRenderScale;
			}
		}

		public virtual bool NeedsRandomWriteOnMainColor
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2846))
				{
					return WrappersManagerImpl.GetPatch(2846).__Gen_Wrap_0(this);
				}
				return false;
			}
		}

		public abstract bool CanHandle(ref CameraData cameraData);

		public virtual bool IsReady(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2847))
			{
				return WrappersManagerImpl.GetPatch(2847).__Gen_Wrap_76(this, ref cameraData);
			}
			return CanHandle(ref cameraData);
		}

		public virtual bool NeedsTemporalInputs(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2848))
			{
				return WrappersManagerImpl.GetPatch(2848).__Gen_Wrap_76(this, ref cameraData);
			}
			return false;
		}

		public virtual bool NeedsLowResRendering(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2849))
			{
				return WrappersManagerImpl.GetPatch(2849).__Gen_Wrap_76(this, ref cameraData);
			}
			return IsReady(ref cameraData);
		}

		public virtual void OnCameraDataInitialize(UniversalAdditionalCameraData additionalCameraData, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2850))
			{
				WrappersManagerImpl.GetPatch(2850).__Gen_Wrap_492(this, additionalCameraData, ref cameraData);
			}
		}

		public virtual void ConfigureJitter(ref int taaFrameIndex, ref float jitterScale)
		{
			if (WrappersManagerImpl.IsPatched(2851))
			{
				WrappersManagerImpl.GetPatch(2851).__Gen_Wrap_906(this, ref taaFrameIndex, ref jitterScale);
			}
		}

		public virtual void ApplyShaderGlobals(CommandBuffer cmd, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2852))
			{
				WrappersManagerImpl.GetPatch(2852).__Gen_Wrap_492(this, cmd, ref cameraData);
			}
		}

		public virtual void ClearShaderGlobals(CommandBuffer cmd, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2853))
			{
				WrappersManagerImpl.GetPatch(2853).__Gen_Wrap_492(this, cmd, ref cameraData);
			}
		}

		public virtual void OnBeforePostProcess(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2854))
			{
				WrappersManagerImpl.GetPatch(2854).__Gen_Wrap_38(this, cmd);
			}
		}

		public virtual void GetInputPixelSize(ref CameraData cameraData, out int width, out int height)
		{
			if (WrappersManagerImpl.IsPatched(2855))
			{
				WrappersManagerImpl.GetPatch(2855).__Gen_Wrap_907(this, ref cameraData, out width, out height);
				return;
			}
			width = cameraData.cameraTargetDescriptor.width;
			height = cameraData.cameraTargetDescriptor.height;
		}

		public virtual void OnPipelineSetup()
		{
			if (WrappersManagerImpl.IsPatched(2856))
			{
				WrappersManagerImpl.GetPatch(2856).__Gen_Wrap_1(this);
			}
		}

		public virtual void ReleaseResources()
		{
			if (WrappersManagerImpl.IsPatched(2857))
			{
				WrappersManagerImpl.GetPatch(2857).__Gen_Wrap_1(this);
			}
		}

		public abstract bool Execute(CommandBuffer cmd, ref CameraData cameraData, RTHandle source, RTHandle depth, RTHandle motion, RTHandle destination);
	}
}
