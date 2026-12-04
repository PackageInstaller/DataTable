using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.EventSystems;
using XInputTouch;
using cfg.common;

namespace CSnap.Client;

public class MatchRoomPanelController : APanelController
{
	private const int BubbleOffsetX = 70;

	private ModelChat _modelChat;

	private RectTransform _bubbleParentRect;

	private Dictionary<uint, TeamChatBubbleItem> activeBubbleDic = new Dictionary<uint, TeamChatBubbleItem>();

	private MonoMatchRoomPanelController monoData;

	private List<MatchRoleLabelViewItemViewUI> _lstMatchRoleItemView = new List<MatchRoleLabelViewItemViewUI>();

	private UnityEngine.Vector3[] _fivePos = new UnityEngine.Vector3[5];

	private UnityEngine.Vector3[] _threePos = new UnityEngine.Vector3[3];

	private int[] _fivePosIds = new int[5];

	private int[] _threePosIds = new int[3];

	private int _maxPlayerNum;

	private int _modeLobbyId;

	private ModelRoom _modelRoom;

	private ModelPlayer _modelPlayer;

	private ModelLobby _modelLobby;

	private ModelTroop _modelTroop;

	private CUserMatchBattleInfo _userMatchBattleInfo;

	private Dictionary<int, LobbyMemberGObjInfo> _dcRoleObjs = new Dictionary<int, LobbyMemberGObjInfo>();

	private CGameBattleTeamData _battleTeamData;

	private uint _timerWaitid;

	private uint _timerPrepareid;

	private int _timeWaitSpend;

	private bool _inited;

	[SerializeField]
	private UIPopMaskBlocker _popMaskBlocker;

