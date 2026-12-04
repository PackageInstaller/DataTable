using System.Collections.Generic;
using CSnap.Math;

namespace CustomGamePlay;

public class RoleStatisDetail
{
	public uint PlayerId;

	public uint EntityId;

	public uint GroupId;

	public uint RoleId;

	public uint PlayerEntityId;

	public bool Out;

	public byte Rank;

	public int Score;

	public uint LoadOverFrame;

	public float ChangeRoleTime;

	public float LastChangeRoleTime;

	public float StartUseTime;

	public float TotalUseTime;

	public float InCombatTime;

	public float TotalLifeSpanTime;

	public float DeadCount;

	public float LastRoleDeadTime;

	public float RoleRespawnTime;

	public float TotalDeadSpanTime;

	public float RoleTotalDistanceMoved;

	public List<int> BDList = new List<int>();

	public List<int> SpecialBDList = new List<int>();

	public Dictionary<int, int> killMonsterMap = new Dictionary<int, int>();

	public Dictionary<int, int> interactStatMap = new Dictionary<int, int>();

	public Dictionary<int, int> InteractSuccessDic = new Dictionary<int, int>();

	public List<int> PortalSuccessList = new List<int>();

	public List<float> killByEnemyDistanceList = new List<float>();

	public List<float> killEnemyDistanceList = new List<float>();

	public List<float3> roleDeadPosition = new List<float3>();

	public Dictionary<int, Dictionary<string, float>> killEnemyShotsDistanceDic = new Dictionary<int, Dictionary<string, float>>();

	public Dictionary<int, Dictionary<string, float>> killEnemyBDDistanceDic = new Dictionary<int, Dictionary<string, float>>();

	public Dictionary<uint, int> hipFireDic = new Dictionary<uint, int>();

	public Dictionary<uint, int> InGeneralAdsDic = new Dictionary<uint, int>();

	public Dictionary<uint, int> inGeneralAdsOrAimDic = new Dictionary<uint, int>();

	public Dictionary<int, StagePlayerStatis> StagePlayerStatisDic = new Dictionary<int, StagePlayerStatis>();

	public Dictionary<int, BulletData> RoleBulletDataCollection = new Dictionary<int, BulletData>();

	public List<int> StatisList = new List<int>(73);

	public List<uint> StatisBDList = new List<uint>();

	public RoleStatisDetail()
	{
		int num = 73;
		for (int i = 0; i < num; i++)
		{
			StatisList.Add(0);
		}
	}

	public void ResetStatisDetail()
	{
		killMonsterMap.Clear();
		interactStatMap.Clear();
		InteractSuccessDic.Clear();
		killByEnemyDistanceList.Clear();
		killEnemyDistanceList.Clear();
		roleDeadPosition.Clear();
		killEnemyShotsDistanceDic.Clear();
		killEnemyBDDistanceDic.Clear();
		hipFireDic.Clear();
		InGeneralAdsDic.Clear();
		inGeneralAdsOrAimDic.Clear();
		StagePlayerStatisDic.Clear();
		for (int i = 0; i < StatisList.Count; i++)
		{
			StatisList[i] = 0;
		}
	}

	public void RoundSettleReset()
	{
		StatisBDList.Clear();
		TotalLifeSpanTime = 0f;
	}
}
