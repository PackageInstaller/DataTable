using CSnap.Client;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

public class MatchRoleLabelViewItemViewUI : AUIItemView
{
	private MonoMatchRoleLabelViewItem _monoData;

	private ModelRoom _modelRoom;

	private ModelPlayer _modelPlayer;

	private CUserMatchBattleInfo _userData;

	private bool _showItem;

	private bool _hasPlayer;

	private E_MatchRoleState _roleState;

	private ComUserEntryItemView _userEntryItemView;

	private ComRankItemView _rankItemView;

	private string ANIM_ROLE_TITLE_FADE_IN = "Ani_LobbyRoleLabelItemViewItem_Role_In";

	private string ANIM_ROLE_TITLE_FADE_OUT = "Ani_LobbyRoleLabelItemViewItem_Role_Out";

	public bool HasPlayer => _hasPlayer;

	public bool ShowItem => _showItem;

	public CUserMatchBattleInfo UserData => _userData;

	protected override void OnOpen()
	{
		_monoData = GetComponent<MonoMatchRoleLabelViewItem>();
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_monoData.btnExit.onClick.AddListener(OnBtnExitClick);
		_monoData.btnArrowDown.onClick.AddListener(OnButtonArrowDownClick);
		_monoData.btnArrowUp.onClick.AddListener(OnButtonArrowUpClick);
		_monoData.btnRemovePlayer.onClick.AddListener(OnButtonRemovePlayerClick);
		_monoData.btnPlayerInfo.onClick.AddListener(OnButtonPlayerInfoClick);
		_userEntryItemView = _monoData.ComUserEntryItem.GetComponent<ComUserEntryItemView>();
		_rankItemView = _monoData.goComRankItem.GetComponent<ComRankItemView>();
		_roleState = E_MatchRoleState.None;
		Signals.Get<OnGMEPlayerAudioStatusChanged>().AddListener(OnGMEAudioStateChanged);
	}

	protected override void OnClose()
	{
		_monoData.btnExit.onClick.RemoveListener(OnBtnExitClick);
		_monoData.btnArrowDown.onClick.RemoveListener(OnButtonArrowDownClick);
		_monoData.btnArrowUp.onClick.RemoveListener(OnButtonArrowUpClick);
		_monoData.btnRemovePlayer.onClick.RemoveListener(OnButtonRemovePlayerClick);
		_monoData.btnPlayerInfo.onClick.RemoveListener(OnButtonPlayerInfoClick);
		_roleState = E_MatchRoleState.None;
		Signals.Get<OnGMEPlayerAudioStatusChanged>().RemoveListener(OnGMEAudioStateChanged);
	}

	public void Reset(CUserMatchBattleInfo userData, E_Battle_Team_State teamState, bool showItem = true, bool playAnim = true)
	{
		_showItem = showItem;
		_monoData.goTeammate.SetActive(value: false);
		if (!_showItem)
		{
			ShowRoleUI(b_add: false, b_user: false, playAnim);
			return;
		}
		_userData = userData;
		_hasPlayer = _userData.user_base.userId != 0;
		if (_hasPlayer)
		{
			ShowRoleUI(b_add: false, b_user: true, playAnim);
			if (_userData.troop.rolesShowInfo != null && userData.troop.rolesShowInfo[0].cfgId != 0)
			{
				RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(userData.troop.rolesShowInfo[0].cfgId);
				PbConfigManager.GetTables().TbRoleSkin.Get(userData.troop.rolesShowInfo[0].skinId);
				PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
				_monoData.txtRoleName.SetText(userData.user_base.userName);
			}
			_monoData.transMyRole.gameObject.SetActive(userData.owner);
			_modelRoom.GetBattleTeam();
			ResetExitBtn(_userData.state, teamState);
			ResetState(_userData.state, teamState);
		}
		else
		{
			ShowRoleUI(teamState < E_Battle_Team_State.MatchedBattleWaitingStart, b_user: false, playAnim);
		}
	}

