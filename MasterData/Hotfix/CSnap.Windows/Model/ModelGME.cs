using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;

namespace Model;

public class ModelGME : ModelBase
{
	public enum AudioState
	{
		Off,
		Team,
		All
	}

	public enum EnterBattleState
	{
		None,
		Room,
		TeamSinglePlayer,
		TeamMultiPlayer
	}

	public class GMERoomMember
	{
		public uint PlayerUid;

		public bool Speaking;

		public int Volume = 100;

		public int AudioStateMask;

		public void Clear()
		{
			PlayerUid = 0u;
			Speaking = false;
			Volume = 100;
			AudioStateMask = 0;
		}
	}

	private readonly int[] _audioModeIds = new int[4] { 3, 5, 9, 11 };

	public const int MaxPlayerVolume = 200;

	public const int MinPlayerVolume = 1;

	private const int DefaultRangeAudioTeamId = 1;

	private const string MasterVolumeAttenuationKey = "MasterVolumeAttenuation_Mic";

	private const int MasterVolumeAttenuationValue_On = 70;

	private const int MasterVolumeAttenuationValue_Off = 100;

	public const int AudioIconKey_MicOff = 2632;

	public const int AudioIconKey_MicTeam = 2633;

	public const int AudioIconKey_MicAll = 2634;

	public const int AudioIconKey_SpeakerOff = 2635;

	public const int AudioIconKey_SpeakerTeam = 2636;

	public const int AudioIconKey_SpeakerAll = 2637;

	public const int AudioLabelKey_Off = 2300;

	public const int AudioLabelKey_Team = 2301;

	public const int AudioLabelKey_All = 2302;

	public const int AudioLabelKey_PERMISSION_NotDetermined = 2303;

	private int _currentAudioModeIndex;

	private int _currentRangeAudioTeamId;

	private AudioState _currentSpeakerState;

	private AudioState _currentMicState;

	private const AudioState DefaultSpeakerState = AudioState.All;

	private const AudioState DefaultMicState = AudioState.Off;

	private int _currentMediaRoomId;

	private EnterBattleState _currentEnterBattleState;

	private List<GMERoomMember> _currentRoomMembers = new List<GMERoomMember>();

	private const int DefaultVolume = 100;

	private Dictionary<uint, int> _botVolumeDict = new Dictionary<uint, int>();

	private SC_AllowJoinBattle _joinBattleInfo;

	private SC_LoginMatchTeamInfo _loginMatchTeamInfo;

	private const int AUDIO_STATE_BITS = 3;

	private const int TEAM_ID_BITS = 11;

	private const int AUDIO_STATE_MASK = 7;

	private const int TEAM_ID_MASK = 2047;

	public int CurrentAudioModeIndex => _currentAudioModeIndex;

	public AudioState currentSpeakerState => _currentSpeakerState;

	public AudioState currentMicState => _currentMicState;

	public int CurrentLogicMediaRoomId => _currentMediaRoomId;

	public EnterBattleState CurrentEnterBattleState => _currentEnterBattleState;

