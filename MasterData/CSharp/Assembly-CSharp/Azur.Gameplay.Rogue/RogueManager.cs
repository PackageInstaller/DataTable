using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueManager : BasePlay<ERogueEvent>
{
	private RogueFlowController m_RogueFlowController;

	private RogueNetRespondController m_RogueNetRespondController;

	public RogueNetRequestController netReq;

	public bool HasUnlocked => StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1401);

	public RogueGlobalData rogueGlobalData { get; private set; }

	public bool isInRogue => m_RogueFlowController != null;

	public bool isExistRogue
	{
		get
		{
			if (rogueProgressData != null)
			{
				return rogueProgressData.rogueId != 0;
			}
			return false;
		}
	}

	public RogueRunTimeData rogueRuntimeData => m_RogueFlowController?.rogueRunTimeData;

	public RoomEntityData roomEntityData => m_RogueFlowController?.roomEntityData;

	public RogueProgressData rogueProgressData { get; private set; }

	protected override void OnCreate()
	{
		base.OnCreate();
		CreateData();
		RegisterRed();
		netReq = new RogueNetRequestController();
		netReq.Create();
		m_RogueNetRespondController = new RogueNetRespondController();
		m_RogueNetRespondController.Create();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		ResetData();
		ClearRogueFlow();
		m_RogueNetRespondController?.Dispose();
		m_RogueNetRespondController = null;
		netReq?.Dispose();
		netReq = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_RogueFlowController?.Update(deltaTime);
	}

	private void CreateData()
	{
		rogueGlobalData = new RogueGlobalData();
	}

	private void RegisterRed()
	{
	}

	private bool CheckIllustratedReward(RedDotNode node)
	{
		if (!HasUnlocked)
		{
			return false;
		}
		return rogueGlobalData.rogueRewardData.GetCanReceived(ERogueHandBook.DragonHandBook, rogueGlobalData.rogueIllustratedData.GetUnlockedDragonNum());
	}

	private bool CheckStoryIllustratedReward(RedDotNode node)
	{
		if (!HasUnlocked)
		{
			return false;
		}
		return rogueGlobalData.rogueRewardData.GetCanReceived(ERogueHandBook.EventHandBook, rogueGlobalData.rogueStoryData.GetUnlockedStoryNum());
	}

	private void ResetData()
	{
		rogueGlobalData?.OnReset();
		rogueGlobalData = null;
	}

	private void EnterRogueFlow()
	{
		m_RogueFlowController = new RogueFlowController();
		m_RogueFlowController.Create();
		m_RogueFlowController.EnterRogue();
	}

	private void ExitRogueFlow()
	{
		m_RogueFlowController?.ExitRogue();
		m_RogueFlowController?.Dispose();
		m_RogueFlowController = null;
	}

	public void SyncRogueGlobalServerData(SCRogueGraphExtraInfoSync data)
	{
		int num;
		int num2;
		if (data.ShouldSerializeRogueId())
		{
			num = ((data.rogueId != 0) ? 1 : 0);
			if (num != 0)
			{
				num2 = 0;
				goto IL_002e;
			}
		}
		else
		{
			num = 0;
		}
		num2 = ((data.ShouldSerializeState() && data.state == 1) ? 1 : 0);
		goto IL_002e;
		IL_002e:
		bool flag = (byte)num2 != 0;
		if (num != 0)
		{
			if (this.rogueProgressData == null)
			{
				RogueProgressData rogueProgressData = (this.rogueProgressData = new RogueProgressData());
			}
			this.rogueProgressData.PopulateGlobalServerData(data);
			bool flag2 = data.ShouldSerializeState() && data.state == 1;
			if (!isInRogue & flag2)
			{
				EnterRogueFlow();
			}
			if (isInRogue && !flag2)
			{
				ExitRogueFlow();
			}
		}
		else if (!flag)
		{
			ClearRogueFlow();
		}
		rogueGlobalData.rogueChallengeData.PopulateGlobalServerData(data);
		rogueGlobalData.rogueSkillData.UnlockSkillGroup(data.skills);
	}

	public void ClearRogueFlow()
	{
		if (isInRogue)
		{
			ExitRogueFlow();
		}
		if (isExistRogue)
		{
			rogueProgressData?.OnReset();
			rogueProgressData = null;
		}
	}

	public void SyncDragonIllustrated(RogueItemSync info)
	{
		if (info == null)
		{
			return;
		}
		foreach (RogueDragonData dragonData in info.dragonDatas)
		{
			rogueGlobalData.rogueIllustratedData.GetDragonDataById((int)dragonData.itemId)?.Populate(dragonData);
		}
		AzurWorld.RedDotMgr.RefreshRedDot("RogueEntry_RogueIllustrated_RogueIllustratedReward");
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		m_RogueFlowController?.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}

	public void SyncStoryIllustrated(RogueGatherSync info)
	{
		if (info != null && info.gatherIds != null && info.gatherIds.Length != 0)
		{
			uint[] gatherIds = info.gatherIds;
			foreach (uint id in gatherIds)
			{
				rogueGlobalData.rogueStoryData.GetStoryIllustratedById((int)id)?.SetUnlocked();
			}
			AzurWorld.RedDotMgr.RefreshRedDot("RogueEntry_RogueStoryIllustrated_RogueStoryIllustratedReward");
		}
	}

	public void SyncTeamInfo(CSRogueTeam info)
	{
		if (info != null)
		{
			rogueGlobalData.rogueTeamData.RefreshTeamInfo(info);
		}
	}

	public void SyncRealTimeCarpWeight(RogueRealTimeCarpWeight info)
	{
		if (info == null)
		{
			return;
		}
		Dictionary<int, int> realTimeCarpWeight = rogueRuntimeData.realTimeCarpWeight;
		realTimeCarpWeight.Clear();
		foreach (RogueRealTimeCarpWeightUnit detail in info.details)
		{
			int carpType = (int)detail.carpType;
			realTimeCarpWeight.set_Item(carpType, (int)detail.carpWeight);
		}
	}
}
