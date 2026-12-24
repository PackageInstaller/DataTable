namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawCallChunk : DecalChunk
	{
		public NativeArray<float4x4> decalToWorlds;

		public NativeArray<float4x4> normalToDecals;

		public NativeArray<float> renderingLayerMasks;

		public NativeArray<DecalSubDrawCall> subCalls;

		public NativeArray<int> subCallCounts;

		public int subCallCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1454))
				{
					return WrappersManagerImpl.GetPatch(1454).__Gen_Wrap_12(this);
				}
				return subCallCounts[0];
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1501))
				{
					WrappersManagerImpl.GetPatch(1501).__Gen_Wrap_14(this, value);
				}
				else
				{
					subCallCounts[0] = value;
				}
			}
		}

		public override void RemoveAtSwapBack(int entityIndex)
		{
			if (WrappersManagerImpl.IsPatched(1502))
			{
				WrappersManagerImpl.GetPatch(1502).__Gen_Wrap_14(this, entityIndex);
				return;
			}
			RemoveAtSwapBack(ref decalToWorlds, entityIndex, count);
			RemoveAtSwapBack(ref normalToDecals, entityIndex, count);
			RemoveAtSwapBack(ref renderingLayerMasks, entityIndex, count);
			RemoveAtSwapBack(ref subCalls, entityIndex, count);
			count--;
		}

		public override void SetCapacity(int newCapacity)
		{
			if (WrappersManagerImpl.IsPatched(1503))
			{
				WrappersManagerImpl.GetPatch(1503).__Gen_Wrap_14(this, newCapacity);
				return;
			}
			ArrayExtensions.ResizeArray(ref decalToWorlds, newCapacity);
			ArrayExtensions.ResizeArray(ref normalToDecals, newCapacity);
			ArrayExtensions.ResizeArray(ref renderingLayerMasks, newCapacity);
			ArrayExtensions.ResizeArray(ref subCalls, newCapacity);
			capacity = newCapacity;
		}

		public override void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1505))
			{
				WrappersManagerImpl.GetPatch(1505).__Gen_Wrap_1(this);
				return;
			}
			subCallCounts.Dispose();
			if (capacity != 0)
			{
				decalToWorlds.Dispose();
				normalToDecals.Dispose();
				renderingLayerMasks.Dispose();
				subCalls.Dispose();
				count = 0;
				capacity = 0;
			}
		}

		public void <>iFixBaseProxy_Dispose()
		{
			base.Dispose();
		}
	}
}
