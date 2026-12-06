using System.Collections.Generic;
using UnityEngine;

public class NetworkStatusManager
{
	private static NetworkStatusManager _inst;

	private static WMTimer countdownTimer;

	private static int seconds;

	private static int disconnectedShowTimes;

	private static WMTimer timerMaintanceCheck;

	public static NetworkStatusManager inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new NetworkStatusManager();
			}
			return _inst;
		}
	}

	public static bool IsWeakNetwork => AlertManager.WaitMsLoadingIsShowing();

	public void InitUI()
	{
		InitNetUI();
		InitHttpNetUI();
		InitWMHttpNetUI();
	}

	private void InitNetUI()
	{
		RpcClient.inst.SetupWaitUI((string info) => (HotApp.inst.IsEditor && BattleEditScene.inst != null) ? string.Empty : StartCheck(), (string uuid) =>
		{
			StopCheck(uuid);
		}, () =>
		{
			AlertManager.ForceHideWaitMsLoading();
		}, () =>
		{
			AlertManager.TryShowWaitMsLoading();
		});
	}

	private void InitHttpNetUI()
	{
		RpcHttpClient.inst.SetupRpcHttpWaitUI((string info) => AlertManager.WaitMsLoadingIsShowing() ? string.Empty : AlertManager.ShowLoading(), (string uuid) =>
		{
			AlertManager.HideLoading(uuid);
		});
	}

	private void InitWMHttpNetUI()
	{
		WMHttpClient.GetInstance().SetupRpcHttpWaitUI((string info) => AlertManager.ShowLoading(), (string uuid) =>
		{
			AlertManager.HideLoading(uuid);
		});
	}

	public string StartCheck()
	{
		return StartReconnectCheck();
	}

	private string StartReconnectCheck()
	{
		string empty = string.Empty;
		empty = AlertManager.ShowWaitMsLoading();
		if (countdownTimer == null)
		{
			countdownTimer = WMTimer.Loop(1f, null, Countdown, useRealTime: true);
		}
		return empty;
	}

	private static void StopReconnectCheck(string uuid)
	{
		if (AlertManager.TryHideWaitMsLoading(uuid))
		{
			ResetCountDownTimer();
		}
	}

	private void Countdown(IParam iParam)
	{
		seconds++;
		if (seconds >= 30)
		{
			AlertManager.ForceHideWaitMsLoading();
			AlertManager.ShowModalWithOnlyOk(WMClientLanguage.GetString("Key531"), () =>
			{
				HotApp.inst.GotoLoginView();
			}, WMClientLanguage.GetString("Key669"));
		}
	}

	private static void ResetCountDownTimer()
	{
		if (countdownTimer != null)
		{
			WMTimer.Cancel(countdownTimer);
			countdownTimer = null;
			seconds = 0;
		}
	}

	private void ShowDeviceDisconnectedTips()
	{
		RpcClient.inst.PauseReconnect();
		if (disconnectedShowTimes >= 3)
		{
			HotApp.inst.GotoLoginView();
			return;
		}
		disconnectedShowTimes++;
		AlertManager.ShowDelayBoxModal(WMClientLanguage.GetString("Key531"), 3, () =>
		{
			RpcClient.inst.ContinueReconnect();
		}, () =>
		{
			HotApp.inst.GotoLoginView();
		}, WMClientLanguage.GetString("Key668"), WMClientLanguage.GetString("Key669"));
	}

	public static void StopCheck(string uuid)
	{
		StopReconnectCheck(uuid);
	}

	public void Reset()
	{
		StopMaintanceCheck();
		ResetCountDownTimer();
		AlertManager.DestoryWaitMsLoading();
		disconnectedShowTimes = 0;
	}

	private void RepeatMaintanceCheck()
	{
		if (timerMaintanceCheck == null)
		{
			timerMaintanceCheck = WMTimer.Loop(10f, null, MaintanceCheck, useRealTime: true);
		}
	}

	private static void StopMaintanceCheck()
	{
		if (timerMaintanceCheck != null)
		{
			WMTimer.Cancel(timerMaintanceCheck);
			timerMaintanceCheck = null;
		}
	}

	private static void MaintanceCheck(IParam iParam)
	{
		if (Startup.EnableNewVerCfgModel())
		{
			MaintanceCheckNew();
		}
		else
		{
			MaintanceCheckOld();
		}
	}

	private static void MaintanceCheckNew()
	{
		WMHttpClient.GetInstance().wwwPost(Startup.buildConfig.versionAddresses[0], null, (string rstText, int rstSize) =>
		{
			Dictionary<string, object> dictionary = WMJson.Deserialize(rstText) as Dictionary<string, object>;
			if (!NeteaseValideInfo.inst.isWhiteAccount && dictionary.ContainsKey("state") && dictionary.get_Item("state").ToString().Equals("FIXING"))
			{
				HotApp.inst.GotoLoginView();
				ShowFixingNotes(dictionary);
			}
			disconnectedShowTimes = 0;
		}, (string errmsg) =>
		{
			Debug.LogWarning("断线时请求版本信息失败，错误信息：" + errmsg);
			if (WMSceneManager.inst.CurSceneData.cmd != Scenes.LoginScene)
			{
				StopMaintanceCheck();
				ResetCountDownTimer();
			}
		});
	}

	private static void MaintanceCheckOld()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("version", (object)Startup.buildConfig.version);
		dictionary.set_Item("product", (object)Startup.buildConfig.productId);
		dictionary.set_Item("address", (object)Startup.buildConfig.versionAddresses[0]);
		string text = ((!Startup.buildConfig.version.Split('.')[1].Equals("10")) ? ("http://" + Startup.buildConfig.versionAddresses[0]) : ("https://" + Startup.buildConfig.versionAddresses[0]));
		WMHttpClient.GetInstance().wwwPostForm(text + "/rpc/logon.logic_version_ctrl.on_versionCtrl", dictionary, (string rstText, int rstSize) =>
		{
			Dictionary<string, object> dictionary2 = WMJson.Deserialize(rstText) as Dictionary<string, object>;
			string text2 = dictionary2.get_Item("errmsg").ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				Debug.LogError("断线时请求版本信息返回错误，错误信息：" + text2);
			}
			else if (dictionary2.ContainsKey("state") && dictionary2.get_Item("state").ToString().Equals("FIXING"))
			{
				HotApp.inst.GotoLoginView();
				ShowFixingNotes(dictionary2);
			}
		}, (string errmsg) =>
		{
			Debug.LogError("断线时请求版本信息失败，错误信息：" + errmsg);
		});
	}

	private static void ShowFixingNotes(Dictionary<string, object> dicRst)
	{
		string msg = ((!dicRst.ContainsKey("fixingNotes") || string.IsNullOrEmpty(dicRst.get_Item("fixingNotes").ToString())) ? WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.serverMaintenance) : dicRst.get_Item("fixingNotes").ToString());
		AlertManager.Show(msg);
	}
}
