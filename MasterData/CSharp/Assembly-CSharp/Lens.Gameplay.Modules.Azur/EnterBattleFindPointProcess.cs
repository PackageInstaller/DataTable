using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EnterBattleFindPointProcess : BaseProcess
{
	private EnemyGroupUnit m_EnemyGroupUnit;

	private List<FindPointManager.FindPointResult> m_FindPointList = new List<FindPointManager.FindPointResult>();

	private float m_StateEscapeTime;

	public static EnterBattleFindPointProcess GetProcess(EnemyGroupUnit enemyGroup)
	{
		EnterBattleFindPointProcess enterBattleFindPointProcess = ClassManager.Get<EnterBattleFindPointProcess>();
		enterBattleFindPointProcess.Init(enemyGroup);
		return enterBattleFindPointProcess;
	}

	public void Init(EnemyGroupUnit enemyGroup)
	{
		m_EnemyGroupUnit = enemyGroup;
		Init();
	}

	public override void OnReset()
	{
		base.OnReset();
		for (int i = 0; i < m_EnemyGroupUnit.BattleContext.BattleEnemyNum; i++)
		{
			EnemyUnit enemyUnitByEnemyIndex = m_EnemyGroupUnit.GetEnemyUnitByEnemyIndex(i);
			if (enemyUnitByEnemyIndex != null && enemyUnitByEnemyIndex.StateType == EEnemyUnitStateType.FindPoint)
			{
				string arg = enemyUnitByEnemyIndex.ToString();
				MJLog.LogError(StringTool.Format("进战找点过程被打断！{0}", arg));
			}
		}
		ClearFindPoints();
		m_EnemyGroupUnit = null;
	}

	protected override void OnStart()
	{
		base.OnStart();
		EnemyGroupBattleContext battleContext = m_EnemyGroupUnit.BattleContext;
		Vector3 groupCenter = GetGroupCenter();
		List<Vector3> posList = StoreManager.GetStore<BattleStore>().GetStaticConfigInfo().posList;
		Vector3 playerBirthPos = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
		for (int i = 0; i < battleContext.BattleEnemyNum; i++)
		{
			EnemyUnit enemyUnitByEnemyIndex = m_EnemyGroupUnit.GetEnemyUnitByEnemyIndex(i);
			if (enemyUnitByEnemyIndex != null && enemyUnitByEnemyIndex.StateType == EEnemyUnitStateType.None && enemyUnitByEnemyIndex.IsHadHp())
			{
				enemyUnitByEnemyIndex.FindPoint();
			}
			Vector3 vector = Vector3.zero;
			if (i < posList.Count)
			{
				vector = posList.get_Item(i);
			}
			FindPointCheckParam param = FindPointUtility.CreateFindPointParam(groupCenter, groupCenter + vector, Vector3.up * 0.5f, 1f, 0.5f);
			param.SetCheckNavigatePathInfo(playerBirthPos);
			param.SetCheckConnectivityInfo(playerBirthPos);
			FindPointManager.FindPointResult item = FindPointManager.StartFindPoint(param);
			item.onCompleted += OnFindPoint;
			m_FindPointList.Add(item);
		}
		m_StateEscapeTime = 6f;
	}

	private Vector3 GetGroupCenter()
	{
		int num = 0;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_EnemyGroupUnit.CurrentEnemyCount; i++)
		{
			EntityHandle entityHandle = m_EnemyGroupUnit.GetEnemyUnitBySlotIndex(i)?.monsterEntity;
			if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is MonsterEntity { isAlive: not false } monsterEntity)
			{
				zero += monsterEntity.transform.position;
				num++;
			}
		}
		if (num <= 0)
		{
			return m_EnemyGroupUnit.GroupCenter;
		}
		return zero / num;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		m_StateEscapeTime -= deltaTime;
		if (m_StateEscapeTime < 0f)
		{
			for (int num = m_FindPointList.Count - 1; num >= 0; num--)
			{
				FindPointManager.FindPointResult result = m_FindPointList.get_Item(num);
				result.findPoint.status = FindPointManager.FindPointStatus.FindPathFailed;
				OnFindPoint(result);
			}
		}
	}

	private void OnFindPoint(FindPointManager.FindPointResult result)
	{
		EnemyGroupBattleContext battleContext = m_EnemyGroupUnit.BattleContext;
		if (result.status == FindPointManager.FindPointStatus.Succeed)
		{
			WorldEnemySlotData slotData = new WorldEnemySlotData
			{
				position = result.point
			};
			Vector3 forward = AzurWorld.playerMgr.myPlayerData.playerBirthPos - slotData.position;
			slotData.rotation = Quaternion.LookRotation(forward, Vector3.up);
			battleContext.AddSlotData(slotData);
		}
		else
		{
			battleContext.AddSlotData(m_EnemyGroupUnit.BattleContext.DefaultSlotData);
		}
		for (int num = m_FindPointList.Count - 1; num >= 0; num--)
		{
			FindPointManager.FindPointResult findPointResult = m_FindPointList.get_Item(num);
			if (findPointResult.findPoint == result.findPoint && findPointResult.version == result.version)
			{
				m_FindPointList.RemoveAt(num);
				break;
			}
		}
		if (m_FindPointList.Count == 0)
		{
			End();
		}
	}

	private void ClearFindPoints()
	{
		foreach (FindPointManager.FindPointResult findPoint in m_FindPointList)
		{
			FindPointManager.StopFindPoint(findPoint);
		}
		m_FindPointList.Clear();
	}
}
