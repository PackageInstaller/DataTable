using System.Collections.Generic;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboDuelSceneData
{
	public int levelId;

	public int mapId;

	public int prefabId;

	public int difficulty;

	public int group;

	public int index;

	public TDKiboDuel m_TdKiboDuel;

	public TDKiboDuelMap tdKiboDuelMap;

	public TDDungeon tdDungeon;

	private TDNestcoopLevel m_TdNestCoopLevel;

	public TDKiboDuelPvp m_TdKiboDuelPvp;

	private TDKiboDuelRobot m_TdKiboDuelRobot;

	private List<int> m_SummonTypeList = new List<int> { 0 };

	public Dictionary<ECampType, List<PathData>> pathDict = new Dictionary<ECampType, List<PathData>>();

	public Dictionary<ECampType, Vector3> endPosDict = new Dictionary<ECampType, Vector3>();

	private Vector3 m_MapScale;

	public void Init(TDKiboDuel td, TDKiboDuelMap mapTd)
	{
		m_TdKiboDuel = td;
		tdKiboDuelMap = mapTd;
		levelId = td.id;
		mapId = mapTd.art;
		prefabId = mapTd.prefabID;
		m_MapScale = mapTd.GetDuelScale();
	}

	public void Init(KiboArenaMapMono mono)
	{
		endPosDict.set_Item(ECampType.Red, mono.redPlayerPos.position);
		endPosDict.set_Item(ECampType.Blue, mono.bluePlayerPos.position);
		float x = mono.summonArea.transform.localScale.x;
		m_MapScale = new Vector3(x, 0f, x);
		pathDict.set_Item(ECampType.Blue, new List<PathData>
		{
			new PathData
			{
				posList = new List<Vector3>
				{
					mono.bluePlayerPos.position,
					mono.redPlayerPos.position
				}
			}
		});
		pathDict.set_Item(ECampType.Red, new List<PathData>
		{
			new PathData
			{
				posList = new List<Vector3>
				{
					mono.redPlayerPos.position,
					mono.bluePlayerPos.position
				}
			}
		});
	}

	public void Init(TDNestcoopLevel td, TDKiboDuelMap mapTd)
	{
		m_TdNestCoopLevel = td;
		tdKiboDuelMap = mapTd;
		levelId = td.id;
		mapId = mapTd.art;
		prefabId = mapTd.prefabID;
		if (mapTd.worldBossBorthPos.Count == 3)
		{
			group = mapTd.worldBossBorthPos.get_Item(1);
			index = mapTd.worldBossBorthPos.get_Item(2);
		}
		m_MapScale = mapTd.GetDuelScale();
	}

	public void Init(TDKiboDuelPvp duelPvpTd, TDKiboDuelMap mapTd)
	{
		m_TdKiboDuelPvp = duelPvpTd;
		tdKiboDuelMap = mapTd;
		levelId = duelPvpTd.id;
		mapId = mapTd.art;
		prefabId = mapTd.prefabID;
	}

	public void Init(TDKiboDuelRobot robotTd)
	{
		m_TdKiboDuelRobot = robotTd;
	}

	public Vector3 GetScale()
	{
		return m_MapScale;
	}

	public List<string> GetNpcSummonAction()
	{
		if (null != m_TdKiboDuelRobot)
		{
			return m_TdKiboDuelRobot.npcSummonAction;
		}
		if (null == m_TdKiboDuel)
		{
			return null;
		}
		return m_TdKiboDuel.npcSummonAction;
	}

	public Dictionary<int, float> GetCost()
	{
		return m_TdKiboDuel.GetCost();
	}

	public int GetWorldSpawnerId()
	{
		if (null != m_TdKiboDuelRobot)
		{
			return m_TdKiboDuelRobot.worldSpawnerId;
		}
		return m_TdKiboDuel.worldSpawnerId;
	}

	public bool TryGetRobotNpcConfig(out int worldSpawnerId, out int unitPropertyId)
	{
		worldSpawnerId = 0;
		unitPropertyId = 0;
		if (null == m_TdKiboDuelRobot)
		{
			return false;
		}
		worldSpawnerId = m_TdKiboDuelRobot.worldSpawnerId;
		unitPropertyId = m_TdKiboDuelRobot.unitpropertyId;
		if (worldSpawnerId > 0)
		{
			return unitPropertyId > 0;
		}
		return false;
	}

	public int GetMaxCost()
	{
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			if (m_TdKiboDuel.GetCost().TryGetValue(305, out var value))
			{
				value = 3f;
			}
			return (int)value;
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			if (m_TdKiboDuelPvp.GetCost().TryGetValue(305, out var value2))
			{
				value2 = 3f;
			}
			return (int)value2;
		}
		return 3;
	}

	public int GetMaxSummonCount()
	{
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			int kiboNumber = m_TdKiboDuel.kiboNumber;
			if (kiboNumber <= 0)
			{
				return 1;
			}
			return kiboNumber;
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			int kiboNumber2 = m_TdKiboDuelPvp.kiboNumber;
			if (kiboNumber2 <= 0)
			{
				return 1;
			}
			return kiboNumber2;
		}
		return TDGameTable.QueryInt(ConstType.KIBO_SUMMON_MAX_COUNT, 3);
	}

	public List<List<int>> GetParam()
	{
		return m_TdKiboDuel.GetParam();
	}

	public List<List<float>> GetCostTime()
	{
		return m_TdKiboDuel.GetCostTime();
	}

	public int GetRecommondLevel()
	{
		if (null != m_TdNestCoopLevel)
		{
			return m_TdNestCoopLevel.recommendLv;
		}
		if (null != m_TdKiboDuel)
		{
			return m_TdKiboDuel.recommendLevel;
		}
		return 0;
	}

	public List<int> GetEnemy()
	{
		return m_TdKiboDuel.enemy;
	}

	public List<int> GetSummonType()
	{
		if (m_TdKiboDuel == null)
		{
			return m_SummonTypeList;
		}
		return m_TdKiboDuel.GetSummonType();
	}

	public string GetFsmPath(int index)
	{
		if (null == m_TdKiboDuel)
		{
			return null;
		}
		return m_TdKiboDuel.fsm.SafeGetDataSlient(index);
	}

	public string GetGuideFsmPath(int index)
	{
		if (null == m_TdKiboDuel)
		{
			return null;
		}
		return m_TdKiboDuel.guideFsmPath.SafeGetDataSlient(index);
	}

	public string GetNestCoopFsmPath(int index)
	{
		if (null == m_TdNestCoopLevel)
		{
			return null;
		}
		return m_TdNestCoopLevel.fsm.SafeGetDataSlient(index);
	}

	public string[] GetBehaviorTree()
	{
		if (null == m_TdKiboDuel)
		{
			return null;
		}
		return m_TdKiboDuel.behaviortree;
	}

	public int GetTime()
	{
		if (null == m_TdKiboDuel)
		{
			return 0;
		}
		return m_TdKiboDuel.time;
	}

	public bool HasNeutualArea()
	{
		if (null != tdKiboDuelMap && tdKiboDuelMap.neutralArea != 0)
		{
			return true;
		}
		return false;
	}

	public Vector3 GetAreaCenterPos()
	{
		return (endPosDict.get_Item(ECampType.Blue) + endPosDict.get_Item(ECampType.Red)) / 2f;
	}

	public Vector3 GetAreaDir(int offset = 1)
	{
		Vector3 result = offset * (endPosDict.get_Item(ECampType.Red) - endPosDict.get_Item(ECampType.Blue)).normalized;
		result.y = 0f;
		return result;
	}

	public void Clear()
	{
		levelId = 0;
		difficulty = 0;
		m_TdKiboDuel = default;
		tdKiboDuelMap = default;
		tdDungeon = default;
		m_TdKiboDuelPvp = default;
		m_TdKiboDuelRobot = default;
		pathDict.Clear();
		endPosDict.Clear();
	}

	public List<PathData> GetPathList(ECampType camType)
	{
		pathDict.TryGetValue(camType, out var value);
		return value;
	}

	public Vector3 GetEndPos(ECampType camType)
	{
		endPosDict.TryGetValue(camType, out var value);
		return value;
	}

	public Vector3 GetDir(ECampType campType)
	{
		if (endPosDict.TryGetValue(ECampType.Blue, out var value) && endPosDict.TryGetValue(ECampType.Red, out var value2))
		{
			return ((campType == ECampType.Blue) ? (value - value2) : (value2 - value)).normalized;
		}
		return Vector3.forward;
	}
}
