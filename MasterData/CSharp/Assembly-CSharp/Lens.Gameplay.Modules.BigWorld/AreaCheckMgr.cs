using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AreaCheckMgr : BasePlay
{
	public class RangeCheckData
	{
		public int aoiId;

		public bool inRange;

		public Action<int, bool> inRangeChange;

		public void Reset()
		{
			aoiId = 0;
			inRange = false;
			inRangeChange = null;
		}
	}

	private List<int> m_TempList = new List<int>();

	private Dictionary<int, int> m_AreaCheckDict = new Dictionary<int, int>();

	public const string C_AREA_REFRESH_KEY = "areaRefresh";

	private Dictionary<int, RangeCheckData> m_RangeCheckDict = new Dictionary<int, RangeCheckData>();

	private Dictionary<int, List<int>> m_AreaRefreshWorldMapIdDict = new Dictionary<int, List<int>>();

	private Dictionary<int, int> m_AOI2AreaIdDict = new Dictionary<int, int>();

	private List<Vector3> m_TempPosList = new List<Vector3>();

	protected override void OnCreate()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	protected override void OnDispose()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		ClearCurScene();
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		m_AreaCheckDict.Clear();
		TDDungeonCrisiscrusadeSurpriseTable.TryGetCurSceneList(AzurWorld.Instance.CurWorldId, m_TempList);
		for (int i = 0; i < m_TempList.Count; i++)
		{
			int num = m_TempList.get_Item(i);
			TDDungeonCrisiscrusadeSurprise data = TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetData(num);
			int num2 = Reg(data.zone_center.ToVec3(), data.zone_rang, OnTdInRangeChange, ignorePlayerRange: true);
			m_AreaCheckDict.set_Item(num2, num);
			CheckImmediately(num2);
		}
	}

	private void OnTdInRangeChange(int sId, bool obj)
	{
		if (m_AreaCheckDict.TryGetValue(sId, out var value))
		{
			CSWorldZoneStateChange cSWorldZoneStateChange = ProtoFactory.Get<CSWorldZoneStateChange>();
			cSWorldZoneStateChange.state = obj;
			cSWorldZoneStateChange.cfgId = (uint)value;
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldZoneStateChange, cSWorldZoneStateChange, (int code, object data) =>
			{
			});
		}
	}

	private void ClearCurScene()
	{
		m_AreaCheckDict.Clear();
		m_TempList.Clear();
		foreach (KeyValuePair<int, RangeCheckData> item in m_RangeCheckDict)
		{
			m_TempList.Add(item.Key);
		}
		foreach (int temp in m_TempList)
		{
			UnReg(temp);
		}
		m_RangeCheckDict.Clear();
	}

	public void ClearBelongToArea()
	{
		m_AreaRefreshWorldMapIdDict.Clear();
	}

	public void AddBelongToArea(int sceneId, int worldMapId, int areaId)
	{
		bool flag = false;
		foreach (KeyValuePair<int, List<int>> item in m_AreaRefreshWorldMapIdDict)
		{
			if (item.Key == areaId)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
			if (null == data)
			{
				return;
			}
			data.vertices.ToListVec3(ref m_TempPosList);
			Vector3 vector = data.areaPos.ToVec3();
			for (int i = 0; i < m_TempPosList.Count; i++)
			{
				m_TempPosList.get_Item(i) += vector;
			}
			int key = Reg(m_TempPosList, OnWorldMapInRange, ignorePlayerRange: true);
			m_AOI2AreaIdDict.set_Item(key, areaId);
		}
		if (!m_AreaRefreshWorldMapIdDict.TryGetValue(areaId, out var value))
		{
			value = new List<int>();
			m_AreaRefreshWorldMapIdDict.set_Item(areaId, value);
		}
		if (!value.Contains(worldMapId))
		{
			value.Add(worldMapId);
		}
	}

	private void OnWorldMapInRange(int aoiId, bool inRange)
	{
		if (!m_AOI2AreaIdDict.TryGetValue(aoiId, out var value) || !m_AreaRefreshWorldMapIdDict.TryGetValue(value, out var value2))
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		foreach (int item in value2)
		{
			if (inRange)
			{
				AzurWorld.WorldMapMgr.CreateWorldMap(curWorldId, item, new AOIWorldMapOverrideData
				{
					forceAlwaysShow = true
				});
			}
			else
			{
				AzurWorld.WorldMapMgr.DestroyWorldMap(curWorldId, item);
			}
		}
	}

	public bool IsBelongToArea(int sceneId, int worldMapId, out int areaId)
	{
		areaId = 0;
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (null == data)
		{
			return false;
		}
		if (data.worldAreaIds.Count == 0)
		{
			return false;
		}
		string expandParam = data.GetExpandParam("areaRefresh");
		if (!string.IsNullOrEmpty(expandParam))
		{
			areaId = expandParam.ToInt();
			return true;
		}
		return false;
	}

	public int Reg(List<Vector3> posList, Action<int, bool> inRangeChange, bool ignorePlayerRange)
	{
		RangeCheckData rangeCheckData = PoolManager.Instance.FastGet<RangeCheckData>();
		AOIBaseInfo baseData = new AOIBaseInfo
		{
			logicType = EAOILogicType.RangeCheck
		};
		if (posList == null || posList.Count == 0)
		{
			return 0;
		}
		Vector3 min = posList.get_Item(0);
		Vector3 max = posList.get_Item(0);
		for (int i = 1; i < posList.Count; i++)
		{
			Vector3 vector = posList.get_Item(i);
			if (vector.x < min.x)
			{
				min.x = vector.x;
			}
			if (vector.y < min.y)
			{
				min.y = vector.y;
			}
			if (vector.z < min.z)
			{
				min.z = vector.z;
			}
			if (vector.x > max.x)
			{
				max.x = vector.x;
			}
			if (vector.y > max.y)
			{
				max.y = vector.y;
			}
			if (vector.z > max.z)
			{
				max.z = vector.z;
			}
		}
		Vector3 vector2 = new Vector3(10f, 0f, 10f);
		min -= vector2;
		max += vector2;
		int num = (rangeCheckData.aoiId = AzurWorld.AOI.CreateRangeCheck(baseData, min, max, OnInRangeChange, ignorePlayerRange));
		rangeCheckData.inRangeChange = inRangeChange;
		m_RangeCheckDict.set_Item(num, rangeCheckData);
		return num;
	}

	public int Reg(Vector3 pos, float range, Action<int, bool> inRangeChange, bool ignorePlayerRange)
	{
		RangeCheckData rangeCheckData = PoolManager.Instance.FastGet<RangeCheckData>();
		AOIBaseInfo baseData = new AOIBaseInfo
		{
			pos = pos,
			aoiRange = range,
			logicType = EAOILogicType.RangeCheck
		};
		int num = (rangeCheckData.aoiId = AzurWorld.AOI.CreateRangeCheck(baseData, OnInRangeChange, ignorePlayerRange));
		rangeCheckData.inRangeChange = inRangeChange;
		m_RangeCheckDict.set_Item(num, rangeCheckData);
		return num;
	}

	public void CheckImmediately(int sId)
	{
		AzurWorld.AOI.CalcImmediately(sId);
	}

	public void UnReg(int sId)
	{
		if (m_RangeCheckDict.TryGetValue(sId, out var value))
		{
			value.Reset();
			PoolManager.Instance.FastRecycle(value);
			m_RangeCheckDict.Remove(sId);
		}
		AzurWorld.AOI.RemoveItem(sId);
	}

	private void OnInRangeChange(int sId, bool inRange)
	{
		if (m_RangeCheckDict.TryGetValue(sId, out var value))
		{
			value.inRange = inRange;
			value.inRangeChange?.Invoke(sId, inRange);
		}
	}
}
