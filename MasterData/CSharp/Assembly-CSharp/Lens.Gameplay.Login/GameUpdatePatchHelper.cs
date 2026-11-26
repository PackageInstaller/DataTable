using System;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.Utility;
using Lens.Tools.RuntimeDebug;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Login;

public class GameUpdatePatchHelper
{
	public void RegisterGMDebugInputs()
	{
		RuntimeDebugActionHelper.RegisterInput("更新GM入口", "尝试进行强制更新", (string version) =>
		{
			GMForceUpdate(version);
		});
		RuntimeDebugActionHelper.RegisterInput("更新GM入口", "尝试进行序章更新", (string version) =>
		{
			GMPrologueUpdate(version);
		});
		RuntimeDebugActionHelper.RegisterInput("更新GM入口", "尝试进行手选序章更新", (string version) =>
		{
			GMManualPrologueUpdate(version);
		});
		RuntimeDebugActionHelper.RegisterButton("更新GM入口", "开启完整资源下载", () =>
		{
			GMStartIntegrityDownload();
		});
		RuntimeDebugActionHelper.RegisterButton("更新GM入口", "打开分包下载界面", () =>
		{
			GMOpenPackageDownload();
		});
		RuntimeDebugActionHelper.RegisterButton("更新GM入口", "直接重启应用", () =>
		{
			GMQuitAndRestartApp();
		});
		RuntimeDebugActionHelper.RegisterButton("更新GM入口", "提示后重启应用", () =>
		{
			GMPromptAndRestart();
		});
		RuntimeDebugActionHelper.RegisterButton("更新GM入口", "游戏流程内任务完成下载测试", () =>
		{
			GMStartToGameDownload();
		});
		RuntimeDebugActionHelper.RegisterButton("更新GM入口", "安卓重启模块，热更处理", () =>
		{
			AndroidStart();
		});
	}

	private void GMForceUpdate(string version)
	{
		if (string.IsNullOrEmpty(version))
		{
			MJLog.LogError("[GM] GMForceUpdate: 资源版本号不能为空");
			return;
		}
		InfoManager.SetAssetVersion(version);
		InfoManager.SetSelectVersion(new GameLaunchVersion
		{
			version = version,
			jobTag = ""
		});
		GameUpdatePatchManager.Instance.StartDownloadFSM();
	}

	private void GMPrologueUpdate(string version)
	{
		if (string.IsNullOrEmpty(version))
		{
			MJLog.LogError("[GM] GMPrologueUpdate: 资源版本号不能为空");
			return;
		}
		InfoManager.SetAssetVersion(version);
		InfoManager.SetSelectVersion(new GameLaunchVersion
		{
			version = version,
			jobTag = ""
		});
		GameUpdatePatchManager.Instance.StartPrologueDownloadFSM();
	}

	private void GMManualPrologueUpdate(string version)
	{
		if (string.IsNullOrEmpty(version))
		{
			MJLog.LogError("[GM] GMManualPrologueUpdate: 资源版本号不能为空");
			return;
		}
		InfoManager.SetAssetVersion(version);
		InfoManager.SetSelectVersion(new GameLaunchVersion
		{
			version = version,
			jobTag = ""
		});
		GameUpdatePatchManager.Instance.StartManualPrologueDownloadFSM();
	}

	private void GMStartIntegrityDownload()
	{
		GameUpdatePatchManager.Instance.StartIntegrityDownloadFSM();
	}

	private void GMOpenPackageDownload()
	{
		GameUpdatePatchManager.Instance.OnOpenPackageDownload();
	}

	private void GMQuitAndRestartApp()
	{
		ResCheckHelper.QuitAndRestartApp();
	}

	private void GMPromptAndRestart()
	{
		CommonUtil.OpenSimpleTip(ResCheckHelper.QuitAndRestartApp, BuiltInLangStringUtility.Get("update_complete_restart"));
	}

	private async void GMStartToGameDownload()
	{
		MouseControlToken oMouseRequest = null;
		object oMouseOwner = new object();
		try
		{
			if (await Singleton<ResCheckManager>.GetInstance().GetAllDownloadBytes() <= 0)
			{
				return;
			}
			CSUint32 data = ProtoFactory.Get<CSUint32>();
			NetManager.SendMessage(CSProtoIDType.CSProtoSetNewerFlag, data, null, isMask: false);
			UIManager.ShowOrHide("pageMainCity", showOrHide: false);
			InputManager.ForbidPlayerActions(forbid: true);
			oMouseRequest = InputManager.SetCameraFollowMouse(isFollow: false, MouseControlSource.Gameplay, oMouseOwner);
			EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.SetPlayerMouseLock(isLock: false);
			CallBackHelper.RegisterOnce(CallBackHelper.Stage.DownLoadPackageComplete, () =>
			{
				try
				{
					EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.SetPlayerMouseLock(isLock: true);
					InputManager.ForbidPlayerActions(forbid: false);
					InputManager.SetCameraFollowMouse(isFollow: true, MouseControlSource.Gameplay, oMouseOwner);
					InputManager.ForbidInput(fobid: false);
					GameUpdatePatchManager.Instance.NeedFobidInput = false;
					GameUpdatePatchManager.Instance.OnResetPackageDownload();
					LoginMovieHelper.StopLoginMovie();
					UIManager.ShowOrHide("pageMainCity", showOrHide: true);
				}
				finally
				{
					InputManager.ReleaseMouseControl(oMouseRequest);
				}
			});
			GameUpdatePatchManager.Instance.NeedFobidInput = true;
			GameUpdatePatchManager.Instance.OnOpenPackageDownload(hideBtnClose: true, restartPrologue: true, needPlayMovie: true);
		}
		catch (Exception exception)
		{
			InputManager.ReleaseMouseControl(oMouseRequest);
			Debug.LogException(exception);
		}
	}

	private static void AndroidStart()
	{
		try
		{
			PlayerPrefsUtility.Flush();
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				using AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getApplicationContext", Array.Empty<object>());
				string text = androidJavaObject2.Call<string>("getPackageName", Array.Empty<object>());
				using AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>());
				using AndroidJavaObject androidJavaObject4 = androidJavaObject3.Call<AndroidJavaObject>("getLaunchIntentForPackage", new object[1] { text });
				if (androidJavaObject4 == null)
				{
					MJLog.LogError("Android重启失败：getLaunchIntentForPackage 返回 null, packageName={0}", text, ELogModule.Login);
					KillProcessAndQuit();
					return;
				}
				int num = 268435456;
				int num2 = 32768;
				androidJavaObject4.Call<AndroidJavaObject>("addFlags", new object[1] { num | num2 });
				androidJavaObject.Call("startActivity", androidJavaObject4);
			}
			KillProcessAndQuit();
		}
		catch (Exception ex)
		{
			MJLog.LogError("Android重启失败：{0}", ex.Message, ELogModule.Login);
			KillProcessAndQuit();
		}
	}

	private static void KillProcessAndQuit()
	{
		try
		{
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.lang.System");
			androidJavaClass.CallStatic("exit", 0);
		}
		catch (Exception)
		{
			try
			{
				using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.os.Process");
				int num = androidJavaClass2.CallStatic<int>("myPid", Array.Empty<object>());
				androidJavaClass2.CallStatic("killProcess", num);
			}
			catch (Exception ex2)
			{
				MJLog.LogError("Android KillProcess 失败：{0}，回退到 Application.Quit()", ex2.Message, ELogModule.Login);
			}
		}
		Application.Quit();
	}
}