	public void ResetExitBtn(E_User_Match_State m_state, E_Battle_Team_State teamState)
	{
		if (_showItem)
		{
			if (_userData.user_base.userId != _modelPlayer.RoleId)
			{
				_ = teamState < E_Battle_Team_State.MatchedBattleWaitingStart;
			}
			else
				_ = 0;
			bool flag = _userData.user_base.userId == _modelPlayer.RoleId && teamState < E_Battle_Team_State.MatchedBattleWaitingStart;
			bool flag2 = _modelRoom.IsTeamOwner(_modelPlayer.RoleId);
			UIUtils.SetActive(_monoData.btnRemovePlayer.gameObject, flag2);
			UIUtils.SetActive(_monoData.btnExit.gameObject, flag);
		}
	}

	public void ResetState(E_User_Match_State m_state, E_Battle_Team_State teamState)
	{
		if (_showItem)
		{
			UIUtils.SetActive(_monoData.transState.gameObject, m_state == E_User_Match_State.MatchPrepare && teamState < E_Battle_Team_State.MatchedBattleWaitingStart && !_userData.owner);
			UIUtils.SetActive(_monoData.transNotready.gameObject, m_state == E_User_Match_State.MatchNone && teamState < E_Battle_Team_State.MatchedBattleWaitingStart && !_userData.owner);
		}
	}

	public void PlayBtnFadeOutAnim()
	{
		if (_roleState == E_MatchRoleState.HasPlayer && _monoData.remainRole.TryGetComponent<Animation>(out var component))
		{
			component.Play(ANIM_ROLE_TITLE_FADE_OUT);
		}
	}

	public void ResetState()
	{
		_roleState = E_MatchRoleState.None;
	}

	private void ShowRoleUI(bool b_add, bool b_user, bool playAnim = true)
	{
		UIUtils.SetActive(_monoData.remainRole.gameObject, b_user);
		if (!b_user)
		{
			UIUtils.SetActive(_monoData.transState.gameObject, b_user);
		}
		else
		{
			_userEntryItemView.Refresh(_userData.userBaseSimple.Head.NameplateId);
			_rankItemView.Refresh(_userData.userBaseSimple.Dan);
		}
		if ((_roleState != E_MatchRoleState.NoPlayer) & b_add)
		{
			_roleState = E_MatchRoleState.NoPlayer;
		}
		if ((_roleState != E_MatchRoleState.HasPlayer) & b_user)
		{
			_roleState = E_MatchRoleState.HasPlayer;
			if (playAnim && _monoData.remainRole.TryGetComponent<Animation>(out var component))
			{
				component.Play(ANIM_ROLE_TITLE_FADE_IN);
			}
		}
		if (!b_user)
		{
			UIUtils.SetActive(_monoData.goVoice, flag: false);
			return;
		}
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		UIUtils.SetActive(_monoData.goVoice, model.GetRoomMemberSpeaking((uint)_userData.user_base.userId));
	}

	private void OnBtnExitClick()
	{
		_modelRoom.CS_LeaveMatchTeam();
	}

	private void OnButtonRemovePlayerClick()
	{
		_modelRoom.CS_TickTeamMember((uint)_userData.user_base.userId);
	}

	private void OnButtonPlayerInfoClick()
	{
		ShowPlayerInfo();
	}

	private void OnButtonArrowDownClick()
	{
		UIUtils.SetActive(_monoData.btnArrowDown.gameObject, flag: false);
		UIUtils.SetActive(_monoData.btnArrowUp.gameObject, flag: true);
		UIUtils.SetActive(_monoData.goTeammate, flag: true);
	}

	private void OnButtonArrowUpClick()
	{
		UIUtils.SetActive(_monoData.btnArrowDown.gameObject, flag: true);
		UIUtils.SetActive(_monoData.btnArrowUp.gameObject, flag: false);
		UIUtils.SetActive(_monoData.goTeammate, flag: false);
	}

	public void ShowPlayerInfo()
	{
		if (_hasPlayer)
		{
			UIUserInfoParamData uIUserInfoParamData = new UIUserInfoParamData();
			uIUserInfoParamData.tabIndex = 0;
			uIUserInfoParamData.userBaseSimple = _userData.userBaseSimple;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoWindowController", uIUserInfoParamData);
		}
	}

	public void ShowOpion(bool bValue)
	{
		UIUtils.SetActive(_monoData.goTeammate, bValue);
	}

	private void OnGMEAudioStateChanged(bool open, uint playerUid)
	{
		if (playerUid == _userData.user_base.userId)
		{
			UIUtils.SetActive(_monoData.goVoice, open);
		}
	}
}
