namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[DebuggerDisplay("ComputeBuffer ({handle.index})")]
	public struct ComputeBufferHandle
	{
		private static ComputeBufferHandle s_NullHandle;

		internal ResourceHandle handle;

		public static ComputeBufferHandle nullHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(397))
				{
					return WrappersManagerImpl.GetPatch(397).__Gen_Wrap_160();
				}
				return s_NullHandle;
			}
		}

		internal ComputeBufferHandle(int handle, bool shared = false)
		{
			this.handle = new ResourceHandle(handle, RenderGraphResourceType.ComputeBuffer, shared);
		}

		public static implicit operator ComputeBuffer(ComputeBufferHandle buffer)
		{
			if (WrappersManagerImpl.IsPatched(398))
			{
				return WrappersManagerImpl.GetPatch(398).__Gen_Wrap_165(buffer);
			}
			if (!buffer.IsValid())
			{
				return null;
			}
			return RenderGraphResourceRegistry.current.GetComputeBuffer(in buffer);
		}

		public bool IsValid()
		{
			if (WrappersManagerImpl.IsPatched(399))
			{
				return WrappersManagerImpl.GetPatch(399).__Gen_Wrap_161(ref this);
			}
			return handle.IsValid();
		}
	}
}
