using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class RegisterManager : IDisposable
{
	private static readonly string _REGISTER_SCENARIO_START = "Level100002";

	private Action _registerCompleted;

	private Action _scenarioCompleted;

	public RegisterManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playStart>(CallBack_ScenarioStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playEnd>(CallBack_ScenarioEnd);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playStart>(CallBack_ScenarioStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playEnd>(CallBack_ScenarioEnd);
		_registerCompleted = null;
		_scenarioCompleted = null;
	}

	public void StartRegister(Action registerCompleted)
	{
		_registerCompleted = registerCompleted;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Register });
	}

	public void ConfirmRegister(string name, int gender, Action success, Action fail)
	{
		string empty = string.Empty;
		Proto_Regiser(name, gender, empty, success, fail);
	}

	public void FinishRegister()
	{
		_registerCompleted?.Invoke();
	}

	public void PlayScenario(Action scenarioCompleted)
	{
		_scenarioCompleted = scenarioCompleted;
		Singleton<ScenarioManager>.Get().PlayScenario(_REGISTER_SCENARIO_START);
	}

	private void CallBack_ScenarioStart(string scenarioName)
	{
		if (scenarioName == _REGISTER_SCENARIO_START)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Register });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Login });
		}
	}

	private void CallBack_ScenarioEnd(string scenarioName)
	{
		if (scenarioName == _REGISTER_SCENARIO_START)
		{
			_scenarioCompleted?.Invoke();
		}
	}

	private void Proto_Regiser(string userName, int gender, string code, Action success, Action fail)
	{
		string url = Proto_Buddy_createPlayer.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Buddy_createPlayer proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				SSReport.create_name(userName);
				SSReport.SetUserData_nameTime();
				Singleton<PlayerManager>.Get().Master.Name = userName;
				Singleton<PlayerManager>.Get().Master.Sex = gender;
				int userID = Singleton<PlayerManager>.Get().Master.UserID;
				Singleton<SignalManager>.Get().Find<Signal_Login__createPlayer>()?.Invoke(userID, userName);
				SDKBridge.SDKRoleData data = new SDKBridge.SDKRoleData
				{
					gameRoleID = Singleton<PlayerManager>.Get().Master.UserID.ToString(),
					gameRoleName = Singleton<PlayerManager>.Get().Master.Name,
					roleCreateTime = (Singleton<PlayerManager>.Get().Master.CreateTime / 1000).ToString()
				};
				if (MonoSingleton<ChannelSDKBridge>.Valid())
				{
					MonoSingleton<ChannelSDKBridge>.Get().createRole(data);
				}
				if (MonoSingleton<ChannelSDKBridge>.Valid())
				{
					ChannelSDKBridge channelSDKBridge = MonoSingleton<ChannelSDKBridge>.Get();
					Dictionary<string, object> dictionary = new Dictionary<string, object> { 
					{
						"distinctId",
						channelSDKBridge.CUData_GetDistinctId()
					} };
					if (channelSDKBridge._channelData != null)
					{
						dictionary.Add("channelData", channelSDKBridge._channelData);
					}
					else
					{
						dictionary.Add("channelData", new SDKBridge.PlatformData());
					}
					channelSDKBridge.Singular_RegisterUserID(Singleton<PlayerManager>.Get().Master.ReportId, dictionary);
					channelSDKBridge.Singular_SetUserID(Singleton<PlayerManager>.Get().Master.ReportId, dictionary);
				}
				Singleton<SignalManager>.Get().Find<Signal_Register_ConfirmName>()?.Invoke(success: true);
				success?.Invoke();
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Register_ConfirmName>()?.Invoke(success: false);
				fail?.Invoke();
			}
		}, userName, code, gender);
	}
}
