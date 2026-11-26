using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class PopperPartyStore : BaseStore
{
	public class RoleInfo
	{
		public string icon;

		public int state;

		public string name;

		public int roleId;
	}

	public class AccountRank
	{
		public PopperPartyPlayerPlayStateInfo Info;

		public int Rank;
	}

	private bool m_isShowing = true;

	public List<PopperPartyPlayerInfo> LiveRoleList = new List<PopperPartyPlayerInfo>(10);

	public ulong curHeroGuid;

	public PopperPartySettlementSync AccountInfo;

	public List<AccountRank> AccountRankList;

	private bool isGetNewAccount;

	public PopperPartyMonitorSync PopperPartyMonitorData;

	private bool m_isGetKickNotify;

	public PopperPartyOutsideData PopperPartyOutsideData;

	private const string PageGameActivityParty = "pageGameActivityParty";

	private string PopperPartyKickStateKey;

	public bool IsShowing
	{
		get
		{
			return m_isShowing;
		}
		set
		{
			if (m_isShowing != value)
			{
				m_isShowing = value;
				EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.UpdateListShowState);
			}
		}
	}

	public PopperPartyCampaignInfo CampaignInfo { get; private set; }

	public PopperPartyStateInfo StateInfo { get; private set; }

	public PopperPartyPlayerStateInfo PlayerStateInfo { get; private set; }

	public PopperPartySkill PartySkill { get; private set; }

	public PopperPartyBompInfo BombInfo { get; private set; }

	public void TryExit()
	{
	}

	public void CastSkill()
	{
	}

	public override void Initialize()
	{
		PopperPartyKickStateKey = AzurWorld.playerMgr.myPlayerId + "_PopperPartyKickStateKey";
	}

	public override void Clear()
	{
		foreach (PopperPartyPlayerInfo liveRole in LiveRoleList)
		{
			if (IsSelf(liveRole.playerId))
			{
				AzurWorld.playerMgr.myPlayerData.heroData.GetHero((int)liveRole.controlHero)?.ClearDynamicData();
				break;
			}
		}
		PopperPartyMonitorData = null;
		AccountInfo = null;
		LiveRoleList.Clear();
		BombInfo = null;
		PlayerStateInfo = null;
		PartySkill = null;
		StateInfo = null;
		CampaignInfo = null;
	}

	public bool CanTriggerSkill()
	{
		return true;
	}

	public bool IsReadying()
	{
		if (StateInfo == null)
		{
			return true;
		}
		return StateInfo.state < PopperPartyState.PpcsStart;
	}

	public void SendCSProtoMultiCampaignPlayerLoadFinish()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoadFinish);
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.LoadFinish);
	}

	public void SendCSProtoMultiCampaignQuit()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoPopperPartyGetSettlement, null, null, isMask: false);
	}

	public void OnSCProtoPopperPartySettlementSync(int errorCode, PopperPartySettlementSync rsp)
	{
		AccountInfo = rsp;
		isGetNewAccount = true;
		Print(rsp);
		TryOpenAccount();
	}

	private void TryOpenAccount()
	{
		if (!isGetNewAccount || CampaignInfo == null)
		{
			return;
		}
		AccountInfo.playerLists.Sort((PopperPartyPlayerPlayStateInfo x, PopperPartyPlayerPlayStateInfo y) =>
		{
			if (x.state == PopperPartyPlayerPlayState.PpppsWin && y.state != PopperPartyPlayerPlayState.PpppsWin)
			{
				return -1;
			}
			if (x.state != PopperPartyPlayerPlayState.PpppsWin && y.state == PopperPartyPlayerPlayState.PpppsWin)
			{
				return 1;
			}
			bool flag = IsPlaying(x.playerId);
			bool flag2 = IsPlaying(y.playerId);
			if (flag && !flag2)
			{
				return -1;
			}
			if (!flag & flag2)
			{
				return 1;
			}
			if (x.playTime > y.playTime)
			{
				return -1;
			}
			return (x.playTime < y.playTime) ? 1 : (-x.playerId.CompareTo(y.playerId));
		});
		isGetNewAccount = false;
		AccountRankList = new List<AccountRank>(AccountInfo.playerLists.Count);
		int num = 0;
		for (int num2 = 0; num2 < AccountInfo.playerLists.Count; num2++)
		{
			AccountRank accountRank = new AccountRank
			{
				Info = AccountInfo.playerLists.get_Item(num2)
			};
			AccountRankList.Add(accountRank);
			num = (accountRank.Rank = ((accountRank.Info.state == PopperPartyPlayerPlayState.PpppsWin) ? 1 : (num + 1)));
		}
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.AccountNotity);
	}

	public void SCProtoToastNotify(int errorCode, ToastNotify rsp)
	{
		Print(rsp);
		VarList varList = VarList.Get();
		varList.AddObject(rsp);
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.TipNotity, varList);
	}

	public void SCCombExplode(int errorCode, PopperPartyPlayerStateInfo rsp)
	{
		Print(rsp);
		VarList varList = VarList.Get();
		varList.AddUint(rsp.playerId);
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.ExplodeNotity, varList);
	}

	public void Transf(uint playerId)
	{
		PopperPartyTransferBompReq data = ProtoFactory.Get<PopperPartyTransferBompReq>();
		NetManager.SendMessage(CSProtoIDType.CSProtoPopperPartyTransferBomp, data);
	}

	public void SCProtoPopperPartyCampaignSync(int errorCode, PopperPartyCampaignInfo rsp)
	{
		Print(rsp);
		CampaignInfo = rsp;
		SyncKiBoDuelHeroInfo(rsp.campaignHero);
		SCProtoPopperPartyStateSync(0, rsp.stateInfo);
		UpdateLiveRoleList();
		TryOpenAccount();
	}

	public void SyncKiBoDuelHeroInfo(CampaignHero info)
	{
		if (info != null)
		{
			ulong heroGuid = info.heroAttr.heroGuid;
			curHeroGuid = heroGuid;
			AzurWorld.playerMgr.myPlayerData.SyncOneHeroBaseInfo(info.heroItem);
			AzurWorld.playerMgr.myPlayerData.SyncHeroAttrInfo(info.heroAttr);
			if (info.move != null)
			{
				AzurWorld.playerMgr.myPlayerData.mapData.PopulatePos(info.move.pos.ToClientPos(), info.move.angle);
			}
		}
	}

	public void SCProtoPopperPartyStateSync(int errorCode, PopperPartyStateInfo rsp)
	{
		if (rsp != null)
		{
			Print(rsp);
			StateInfo = rsp;
			EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.UpdatePartyState);
		}
	}

	public void SCProtoPopperPartyPlayerStateSync(int errorCode, PopperPartyPlayerStateInfo rsp)
	{
		Print(rsp);
		PlayerStateInfo = rsp;
		if (CampaignInfo != null)
		{
			for (int i = 0; i < CampaignInfo.playerStateLists.Count; i++)
			{
				if (CampaignInfo.playerStateLists.get_Item(i).playerId == rsp.playerId)
				{
					CampaignInfo.playerStateLists.set_Item(i, rsp);
					break;
				}
			}
			VarList varList = VarList.Get();
			varList.AddUint(rsp.playerId);
			EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.UpdateRoleState, varList);
		}
		UpdateLiveRoleList();
	}

	public void SCProtoPopperPartyBompSync(int errorCode, PopperPartyBompInfo rsp)
	{
		Print(rsp);
		BombInfo = rsp;
		VarList varList = VarList.Get();
		varList.AddUint(rsp.playerId);
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.GetBombNotity, varList);
	}

	public void CSProtoPopperPartyMonitorSync(int errorCode, PopperPartyMonitorSync rsp)
	{
		Print(rsp);
		PopperPartyMonitorData = rsp;
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.PopperPartyMonitorSync);
	}

	public void CSProtoPopperPartyKickNotify(int errorCode, ProtoNullRsp rsp)
	{
		m_isGetKickNotify = true;
		PlayerPrefsUtility.SetInt(PopperPartyKickStateKey, 1, forceNoEncrypt: true);
		PlayerPrefsUtility.Save();
	}

	public void SCProtoPopperPartyOutsideDataSync(int errorCode, PopperPartyOutsideData rsp)
	{
		Print(rsp);
		PopperPartyOutsideData = rsp;
	}

	public bool HasGetKickNotify()
	{
		if (m_isGetKickNotify && PlayerPrefsUtility.GetInt(PopperPartyKickStateKey, 0, forceNoEncrypt: true) == 1)
		{
			return true;
		}
		return false;
	}

	public bool HasWorldShowKickNotify()
	{
		if (HasGetKickNotify() && AzurWorld.UIRestoreMgr.GetUIRestoreData("pageGameActivityParty").UIName != "pageGameActivityParty")
		{
			return true;
		}
		return false;
	}

	public void ShowKickTip()
	{
		if (HasGetKickNotify())
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_partygame_afk_result");
			pageCommonTipParams.useStaticBackGround = false;
			pageCommonTipParams.hideCancel = true;
			GameUtil.ShowCommonTip(pageCommonTipParams);
			PlayerPrefsUtility.SetInt(PopperPartyKickStateKey, 0, forceNoEncrypt: true);
			PlayerPrefsUtility.Save();
		}
		m_isGetKickNotify = false;
	}

	public bool CheckAFkForbidLimit()
	{
		if (PopperPartyOutsideData != null)
		{
			int num = (int)((double)PopperPartyOutsideData.banTime - TimeUtility.NowServer);
			if (num > 0)
			{
				WorldAdapter.ShowFlyMsg(string.Format(TDWordsTable.Get("ui_partygame_afk_forbid"), num));
				return true;
			}
		}
		return false;
	}

	private void Print(ProtoPoolBase rsp)
	{
		UIUtils.Print(rsp);
	}

	private void UpdateLiveRoleList()
	{
		LiveRoleList.Clear();
		if (CampaignInfo != null)
		{
			for (int i = 0; i < CampaignInfo.playerInfoLists.Count; i++)
			{
				LiveRoleList.Add(CampaignInfo.playerInfoLists.get_Item(i));
			}
		}
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.GetRoleList);
	}

	public PopperPartyPlayerInfo GetRoleInfo(uint playerId)
	{
		for (int i = 0; i < CampaignInfo.playerInfoLists.Count; i++)
		{
			if (CampaignInfo.playerInfoLists.get_Item(i).playerId == playerId)
			{
				return CampaignInfo.playerInfoLists.get_Item(i);
			}
		}
		return null;
	}

	public PopperPartyPlayerStateInfo GetRoleStateInfo(uint playerId)
	{
		for (int i = 0; i < CampaignInfo.playerStateLists.Count; i++)
		{
			if (CampaignInfo.playerStateLists.get_Item(i).playerId == playerId)
			{
				return CampaignInfo.playerStateLists.get_Item(i);
			}
		}
		return null;
	}

	public void CSProtoPopperPartyTransferBomp(int errorCode, ProtoNullRsp rsp)
	{
		Print(rsp);
	}

	public void SCProtoPopperPartySkillSync(int errorCode, PopperPartySkill rsp)
	{
		Print(rsp);
		PartySkill = rsp;
	}

	public void CSProtoPopperPartyCollectKiboCard(int errorCode, ProtoNullRsp rsp)
	{
		Print(rsp);
	}

	public int GetReaminCount()
	{
		int num = 0;
		for (int i = 0; i < CampaignInfo.playerStateLists.Count; i++)
		{
			if (IsPlaying(CampaignInfo.playerStateLists.get_Item(i).playerId))
			{
				num++;
			}
		}
		return num;
	}

	public bool IsPlaying(uint playerId)
	{
		for (int i = 0; i < CampaignInfo.playerStateLists.Count; i++)
		{
			PopperPartyPlayerStateInfo popperPartyPlayerStateInfo = CampaignInfo.playerStateLists.get_Item(i);
			if (popperPartyPlayerStateInfo.playerId == playerId)
			{
				bool flag = AzurWorld.popperPartyMgr.IsDead(popperPartyPlayerStateInfo.playerId);
				if (popperPartyPlayerStateInfo.state != PopperPartyPlayerState.CcpsQuit && !flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsSelf(uint playerId)
	{
		return playerId == AzurWorld.playerMgr.myPlayerId;
	}

	public bool HasWaitOtherPlayer()
	{
		if (CampaignInfo != null)
		{
			for (int i = 0; i < CampaignInfo.playerStateLists.Count; i++)
			{
				PopperPartyPlayerStateInfo popperPartyPlayerStateInfo = CampaignInfo.playerStateLists.get_Item(i);
				if (!IsSelf(popperPartyPlayerStateInfo.playerId) && (popperPartyPlayerStateInfo.state == PopperPartyPlayerState.CcpsLoad || popperPartyPlayerStateInfo.state == PopperPartyPlayerState.CcpsNone))
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint GetLineId()
	{
		if (CampaignInfo != null)
		{
			return CampaignInfo.lineId;
		}
		return 0u;
	}

	public static PopperPartyStore GetStore()
	{
		return StoreManager.GetStore<PopperPartyStore>();
	}
}
