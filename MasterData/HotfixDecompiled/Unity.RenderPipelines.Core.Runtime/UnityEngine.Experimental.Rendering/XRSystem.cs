namespace UnityEngine.Experimental.Rendering
{
	public static class XRSystem
	{
		private static XRLayout s_Layout = new XRLayout();

		private static Func<XRPassCreateInfo, XRPass> s_PassAllocator = null;

		private static MSAASamples s_MSAASamples = MSAASamples.None;

		private static Material s_OcclusionMeshMaterial;

		private static Material s_MirrorViewMaterial;

		private static Action<XRLayout, Camera> s_LayoutOverride = null;

		public static readonly XRPass emptyPass = new XRPass();

		public static bool displayActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(26))
				{
					return WrappersManagerImpl.GetPatch(26).__Gen_Wrap_15();
				}
				return false;
			}
		}

		public static bool isHDRDisplayOutputActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(78))
				{
					return WrappersManagerImpl.GetPatch(78).__Gen_Wrap_15();
				}
				return false;
			}
		}

		public static bool singlePassAllowed { get; set; } = true;

		public static FoveatedRenderingCaps foveatedRenderingCaps { get; set; }

		public static bool dumpDebugInfo { get; set; } = false;

		public static void Initialize(Func<XRPassCreateInfo, XRPass> passAllocator, Shader occlusionMeshPS, Shader mirrorViewPS)
		{
			if (WrappersManagerImpl.IsPatched(79))
			{
				WrappersManagerImpl.GetPatch(79).__Gen_Wrap_21(passAllocator, occlusionMeshPS, mirrorViewPS);
				return;
			}
			if (passAllocator == null)
			{
				throw new ArgumentNullException("passCreator");
			}
			s_PassAllocator = passAllocator;
			RefreshDeviceInfo();
			foveatedRenderingCaps = SystemInfo.foveatedRenderingCaps;
			if (occlusionMeshPS != null && s_OcclusionMeshMaterial == null)
			{
				s_OcclusionMeshMaterial = CoreUtils.CreateEngineMaterial(occlusionMeshPS);
			}
			if (mirrorViewPS != null && s_MirrorViewMaterial == null)
			{
				s_MirrorViewMaterial = CoreUtils.CreateEngineMaterial(mirrorViewPS);
			}
			if (XRGraphicsAutomatedTests.enabled)
			{
				SetLayoutOverride(XRGraphicsAutomatedTests.OverrideLayout);
			}
		}

		public static void SetDisplayMSAASamples(MSAASamples msaaSamples)
		{
			if (WrappersManagerImpl.IsPatched(86))
			{
				WrappersManagerImpl.GetPatch(86).__Gen_Wrap_38(msaaSamples);
			}
			else if (s_MSAASamples != msaaSamples)
			{
				s_MSAASamples = msaaSamples;
			}
		}

		public static MSAASamples GetDisplayMSAASamples()
		{
			if (WrappersManagerImpl.IsPatched(87))
			{
				return WrappersManagerImpl.GetPatch(87).__Gen_Wrap_39();
			}
			return s_MSAASamples;
		}

		public static void SetRenderScale(float renderScale)
		{
			if (WrappersManagerImpl.IsPatched(88))
			{
				WrappersManagerImpl.GetPatch(88).__Gen_Wrap_40(renderScale);
			}
		}

		public static XRLayout NewLayout()
		{
			if (WrappersManagerImpl.IsPatched(89))
			{
				return WrappersManagerImpl.GetPatch(89).__Gen_Wrap_41();
			}
			RefreshDeviceInfo();
			if (s_Layout.GetActivePasses().Count > 0)
			{
				Debug.LogWarning("Render Pipeline error : the XR layout still contains active passes. Executing XRSystem.EndLayout() right now.");
				EndLayout();
			}
			return s_Layout;
		}

		public static void EndLayout()
		{
			if (WrappersManagerImpl.IsPatched(90))
			{
				WrappersManagerImpl.GetPatch(90).__Gen_Wrap_36();
				return;
			}
			if (dumpDebugInfo)
			{
				s_Layout.LogDebugInfo();
			}
			s_Layout.Clear();
		}

		public static void RenderMirrorView(CommandBuffer cmd, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(92))
			{
				WrappersManagerImpl.GetPatch(92).__Gen_Wrap_7(cmd, camera);
			}
		}

		public static void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(93))
			{
				WrappersManagerImpl.GetPatch(93).__Gen_Wrap_36();
				return;
			}
			if (s_OcclusionMeshMaterial != null)
			{
				CoreUtils.Destroy(s_OcclusionMeshMaterial);
				s_OcclusionMeshMaterial = null;
			}
			if (s_MirrorViewMaterial != null)
			{
				CoreUtils.Destroy(s_MirrorViewMaterial);
				s_MirrorViewMaterial = null;
			}
		}

		internal static void SetDisplayZRange(float zNear, float zFar)
		{
			if (WrappersManagerImpl.IsPatched(27))
			{
				WrappersManagerImpl.GetPatch(27).__Gen_Wrap_16(zNear, zFar);
			}
		}

		private static void SetLayoutOverride(Action<XRLayout, Camera> action)
		{
			if (WrappersManagerImpl.IsPatched(85))
			{
				WrappersManagerImpl.GetPatch(85).__Gen_Wrap_12(action);
			}
			else
			{
				s_LayoutOverride = action;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
		private static void XRSystemInit()
		{
			if (WrappersManagerImpl.IsPatched(94))
			{
				WrappersManagerImpl.GetPatch(94).__Gen_Wrap_36();
			}
			else if (GraphicsSettings.currentRenderPipeline != null)
			{
				RefreshDeviceInfo();
			}
		}

		private static void RefreshDeviceInfo()
		{
			if (WrappersManagerImpl.IsPatched(80))
			{
				WrappersManagerImpl.GetPatch(80).__Gen_Wrap_36();
			}
		}

		internal static void CreateDefaultLayout(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(28))
			{
				WrappersManagerImpl.GetPatch(28).__Gen_Wrap_12(camera);
			}
		}

		internal static void ReconfigurePass(XRPass xrPass, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(41))
			{
				WrappersManagerImpl.GetPatch(41).__Gen_Wrap_7(xrPass, camera);
			}
		}
	}
}
