using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.EMP;

public class EMPManager : BasePlay
{
	private List<int> m_CreateObjList = new List<int>();

	private int m_Distance = 10;

	private int m_MaxCount = 10;

	private Dictionary<int, EMPUnit> m_ID2EMPUnitDict = new Dictionary<int, EMPUnit>();

	private int m_sceneId;

	private Dictionary<int, int> m_EMP2ReplayTimerIdDic = new Dictionary<int, int>();

	private AzurPlayCommonDegradeItem m_degradeItem;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
	}

	public void LoadSceneEMP(int sceneID)
	{
		if (m_sceneId != sceneID)
		{
			ClearTimer();
			UnLoadAllEMP();
			m_sceneId = sceneID;
			m_CreateObjList.Clear();
			InitEMP(m_sceneId);
		}
	}

	public void BeforePreloadSceneEMP(int sceneID)
	{
		if (m_sceneId != sceneID)
		{
			ClearTimer();
			UnLoadAllEMP();
			m_sceneId = sceneID;
			m_CreateObjList.Clear();
		}
	}

	public void AfterPreloadSceneEMP(int sceneID)
	{
		if (m_sceneId == sceneID)
		{
			InitEMP(m_sceneId);
		}
	}

	private void InitEMP(int sceneId, int spawnerId = 0, int worldMapId = 0)
	{
		IReadOnlyList<int> idListByCityId = TDWorldEmpTable.GetIdListByCityId(sceneId);
		if (idListByCityId == null)
		{
			return;
		}
		for (int i = 0; i < idListByCityId.Count; i++)
		{
			if (CheckEMPPoint(idListByCityId.get_Item(i)))
			{
				CreateEMPUnitInternal(idListByCityId.get_Item(i), spawnerId, worldMapId);
			}
		}
	}

	private bool CheckEMPPoint(int id)
	{
		if (m_ID2EMPUnitDict.ContainsKey(id))
		{
			return false;
		}
		if (m_EMP2ReplayTimerIdDic.TryGetValue(id, out var value) && TimerMgr.instance.Find(value))
		{
			return false;
		}
		if (!CheckEMPCondition(id))
		{
			return false;
		}
		return true;
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		ClearTimer();
		m_CreateObjList.Clear();
	}

	private bool CheckEMPCondition(int empId)
	{
		if (m_CreateObjList.Contains(empId))
		{
			return false;
		}
		if (m_CreateObjList.Count >= m_MaxCount)
		{
			return false;
		}
		if (!CheckEMPDis(empId))
		{
			return false;
		}
		if (!CheckEMPProbability(empId))
		{
			return false;
		}
		return true;
	}

	private bool CheckEMPDis(int empId)
	{
		TDWorldEmp data = TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetData(empId);
		for (int i = 0; i < m_CreateObjList.Count; i++)
		{
			if (Vector3.Distance(TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetData(m_CreateObjList.get_Item(i)).GetPos(), data.GetPos()) < (float)m_Distance)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckEMPProbability(int empId)
	{
		int probability = TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetData(empId).probability;
		return Random.Range(0, 100) <= probability;
	}

	internal bool CreateEMPUnitInternal(int empid, int spawnerId = 0, int worldMapId = 0)
	{
		if (m_ID2EMPUnitDict.ContainsKey(empid))
		{
			return true;
		}
		EMPUnit eMPUnit = AzurWorld.unitMatrix.ProduceAzurUnit<EMPUnit>();
		eMPUnit.Create(VarList.Get() < empid < spawnerId < worldMapId);
		eMPUnit.SetPlayEndCallback(PlayEmpEnd);
		m_ID2EMPUnitDict.set_Item(empid, eMPUnit);
		m_CreateObjList.Add(empid);
		return true;
	}

	public void UnLoadAllEMP()
	{
		foreach (EMPUnit value in m_ID2EMPUnitDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_ID2EMPUnitDict.Clear();
	}

	private void ClearTimer()
	{
		foreach (int value in m_EMP2ReplayTimerIdDic.Values)
		{
			TimerMgr.instance.Stop(value);
		}
		m_EMP2ReplayTimerIdDic.Clear();
	}

	private void PlayEmpEnd(int empId, int spawnerId, int worldMapId)
	{
		if (m_ID2EMPUnitDict.TryGetValue(empId, out var value))
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
			m_ID2EMPUnitDict.Remove(empId);
			m_CreateObjList.Remove(empId);
		}
		if (m_EMP2ReplayTimerIdDic.TryGetValue(empId, out var value2))
		{
			TimerMgr.instance.Stop(value2);
		}
		TDWorldEmp data = TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetData(empId);
		m_EMP2ReplayTimerIdDic.set_Item(empId, TimerMgr.instance.Once((float d) =>
		{
			TimerMgr.instance.Stop(m_EMP2ReplayTimerIdDic.get_Item(empId));
			m_EMP2ReplayTimerIdDic.Remove(empId);
			InitEMP(m_sceneId, spawnerId, worldMapId);
		}, data.cdTime));
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime) || m_ID2EMPUnitDict.Count == 0)
		{
			return;
		}
		List<int> value;
		using (CollectionPool<List<int>, int>.Get(out value))
		{
			value.AddRange(m_ID2EMPUnitDict.Keys);
			for (int i = 0; i < value.Count; i++)
			{
				int key = value.get_Item(i);
				if (m_ID2EMPUnitDict.TryGetValue(key, out var value2))
				{
					value2.Update(deltaTime);
				}
			}
		}
	}

	public EMPUnit GetEMPUnit(int empid)
	{
		if (m_ID2EMPUnitDict != null && m_ID2EMPUnitDict.TryGetValue(empid, out var value))
		{
			return value;
		}
		return null;
	}

	public bool CreateEMPUnit(int empid, int spawnerId, int worldMapId)
	{
		EMPUnit eMPUnit = GetEMPUnit(empid);
		if (eMPUnit != null)
		{
			eMPUnit.Play();
			return true;
		}
		if (CheckEMPPoint(empid))
		{
			return CreateEMPUnitInternal(empid, spawnerId, worldMapId);
		}
		return false;
	}

	public void DestroyEMPUnit(int empid)
	{
		if (m_ID2EMPUnitDict.TryGetValue(empid, out var value))
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
			m_ID2EMPUnitDict.Remove(empid);
			m_CreateObjList.Remove(empid);
		}
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("EMPManager.OnUpdate", Macro.EWorldDegradeSlot.EMPManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
