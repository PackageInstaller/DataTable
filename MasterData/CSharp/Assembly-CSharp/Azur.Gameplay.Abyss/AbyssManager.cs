using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Abyss;

public class AbyssManager : BasePlay<EAbyssEvent>
{
	public AbyssNetRequestController NetRequest;

	public AbyssGlobalData abyssGlobalData;

	public List<uint> buffs = new List<uint>();

	private AbyssLevelUnit m_AbyssLevelUnit;

	private AbyssNetRespondController m_NetResponse;

	private AbbysStore m_abyssStore;

	private SCAbyssDungeonInfoSync m_PendingAbyssInfo;

	private SCAbyssDungeonEnemyHpSync m_PendingEnemyHpData;

	private int m_HpPercent = 100;

	public bool isInAbyss => m_AbyssLevelUnit != null;

	public int dungeonId => abyssGlobalData.currentDungeonId;

	public int GetHpPercent()
	{
		return m_HpPercent;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		NetRequest = new AbyssNetRequestController();
		NetRequest.Create();
		m_NetResponse = new AbyssNetRespondController();
		m_NetResponse.Create();
		m_abyssStore = StoreManager.GetStore<AbbysStore>();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		m_NetResponse?.Dispose();
		m_NetResponse = null;
		NetRequest?.Dispose();
		NetRequest = null;
		m_abyssStore = null;
		ExitAbyss();
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_AbyssLevelUnit?.Update(deltaTime);
	}

	public void EnterAbyss()
	{
		if (m_PendingAbyssInfo != null)
		{
			ProcessAbyssServerData(m_PendingAbyssInfo);
			m_PendingAbyssInfo = null;
		}
		if (!isInAbyss)
		{
			m_AbyssLevelUnit = AzurWorld.unitMatrix.ProduceAzurUnit<AbyssLevelUnit>();
			m_AbyssLevelUnit.Create();
			m_AbyssLevelUnit.ServerInfoSync(abyssGlobalData);
		}
	}

	public void ExitAbyss(int nextCityId = 0)
	{
		AzurWorld.SettlementMgr.Cancel();
		m_PendingAbyssInfo = null;
		if (isInAbyss)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(m_AbyssLevelUnit);
			m_AbyssLevelUnit = null;
		}
		if (nextCityId != abyssGlobalData.sceneId)
		{
			abyssGlobalData = default;
		}
	}

	public void SyncAbyssGlobalServerData(SCAbyssDungeonInfoSync info)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId == 0)
		{
			return;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(curWorldId);
		if (data == null)
		{
			CachePendingAbyssInfo(info);
			return;
		}
		TDWorldCity data2 = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(data.mapId);
		if (data2 == null)
		{
			CachePendingAbyssInfo(info);
		}
		else if (data2.WorldType != EWorldType.Abyss)
		{
			CachePendingAbyssInfo(info);
		}
		else
		{
			ProcessAbyssServerData(info);
		}
	}

	private void CachePendingAbyssInfo(SCAbyssDungeonInfoSync info)
	{
		if (info != null && info.ShouldSerializeDungeonId() && info.dungeonId != 0)
		{
			m_PendingAbyssInfo = info;
		}
	}

	private void ProcessAbyssServerData(SCAbyssDungeonInfoSync info)
	{
		int num;
		if (info != null && info.ShouldSerializeDungeonId())
		{
			num = ((info.dungeonId != 0) ? 1 : 0);
			if (num != 0)
			{
				TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData((int)info.abyssLevel);
				if (data != null)
				{
					m_abyssStore.UpdateAbyssProgressByDungeonInfo(data, info.dungeonId);
				}
			}
		}
		else
		{
			num = 0;
		}
		if (info != null && info.ShouldSerializeIsRetry() && info.isRetry)
		{
			ExitAbyss();
		}
		if (num != 0)
		{
			abyssGlobalData.PopulateGlobalServerData(info);
			m_AbyssLevelUnit?.ServerInfoSync(info);
			GameTime.RefreshSceneTime(abyssGlobalData.currentDungeonId);
		}
		else if (isInAbyss)
		{
			ExitAbyss();
		}
	}

	public void SyncAbyssMonsterBuffData(SCAbyssDungeonMonsterBuffSync info)
	{
		if (info != null)
		{
			buffs.Clear();
			if (info.buffIds != null)
			{
				info.buffIds.ToListNoAlloc(buffs);
			}
		}
	}

	public void SyncAbyssLevelEndServerData(SCAbyssDungeonEndSync info)
	{
		if (info != null)
		{
			m_AbyssLevelUnit?.ServerEndInfoSync(info);
			CampaignStatusType state = info.state;
			abyssGlobalData.settleType = state;
			DispatchEvent(EAbyssEvent.AbyssSettle, VarList.Get() < (int)state);
			if (state == CampaignStatusType.CstWin || state == CampaignStatusType.CstLose)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < (int)state);
			}
			if (state == CampaignStatusType.CstLose)
			{
				AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.AbyssFail, ESettleCondition.SkillEnd);
			}
			DispatchEvent(EAbyssEvent.AbyssLeaveBattle);
			BattleManager.relationGraph.ClearRelationGraph();
			BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
		}
	}

	public void SyncAbyssBossIntroData(SCAbyssBossIntro info)
	{
		if (info != null)
		{
			DispatchEvent(EAbyssEvent.AbyssBossIntroStart, VarList.Get() < (int)info.stageId < (int)info.targetId);
		}
	}

	public void SyncAbyssEnemyHpData(SCAbyssDungeonEnemyHpSync hpSyncInfo)
	{
		if (hpSyncInfo != null)
		{
			GetAbyssEnemyHp(hpSyncInfo.enemyHpLists);
		}
	}

	public void GetAbyssEnemyHp(List<AbyssDungeonMonsterHpNode> monsterHpNodes)
	{
		if (monsterHpNodes != null && monsterHpNodes.Count != 0)
		{
			AbyssDungeonMonsterHpNode abyssDungeonMonsterHpNode = monsterHpNodes.get_Item(0);
			if (abyssDungeonMonsterHpNode.maxHp != 0)
			{
				int value = (int)((float)abyssDungeonMonsterHpNode.hp / (float)abyssDungeonMonsterHpNode.maxHp * 100f);
				m_HpPercent = Mathf.Clamp(value, 0, 100);
				DispatchEvent(EAbyssEvent.AbyssEnemyHpUpdated, VarList.Get() < m_HpPercent);
			}
		}
	}

	public int GetLimitTime()
	{
		return m_AbyssLevelUnit?.abyssLevelData.limitTime ?? 0;
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		m_AbyssLevelUnit?.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}
}
