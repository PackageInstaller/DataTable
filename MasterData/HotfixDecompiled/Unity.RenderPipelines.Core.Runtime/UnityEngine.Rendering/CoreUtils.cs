namespace UnityEngine.Rendering
{
	public static class CoreUtils
	{
		public static class Sections
		{
			public const int section1 = 10000;

			public const int section2 = 20000;

			public const int section3 = 30000;

			public const int section4 = 40000;

			public const int section5 = 50000;

			public const int section6 = 60000;

			public const int section7 = 70000;

			public const int section8 = 80000;
		}

		public static class Priorities
		{
			public const int assetsCreateShaderMenuPriority = 83;

			public const int assetsCreateRenderingMenuPriority = 308;

			public const int editMenuPriority = 320;

			public const int gameObjectMenuPriority = 10;

			public const int srpLensFlareMenuPriority = 303;
		}

		public static readonly Vector3[] lookAtList = new Vector3[6]
		{
			new Vector3(1f, 0f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(0f, 0f, 1f),
			new Vector3(0f, 0f, -1f)
		};

		public static readonly Vector3[] upVectorList = new Vector3[6]
		{
			new Vector3(0f, 1f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, 1f),
			new Vector3(0f, 1f, 0f),
			new Vector3(0f, 1f, 0f)
		};

		private const string obsoletePriorityMessage = "Use CoreUtils.Priorities instead";

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority1 = 320;

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority2 = 331;

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority3 = 342;

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority4 = 353;

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int assetCreateMenuPriority1 = 230;

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int assetCreateMenuPriority2 = 241;

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int assetCreateMenuPriority3 = 300;

		[Obsolete("Use CoreUtils.Priorities instead", false)]
		public const int gameObjectMenuPriority = 10;

		private static Cubemap m_BlackCubeTexture;

		private static Cubemap m_MagentaCubeTexture;

		private static CubemapArray m_MagentaCubeTextureArray;

		private static Cubemap m_WhiteCubeTexture;

		private static RenderTexture m_EmptyUAV;

		private static Texture3D m_BlackVolumeTexture;

		private static IEnumerable<Type> m_AssemblyTypes;

		public static Cubemap blackCubeTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1574))
				{
					return WrappersManagerImpl.GetPatch(1574).__Gen_Wrap_596();
				}
				if (m_BlackCubeTexture == null)
				{
					m_BlackCubeTexture = new Cubemap(1, GraphicsFormat.R8G8B8A8_SRGB, TextureCreationFlags.None);
					for (int i = 0; i < 6; i++)
					{
						m_BlackCubeTexture.SetPixel((CubemapFace)i, 0, 0, Color.black);
					}
					m_BlackCubeTexture.Apply();
				}
				return m_BlackCubeTexture;
			}
		}

		public static Cubemap magentaCubeTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1575))
				{
					return WrappersManagerImpl.GetPatch(1575).__Gen_Wrap_596();
				}
				if (m_MagentaCubeTexture == null)
				{
					m_MagentaCubeTexture = new Cubemap(1, GraphicsFormat.R8G8B8A8_SRGB, TextureCreationFlags.None);
					for (int i = 0; i < 6; i++)
					{
						m_MagentaCubeTexture.SetPixel((CubemapFace)i, 0, 0, Color.magenta);
					}
					m_MagentaCubeTexture.Apply();
				}
				return m_MagentaCubeTexture;
			}
		}

		public static CubemapArray magentaCubeTextureArray
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1576))
				{
					return WrappersManagerImpl.GetPatch(1576).__Gen_Wrap_597();
				}
				if (m_MagentaCubeTextureArray == null)
				{
					m_MagentaCubeTextureArray = new CubemapArray(1, 1, GraphicsFormat.R32G32B32A32_SFloat, TextureCreationFlags.None);
					for (int i = 0; i < 6; i++)
					{
						Color[] colors = new Color[1] { Color.magenta };
						m_MagentaCubeTextureArray.SetPixels(colors, (CubemapFace)i, 0);
					}
					m_MagentaCubeTextureArray.Apply();
				}
				return m_MagentaCubeTextureArray;
			}
		}

		public static Cubemap whiteCubeTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1577))
				{
					return WrappersManagerImpl.GetPatch(1577).__Gen_Wrap_596();
				}
				if (m_WhiteCubeTexture == null)
				{
					m_WhiteCubeTexture = new Cubemap(1, GraphicsFormat.R8G8B8A8_SRGB, TextureCreationFlags.None);
					for (int i = 0; i < 6; i++)
					{
						m_WhiteCubeTexture.SetPixel((CubemapFace)i, 0, 0, Color.white);
					}
					m_WhiteCubeTexture.Apply();
				}
				return m_WhiteCubeTexture;
			}
		}

		public static RenderTexture emptyUAV
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1578))
				{
					return WrappersManagerImpl.GetPatch(1578).__Gen_Wrap_598();
				}
				if (m_EmptyUAV == null)
				{
					m_EmptyUAV = new RenderTexture(1, 1, 0);
					m_EmptyUAV.enableRandomWrite = true;
					m_EmptyUAV.Create();
				}
				return m_EmptyUAV;
			}
		}

		public static Texture3D blackVolumeTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1579))
				{
					return WrappersManagerImpl.GetPatch(1579).__Gen_Wrap_599();
				}
				if (m_BlackVolumeTexture == null)
				{
					Color[] colors = new Color[1] { Color.black };
					m_BlackVolumeTexture = new Texture3D(1, 1, 1, GraphicsFormat.R8G8B8A8_SRGB, TextureCreationFlags.None);
					m_BlackVolumeTexture.SetPixels(colors, 0);
					m_BlackVolumeTexture.Apply();
				}
				return m_BlackVolumeTexture;
			}
		}

		public static void ClearRenderTarget(CommandBuffer cmd, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(186))
			{
				WrappersManagerImpl.GetPatch(186).__Gen_Wrap_81(cmd, clearFlag, clearColor);
			}
			else if (clearFlag != ClearFlag.None)
			{
				cmd.ClearRenderTarget((RTClearFlags)clearFlag, clearColor, 1f, 0u);
			}
		}

		[IDTag(1)]
		private static int FixupDepthSlice(int depthSlice, RTHandle buffer)
		{
			if (WrappersManagerImpl.IsPatched(202))
			{
				return WrappersManagerImpl.GetPatch(202).__Gen_Wrap_92(depthSlice, buffer);
			}
			if (depthSlice == -1)
			{
				RenderTexture rt = buffer.rt;
				if ((object)rt != null && rt.dimension == TextureDimension.Cube)
				{
					depthSlice = 0;
				}
			}
			return depthSlice;
		}

		[IDTag(0)]
		private static int FixupDepthSlice(int depthSlice, CubemapFace cubemapFace)
		{
			if (WrappersManagerImpl.IsPatched(198))
			{
				return WrappersManagerImpl.GetPatch(198).__Gen_Wrap_86(depthSlice, cubemapFace);
			}
			if (depthSlice == -1 && cubemapFace != CubemapFace.Unknown)
			{
				depthSlice = 0;
			}
			return depthSlice;
		}

		[IDTag(10)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1580))
			{
				WrappersManagerImpl.GetPatch(1580).__Gen_Wrap_600(cmd, buffer, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			depthSlice = FixupDepthSlice(depthSlice, cubemapFace);
			cmd.SetRenderTarget(buffer, miplevel, cubemapFace, depthSlice);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		[IDTag(11)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag = ClearFlag.None, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1581))
			{
				WrappersManagerImpl.GetPatch(1581).__Gen_Wrap_601(cmd, buffer, clearFlag, miplevel, cubemapFace, depthSlice);
			}
			else
			{
				SetRenderTarget(cmd, buffer, clearFlag, Color.clear, miplevel, cubemapFace, depthSlice);
			}
		}

		[IDTag(3)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(196))
			{
				WrappersManagerImpl.GetPatch(196).__Gen_Wrap_88(cmd, colorBuffer, depthBuffer, miplevel, cubemapFace, depthSlice);
			}
			else
			{
				SetRenderTarget(cmd, colorBuffer, depthBuffer, ClearFlag.None, Color.clear, miplevel, cubemapFace, depthSlice);
			}
		}

		[IDTag(12)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1582))
			{
				WrappersManagerImpl.GetPatch(1582).__Gen_Wrap_602(cmd, colorBuffer, depthBuffer, clearFlag, miplevel, cubemapFace, depthSlice);
			}
			else
			{
				SetRenderTarget(cmd, colorBuffer, depthBuffer, clearFlag, Color.clear, miplevel, cubemapFace, depthSlice);
			}
		}

		[IDTag(2)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(197))
			{
				WrappersManagerImpl.GetPatch(197).__Gen_Wrap_87(cmd, colorBuffer, depthBuffer, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			depthSlice = FixupDepthSlice(depthSlice, cubemapFace);
			cmd.SetRenderTarget(colorBuffer, depthBuffer, miplevel, cubemapFace, depthSlice);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		[IDTag(13)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer)
		{
			if (WrappersManagerImpl.IsPatched(1583))
			{
				WrappersManagerImpl.GetPatch(1583).__Gen_Wrap_603(cmd, colorBuffers, depthBuffer);
			}
			else
			{
				SetRenderTarget(cmd, colorBuffers, depthBuffer, ClearFlag.None, Color.clear);
			}
		}

		[IDTag(14)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag = ClearFlag.None)
		{
			if (WrappersManagerImpl.IsPatched(1584))
			{
				WrappersManagerImpl.GetPatch(1584).__Gen_Wrap_604(cmd, colorBuffers, depthBuffer, clearFlag);
			}
			else
			{
				SetRenderTarget(cmd, colorBuffers, depthBuffer, clearFlag, Color.clear);
			}
		}

		[IDTag(0)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(185))
			{
				WrappersManagerImpl.GetPatch(185).__Gen_Wrap_82(cmd, colorBuffers, depthBuffer, clearFlag, clearColor);
				return;
			}
			cmd.SetRenderTarget(colorBuffers, depthBuffer, 0, CubemapFace.Unknown, -1);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		[IDTag(15)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1585))
			{
				WrappersManagerImpl.GetPatch(1585).__Gen_Wrap_605(cmd, buffer, loadAction, storeAction, clearFlag, clearColor);
				return;
			}
			cmd.SetRenderTarget(buffer, loadAction, storeAction);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		[IDTag(8)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1543))
			{
				WrappersManagerImpl.GetPatch(1543).__Gen_Wrap_580(cmd, buffer, loadAction, storeAction, miplevel, cubemapFace, depthSlice);
				return;
			}
			depthSlice = FixupDepthSlice(depthSlice, cubemapFace);
			buffer = new RenderTargetIdentifier(buffer, miplevel, cubemapFace, depthSlice);
			cmd.SetRenderTarget(buffer, loadAction, storeAction);
		}

		[IDTag(16)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1586))
			{
				WrappersManagerImpl.GetPatch(1586).__Gen_Wrap_606(cmd, buffer, loadAction, storeAction, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			depthSlice = FixupDepthSlice(depthSlice, cubemapFace);
			buffer = new RenderTargetIdentifier(buffer, miplevel, cubemapFace, depthSlice);
			SetRenderTarget(cmd, buffer, loadAction, storeAction, clearFlag, clearColor);
		}

		[IDTag(17)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag)
		{
			if (WrappersManagerImpl.IsPatched(1587))
			{
				WrappersManagerImpl.GetPatch(1587).__Gen_Wrap_607(cmd, buffer, loadAction, storeAction, clearFlag);
			}
			else
			{
				SetRenderTarget(cmd, buffer, loadAction, storeAction, clearFlag, Color.clear);
			}
		}

		[IDTag(18)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1588))
			{
				WrappersManagerImpl.GetPatch(1588).__Gen_Wrap_608(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, clearFlag, clearColor);
				return;
			}
			cmd.SetRenderTarget(colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		[IDTag(19)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1589))
			{
				WrappersManagerImpl.GetPatch(1589).__Gen_Wrap_609(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, miplevel, cubemapFace, depthSlice);
				return;
			}
			depthSlice = FixupDepthSlice(depthSlice, cubemapFace);
			colorBuffer = new RenderTargetIdentifier(colorBuffer, miplevel, cubemapFace, depthSlice);
			depthBuffer = new RenderTargetIdentifier(depthBuffer, miplevel, cubemapFace, depthSlice);
			cmd.SetRenderTarget(colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction);
		}

		[IDTag(20)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1590))
			{
				WrappersManagerImpl.GetPatch(1590).__Gen_Wrap_610(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			depthSlice = FixupDepthSlice(depthSlice, cubemapFace);
			colorBuffer = new RenderTargetIdentifier(colorBuffer, miplevel, cubemapFace, depthSlice);
			depthBuffer = new RenderTargetIdentifier(depthBuffer, miplevel, cubemapFace, depthSlice);
			SetRenderTarget(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, clearFlag, clearColor);
		}

		[IDTag(21)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1591))
			{
				WrappersManagerImpl.GetPatch(1591).__Gen_Wrap_611(cmd, buffer, colorLoadAction, colorStoreAction, depthLoadAction, depthStoreAction, clearFlag, clearColor);
				return;
			}
			cmd.SetRenderTarget(buffer, colorLoadAction, colorStoreAction, depthLoadAction, depthStoreAction);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		[IDTag(22)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag)
		{
			if (WrappersManagerImpl.IsPatched(1592))
			{
				WrappersManagerImpl.GetPatch(1592).__Gen_Wrap_612(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, clearFlag);
			}
			else
			{
				SetRenderTarget(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, clearFlag, Color.clear);
			}
		}

		private static void SetViewportAndClear(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(199))
			{
				WrappersManagerImpl.GetPatch(199).__Gen_Wrap_89(cmd, buffer, clearFlag, clearColor);
				return;
			}
			SetViewport(cmd, buffer);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		[IDTag(6)]
		public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(201))
			{
				WrappersManagerImpl.GetPatch(201).__Gen_Wrap_93(cmd, buffer, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			depthSlice = FixupDepthSlice(depthSlice, buffer);
			cmd.SetRenderTarget(buffer.nameID, miplevel, cubemapFace, depthSlice);
			SetViewportAndClear(cmd, buffer, clearFlag, clearColor);
		}

		[IDTag(7)]
		public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag = ClearFlag.None, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(200))
			{
				WrappersManagerImpl.GetPatch(200).__Gen_Wrap_94(cmd, buffer, clearFlag, miplevel, cubemapFace, depthSlice);
			}
			else
			{
				SetRenderTarget(cmd, buffer, clearFlag, Color.clear, miplevel, cubemapFace, depthSlice);
			}
		}

		[IDTag(5)]
		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(193))
			{
				WrappersManagerImpl.GetPatch(193).__Gen_Wrap_91(cmd, colorBuffer, depthBuffer, miplevel, cubemapFace, depthSlice);
				return;
			}
			if (colorBuffer.rt != null && depthBuffer.rt != null)
			{
				_ = colorBuffer.rt.width;
				_ = colorBuffer.rt.height;
				_ = depthBuffer.rt.width;
				_ = depthBuffer.rt.height;
			}
			SetRenderTarget(cmd, colorBuffer, depthBuffer, ClearFlag.None, Color.clear, miplevel, cubemapFace, depthSlice);
		}

		[IDTag(23)]
		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1593))
			{
				WrappersManagerImpl.GetPatch(1593).__Gen_Wrap_613(cmd, colorBuffer, depthBuffer, clearFlag, miplevel, cubemapFace, depthSlice);
				return;
			}
			if (colorBuffer.rt != null && depthBuffer.rt != null)
			{
				_ = colorBuffer.rt.width;
				_ = colorBuffer.rt.height;
				_ = depthBuffer.rt.width;
				_ = depthBuffer.rt.height;
			}
			SetRenderTarget(cmd, colorBuffer, depthBuffer, clearFlag, Color.clear, miplevel, cubemapFace, depthSlice);
		}

		[IDTag(4)]
		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(195))
			{
				WrappersManagerImpl.GetPatch(195).__Gen_Wrap_90(cmd, colorBuffer, depthBuffer, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			if (colorBuffer.rt != null && depthBuffer.rt != null)
			{
				_ = colorBuffer.rt.width;
				_ = colorBuffer.rt.height;
				_ = depthBuffer.rt.width;
				_ = depthBuffer.rt.height;
			}
			SetRenderTarget(cmd, colorBuffer.nameID, depthBuffer.nameID, miplevel, cubemapFace, depthSlice);
			SetViewportAndClear(cmd, colorBuffer, clearFlag, clearColor);
		}

		[IDTag(9)]
		public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1542))
			{
				WrappersManagerImpl.GetPatch(1542).__Gen_Wrap_581(cmd, buffer, loadAction, storeAction, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			SetRenderTarget(cmd, buffer.nameID, loadAction, storeAction, miplevel, cubemapFace, depthSlice);
			SetViewportAndClear(cmd, buffer, clearFlag, clearColor);
		}

		[IDTag(24)]
		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RTHandle depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			if (WrappersManagerImpl.IsPatched(1594))
			{
				WrappersManagerImpl.GetPatch(1594).__Gen_Wrap_614(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, clearFlag, clearColor, miplevel, cubemapFace, depthSlice);
				return;
			}
			if (colorBuffer.rt != null && depthBuffer.rt != null)
			{
				_ = colorBuffer.rt.width;
				_ = colorBuffer.rt.height;
				_ = depthBuffer.rt.width;
				_ = depthBuffer.rt.height;
			}
			SetRenderTarget(cmd, colorBuffer.nameID, colorLoadAction, colorStoreAction, depthBuffer.nameID, depthLoadAction, depthStoreAction, miplevel, cubemapFace, depthSlice);
			SetViewportAndClear(cmd, colorBuffer, clearFlag, clearColor);
		}

		[IDTag(1)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer)
		{
			if (WrappersManagerImpl.IsPatched(184))
			{
				WrappersManagerImpl.GetPatch(184).__Gen_Wrap_21(cmd, colorBuffers, depthBuffer);
				return;
			}
			SetRenderTarget(cmd, colorBuffers, depthBuffer.nameID, ClearFlag.None, Color.clear);
			SetViewport(cmd, depthBuffer);
		}

		[IDTag(25)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag = ClearFlag.None)
		{
			if (WrappersManagerImpl.IsPatched(1595))
			{
				WrappersManagerImpl.GetPatch(1595).__Gen_Wrap_615(cmd, colorBuffers, depthBuffer, clearFlag);
				return;
			}
			SetRenderTarget(cmd, colorBuffers, depthBuffer.nameID);
			SetViewportAndClear(cmd, depthBuffer, clearFlag, Color.clear);
		}

		[IDTag(26)]
		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1596))
			{
				WrappersManagerImpl.GetPatch(1596).__Gen_Wrap_616(cmd, colorBuffers, depthBuffer, clearFlag, clearColor);
				return;
			}
			cmd.SetRenderTarget(colorBuffers, depthBuffer.nameID, 0, CubemapFace.Unknown, -1);
			SetViewportAndClear(cmd, depthBuffer, clearFlag, clearColor);
		}

		public static void SetViewport(CommandBuffer cmd, RTHandle target)
		{
			if (WrappersManagerImpl.IsPatched(187))
			{
				WrappersManagerImpl.GetPatch(187).__Gen_Wrap_7(cmd, target);
			}
			else if (target.useScaling)
			{
				Vector2Int scaledSize = target.GetScaledSize(target.rtHandleProperties.currentViewportSize);
				cmd.SetViewport(new Rect(0f, 0f, scaledSize.x, scaledSize.y));
			}
		}

		[IDTag(1)]
		public static string GetRenderTargetAutoName(int width, int height, int depth, RenderTextureFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None)
		{
			if (WrappersManagerImpl.IsPatched(442))
			{
				return WrappersManagerImpl.GetPatch(442).__Gen_Wrap_181(width, height, depth, format, name, mips, enableMSAA, msaaSamples);
			}
			return GetRenderTargetAutoName(width, height, depth, format.ToString(), TextureDimension.None, name, mips, enableMSAA, msaaSamples, dynamicRes: false);
		}

		[IDTag(3)]
		public static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None)
		{
			if (WrappersManagerImpl.IsPatched(1597))
			{
				return WrappersManagerImpl.GetPatch(1597).__Gen_Wrap_617(width, height, depth, format, name, mips, enableMSAA, msaaSamples);
			}
			return GetRenderTargetAutoName(width, height, depth, format.ToString(), TextureDimension.None, name, mips, enableMSAA, msaaSamples, dynamicRes: false);
		}

		[IDTag(2)]
		public static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, TextureDimension dim, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None, bool dynamicRes = false)
		{
			if (WrappersManagerImpl.IsPatched(444))
			{
				return WrappersManagerImpl.GetPatch(444).__Gen_Wrap_182(width, height, depth, format, dim, name, mips, enableMSAA, msaaSamples, dynamicRes);
			}
			return GetRenderTargetAutoName(width, height, depth, format.ToString(), dim, name, mips, enableMSAA, msaaSamples, dynamicRes);
		}

		[IDTag(0)]
		private static string GetRenderTargetAutoName(int width, int height, int depth, string format, TextureDimension dim, string name, bool mips, bool enableMSAA, MSAASamples msaaSamples, bool dynamicRes)
		{
			if (WrappersManagerImpl.IsPatched(443))
			{
				return WrappersManagerImpl.GetPatch(443).__Gen_Wrap_180(width, height, depth, format, dim, name, mips, enableMSAA, msaaSamples, dynamicRes);
			}
			string arg = $"{name}_{width}x{height}";
			if (depth > 1)
			{
				arg = $"{arg}x{depth}";
			}
			if (mips)
			{
				arg = string.Format("{0}_{1}", arg, "Mips");
			}
			arg = $"{arg}_{format}";
			if (dim != TextureDimension.None)
			{
				arg = $"{arg}_{dim}";
			}
			if (enableMSAA)
			{
				arg = $"{arg}_{msaaSamples.ToString()}";
			}
			if (dynamicRes)
			{
				arg = string.Format("{0}_{1}", arg, "dynamic");
			}
			return arg;
		}

		[IDTag(1)]
		public static string GetTextureAutoName(int width, int height, TextureFormat format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			if (WrappersManagerImpl.IsPatched(1598))
			{
				return WrappersManagerImpl.GetPatch(1598).__Gen_Wrap_619(width, height, format, dim, name, mips, depth);
			}
			return GetTextureAutoName(width, height, format.ToString(), dim, name, mips, depth);
		}

		[IDTag(2)]
		public static string GetTextureAutoName(int width, int height, GraphicsFormat format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			if (WrappersManagerImpl.IsPatched(1600))
			{
				return WrappersManagerImpl.GetPatch(1600).__Gen_Wrap_620(width, height, format, dim, name, mips, depth);
			}
			return GetTextureAutoName(width, height, format.ToString(), dim, name, mips, depth);
		}

		[IDTag(0)]
		private static string GetTextureAutoName(int width, int height, string format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			if (WrappersManagerImpl.IsPatched(1599))
			{
				return WrappersManagerImpl.GetPatch(1599).__Gen_Wrap_618(width, height, format, dim, name, mips, depth);
			}
			return string.Format(arg2: (depth != 0) ? string.Format("{0}x{1}x{2}{3}_{4}", width, height, depth, mips ? "_Mips" : "", format) : string.Format("{0}x{1}{2}_{3}", width, height, mips ? "_Mips" : "", format), format: "{0}_{1}_{2}", arg0: (name == "") ? "Texture" : name, arg1: (dim == TextureDimension.None) ? "" : dim.ToString());
		}

		public static void ClearCubemap(CommandBuffer cmd, RenderTexture renderTexture, Color clearColor, bool clearMips = false)
		{
			if (WrappersManagerImpl.IsPatched(1601))
			{
				WrappersManagerImpl.GetPatch(1601).__Gen_Wrap_621(cmd, renderTexture, clearColor, clearMips);
				return;
			}
			int num = 1;
			if (renderTexture.useMipMap & clearMips)
			{
				num = (int)Mathf.Log(renderTexture.width, 2f) + 1;
			}
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < num; j++)
				{
					SetRenderTarget(cmd, new RenderTargetIdentifier(renderTexture), ClearFlag.Color, clearColor, j, (CubemapFace)i);
				}
			}
		}

		[IDTag(0)]
		public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			if (WrappersManagerImpl.IsPatched(1602))
			{
				WrappersManagerImpl.GetPatch(1602).__Gen_Wrap_622(commandBuffer, material, properties, shaderPassId);
			}
			else
			{
				commandBuffer.DrawProcedural(Matrix4x4.identity, material, shaderPassId, MeshTopology.Triangles, 3, 1, properties);
			}
		}

		[IDTag(1)]
		public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			if (WrappersManagerImpl.IsPatched(1603))
			{
				WrappersManagerImpl.GetPatch(1603).__Gen_Wrap_623(commandBuffer, material, colorBuffer, properties, shaderPassId);
				return;
			}
			commandBuffer.SetRenderTarget(colorBuffer, 0, CubemapFace.Unknown, -1);
			commandBuffer.DrawProcedural(Matrix4x4.identity, material, shaderPassId, MeshTopology.Triangles, 3, 1, properties);
		}

		[IDTag(2)]
		public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			if (WrappersManagerImpl.IsPatched(1604))
			{
				WrappersManagerImpl.GetPatch(1604).__Gen_Wrap_624(commandBuffer, material, colorBuffer, depthStencilBuffer, properties, shaderPassId);
				return;
			}
			commandBuffer.SetRenderTarget(colorBuffer, depthStencilBuffer, 0, CubemapFace.Unknown, -1);
			commandBuffer.DrawProcedural(Matrix4x4.identity, material, shaderPassId, MeshTopology.Triangles, 3, 1, properties);
		}

		[IDTag(3)]
		public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			if (WrappersManagerImpl.IsPatched(1605))
			{
				WrappersManagerImpl.GetPatch(1605).__Gen_Wrap_625(commandBuffer, material, colorBuffers, depthStencilBuffer, properties, shaderPassId);
				return;
			}
			commandBuffer.SetRenderTarget(colorBuffers, depthStencilBuffer, 0, CubemapFace.Unknown, -1);
			commandBuffer.DrawProcedural(Matrix4x4.identity, material, shaderPassId, MeshTopology.Triangles, 3, 1, properties);
		}

		[IDTag(4)]
		public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			if (WrappersManagerImpl.IsPatched(1606))
			{
				WrappersManagerImpl.GetPatch(1606).__Gen_Wrap_579(commandBuffer, material, colorBuffers, properties, shaderPassId);
			}
			else
			{
				DrawFullScreen(commandBuffer, material, colorBuffers, colorBuffers[0], properties, shaderPassId);
			}
		}

		public static Color ConvertSRGBToActiveColorSpace(Color color)
		{
			if (WrappersManagerImpl.IsPatched(1607))
			{
				return WrappersManagerImpl.GetPatch(1607).__Gen_Wrap_626(color);
			}
			if (QualitySettings.activeColorSpace != ColorSpace.Linear)
			{
				return color;
			}
			return color.linear;
		}

		public static Color ConvertLinearToActiveColorSpace(Color color)
		{
			if (WrappersManagerImpl.IsPatched(1608))
			{
				return WrappersManagerImpl.GetPatch(1608).__Gen_Wrap_626(color);
			}
			if (QualitySettings.activeColorSpace != ColorSpace.Linear)
			{
				return color.gamma;
			}
			return color;
		}

		[IDTag(1)]
		public static Material CreateEngineMaterial(string shaderPath)
		{
			if (WrappersManagerImpl.IsPatched(1609))
			{
				return WrappersManagerImpl.GetPatch(1609).__Gen_Wrap_37(shaderPath);
			}
			Shader shader = Shader.Find(shaderPath);
			if (shader == null)
			{
				Debug.LogError("Cannot create required material because shader " + shaderPath + " could not be found");
				return null;
			}
			return new Material(shader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}

		[IDTag(0)]
		public static Material CreateEngineMaterial(Shader shader)
		{
			if (WrappersManagerImpl.IsPatched(82))
			{
				return WrappersManagerImpl.GetPatch(82).__Gen_Wrap_37(shader);
			}
			if (shader == null)
			{
				Debug.LogError("Cannot create required material because shader is null");
				return null;
			}
			return new Material(shader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}

		public static bool HasFlag<T>(T mask, T flag) where T : IConvertible
		{
			return (mask.ToUInt32(null) & flag.ToUInt32(null)) != 0;
		}

		public static void Swap<T>(ref T a, ref T b)
		{
			T val = a;
			a = b;
			b = val;
		}

		[IDTag(0)]
		public static void SetKeyword(CommandBuffer cmd, string keyword, bool state)
		{
			if (WrappersManagerImpl.IsPatched(1610))
			{
				WrappersManagerImpl.GetPatch(1610).__Gen_Wrap_14(cmd, keyword, state);
			}
			else if (state)
			{
				cmd.EnableShaderKeyword(keyword);
			}
			else
			{
				cmd.DisableShaderKeyword(keyword);
			}
		}

		[IDTag(1)]
		public static void SetKeyword(Material material, string keyword, bool state)
		{
			if (WrappersManagerImpl.IsPatched(1611))
			{
				WrappersManagerImpl.GetPatch(1611).__Gen_Wrap_14(material, keyword, state);
			}
			else if (state)
			{
				material.EnableKeyword(keyword);
			}
			else
			{
				material.DisableKeyword(keyword);
			}
		}

		[IDTag(2)]
		public static void SetKeyword(ComputeShader cs, string keyword, bool state)
		{
			if (WrappersManagerImpl.IsPatched(1612))
			{
				WrappersManagerImpl.GetPatch(1612).__Gen_Wrap_14(cs, keyword, state);
			}
			else if (state)
			{
				cs.EnableKeyword(keyword);
			}
			else
			{
				cs.DisableKeyword(keyword);
			}
		}

		public static void Destroy(Object obj)
		{
			if (WrappersManagerImpl.IsPatched(39))
			{
				WrappersManagerImpl.GetPatch(39).__Gen_Wrap_12(obj);
			}
			else if (obj != null)
			{
				Object.Destroy(obj);
			}
		}

		internal static void InvalidateAssemblyTypeCache()
		{
			if (WrappersManagerImpl.IsPatched(1613))
			{
				WrappersManagerImpl.GetPatch(1613).__Gen_Wrap_36();
			}
			else
			{
				m_AssemblyTypes = null;
			}
		}

		public static IEnumerable<Type> GetAllAssemblyTypes()
		{
			if (WrappersManagerImpl.IsPatched(1614))
			{
				return WrappersManagerImpl.GetPatch(1614).__Gen_Wrap_628();
			}
			if (m_AssemblyTypes == null)
			{
				m_AssemblyTypes = AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly t) =>
				{
					Type[] result = new Type[0];
					try
					{
						result = t.GetTypes();
					}
					catch
					{
					}
					return result;
				});
			}
			return m_AssemblyTypes;
		}

		public static IEnumerable<Type> GetAllTypesDerivedFrom<T>()
		{
			return from t in GetAllAssemblyTypes()
				where t.IsSubclassOf(typeof(T))
				select t;
		}

		[IDTag(1)]
		public static void SafeRelease(GraphicsBuffer buffer)
		{
			if (WrappersManagerImpl.IsPatched(1618))
			{
				WrappersManagerImpl.GetPatch(1618).__Gen_Wrap_12(buffer);
			}
			else
			{
				buffer?.Release();
			}
		}

		[IDTag(0)]
		public static void SafeRelease(ComputeBuffer buffer)
		{
			if (WrappersManagerImpl.IsPatched(905))
			{
				WrappersManagerImpl.GetPatch(905).__Gen_Wrap_12(buffer);
			}
			else
			{
				buffer?.Release();
			}
		}

		public static Mesh CreateCubeMesh(Vector3 min, Vector3 max)
		{
			if (WrappersManagerImpl.IsPatched(1619))
			{
				return WrappersManagerImpl.GetPatch(1619).__Gen_Wrap_629(min, max);
			}
			return new Mesh
			{
				vertices = new Vector3[8]
				{
					new Vector3(min.x, min.y, min.z),
					new Vector3(max.x, min.y, min.z),
					new Vector3(max.x, max.y, min.z),
					new Vector3(min.x, max.y, min.z),
					new Vector3(min.x, min.y, max.z),
					new Vector3(max.x, min.y, max.z),
					new Vector3(max.x, max.y, max.z),
					new Vector3(min.x, max.y, max.z)
				},
				triangles = new int[36]
				{
					0, 2, 1, 0, 3, 2, 1, 6, 5, 1,
					2, 6, 5, 7, 4, 5, 6, 7, 4, 3,
					0, 4, 7, 3, 3, 6, 2, 3, 7, 6,
					4, 1, 5, 4, 0, 1
				}
			};
		}

		public static bool ArePostProcessesEnabled(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1620))
			{
				return WrappersManagerImpl.GetPatch(1620).__Gen_Wrap_17(camera);
			}
			return true;
		}

		public static bool AreAnimatedMaterialsEnabled(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1621))
			{
				return WrappersManagerImpl.GetPatch(1621).__Gen_Wrap_17(camera);
			}
			return true;
		}

		public static bool IsSceneLightingDisabled(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1622))
			{
				return WrappersManagerImpl.GetPatch(1622).__Gen_Wrap_17(camera);
			}
			return false;
		}

		public static bool IsLightOverlapDebugEnabled(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1623))
			{
				return WrappersManagerImpl.GetPatch(1623).__Gen_Wrap_17(camera);
			}
			return false;
		}

		public static bool IsSceneViewFogEnabled(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1624))
			{
				return WrappersManagerImpl.GetPatch(1624).__Gen_Wrap_17(camera);
			}
			return true;
		}

		public static bool IsSceneFilteringEnabled()
		{
			if (WrappersManagerImpl.IsPatched(1625))
			{
				return WrappersManagerImpl.GetPatch(1625).__Gen_Wrap_15();
			}
			return false;
		}

		public static bool IsSceneViewPrefabStageContextHidden()
		{
			if (WrappersManagerImpl.IsPatched(1626))
			{
				return WrappersManagerImpl.GetPatch(1626).__Gen_Wrap_15();
			}
			return false;
		}

		public static void DrawRendererList(ScriptableRenderContext renderContext, CommandBuffer cmd, RendererList rendererList)
		{
			if (WrappersManagerImpl.IsPatched(1627))
			{
				WrappersManagerImpl.GetPatch(1627).__Gen_Wrap_630(renderContext, cmd, rendererList);
				return;
			}
			if (!rendererList.isValid)
			{
				throw new ArgumentException("Invalid renderer list provided to DrawRendererList");
			}
			cmd.DrawRendererList(rendererList);
		}

		public static int GetTextureHash(Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1306))
			{
				return WrappersManagerImpl.GetPatch(1306).__Gen_Wrap_18(texture);
			}
			int hashCode = texture.GetHashCode();
			hashCode = 23 * hashCode + texture.GetInstanceID().GetHashCode();
			hashCode = 23 * hashCode + texture.graphicsFormat.GetHashCode();
			hashCode = 23 * hashCode + texture.wrapMode.GetHashCode();
			hashCode = 23 * hashCode + texture.width.GetHashCode();
			hashCode = 23 * hashCode + texture.height.GetHashCode();
			hashCode = 23 * hashCode + texture.filterMode.GetHashCode();
			hashCode = 23 * hashCode + texture.anisoLevel.GetHashCode();
			hashCode = 23 * hashCode + texture.mipmapCount.GetHashCode();
			return 23 * hashCode + texture.updateCount.GetHashCode();
		}

		public static int PreviousPowerOfTwo(int size)
		{
			if (WrappersManagerImpl.IsPatched(1325))
			{
				return WrappersManagerImpl.GetPatch(1325).__Gen_Wrap_300(size);
			}
			if (size <= 0)
			{
				return 0;
			}
			size |= size >> 1;
			size |= size >> 2;
			size |= size >> 4;
			size |= size >> 8;
			size |= size >> 16;
			return size - (size >> 1);
		}

		public static T GetLastEnumValue<T>() where T : Enum
		{
			return typeof(T).GetEnumValues().Cast<T>().Last();
		}

		internal static string GetCorePath()
		{
			if (WrappersManagerImpl.IsPatched(1628))
			{
				return WrappersManagerImpl.GetPatch(1628).__Gen_Wrap_222();
			}
			return "Packages/com.unity.render-pipelines.core/";
		}
	}
}