	private void OnNotifyTeamChatMsg(uint uid, short msgType, int cfgId, string content)
	{
		int num = -1;
		for (int i = 0; i < _battleTeamData.allUsers.Length; i++)
		{
			if (_battleTeamData.allUsers[i].user_base.userId == uid)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return;
		}
		TransformSocketMap transformSocketMap = null;
		Transform value = null;
		LobbyMemberGObjInfo value2;
		if (num == 0)
		{
			if (RoleDetailsGoController.Instance.HasRoleGObj())
			{
				transformSocketMap = RoleDetailsGoController.Instance.GObjInfo.role.socketMap;
			}
		}
		else if (_dcRoleObjs.TryGetValue(num, out value2))
		{
			transformSocketMap = value2.role.socketMap;
		}
		if (transformSocketMap == null)
		{
			return;
		}
		transformSocketMap.m_SocketMap.TryGetValue("DecorationSocket_Head", out value);
		if (!(value == null))
		{
			UnityEngine.Vector3 vector = MainCamera.inst.camera.WorldToScreenPoint(value.position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(monoData.listMsg.transform as RectTransform, vector, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
			localPoint = new Vector2(localPoint.x + 70f, localPoint.y);
			if (_modelChat == null)
			{
				_modelChat = ModelFacade4All.GetModel<ModelChat>();
			}
			if (!activeBubbleDic.TryGetValue(uid, out var value3))
			{
				value3 = monoData.listMsg.AddListItem().GetComponent<TeamChatBubbleItem>();
				value3.OnTimerOver = DelayRecycle;
				activeBubbleDic.Add(uid, value3);
			}
			value3.transform.localPosition = localPoint;
			if (_bubbleParentRect == null)
			{
				_bubbleParentRect = monoData.listMsg.GetComponent<RectTransform>();
			}
			float maxWidth = _bubbleParentRect.rect.width - localPoint.x;
			value3.SetData(uid, msgType, cfgId, content, maxWidth);
		}
	}

	private void DelayRecycle(uint uid)
	{
		if (activeBubbleDic.TryGetValue(uid, out var value))
		{
			monoData.listMsg.IdleItem(value.gameObject);
			activeBubbleDic.Remove(uid);
		}
	}

	protected override void OnOpen()
	{
		XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
		Signals.Get<AddMatchTeamUserSignal>().AddListener(OnAddMatchTeamUser);
		Signals.Get<TickTeamMember>().AddListener(OnTickTeamMember);
		Signals.Get<LeaveMatchTeamSignal>().AddListener(OnLeaveMatchTeam);
		Signals.Get<RemoveMatchTeamUserSignal>().AddListener(OnRemoveMatchTeamUser);
		Signals.Get<UpdateMatchTeamSignal>().AddListener(OnUpdateMatchTeam);
		Signals.Get<UpdateMatchTeamUserStateSignal>().AddListener(OnUpdateMatchTeamUserState);
		Signals.Get<CancelMatchSignal>().AddListener(OnCancelMatch);
		Signals.Get<MatchResultSignal>().AddListener(OnMatchResult);
		Signals.Get<ModifyMatchTeamSignal>().AddListener(OnModifyMatchTeam);
		Signals.Get<UpdateMatchTeamUserSignal>().AddListener(OnUpdateMatchTeamUser);
		Signals.Get<LogInMatchTeamSignal>().AddListener(OnLoginMatchTeamSignal);
		Signals.Get<NotifyTeamChatMsg>().AddListener(OnNotifyTeamChatMsg);
		Signals.Get<RolePlayGestureSignal>().AddListener(OnRolePlayGestureSignal);
		Signals.Get<CustomShowScreenSignal>().AddListener(OnCustomShowScreenSignal);
		if (!_inited)
		{
			Initialize();
			_inited = true;
		}
		AddUpdate();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.MatchRoom_A);
		RefreshCamera();
	}

	protected override void OnClose()
	{
		XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
		Signals.Get<AddMatchTeamUserSignal>().RemoveListener(OnAddMatchTeamUser);
		Signals.Get<TickTeamMember>().RemoveListener(OnTickTeamMember);
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(OnLeaveMatchTeam);
		Signals.Get<RemoveMatchTeamUserSignal>().RemoveListener(OnRemoveMatchTeamUser);
		Signals.Get<UpdateMatchTeamSignal>().RemoveListener(OnUpdateMatchTeam);
		Signals.Get<UpdateMatchTeamUserStateSignal>().RemoveListener(OnUpdateMatchTeamUserState);
		Signals.Get<CancelMatchSignal>().RemoveListener(OnCancelMatch);
		Signals.Get<MatchResultSignal>().RemoveListener(OnMatchResult);
		Signals.Get<ModifyMatchTeamSignal>().RemoveListener(OnModifyMatchTeam);
		Signals.Get<UpdateMatchTeamUserSignal>().RemoveListener(OnUpdateMatchTeamUser);
		Signals.Get<LogInMatchTeamSignal>().RemoveListener(OnLoginMatchTeamSignal);
		Signals.Get<NotifyTeamChatMsg>().RemoveListener(OnNotifyTeamChatMsg);
		Signals.Get<RolePlayGestureSignal>().RemoveListener(OnRolePlayGestureSignal);
		Signals.Get<CustomShowScreenSignal>().RemoveListener(OnCustomShowScreenSignal);
		RemoveUpdate();
		RefreshTime();
		foreach (LobbyMemberGObjInfo value in _dcRoleObjs.Values)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(value);
		}
		_dcRoleObjs.Clear();
	}

