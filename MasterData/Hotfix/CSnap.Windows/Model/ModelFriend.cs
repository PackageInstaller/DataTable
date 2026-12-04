#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace Model;

public class ModelFriend : ModelBase
{
	private const int MaxFriendSlot_GameConstId = 10019;

	private int MaxFriendSlot;

	private Dictionary<uint, FriendBaseInfo> _friendInfoDic = new Dictionary<uint, FriendBaseInfo>();

	private Dictionary<uint, FriendStateInfo> _dicFriendStateInfo = new Dictionary<uint, FriendStateInfo>();

	private HashSet<uint> _friendList = new HashSet<uint>();

	private HashSet<uint> _blackList = new HashSet<uint>();

	private HashSet<uint> _recommendList = new HashSet<uint>();

	private HashSet<uint> _friendApplyFormList = new HashSet<uint>();

	private HashSet<uint> _friendApplyToList = new HashSet<uint>();

	private HashSet<uint> _recentTeamList = new HashSet<uint>();

	private List<uint> _serchUserList = new List<uint>();

	private uint _displayUserId;

	private FriendUIData _displayFriendData;

	private Dictionary<FRIEND_VIEW_TYPE, bool> _redFriendArray = new Dictionary<FRIEND_VIEW_TYPE, bool>();

	private List<Action> _refreshFriendActions = new List<Action>();

	private bool _refreshFriend;

	public bool IsControlMode { get; set; }

	protected override void Ctor()
	{
		base.Ctor();
		BindServerMessage(typeof(SC_ApplyFriend), On_SC_ApplyFriend);
		BindServerMessage(typeof(SC_DealFriendApplication), On_SC_DealFriendApplication);
		BindServerMessage(typeof(SC_DelFriend), On_SC_DelFriend);
		BindServerMessage(typeof(SC_BlackFriend), On_SC_BlackFriend);
		BindServerMessage(typeof(SC_DeleteBlackFriend), On_SC_DeleteBlackFriend);
		BindServerMessage(typeof(SC_UpdateFriendBaseInfo), On_SC_UpdateFriendBaseInfo);
		BindServerMessage(typeof(SC_FriendInfo), On_SC_FriendInfo);
		BindServerMessage(typeof(SC_FriendViewListNew), On_SC_FriendViewListNew);
		BindServerMessage(typeof(SC_SearchFriend), On_SC_SearchFriend);
		BindServerMessage(typeof(SC_FuzzySearchFriend), On_SC_SearchFriends);
		BindServerMessage(typeof(SC_ViewFriend), On_SC_ViewFriend);
		BindServerMessage(typeof(SC_UpdateFriendOnlineState), On_SC_UpdateFriendOnlineState);
	}

	protected override void Dtor()
	{
		base.Dtor();
	}

	protected override void OnReset()
	{
		_friendInfoDic.Clear();
		_friendList.Clear();
		_blackList.Clear();
		_recommendList.Clear();
		_friendApplyFormList.Clear();
		_friendApplyToList.Clear();
		_recentTeamList.Clear();
		_serchUserList.Clear();
		_refreshFriendActions.Clear();
		_refreshFriend = false;
		foreach (KeyValuePair<uint, FriendStateInfo> item in _dicFriendStateInfo)
		{
			GenericPool<FriendStateInfo>.Release(item.Value);
		}
		_dicFriendStateInfo.Clear();
	}

	public override bool OnCheckNavigateUI(int tbId)
	{
		switch (PbConfigManager.GetTables().TbNavigate.Get(tbId).Type)
		{
		case 1800:
			OpenFriendMainWindow();
			return true;
		case 1810:
			OpenFriendMainWindow();
			return true;
		case 1820:
			OpenFriendMainWindow(FRIEND_VIEW_TYPE.ViewApply);
			return true;
		case 1830:
			OpenFriendMainWindow(FRIEND_VIEW_TYPE.ViewRecommend);
			return true;
		case 1840:
			OpenFriendMainWindow(FRIEND_VIEW_TYPE.ViewBlack);
			return true;
		default:
			return false;
		}
	}

