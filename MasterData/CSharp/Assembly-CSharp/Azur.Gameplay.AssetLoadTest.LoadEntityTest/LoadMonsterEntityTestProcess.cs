using System.Diagnostics;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.AssetLoadTest.LoadEntityTest;

public class LoadMonsterEntityTestProcess : BaseLoadEntityTestProcess
{
	private int m_EnemyPackID;

	private LoadEntityInfoRecorder m_Recorder;

	private int m_EntityID;

	private Stopwatch m_Stopwatch;

	public static LoadMonsterEntityTestProcess GetProcess(int enemyId, LoadEntityInfoRecorder recorder)
	{
		LoadMonsterEntityTestProcess loadMonsterEntityTestProcess = ClassManager.Get<LoadMonsterEntityTestProcess>();
		loadMonsterEntityTestProcess.m_EnemyPackID = enemyId;
		loadMonsterEntityTestProcess.m_Recorder = recorder;
		loadMonsterEntityTestProcess.Init();
		return loadMonsterEntityTestProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (m_Stopwatch == null)
		{
			m_Stopwatch = Stopwatch.StartNew();
		}
		m_Stopwatch.Reset();
		m_Stopwatch.Restart();
		m_EntityID = AOIHelper.CreateMonsterEntity(GetMonsterCreateData(), OnMonsterEntityCreateEnd, LoadPriority.High);
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
	}

	private EntityManager.CreateMonsterData GetMonsterCreateData()
	{
		Vector3 position = EntityManager.ControllingEntity.entity.data.GetPosition();
		Quaternion rotation = EntityManager.ControllingEntity.entity.data.GetRotation();
		Vector3 position2 = position + rotation * (Vector3.one * 5f);
		Quaternion identity = Quaternion.identity;
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(m_EnemyPackID);
		return new EntityManager.CreateMonsterData
		{
			position = position2,
			rotation = identity,
			networkState = EPlayerNetworkState.LocalControlled,
			configID = data.enemyId,
			lv = 1,
			defaultScene = Lens.Gameplay.Modules.BigWorld.EEntityScene.World,
			campType = ECampType.Monster,
			fightType = FightObjType.FOMonster,
			isWorldMonster = true,
			belongUnit = null,
			enemyPackId = m_EnemyPackID
		};
	}

	private void OnMonsterEntityCreateEnd(EntityHandle monsterHandle)
	{
		m_Stopwatch.Stop();
		m_Recorder.RecordLoadInfo(new LoadEntityTestInfo
		{
			type = "Monster",
			configId = m_EnemyPackID,
			costTime = m_Stopwatch.ElapsedMilliseconds,
			entityId = monsterHandle.entity.data.entityId,
			processInfo = m_ProcessInfo
		});
		End();
	}
}
