using System.IO;
using AK.Wwise;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

internal class FsmOpenSplashscreenView : IStateNode
{
	private const string m_splashscreenPagePath = "UI/StaticPages/pageSplashscreen.prefab";

	private StateMachine _machine;

	private InstantiateHandle _hdl;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		CloseState();
		RefreshCursor();
		GameConfig gameConfig = ((FsmInfoData)_machine.GetBlackboardValue("FsmInfoData")).GameConfig;
		if (gameConfig != null && gameConfig.devEditor)
		{
			MoveToNext();
		}
		else
		{
			PlaySplashscreen().Forget();
		}
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid PlaySplashscreen()
	{
		GameObject gameObject = GameObject.Find("[UI Root]");
		_hdl = AzurAssets.InstantiateAsync("UI/StaticPages/pageSplashscreen.prefab", gameObject.transform);
		await _hdl.ToUniTask();
		GameObject result = _hdl.Result;
		if (_hdl.Status == EOperationStatus.Succeed)
		{
			LSplashScreenController component = result.GetComponent<LSplashScreenController>();
			component.destroyAfterCompletion = true;
			component.SetLoadHandle(_hdl);
			component.onAllComplete.AddListener(MoveToNext);
			SettingUtility.GetSavingMute(out var mute);
			SettingUtility.GetSavingCvVolume(out var cvVolume);
			SettingUtility.GetSavingBgmVolume(out var value);
			float num = ((!mute) ? value : 0);
			AudioManager.SetRTPCValue("RTPC_System_Volume_VO", (!mute) ? cvVolume : 0, 0uL);
			AudioManager.SetRTPCValue("RTPC_System_Volume_Music", (!mute) ? value : 0, 0uL);
			component.SetViewInfo(0.6f * num / 100f, InfoManager.Region);
			component.RegisterAction(2, 1.5f, () =>
			{
				int voiceId = TitleVoiceUtility.GetVoiceId();
				AudioManager.SetRTPCValue("RTPC_System_Volume_VO", (!mute) ? cvVolume : 0, 0uL);
				AudioManager.Play($"Play_VO_System_{voiceId}_TitleCall");
			});
		}
		else
		{
			_hdl.Release();
			await UniTask.Delay(100);
			CommonUtil.OpenFailedTip(() =>
			{
				_machine.ChangeState<FsmOpenSplashscreenView>();
			}, BuiltInLangStringUtility.Get("open_start_view_fail"));
		}
	}

	private void MoveToNext()
	{
		_machine.ChangeState<FsmOpenVersionUpdateView>();
	}

	private void RefreshCursor()
	{
		string text = "Assets/ResourcesAssets/UI/StaticPages/Textures/tex_common_icon_shubiao_new__ig.png";
		string text2 = Path.Combine(YooAssets.GetYooDefaultCacheRoot(), YooAssetSettings.RawBasePackageName, YooAssetSettings.BundleFilesFolderName, "er7xoolkavfru9mijeg.r");
		if (!File.Exists(text2))
		{
			MJLog.LogError("cursor bundle not found: {0}", text2);
			return;
		}
		AssetBundle assetBundle = AssetBundle.LoadFromFile(text2, 0u, 0uL);
		if (assetBundle == null)
		{
			MJLog.LogError("load cursor bundle failed: {0}", text2);
			return;
		}
		try
		{
			Texture2D texture2D = (Texture2D)assetBundle.LoadAsset(text, typeof(Texture2D));
			if (texture2D == null)
			{
				MJLog.LogError("load cursor texture failed: {0}", text);
			}
			else
			{
				Cursor.SetCursor(texture2D, new Vector2(37f, 21f), CursorMode.Auto);
			}
		}
		finally
		{
			assetBundle.Unload(unloadAllLoadedObjects: false);
		}
	}

	private void CloseState()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer)
		{
			YooAssets.SetPlayWhileDownloadEnabled(enabled: false);
		}
	}
}
