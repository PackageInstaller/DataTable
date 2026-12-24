namespace UnityEngine.Rendering
{
	[Serializable]
	public class XRGraphics
	{
		public enum StereoRenderingMode
		{
			MultiPass,
			SinglePass,
			SinglePassInstanced,
			SinglePassMultiView
		}

		public static float eyeTextureResolutionScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(537))
				{
					return WrappersManagerImpl.GetPatch(537).__Gen_Wrap_208();
				}
				return 1f;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(538))
				{
					WrappersManagerImpl.GetPatch(538).__Gen_Wrap_40(value);
				}
			}
		}

		public static float renderViewportScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(539))
				{
					return WrappersManagerImpl.GetPatch(539).__Gen_Wrap_208();
				}
				return 1f;
			}
		}

		public static bool enabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(540))
				{
					return WrappersManagerImpl.GetPatch(540).__Gen_Wrap_15();
				}
				return false;
			}
		}

		public static bool isDeviceActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(541))
				{
					return WrappersManagerImpl.GetPatch(541).__Gen_Wrap_15();
				}
				return false;
			}
		}

		public static string loadedDeviceName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(542))
				{
					return WrappersManagerImpl.GetPatch(542).__Gen_Wrap_222();
				}
				return "No XR device loaded";
			}
		}

		public static string[] supportedDevices
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(543))
				{
					return WrappersManagerImpl.GetPatch(543).__Gen_Wrap_223();
				}
				return new string[1];
			}
		}

		public static StereoRenderingMode stereoRenderingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(544))
				{
					return WrappersManagerImpl.GetPatch(544).__Gen_Wrap_224();
				}
				return StereoRenderingMode.SinglePass;
			}
		}

		public static RenderTextureDescriptor eyeTextureDesc
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(545))
				{
					return WrappersManagerImpl.GetPatch(545).__Gen_Wrap_225();
				}
				return new RenderTextureDescriptor(0, 0);
			}
		}

		public static int eyeTextureWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(546))
				{
					return WrappersManagerImpl.GetPatch(546).__Gen_Wrap_25();
				}
				return 0;
			}
		}

		public static int eyeTextureHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(547))
				{
					return WrappersManagerImpl.GetPatch(547).__Gen_Wrap_25();
				}
				return 0;
			}
		}
	}
}
