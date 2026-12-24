namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[DebuggerDisplay("RendererList ({handle})")]
	public struct RendererListHandle
	{
		private bool m_IsValid;

		internal int handle { get; private set; }

		internal RendererListHandle(int handle)
		{
			this.handle = handle;
			m_IsValid = true;
		}

		[IDTag(0)]
		public static implicit operator int(RendererListHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(128))
			{
				return WrappersManagerImpl.GetPatch(128).__Gen_Wrap_56(handle);
			}
			return handle.handle;
		}

		[IDTag(1)]
		public static implicit operator RendererList(RendererListHandle rendererList)
		{
			if (WrappersManagerImpl.IsPatched(424))
			{
				return WrappersManagerImpl.GetPatch(424).__Gen_Wrap_172(rendererList);
			}
			if (!rendererList.IsValid())
			{
				return RendererList.nullRendererList;
			}
			return RenderGraphResourceRegistry.current.GetRendererList(in rendererList);
		}

		public bool IsValid()
		{
			if (WrappersManagerImpl.IsPatched(135))
			{
				return WrappersManagerImpl.GetPatch(135).__Gen_Wrap_58(ref this);
			}
			return m_IsValid;
		}
	}
}
