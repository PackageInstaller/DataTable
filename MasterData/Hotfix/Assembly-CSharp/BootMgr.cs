using System;
using System.Collections;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using Framework.State;
using GameLogic;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameStates;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;

public class BootMgr : MonoBehaviour
{
	private Coroutine _startBoot;

	private bool _dlcFinished;

	private void Awake()
	{
		StartBoot();
	}

	private void OnDestroy()
	{
	}

	private void CheckVersion(Action<Proto_CheckVersion> action)
	{
		string url = Proto_CheckVersion.GetUrl(Application.version);
		Singleton<GameOnlineManager>.Get().DirRequest(url, (Proto_CheckVersion proto, string errorOrText) =>
		{
			action((proto.RESULT == 0) ? null : proto);
		});
	}

	private void StartBoot()
	{
		if (_startBoot != null)
		{
			GameMain.StopTask(_startBoot);
		}
		_startBoot = GameMain.RunTask(Task_StartBoot());
	}

	private IEnumerator Task_StartBoot()
	{
		Singleton<GameOnlineManager>.Get().Reset();
		Proto_CheckVersion checkVersionProto = null;
		checkVersionProto = new Proto_CheckVersion();
		checkVersionProto.status = "ok";
		checkVersionProto.res_version = Singleton<AssetsManager>.Get().GetBundleVersion();
		yield return new WaitUntil(() => checkVersionProto != null);
		if (checkVersionProto.status != "ok")
		{
			CommonUI.ShowCommonTips(Localization.Get("Code_System_Tips__Content01"), Localization.Get("Code_System_Tips__Title"), () =>
			{
				ChannelSDKBridge.OpenURL(new UnityWebRequest("").url);
				GLMisc.QuitGame();
			}, () =>
			{
				GLMisc.QuitGame();
			});
			yield return new WaitUntil(() => false);
		}
		_dlcFinished = false;
		bool checkDownloadFlag = false;
		string text = string.Empty;
		if (!string.IsNullOrEmpty(checkVersionProto.res_addr))
		{
			text = MonoSingleton<VGMain>.Get().CdnDomain + "/" + checkVersionProto.res_addr;
		}
		if (checkVersionProto.status == "ok" && !string.IsNullOrEmpty(text) && Singleton<AssetsManager>.Get().CheckDLCRemoteBundleInfo(checkVersionProto.res_version) == CheckBundleResult.NeedDownload)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Download });
			yield return GameMain.RunTask(Singleton<AssetsManager>.Get().DownloadRemoteBundleInfo(text, (ResBundleInfo remoteBundle) =>
			{
				if (remoteBundle == null)
				{
					Singleton<SignalManager>.Get().Find<Signal_FlashScreen_NeedDownload>()?.Invoke(need: true, fix: true, 0f, () =>
					{
						MonoSingleton<VGMain>.Get().Restart();
					}, () =>
					{
						GLMisc.QuitGame();
					});
				}
				else
				{
					MonoSingleton<WwiseAudioMgr>.Get().ResetAllLanguageState(remoteBundle);
					long downloadBundleLength = Singleton<AssetsManager>.Get().GetDownloadBundleLength(remoteBundle);
					if (downloadBundleLength > 0)
					{
						Singleton<SignalManager>.Get().Find<Signal_FlashScreen_NeedDownload>()?.Invoke(need: true, fix: true, downloadBundleLength, () =>
						{
							checkDownloadFlag = true;
							GameMain.RunTask(Singleton<AssetsManager>.Get().DownloadBundle(remoteBundle, (CheckBundleResult downloaded) =>
							{
								switch (downloaded)
								{
								case CheckBundleResult.StartDownload:
									Singleton<SignalManager>.Get().Find<Signal_AssetBundleDownloadStart>()?.Invoke();
									break;
								case CheckBundleResult.Downloaded:
									Singleton<SignalManager>.Get().Find<Signal_AssetBundleDownloadComplete>()?.Invoke();
									Singleton<DataHub>.Get().ReloadAll();
									MonoSingleton<VGMain>.Get().RefreshAssets();
									MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Download });
									_dlcFinished = true;
									break;
								}
							}));
						}, () =>
						{
							MonoSingleton<VGMain>.Get().Restart();
						});
					}
					else
					{
						MonoSingleton<WwiseAudioMgr>.Get().CallBack_DownloadComplete();
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Download });
						Singleton<SignalManager>.Get().Find<Signal_FlashScreen_NeedDownload>()?.Invoke(need: false, fix: true, 0f, null, null);
						checkDownloadFlag = true;
						_dlcFinished = true;
					}
				}
			}));
		}
		else
		{
			checkDownloadFlag = true;
			_dlcFinished = true;
		}
		yield return new WaitUntil(() => checkDownloadFlag);
		yield return new WaitUntil(() => _dlcFinished);
		yield return new WaitUntil(() => MonoSingleton<VGMain>.Get().BootMode != VGMain.Mode.Dev_ActorPreview);
		MonoSingleton<VGMain>.Get().CheckVersionProto = checkVersionProto;
		Singleton<StateManager>.Get().ChangeState<BaseState>();
	}

	private void Callback_AssetBundleDownload(string bundlename, long processed, long total)
	{
	}

	private void Callback_StartVideo(VideoPlayer source)
	{
	}

	private void Callback_LoopVideo(VideoPlayer source)
	{
		_ = _dlcFinished;
	}

	private void Callback_ErrorReceived(VideoPlayer source, string message)
	{
	}
}