	private FriendStateInfo GetFriendInfo(uint uId)
	{
		if (_dicFriendStateInfo.TryGetValue(uId, out var value))
		{
			return value;
		}
		value = GenericPool<FriendStateInfo>.Get();
		_dicFriendStateInfo.set_Item(uId, value);
		return value;
	}

	public void RefreshFriend(Action callBack = null)
	{
		if (callBack != null)
		{
			_refreshFriendActions.Add(callBack);
		}
		if (!_refreshFriend)
		{
			Req_ViewFriend(FRIEND_VIEW_TYPE.ViewFriend);
			_refreshFriend = true;
		}
	}

	public void RefreshFriendCallBack()
	{
		List<Action> refreshFriendActions = _refreshFriendActions;
		_refreshFriendActions = new List<Action>();
		_refreshFriend = false;
		for (int i = 0; i < refreshFriendActions.Count; i++)
		{
			refreshFriendActions.get_Item(i)();
		}
	}

	public List<uint> GetViewTypeList(FRIEND_VIEW_TYPE type)
	{
		List<uint> result = new List<uint>();
		switch (type)
		{
		case FRIEND_VIEW_TYPE.ViewFriend:
			result = _friendList.ToList();
			break;
		case FRIEND_VIEW_TYPE.ViewBlack:
			result = _blackList.ToList();
			break;
		case FRIEND_VIEW_TYPE.ViewRecommend:
			result = _recommendList.ToList();
			break;
		case FRIEND_VIEW_TYPE.ViewApply:
			result = _friendApplyFormList.ToList();
			break;
		case FRIEND_VIEW_TYPE.ViewRecentBattle:
			result = _recentTeamList.ToList();
			break;
		}
		return result;
	}

	public List<uint> GetSerchList()
	{
		return _serchUserList;
	}

	public bool TryGetFriendInfo(uint uid, out FriendBaseInfo info)
	{
		info = null;
		if (_friendInfoDic.TryGetValue(uid, out info))
		{
			return true;
		}
		return false;
	}

	public void RemoveFeiendInfo(uint uid)
	{
		if (_friendInfoDic.ContainsKey(uid))
		{
			_friendInfoDic.Remove(uid);
		}
	}

	public bool TryGetFriendStateInfo(uint uid, out FriendStateInfo info)
	{
		if (_dicFriendStateInfo.TryGetValue(uid, out info))
		{
			return true;
		}
		return false;
	}

	public void AddOrUpdateFriendInfo(FriendBaseInfo info)
	{
		if (info != null && info.BaseSimpleShow.UserId != 0)
		{
			_friendInfoDic.set_Item(info.BaseSimpleShow.UserId, info);
		}
	}

	public FriendBaseInfo UserBaseSimpleShow2FriendBaseInfo(UserBaseSimpleShow userInfo)
	{
		return new FriendBaseInfo
		{
			BaseSimpleShow = userInfo
		};
	}

	public EFriendType CheckFriendType(uint userId)
	{
		if (_friendList.Contains(userId))
		{
			return EFriendType.Friend;
		}
		if (_friendApplyFormList.Contains(userId))
		{
			return EFriendType.ApplyFrom;
		}
		if (_friendApplyToList.Contains(userId))
		{
			return EFriendType.ApplyTo;
		}
		if (_blackList.Contains(userId))
		{
			return EFriendType.Black;
		}
		if (_recentTeamList.Contains(userId))
		{
			return EFriendType.RecentTeam;
		}
		return EFriendType.Stranger;
	}

