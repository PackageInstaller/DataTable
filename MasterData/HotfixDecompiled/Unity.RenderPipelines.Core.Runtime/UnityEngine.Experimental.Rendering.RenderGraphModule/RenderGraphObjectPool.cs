namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public sealed class RenderGraphObjectPool
	{
		private abstract class SharedObjectPoolBase
		{
			protected static List<SharedObjectPoolBase> s_AllocatedPools = new List<SharedObjectPoolBase>();

			protected abstract void Clear();

			public static void ClearAll()
			{
				if (WrappersManagerImpl.IsPatched(264))
				{
					WrappersManagerImpl.GetPatch(264).__Gen_Wrap_36();
					return;
				}
				foreach (SharedObjectPoolBase s_AllocatedPool in s_AllocatedPools)
				{
					s_AllocatedPool.Clear();
				}
			}
		}

		private class SharedObjectPool<T> : SharedObjectPoolBase where T : new()
		{
			private Stack<T> m_Pool = new Stack<T>();

			private static readonly Lazy<SharedObjectPool<T>> s_Instance = new Lazy<SharedObjectPool<T>>(AllocatePool);

			public static SharedObjectPool<T> sharedPool => s_Instance.Value;

			public T Get()
			{
				if (m_Pool.Count != 0)
				{
					return m_Pool.Pop();
				}
				return new T();
			}

			public void Release(T value)
			{
				m_Pool.Push(value);
			}

			private static SharedObjectPool<T> AllocatePool()
			{
				SharedObjectPool<T> sharedObjectPool = new SharedObjectPool<T>();
				SharedObjectPoolBase.s_AllocatedPools.Add(sharedObjectPool);
				return sharedObjectPool;
			}

			protected override void Clear()
			{
				m_Pool.Clear();
			}
		}

		private Dictionary<(Type, int), Stack<object>> m_ArrayPool = new Dictionary<(Type, int), Stack<object>>();

		private List<(object, (Type, int))> m_AllocatedArrays = new List<(object, (Type, int))>();

		private List<MaterialPropertyBlock> m_AllocatedMaterialPropertyBlocks = new List<MaterialPropertyBlock>();

		internal RenderGraphObjectPool()
		{
		}

		public T[] GetTempArray<T>(int size)
		{
			if (!m_ArrayPool.TryGetValue((typeof(T), size), out var value))
			{
				value = new Stack<object>();
				m_ArrayPool.Add((typeof(T), size), value);
			}
			T[] array = ((value.Count > 0) ? ((T[])value.Pop()) : new T[size]);
			m_AllocatedArrays.Add((array, (typeof(T), size)));
			return array;
		}

		public MaterialPropertyBlock GetTempMaterialPropertyBlock()
		{
			if (WrappersManagerImpl.IsPatched(391))
			{
				return WrappersManagerImpl.GetPatch(391).__Gen_Wrap_159(this);
			}
			MaterialPropertyBlock materialPropertyBlock = SharedObjectPool<MaterialPropertyBlock>.sharedPool.Get();
			materialPropertyBlock.Clear();
			m_AllocatedMaterialPropertyBlocks.Add(materialPropertyBlock);
			return materialPropertyBlock;
		}

		internal void ReleaseAllTempAlloc()
		{
			if (WrappersManagerImpl.IsPatched(206))
			{
				WrappersManagerImpl.GetPatch(206).__Gen_Wrap_12(this);
				return;
			}
			foreach (var allocatedArray in m_AllocatedArrays)
			{
				m_ArrayPool.TryGetValue(allocatedArray.Item2, out var value);
				value.Push(allocatedArray.Item1);
			}
			m_AllocatedArrays.Clear();
			foreach (MaterialPropertyBlock allocatedMaterialPropertyBlock in m_AllocatedMaterialPropertyBlocks)
			{
				SharedObjectPool<MaterialPropertyBlock>.sharedPool.Release(allocatedMaterialPropertyBlock);
			}
			m_AllocatedMaterialPropertyBlocks.Clear();
		}

		internal T Get<T>() where T : new()
		{
			return SharedObjectPool<T>.sharedPool.Get();
		}

		internal void Release<T>(T value) where T : new()
		{
			SharedObjectPool<T>.sharedPool.Release(value);
		}

		internal void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(263))
			{
				WrappersManagerImpl.GetPatch(263).__Gen_Wrap_12(this);
				return;
			}
			m_AllocatedArrays.Clear();
			m_AllocatedMaterialPropertyBlocks.Clear();
			m_ArrayPool.Clear();
			SharedObjectPoolBase.ClearAll();
		}
	}
}
