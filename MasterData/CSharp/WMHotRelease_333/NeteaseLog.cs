using System;
using System.Collections.Generic;
using UnityEngine;

public static class NeteaseLog
{
	private static bool hasSendedLoadMsg;

	private static int loadStartTime;

	public static int LoadStartTime
	{
		set
		{
			hasSendedLoadMsg = false;
			loadStartTime = value;
		}
	}

	public static void SendDownloadMessage(long downloaded_size, int newBundleVer, string newBundleURL, long allDownloadSize, int file_num, float downloaded_speed)
	{
	}

	public static void SendLoginUIMessage()
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"LoginUI");
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			string text = WMJson.Serialize(dictionary);
			Debug.Log("___________________发送登录界面到达日志__________________" + text);
			LoginSendMessageNoHot.logSdkSender(text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendLoginUIMessage error: " + ex.ToString());
		}
	}

	public static void SendIdentificationMessage()
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"Identification");
			dictionary.set_Item("reach_login_time", (object)WMUtilTime.TimeUnix().ToString());
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送账号认证日志__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendIdentificationMessage error: " + ex.ToString());
		}
	}

	public static void SendLoadMessage()
	{
		try
		{
			hasSendedLoadMsg = true;
			int num = int.Parse(WMUtilTime.TimeUnix().ToString());
			int num2 = num - loadStartTime;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"GameSence");
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			dictionary.set_Item("load_time_long", (object)num2);
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送到达游戏界面日志__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendLoadMessage error: " + ex.ToString());
		}
	}

	public static void SendStaticFileMessage(long costTime, string remoteUrl)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"StaticFile");
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			dictionary.set_Item("remoteUrl", (object)remoteUrl);
			dictionary.set_Item("cost_time", (object)costTime);
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送获取到静态表日志【包括下载和解析】__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendLoadMessage error: " + ex.ToString());
		}
	}

	public static void SendCheckLoadMessage(long totalSize, long thisDownSize, long costTime)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"CheckLoad");
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			dictionary.set_Item("totalSize", (object)totalSize);
			dictionary.set_Item("thisDownSize", (object)thisDownSize);
			dictionary.set_Item("cost_time", (object)costTime);
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送获取到静态表日志【包括下载和解析】__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendLoadMessage error: " + ex.ToString());
		}
	}

	public static void SendLoadingABMessage(int totalCount, float speed, float haveDownLoadSize, int downState, string currentFile)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"Loading");
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			dictionary.set_Item("totalCount", (object)totalCount);
			dictionary.set_Item("downedSize", (object)haveDownLoadSize);
			dictionary.set_Item("currentFile", (object)currentFile);
			dictionary.set_Item("speed", (object)speed);
			dictionary.set_Item("downState", (object)downState);
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送下载AB资源日志__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendLoadMessage error: " + ex.ToString());
		}
	}

	public static void SendCompareABMessage(int totalCount, List<string> currentFile)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"CompareAB");
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			dictionary.set_Item("totalCount", (object)totalCount);
			dictionary.set_Item("currentFile", (object)currentFile);
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送下载AB资源日志__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendLoadMessage error: " + ex.ToString());
		}
	}

	public static void SendCreateRoleMessage()
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"CreateRole");
			dictionary.set_Item("uid", (object)LocalPlayer.inst.model.userID);
			dictionary.set_Item("roleName", (object)LocalPlayer.inst.model.nickname);
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送创建角色完成日志__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendCreateRoleMessage error: " + ex.ToString());
		}
	}

	public static void SendPlayerGuideBattleFinishMessage(string mapId, string step)
	{
		if (PlayerGuideCtrl.HasFinished(LocalPlayer.inst.model.guide_stage) || mapId != "10001")
		{
			return;
		}
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"GuideBattleFinish");
			dictionary.set_Item("uid", (object)LocalPlayer.inst.model.userID);
			dictionary.set_Item("roleName", (object)LocalPlayer.inst.model.nickname);
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			dictionary.set_Item("step", (object)step);
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________新手关战斗结束日志__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("SendPlayerGuideBattleMessage error: " + ex.ToString());
		}
	}

	public static void SendTutorialMessage(string id, string name, long beginTime, long finishTime, TutorialStepType stepType, TutorialType tutorialType = TutorialType.OtherMapGuide, bool needSkipAndAuto = false, bool isSkip = false, bool isAuto = false)
	{
	}

	public static void SendPlayerActionLog(LogPlayerActionType type)
	{
	}

	public static void SendPlayerActionLog(string actionName)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("recordAction", (object)actionName);
			dictionary.set_Item("clickTimes", (object)1);
			RpcClient.inst.RpcWithoutBack("main.logic_player_information.record_player_action", dictionary);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendPlayerActionLog error: " + ex.ToString());
		}
	}

	public static string ReturnEngineVer()
	{
		return $"{Startup.versionConfig.staticLibVersion}_{Startup.versionConfig.dllVersion}_{Startup.versionConfig.bundleVer}";
	}

	public static void SendSDKLoginMessage(int sdk_login_status, int error_code)
	{
	}

	public static void SendCreateRoleStart(string create_time)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("project", (object)LoginNeteaseNoHot.ReturnID());
			dictionary.set_Item("type", (object)"OnCreateSence");
			dictionary.set_Item("time", (object)WMUtilTime.TimeUnix().ToString());
			dictionary.set_Item("uid", (object)LocalPlayer.inst.model.userID);
			dictionary.set_Item("roleName", (object)LocalPlayer.inst.model.nickname);
			dictionary.set_Item("time", (object)create_time);
			string text = WMJson.Serialize(dictionary);
			LoginSendMessageNoHot.logSdkSender(text);
			Debug.Log("___________________发送角色开始创建日志__________________" + text);
		}
		catch (Exception ex)
		{
			Debug.LogError("NeteaseLog.SendCreateRoleStart error: " + ex.ToString());
		}
	}

	public static void SendOnClickChapterBattleMessage(ChapterBattleType chapterBattleType, MapData mapData = null, string result = "", string battleRound = "")
	{
	}
}