	protected override void Ctor()
	{
		Signals.Get<OnBattleRoomDataChange>().AddListener(OnBattleRoomDataChange);
		Signals.Get<RefreshRoomWindowSignal>().AddListener(OnRoomDataRefresh);
		Signals.Get<MatchRoomWindowSignal>().AddListener(OnEnterMatchTeam);
		Signals.Get<MatchEnterTeamSignal>().AddListener(OnEnterMatchTeam);
		Signals.Get<LogInMatchTeamSignal>().AddListener(OnLoginEnterMatchTeam);
		Signals.Get<LeaveMatchTeamSignal>().AddListener(OnLeaveMatchTeam);
		Signals.Get<TickTeamMember>().AddListener(OnTickTeamMember);
		Signals.Get<RemoveMatchTeamUserSignal>().AddListener(OnTickTeamMember);
		Signals.Get<OnEnterBattleSignal>().AddListener(OnEnterBattle);
		Signals.Get<RefreshChatRoomData>().AddListener(OnRefreshChatRoomData);
		Signals.Get<OnReceivedLogicChatRoomInfo>().AddListener(OnReceivedLogicChatRoomInfo);
		Signals.Get<OnReceivedLogicChatRoomMsg>().AddListener(OnReceivedLogicChatRoomMsg);
		Signals.Get<OnGMESDKRoomStatusChanged>().AddListener(OnGMESDKRoomStatusChanged);
		Signals.Get<OnGMESDKRoomSwitchCompleted>().AddListener(OnGMESDKRoomSwitchCompleted);
		Signals.Get<OnGMESDKPlayerAudioStatusChanged>().AddListener(OnGMESDKPlayerAudioStatusChanged);
		BindServerMessage(typeof(SC_LoginMatchTeamInfo), On_SC_LoginMatchTeamInfo);
		BindServerMessage(typeof(SC_AllowJoinBattle), On_SC_AllowJoinBattle);
		BindServerMessage(typeof(SC_LeaveChatRoomNtf), On_SC_LeaveChatRoomNtf);
	}

	protected override void Dtor()
	{
		Signals.Get<OnBattleRoomDataChange>().RemoveListener(OnBattleRoomDataChange);
		Signals.Get<RefreshRoomWindowSignal>().RemoveListener(OnRoomDataRefresh);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(OnEnterMatchTeam);
		Signals.Get<MatchEnterTeamSignal>().RemoveListener(OnEnterMatchTeam);
		Signals.Get<LogInMatchTeamSignal>().RemoveListener(OnLoginEnterMatchTeam);
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(OnLeaveMatchTeam);
		Signals.Get<TickTeamMember>().RemoveListener(OnTickTeamMember);
		Signals.Get<RemoveMatchTeamUserSignal>().RemoveListener(OnTickTeamMember);
		Signals.Get<OnEnterBattleSignal>().RemoveListener(OnEnterBattle);
		Signals.Get<RefreshChatRoomData>().RemoveListener(OnRefreshChatRoomData);
		Signals.Get<OnReceivedLogicChatRoomInfo>().RemoveListener(OnReceivedLogicChatRoomInfo);
		Signals.Get<OnReceivedLogicChatRoomMsg>().RemoveListener(OnReceivedLogicChatRoomMsg);
		Signals.Get<OnGMESDKRoomStatusChanged>().RemoveListener(OnGMESDKRoomStatusChanged);
		Signals.Get<OnGMESDKRoomSwitchCompleted>().RemoveListener(OnGMESDKRoomSwitchCompleted);
		Signals.Get<OnGMESDKPlayerAudioStatusChanged>().RemoveListener(OnGMESDKPlayerAudioStatusChanged);
		UnbindServerMessage(typeof(SC_LoginMatchTeamInfo), On_SC_LoginMatchTeamInfo);
		UnbindServerMessage(typeof(SC_AllowJoinBattle), On_SC_AllowJoinBattle);
		UnbindServerMessage(typeof(SC_LeaveChatRoomNtf), On_SC_LeaveChatRoomNtf);
	}

	public override void OnInitialized()
	{
		SetAudioState(AudioState.All, AudioState.Off);
	}

	protected override void OnReset()
	{
		_currentEnterBattleState = EnterBattleState.None;
		OnExitBattleRoomOrTeam();
		OnExitLogicChatRoom();
		ClearBotVolumeCache();
		ClearBattleInfoCache();
	}

	public void OnEnterLobby()
	{
		ModelFacade4All.GetModel<ModelChat>().ReqRoomInfo4GME();
		ClearBotVolumeCache();
	}

	private void OnRefreshChatRoomData(int chatType)
	{
		if (chatType != 5 && chatType != 2 && chatType != 7)
		{
			return;
		}
		ModelChat model = ModelFacade4All.GetModel<ModelChat>();
		CHAT_CHANNEL_TYPE currentBattleChannelType = model.GetCurrentBattleChannelType();
		int num = model.GetPublicChatBox(currentBattleChannelType)?.chatRoomId ?? 0;
		if (_currentMediaRoomId != num)
		{
			if (num != 0)
			{
				OnEnterLogicChatRoom(num);
			}
			else
			{
				OnExitLogicChatRoom();
			}
		}
	}

