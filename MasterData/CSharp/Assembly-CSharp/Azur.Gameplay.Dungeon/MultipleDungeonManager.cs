using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.TeamMatch.Material;
using Protocal.Cs;
using Protocal.Scene;

namespace Azur.Gameplay.Dungeon;

public class MultipleDungeonManager : BasePlay
{
	private IMultipleDungeonPlayingManager m_PlayingManager;

	private bool m_IsAllTeamDead;

	private bool m_IsBattleSceneActive;

	private ITeamMatchBattleAdapter m_battleAdapter;

	public bool isAllTeamDead => m_IsAllTeamDead;

	public bool IsBattleSceneActive => m_IsBattleSceneActive;

	public ITeamMatchBattleAdapter CurBattleAdapter
	{
		get
		{
			if (m_battleAdapter == null)
			{
				m_battleAdapter = new TeamMatchBattleBaseAdapter();
				m_battleAdapter.Init();
			}
			return m_battleAdapter;
		}
	}

	public bool IsChestOpened => GetMultiplePlayingData()?.IsChestOpened ?? false;

	public bool IsFirstRewardClaimPending => GetMultiplePlayingData()?.IsFirstRewardClaimPending ?? false;

	public bool HasLocalStaminaRewardGivenUp => GetMultiplePlayingData()?.HasLocalStaminaRewardGivenUp ?? false;

	public IMultipleDungeonPlayingManager GetDungeonPlayingManager()
	{
		return m_PlayingManager;
	}

	protected override void OnCreate()
	{
		m_IsAllTeamDead = false;
		m_IsBattleSceneActive = false;
	}

	protected override void OnDispose()
	{
		m_IsAllTeamDead = false;
		m_IsBattleSceneActive = false;
		if (m_PlayingManager != null)
		{
			ClassManager.Free(m_PlayingManager);
			m_PlayingManager = null;
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_PlayingManager != null)
		{
			m_PlayingManager.Updata(deltaTime);
		}
	}

