namespace UnityEngine.Rendering
{
	public class RTHandle
	{
		internal RTHandleSystem m_Owner;

		internal RenderTexture m_RT;

		internal Texture m_ExternalTexture;

		internal RenderTargetIdentifier m_NameID;

		internal bool m_EnableMSAA;

		internal bool m_EnableRandomWrite;

		internal bool m_EnableHWDynamicScale;

		internal string m_Name;

		internal bool m_UseCustomHandleScales;

		internal RTHandleProperties m_CustomHandleProperties;

		internal ScaleFunc scaleFunc;

		public Vector2 scaleFactor { get; internal set; }

		public bool useScaling { get; internal set; }

		public Vector2Int referenceSize { get; internal set; }

		public RTHandleProperties rtHandleProperties
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(189))
				{
					return WrappersManagerImpl.GetPatch(189).__Gen_Wrap_83(this);
				}
				if (!m_UseCustomHandleScales)
				{
					return m_Owner.rtHandleProperties;
				}
				return m_CustomHandleProperties;
			}
		}

		public RenderTexture rt
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(194))
				{
					return WrappersManagerImpl.GetPatch(194).__Gen_Wrap_85(this);
				}
				return m_RT;
			}
		}

		public RenderTargetIdentifier nameID
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(183))
				{
					return WrappersManagerImpl.GetPatch(183).__Gen_Wrap_80(this);
				}
				return m_NameID;
			}
		}

		public string name
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(435))
				{
					return WrappersManagerImpl.GetPatch(435).__Gen_Wrap_70(this);
				}
				return m_Name;
			}
		}

		public bool isMSAAEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1332))
				{
					return WrappersManagerImpl.GetPatch(1332).__Gen_Wrap_17(this);
				}
				return m_EnableMSAA;
			}
		}

		public void SetCustomHandleProperties(in RTHandleProperties properties)
		{
			if (WrappersManagerImpl.IsPatched(1330))
			{
				WrappersManagerImpl.GetPatch(1330).__Gen_Wrap_440(this, ref properties);
				return;
			}
			m_UseCustomHandleScales = true;
			m_CustomHandleProperties = properties;
		}

		public void ClearCustomHandleProperties()
		{
			if (WrappersManagerImpl.IsPatched(1331))
			{
				WrappersManagerImpl.GetPatch(1331).__Gen_Wrap_12(this);
			}
			else
			{
				m_UseCustomHandleScales = false;
			}
		}

		internal RTHandle(RTHandleSystem owner)
		{
			m_Owner = owner;
		}

		[IDTag(0)]
		public static implicit operator RenderTargetIdentifier(RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(182))
			{
				return WrappersManagerImpl.GetPatch(182).__Gen_Wrap_80(handle);
			}
			return handle?.nameID ?? default(RenderTargetIdentifier);
		}

		[IDTag(1)]
		public static implicit operator Texture(RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(428))
			{
				return WrappersManagerImpl.GetPatch(428).__Gen_Wrap_174(handle);
			}
			if (handle == null)
			{
				return null;
			}
			if (!(handle.rt != null))
			{
				return handle.m_ExternalTexture;
			}
			return handle.rt;
		}

		[IDTag(2)]
		public static implicit operator RenderTexture(RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(430))
			{
				return WrappersManagerImpl.GetPatch(430).__Gen_Wrap_85(handle);
			}
			return handle?.rt;
		}

		internal void SetRenderTexture(RenderTexture rt)
		{
			if (WrappersManagerImpl.IsPatched(445))
			{
				WrappersManagerImpl.GetPatch(445).__Gen_Wrap_7(this, rt);
				return;
			}
			m_RT = rt;
			m_ExternalTexture = null;
			m_NameID = new RenderTargetIdentifier(rt);
		}

		[IDTag(1)]
		internal void SetTexture(Texture tex)
		{
			if (WrappersManagerImpl.IsPatched(1333))
			{
				WrappersManagerImpl.GetPatch(1333).__Gen_Wrap_7(this, tex);
				return;
			}
			m_RT = null;
			m_ExternalTexture = tex;
			m_NameID = new RenderTargetIdentifier(tex);
		}

		[IDTag(0)]
		internal void SetTexture(RenderTargetIdentifier tex)
		{
			if (WrappersManagerImpl.IsPatched(279))
			{
				WrappersManagerImpl.GetPatch(279).__Gen_Wrap_111(this, tex);
				return;
			}
			m_RT = null;
			m_ExternalTexture = null;
			m_NameID = tex;
		}

		public int GetInstanceID()
		{
			if (WrappersManagerImpl.IsPatched(463))
			{
				return WrappersManagerImpl.GetPatch(463).__Gen_Wrap_18(this);
			}
			if (m_RT != null)
			{
				return m_RT.GetInstanceID();
			}
			if (m_ExternalTexture != null)
			{
				return m_ExternalTexture.GetInstanceID();
			}
			return m_NameID.GetHashCode();
		}

		public void Release()
		{
			if (WrappersManagerImpl.IsPatched(260))
			{
				WrappersManagerImpl.GetPatch(260).__Gen_Wrap_12(this);
				return;
			}
			m_Owner.Remove(this);
			CoreUtils.Destroy(m_RT);
			m_NameID = BuiltinRenderTextureType.None;
			m_RT = null;
			m_ExternalTexture = null;
		}

		[IDTag(0)]
		public Vector2Int GetScaledSize(Vector2Int refSize)
		{
			if (WrappersManagerImpl.IsPatched(191))
			{
				return WrappersManagerImpl.GetPatch(191).__Gen_Wrap_84(this, refSize);
			}
			if (!useScaling)
			{
				return refSize;
			}
			if (scaleFunc != null)
			{
				return scaleFunc(refSize);
			}
			return new Vector2Int(Mathf.RoundToInt(scaleFactor.x * (float)refSize.x), Mathf.RoundToInt(scaleFactor.y * (float)refSize.y));
		}

		[IDTag(1)]
		public Vector2Int GetScaledSize()
		{
			if (WrappersManagerImpl.IsPatched(1334))
			{
				return WrappersManagerImpl.GetPatch(1334).__Gen_Wrap_218(this);
			}
			if (!useScaling)
			{
				return referenceSize;
			}
			if (scaleFunc != null)
			{
				return scaleFunc(referenceSize);
			}
			return new Vector2Int(Mathf.RoundToInt(scaleFactor.x * (float)referenceSize.x), Mathf.RoundToInt(scaleFactor.y * (float)referenceSize.y));
		}

		public void SwitchToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = FastMemoryFlags.SpillTop, bool copyContents = false)
		{
			if (WrappersManagerImpl.IsPatched(421))
			{
				WrappersManagerImpl.GetPatch(421).__Gen_Wrap_171(this, cmd, residencyFraction, flags, copyContents);
				return;
			}
			residencyFraction = Mathf.Clamp01(residencyFraction);
			cmd.SwitchIntoFastMemory(m_RT, flags, residencyFraction, copyContents);
		}

		public void CopyToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = FastMemoryFlags.SpillTop)
		{
			if (WrappersManagerImpl.IsPatched(1335))
			{
				WrappersManagerImpl.GetPatch(1335).__Gen_Wrap_441(this, cmd, residencyFraction, flags);
			}
			else
			{
				SwitchToFastMemory(cmd, residencyFraction, flags, copyContents: true);
			}
		}

		public void SwitchOutFastMemory(CommandBuffer cmd, bool copyContents = true)
		{
			if (WrappersManagerImpl.IsPatched(1336))
			{
				WrappersManagerImpl.GetPatch(1336).__Gen_Wrap_14(this, cmd, copyContents);
			}
			else
			{
				cmd.SwitchOutOfFastMemory(m_RT, copyContents);
			}
		}
	}
}