	private void OnReceivedLogicChatRoomInfo(TeamRoomInfo teamRoomInfo)
	{
		if (teamRoomInfo.RoomId != _currentMediaRoomId)
		{
			return;
		}
		bool flag = false;
		foreach (ChatRoomMemberInfo roomMemberInfo in teamRoomInfo.Members)
		{
			GMERoomMember gMERoomMember = _currentRoomMembers.Find((GMERoomMember item) => item.PlayerUid == roomMemberInfo.Uid);
			if (gMERoomMember != null)
			{
				flag |= gMERoomMember.AudioStateMask != roomMemberInfo.VoiceSwitchInfo;
				gMERoomMember.AudioStateMask = roomMemberInfo.VoiceSwitchInfo;
				continue;
			}
			flag = true;
			_currentRoomMembers.Add(new GMERoomMember
			{
				AudioStateMask = roomMemberInfo.VoiceSwitchInfo,
				PlayerUid = roomMemberInfo.Uid
			});
		}
		if (flag)
		{
			CheckRealGMERoom();
		}
	}

	private void CheckRealGMERoom()
	{
		bool flag = false;
		if (_currentMediaRoomId != 0 && (_currentMicState != AudioState.Off || _currentSpeakerState != AudioState.Off))
		{
			uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
			foreach (GMERoomMember currentRoomMember in _currentRoomMembers)
			{
				if (currentRoomMember.PlayerUid != roleId)
				{
					DecodeAudioState(currentRoomMember.AudioStateMask, out var rangeAudioTeamId, out var micState, out var speakerState);
					flag = CheckNeedConnectAudio(_currentMicState, _currentRangeAudioTeamId, speakerState, rangeAudioTeamId);
					if (flag)
					{
						break;
					}
					flag = CheckNeedConnectAudio(_currentSpeakerState, _currentRangeAudioTeamId, micState, rangeAudioTeamId);
					if (flag)
					{
						break;
					}
				}
			}
		}
		if (flag)
		{
			MonoSingleton<GMESDKManager>.Instance.JoinRoom(_currentMediaRoomId.ToString());
		}
		else
		{
			MonoSingleton<GMESDKManager>.Instance.ExitRoom();
		}
	}

	private bool CheckNeedConnectAudio(AudioState selfState, int selfTeamId, AudioState otherState, int otherTeamId)
	{
		if (selfState == AudioState.Off || otherState == AudioState.Off)
		{
			return false;
		}
		if (selfState == AudioState.All || otherState == AudioState.All)
		{
			return true;
		}
		if (selfState == AudioState.Team && otherState == AudioState.Team)
		{
			return selfTeamId == otherTeamId;
		}
		return false;
	}

	private void OnReceivedLogicChatRoomMsg(ulong uid, ChatMsgContent chatMsgContent)
	{
		if (ModelFacade4All.GetModel<ModelPlayer>().RoleId != uid)
		{
			bool flag = false;
			GMERoomMember gMERoomMember = _currentRoomMembers.Find((GMERoomMember item) => item.PlayerUid == uid);
			if (gMERoomMember != null)
			{
				flag = gMERoomMember.AudioStateMask != chatMsgContent.VoiceSwitchInfo;
				gMERoomMember.AudioStateMask = chatMsgContent.VoiceSwitchInfo;
			}
			else
			{
				flag = true;
				_currentRoomMembers.Add(new GMERoomMember
				{
					AudioStateMask = chatMsgContent.VoiceSwitchInfo,
					PlayerUid = (uint)uid
				});
			}
			if (flag)
			{
				CheckRealGMERoom();
			}
		}
	}

