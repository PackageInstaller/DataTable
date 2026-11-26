using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.KiboArea;

public class KiboAreaData
{
	private MassKiboRecord m_RecordCache;

	private TDKiboArea m_AreaConfigCache;

	private TDKiboAreaRule m_RuleConfigCache;

	private TDWorldRebornPos m_RebornPosConfigCache;

	public int kiboAreaConfigId => (int)m_RecordCache.areaId;

	public int kiboAreaRuleConfigId => (int)m_RecordCache.ruleId;

	public int worldRebornPosConfigId => (int)m_RecordCache.rebornPosId;

	public int WorldMapId => (int)m_RecordCache.spawnerObjectId;

	public int SceneId => m_RebornPosConfigCache.sceneId;

	public int PetConfigId => m_RuleConfigCache.mainKiboId;

	public int MainKiboProbKey => m_RuleConfigCache.mainKiboProbKey;

	public int StarCatchCount
	{
		get
		{
			if (m_RecordCache.progress == null)
			{
				return 0;
			}
			return (int)m_RecordCache.progress.caughtCount;
		}
	}

	public int GeneratedCount
	{
		get
		{
			if (m_RecordCache.progress == null)
			{
				return 0;
			}
			return (int)m_RecordCache.progress.generatedCount;
		}
	}

	public MassKiboProgress Progress => m_RecordCache.progress;

	public int KiboNumLimit => m_AreaConfigCache.kiboNumLimit;

	public Vector3 WorldPosition => m_RebornPosConfigCache.position.ToVec3();

	public uint PreStartTime => m_RecordCache.preStartTimeStamp;

	public uint StartTime => m_RecordCache.startTimeStamp;

	public float Radius => m_AreaConfigCache.radius;

	public int Duration => m_RuleConfigCache.duration;

	public uint EndTime
	{
		get
		{
			if (Duration > 0)
			{
				return StartTime + (uint)Duration;
			}
			return 2147483647u;
		}
	}

	public bool IsPermanentArea()
	{
		return EndTime >= int.MaxValue;
	}

	public int MapDisplayDurationSeconds()
	{
		if (IsPermanentArea())
		{
			return 0;
		}
		return (int)(EndTime - StartTime);
	}

	public void Refresh(MassKiboRecord record)
	{
		m_RecordCache = record;
		m_RuleConfigCache = TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetData(kiboAreaRuleConfigId, showErrorTips: false);
		m_AreaConfigCache = TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetData(kiboAreaConfigId);
		m_RebornPosConfigCache = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(worldRebornPosConfigId);
	}

	public bool ContainsKiboObject(uint objectId)
	{
		if (m_RecordCache == null || objectId == 0)
		{
			return false;
		}
		List<MassKiboObjToExpand> kiboObjects = m_RecordCache.kiboObjects;
		for (int i = 0; i < kiboObjects.Count; i++)
		{
			MassKiboObjToExpand massKiboObjToExpand = kiboObjects.get_Item(i);
			if (massKiboObjToExpand != null && massKiboObjToExpand.objectId == objectId)
			{
				return true;
			}
		}
		return false;
	}

	public bool InCurScene()
	{
		return AzurWorld.Instance.CurWorldId == SceneId;
	}

	public bool IsNowTimeValid()
	{
		double nowServer = TimeUtility.NowServer;
		if (nowServer < (double)StartTime || nowServer > (double)EndTime)
		{
			return false;
		}
		return true;
	}

	public bool IsMapNodeVisible()
	{
		double nowServer = TimeUtility.NowServer;
		if (nowServer < (double)PreStartTime || nowServer > (double)EndTime)
		{
			return false;
		}
		return true;
	}

	public void Destroy()
	{
	}
}
