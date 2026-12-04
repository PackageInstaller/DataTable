#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using GME;
using UnityEngine;

namespace CSnap.Client;

public class GMESDKManager : MonoSingleton<GMESDKManager>
{
	private readonly float[] _position = new float[3];

	private ITMGRoomType _roomType = ITMGRoomType.ITMG_ROOM_TYPE_FLUENCY;

	private GMEEnginePollHelper _gmeEnginePollHelper;

	private string currentRoomId;

	private bool _init;

	private bool _switchingRoom;

	private string _targetRoomId;

	private void OnExitRoomComplete()
	{
		ShowLogText("OnExitRoomComplete");
		Signals.Get<OnGMESDKRoomStatusChanged>().Dispatch();
		OnRoomChanged();
	}

	private void OnRoomDisconnect(int err, string errInfo)
	{
		ShowLogText($"OnRoomDisconnect,err:{err} errInfo:{errInfo}");
	}

	private void OnEndpointsUpdateInfo(int eventID, int count, string[] identifierList)
	{
		RefreshMemberList(identifierList, eventID);
	}

	private void RefreshMemberList(string[] memberList, int eventID)
	{
		switch (eventID)
		{
		case 1:
		{
			string[] array = memberList;
			foreach (string text4 in array)
			{
				ShowLogText("[RefreshMemberList] player enter room:" + text4, editor: true);
				Signals.Get<OnGMESDKPlayerEnterAndExitRoom>().Dispatch(arg1: true, uint.Parse(text4));
			}
			break;
		}
		case 2:
		{
			string[] array = memberList;
			foreach (string text2 in array)
			{
				ShowLogText("[RefreshMemberList] player exit room:" + text2, editor: true);
				Signals.Get<OnGMESDKPlayerEnterAndExitRoom>().Dispatch(arg1: false, uint.Parse(text2));
			}
			break;
		}
		case 5:
		{
			string[] array = memberList;
			foreach (string text3 in array)
			{
				ShowLogText("[RefreshMemberList] player play Audio:" + text3, editor: true);
				Signals.Get<OnGMESDKPlayerAudioStatusChanged>().Dispatch(arg1: true, uint.Parse(text3));
			}
			break;
		}
		case 6:
		{
			string[] array = memberList;
			foreach (string text in array)
			{
				ShowLogText("[RefreshMemberList] player stop Audio:" + text, editor: true);
				Signals.Get<OnGMESDKPlayerAudioStatusChanged>().Dispatch(arg1: false, uint.Parse(text));
			}
			break;
		}
		}
	}

	private void OnEnterRoomComplete(int err, string errInfo)
	{
		if (err != 0)
		{
			ShowLogText($"join GME room failed, err:{err}, errInfo:{errInfo}");
		}
		else
		{
			ITMGContext.GetInstance().GetRoom().UpdateSelfPosition(_position, _position, _position, _position);
			ITMGContext.GetInstance().GetRoom().UpdateAudioRecvRange(1f);
			Signals.Get<OnGMESDKRoomStatusChanged>().Dispatch();
			ShowLogText("join GME room success!");
		}
		OnRoomChanged();
	}

	public void OnSelectVoiceType(int index)
	{
		ITMGContext.GetInstance().GetAudioEffectCtrl().SetVoiceType((ITMG_VOICE_TYPE)index);
	}

	public void OnRoomTypeChangedEvent(int roomtype)
	{
		ShowLogText("OnRoomTypeChangedEvent: " + roomtype);
	}

	public void OnNetworkQualityStatistics(TMGNetworkQuality localQuality, List<TMGNetworkQuality> remoteQuality)
	{
		ShowLogText("OnNetworkQualityStatistics: local-quality: " + localQuality.quality.ToString() + " upLoss: " + localQuality.upLoss + " downLoss: " + localQuality.downLoss + " rtt: " + localQuality.rtt);
	}

	public void OnEvent(int eventType, int subEventType, string data)
	{
		ShowLogText("OnEvent: eventType eventType" + eventType + "subEventType: " + subEventType + " data: " + data);
		switch (eventType)
		{
		case 1020:
			QAVRoomUserVolumeChange(data);
			break;
		case 11:
			ShowLogText($"start reconnect!");
			break;
		case 12:
			ShowLogText($"reconnect success!");
			break;
		case 13:
			if (subEventType == 0)
			{
				ShowLogText($"switch room success.");
				GMEUserConfig.SetRoomID(currentRoomId);
			}
			else
			{
				ShowLogText($"switch room failed. error_info = {data}");
			}
			Signals.Get<OnGMESDKRoomSwitchCompleted>().Dispatch();
			OnRoomChanged();
			break;
		case 1092:
			ShowLogText($"customsata eventType:{eventType} subEventType: {subEventType} data: {data}");
			break;
		case 1093:
			ShowLogText($"SEIData eventType:{eventType} data: {data}");
			break;
		case 1008:
		case 1009:
		case 1010:
			ShowLogText($"speakerDevice eventType:{eventType} subEventType: {subEventType} data: {data}");
			break;
		case 1011:
		case 1012:
		case 1013:
			ShowLogText($"micDevice eventType:{eventType} subEventType: {subEventType} data: {data}");
			break;
		case 6000:
			switch (subEventType)
			{
			case 0:
			{
				GMEOperateRemoteDeviceInfo gMEOperateRemoteDeviceInfo = new GMEOperateRemoteDeviceInfo();
				gMEOperateRemoteDeviceInfo = JsonUtility.FromJson<GMEOperateRemoteDeviceInfo>(data);
				if (gMEOperateRemoteDeviceInfo.result == 0)
				{
					_ = gMEOperateRemoteDeviceInfo.operate_value;
				}
				ShowLogText($"room remote mic operator eventType:{eventType} subEventType: {subEventType} data: {data}");
				break;
			}
			case 1:
				ShowLogText($"room remote operator eventType:{eventType} subEventType: {subEventType} data: {data}");
				break;
			}
			break;
		case 1023:
			QAVRoomUserSpectrumChange(data);
			break;
		}
	}

