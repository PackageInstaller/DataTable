namespace UnityEngine.Rendering.Universal
{
	[Obsolete("ForwardRenderer has been deprecated (UnityUpgradable) -> UniversalRenderer", true)]
	public sealed class ForwardRenderer : ScriptableRenderer
	{
		private static readonly string k_ErrorMessage = "ForwardRenderer has been deprecated. Use UniversalRenderer instead";

		public ForwardRenderer(ForwardRendererData data)
			: base(data)
		{
			throw new NotSupportedException(k_ErrorMessage);
		}

		public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1621))
			{
				WrappersManagerImpl.GetPatch(1621).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			throw new NotSupportedException(k_ErrorMessage);
		}

		public override void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1622))
			{
				WrappersManagerImpl.GetPatch(1622).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			throw new NotSupportedException(k_ErrorMessage);
		}

		public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1623))
			{
				WrappersManagerImpl.GetPatch(1623).__Gen_Wrap_334(this, ref cullingParameters, ref cameraData);
				return;
			}
			throw new NotSupportedException(k_ErrorMessage);
		}

		public override void FinishRendering(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1624))
			{
				WrappersManagerImpl.GetPatch(1624).__Gen_Wrap_38(this, cmd);
				return;
			}
			throw new NotSupportedException(k_ErrorMessage);
		}

		internal override void SwapColorBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1625))
			{
				WrappersManagerImpl.GetPatch(1625).__Gen_Wrap_38(this, cmd);
				return;
			}
			throw new NotSupportedException(k_ErrorMessage);
		}

		public override RTHandle GetCameraColorFrontBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1626))
			{
				return WrappersManagerImpl.GetPatch(1626).__Gen_Wrap_34(this, cmd);
			}
			throw new NotImplementedException();
		}

		public void <>iFixBaseProxy_SetupLights(ScriptableRenderContext P0, ref RenderingData P1)
		{
			base.SetupLights(P0, ref P1);
		}

		public void <>iFixBaseProxy_SetupCullingParameters(ref ScriptableCullingParameters P0, ref CameraData P1)
		{
			base.SetupCullingParameters(ref P0, ref P1);
		}

		public void <>iFixBaseProxy_FinishRendering(CommandBuffer P0)
		{
			base.FinishRendering(P0);
		}

		public void <>iFixBaseProxy_SwapColorBuffer(CommandBuffer P0)
		{
			base.SwapColorBuffer(P0);
		}

		public RTHandle <>iFixBaseProxy_GetCameraColorFrontBuffer(CommandBuffer P0)
		{
			return base.GetCameraColorFrontBuffer(P0);
		}
	}
}
