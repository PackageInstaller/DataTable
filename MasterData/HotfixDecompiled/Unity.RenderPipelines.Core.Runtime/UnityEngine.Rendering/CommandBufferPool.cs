namespace UnityEngine.Rendering
{
	public static class CommandBufferPool
	{
		private static ObjectPool<CommandBuffer> s_BufferPool = new ObjectPool<CommandBuffer>(null, (CommandBuffer x) =>
		{
			x.Clear();
		});

		[IDTag(1)]
		public static CommandBuffer Get()
		{
			if (WrappersManagerImpl.IsPatched(482))
			{
				return WrappersManagerImpl.GetPatch(482).__Gen_Wrap_192();
			}
			CommandBuffer commandBuffer = s_BufferPool.Get();
			commandBuffer.name = "";
			return commandBuffer;
		}

		[IDTag(0)]
		public static CommandBuffer Get(string name)
		{
			if (WrappersManagerImpl.IsPatched(203))
			{
				return WrappersManagerImpl.GetPatch(203).__Gen_Wrap_96(name);
			}
			CommandBuffer commandBuffer = s_BufferPool.Get();
			commandBuffer.name = name;
			return commandBuffer;
		}

		public static void Release(CommandBuffer buffer)
		{
			if (WrappersManagerImpl.IsPatched(205))
			{
				WrappersManagerImpl.GetPatch(205).__Gen_Wrap_12(buffer);
			}
			else
			{
				s_BufferPool.Release(buffer);
			}
		}
	}
}