	private void QAVRoomUserVolumeChange(string data)
	{
		ShowLogText("QAVRoomUserVolumeChange: " + data);
	}

	private void QAVRoomUserSpectrumChange(string data)
	{
	}

	public void ShowLogText(string text, bool editor = false)
	{
	}

	public void ShowLogErrorText(string text)
	{
		CSnapLogInstance.Error("[SDK][GME] " + text);
	}

	public void Start()
	{
		ShowLogText("Start");
		ITMGContext.GetInstance().OnExitRoomCompleteEvent += OnExitRoomComplete;
		ITMGContext.GetInstance().OnRoomDisconnectEvent += OnRoomDisconnect;
		ITMGContext.GetInstance().OnEndpointsUpdateInfoEvent += OnEndpointsUpdateInfo;
		ITMGContext.GetInstance().OnRoomTypeChangedEvent += OnRoomTypeChangedEvent;
		ITMGContext.GetInstance().OnNetworkQualityStatisticsEvent += OnNetworkQualityStatistics;
		ITMGContext.GetInstance().onEventCallBack += OnEvent;
		ITMGContext.GetInstance().OnEnterRoomCompleteEvent += OnEnterRoomComplete;
		GMEEnginePollHelper.CreateEnginePollHelper();
		StartListenWindowFocusChanged();
	}

	public void InitLoginGameMediaEngine(string userId)
	{
		ShowLogText("InitLoginGameMediaEngine");
		if (_init)
		{
			ITMGContext.GetInstance().Uninit();
		}
		GMEUserConfig.SetUserID(userId);
		int num = ITMGContext.GetInstance().Init(GMEUserConfig.GetExperientialAppID(), userId);
		if (num != QAVError.OK)
		{
			_init = true;
			ShowLogText($"Init Failed {num}");
		}
		else
		{
			_init = true;
			string text = "sdk_ver:" + ITMGContext.GetInstance().GetSDKVersion() + "appid:" + GMEUserConfig.GetExperientialAppID();
			ShowLogText(text);
		}
	}

	protected override void Dispose()
	{
		ShowLogText("Dispose");
		ITMGContext.GetInstance().OnExitRoomCompleteEvent -= OnExitRoomComplete;
		ITMGContext.GetInstance().OnRoomDisconnectEvent -= OnRoomDisconnect;
		ITMGContext.GetInstance().OnEndpointsUpdateInfoEvent -= OnEndpointsUpdateInfo;
		ITMGContext.GetInstance().OnRoomTypeChangedEvent -= OnRoomTypeChangedEvent;
		ITMGContext.GetInstance().OnNetworkQualityStatisticsEvent -= OnNetworkQualityStatistics;
		ITMGContext.GetInstance().onEventCallBack -= OnEvent;
		ITMGContext.GetInstance().OnEnterRoomCompleteEvent -= OnEnterRoomComplete;
	}

	public bool CheckInRoom()
	{
		return ITMGContext.GetInstance().IsRoomEntered();
	}

	public string GetRoomId()
	{
		if (ITMGContext.GetInstance().IsRoomEntered())
		{
			return ITMGContext.GetInstance().GetRoom().GetRoomID();
		}
		return "None";
	}

	public void JoinRoomEditor(string sRoomId)
	{
		JoinRoom(sRoomId + "_XProject");
	}

	public void JoinRoom(string sRoomId)
	{
		if (!(_targetRoomId == sRoomId))
		{
			_targetRoomId = sRoomId;
			SwitchRoomInternal();
		}
	}

	public void ExitRoom()
	{
		if (!string.IsNullOrEmpty(_targetRoomId))
		{
			_targetRoomId = null;
			SwitchRoomInternal();
		}
	}

	public void EnableMic(bool value)
	{
		ITMGContext.GetInstance().GetAudioCtrl().EnableMic(value);
	}

	public void EnableSpeaker(bool value)
	{
		ITMGContext.GetInstance().GetAudioCtrl().EnableSpeaker(value);
	}

