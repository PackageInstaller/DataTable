using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public sealed class MyPlayerService : BasePlayerController
{
	protected override void OnCreate()
	{
		ListenNetMsg(CSProtoIDType.CSProtoEnterGame, OnEnterGame);
		ListenNetMsg(CSProtoIDType.CSProtoSyncPlayerData, OnSyncPlayerData);
		ListenNetMsg(CSProtoIDType.CSProtoTransformSync, OnSyncKiBoTransform);
		ListenNetMsg(CSProtoIDType.CSProtoWorldMapSync, OnSyncWorldMap);
		ListenNetMsg(CSProtoIDType.CSProtoTrialDatas, OnSocket_CSProtoTrialDatas);
		ListenNetMsg(CSProtoIDType.CSProtoEnterGameCallbackStart, OnSocket_CSProtoEnterGameCallbackStart);
		ListenNetMsg(CSProtoIDType.CSProtoDayChanged, OnSocket_CSProtoDayChanged);
		ListenNetMsg(CSProtoIDType.CSProtoRogueLikeHeroInfoSync, OnSocket_CSProtoRogueLikeHeroInfoSync);
		ListenNetMsg(CSProtoIDType.CSProtoAbyssHeroInfoSync, OnSocket_CSProtoAbyssHeroInfoSync);
		ListenNetMsg(CSProtoIDType.SCProtoClothesInfoSync, OnClothesInfoSync);
		ListenNetMsg(CSProtoIDType.SCProtoHeroSkinMessageSync, OnHeroSkinMessageSync);
		ListenNetMsg(CSProtoIDType.SCProtoHeroSkinUnLockSync, OnHeroSkinUnLockSync);
	}

	protected override void OnDestroy()
	{
	}

	private void OnEnterGame(int protoId, object netInfo)
	{
		if (netInfo is SCEnterGame sCEnterGame)
		{
			DealPlayerData(sCEnterGame.data, isEnterGame: true);
			if (sCEnterGame.globalZoneId != 0)
			{
				m_PlayerMgr.myPlayerData.globalZoneId = sCEnterGame.globalZoneId;
			}
		}
	}

	private void OnSyncPlayerData(int protoId, object netInfo)
	{
		if (netInfo is PlayerData data)
		{
			DealPlayerData(data, isEnterGame: false);
		}
	}

	private void OnSyncKiBoTransform(int msgId, object obj)
	{
		if (obj is CSTransformSync cSTransformSync)
		{
			if (cSTransformSync.curTranId == 0)
			{
				m_PlayerMgr.Dispatch(EPlayerEvent.EKIBoTransformServerEvent, VarList.Get() < value: false);
			}
			else
			{
				m_PlayerMgr.Dispatch(EPlayerEvent.EKIBoTransformServerEvent, VarList.Get() < value: true < cSTransformSync.detailData.heroId < (int)cSTransformSync.curTranId < (int)cSTransformSync.curLevel);
			}
		}
	}

	public void OnSyncWorldMap(int protoId, object netInfo)
	{
		if (!(netInfo is WorldMapNotify { mapInfo: not null } worldMapNotify) || worldMapNotify.mapInfo.players == null)
		{
			return;
		}
		List<WorldMapPlayer> players = worldMapNotify.mapInfo.players;
		for (int i = 0; i < players.Count; i++)
		{
			if (m_PlayerMgr.myPlayerId == players.get_Item(i).playerId)
			{
				SyncMyPlayerMapData(players.get_Item(i));
				if (worldMapNotify.cmd == 256)
				{
					m_PlayerMgr.SyncMyPlayerMoveOnEnterScene(worldMapNotify);
				}
			}
		}
	}

	public void OnSocket_CSProtoTrialDatas(int protoId, object netInfo)
	{
		if (!(netInfo is CSTrialDatas cSTrialDatas))
		{
			return;
		}
		m_PlayerMgr.myPlayerData.petData.SyncTrialPetBaseInfo(cSTrialDatas.trialPets);
		foreach (HeroItemInfo trialHero in cSTrialDatas.trialHeros)
		{
			if (m_PlayerMgr.myPlayerData.heroData.GetHero(trialHero.guid)?.trailPetId != trialHero.trialPet)
			{
				AzurWorld.heroMgr.Dispatch(EHeroEvent.ESyncHeroWearPet, VarList.Get() < trialHero.guid < trialHero.trialPet);
			}
			m_PlayerMgr.myPlayerData.heroData.SyncOneHeroBaseInfo(trialHero);
		}
	}

	private void OnSocket_CSProtoEnterGameCallbackStart(int protoId, object netInfo)
	{
		uint playerId = 0u;
		if (netInfo is SCEnterGameCallbackStart sCEnterGameCallbackStart)
		{
			playerId = sCEnterGameCallbackStart.playerId;
		}
		else if (netInfo is SCEnterGame sCEnterGame)
		{
			playerId = sCEnterGame.playerId;
		}
		m_PlayerMgr.myPlayerData.playerId = playerId;
		m_PlayerMgr.myPlayerData.baseInfoData?.PopulatePlayerId(playerId);
		if (AzurWorld.MultiPlayerCityMgr != null)
		{
			AzurWorld.MultiPlayerCityMgr.RefreshCurPlayerUISwitch();
		}
		Singleton<AzurCrashManager>.Instance.SetUserId(playerId.ToString());
		MJLog.Instance.UpdateWebUpLoadLog(string.Empty, playerId);
	}

	private void OnSocket_CSProtoDayChanged(int protoId, object netInfo)
	{
		LuaShitManager.GetTable("L_GameStore").DoAction("call", "gameStore_refreshDayChange");
		m_PlayerMgr.DispatchEvent(EPlayerEvent.ERefreshDayChange);
	}

	private void OnSocket_CSProtoRogueLikeHeroInfoSync(int protoId, object netInfo)
	{
		if (!(netInfo is SCRogueLikeHeroInfoSync sCRogueLikeHeroInfoSync))
		{
			return;
		}
		if (sCRogueLikeHeroInfoSync.pets != null)
		{
			m_PlayerMgr.myPlayerData.petData.SyncRoguePetBaseInfo(sCRogueLikeHeroInfoSync.pets);
		}
		if (sCRogueLikeHeroInfoSync.heros == null)
		{
			return;
		}
		foreach (HeroItemInfo hero in sCRogueLikeHeroInfoSync.heros)
		{
			if (m_PlayerMgr.myPlayerData.heroData.GetHero(hero.guid)?.petId != hero.petId)
			{
				AzurWorld.heroMgr.Dispatch(EHeroEvent.ESyncHeroWearPet, VarList.Get() < hero.guid < hero.petId);
			}
			m_PlayerMgr.myPlayerData.heroData.SyncOneHeroBaseInfo(hero);
		}
	}

	private void OnSocket_CSProtoAbyssHeroInfoSync(int protoId, object netInfo)
	{
		if (!(netInfo is SCAbyssHeroInfoSync sCAbyssHeroInfoSync))
		{
			return;
		}
		StoreManager.GetStore<AbbysStore>().SyncDungeonLevelSnapshot(sCAbyssHeroInfoSync);
		if (sCAbyssHeroInfoSync.pets != null)
		{
			m_PlayerMgr.myPlayerData.petData.SyncAbbysPetBaseInfo(sCAbyssHeroInfoSync.pets);
		}
		if (sCAbyssHeroInfoSync.heros == null)
		{
			return;
		}
		foreach (HeroItemInfo hero in sCAbyssHeroInfoSync.heros)
		{
			if (m_PlayerMgr.myPlayerData.heroData.GetHero(hero.guid)?.petId != hero.petId)
			{
				AzurWorld.heroMgr.Dispatch(EHeroEvent.ESyncHeroWearPet, VarList.Get() < hero.guid < hero.petId);
			}
			m_PlayerMgr.myPlayerData.heroData.SyncOneHeroBaseInfo(hero);
		}
	}

	private void OnClothesInfoSync(int protoId, object netInfo)
	{
		if (netInfo is SCClothesInfo clothesInfo)
		{
			m_PlayerMgr.myPlayerData.SyncClothesInfo(clothesInfo);
		}
	}

	private void OnHeroSkinMessageSync(int protoId, object netInfo)
	{
		if (netInfo is SCHeroSkinMessageSync info)
		{
			m_PlayerMgr.myPlayerData.heroData.SyncHeroClothingOwned(info);
		}
	}

	private void OnHeroSkinUnLockSync(int protoId, object netInfo)
	{
		if (netInfo is SCHeroSkinUnlockSync info)
		{
			m_PlayerMgr.myPlayerData.heroData.OnHeroSkinUnLockSync(info);
		}
	}

	private void DealPlayerData(PlayerData data, bool isEnterGame)
	{
		if (data == null)
		{
			return;
		}
		if (data.sbagInfos != null)
		{
			AzurWorld.BagMgr.rsp_syncBagInfo(data.sbagInfos);
			m_PlayerMgr.Dispatch(EPlayerEvent.ESyncBagInfo);
		}
		if (data.basicInfo != null)
		{
			SyncPlayerBaseInfo(data.basicInfo);
			if (data.basicInfo.wardrobe != null)
			{
				LuaShitManager.GetTable("L_PlayerStore").DoAction("refreshModInfo", data.basicInfo.wardrobe);
			}
			m_PlayerMgr.Dispatch(EPlayerEvent.ERefreshPlayerBaseDataEvent);
		}
		if (data.guideInfos != null)
		{
			LuaShitManager.GetTable("L_GuideStore").DoAction("rsp_syncGuideData", data.guideInfos);
		}
		if (data.attrInfos != null)
		{
			m_PlayerMgr.myPlayerData.SyncPlayerAttrInfo(data.attrInfos);
			if (data.attrInfos.attrs != null)
			{
				LuaShitManager.GetTable("L_PlayerStore").DoAction("syncAttrInfo", data.attrInfos.attrs, m_PlayerMgr.myPlayerData.baseInfoData.level);
			}
			if (data.attrInfos.actAttrs != null)
			{
				LuaShitManager.GetTable("L_PlayerStore").DoAction("syncActAttrInfo", data.attrInfos.actAttrs);
			}
		}
		if (data.herosInfo != null)
		{
			AzurWorld.heroMgr.SyncMyPlayerHeroData(data.herosInfo, isEnterGame);
		}
		if (data.groupMgrs != null)
		{
			AzurWorld.formationMgr.SyncMyPlayerFormationData(data.groupMgrs);
		}
		if (data.soulessenceInfos != null)
		{
			AzurWorld.SoulEssenceMgr.rsp_syncSoulEssence(data.soulessenceInfos, isEnterGame);
		}
		if (data.basicInfo != null && data.basicInfo.lockSystems != null)
		{
			StoreManager.GetStore<SystemUnlockStore>().RspSyncLockSystem(data.basicInfo.lockSystems);
		}
		if (isEnterGame)
		{
			Singleton<GameSettingManager>.GetInstance().SyncServerSettings(data.settings);
			StoreManager.GetStore<HomeStore>().SyncServerHomeSettings(data.homeSettings);
			AzurWorld.IntegrateMgr?.SystemUnlockModule?.SyncClientCustomOptions(data.customOptions);
			StoreManager.GetStore<MapStore>().SyncMythicalPetExploreTipCustomOptions(data.customOptions);
			StoreManager.GetStore<MainCityTaskUIControlStore>().SetLoginMark(isLogin: true);
		}
		GameTime.OnServerSyncPlayerData();
		m_PlayerMgr.Dispatch(EPlayerEvent.EServerSyncPlayerData);
	}

	public void SyncMyPlayerMapData(WorldMapPlayer info)
	{
		if (info != null)
		{
			ulong mountId = m_PlayerMgr.myPlayerData.mapData.GetMountId();
			WorldMapPlayerMountStatusType mountStatus = m_PlayerMgr.myPlayerData.mapData.GetMountStatus();
			WorldMapPlayerStatusType playerState = (WorldMapPlayerStatusType)m_PlayerMgr.myPlayerData.mapData.GetPlayerState();
			m_PlayerMgr.myPlayerData.mapData.Populate(info);
			SyncMyPlayerMapMount(mountId, (int)mountStatus, info.mount, (int)info.mountStatus);
			SyncMyPlayerMapStatus(playerState, info);
		}
	}

	private void SyncMyPlayerMapMount(ulong curMountId, int curMountState, ulong newMountId, int newMountState)
	{
		if (curMountId == newMountId && curMountState != newMountState && curMountState != 0)
		{
			AzurWorld.mountMgr.Dispatch(EMountEvent.ERefreshMountStatus, VarList.Get() < curMountState);
		}
		if (curMountId != newMountId || curMountState != newMountState)
		{
			bool flag = curMountId != newMountId;
			bool value = curMountState != newMountState;
			if (flag && curMountId != 0 && newMountId != 0 && AzurWorld.Instance.WorldStarted)
			{
				m_PlayerMgr.myPlayerUnitAdapter.SwitchToMountMainControl();
			}
			VarList varList = VarList.Get();
			varList.AddBool(flag);
			varList.AddULong(newMountId);
			varList.AddBool(value);
			varList.AddInt(newMountState);
			AzurWorld.mountMgr.Dispatch(EMountEvent.EMountChangeMount, varList);
		}
	}

	private void SyncMyPlayerMapStatus(WorldMapPlayerStatusType curStatus, WorldMapPlayer nextInfo)
	{
		WorldMapPlayerStatusType status = (WorldMapPlayerStatusType)nextInfo.status;
		if (curStatus == status)
		{
			return;
		}
		MoveInfo moveInfo = null;
		if (nextInfo.moves != null && nextInfo.moves.Count > 0)
		{
			List<MoveInfo> moves = nextInfo.moves;
			moveInfo = moves.get_Item(moves.Count - 1);
		}
		if ((!AzurWorld.Instance.WorldStarted && !LuaShitManager.GetTable("L_BattleStore").DoFunc<bool>("getIsInBattle")) || (nextInfo.reason == 1 && curStatus == WorldMapPlayerStatusType.WmpstMount))
		{
			return;
		}
		if (curStatus == WorldMapPlayerStatusType.WmpstMount)
		{
			if (!MountUtil.CheckSceneCanMount())
			{
				return;
			}
			if (moveInfo != null && moveInfo.moveStatus == 1)
			{
				AzurWorld.mountMgr.TempDispatchLeaveMount(isForce: true);
			}
		}
		switch (status)
		{
		case WorldMapPlayerStatusType.WmpstNormal:
			AzurWorld.formationMgr.TempDispatchSwitchToFormation();
			break;
		case WorldMapPlayerStatusType.WmpstMount:
			if (MountUtil.CheckSceneCanMount())
			{
				AzurWorld.mountMgr.TempDispatchRideMount();
			}
			break;
		}
	}

	private void SyncPlayerBaseInfo(PlayerBasicInfo data)
	{
		if (data != null)
		{
			m_PlayerMgr.myPlayerData.baseInfoData.Populate(data);
			m_PlayerMgr.myPlayerData.SyncPlayerWardrobeInfo(data);
		}
	}
}
