namespace UnityEngine.Rendering
{
	internal class ProbeCellIndices
	{
		internal struct IndexMetaData
		{
			private static uint[] s_PackedValues = new uint[3];

			internal Vector3Int minLocalIdx;

			internal Vector3Int maxLocalIdx;

			internal int firstChunkIndex;

			internal int minSubdiv;

			internal void Pack(out uint[] vals)
			{
				if (WrappersManagerImpl.IsPatched(967))
				{
					WrappersManagerImpl.GetPatch(967).__Gen_Wrap_327(ref this, out vals);
					return;
				}
				vals = s_PackedValues;
				for (int i = 0; i < 3; i++)
				{
					vals[i] = 0u;
				}
				vals[0] = (uint)(firstChunkIndex & 0x1FFFFFFF);
				vals[0] |= (uint)((minSubdiv & 7) << 29);
				vals[1] = (uint)(minLocalIdx.x & 0x3FF);
				vals[1] |= (uint)((minLocalIdx.y & 0x3FF) << 10);
				vals[1] |= (uint)((minLocalIdx.z & 0x3FF) << 20);
				vals[2] = (uint)(maxLocalIdx.x & 0x3FF);
				vals[2] |= (uint)((maxLocalIdx.y & 0x3FF) << 10);
				vals[2] |= (uint)((maxLocalIdx.z & 0x3FF) << 20);
			}
		}

		private const int kUintPerEntry = 3;

		private ComputeBuffer m_IndexOfIndicesBuffer;

		private uint[] m_IndexOfIndicesData;

		private Vector3Int m_CellCount;

		private Vector3Int m_CellMin;

		private int m_CellSizeInMinBricks;

		private bool m_NeedUpdateComputeBuffer;

		internal int estimatedVMemCost { get; private set; }

		internal Vector3Int GetCellIndexDimension()
		{
			if (WrappersManagerImpl.IsPatched(962))
			{
				return WrappersManagerImpl.GetPatch(962).__Gen_Wrap_317(this);
			}
			return m_CellCount;
		}

		internal Vector3Int GetCellMinPosition()
		{
			if (WrappersManagerImpl.IsPatched(963))
			{
				return WrappersManagerImpl.GetPatch(963).__Gen_Wrap_317(this);
			}
			return m_CellMin;
		}

		private int GetFlatIndex(Vector3Int normalizedPos)
		{
			if (WrappersManagerImpl.IsPatched(964))
			{
				return WrappersManagerImpl.GetPatch(964).__Gen_Wrap_326(this, normalizedPos);
			}
			return normalizedPos.z * (m_CellCount.x * m_CellCount.y) + normalizedPos.y * m_CellCount.x + normalizedPos.x;
		}

		internal ProbeCellIndices(Vector3Int cellMin, Vector3Int cellMax, int cellSizeInMinBricks)
		{
			Vector3Int vector3Int = (m_CellCount = cellMax + Vector3Int.one - cellMin);
			m_CellMin = cellMin;
			m_CellSizeInMinBricks = cellSizeInMinBricks;
			int num = vector3Int.x * vector3Int.y * vector3Int.z;
			int num2 = 3 * num;
			m_IndexOfIndicesBuffer = new ComputeBuffer(num, 12);
			m_IndexOfIndicesData = new uint[num2];
			m_NeedUpdateComputeBuffer = false;
			estimatedVMemCost = num * 3 * 4;
		}

		internal int GetFlatIdxForCell(Vector3Int cellPosition)
		{
			if (WrappersManagerImpl.IsPatched(965))
			{
				return WrappersManagerImpl.GetPatch(965).__Gen_Wrap_326(this, cellPosition);
			}
			Vector3Int normalizedPos = cellPosition - m_CellMin;
			return GetFlatIndex(normalizedPos);
		}

		internal void UpdateCell(int cellFlatIdx, ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo)
		{
			if (WrappersManagerImpl.IsPatched(966))
			{
				WrappersManagerImpl.GetPatch(966).__Gen_Wrap_328(this, cellFlatIdx, cellUpdateInfo);
				return;
			}
			int num = ProbeReferenceVolume.CellSize(cellUpdateInfo.minSubdivInCell);
			IndexMetaData indexMetaData = default;
			indexMetaData.minSubdiv = cellUpdateInfo.minSubdivInCell;
			indexMetaData.minLocalIdx = cellUpdateInfo.minValidBrickIndexForCellAtMaxRes / num;
			indexMetaData.maxLocalIdx = cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne / num;
			indexMetaData.firstChunkIndex = cellUpdateInfo.firstChunkIndex;
			indexMetaData.Pack(out var vals);
			for (int i = 0; i < 3; i++)
			{
				m_IndexOfIndicesData[cellFlatIdx * 3 + i] = vals[i];
			}
			m_NeedUpdateComputeBuffer = true;
		}

		internal void MarkCellAsUnloaded(int cellFlatIdx)
		{
			if (WrappersManagerImpl.IsPatched(968))
			{
				WrappersManagerImpl.GetPatch(968).__Gen_Wrap_53(this, cellFlatIdx);
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				m_IndexOfIndicesData[cellFlatIdx * 3 + i] = uint.MaxValue;
			}
			m_NeedUpdateComputeBuffer = true;
		}

		internal void PushComputeData()
		{
			if (WrappersManagerImpl.IsPatched(969))
			{
				WrappersManagerImpl.GetPatch(969).__Gen_Wrap_12(this);
				return;
			}
			m_IndexOfIndicesBuffer.SetData(m_IndexOfIndicesData);
			m_NeedUpdateComputeBuffer = false;
		}

		internal void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			if (WrappersManagerImpl.IsPatched(970))
			{
				WrappersManagerImpl.GetPatch(970).__Gen_Wrap_305(this, ref rr);
				return;
			}
			if (m_NeedUpdateComputeBuffer)
			{
				PushComputeData();
			}
			rr.cellIndices = m_IndexOfIndicesBuffer;
		}

		internal void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(971))
			{
				WrappersManagerImpl.GetPatch(971).__Gen_Wrap_12(this);
				return;
			}
			CoreUtils.SafeRelease(m_IndexOfIndicesBuffer);
			m_IndexOfIndicesBuffer = null;
		}
	}
}