	public bool GetMicEnabled()
	{
		return ITMGContext.GetInstance().GetAudioCtrl().GetMicState() == 1;
	}

	public bool GetSpeakerEnabled()
	{
		return ITMGContext.GetInstance().GetAudioCtrl().GetSpeakerState() == 1;
	}

	public void SetRangeAudioTeamID(int teamId)
	{
		if (_init)
		{
			int num = ITMGContext.GetInstance().SetRangeAudioTeamID(teamId);
			ShowLogText($"SetRangeAudioTeamID = {teamId} result = {num}");
		}
	}

	public void SetRangeAudioMode(int modeId)
	{
		if (_init)
		{
			int num = ITMGContext.GetInstance().SetRangeAudioMode((ITMG_RANGE_AUDIO_MODE)modeId);
			ShowLogText($"SetRangeAudioMode = {(ITMG_RANGE_AUDIO_MODE)modeId} result = {num}");
		}
	}

	public int GetRecvStreamLevel(string userId)
	{
		return ITMGContext.GetInstance().GetAudioCtrl().GetRecvStreamLevel(userId);
	}

	public int GetSpeakerVolumeByUserID(uint playerUid)
	{
		string userID = playerUid.ToString();
		return ITMGContext.GetInstance().GetAudioCtrl().GetSpeakerVolumeByUserID(userID);
	}

	public int SetSpeakerVolumeByUserID(uint playerUid, int volume)
	{
		string userID = playerUid.ToString();
		return ITMGContext.GetInstance().GetAudioCtrl().SetSpeakerVolumeByUserID(userID, volume);
	}

	public void SetMicVolume(int volume)
	{
		int num = ITMGContext.GetInstance().GetAudioCtrl().SetMicVolume(volume);
		ShowLogText($"SetMicVolume = {volume} result = {num}");
	}

	public void SetSpeakerVolume(int volume)
	{
		int num = ITMGContext.GetInstance().GetAudioCtrl().SetSpeakerVolume(volume);
		ShowLogText($"SetSpeakerVolume = {volume} result = {num}");
	}

	public int CheckMicPermission()
	{
		ITMG_MIC_PERMISSION iTMG_MIC_PERMISSION = ITMGContext.GetInstance().CheckMicPermission();
		ShowLogText($"CheckMicPermission result = {iTMG_MIC_PERMISSION}");
		return (int)iTMG_MIC_PERMISSION;
	}

	private void SwitchRoomInternal()
	{
		ShowLogText($"SwitchRoomInternal,targetRoomId={_targetRoomId},switchingRoom={_switchingRoom}");
		if (_switchingRoom)
		{
			return;
		}
		if (string.IsNullOrEmpty(_targetRoomId))
		{
			if (ITMGContext.GetInstance().IsRoomEntered())
			{
				_switchingRoom = true;
				ITMGContext.GetInstance().ExitRoom();
			}
			return;
		}
		string authBuffer = GMEUserConfig.GetAuthBuffer(GMEUserConfig.GetExperientialAppID(), _targetRoomId, GMEUserConfig.GetUserID(), GMEUserConfig.GetExperientialauthkey());
		if (authBuffer != null)
		{
			ITMGContext.GetInstance().GetPttCtrl().ApplyPTTAuthbuffer(authBuffer);
			ShowLogText("ApplyPTTAuthbuffer success");
		}
		else
		{
			ShowLogText("get ptt token failed.");
		}
		if (ITMGContext.GetInstance().IsRoomEntered())
		{
			_switchingRoom = true;
			ITMGContext.GetInstance().GetRoom().SwitchRoom(_targetRoomId, authBuffer);
		}
		else
		{
			_switchingRoom = true;
			ITMGContext.GetInstance().EnterRoom(_targetRoomId, _roomType, authBuffer);
		}
		GMEUserConfig.SetRoomID(_targetRoomId);
		GMEUserConfig.SetRoomType(_roomType);
	}

	private void OnRoomChanged()
	{
		_switchingRoom = false;
		string text = null;
		if (ITMGContext.GetInstance().IsRoomEntered())
		{
			text = ITMGContext.GetInstance().GetRoom().GetRoomID();
		}
		if (text != _targetRoomId)
		{
			SwitchRoomInternal();
		}
	}

	private void StartListenWindowFocusChanged()
	{
		AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<AndroidJavaObject>("getWindow", Array.Empty<object>()).Call<AndroidJavaObject>("getDecorView", Array.Empty<object>())
			.Call<AndroidJavaObject>("getViewTreeObserver", Array.Empty<object>());
		OnWindowFocusChangeListener onWindowFocusChangeListener = new OnWindowFocusChangeListener
		{
			onFocusChanged = OnWindowFocusChanged
		};
		androidJavaObject.Call("addOnWindowFocusChangeListener", onWindowFocusChangeListener);
	}

	private void OnWindowFocusChanged(bool hasFocus)
	{
		if (hasFocus)
		{
			ITMGContext.GetInstance().Resume();
		}
		else
		{
			ITMGContext.GetInstance().Pause();
		}
	}
}