	public void OpenFriendMainWindow(FRIEND_VIEW_TYPE type = FRIEND_VIEW_TYPE.ViewFriend)
	{
		if (MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(FunctionConst.FunctionType.Friend, showTips: true))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("FriendMainWindowController", new FriendMainWindowData(type));
		}
	}

	public void OpenFriendInfoWindow(uint userId, Transform cast, bool isInvite = false, bool isJoin = false)
	{
		if (TryGetFriendInfo(userId, out var info))
		{
			OpenFriendInfoWindow(info, cast, isInvite, isJoin);
			return;
		}
		_displayUserId = userId;
		_displayFriendData = new FriendUIData(null, cast, isInvite, isJoin);
		Req_SearchFriend(userId);
	}

	public void OpenFriendInfoWindow(UserBaseSimpleShow playerInfo, Transform cast)
	{
		if (playerInfo != null && playerInfo.UserId != 0)
		{
			FriendBaseInfo friendInfo = UserBaseSimpleShow2FriendBaseInfo(playerInfo);
			OpenFriendInfoWindow(friendInfo, cast);
		}
	}

	public void OpenFriendInfoWindow(FriendBaseInfo friendInfo, Transform cast, bool isInvite = false, bool isJoin = false)
	{
		if (friendInfo.BaseSimpleShow.UserId == 0)
		{
			CSnapLogInstance.Error("OpenFriendInfoWindow   玩家id不合法  = " + friendInfo.BaseSimpleShow.UserId);
			return;
		}
		FriendUIData param = new FriendUIData(friendInfo, cast, isInvite, isJoin);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FriendInfoFloatingPanelController", param);
	}

	public int FriendListSort(uint a, uint b)
	{
		if (!TryGetFriendInfo(a, out var info) || !TryGetFriendInfo(b, out var info2))
		{
			if (a <= b)
			{
				return 0;
			}
			return 1;
		}
		if (info.State != info2.State)
		{
			if (info.State == 0)
			{
				return 1;
			}
			if (info2.State == 0)
			{
				return -1;
			}
			return info.State - info2.State;
		}
		if (info.State == 0 && info.LastOnlineTime != info2.LastOnlineTime)
		{
			if (info2.LastOnlineTime <= info.LastOnlineTime)
			{
				return -1;
			}
			return 1;
		}
		int num = info2.BaseSimpleShow.Level - info.BaseSimpleShow.Level;
		if (num != 0)
		{
			return num;
		}
		if (a <= b)
		{
			return 0;
		}
		return 1;
	}

	public int GetMaxFriendSlot()
	{
		if (MaxFriendSlot == 0)
		{
			GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10019);
			if (gameConst != null && gameConst.IntData > 0)
			{
				MaxFriendSlot = gameConst.IntData;
			}
		}
		return MaxFriendSlot;
	}

	public void Req_ApplyFriend(uint userId, bool isAi = false)
	{
		CS_ApplyFriend cS_ApplyFriend = GenericPool<CS_ApplyFriend>.Get();
		cS_ApplyFriend.TargetUserId = userId;
		NetManager.Instance.Send(cS_ApplyFriend);
		GenericPool<CS_ApplyFriend>.Release(cS_ApplyFriend, collectionCheck: false);
	}

	public void Req_DealFriendApplication(uint userId, bool agree)
	{
		CS_DealFriendApplication cS_DealFriendApplication = GenericPool<CS_DealFriendApplication>.Get();
		cS_DealFriendApplication.TargetUserId = userId;
		cS_DealFriendApplication.Agree = agree;
		NetManager.Instance.Send(cS_DealFriendApplication);
		GenericPool<CS_DealFriendApplication>.Release(cS_DealFriendApplication, collectionCheck: false);
	}

	public void Req_DealAllFriendApplication(bool isAgree)
	{
		CS_DealAllFriendApplication cS_DealAllFriendApplication = GenericPool<CS_DealAllFriendApplication>.Get();
		cS_DealAllFriendApplication.Agree = isAgree;
		NetManager.Instance.Send(cS_DealAllFriendApplication);
		GenericPool<CS_DealAllFriendApplication>.Release(cS_DealAllFriendApplication, collectionCheck: false);
	}

	public void Req_DelFriend(uint userId)
	{
		CS_DelFriend cS_DelFriend = GenericPool<CS_DelFriend>.Get();
		cS_DelFriend.TargetUserId = userId;
		NetManager.Instance.Send(cS_DelFriend);
		GenericPool<CS_DelFriend>.Release(cS_DelFriend, collectionCheck: false);
	}

	public void Req_BlackFriend(uint userId)
	{
		CS_BlackFriend cS_BlackFriend = GenericPool<CS_BlackFriend>.Get();
		cS_BlackFriend.TargetUserId = userId;
		NetManager.Instance.Send(cS_BlackFriend);
		GenericPool<CS_BlackFriend>.Release(cS_BlackFriend, collectionCheck: false);
	}

	public void Req_DeleteBlackFriend(uint userId)
	{
		CS_DeleteBlackFriend cS_DeleteBlackFriend = GenericPool<CS_DeleteBlackFriend>.Get();
		cS_DeleteBlackFriend.TargetUserId = userId;
		NetManager.Instance.Send(cS_DeleteBlackFriend);
		GenericPool<CS_DeleteBlackFriend>.Release(cS_DeleteBlackFriend, collectionCheck: false);
	}

	public void Req_RecommendFriends()
	{
		CS_RecommendFriends cS_RecommendFriends = GenericPool<CS_RecommendFriends>.Get();
		NetManager.Instance.Send(cS_RecommendFriends);
		GenericPool<CS_RecommendFriends>.Release(cS_RecommendFriends, collectionCheck: false);
	}

	public void Req_SearchFriend(uint userId)
	{
		CS_SearchFriend cS_SearchFriend = GenericPool<CS_SearchFriend>.Get();
		cS_SearchFriend.TargetUserId = userId;
		NetManager.Instance.Send(cS_SearchFriend);
		GenericPool<CS_SearchFriend>.Release(cS_SearchFriend, collectionCheck: false);
	}

	public void Req_SearchFriend(string searchPrefix)
	{
		CS_FuzzySearchFriend cS_FuzzySearchFriend = GenericPool<CS_FuzzySearchFriend>.Get();
		cS_FuzzySearchFriend.SearchPrefix = searchPrefix;
		NetManager.Instance.Send(cS_FuzzySearchFriend);
		GenericPool<CS_FuzzySearchFriend>.Release(cS_FuzzySearchFriend, collectionCheck: false);
	}

	public void Req_ViewFriend(FRIEND_VIEW_TYPE pageType)
	{
		CS_ViewFriend cS_ViewFriend = GenericPool<CS_ViewFriend>.Get();
		cS_ViewFriend.ViewType = (int)pageType;
		NetManager.Instance.Send(cS_ViewFriend);
		GenericPool<CS_ViewFriend>.Release(cS_ViewFriend, collectionCheck: false);
	}

	public void Req_ReportUser(int battleId, uint modeId, uint sceneId, uint userId, string userName, uint teamId, ReportRoleInfo roleInfo, uint ownerTeamId, ReportRoleInfo ownerRoleInfo, uint reason, string content, bool isPvp, bool isAi = false)
	{
		CS_ReportReq cS_ReportReq = GenericPool<CS_ReportReq>.Get();
		cS_ReportReq.BattleId = (uint)battleId;
		cS_ReportReq.ModelId = modeId;
		cS_ReportReq.SceneId = sceneId;
		cS_ReportReq.IsPvp = isPvp;
		cS_ReportReq.TargetUid = userId;
		cS_ReportReq.TargetName = userName;
		cS_ReportReq.TargetTeamId = teamId;
		cS_ReportReq.TargetRoleInfo = roleInfo;
		cS_ReportReq.TeamId = ownerTeamId;
		cS_ReportReq.RoleInfo = ownerRoleInfo;
		cS_ReportReq.ReportReason = reason;
		cS_ReportReq.ReportContent = content;
		cS_ReportReq.IsAI = isAi;
		NetManager.Instance.Send(cS_ReportReq);
		GenericPool<CS_ReportReq>.Release(cS_ReportReq, collectionCheck: false);
		Signals.Get<ReportSuccessSignal>().Dispatch(userId);
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(160uL);
	}

	private void On_SC_ApplyFriend(IMessage obj)
	{
		if (!obj.TryGetMessage<SC_ApplyFriend>(out var result))
		{
			if (result.ErrorCode == 708)
			{
				_friendApplyToList.Add(result.TargetUserId);
				Signals.Get<FriendApplyRefresh>().Dispatch();
			}
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(384uL);
			_friendApplyToList.Add(result.TargetUserId);
			Signals.Get<FriendApplyRefresh>().Dispatch();
		}
	}

	private void On_SC_DealFriendApplication(IMessage obj)
	{
		if (obj.TryGetMessage<SC_DealFriendApplication>(out var result))
		{
			_friendApplyFormList.Remove(result.TargetUserId);
			Signals.Get<FriendPanelRefresh>().Dispatch(3);
		}
	}

	private void On_SC_DelFriend(IMessage obj)
	{
		if (obj.TryGetMessage<SC_DelFriend>(out var result) && _dicFriendStateInfo.ContainsKey(result.TargetUserId))
		{
			_dicFriendStateInfo.Remove(result.TargetUserId);
		}
	}

	private void On_SC_BlackFriend(IMessage obj)
	{
		obj.TryGetMessage<SC_BlackFriend>(out var _);
	}

	private void On_SC_DeleteBlackFriend(IMessage obj)
	{
		if (obj.TryGetMessage<SC_DeleteBlackFriend>(out var _))
		{
			Signals.Get<FriendPanelRefresh>().Dispatch(1);
		}
	}

	private void On_SC_UpdateFriendBaseInfo(IMessage obj)
	{
		if (obj.TryGetMessage<SC_UpdateFriendBaseInfo>(out var result))
		{
			AddOrUpdateFriendInfo(result.FriendBaseInfo);
			uint userId = result.FriendBaseInfo.BaseSimpleShow.UserId;
			_friendApplyToList.Remove(userId);
			switch ((FRIEND_UPDATE_TYPE)result.UpdateType)
			{
			case FRIEND_UPDATE_TYPE.Add:
				_friendList.Add(userId);
				Signals.Get<FriendPanelRefresh>().Dispatch(0);
				Signals.Get<FriendListChange>().Dispatch(arg1: true, userId);
				break;
			case FRIEND_UPDATE_TYPE.Delete:
				_friendList.Remove(userId);
				Signals.Get<FriendPanelRefresh>().Dispatch(0);
				Signals.Get<FriendListChange>().Dispatch(arg1: false, userId);
				break;
			case FRIEND_UPDATE_TYPE.Black:
				_friendList.Remove(userId);
				_blackList.Add(userId);
				Signals.Get<FriendPanelRefresh>().Dispatch(1);
				Signals.Get<FriendListChange>().Dispatch(arg1: false, userId);
				break;
			case FRIEND_UPDATE_TYPE.DeleteBlack:
				_blackList.Remove(userId);
				Signals.Get<FriendPanelRefresh>().Dispatch(1);
				break;
			}
		}
	}

	private void On_SC_FriendInfo(IMessage obj)
	{
		if (obj.TryGetMessage<SC_FriendInfo>(out var result))
		{
			_friendList.Clear();
			_blackList.Clear();
			for (int i = 0; i < result.FriendList.Count; i++)
			{
				AddOrUpdateFriendInfo(result.FriendList.get_Item(i));
				_friendList.Add(result.FriendList.get_Item(i).BaseSimpleShow.UserId);
			}
			for (int j = 0; j < result.BlackFriendList.Count; j++)
			{
				AddOrUpdateFriendInfo(result.BlackFriendList.get_Item(j));
				_blackList.Add(result.BlackFriendList.get_Item(j).BaseSimpleShow.UserId);
			}
			Signals.Get<FriendListChange>().Dispatch(arg1: true, 0u);
		}
	}

	private void On_SC_FriendViewListNew(IMessage obj)
	{
		if (!obj.TryGetMessage<SC_FriendViewListNew>(out var result))
		{
			return;
		}
		for (int i = 0; i < result.ViewType.Count; i++)
		{
			int num = result.ViewType.get_Item(i);
			_redFriendArray.set_Item((FRIEND_VIEW_TYPE)num, true);
			switch ((FRIEND_VIEW_TYPE)num)
			{
			case FRIEND_VIEW_TYPE.ViewFriend:
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewFriend);
				break;
			case FRIEND_VIEW_TYPE.ViewApply:
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.FriendApply);
				Signals.Get<UpdateFriendDataRefresh>().Dispatch(3);
				break;
			case FRIEND_VIEW_TYPE.ViewRecentBattle:
				Signals.Get<UpdateFriendDataRefresh>().Dispatch(4);
				break;
			}
		}
	}

	private void On_SC_SearchFriend(IMessage obj)
	{
		if (obj.TryGetMessage<SC_SearchFriend>(out var result))
		{
			_serchUserList.Clear();
			_serchUserList.Add(result.SearchFriend.BaseSimpleShow.UserId);
			AddOrUpdateFriendInfo(result.SearchFriend);
			if (_displayUserId == result.SearchFriend.BaseSimpleShow.UserId && _displayFriendData != null)
			{
				_displayFriendData.info = result.SearchFriend;
				MonoSingleton<UIViewManager>.Instance.OpenScreen("FriendInfoFloatingPanelController", _displayFriendData);
				_displayUserId = 0u;
				_displayFriendData = null;
			}
		}
		Signals.Get<SearchFriendSignal>().Dispatch();
	}

	private void On_SC_SearchFriends(IMessage obj)
	{
		_friendApplyToList.Clear();
		if (obj.TryGetMessage<SC_FuzzySearchFriend>(out var result))
		{
			_serchUserList.Clear();
			foreach (FriendBaseInfo item in result.SearchFriend)
			{
				AddOrUpdateFriendInfo(item);
				_serchUserList.Add(item.BaseSimpleShow.UserId);
			}
			_serchUserList.Sort(FriendListSort);
		}
		Signals.Get<SearchFriendSignal>().Dispatch();
	}

	private void On_SC_ViewFriend(IMessage obj)
	{
		if (!obj.TryGetMessage<SC_ViewFriend>(out var result))
		{
			return;
		}
		FRIEND_VIEW_TYPE viewType = (FRIEND_VIEW_TYPE)result.ViewType;
		switch (viewType)
		{
		case FRIEND_VIEW_TYPE.ViewFriend:
			_friendList.Clear();
			break;
		case FRIEND_VIEW_TYPE.ViewBlack:
			_blackList.Clear();
			break;
		case FRIEND_VIEW_TYPE.ViewRecommend:
			_recommendList.Clear();
			_friendApplyToList.Clear();
			break;
		case FRIEND_VIEW_TYPE.ViewApply:
			_friendApplyFormList.Clear();
			break;
		case FRIEND_VIEW_TYPE.ViewRecentBattle:
			_recentTeamList.Clear();
			break;
		}
		for (int i = 0; i < result.Infos.Count; i++)
		{
			AddOrUpdateFriendInfo(result.Infos.get_Item(i));
			uint userId = result.Infos.get_Item(i).BaseSimpleShow.UserId;
			switch (viewType)
			{
			case FRIEND_VIEW_TYPE.ViewApply:
				_friendApplyFormList.Add(userId);
				break;
			case FRIEND_VIEW_TYPE.ViewFriend:
				_friendList.Add(userId);
				break;
			case FRIEND_VIEW_TYPE.ViewBlack:
				_blackList.Add(userId);
				break;
			case FRIEND_VIEW_TYPE.ViewRecommend:
				_recommendList.Add(userId);
				break;
			case FRIEND_VIEW_TYPE.ViewRecentBattle:
				_recentTeamList.Add(userId);
				break;
			}
		}
		if (viewType == FRIEND_VIEW_TYPE.ViewRecommend && result.Infos.Count <= 0)
		{
			Req_RecommendFriends();
		}
		Signals.Get<FriendPanelRefresh>().Dispatch(result.ViewType);
		if (viewType == FRIEND_VIEW_TYPE.ViewFriend)
		{
			Signals.Get<FriendListChange>().Dispatch(arg1: true, 0u);
			RefreshFriendCallBack();
		}
	}

	private void On_SC_UpdateFriendOnlineState(IMessage obj)
	{
		if (!obj.TryGetMessage<SC_UpdateFriendOnlineState>(out var result))
		{
			return;
		}
		if (TryGetFriendInfo(result.UserId, out var info))
		{
			info.State = result.State;
			if (result.State == 0)
			{
				info.LastOnlineTime = Util.GetServerTimeStampMs();
			}
		}
		FriendStateInfo friendInfo = GetFriendInfo(result.UserId);
		friendInfo.startTime = result.StartTime;
		friendInfo.memberCount = result.MemberCount;
		friendInfo.maxMemberCount = result.MaxMemberCount;
		friendInfo.modeId = result.ModeId;
		Signals.Get<UpdateFriendInfoRefresh>().Dispatch(result.UserId);
	}

	public void SetTextFriendState(UITextMeshPro txtState, uint uid)
	{
		if (!TryGetFriendInfo(uid, out var info))
		{
			return;
		}
		switch ((UserOnlineState)info.State)
		{
		case UserOnlineState.Offline:
			txtState.text = AddBrackets(Util.GetPlayerOutlineTime(info.LastOnlineTime));
			UIUtils.SetTextColor(txtState, "969696");
			break;
		case UserOnlineState.Online:
			txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.Online)));
			UIUtils.SetTextColor(txtState, "48ffa0");
			break;
		case UserOnlineState.Matching:
			txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.Matching)));
			UIUtils.SetTextColor(txtState, "00f6ff");
			break;
		case UserOnlineState.InBattle:
		{
			if (TryGetFriendStateInfo(uid, out var info3) && info3.startTime > 0)
			{
				int value = (int)((Util.GetServerTimeStampMs() - info3.startTime) / 60000);
				string text2 = string.Format(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InGame)), IntToStringCache.ToStringCached(value));
				txtState.SetText(text2);
			}
			else
			{
				txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InBattle)));
			}
			UIUtils.SetTextColor(txtState, "ff8400");
			break;
		}
		case UserOnlineState.InTeam:
		{
			if (TryGetFriendStateInfo(uid, out var info4))
			{
				string text3 = string.Format(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InTeam)), info4.memberCount, info4.maxMemberCount);
				txtState.SetText(text3);
			}
			else
			{
				txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InTeamNoNum)));
			}
			UIUtils.SetTextColor(txtState, "00f6ff");
			break;
		}
		case UserOnlineState.InRoom:
		{
			if (TryGetFriendStateInfo(uid, out var info2))
			{
				string text = string.Format(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InRoom)), info2.memberCount, info2.maxMemberCount);
				txtState.SetText(text);
			}
			else
			{
				txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InRoomNoNum)));
			}
			UIUtils.SetTextColor(txtState, "00f6ff");
			break;
		}
		case UserOnlineState.BattleBanPick:
			txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.Matching)));
			UIUtils.SetTextColor(txtState, "00f6ff");
			break;
		}
	}

	public static string AddBrackets(ulong input)
	{
		LocalizationManager.Instance.TryGetLanguage(input, out var value);
		return AddBrackets(value);
	}

	public static string AddBrackets(string input)
	{
		return "[" + input + "]";
	}

	public bool CheckFriendSysHasNew(FRIEND_VIEW_TYPE pageType)
	{
		if (_redFriendArray.ContainsKey(pageType))
		{
			return _redFriendArray.get_Item(pageType);
		}
		return false;
	}

	public void SetRedArrayChecked(FRIEND_VIEW_TYPE pageType)
	{
		if (CheckFriendSysHasNew(pageType))
		{
			_redFriendArray.set_Item(pageType, false);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewFriend);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.FriendApply);
		}
	}

	public string GetRedDotNames(FRIEND_VIEW_TYPE pageType)
	{
		return pageType switch
		{
			FRIEND_VIEW_TYPE.ViewApply => "MAIN_FRIEND/MAIN_FRIEND_APPLY", 
			FRIEND_VIEW_TYPE.ViewFriend => "MAIN_FRIEND/MAIN_FRIEND_NEWFRIEND", 
			_ => string.Empty, 
		};
	}
}
