namespace UnityEngine.Rendering.Universal
{
	internal abstract class DecalChunk : IDisposable
	{
		public int count { get; protected set; }

		public int capacity { get; protected set; }

		public JobHandle currentJobHandle { get; set; }

		public virtual void Push()
		{
			if (WrappersManagerImpl.IsPatched(1497))
			{
				WrappersManagerImpl.GetPatch(1497).__Gen_Wrap_1(this);
			}
			else
			{
				count++;
			}
		}

		public abstract void RemoveAtSwapBack(int index);

		public abstract void SetCapacity(int capacity);

		public virtual void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1499))
			{
				WrappersManagerImpl.GetPatch(1499).__Gen_Wrap_1(this);
			}
		}

		protected void ResizeNativeArray(ref TransformAccessArray array, DecalProjector[] decalProjectors, int capacity)
		{
			if (WrappersManagerImpl.IsPatched(1500))
			{
				WrappersManagerImpl.GetPatch(1500).__Gen_Wrap_453(this, ref array, decalProjectors, capacity);
				return;
			}
			TransformAccessArray transformAccessArray = new TransformAccessArray(capacity);
			if (array.isCreated)
			{
				for (int i = 0; i < array.length; i++)
				{
					transformAccessArray.Add(decalProjectors[i].transform);
				}
				array.Dispose();
			}
			array = transformAccessArray;
		}

		protected void RemoveAtSwapBack<T>(ref NativeArray<T> array, int index, int count) where T : struct
		{
			array[index] = array[count - 1];
		}

		protected void RemoveAtSwapBack<T>(ref T[] array, int index, int count)
		{
			array[index] = array[count - 1];
		}
	}
}
