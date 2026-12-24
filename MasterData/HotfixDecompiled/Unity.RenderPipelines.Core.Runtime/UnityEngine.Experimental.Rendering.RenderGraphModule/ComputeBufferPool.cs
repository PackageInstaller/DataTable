namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class ComputeBufferPool : RenderGraphResourcePool<ComputeBuffer>
	{
		protected override void ReleaseInternalResource(ComputeBuffer res)
		{
			if (WrappersManagerImpl.IsPatched(411))
			{
				WrappersManagerImpl.GetPatch(411).__Gen_Wrap_7(this, res);
			}
			else
			{
				res.Release();
			}
		}

		protected override string GetResourceName(ComputeBuffer res)
		{
			if (WrappersManagerImpl.IsPatched(412))
			{
				return WrappersManagerImpl.GetPatch(412).__Gen_Wrap_158(this, res);
			}
			return "ComputeBufferNameNotAvailable";
		}

		protected override long GetResourceSize(ComputeBuffer res)
		{
			if (WrappersManagerImpl.IsPatched(413))
			{
				return WrappersManagerImpl.GetPatch(413).__Gen_Wrap_167(this, res);
			}
			return res.count * res.stride;
		}

		protected override string GetResourceTypeName()
		{
			if (WrappersManagerImpl.IsPatched(414))
			{
				return WrappersManagerImpl.GetPatch(414).__Gen_Wrap_70(this);
			}
			return "ComputeBuffer";
		}

		protected override int GetSortIndex(ComputeBuffer res)
		{
			if (WrappersManagerImpl.IsPatched(415))
			{
				return WrappersManagerImpl.GetPatch(415).__Gen_Wrap_106(this, res);
			}
			return res.GetHashCode();
		}

		public override void PurgeUnusedResources(int currentFrameIndex)
		{
			if (WrappersManagerImpl.IsPatched(416))
			{
				WrappersManagerImpl.GetPatch(416).__Gen_Wrap_53(this, currentFrameIndex);
				return;
			}
			RenderGraphResourcePool<ComputeBuffer>.s_CurrentFrameIndex = currentFrameIndex;
			m_RemoveList.Clear();
			foreach (KeyValuePair<int, SortedList<int, (ComputeBuffer, int)>> item in m_ResourcePool)
			{
				SortedList<int, (ComputeBuffer, int)> value = item.Value;
				IList<int> keys = value.Keys;
				IList<(ComputeBuffer, int)> values = value.Values;
				for (int i = 0; i < value.Count; i++)
				{
					(ComputeBuffer, int) tuple = values[i];
					if (RenderGraphResourcePool<ComputeBuffer>.ShouldReleaseResource(tuple.Item2, RenderGraphResourcePool<ComputeBuffer>.s_CurrentFrameIndex))
					{
						tuple.Item1.Release();
						m_RemoveList.Add(keys[i]);
					}
				}
				foreach (int remove in m_RemoveList)
				{
					value.Remove(remove);
				}
			}
		}
	}
}
