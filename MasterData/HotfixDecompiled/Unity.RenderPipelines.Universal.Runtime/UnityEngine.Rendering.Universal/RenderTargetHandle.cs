namespace UnityEngine.Rendering.Universal
{
	[Obsolete("Deprecated in favor of RTHandle")]
	public struct RenderTargetHandle
	{
		public static readonly RenderTargetHandle CameraTarget = new RenderTargetHandle
		{
			id = -1
		};

		public int id { get; set; }

		private RenderTargetIdentifier rtid { get; set; }

		public RenderTargetHandle(RenderTargetIdentifier renderTargetIdentifier)
		{
			id = -2;
			rtid = renderTargetIdentifier;
		}

		public RenderTargetHandle(RTHandle rtHandle)
		{
			if (rtHandle.nameID == BuiltinRenderTextureType.CameraTarget)
			{
				id = -1;
			}
			else if (rtHandle.name.Length == 0)
			{
				id = -2;
			}
			else
			{
				id = Shader.PropertyToID(rtHandle.name);
			}
			rtid = rtHandle.nameID;
			if (rtHandle.rt != null && id != rtid)
			{
				id = -2;
			}
		}

		internal static RenderTargetHandle GetCameraTarget(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2217))
			{
				return WrappersManagerImpl.GetPatch(2217).__Gen_Wrap_715(ref cameraData);
			}
			return CameraTarget;
		}

		[IDTag(0)]
		public void Init(string shaderProperty)
		{
			if (WrappersManagerImpl.IsPatched(2218))
			{
				WrappersManagerImpl.GetPatch(2218).__Gen_Wrap_716(ref this, shaderProperty);
			}
			else
			{
				id = Shader.PropertyToID(shaderProperty);
			}
		}

		[IDTag(1)]
		public void Init(RenderTargetIdentifier renderTargetIdentifier)
		{
			if (WrappersManagerImpl.IsPatched(2220))
			{
				WrappersManagerImpl.GetPatch(2220).__Gen_Wrap_717(ref this, renderTargetIdentifier);
				return;
			}
			id = -2;
			rtid = renderTargetIdentifier;
		}

		public RenderTargetIdentifier Identifier()
		{
			if (WrappersManagerImpl.IsPatched(2222))
			{
				return WrappersManagerImpl.GetPatch(2222).__Gen_Wrap_718(ref this);
			}
			if (id == -1)
			{
				return BuiltinRenderTextureType.CameraTarget;
			}
			if (id == -2)
			{
				return rtid;
			}
			return new RenderTargetIdentifier(id, 0, CubemapFace.Unknown, -1);
		}

		public bool HasInternalRenderTargetId()
		{
			if (WrappersManagerImpl.IsPatched(2225))
			{
				return WrappersManagerImpl.GetPatch(2225).__Gen_Wrap_719(ref this);
			}
			return id == -2;
		}

		[IDTag(0)]
		public bool Equals(RenderTargetHandle other)
		{
			if (WrappersManagerImpl.IsPatched(2226))
			{
				return WrappersManagerImpl.GetPatch(2226).__Gen_Wrap_720(ref this, other);
			}
			if (id == -2 || other.id == -2)
			{
				return Identifier() == other.Identifier();
			}
			return id == other.id;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(2227))
			{
				return WrappersManagerImpl.GetPatch(2227).__Gen_Wrap_721(ref this, obj);
			}
			if (obj == null)
			{
				return false;
			}
			if (obj is RenderTargetHandle)
			{
				return Equals((RenderTargetHandle)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(2228))
			{
				return WrappersManagerImpl.GetPatch(2228).__Gen_Wrap_722(ref this);
			}
			return id;
		}

		public static bool operator ==(RenderTargetHandle c1, RenderTargetHandle c2)
		{
			if (WrappersManagerImpl.IsPatched(2229))
			{
				return WrappersManagerImpl.GetPatch(2229).__Gen_Wrap_723(c1, c2);
			}
			return c1.Equals(c2);
		}

		public static bool operator !=(RenderTargetHandle c1, RenderTargetHandle c2)
		{
			if (WrappersManagerImpl.IsPatched(2230))
			{
				return WrappersManagerImpl.GetPatch(2230).__Gen_Wrap_723(c1, c2);
			}
			return !c1.Equals(c2);
		}

		public bool <>iFixBaseProxy_Equals(object P0)
		{
			return base.Equals(P0);
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
