namespace UnityEngine.Rendering.Universal
{
	internal class DecalEntityChunk : DecalChunk
	{
		public Material material;

		public NativeArray<DecalEntity> decalEntities;

		public DecalProjector[] decalProjectors;

		public TransformAccessArray transformAccessArray;

		public override void Push()
		{
			if (WrappersManagerImpl.IsPatched(1523))
			{
				WrappersManagerImpl.GetPatch(1523).__Gen_Wrap_1(this);
			}
			else
			{
				count++;
			}
		}

		public override void RemoveAtSwapBack(int entityIndex)
		{
			if (WrappersManagerImpl.IsPatched(1524))
			{
				WrappersManagerImpl.GetPatch(1524).__Gen_Wrap_14(this, entityIndex);
				return;
			}
			RemoveAtSwapBack(ref decalEntities, entityIndex, count);
			RemoveAtSwapBack(ref decalProjectors, entityIndex, count);
			transformAccessArray.RemoveAtSwapBack(entityIndex);
			count--;
		}

		public override void SetCapacity(int newCapacity)
		{
			if (WrappersManagerImpl.IsPatched(1525))
			{
				WrappersManagerImpl.GetPatch(1525).__Gen_Wrap_14(this, newCapacity);
				return;
			}
			ArrayExtensions.ResizeArray(ref decalEntities, newCapacity);
			ResizeNativeArray(ref transformAccessArray, decalProjectors, newCapacity);
			ArrayExtensions.ResizeArray(ref decalProjectors, newCapacity);
			capacity = newCapacity;
		}

		public override void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1526))
			{
				WrappersManagerImpl.GetPatch(1526).__Gen_Wrap_1(this);
			}
			else if (capacity != 0)
			{
				decalEntities.Dispose();
				transformAccessArray.Dispose();
				decalProjectors = null;
				count = 0;
				capacity = 0;
			}
		}

		public void <>iFixBaseProxy_Push()
		{
			base.Push();
		}

		public void <>iFixBaseProxy_Dispose()
		{
			base.Dispose();
		}
	}
}
