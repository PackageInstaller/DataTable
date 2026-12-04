using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.HotUpdate;
using IQIGame.USDK;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SDKModule : Singleton<SDKModule>
{
	private UserInfo continueLoginUserInfo;

	private SDKModule()
	{
	}

	public bool IsSDKMode()
	{
		return ManagerCenter.ProjectSetting.IsSDKMode();
	}

	public void InitSDKCallBack()
	{
		IQIUSDK.Instance.OnLoginSuccess = (UserInfo userInfo) =>
		{
			OnSDKUserLogin(userInfo).Forget();
		};
		IQIUSDK.Instance.OnLoginFailed = (string msg) =>
		{
			LogGame.LogError("SDK OnLoginFailed msg = " + msg);
			NoticeModule.ShowNotice(NoticeConstant.ID_ON_SDK_LOGIN_FAIL, msg);
		};
		IQIUSDK.Instance.OnLoginCancel = () =>
		{
			LogGame.LogWarning("SDK OnLoginCancel");
		};
		IQIUSDK.Instance.OnSwitchSuccess = async (UserInfo userInfo) =>
		{
			await Singleton<GameServerModule>.Instance.Logout();
			OnSDKUserLogin(userInfo).Forget();
		};
		IQIUSDK.Instance.OnSwitchFailed = (string msg) =>
		{
			LogGame.LogError("SDK OnSwitchFailed msg = " + msg);
			NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_ON_SDK_SWITCH_FAIL, msg);
		};
		IQIUSDK.Instance.OnSwitchCancel = () =>
		{
			LogGame.LogWarning("SDK OnSwitchCancel");
		};
		IQIUSDK.Instance.OnLogoutSuccess = async () =>
		{
			await Singleton<GameServerModule>.Instance.Logout();
			Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
		};
		IQIUSDK.Instance.OnLogoutFailed = (string msg) =>
		{
			LogGame.LogError("SDK OnLogoutFailed msg = " + msg);
			NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_ON_SDK_LOGOUT_FAIL, msg);
		};
		IQIUSDK.Instance.OnLogoutCancel = () =>
		{
			LogGame.LogWarning("SDK OnLogoutCancel");
		};
		IQIUSDK.Instance.OnExitSuccess = async () =>
		{
			RoleInfo roleInfo = GetRoleInfo();
			if (roleInfo != null)
			{
				IQIUSDK.Instance.roleExitGame(roleInfo);
			}
			await Singleton<GameServerModule>.Instance.Logout();
			await UniTask.Delay(500);
			Application.Quit();
		};
		IQIUSDK.Instance.OnExitFailed = (string msg) =>
		{
			LogGame.LogError("SDK OnExitFailed msg = " + msg);
			NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_ON_SDK_EXIT_FAIL, msg);
		};
		IQIUSDK.Instance.OnExitCancel = () =>
		{
			LogGame.LogWarning("SDK OnExitCancel");
		};
		IQIUSDK.Instance.OnPaySuccess = (PayResultData data) =>
		{
			LogGame.LogWarning("SDK OnPaySuccess orderId = " + data.cpOrderId);
		};
		IQIUSDK.Instance.OnPayFailed = (PayResultData data) =>
		{
			LogGame.LogError("SDK OnPayFailed msg = " + data.msg);
			NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_ON_SDK_PAY_FAIL, data.msg);
		};
		IQIUSDK.Instance.OnPayCancel = (PayResultData data) =>
		{
			LogGame.LogWarning("SDK OnPayCancel");
		};
	}

	private async UniTaskVoid OnSDKUserLogin(UserInfo userInfo)
	{
		if (Singleton<ProcedureFSM>.Instance.current.GetType() == typeof(ProcedureLogin))
		{
			continueLoginUserInfo = null;
			MsgDispatcher.Broadcast(MsgEventType.SDK_LOGIN_SUCCESS, userInfo);
		}
		else
		{
			continueLoginUserInfo = userInfo;
			await Singleton<GameServerModule>.Instance.Logout();
			Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
		}
	}

	public string GetChannelNo()
	{
		if (IQIUSDK.Instance.getImgId() == 0)
		{
			return IQIUSDK.Instance.getChannelId().ToString();
		}
		return IQIUSDK.Instance.getChannelId() + "_" + IQIUSDK.Instance.getImgId();
	}

	public void StartLogin()
	{
		if (continueLoginUserInfo == null)
		{
			IQIUSDK.Instance.login();
		}
		else
		{
			OnSDKUserLogin(continueLoginUserInfo).Forget();
		}
	}

	public void Track(Dictionary<string, object> eventData)
	{
		if (IsSDKMode())
		{
			string fileName = ManagerCenter.ProjectSetting.BuildInfo.FileName;
			string value = ((PatchLogicUtility.CurrResVersion == null) ? "0" : PatchLogicUtility.CurrResVersion.Revision.ToString());
			string value2 = DateTimeUtil.CurrentTimeSeconds().ToString() ?? "";
			string value3 = ((GameDataCenter.PlayerData == null) ? "0" : (GameDataCenter.PlayerData.guid.ToString() ?? ""));
			string value4 = ((GameDataCenter.PlayerData == null) ? "0" : (GameDataCenter.PlayerData.pid.ToString() ?? ""));
			string value5 = ((GameDataCenter.PlayerData == null) ? "0" : (GameDataCenter.PlayerData.areaId ?? ""));
			string value6 = ((GameDataCenter.PlayerData == null) ? "0" : (GameDataCenter.PlayerData.uid ?? ""));
			eventData.Add("appkey", fileName);
			eventData.Add("client_version", value);
			eventData.Add("buess_time", value2);
			eventData.Add("role_id", value3);
			eventData.Add("role_key", value4);
			eventData.Add("server_id", value5);
			eventData.Add("user_id", value6);
			IQIUSDK.Instance.track(eventData);
		}
	}

	public RoleInfo GetRoleInfo()
	{
		if (GameDataCenter.PlayerData == null)
		{
			return null;
		}
		RoleInfo roleInfo = CreateDefaultRole();
		roleInfo.roleId = GameDataCenter.PlayerData.pid.ToString() ?? "";
		roleInfo.roleName = GameDataCenter.PlayerData.playerName;
		roleInfo.roleLevel = GameDataCenter.PlayerData.level.ToString() ?? "";
		roleInfo.roleCreateTime = GameDataCenter.PlayerData.createTime;
		roleInfo.timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		return roleInfo;
	}

	public RoleInfo GetNewRoleInfo(RoleInfoPOD roleInfoPOD)
	{
		RoleInfo roleInfo = CreateDefaultRole();
		roleInfo.roleId = roleInfoPOD.pid.ToString() ?? "";
		roleInfo.roleName = roleInfoPOD.playerName;
		roleInfo.roleLevel = roleInfoPOD.level.ToString();
		roleInfo.roleCreateTime = roleInfoPOD.createTime;
		roleInfo.timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		return roleInfo;
	}

	public RoleInfo CreateDefaultRole()
	{
		return new RoleInfo
		{
			roleId = "",
			roleName = "",
			serverId = GameDataCenter.CurrGameServerInfo.areaId,
			serverName = GameDataCenter.CurrGameServerInfo.areaName,
			roleLevel = "0",
			vipLevel = "0",
			rolePower = "0",
			roleBalance = "0",
			roleCreateTime = 0L,
			timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds()
		};
	}
}
