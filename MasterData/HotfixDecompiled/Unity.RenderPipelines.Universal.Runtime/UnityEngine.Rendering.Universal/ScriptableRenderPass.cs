namespace UnityEngine.Rendering.Universal
{
	public abstract class ScriptableRenderPass
	{
		public static RTHandle k_CameraTarget = RTHandles.Alloc(BuiltinRenderTextureType.CameraTarget);

		private RenderBufferStoreAction[] m_ColorStoreActions = new RenderBufferStoreAction[1];

		private RenderBufferStoreAction m_DepthStoreAction;

		private bool[] m_OverriddenColorStoreActions = new bool[1];

		private bool m_OverriddenDepthStoreAction;

		internal NativeArray<int> m_ColorAttachmentIndices;

		internal NativeArray<int> m_InputAttachmentIndices;

		internal bool m_UsesRTHandles;

		private RTHandle[] m_ColorAttachments;

		private RenderTargetIdentifier[] m_ColorAttachmentIds;

		internal RTHandle[] m_InputAttachments = new RTHandle[8];

		internal bool[] m_InputAttachmentIsTransient = new bool[8];

		private RTHandle m_DepthAttachment;

		private RenderTargetIdentifier m_DepthAttachmentId;

		private ScriptableRenderPassInput m_Input;

		private ClearFlag m_ClearFlag;

		private Color m_ClearColor = Color.black;

		public RenderPassEvent renderPassEvent { get; set; }

		[Obsolete("Use colorAttachmentHandles")]
		public RenderTargetIdentifier[] colorAttachments
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1582))
				{
					return WrappersManagerImpl.GetPatch(1582).__Gen_Wrap_469(this);
				}
				return m_ColorAttachmentIds;
			}
		}

		[Obsolete("Use colorAttachmentHandle")]
		public RenderTargetIdentifier colorAttachment
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1583))
				{
					return WrappersManagerImpl.GetPatch(1583).__Gen_Wrap_71(this);
				}
				return m_ColorAttachmentIds[0];
			}
		}

		[Obsolete("Use depthAttachmentHandle")]
		public RenderTargetIdentifier depthAttachment
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1584))
				{
					return WrappersManagerImpl.GetPatch(1584).__Gen_Wrap_71(this);
				}
				if (!m_UsesRTHandles)
				{
					return m_DepthAttachmentId;
				}
				return new RenderTargetIdentifier(m_DepthAttachment.nameID, 0);
			}
		}

		public RTHandle[] colorAttachmentHandles
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1585))
				{
					return WrappersManagerImpl.GetPatch(1585).__Gen_Wrap_470(this);
				}
				return m_ColorAttachments;
			}
		}

		public RTHandle colorAttachmentHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(620))
				{
					return WrappersManagerImpl.GetPatch(620).__Gen_Wrap_31(this);
				}
				return m_ColorAttachments[0];
			}
		}

		public RTHandle depthAttachmentHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(621))
				{
					return WrappersManagerImpl.GetPatch(621).__Gen_Wrap_31(this);
				}
				return m_DepthAttachment;
			}
		}

		public RenderBufferStoreAction[] colorStoreActions
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1586))
				{
					return WrappersManagerImpl.GetPatch(1586).__Gen_Wrap_471(this);
				}
				return m_ColorStoreActions;
			}
		}

		public RenderBufferStoreAction depthStoreAction
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1587))
				{
					return WrappersManagerImpl.GetPatch(1587).__Gen_Wrap_472(this);
				}
				return m_DepthStoreAction;
			}
		}

		internal bool[] overriddenColorStoreActions
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1588))
				{
					return WrappersManagerImpl.GetPatch(1588).__Gen_Wrap_473(this);
				}
				return m_OverriddenColorStoreActions;
			}
		}

		internal bool overriddenDepthStoreAction
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1589))
				{
					return WrappersManagerImpl.GetPatch(1589).__Gen_Wrap_0(this);
				}
				return m_OverriddenDepthStoreAction;
			}
		}

		public ScriptableRenderPassInput input
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(773))
				{
					return WrappersManagerImpl.GetPatch(773).__Gen_Wrap_308(this);
				}
				return m_Input;
			}
		}

		public ClearFlag clearFlag
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1590))
				{
					return WrappersManagerImpl.GetPatch(1590).__Gen_Wrap_474(this);
				}
				return m_ClearFlag;
			}
		}

		public Color clearColor
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1591))
				{
					return WrappersManagerImpl.GetPatch(1591).__Gen_Wrap_9(this);
				}
				return m_ClearColor;
			}
		}

		protected internal ProfilingSampler profilingSampler { get; set; }

		internal bool overrideCameraTarget { get; set; }

		internal bool isBlitRenderPass { get; set; }

		internal bool useNativeRenderPass { get; set; }

		internal int renderPassQueueIndex { get; set; }

		internal GraphicsFormat[] renderTargetFormat { get; set; }

		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void FrameCleanup(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1580))
			{
				WrappersManagerImpl.GetPatch(1580).__Gen_Wrap_38(this, cmd);
			}
			else
			{
				OnCameraCleanup(cmd);
			}
		}

		internal static DebugHandler GetActiveDebugHandler(ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(237))
			{
				return WrappersManagerImpl.GetPatch(237).__Gen_Wrap_77(ref renderingData);
			}
			DebugHandler debugHandler = renderingData.cameraData.renderer.DebugHandler;
			if (debugHandler != null && debugHandler.IsActiveForCamera(ref renderingData.cameraData))
			{
				return debugHandler;
			}
			return null;
		}

		public ScriptableRenderPass()
		{
			m_UsesRTHandles = true;
			renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
			m_ColorAttachments = new RTHandle[8] { k_CameraTarget, null, null, null, null, null, null, null };
			m_InputAttachments = new RTHandle[8];
			m_InputAttachmentIsTransient = new bool[8];
			m_DepthAttachment = k_CameraTarget;
			m_ColorStoreActions = new RenderBufferStoreAction[8];
			m_DepthStoreAction = RenderBufferStoreAction.Store;
			m_OverriddenColorStoreActions = new bool[8];
			m_OverriddenDepthStoreAction = false;
			m_DepthAttachment = k_CameraTarget;
			m_DepthAttachmentId = m_DepthAttachment.nameID;
			m_ColorAttachmentIds = new RenderTargetIdentifier[8] { k_CameraTarget.nameID, 0, 0, 0, 0, 0, 0, 0 };
			m_ClearFlag = ClearFlag.None;
			m_ClearColor = Color.black;
			overrideCameraTarget = false;
			isBlitRenderPass = false;
			profilingSampler = new ProfilingSampler("Unnamed_ScriptableRenderPass");
			useNativeRenderPass = true;
			renderPassQueueIndex = -1;
			renderTargetFormat = new GraphicsFormat[8];
		}

		public void ConfigureInput(ScriptableRenderPassInput passInput)
		{
			if (WrappersManagerImpl.IsPatched(127))
			{
				WrappersManagerImpl.GetPatch(127).__Gen_Wrap_36(this, passInput);
			}
			else
			{
				m_Input = passInput;
			}
		}

		public void ConfigureColorStoreAction(RenderBufferStoreAction storeAction, uint attachmentIndex = 0u)
		{
			if (WrappersManagerImpl.IsPatched(1592))
			{
				WrappersManagerImpl.GetPatch(1592).__Gen_Wrap_475(this, storeAction, attachmentIndex);
				return;
			}
			m_ColorStoreActions[attachmentIndex] = storeAction;
			m_OverriddenColorStoreActions[attachmentIndex] = true;
		}

		public void ConfigureColorStoreActions(RenderBufferStoreAction[] storeActions)
		{
			if (WrappersManagerImpl.IsPatched(1593))
			{
				WrappersManagerImpl.GetPatch(1593).__Gen_Wrap_38(this, storeActions);
				return;
			}
			int num = Math.Min(storeActions.Length, m_ColorStoreActions.Length);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				m_ColorStoreActions[num2] = storeActions[num2];
				m_OverriddenColorStoreActions[num2] = true;
			}
		}

		public void ConfigureDepthStoreAction(RenderBufferStoreAction storeAction)
		{
			if (WrappersManagerImpl.IsPatched(1594))
			{
				WrappersManagerImpl.GetPatch(1594).__Gen_Wrap_476(this, storeAction);
				return;
			}
			m_DepthStoreAction = storeAction;
			m_OverriddenDepthStoreAction = true;
		}

		[IDTag(2)]
		internal void ConfigureInputAttachments(RTHandle input, bool isTransient = false)
		{
			if (WrappersManagerImpl.IsPatched(1595))
			{
				WrappersManagerImpl.GetPatch(1595).__Gen_Wrap_477(this, input, isTransient);
				return;
			}
			m_InputAttachments[0] = input;
			m_InputAttachmentIsTransient[0] = isTransient;
		}

		[IDTag(0)]
		internal void ConfigureInputAttachments(RTHandle[] inputs)
		{
			if (WrappersManagerImpl.IsPatched(1570))
			{
				WrappersManagerImpl.GetPatch(1570).__Gen_Wrap_38(this, inputs);
			}
			else
			{
				m_InputAttachments = inputs;
			}
		}

		[IDTag(1)]
		internal void ConfigureInputAttachments(RTHandle[] inputs, bool[] isTransient)
		{
			if (WrappersManagerImpl.IsPatched(1569))
			{
				WrappersManagerImpl.GetPatch(1569).__Gen_Wrap_125(this, inputs, isTransient);
				return;
			}
			ConfigureInputAttachments(inputs);
			m_InputAttachmentIsTransient = isTransient;
		}

		internal void SetInputAttachmentTransient(int idx, bool isTransient)
		{
			if (WrappersManagerImpl.IsPatched(1596))
			{
				WrappersManagerImpl.GetPatch(1596).__Gen_Wrap_285(this, idx, isTransient);
			}
			else
			{
				m_InputAttachmentIsTransient[idx] = isTransient;
			}
		}

		internal bool IsInputAttachmentTransient(int idx)
		{
			if (WrappersManagerImpl.IsPatched(1597))
			{
				return WrappersManagerImpl.GetPatch(1597).__Gen_Wrap_229(this, idx);
			}
			return m_InputAttachmentIsTransient[idx];
		}

		public void ResetTarget()
		{
			if (WrappersManagerImpl.IsPatched(137))
			{
				WrappersManagerImpl.GetPatch(137).__Gen_Wrap_1(this);
				return;
			}
			overrideCameraTarget = false;
			m_UsesRTHandles = true;
			m_DepthAttachmentId = -1;
			m_DepthAttachment = null;
			m_ColorAttachments[0] = null;
			m_ColorAttachmentIds[0] = -1;
			for (int i = 1; i < m_ColorAttachments.Length; i++)
			{
				m_ColorAttachments[i] = null;
				m_ColorAttachmentIds[i] = 0;
			}
		}

		[Obsolete("Use RTHandles for colorAttachment and depthAttachment")]
		[IDTag(4)]
		public void ConfigureTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment)
		{
			if (WrappersManagerImpl.IsPatched(1598))
			{
				WrappersManagerImpl.GetPatch(1598).__Gen_Wrap_479(this, colorAttachment, depthAttachment);
				return;
			}
			m_DepthAttachmentId = depthAttachment;
			m_DepthAttachment = null;
			ConfigureTarget(colorAttachment);
		}

		[IDTag(1)]
		public void ConfigureTarget(RTHandle colorAttachment, RTHandle depthAttachment)
		{
			if (WrappersManagerImpl.IsPatched(819))
			{
				WrappersManagerImpl.GetPatch(819).__Gen_Wrap_125(this, colorAttachment, depthAttachment);
				return;
			}
			m_DepthAttachment = depthAttachment;
			m_DepthAttachmentId = m_DepthAttachment.nameID;
			ConfigureTarget(colorAttachment);
		}

		[IDTag(5)]
		[Obsolete("Use RTHandles for colorAttachments and depthAttachment")]
		public void ConfigureTarget(RenderTargetIdentifier[] colorAttachments, RenderTargetIdentifier depthAttachment)
		{
			if (WrappersManagerImpl.IsPatched(1600))
			{
				WrappersManagerImpl.GetPatch(1600).__Gen_Wrap_480(this, colorAttachments, depthAttachment);
				return;
			}
			m_UsesRTHandles = false;
			overrideCameraTarget = true;
			uint validColorBufferCount = RenderingUtils.GetValidColorBufferCount(colorAttachments);
			if (validColorBufferCount > SystemInfo.supportedRenderTargetCount)
			{
				Debug.LogError("Trying to set " + validColorBufferCount + " renderTargets, which is more than the maximum supported:" + SystemInfo.supportedRenderTargetCount);
			}
			m_ColorAttachmentIds = colorAttachments;
			m_DepthAttachmentId = depthAttachment;
		}

		[IDTag(2)]
		public void ConfigureTarget(RTHandle[] colorAttachments, RTHandle depthAttachment)
		{
			if (WrappersManagerImpl.IsPatched(1444))
			{
				WrappersManagerImpl.GetPatch(1444).__Gen_Wrap_125(this, colorAttachments, depthAttachment);
				return;
			}
			m_UsesRTHandles = true;
			overrideCameraTarget = true;
			uint validColorBufferCount = RenderingUtils.GetValidColorBufferCount(colorAttachments);
			if (validColorBufferCount > SystemInfo.supportedRenderTargetCount)
			{
				Debug.LogError("Trying to set " + validColorBufferCount + " renderTargets, which is more than the maximum supported:" + SystemInfo.supportedRenderTargetCount);
			}
			m_ColorAttachments = colorAttachments;
			if (m_ColorAttachmentIds.Length != m_ColorAttachments.Length)
			{
				m_ColorAttachmentIds = new RenderTargetIdentifier[m_ColorAttachments.Length];
			}
			for (int i = 0; i < m_ColorAttachmentIds.Length; i++)
			{
				m_ColorAttachmentIds[i] = new RenderTargetIdentifier(colorAttachments[i].nameID, 0);
			}
			m_DepthAttachmentId = depthAttachment.nameID;
			m_DepthAttachment = depthAttachment;
		}

		[IDTag(6)]
		internal void ConfigureTarget(RTHandle[] colorAttachments, RTHandle depthAttachment, GraphicsFormat[] formats)
		{
			if (WrappersManagerImpl.IsPatched(1602))
			{
				WrappersManagerImpl.GetPatch(1602).__Gen_Wrap_282(this, colorAttachments, depthAttachment, formats);
				return;
			}
			ConfigureTarget(colorAttachments, depthAttachment);
			for (int i = 0; i < formats.Length; i++)
			{
				renderTargetFormat[i] = formats[i];
			}
		}

		[IDTag(3)]
		[Obsolete("Use RTHandle for colorAttachment")]
		public void ConfigureTarget(RenderTargetIdentifier colorAttachment)
		{
			if (WrappersManagerImpl.IsPatched(1599))
			{
				WrappersManagerImpl.GetPatch(1599).__Gen_Wrap_478(this, colorAttachment);
				return;
			}
			m_UsesRTHandles = false;
			overrideCameraTarget = true;
			m_ColorAttachmentIds[0] = colorAttachment;
			for (int i = 1; i < m_ColorAttachmentIds.Length; i++)
			{
				m_ColorAttachmentIds[i] = 0;
			}
		}

		[IDTag(0)]
		public void ConfigureTarget(RTHandle colorAttachment)
		{
			if (WrappersManagerImpl.IsPatched(820))
			{
				WrappersManagerImpl.GetPatch(820).__Gen_Wrap_38(this, colorAttachment);
				return;
			}
			m_UsesRTHandles = true;
			overrideCameraTarget = true;
			m_ColorAttachments[0] = colorAttachment;
			m_ColorAttachmentIds[0] = new RenderTargetIdentifier(colorAttachment.nameID, 0);
			for (int i = 1; i < m_ColorAttachments.Length; i++)
			{
				m_ColorAttachments[i] = null;
				m_ColorAttachmentIds[i] = 0;
			}
		}

		[Obsolete("Use RTHandles for colorAttachments")]
		[IDTag(7)]
		public void ConfigureTarget(RenderTargetIdentifier[] colorAttachments)
		{
			if (WrappersManagerImpl.IsPatched(1604))
			{
				WrappersManagerImpl.GetPatch(1604).__Gen_Wrap_38(this, colorAttachments);
			}
			else
			{
				ConfigureTarget(colorAttachments, k_CameraTarget.nameID);
			}
		}

		[IDTag(8)]
		public void ConfigureTarget(RTHandle[] colorAttachments)
		{
			if (WrappersManagerImpl.IsPatched(1605))
			{
				WrappersManagerImpl.GetPatch(1605).__Gen_Wrap_38(this, colorAttachments);
			}
			else
			{
				ConfigureTarget(colorAttachments, k_CameraTarget);
			}
		}

		public void ConfigureClear(ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1606))
			{
				WrappersManagerImpl.GetPatch(1606).__Gen_Wrap_481(this, clearFlag, clearColor);
				return;
			}
			m_ClearFlag = clearFlag;
			m_ClearColor = clearColor;
		}

		public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1607))
			{
				WrappersManagerImpl.GetPatch(1607).__Gen_Wrap_29(this, cmd, ref renderingData);
			}
		}

		public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			if (WrappersManagerImpl.IsPatched(1608))
			{
				WrappersManagerImpl.GetPatch(1608).__Gen_Wrap_467(this, cmd, cameraTextureDescriptor);
			}
		}

		public virtual void OnCameraCleanup(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1581))
			{
				WrappersManagerImpl.GetPatch(1581).__Gen_Wrap_38(this, cmd);
			}
		}

		public virtual void OnFinishCameraStackRendering(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1609))
			{
				WrappersManagerImpl.GetPatch(1609).__Gen_Wrap_38(this, cmd);
			}
		}

		public abstract void Execute(ScriptableRenderContext context, ref RenderingData renderingData);

		internal virtual void RecordRenderGraph(RenderGraph renderGraph, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1610))
			{
				WrappersManagerImpl.GetPatch(1610).__Gen_Wrap_29(this, renderGraph, ref renderingData);
			}
			else
			{
				Debug.LogWarning("RecordRenderGraph is not implemented, the pass " + ToString() + " won't be recorded in the current RenderGraph.");
			}
		}

		[IDTag(1)]
		[Obsolete("Use RTHandles for source and destination")]
		public void Blit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material = null, int passIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(1611))
			{
				WrappersManagerImpl.GetPatch(1611).__Gen_Wrap_484(this, cmd, source, destination, material, passIndex);
				return;
			}
			ScriptableRenderer.SetRenderTarget(cmd, destination, BuiltinRenderTextureType.CameraTarget, clearFlag, clearColor);
			cmd.Blit(source, destination, material, passIndex);
		}

		[IDTag(0)]
		public void Blit(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material = null, int passIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(732))
			{
				WrappersManagerImpl.GetPatch(732).__Gen_Wrap_299(this, cmd, source, destination, material, passIndex);
			}
			else if (material == null)
			{
				Blitter.BlitCameraTexture(cmd, source, destination, 0f, source.rt.filterMode == FilterMode.Bilinear);
			}
			else
			{
				Blitter.BlitCameraTexture(cmd, source, destination, material, passIndex);
			}
		}

		[IDTag(2)]
		public void Blit(CommandBuffer cmd, ref RenderingData data, Material material, int passIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(1614))
			{
				WrappersManagerImpl.GetPatch(1614).__Gen_Wrap_485(this, cmd, ref data, material, passIndex);
				return;
			}
			ScriptableRenderer renderer = data.cameraData.renderer;
			Blit(cmd, renderer.cameraColorTargetHandle, renderer.GetCameraColorFrontBuffer(cmd), material, passIndex);
			renderer.SwapColorBuffer(cmd);
		}

		[IDTag(3)]
		public void Blit(CommandBuffer cmd, ref RenderingData data, RTHandle source, Material material, int passIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(1617))
			{
				WrappersManagerImpl.GetPatch(1617).__Gen_Wrap_486(this, cmd, ref data, source, material, passIndex);
				return;
			}
			ScriptableRenderer renderer = data.cameraData.renderer;
			Blit(cmd, source, renderer.cameraColorTargetHandle, material, passIndex);
		}

		[IDTag(1)]
		public DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			if (WrappersManagerImpl.IsPatched(715))
			{
				return WrappersManagerImpl.GetPatch(715).__Gen_Wrap_291(this, shaderTagId, ref renderingData, sortingCriteria);
			}
			return RenderingUtils.CreateDrawingSettings(shaderTagId, ref renderingData, sortingCriteria);
		}

		[IDTag(0)]
		public DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			if (WrappersManagerImpl.IsPatched(221))
			{
				return WrappersManagerImpl.GetPatch(221).__Gen_Wrap_70(this, shaderTagIdList, ref renderingData, sortingCriteria);
			}
			return RenderingUtils.CreateDrawingSettings(shaderTagIdList, ref renderingData, sortingCriteria);
		}

		public static bool operator <(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
		{
			if (WrappersManagerImpl.IsPatched(1618))
			{
				return WrappersManagerImpl.GetPatch(1618).__Gen_Wrap_129(lhs, rhs);
			}
			return lhs.renderPassEvent < rhs.renderPassEvent;
		}

		public static bool operator >(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
		{
			if (WrappersManagerImpl.IsPatched(1619))
			{
				return WrappersManagerImpl.GetPatch(1619).__Gen_Wrap_129(lhs, rhs);
			}
			return lhs.renderPassEvent > rhs.renderPassEvent;
		}

		internal static int GetRenderPassEventRange(RenderPassEvent renderPassEvent)
		{
			if (WrappersManagerImpl.IsPatched(1620))
			{
				return WrappersManagerImpl.GetPatch(1620).__Gen_Wrap_487(renderPassEvent);
			}
			int num = RenderPassEventsEnumValues.values.Length;
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				if (RenderPassEventsEnumValues.values[num2] == (int)renderPassEvent)
				{
					break;
				}
				num2++;
			}
			if (num2 >= num)
			{
				Debug.LogError("GetRenderPassEventRange: invalid renderPassEvent value cannot be found in the RenderPassEvent enumeration");
				return 0;
			}
			if (num2 + 1 >= num)
			{
				return 50;
			}
			return (int)(RenderPassEventsEnumValues.values[num2 + 1] - renderPassEvent);
		}
	}
}