	private void OnBattleRoomDataChange(bool roomExisted, bool isLogin)
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (isLogin)
		{
			if (roomExisted)
			{
				OnEnterBattleRoom();
			}
			else if (!model.IsInBattleTeam())
			{
				OnLeaveBattleRoom(isLogin: true);
			}
		}
		else if (roomExisted)
		{
			OnEnterBattleRoom();
		}
		else
		{
			OnLeaveBattleRoom();
		}
	}

	private void OnRoomDataRefresh(RoomWindowData obj)
	{
		if (obj.refreshType != E_RoomWindow_Refresh_Type.UserList)
		{
			return;
		}
		Dictionary<int, RoomUserData> roomUsers = (ModelFacade4Lobby.GetModel<ModelRoom>()?.GetCurRoomData())?.roomUsers;
		bool flag = false;
		for (int num = _currentRoomMembers.Count - 1; num >= 0; num--)
		{
			uint playerUid = _currentRoomMembers.get_Item(num).PlayerUid;
			if (!RoomMemberExisted(playerUid))
			{
				_currentRoomMembers.get_Item(num).Clear();
				Signals.Get<OnGMEPlayerAudioStatusChanged>().Dispatch(arg1: false, playerUid);
				_currentRoomMembers.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			CheckRealGMERoom();
		}
		bool RoomMemberExisted(uint uid)
		{
			if (roomUsers == null)
			{
				return false;
			}
			foreach (KeyValuePair<int, RoomUserData> item in roomUsers)
			{
				if (item.Value.userId == uid)
				{
					return true;
				}
			}
			return false;
		}
	}

	private void OnEnterMatchTeam()
	{
		_currentRangeAudioTeamId = 1;
		CheckRealGMERoomAndUploadAudioState();
		MonoSingleton<GMESDKManager>.Instance.SetRangeAudioTeamID(1);
		ModelFacade4All.GetModel<ModelChat>().ReqRoomInfo4GME();
	}

	private void OnLoginEnterMatchTeam()
	{
		OnEnterMatchTeam();
		ModelFacade4All.GetModel<ModelChat>().ReqRoomInfo4GME();
	}

	private void OnEnterBattleRoom()
	{
		FallbackAudioState();
		_currentRangeAudioTeamId = 1;
		CheckRealGMERoomAndUploadAudioState();
		MonoSingleton<GMESDKManager>.Instance.SetRangeAudioTeamID(1);
		ModelFacade4All.GetModel<ModelChat>().ReqRoomInfo4GME();
	}

	private void OnLeaveBattleRoom(bool isLogin = false)
	{
		OnExitLogicChatRoom();
		OnExitBattleRoomOrTeam(isLogin);
	}

	private void OnLeaveMatchTeam()
	{
		OnExitLogicChatRoom();
		OnExitBattleRoomOrTeam();
	}

	private void OnTickTeamMember(uint userId)
	{
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		if (userId == roleId)
		{
			OnLeaveMatchTeam();
		}
		else
		{
			OnTeammateExit(userId);
		}
	}

	private void OnTeammateExit(uint userId)
	{
		bool flag = false;
		for (int i = 0; i < _currentRoomMembers.Count; i++)
		{
			if (_currentRoomMembers.get_Item(i).PlayerUid == userId)
			{
				flag = true;
				_currentRoomMembers.get_Item(i).Clear();
				Signals.Get<OnGMEPlayerAudioStatusChanged>().Dispatch(arg1: false, userId);
				_currentRoomMembers.RemoveAt(i);
				break;
			}
		}
		if (flag)
		{
			CheckRealGMERoom();
		}
	}

	private void OnEnterLogicChatRoom(int chatRoomId)
	{
		if (_currentMediaRoomId != chatRoomId)
		{
			ClearRoomMembersCache();
			_currentMediaRoomId = chatRoomId;
			CheckRealGMERoomAndUploadAudioState();
		}
	}

	private void OnExitLogicChatRoom()
	{
		_currentMediaRoomId = 0;
		CheckRealGMERoom();
		ClearRoomMembersCache();
	}

	private void OnExitBattleRoomOrTeam(bool isLogin = false)
	{
		_currentRangeAudioTeamId = 1;
		if (!isLogin)
		{
			SetAudioState(AudioState.All, AudioState.Off);
		}
		MonoSingleton<GMESDKManager>.Instance.SetRangeAudioTeamID(1);
	}

	public void OnEnterBattle()
	{
		EnterBattleState currentEnterBattleState = EnterBattleState.None;
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model.IsInBattleTeam())
		{
			currentEnterBattleState = (CheckIsInMultiPlayerTeam(model.GetBattleTeam()) ? EnterBattleState.TeamMultiPlayer : EnterBattleState.TeamSinglePlayer);
		}
		else if (model.IsInRoom())
		{
			currentEnterBattleState = EnterBattleState.Room;
		}
		_currentEnterBattleState = currentEnterBattleState;
		if (_currentEnterBattleState != EnterBattleState.TeamMultiPlayer)
		{
			FallbackAudioState();
		}
		if (_currentEnterBattleState == EnterBattleState.TeamMultiPlayer)
		{
			_currentRangeAudioTeamId = GenerateRangeAudioTeamId();
			CheckRealGMERoomAndUploadAudioState();
			MonoSingleton<GMESDKManager>.Instance.SetRangeAudioTeamID(_currentRangeAudioTeamId);
		}
	}

	public bool CheckIsInMultiPlayerTeam(CGameBattleTeamData battleTeamData)
	{
		int num = 0;
		CUserMatchBattleInfo[] allUsers = battleTeamData.allUsers;
		for (int i = 0; i < allUsers.Length; i++)
		{
			if (allUsers[i].user_base.userId != 0L && ++num > 1)
			{
				break;
			}
		}
		return num > 1;
	}

	public void OnLogin()
	{
		ModelFacade4All.GetModel<ModelChat>().ReqRoomInfo4GME();
		ClearBotVolumeCache();
	}

	private void On_SC_AllowJoinBattle(IMessage iMsg)
	{
		_joinBattleInfo = (SC_AllowJoinBattle)iMsg;
		CheckReconnect();
	}

	private void On_SC_LoginMatchTeamInfo(IMessage iMsg)
	{
		_loginMatchTeamInfo = (SC_LoginMatchTeamInfo)iMsg;
		CheckReconnect();
	}

	private void On_SC_LeaveChatRoomNtf(IMessage iMsg)
	{
		SC_LeaveChatRoomNtf sC_LeaveChatRoomNtf = (SC_LeaveChatRoomNtf)iMsg;
		if (_currentMediaRoomId == sC_LeaveChatRoomNtf.RoomId)
		{
			OnExitLogicChatRoom();
		}
	}

	private void CheckReconnect()
	{
		if (!ModelFacade4All.GetModel<ModelBattle>().IsInBattle || _joinBattleInfo == null || !_joinBattleInfo.Reconnect)
		{
			return;
		}
		EnterBattleState enterBattleState = EnterBattleState.None;
		if (_loginMatchTeamInfo != null)
		{
			int num = 0;
			foreach (UserMatchBattleInfo allUser in _loginMatchTeamInfo.Team.AllUsers)
			{
				UserBaseSimpleShow userBaseSimpleShow = allUser.UserBaseSimpleShow;
				if (userBaseSimpleShow != null && userBaseSimpleShow.UserId != 0 && ++num > 1)
				{
					break;
				}
			}
			enterBattleState = ((num > 1) ? EnterBattleState.TeamMultiPlayer : EnterBattleState.TeamSinglePlayer);
		}
		else
		{
			enterBattleState = EnterBattleState.Room;
		}
		_currentEnterBattleState = enterBattleState;
		if (_currentEnterBattleState != EnterBattleState.TeamMultiPlayer)
		{
			FallbackAudioState();
		}
		if (_currentEnterBattleState == EnterBattleState.TeamMultiPlayer)
		{
			_currentRangeAudioTeamId = GenerateRangeAudioTeamIdWithCache();
			CheckRealGMERoomAndUploadAudioState();
			MonoSingleton<GMESDKManager>.Instance.SetRangeAudioTeamID(_currentRangeAudioTeamId);
		}
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().Dispatch();
		Signals.Get<OnGMEPlayerMicStatusChanged>().Dispatch();
	}

	private int GenerateRangeAudioTeamId()
	{
		int num = 0;
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		RepeatedField<UserBattleSimpleShow> allUsers = model.GetJoinBattleData().AllUsers;
		CUserMatchBattleInfo[] allUsers2 = model.GetBattleTeam().allUsers;
		for (int i = 0; i < allUsers2.Length; i++)
		{
			ulong userId = allUsers2[i].user_base.userId;
			if (userId == 0L)
			{
				continue;
			}
			int num2 = 0;
			using (IEnumerator<UserBattleSimpleShow> enumerator = allUsers.GetEnumerator())
			{
				while (enumerator.MoveNext() && enumerator.Current.UserBase.UserId != userId)
				{
					num2++;
				}
			}
			num |= 1 << num2 + 1;
		}
		return num;
	}

	private int GenerateRangeAudioTeamIdWithCache()
	{
		int num = 0;
		foreach (UserMatchBattleInfo allUser in _loginMatchTeamInfo.Team.AllUsers)
		{
			uint num2 = allUser.UserBaseSimpleShow?.UserId ?? 0;
			if (num2 == 0)
			{
				continue;
			}
			int num3 = 0;
			using (IEnumerator<UserBattleSimpleShow> enumerator2 = _joinBattleInfo.AllUsers.GetEnumerator())
			{
				while (enumerator2.MoveNext() && (enumerator2.Current.UserBase?.UserId ?? 0) != num2)
				{
					num3++;
				}
			}
			num |= 1 << num3 + 1;
		}
		return num;
	}

	private void FallbackAudioState()
	{
		AudioState speakerState = ((_currentSpeakerState != AudioState.Team) ? _currentSpeakerState : AudioState.Off);
		AudioState micState = ((_currentMicState != AudioState.Team) ? _currentMicState : AudioState.Off);
		SetAudioState(speakerState, micState);
	}

	public void SetAudioState(AudioState speakerState, AudioState micState)
	{
		int num;
		if (_currentMicState == micState)
		{
			num = ((_currentSpeakerState != speakerState) ? 1 : 0);
			if (num == 0)
			{
				goto IL_005e;
			}
		}
		else
		{
			num = 1;
		}
		AudioState audioState = ((speakerState <= AudioState.Off) ? AudioState.Team : speakerState);
		int num2 = (int)(((int)(((micState <= AudioState.Off) ? AudioState.Team : micState) - 1) << 1) + (audioState - 1));
		if (_currentAudioModeIndex != num2)
		{
			_currentAudioModeIndex = num2;
			int rangeAudioMode = _audioModeIds[_currentAudioModeIndex];
			MonoSingleton<GMESDKManager>.Instance.SetRangeAudioMode(rangeAudioMode);
		}
		goto IL_005e;
		IL_005e:
		if (_currentSpeakerState != speakerState)
		{
			_currentSpeakerState = speakerState;
			bool flag = speakerState != AudioState.Off;
			if (MonoSingleton<GMESDKManager>.Instance.CheckInRoom() && MonoSingleton<GMESDKManager>.Instance.GetSpeakerEnabled() != flag)
			{
				MonoSingleton<GMESDKManager>.Instance.EnableSpeaker(flag);
			}
			Signals.Get<OnGMEPlayerSpeakerStatusChanged>().Dispatch();
		}
		if (_currentMicState != micState)
		{
			_currentMicState = micState;
			if (MonoSingleton<GMESDKManager>.Instance.CheckInRoom())
			{
				bool flag2 = micState != AudioState.Off;
				if (MonoSingleton<GMESDKManager>.Instance.GetMicEnabled() != flag2)
				{
					MonoSingleton<GMESDKManager>.Instance.EnableMic(flag2);
					OnMicStateChange();
				}
			}
			Signals.Get<OnGMEPlayerMicStatusChanged>().Dispatch();
		}
		if (num != 0)
		{
			CheckRealGMERoomAndUploadAudioState();
		}
	}

	private void OnGMESDKRoomStatusChanged()
	{
		if (MonoSingleton<GMESDKManager>.Instance.CheckInRoom())
		{
			SyncAudioState();
			foreach (GMERoomMember currentRoomMember in _currentRoomMembers)
			{
				MonoSingleton<GMESDKManager>.Instance.SetSpeakerVolumeByUserID(currentRoomMember.PlayerUid, currentRoomMember.Volume);
			}
		}
		else
		{
			foreach (GMERoomMember currentRoomMember2 in _currentRoomMembers)
			{
				if (currentRoomMember2.Speaking)
				{
					currentRoomMember2.Speaking = false;
					Signals.Get<OnGMEPlayerAudioStatusChanged>().Dispatch(arg1: false, currentRoomMember2.PlayerUid);
				}
			}
		}
		ModifyMasterVolumeAttention();
	}

	private void OnGMESDKRoomSwitchCompleted()
	{
		SyncAudioState();
		ModifyMasterVolumeAttention();
	}

	private void OnGMESDKPlayerAudioStatusChanged(bool open, uint playerUid)
	{
		int num = _currentRoomMembers.FindIndex((GMERoomMember item) => item.PlayerUid == playerUid);
		if (num != -1)
		{
			_currentRoomMembers.get_Item(num).Speaking = open;
			Signals.Get<OnGMEPlayerAudioStatusChanged>().Dispatch(open, playerUid);
		}
	}

	private void ClearRoomMembersCache()
	{
		for (int i = 0; i < _currentRoomMembers.Count; i++)
		{
			uint playerUid = _currentRoomMembers.get_Item(i).PlayerUid;
			_currentRoomMembers.get_Item(i).Clear();
			SetSpeakerVolumeByUserID(playerUid, 100, isBot: false);
			Signals.Get<OnGMEPlayerAudioStatusChanged>().Dispatch(arg1: false, playerUid);
		}
		_currentRoomMembers.Clear();
	}

	private void ClearBotVolumeCache()
	{
		_botVolumeDict.Clear();
	}

	private void ClearBattleInfoCache()
	{
		_joinBattleInfo = null;
		_loginMatchTeamInfo = null;
	}

	private void OnMicStateChange()
	{
		ModifyMasterVolumeAttention();
	}

	private void SyncAudioState()
	{
		MonoSingleton<GMESDKManager>.Instance.SetRangeAudioMode(_audioModeIds[_currentAudioModeIndex]);
		MonoSingleton<GMESDKManager>.Instance.SetRangeAudioTeamID(_currentRangeAudioTeamId);
		MonoSingleton<GMESDKManager>.Instance.EnableSpeaker(_currentSpeakerState > AudioState.Off);
		MonoSingleton<GMESDKManager>.Instance.EnableMic(_currentMicState > AudioState.Off);
	}

	private void ModifyMasterVolumeAttention()
	{
		bool flag = MonoSingleton<GMESDKManager>.Instance.CheckInRoom();
		bool micEnabled = MonoSingleton<GMESDKManager>.Instance.GetMicEnabled();
		bool flag2 = flag & micEnabled;
		AudioManager.Instance.SetRTPCValue("MasterVolumeAttenuation_Mic", flag2 ? 70 : 100);
	}

	public static void OpenChangeAudioModePanel(RectTransform root, bool showTeamButton, bool editMic)
	{
		ChangeAudioModePanelControllerData changeAudioModePanelControllerData = GenericPool<ChangeAudioModePanelControllerData>.Get();
		changeAudioModePanelControllerData.AnchorTransform = root;
		changeAudioModePanelControllerData.ShowTeamButton = showTeamButton;
		changeAudioModePanelControllerData.EditMic = editMic;
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("ChangeAudioModePanelController", changeAudioModePanelControllerData);
		GenericPool<ChangeAudioModePanelControllerData>.Release(changeAudioModePanelControllerData);
	}

	public static void InGameOpenChangeAudioModePanel(RectTransform root, string screenId)
	{
		ChangeAudioModePanelControllerData changeAudioModePanelControllerData = GenericPool<ChangeAudioModePanelControllerData>.Get();
		changeAudioModePanelControllerData.AnchorTransform = root;
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen(screenId, changeAudioModePanelControllerData);
		GenericPool<ChangeAudioModePanelControllerData>.Release(changeAudioModePanelControllerData);
	}

	public int GetRecvStreamLevel(uint userId)
	{
		return MonoSingleton<GMESDKManager>.Instance.GetRecvStreamLevel(userId.ToString());
	}

	public bool GetRoomMemberSpeaking(uint userId)
	{
		return _currentRoomMembers.Find((GMERoomMember item) => item.PlayerUid == userId)?.Speaking ?? false;
	}

	public int GetSpeakerVolumeByUserID(uint playerUid, bool isBot)
	{
		if (isBot)
		{
			if (!_botVolumeDict.TryGetValue(playerUid, out var value))
			{
				value = 100;
				_botVolumeDict.Add(playerUid, 100);
			}
			return value;
		}
		return _currentRoomMembers.Find((GMERoomMember item) => item.PlayerUid == playerUid)?.Volume ?? 100;
	}

	public void SetSpeakerVolumeByUserID(uint playerUid, int volume, bool isBot)
	{
		if (isBot && _botVolumeDict.ContainsKey(playerUid))
		{
			_botVolumeDict.set_Item(playerUid, volume);
		}
		GMERoomMember gMERoomMember = _currentRoomMembers.Find((GMERoomMember item) => item.PlayerUid == playerUid);
		if (gMERoomMember != null)
		{
			gMERoomMember.Volume = volume;
		}
		if (MonoSingleton<GMESDKManager>.Instance.CheckInRoom())
		{
			MonoSingleton<GMESDKManager>.Instance.SetSpeakerVolumeByUserID(playerUid, volume);
		}
	}

	public void SetMicStateWithPermission(AudioState newState, Action<bool> callback)
	{
		MonoSingleton<PermissionManager>.Instance.RequestMicPermission((bool enable) =>
		{
			if (enable)
			{
				SetAudioState(currentSpeakerState, newState);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2303uL);
			}
			callback?.Invoke(enable);
		});
	}

	private void CheckRealGMERoomAndUploadAudioState()
	{
		if (_currentMediaRoomId != 0)
		{
			CheckRealGMERoom();
			EncodeAudioState(out var audioStateMask, _currentRangeAudioTeamId, _currentMicState, _currentSpeakerState);
			ModelChat model = ModelFacade4All.GetModel<ModelChat>();
			CHAT_CHANNEL_TYPE currentBattleChannelType = model.GetCurrentBattleChannelType();
			ChatMsgContent chatMsgContent = GenericPool<ChatMsgContent>.Get();
			chatMsgContent.MsgType = 6;
			chatMsgContent.VoiceSwitchInfo = audioStateMask;
			model.SencMsg2Room(currentBattleChannelType, chatMsgContent);
		}
	}

	private void EncodeAudioState(out int audioStateMask, int rangeAudioTeamId, AudioState micState, AudioState speakerState)
	{
		audioStateMask = 0;
		audioStateMask |= (rangeAudioTeamId & 0x7FF) << 6;
		audioStateMask |= (int)(micState & (AudioState)7) << 3;
		audioStateMask |= (int)(speakerState & (AudioState)7);
	}

	private void DecodeAudioState(int audioStateMask, out int rangeAudioTeamId, out AudioState micState, out AudioState speakerState)
	{
		speakerState = (AudioState)(audioStateMask & 7);
		micState = (AudioState)((audioStateMask >> 3) & 7);
		rangeAudioTeamId = (audioStateMask >> 6) & 0x7FF;
	}
}
