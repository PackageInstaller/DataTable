namespace UnityEngine.Rendering.Universal
{
	internal class DecalEntityIndexer
	{
		public struct DecalEntityItem
		{
			public int chunkIndex;

			public int arrayIndex;

			public int version;
		}

		private List<DecalEntityItem> m_Entities = new List<DecalEntityItem>();

		private Queue<int> m_FreeIndices = new Queue<int>();

		public bool IsValid(DecalEntity decalEntity)
		{
			if (WrappersManagerImpl.IsPatched(1516))
			{
				return WrappersManagerImpl.GetPatch(1516).__Gen_Wrap_457(this, decalEntity);
			}
			if (m_Entities.Count <= decalEntity.index)
			{
				return false;
			}
			return m_Entities[decalEntity.index].version == decalEntity.version;
		}

		public DecalEntity CreateDecalEntity(int arrayIndex, int chunkIndex)
		{
			if (WrappersManagerImpl.IsPatched(1517))
			{
				return WrappersManagerImpl.GetPatch(1517).__Gen_Wrap_458(this, arrayIndex, chunkIndex);
			}
			if (m_FreeIndices.Count != 0)
			{
				int index = m_FreeIndices.Dequeue();
				int version = m_Entities[index].version + 1;
				m_Entities[index] = new DecalEntityItem
				{
					arrayIndex = arrayIndex,
					chunkIndex = chunkIndex,
					version = version
				};
				return new DecalEntity
				{
					index = index,
					version = version
				};
			}
			int count = m_Entities.Count;
			int version2 = 1;
			m_Entities.Add(new DecalEntityItem
			{
				arrayIndex = arrayIndex,
				chunkIndex = chunkIndex,
				version = version2
			});
			return new DecalEntity
			{
				index = count,
				version = version2
			};
		}

		public void DestroyDecalEntity(DecalEntity decalEntity)
		{
			if (WrappersManagerImpl.IsPatched(1518))
			{
				WrappersManagerImpl.GetPatch(1518).__Gen_Wrap_459(this, decalEntity);
				return;
			}
			m_FreeIndices.Enqueue(decalEntity.index);
			DecalEntityItem value = m_Entities[decalEntity.index];
			value.version++;
			m_Entities[decalEntity.index] = value;
		}

		public DecalEntityItem GetItem(DecalEntity decalEntity)
		{
			if (WrappersManagerImpl.IsPatched(1519))
			{
				return WrappersManagerImpl.GetPatch(1519).__Gen_Wrap_460(this, decalEntity);
			}
			return m_Entities[decalEntity.index];
		}

		public void UpdateIndex(DecalEntity decalEntity, int newArrayIndex)
		{
			if (WrappersManagerImpl.IsPatched(1520))
			{
				WrappersManagerImpl.GetPatch(1520).__Gen_Wrap_461(this, decalEntity, newArrayIndex);
				return;
			}
			DecalEntityItem value = m_Entities[decalEntity.index];
			value.arrayIndex = newArrayIndex;
			value.version = decalEntity.version;
			m_Entities[decalEntity.index] = value;
		}

		public void RemapChunkIndices(List<int> remaper)
		{
			if (WrappersManagerImpl.IsPatched(1521))
			{
				WrappersManagerImpl.GetPatch(1521).__Gen_Wrap_38(this, remaper);
				return;
			}
			for (int i = 0; i < m_Entities.Count; i++)
			{
				int chunkIndex = remaper[m_Entities[i].chunkIndex];
				DecalEntityItem value = m_Entities[i];
				value.chunkIndex = chunkIndex;
				m_Entities[i] = value;
			}
		}

		public void Clear()
		{
			if (WrappersManagerImpl.IsPatched(1522))
			{
				WrappersManagerImpl.GetPatch(1522).__Gen_Wrap_1(this);
				return;
			}
			m_Entities.Clear();
			m_FreeIndices.Clear();
		}
	}
}
