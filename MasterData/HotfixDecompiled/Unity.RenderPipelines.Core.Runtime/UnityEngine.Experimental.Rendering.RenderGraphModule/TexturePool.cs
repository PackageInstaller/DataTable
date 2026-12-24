namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class TexturePool : RenderGraphResourcePool<RTHandle>
	{
		protected override void ReleaseInternalResource(RTHandle res)
		{
			if (WrappersManagerImpl.IsPatched(458))
			{
				WrappersManagerImpl.GetPatch(458).__Gen_Wrap_7(this, res);
			}
			else
			{
				res.Release();
			}
		}

		protected override string GetResourceName(RTHandle res)
		{
			if (WrappersManagerImpl.IsPatched(459))
			{
				return WrappersManagerImpl.GetPatch(459).__Gen_Wrap_158(this, res);
			}
			return res.rt.name;
		}

		protected override long GetResourceSize(RTHandle res)
		{
			if (WrappersManagerImpl.IsPatched(460))
			{
				return WrappersManagerImpl.GetPatch(460).__Gen_Wrap_167(this, res);
			}
			return Profiler.GetRuntimeMemorySizeLong(res.rt);
		}

		protected override string GetResourceTypeName()
		{
			if (WrappersManagerImpl.IsPatched(461))
			{
				return WrappersManagerImpl.GetPatch(461).__Gen_Wrap_70(this);
			}
			return "Texture";
		}

		protected override int GetSortIndex(RTHandle res)
		{
			if (WrappersManagerImpl.IsPatched(462))
			{
				return WrappersManagerImpl.GetPatch(462).__Gen_Wrap_106(this, res);
			}
			return res.GetInstanceID();
		}

		public override void PurgeUnusedResources(int currentFrameIndex)
		{
			if (WrappersManagerImpl.IsPatched(464))
			{
				WrappersManagerImpl.GetPatch(464).__Gen_Wrap_53(this, currentFrameIndex);
				return;
			}
			RenderGraphResourcePool<RTHandle>.s_CurrentFrameIndex = currentFrameIndex;
			m_RemoveList.Clear();
			foreach (KeyValuePair<int, SortedList<int, (RTHandle, int)>> item in m_ResourcePool)
			{
				SortedList<int, (RTHandle, int)> value = item.Value;
				IList<int> keys = value.Keys;
				IList<(RTHandle, int)> values = value.Values;
				for (int i = 0; i < value.Count; i++)
				{
					(RTHandle, int) tuple = values[i];
					if (RenderGraphResourcePool<RTHandle>.ShouldReleaseResource(tuple.Item2, RenderGraphResourcePool<RTHandle>.s_CurrentFrameIndex))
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
