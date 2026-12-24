namespace UnityEngine.Experimental.Rendering
{
	public class XRPass
	{
		private readonly List<XRView> m_Views;

		private readonly XROcclusionMesh m_OcclusionMesh;

		public bool enabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(33))
				{
					return WrappersManagerImpl.GetPatch(33).__Gen_Wrap_17(this);
				}
				return false;
			}
		}

		public bool supportsFoveatedRendering
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(67))
				{
					return WrappersManagerImpl.GetPatch(67).__Gen_Wrap_17(this);
				}
				return false;
			}
		}

		public bool copyDepth { get; private set; }

		public int multipassId { get; private set; }

		public int cullingPassId { get; private set; }

		public RenderTargetIdentifier renderTarget { get; private set; }

		public RenderTextureDescriptor renderTargetDesc { get; private set; }

		public ScriptableCullingParameters cullingParams { get; private set; }

		public int viewCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(35))
				{
					return WrappersManagerImpl.GetPatch(35).__Gen_Wrap_18(this);
				}
				return m_Views.Count;
			}
		}

		public bool singlePassEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(34))
				{
					return WrappersManagerImpl.GetPatch(34).__Gen_Wrap_17(this);
				}
				return viewCount > 1;
			}
		}

		public IntPtr foveatedRenderingInfo { get; private set; }

		public bool isHDRDisplayOutputActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(68))
				{
					return WrappersManagerImpl.GetPatch(68).__Gen_Wrap_17(this);
				}
				return false;
			}
		}

		public ColorGamut hdrDisplayOutputColorGamut
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(69))
				{
					return WrappersManagerImpl.GetPatch(69).__Gen_Wrap_30(this);
				}
				return ColorGamut.sRGB;
			}
		}

		public HDROutputUtils.HDRDisplayInformation hdrDisplayOutputInformation
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(70))
				{
					return WrappersManagerImpl.GetPatch(70).__Gen_Wrap_31(this);
				}
				return new HDROutputUtils.HDRDisplayInformation(-1, -1, -1, 160f);
			}
		}

		public bool hasValidOcclusionMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(73))
				{
					return WrappersManagerImpl.GetPatch(73).__Gen_Wrap_17(this);
				}
				return m_OcclusionMesh.hasValidOcclusionMesh;
			}
		}

		public XRPass()
		{
			m_Views = new List<XRView>(2);
			m_OcclusionMesh = new XROcclusionMesh(this);
		}

		public static XRPass CreateDefault(XRPassCreateInfo createInfo)
		{
			if (WrappersManagerImpl.IsPatched(57))
			{
				return WrappersManagerImpl.GetPatch(57).__Gen_Wrap_29(createInfo);
			}
			XRPass xRPass = GenericPool<XRPass>.Get();
			xRPass.InitBase(createInfo);
			return xRPass;
		}

		public virtual void Release()
		{
			if (WrappersManagerImpl.IsPatched(44))
			{
				WrappersManagerImpl.GetPatch(44).__Gen_Wrap_12(this);
			}
			else
			{
				GenericPool<XRPass>.Release(this);
			}
		}

		public Matrix4x4 GetProjMatrix(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(71))
			{
				return WrappersManagerImpl.GetPatch(71).__Gen_Wrap_32(this, viewIndex);
			}
			return m_Views[viewIndex].projMatrix;
		}

		public Matrix4x4 GetViewMatrix(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(72))
			{
				return WrappersManagerImpl.GetPatch(72).__Gen_Wrap_32(this, viewIndex);
			}
			return m_Views[viewIndex].viewMatrix;
		}

		public Rect GetViewport(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(46))
			{
				return WrappersManagerImpl.GetPatch(46).__Gen_Wrap_23(this, viewIndex);
			}
			return m_Views[viewIndex].viewport;
		}

		public Mesh GetOcclusionMesh(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(37))
			{
				return WrappersManagerImpl.GetPatch(37).__Gen_Wrap_19(this, viewIndex);
			}
			return m_Views[viewIndex].occlusionMesh;
		}

		public int GetTextureArraySlice(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(49))
			{
				return WrappersManagerImpl.GetPatch(49).__Gen_Wrap_24(this, viewIndex);
			}
			return m_Views[viewIndex].textureArraySlice;
		}

		public void StartSinglePass(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(54))
			{
				WrappersManagerImpl.GetPatch(54).__Gen_Wrap_7(this, cmd);
			}
			else if (enabled && singlePassEnabled)
			{
				if (viewCount > TextureXR.slices)
				{
					throw new NotImplementedException($"Invalid XR setup for single-pass, trying to render too many views! Max supported: {TextureXR.slices}");
				}
				if (SystemInfo.supportsMultiview)
				{
					cmd.EnableShaderKeyword("STEREO_MULTIVIEW_ON");
					return;
				}
				cmd.EnableShaderKeyword("STEREO_INSTANCING_ON");
				cmd.SetInstanceMultiplier((uint)viewCount);
			}
		}

		public void StopSinglePass(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(53))
			{
				WrappersManagerImpl.GetPatch(53).__Gen_Wrap_7(this, cmd);
			}
			else if (enabled && singlePassEnabled)
			{
				if (SystemInfo.supportsMultiview)
				{
					cmd.DisableShaderKeyword("STEREO_MULTIVIEW_ON");
					return;
				}
				cmd.DisableShaderKeyword("STEREO_INSTANCING_ON");
				cmd.SetInstanceMultiplier(1u);
			}
		}

		public void RenderOcclusionMesh(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(74))
			{
				WrappersManagerImpl.GetPatch(74).__Gen_Wrap_7(this, cmd);
			}
			else
			{
				m_OcclusionMesh.RenderOcclusionMesh(cmd);
			}
		}

		public Vector4 ApplyXRViewCenterOffset(Vector2 center)
		{
			if (WrappersManagerImpl.IsPatched(75))
			{
				return WrappersManagerImpl.GetPatch(75).__Gen_Wrap_33(this, center);
			}
			Vector4 zero = Vector4.zero;
			float num = 0.5f - center.x;
			float num2 = 0.5f - center.y;
			zero.x = m_Views[0].eyeCenterUV.x - num;
			zero.y = m_Views[0].eyeCenterUV.y - num2;
			if (singlePassEnabled)
			{
				zero.z = m_Views[1].eyeCenterUV.x - num;
				zero.w = m_Views[1].eyeCenterUV.y - num2;
			}
			return zero;
		}

		internal void AssignView(int viewId, XRView xrView)
		{
			if (WrappersManagerImpl.IsPatched(76))
			{
				WrappersManagerImpl.GetPatch(76).__Gen_Wrap_34(this, viewId, xrView);
				return;
			}
			if (viewId < 0 || viewId >= m_Views.Count)
			{
				throw new ArgumentOutOfRangeException("viewId");
			}
			m_Views[viewId] = xrView;
		}

		internal void AssignCullingParams(int cullingPassId, ScriptableCullingParameters cullingParams)
		{
			if (WrappersManagerImpl.IsPatched(61))
			{
				WrappersManagerImpl.GetPatch(61).__Gen_Wrap_27(this, cullingPassId, cullingParams);
				return;
			}
			cullingParams.cullingOptions &= ~CullingOptions.Stereo;
			this.cullingPassId = cullingPassId;
			this.cullingParams = cullingParams;
		}

		internal void UpdateCombinedOcclusionMesh()
		{
			if (WrappersManagerImpl.IsPatched(30))
			{
				WrappersManagerImpl.GetPatch(30).__Gen_Wrap_12(this);
			}
			else
			{
				m_OcclusionMesh.UpdateCombinedMesh();
			}
		}

		public void InitBase(XRPassCreateInfo createInfo)
		{
			if (WrappersManagerImpl.IsPatched(58))
			{
				WrappersManagerImpl.GetPatch(58).__Gen_Wrap_28(this, createInfo);
				return;
			}
			m_Views.Clear();
			copyDepth = createInfo.copyDepth;
			multipassId = createInfo.multipassId;
			AssignCullingParams(createInfo.cullingPassId, createInfo.cullingParameters);
			renderTarget = new RenderTargetIdentifier(createInfo.renderTarget, 0, CubemapFace.Unknown, -1);
			renderTargetDesc = createInfo.renderTargetDesc;
			m_OcclusionMesh.SetMaterial(createInfo.occlusionMeshMaterial);
			foveatedRenderingInfo = createInfo.foveatedRenderingInfo;
		}

		internal void AddView(XRView xrView)
		{
			if (WrappersManagerImpl.IsPatched(77))
			{
				WrappersManagerImpl.GetPatch(77).__Gen_Wrap_35(this, xrView);
				return;
			}
			if (m_Views.Count < TextureXR.slices)
			{
				m_Views.Add(xrView);
				return;
			}
			throw new NotImplementedException($"Invalid XR setup for single-pass, trying to add too many views! Max supported: {TextureXR.slices}");
		}
	}
}
