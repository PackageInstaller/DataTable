using System;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Utility;
using MJUnionSDK;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class FsmGameSDKLogin : IStateNode
{
	private StateMachine _machine;

	private VersionUpdateUI _proxy;

	private FsmInfoData _fsmInfoData;

	private VersionUpdateUI _versionUpdateUI;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		MJLog.LogImportant("[FsmGameSDKLogin] OnEnter", ELogModule.Login);
		Run();
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		if (_fsmInfoData.VersionUpdateProxy != null)
		{
			_versionUpdateUI = _fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		}
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async void Run()
	{
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		_proxy = fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		MJLog.LogImportant("[FsmGameSDKLogin] 开始SDK登录", ELogModule.Login);
		MJSDKManager.Login((MJSDKData param) =>
		{
			if (param.code == 0)
			{
				UpdateCrashUserIdAfterSdkLogin();
			}
			MJSDKManager.GetSDKBaseInfo(null);
			MJLog.LogImportant("[FsmGameSDKLogin] SDK登录回调, code:{0}", param.code, ELogModule.Login);
			if (param.code == 0)
			{
				_proxy?.OnSdkLoginOk();
				ToNext();
			}
			else
			{
				MJLog.LogImportant("[FsmGameSDKLogin] SDK登录失败, 等待用户重试", ELogModule.Login);
				_proxy?.SetLoginOkCallback(() =>
				{
					ToNext();
				});
				_proxy?.OnSdkLoginNotOk();
			}
		});
	}

	private static void UpdateCrashUserIdAfterSdkLogin()
	{
		MJSDKUserInfo userInfo = MJSDKManager.userInfo;
		if (userInfo != null && !string.IsNullOrEmpty(userInfo.openId))
		{
			string userId = (SettingUtility.GetLastUid(out var uid) ? ("lastUid_" + uid + "_" + userInfo.openId) : userInfo.openId);
			Singleton<AzurCrashManager>.Instance.SetUserId(userId);
		}
	}

	private void ToNext()
	{
		MJLog.LogImportant("[FsmGameSDKLogin] ToNext 开始, 准备请求 PatchInfo", ELogModule.Login);
		_versionUpdateUI?.OpenMask();
		Singleton<VersionCheckManager>.GetInstance().RequestGamePatchInfoFromServer((bool success, GameLaunchResponse response) =>
		{
			MJLog.LogImportant("[FsmGameSDKLogin] PatchInfo 回调收到, success:{0}", success, ELogModule.Login);
			VersionCheckHelper.GetPreDownloadData(null);
			_versionUpdateUI?.CloseMask();
			if (!success)
			{
				MJLog.LogImportant("[FsmGameSDKLogin] PatchInfo 请求失败, response:{0}", (response != null) ? response.code.ToString() : "null", ELogModule.Login);
				VersionCheckHelper.ShowErrorCodeBox(response, ToNext);
			}
			else
			{
				EVersionType gamePackageVersionType = VersionCheckHelper.GetGamePackageVersionType();
				MJLog.LogImportant("[FsmGameSDKLogin] versionType:{0} isWhite:{1} isShowAll:{2}", gamePackageVersionType, VersionCheckHelper.IsWhiteUser(), VersionCheckHelper.IsShowAllServerUser(), ELogModule.Login);
				if ((gamePackageVersionType == EVersionType.LineGBTest || gamePackageVersionType == EVersionType.LineTest) && !VersionCheckHelper.IsWhiteUser() && !Application.isEditor)
				{
					MJLog.LogImportant("[FsmGameSDKLogin] 版本不匹配, 非白名单用户", ELogModule.Login);
					VersionCheckHelper.ShowVersionNotMatchBox();
				}
				else if (VersionCheckHelper.IsShowAllServerUser())
				{
					if (!InfoManager.IsReturnAllUser && VersionCheckHelper.CheckPackageIsCloseTips(response))
					{
						MJLog.LogImportant("[FsmGameSDKLogin] 包已关闭, 展示关闭提示", ELogModule.Login);
					}
					else if (!string.Equals(InfoManager.AppVersion, response.data.latestVersion, StringComparison.Ordinal) && !InfoManager.EnableSdk && !Application.isEditor)
					{
						MJLog.LogImportant("[FsmGameSDKLogin] 版本不一致, 展示提示后进入选服 appVer:{0} latestVer:{1}", InfoManager.AppVersion, response.data.latestVersion, ELogModule.Login);
						VersionCheckHelper.ShowLastVersionPackage(InfoManager.AppVersion, response.data.latestVersion, () =>
						{
							_machine.ChangeState<FsmOpenSelectServerView>();
						}, () =>
						{
							_machine.ChangeState<FsmOpenSelectServerView>();
						});
					}
					else
					{
						MJLog.LogImportant("[FsmGameSDKLogin] 进入选服界面 FsmOpenSelectServerView", ELogModule.Login);
						_machine.ChangeState<FsmOpenSelectServerView>();
					}
				}
				else if (VersionCheckHelper.CheckPackageIsCloseTips(response))
				{
					MJLog.LogImportant("[FsmGameSDKLogin] 包已关闭, 展示关闭提示", ELogModule.Login);
				}
				else
				{
					MJLog.LogImportant("[FsmGameSDKLogin] 进入正式流程 FsmRequestVersionClient", ELogModule.Login);
					_machine.ChangeState<FsmRequestVersionClient>();
				}
			}
		});
	}
}