	protected override void OnClear()
	{
		_inited = false;
		ClearMatchRoleItem();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		_battleTeamData = _modelRoom.GetSortBattleTeam();
		_battleTeamData = ModelFacade4Lobby.GetModel<ModelRoom>().GetSortBattleTeam();
		if (_battleTeamData.teamState == E_Battle_Team_State.MatchedBattleWaitingStart)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>()?.SwitchScenePrefabVideoById(E_LobbyScene_Type.Lobby, 999);
		}
		RefreshTime();
		RefreshRolePos();
		_userMatchBattleInfo = _modelRoom.GetMatchTeamUserById(_modelPlayer.RoleId);
		_modelRoom.inviteType = FRIEND_INVITE_TYPE.InviteTeam;
		RefreshMatchRoles();
		RefreshPrepareBtn();
		monoData.goBtnGroupTop.SetActive(!_modelRoom.IsTeamInMatching());
		RoleDetailsGoController.Instance.SetRotAndScaleEnable(bValue: false);
	}

	private void OnRectTransformDimensionsChange()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenShow("MatchRoomPanelController"))
		{
			RefreshCamera();
		}
	}

	protected override void OnUpdate()
	{
		if (Input.GetMouseButtonUp(0) && EventSystem.current.IsPointerOverGameObject())
		{
			_timeWaitSpend = 0;
		}
		foreach (KeyValuePair<int, LobbyMemberGObjInfo> dcRoleObj in _dcRoleObjs)
		{
			if (dcRoleObj.Value != null)
			{
				dcRoleObj.Value.DoUpdate(Time.deltaTime);
			}
		}
	}

	public void PlayMatchAnim(E_Battle_Team_State matchState)
	{
		switch (matchState)
		{
		}
	}

	public void RequestPrepareTeam()
	{
		_modelRoom.CS_PrepareTeam(prepare: true);
	}

	public void RequestUnprepareTeam()
	{
		_modelRoom.CS_PrepareTeam(prepare: false);
	}

	private void Initialize()
	{
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelLobby = ModelFacade4Lobby.GetModel<ModelLobby>();
		_modelTroop = ModelFacade4All.GetModel<ModelTroop>();
		LoadRoleLabels();
	}

	private void ClearMatchRoleItem()
	{
		for (int i = 0; i < _lstMatchRoleItemView.Count; i++)
		{
			UnityEngine.Object.Destroy(_lstMatchRoleItemView.get_Item(i).gameObject);
		}
		_lstMatchRoleItemView.Clear();
	}

	private void LoadRoleLabels()
	{
		for (int i = 0; i < 5; i++)
		{
			MatchRoleLabelViewItemViewUI component = AssetFacade4Lobby.InstantiateGameObject("MatchRoleLabelViewItem", monoData.transRoleItems).GetComponent<MatchRoleLabelViewItemViewUI>();
			_lstMatchRoleItemView.Add(component);
		}
		_fivePos[0] = TbFormationCamera.Instance.GetMatchRoomUILabelData_5_3().ToPosition();
		_fivePos[1] = TbFormationCamera.Instance.GetMatchRoomUILabelData_5_2().ToPosition();
		_fivePos[2] = TbFormationCamera.Instance.GetMatchRoomUILabelData_5_4().ToPosition();
		_fivePos[3] = TbFormationCamera.Instance.GetMatchRoomUILabelData_5_1().ToPosition();
		_fivePos[4] = TbFormationCamera.Instance.GetMatchRoomUILabelData_5_5().ToPosition();
		_threePos[0] = TbFormationCamera.Instance.GetMatchRoomUILabelData_3_2().ToPosition();
		_threePos[1] = TbFormationCamera.Instance.GetMatchRoomUILabelData_3_1().ToPosition();
		_threePos[2] = TbFormationCamera.Instance.GetMatchRoomUILabelData_3_3().ToPosition();
		_fivePosIds[0] = 40;
		_fivePosIds[1] = 39;
		_fivePosIds[2] = 41;
		_fivePosIds[3] = 38;
		_fivePosIds[4] = 42;
		_threePosIds[0] = 44;
		_threePosIds[1] = 43;
		_threePosIds[2] = 45;
	}

	private bool CheckSameRole(LobbyMemberGObjInfo objInfo, CUserTroopRoleShowInfo serverRoleInfo)
	{
		if (objInfo.Equals(null))
		{
			return false;
		}
		if (objInfo.role.roleBaseId != serverRoleInfo.cfgId)
		{
			return false;
		}
		return true;
	}

	private bool CheckSameSkin(LobbyMemberGObjInfo objInfo, CUserTroopRoleShowInfo serverRoleInfo)
	{
		if (objInfo.Equals(null))
		{
			return false;
		}
		if (objInfo.role.roleSkinId != serverRoleInfo.skinId)
		{
			return false;
		}
		if (objInfo.weapon_1.weaponSkinId != serverRoleInfo.weaponSkinId)
		{
			return false;
		}
		return true;
	}

	private bool CheckSameAD(LobbyMemberGObjInfo objInfo, CUserTroopRoleShowInfo serverRoleInfo)
	{
		if (objInfo.Equals(null))
		{
			return false;
		}
		bool flag = IsSameADId(objInfo.headAD, 1, serverRoleInfo);
		if (!flag)
		{
			return false;
		}
		IsSameADId(objInfo.shoulderAD, 2, serverRoleInfo);
		if (!flag)
		{
			return false;
		}
		IsSameADId(objInfo.backAD, 3, serverRoleInfo);
		if (!flag)
		{
			return false;
		}
		return true;
	}

	private bool IsSameADId(LobbyRoleAvatarDecorationInfo info, int partId, CUserTroopRoleShowInfo serverRoleInfo)
	{
		int num = (serverRoleInfo.avatarDecorationWear.ContainsKey(partId) ? serverRoleInfo.avatarDecorationWear.get_Item(partId) : 0);
		return info.id != num;
	}

	private void RefreshCamera()
	{
		FormationCamera matchRoomCameraData = TbFormationCamera.Instance.GetMatchRoomCameraData();
		UIUtils.DoCamera(matchRoomCameraData, correct: true);
		RoleDetailsGoController.Instance.SetCameraData(matchRoomCameraData);
	}

	private void RefreshRolePos()
	{
		if (_modeLobbyId == _battleTeamData.lobbyModeId && _maxPlayerNum == _battleTeamData.allUsers.Length)
		{
			return;
		}
		_modeLobbyId = _battleTeamData.lobbyModeId;
		_maxPlayerNum = _battleTeamData.allUsers.Length;
		for (int i = 0; i < _lstMatchRoleItemView.Count; i++)
		{
			MatchRoleLabelViewItemViewUI matchRoleLabelViewItemViewUI = _lstMatchRoleItemView.get_Item(i);
			if (i >= _maxPlayerNum)
			{
				matchRoleLabelViewItemViewUI.Reset(default, _battleTeamData.teamState, showItem: false, !_modelRoom.isChangeSkipMatch);
			}
			else
			{
				matchRoleLabelViewItemViewUI.Reset(default, _battleTeamData.teamState, showItem: true, !_modelRoom.isChangeSkipMatch);
			}
			if (_maxPlayerNum == 3 && i < 3)
			{
				UnityEngine.Vector3 localPosition = _threePos[i];
				matchRoleLabelViewItemViewUI.transform.localPosition = localPosition;
			}
			else
			{
				UnityEngine.Vector3 localPosition2 = _fivePos[i];
				matchRoleLabelViewItemViewUI.transform.localPosition = localPosition2;
			}
		}
	}

	private void RefreshTime()
	{
		RemovePrepareTimer();
		RemoveAutoPrepareTimer();
	}

	private void RemoveAutoPrepareTimer()
	{
		if (_timerWaitid != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerWaitid);
			_timerWaitid = 0u;
		}
		_timeWaitSpend = 0;
	}

	private void RemovePrepareTimer()
	{
		if (_timerPrepareid != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerPrepareid);
			_timerPrepareid = 0u;
		}
	}

	private void RefreshMatchRoles()
	{
		if (_battleTeamData.teamState == E_Battle_Team_State.MatchedBattleWaitingStart)
		{
			_modelRoom.GetTeamUserCount();
			monoData.transRoleItems.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.transRoleItems.gameObject.SetActive(value: true);
		}
		for (int i = 0; i < _battleTeamData.allUsers.Length; i++)
		{
			CUserMatchBattleInfo cUserMatchBattleInfo = _battleTeamData.allUsers[i];
			int key = ((_maxPlayerNum > 3 || i >= 3) ? _fivePosIds[i] : _threePosIds[i]);
			FormationCamera cfg = PbConfigManager.GetTables().TbFormationCamera.Get(key);
			if (cUserMatchBattleInfo.user_base.userId != 0L)
			{
				int num = 0;
				for (int j = 0; j < cUserMatchBattleInfo.troop.rolesShowInfo.Length; j++)
				{
					if (cUserMatchBattleInfo.troop.rolesShowInfo[j].cfgId != 0)
					{
						num = j;
						break;
					}
				}
				CUserTroopRoleShowInfo roleShowInfo = cUserMatchBattleInfo.troop.rolesShowInfo[num];
				if (i == 0)
				{
					RoleDetailsGoController.Instance.PopPlayerLobbyRole(roleShowInfo.cfgId, cfg);
				}
				else if (!_dcRoleObjs.ContainsKey(i) || !CheckSameRole(_dcRoleObjs.get_Item(i), roleShowInfo) || !CheckSameSkin(_dcRoleObjs.get_Item(i), roleShowInfo))
				{
					int key2 = i;
					LobbyMemberGObjInfo value = MonoSingleton<LobbyFactory>.Instance.PopRoleWithWeaponGobjAsync(roleShowInfo.cfgId, new UnityEngine.Vector3(cfg.Position[0], cfg.Position[1], cfg.Position[2]), new UnityEngine.Vector3(cfg.Rotation[0], cfg.Rotation[1], cfg.Position[2]), UnityEngine.Vector3.one, roleShowInfo.skinId, roleShowInfo.isBroken, roleShowInfo.weaponSkinId, 0, (LobbyMemberGObjInfo newRoleObj) =>
					{
						if (roleShowInfo.weaponSkinData.isVariantWeapon && roleShowInfo.weaponSkinData.IsUsingVariant())
						{
							MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(newRoleObj.weapon_1, roleShowInfo.weaponSkinData);
						}
						if (newRoleObj.role.gObj != null && cfg.Scale.Length != 0)
						{
							UnityEngine.Vector3 localScale = newRoleObj.role.gObj.transform.localScale;
							newRoleObj.role.gObj.transform.localScale = new UnityEngine.Vector3(localScale.x * cfg.Scale[0], localScale.y * cfg.Scale[1], localScale.z * cfg.Scale[2]);
						}
						MonoSingleton<LobbyFactory>.Instance.PopRoleAD(newRoleObj, roleShowInfo.avatarDecorationWear);
						Physics.SyncTransforms();
					}, loadRoleSubpackage: false);
					if (_dcRoleObjs.ContainsKey(key2))
					{
						MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(_dcRoleObjs.get_Item(key2));
						_dcRoleObjs.Remove(key2);
					}
					_dcRoleObjs.Add(key2, value);
				}
				else if (_dcRoleObjs.ContainsKey(i) && !CheckSameAD(_dcRoleObjs.get_Item(i), roleShowInfo))
				{
					MonoSingleton<LobbyFactory>.Instance.RecycleRoleAD(_dcRoleObjs.get_Item(i));
					MonoSingleton<LobbyFactory>.Instance.PopRoleAD(_dcRoleObjs.get_Item(i), roleShowInfo.avatarDecorationWear);
				}
				else
				{
					GameObject gObj = _dcRoleObjs.get_Item(i).role.gObj;
					if (gObj != null)
					{
						gObj.transform.position = new UnityEngine.Vector3(cfg.Position[0], cfg.Position[1], cfg.Position[2]);
						gObj.transform.localEulerAngles = new UnityEngine.Vector3(cfg.Rotation[0], cfg.Rotation[1], cfg.Position[2]);
					}
				}
			}
			else if (_dcRoleObjs.ContainsKey(i))
			{
				MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(_dcRoleObjs.get_Item(i));
				_dcRoleObjs.Remove(i);
			}
			RefreshMatchRoleUIItem(i);
		}
	}

	private void RefreshMatchRoleUIItem(int index)
	{
		CUserMatchBattleInfo userData = _battleTeamData.allUsers[index];
		MatchRoleLabelViewItemViewUI matchRoleLabelViewItemViewUI = _lstMatchRoleItemView.get_Item(index);
		if (userData.user_base.userId != 0L)
		{
			matchRoleLabelViewItemViewUI.Reset(userData, _battleTeamData.teamState, showItem: true, !_modelRoom.isChangeSkipMatch);
		}
		else
		{
			matchRoleLabelViewItemViewUI.Reset(default, _battleTeamData.teamState, index < _maxPlayerNum, !_modelRoom.isChangeSkipMatch);
		}
	}

	private void RefreshMatchRoleBrokenState(int index)
	{
		CUserMatchBattleInfo cUserMatchBattleInfo = _battleTeamData.allUsers[index];
		if (cUserMatchBattleInfo.user_base.userId == 0L)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < cUserMatchBattleInfo.troop.rolesShowInfo.Length; i++)
		{
			if (cUserMatchBattleInfo.troop.rolesShowInfo[i].cfgId != 0)
			{
				num = i;
				break;
			}
		}
		CUserTroopRoleShowInfo cUserTroopRoleShowInfo = cUserMatchBattleInfo.troop.rolesShowInfo[num];
		if (index == 0)
		{
			RoleDetailsGoController.Instance.SetBrokenState(cUserTroopRoleShowInfo.isBroken, useCurve: false);
		}
		else if (_dcRoleObjs.ContainsKey(index))
		{
			_dcRoleObjs.get_Item(index).role.SetBrokenProgress(cUserTroopRoleShowInfo.isBroken ? 1 : 0);
		}
	}

	private void RefreshPrepareBtn()
	{
	}

	private void OnRolePlayGestureSignal(uint userId, int decorationId, int animId)
	{
		int i = 0;
		for (int num = _battleTeamData.allUsers.Length; i < num; i++)
		{
			if (_battleTeamData.allUsers[i].user_base.userId == userId && _dcRoleObjs.TryGetValue(i, out var value))
			{
				RoleDetailsGoController.Instance.PlayGesture(value, animId);
				break;
			}
		}
	}

	private void OnCustomShowScreenSignal(string screenId, bool bValue)
	{
	}

	private void OnBtnReadyClick()
	{
		RequestPrepareTeam();
	}

	private void OnBtnCancelReadyClick()
	{
		RequestUnprepareTeam();
	}

	private void OnBtnCancelMatchClick()
	{
		_modelRoom.CS_CancelMatch();
	}

	private void OnButtonStartMatchClick()
	{
		_modelRoom.CS_StartMatch();
	}

	private void OnButtonStartDisableClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7510uL);
	}

	private void OnButtonEditTeamClick()
	{
		ModelFacade4All.GetModel<ModelRole>().ShowRoleListWindow();
	}

	private void OnButtonLeaveMatchTeamClick()
	{
		_modelRoom.CS_LeaveMatchTeam();
	}

	private void OnScreenTap(XTouchInfo touchInfo)
	{
		GameObject rayCastHitAvatar = RoleDetailsGoController.Instance.RayCastHitAvatar;
		if (RoleDetailsGoController.Instance.RayCastHit && !RoleDetailsGoController.Instance.IsOverGui && RoleDetailsGoController.Instance.HasRoleGObj() && rayCastHitAvatar != RoleDetailsGoController.Instance.GObjInfo.role.gObj)
		{
			foreach (KeyValuePair<int, LobbyMemberGObjInfo> dcRoleObj in _dcRoleObjs)
			{
				if (dcRoleObj.Key >= 0 && dcRoleObj.Key < _lstMatchRoleItemView.Count)
				{
					MatchRoleLabelViewItemViewUI matchRoleLabelViewItemViewUI = _lstMatchRoleItemView.get_Item(dcRoleObj.Key);
					if (dcRoleObj.Value.role.gObj == rayCastHitAvatar)
					{
						if (_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId))
						{
							matchRoleLabelViewItemViewUI.ShowOpion(bValue: true);
						}
						else
						{
							matchRoleLabelViewItemViewUI.ShowPlayerInfo();
						}
					}
					else
					{
						matchRoleLabelViewItemViewUI.ShowOpion(bValue: false);
					}
				}
			}
			return;
		}
		foreach (MatchRoleLabelViewItemViewUI item in _lstMatchRoleItemView)
		{
			item.ShowOpion(bValue: false);
		}
	}

	private void OnCloseUI()
	{
		foreach (MatchRoleLabelViewItemViewUI item in _lstMatchRoleItemView)
		{
			item.PlayBtnFadeOutAnim();
		}
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Default);
		CloseUI();
	}

	private void OnUpdateMatchTeamUserState(uint m_userId, int m_state)
	{
		_battleTeamData = _modelRoom.GetSortBattleTeam();
		for (int i = 0; i < _battleTeamData.allUsers.Length; i++)
		{
			RefreshMatchRoleUIItem(i);
			if (_battleTeamData.allUsers[i].user_base.userId == m_userId && m_userId != _modelPlayer.UserData.userId)
			{
				RefreshMatchRoleBrokenState(i);
			}
		}
		_userMatchBattleInfo = _modelRoom.GetMatchTeamUserById(_modelPlayer.RoleId);
		RefreshPrepareBtn();
	}

	private void OnAddMatchTeamUser()
	{
		_battleTeamData = _modelRoom.GetSortBattleTeam();
		RefreshMatchRoles();
		RefreshPrepareBtn();
	}

	private void OnRemoveMatchTeamUser(uint userId)
	{
		if (_modelPlayer.RoleId == userId)
		{
			OnCloseUI();
			return;
		}
		_battleTeamData = _modelRoom.GetSortBattleTeam();
		RefreshMatchRoles();
		RefreshPrepareBtn();
	}

	private void OnUpdateMatchTeamUser()
	{
		_battleTeamData = _modelRoom.GetSortBattleTeam();
		RefreshMatchRoles();
	}

	private void OnLoginMatchTeamSignal()
	{
		Reset();
	}

	private void OnTickTeamMember(uint userId)
	{
		if (userId == _modelPlayer.RoleId)
		{
			OnCloseUI();
			Signals.Get<TickTeamMember>().RemoveListener(OnTickTeamMember);
		}
	}

	private void OnUpdateMatchTeam()
	{
		_battleTeamData = _modelRoom.GetSortBattleTeam();
		Debug.Log($"matchState==>{_battleTeamData.teamState};_self.state ===>{_userMatchBattleInfo.state};self.name{_userMatchBattleInfo.user_base.userName}:self.owner{_userMatchBattleInfo.owner}");
		OnReset();
		_modelRoom.isChangeSkipMatch = false;
	}

	private void OnLeaveMatchTeam()
	{
		OnCloseUI();
	}

	private void OnCancelMatch()
	{
		RemovePrepareTimer();
	}

	private void OnMatchResult(int result)
	{
		RemoveUpdate();
		RefreshTime();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("ConfirmPopupCommonPanelController");
	}

	private void OnModifyMatchTeam()
	{
		foreach (MatchRoleLabelViewItemViewUI item in _lstMatchRoleItemView)
		{
			item.ResetState();
		}
	}

	private void MatchWaitTime()
	{
		int num = PbConfigManager.GetTables().TbGameConst.Get(20006).IntArray.get_Item(0) / 1000;
		int num2 = PbConfigManager.GetTables().TbGameConst.Get(20006).IntArray.get_Item(1) / 1000;
		LocalizationManager.Instance.TryGetLanguage(618uL, out var value);
		LocalizationManager.Instance.TryGetLanguage(619uL, out var value2);
		if (_userMatchBattleInfo.state == E_User_Match_State.MatchNone && _timeWaitSpend < num)
		{
			if (_timeWaitSpend == num - num2)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(string.Format(value, num - _timeWaitSpend), value2, 0, RequestPrepareTeam, cancelCallBack);
			}
			if (_timeWaitSpend > num - num2)
			{
				Signals.Get<UpdateMessageBoxMessageSignal>().Dispatch(string.Format(value, num - _timeWaitSpend), null);
			}
			_timeWaitSpend++;
		}
		else if (_userMatchBattleInfo.state == E_User_Match_State.MatchNone && _timeWaitSpend == num)
		{
			RequestPrepareTeam();
		}
		else if (_userMatchBattleInfo.state >= E_User_Match_State.MatchPrepare)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("ConfirmPopupCommonPanelController");
			RemoveAutoPrepareTimer();
		}
	}

	public void cancelCallBack()
	{
		_timeWaitSpend = 0;
	}

	private void MatchPrepareTime()
	{
		if (_battleTeamData.teamState == E_Battle_Team_State.MatchedBattleWaitingStart && _battleTeamData.startMatchTime > 0)
		{
			monoData.txtTime.SetText(_modelRoom.GetMatchingTimeForamt());
		}
		else
		{
			RemovePrepareTimer();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMatchRoomPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnReady.onClick.AddListener(OnBtnReadyClick);
		monoData.btnCancelReady.onClick.AddListener(OnBtnCancelReadyClick);
		monoData.btnCancelMatch.onClick.AddListener(OnBtnCancelMatchClick);
		monoData.btnStart.onClick.AddListener(OnButtonStartMatchClick);
		monoData.btnStartDisable.onClick.AddListener(OnButtonStartDisableClick);
		monoData.btnReplace.onClick.AddListener(OnButtonEditTeamClick);
		monoData.btnQuit.onClick.AddListener(OnButtonLeaveMatchTeamClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnReady.onClick.RemoveListener(OnBtnReadyClick);
		monoData.btnCancelReady.onClick.RemoveListener(OnBtnCancelReadyClick);
		monoData.btnCancelMatch.onClick.RemoveListener(OnBtnCancelMatchClick);
		monoData.btnStart.onClick.RemoveListener(OnButtonStartMatchClick);
		monoData.btnStartDisable.onClick.RemoveListener(OnButtonStartDisableClick);
		monoData.btnReplace.onClick.RemoveListener(OnButtonEditTeamClick);
		monoData.btnQuit.onClick.RemoveListener(OnButtonLeaveMatchTeamClick);
	}
}
