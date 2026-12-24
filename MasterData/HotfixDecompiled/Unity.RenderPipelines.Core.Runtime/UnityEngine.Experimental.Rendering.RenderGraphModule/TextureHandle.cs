namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[DebuggerDisplay("Texture ({handle.index})")]
	public struct TextureHandle
	{
		private static TextureHandle s_NullHandle;

		internal ResourceHandle handle;

		public static TextureHandle nullHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(142))
				{
					return WrappersManagerImpl.GetPatch(142).__Gen_Wrap_64();
				}
				return s_NullHandle;
			}
		}

		internal TextureHandle(int handle, bool shared = false)
		{
			this.handle = new ResourceHandle(handle, RenderGraphResourceType.Texture, shared);
		}

		[IDTag(0)]
		public static implicit operator RenderTargetIdentifier(TextureHandle texture)
		{
			if (WrappersManagerImpl.IsPatched(426))
			{
				return WrappersManagerImpl.GetPatch(426).__Gen_Wrap_173(texture);
			}
			if (!texture.IsValid())
			{
				return default;
			}
			return RenderGraphResourceRegistry.current.GetTexture(in texture);
		}

		[IDTag(1)]
		public static implicit operator Texture(TextureHandle texture)
		{
			if (WrappersManagerImpl.IsPatched(427))
			{
				return WrappersManagerImpl.GetPatch(427).__Gen_Wrap_175(texture);
			}
			return texture.IsValid() ? RenderGraphResourceRegistry.current.GetTexture(in texture) : null;
		}

		[IDTag(2)]
		public static implicit operator RenderTexture(TextureHandle texture)
		{
			if (WrappersManagerImpl.IsPatched(429))
			{
				return WrappersManagerImpl.GetPatch(429).__Gen_Wrap_176(texture);
			}
			return texture.IsValid() ? RenderGraphResourceRegistry.current.GetTexture(in texture) : null;
		}

		[IDTag(3)]
		public static implicit operator RTHandle(TextureHandle texture)
		{
			if (WrappersManagerImpl.IsPatched(431))
			{
				return WrappersManagerImpl.GetPatch(431).__Gen_Wrap_177(texture);
			}
			if (!texture.IsValid())
			{
				return null;
			}
			return RenderGraphResourceRegistry.current.GetTexture(in texture);
		}

		public bool IsValid()
		{
			if (WrappersManagerImpl.IsPatched(151))
			{
				return WrappersManagerImpl.GetPatch(151).__Gen_Wrap_68(ref this);
			}
			return handle.IsValid();
		}
	}
}
