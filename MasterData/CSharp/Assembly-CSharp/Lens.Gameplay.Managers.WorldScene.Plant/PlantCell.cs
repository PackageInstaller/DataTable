using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantCell
{
	public bool visible;

	public Interval interval = new Interval(-1, 0, used: false);

	private int2 m_cullingPos;

	private PlantGroupData m_groupData;

	private bool m_useRef;

	private bool m_useCommon;

	private NativeSlice<float> m_refUnits;

	private NativeArray<float> m_origUnits;

	private int m_origOffset;

	private NativeArray<float> m_commonUnits;

	private NativeArray<uint> m_states;

	private int m_unitNum;

	private Bounds m_bounds;

	public int Offset
	{
		get
		{
			if (!m_useCommon)
			{
				return m_origOffset;
			}
			return 0;
		}
	}

	public int Length => m_unitNum;

	public PlantGroupData GroupData => m_groupData;

	public int2 CullingPos => m_cullingPos;

	public Bounds Bounds => m_bounds;

	public NativeArray<uint> States => m_states;

	public PlantCellSource Source { get; internal set; }

	public PlantAdditionalSource AdditionalSource { get; internal set; }

	public unsafe void* GetUnsafeReadOnlyPtr()
	{
		if (!m_useCommon)
		{
			return m_refUnits.GetUnsafePtr();
		}
		return m_commonUnits.GetUnsafePtr();
	}

	public NativeArray<float> GetArray()
	{
		if (m_useCommon)
		{
			return m_commonUnits;
		}
		if (!m_useCommon)
		{
			return m_origUnits;
		}
		return m_commonUnits;
	}

	private void EnsureStateArray()
	{
		if (m_unitNum > 0 && (!m_states.IsCreated || m_states.Length != m_unitNum))
		{
			if (m_states.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref m_states);
			}
			m_states = NativeTagFactory.CreateArray<uint>(m_unitNum, Allocator.Persistent, "PlantCellStates");
		}
	}

	public void SetState(int index, PlantInstanceState state)
	{
		if (m_states.IsCreated && index >= 0 && index < m_states.Length)
		{
			m_states.set_Item(index, (uint)state);
		}
	}

	public PlantInstanceState GetState(int index)
	{
		if (!m_states.IsCreated || index < 0 || index >= m_states.Length)
		{
			return PlantInstanceState.Normal;
		}
		return (PlantInstanceState)m_states.get_Item(index);
	}

	public void SetCellPos(int2 cellPos)
	{
		m_cullingPos = cellPos;
	}

	private void UpdateBounds(Matrix4x4 localToWorld)
	{
		Vector3 min = m_bounds.min;
		Vector3 max = m_bounds.max;
		min = localToWorld.MultiplyPoint(min);
		max = localToWorld.MultiplyPoint(max);
		m_bounds.SetMinMax(min, max);
	}

	public PlantCell(int2 pos, PlantGroupData groupData, PlantBinaryDataInfo info, NativeArray<float> units)
	{
		m_groupData = groupData;
		m_cullingPos = pos;
		m_useCommon = false;
		m_useRef = true;
		m_refUnits = new NativeSlice<float>(units, info.GroupInterval.x, info.GroupInterval.y);
		m_unitNum = m_refUnits.Length / PlantConstants.STRIDE;
		EnsureStateArray();
		m_bounds = info.Bd;
		m_origUnits = units;
		m_origOffset = info.GroupInterval.x;
	}

	public unsafe PlantCell(PlantGroupData groupData, UnitBundle unitBundle, PlantManager manager, Matrix4x4 localToWorld, int2 cullingPosition)
	{
		m_groupData = groupData;
		m_cullingPos = cullingPosition;
		m_useCommon = true;
		if (!unitBundle.unitArray.IsCreated)
		{
			return;
		}
		m_unitNum = unitBundle.unitArray.Length / PlantConstants.STRIDE;
		EnsureStateArray();
		if (localToWorld == Matrix4x4.identity)
		{
			m_useRef = true;
			m_commonUnits = unitBundle.unitArray;
		}
		else
		{
			m_useRef = false;
			int sTRIDE = PlantConstants.STRIDE;
			m_commonUnits = NativeTagFactory.CreateArray<float>(m_unitNum * sTRIDE, Allocator.Persistent, "PlantCell_OffsetTransform");
			switch (sTRIDE)
			{
			case 16:
				IJobParallelForExtensions.Schedule(new FillMatrixWithOffset
				{
					inputPtr = (float*)unitBundle.unitArray.GetUnsafePtr(),
					inputStride = 16,
					inputOffsetMatrix = localToWorld,
					outputPtr = (float*)m_commonUnits.GetUnsafePtr(),
					stride = sTRIDE
				}, m_unitNum, 64).Complete();
				break;
			case 5:
				IJobParallelForExtensions.Schedule(new FillSimpleToSimple
				{
					inputPtr = (float*)unitBundle.unitArray.GetUnsafePtr(),
					inputStride = sTRIDE,
					inputOffsetMatrix = localToWorld,
					outputPtr = (float*)m_commonUnits.GetUnsafePtr(),
					stride = sTRIDE
				}, m_unitNum, 64).Complete();
				break;
			}
		}
		m_bounds = unitBundle.bounds;
		UpdateBounds(localToWorld);
	}

	public void Destroy()
	{
		if (m_states.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_states);
			m_states = default;
		}
		m_refUnits = default;
		m_origOffset = 0;
		m_origUnits = default;
		if (m_commonUnits.IsCreated)
		{
			if (m_useRef)
			{
				m_commonUnits = default;
			}
			else
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref m_commonUnits);
				m_commonUnits = default;
			}
		}
		m_unitNum = 0;
	}
}