	public bool ServerBaseInfoSync(MultiCampaignBaseInfo baseInfo)
	{
		if (baseInfo == null)
		{
			return false;
		}
		if (m_PlayingManager == null)
		{
			m_PlayingManager = ClassManager.Get<MultiplePlayingManager>();
		}
		List<InitMapMember> playerLists = baseInfo.playerLists;
		if (playerLists != null && playerLists.Count > 1)
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData((int)baseInfo.dungeonId);
			if (data != null)
			{
				StoreManager.GetStore<TeamMatchStore>()?.CacheTeam(baseInfo.playerLists, data.id, (CampaignType)data.dungeonType);
			}
		}
		if (m_PlayingManager is MultiplePlayingManager multiplePlayingManager)
		{
			multiplePlayingManager.SyncServerBaseData(baseInfo);
		}
		AzurWorld.StaminaChestMgr.RefreshAllAfterMultiDungeonSync();
		return true;
	}

	public bool ServerSyncPlayStory(object data)
	{
		if (!(data is SCPlayerStoryStart data2))
		{
			return false;
		}
		if (m_PlayingManager == null)
		{
			return false;
		}
		if (m_PlayingManager is MultiplePlayingManager multiplePlayingManager)
		{
			multiplePlayingManager.OnSyncPlayStory(data2);
		}
		return true;
	}

	public bool ServerSyncStopStory(object data)
	{
		if (!(data is SCPlayerStoryStop data2))
		{
			return false;
		}
		if (m_PlayingManager == null)
		{
			return false;
		}
		if (m_PlayingManager is MultiplePlayingManager multiplePlayingManager)
		{
			multiplePlayingManager.OnSyncStopStory(data2);
		}
		return true;
	}

	public bool ServerInfoSync(object data)
	{
		if (!(data is MultiCampaignInfo multiCampaignInfo))
		{
			return false;
		}
		if (m_PlayingManager == null)
		{
			if (multiCampaignInfo.status == MultiCampaignStatus.McstQuit)
			{
				return false;
			}
			m_PlayingManager = ClassManager.Get<MultiplePlayingManager>();
		}
		if (multiCampaignInfo.status == MultiCampaignStatus.McstStart)
		{
			StoreManager.GetStore<MultiTeamStore>()?.ClearEndData();
		}
		bool flag = IsFirstWinTransition(multiCampaignInfo);
		if (multiCampaignInfo.status == MultiCampaignStatus.McstStart)
		{
			AzurWorld.StaminaChestMgr.ResetMultiDungeonChestPerformance();
		}
		m_PlayingManager.SyncServerData(data);
		MultipleCampaignRewardComponent.SyncServerInfo(multiCampaignInfo);
		AzurWorld.StaminaChestMgr.RefreshAllAfterMultiDungeonSync(flag);
		AzurWorld.DungeonEntrustManager.TryTriggerDungeonWin(multiCampaignInfo, flag);
		return true;
	}

	private bool IsFirstWinTransition(MultiCampaignInfo info)
	{
		if (info == null || info.status != MultiCampaignStatus.McstWin)
		{
			return false;
		}
		if (!m_IsBattleSceneActive)
		{
			return false;
		}
		MultiplePlayingData multiplePlayingData = GetMultiplePlayingData();
		if (multiplePlayingData == null)
		{
			return false;
		}
		MultiCampaignStatus getServerStage = multiplePlayingData.GetServerStage;
		if (getServerStage != MultiCampaignStatus.McstStart)
		{
			return getServerStage == MultiCampaignStatus.McstReady;
		}
		return true;
	}

	public int GetDungeonStar()
	{
		if (m_PlayingManager == null)
		{
			MJLog.LogError("多人副本没有数据初始化", ELogModule.Dungeon);
			return 0;
		}
		return m_PlayingManager.GetDungeonStar();
	}

	public bool EnterScene(int sceneId)
	{
		if (m_PlayingManager == null)
		{
			m_PlayingManager = ClassManager.Get<MultiplePlayingManager>();
		}
		m_PlayingManager.EnterScene(sceneId);
		m_IsBattleSceneActive = true;
		return true;
	}

	public bool LeaveScene(int sceneId)
	{
		m_IsAllTeamDead = false;
		m_PlayingManager?.LeaveScene(sceneId);
		m_IsBattleSceneActive = false;
		ClearBattleTeamDataOnLeave();
		return true;
	}

	private void ClearBattleTeamDataOnLeave(bool forceClear = false)
	{
		TeamMatchStore store = StoreManager.GetStore<TeamMatchStore>();
		if (store?.Beh != null && (forceClear || !store.Beh.IsCreateSTeamed()))
		{
			if (!store.Beh.IsCreateSTeamed())
			{
				StoreManager.GetStore<MultiTeamStore>()?.LeaveTeam((int)AzurWorld.playerMgr.myPlayerId, 0);
			}
			store.Beh.BattleData?.ClearBattleData();
		}
	}

	public ITeamMatchBattleAdapter SwitchBattleAdpater(MatchType matchType = MatchType.None)
	{
		if (m_battleAdapter != null && m_battleAdapter.GetMatchType() == matchType)
		{
			return m_battleAdapter;
		}
		ITeamMatchBattleAdapter teamMatchBattleAdapter = null;
		teamMatchBattleAdapter = ((matchType != MatchType.TeamMatch) ? ((ITeamMatchBattleAdapter)new TeamMatchBattleBaseAdapter()) : ((ITeamMatchBattleAdapter)new TeamMatchMaterialBattleAdapter()));
		teamMatchBattleAdapter.Init();
		m_battleAdapter = teamMatchBattleAdapter;
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.SwitchTeamMatchAdapter);
		return teamMatchBattleAdapter;
	}

	public void CheckMode()
	{
		if (CheckIsNewTeamDungeon())
		{
			SwitchBattleAdpater(MatchType.TeamMatch);
		}
		else
		{
			SwitchBattleAdpater();
		}
	}

	public bool CheckIsNewTeamDungeon()
	{
		int dungeonID = GetDungeonID();
		if (dungeonID == 0)
		{
			return false;
		}
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
		if (data == null)
		{
			return false;
		}
		if (data.dungeonType != 101 && data.dungeonType != 500)
		{
			return data.dungeonType == 1;
		}
		return true;
	}

	public bool CheckIsMaterialDungeon()
	{
		int dungeonID = GetDungeonID();
		if (dungeonID == 0)
		{
			return false;
		}
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
		if (data == null)
		{
			return false;
		}
		if (data.dungeonType != 101)
		{
			return data.dungeonType == 500;
		}
		return true;
	}

	public bool CheckIsCrisisCrusade()
	{
		int dungeonID = GetDungeonID();
		if (dungeonID == 0)
		{
			return false;
		}
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
		if (data == null)
		{
			return false;
		}
		return data.dungeonType == 1;
	}

	public bool CheckIsWin()
	{
		MultiplePlayingData multiplePlayingData = GetMultiplePlayingData();
		if (multiplePlayingData == null)
		{
			return false;
		}
		return multiplePlayingData.GetServerStage == MultiCampaignStatus.McstWin;
	}

	public int GetTeamMemberCount()
	{
		if (m_PlayingManager == null)
		{
			return 0;
		}
		PlayingMangerData playingMangerData = m_PlayingManager.GetPlayingMangerData();
		if (playingMangerData == null || playingMangerData.GetCurrentPlayingData == null)
		{
			return 0;
		}
		return playingMangerData.GetCurrentPlayingData.teamMemberCount;
	}

	public int GetDungeonID()
	{
		if (m_PlayingManager == null)
		{
			return 0;
		}
		PlayingMangerData playingMangerData = m_PlayingManager.GetPlayingMangerData();
		if (playingMangerData == null || playingMangerData.GetCurrentPlayingData == null)
		{
			return 0;
		}
		return playingMangerData.GetCurrentPlayingData.dungeonId;
	}

	public uint GetRewardClaimedNum()
	{
		return GetMultiplePlayingData()?.RewardClaimedNum ?? 0;
	}

	public void MarkLocalStaminaRewardGivenUp()
	{
		GetMultiplePlayingData()?.MarkLocalStaminaRewardGivenUp();
		HideLocalStaminaChestInteract();
	}

	private void HideLocalStaminaChestInteract()
	{
		if (AzurWorld.InteractMgr == null)
		{
			return;
		}
		List<WorldInteractObject> ret = new List<WorldInteractObject>();
		AzurWorld.InteractMgr.GetAllWorldInteracts(ref ret);
		for (int i = 0; i < ret.Count; i++)
		{
			WorldInteractObject worldInteractObject = ret.get_Item(i);
			if (worldInteractObject?.GetAction() is DungeonChestAction)
			{
				AzurWorld.InteractMgr.SetWorldInteractEnabled(worldInteractObject.GetSID(), enabled: false);
			}
		}
	}

	private MultiplePlayingData GetMultiplePlayingData()
	{
		return m_PlayingManager?.GetPlayingMangerData()?.GetCurrentPlayingData as MultiplePlayingData;
	}

	public int GetStaminaChestID()
	{
		IDungeonComponent dungeonComponent = m_PlayingManager?.GetMultipleDungeonPlaying()?.GetDungeonComponent(EDungeonComponentType.MultipleSettlementComponent);
		if (dungeonComponent != null && dungeonComponent is MultipleSettlementComponent multipleSettlementComponent)
		{
			return multipleSettlementComponent.GetBoxId;
		}
		return 0;
	}

	public bool CreateWorldMapByTag(List<int> tags)
	{
		if (m_PlayingManager?.GetMultipleDungeonPlaying()?.GetDungeonComponent(EDungeonComponentType.MultipleWorldUnitAppear) is MultipleWorldUnitAppearComponent multipleWorldUnitAppearComponent)
		{
			return multipleWorldUnitAppearComponent.CreateWorldMapByTag(tags);
		}
		return false;
	}

	public void UpdateBlackboardValue(VarList blackboardValue)
	{
		m_PlayingManager?.UpdateBlackboardValue(blackboardValue);
	}

	public bool QuitDungeon(bool isImmediately = false, bool clearBattleTeamData = false)
	{
		if (m_PlayingManager == null)
		{
			return false;
		}
		if (m_PlayingManager.GetMultipleDungeonPlaying() == null)
		{
			return false;
		}
		bool flag = m_PlayingManager.GetMultipleDungeonPlaying().QuitScene(isImmediately);
		if (flag)
		{
			m_IsBattleSceneActive = false;
			ClearBattleTeamDataOnLeave(clearBattleTeamData);
		}
		return flag;
	}

	public void SetAllTeamDead(bool isAllDead)
	{
		m_IsAllTeamDead = isAllDead;
	}
}
