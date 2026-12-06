using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ScenarioManager : IDisposable
{
	public static readonly string POST_EFFECT_GAUSSIAN_BLUR = "PPAfterRenderingTransparentsGaussianBlur";

	public static readonly string POST_EFFECT_DISTORTION1 = "PPAfterRenderingTransparentsGrab";

	public static readonly string POST_EFFECT_DISTORTION2 = "ROAfterRenderingTransparentsAfterGrab";

	private static readonly string _PREFIX_LEVEL_SCENARIO = "Level";

	private static readonly string _PREFIX_END_SCENARIO = "_end";

	private string _nowPlayingScenarioName = string.Empty;

	public string _nowPlayingScenarioEndInfo = string.Empty;

	private VecStr2 _bgmWhileStart = VecStr2.zero;

	private List<Light> _disabledSceneLight = new List<Light>();

	private Dictionary<string, CommonEffect> _dictScenarioEffect = new Dictionary<string, CommonEffect>();

	private GameObject _naniEngineNode;

	private RenderTexture _screenShot;

	private float _scenarioBeginTime;

	public static bool TempSkipEnd = false;

	public string NowPlayingScenarioName => _nowPlayingScenarioName;

	public Dictionary<string, CommonEffect> DictScenarioEffect => _dictScenarioEffect;

	public Transform RootTrans => Engine.RootObject.transform;

	public RenderTexture ScreenShot => _screenShot;

	private ScenarioManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__end>(sig_scenarioEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__setEndInfo>(sig_setEndInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__fakeEnd>(sig_Scenario__fakeEnd);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__end>(sig_scenarioEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__setEndInfo>(sig_setEndInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__fakeEnd>(sig_Scenario__fakeEnd);
	}

	public async void Init(string in_language = "")
	{
		if (!Engine.Initialized)
		{
			await RuntimeInitializer.InitializeAsync();
			RuntimeBehaviour runtimeBehaviour = Engine.Behaviour as RuntimeBehaviour;
			if (runtimeBehaviour != null)
			{
				_naniEngineNode = runtimeBehaviour.gameObject;
			}
			IInputManager service = Engine.GetService<IInputManager>();
			if (service != null)
			{
				service.ProcessInput = false;
			}
			ICameraManager service2 = Engine.GetService<ICameraManager>();
			if (service2 != null && service2.Camera != null)
			{
				service2.Camera.gameObject.SafeAddComponent<NaniCamera>().UivVolume = service2.Camera.gameObject.SafeAddComponent<Volume>();
				NaniCameraMgr naniCameraMgr = service2.Camera.gameObject.SafeAddComponent<NaniCameraMgr>();
				if (naniCameraMgr.transform.childCount > 0)
				{
					naniCameraMgr.uiObj_click = naniCameraMgr.transform.GetChild(0).gameObject;
				}
				service2.Camera.SetRenderFeatureActive(POST_EFFECT_GAUSSIAN_BLUR, active: false);
				service2.Camera.SetRenderFeatureActive(POST_EFFECT_DISTORTION1, active: false);
				service2.Camera.SetRenderFeatureActive(POST_EFFECT_DISTORTION2, active: false);
				if (service2.UICamera != null)
				{
					service2.UICamera.gameObject.SafeAddComponent<NaniCamera>().UivVolume = service2.UICamera.gameObject.SafeAddComponent<Volume>();
					List<Camera> cameraStack = service2.Camera.GetUniversalAdditionalCameraData().cameraStack;
					if (!cameraStack.Contains(service2.UICamera))
					{
						cameraStack.Add(service2.UICamera);
					}
				}
			}
			if (!in_language.IsNullOrEmpty())
			{
				await Engine.GetService<ILocalizationManager>().SelectLocaleAsync(in_language);
			}
			else
			{
				GameLogic.GameModules.PlayerModule.LocalizationManager localizationManager = Singleton<GameLogic.GameModules.PlayerModule.LocalizationManager>.Get();
				if (localizationManager != null)
				{
					await Engine.GetService<ILocalizationManager>().SelectLocaleAsync(localizationManager.Language);
				}
			}
			if (_naniEngineNode != null)
			{
				_naniEngineNode.SetActive(value: false);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Scenario__initOver>()?.Invoke();
	}

	public async void PlayScenario(string in_naniScriptName)
	{
		if (string.IsNullOrEmpty(in_naniScriptName) || !string.IsNullOrEmpty(_nowPlayingScenarioName))
		{
			return;
		}
		_nowPlayingScenarioName = in_naniScriptName;
		if (!Engine.Initialized)
		{
			Debug.LogError("nani engine not initialized");
			_nowPlayingScenarioName = "";
			return;
		}
		if (_naniEngineNode != null)
		{
			_naniEngineNode.SetActive(value: true);
		}
		clearScenarioParam();
		ICameraManager service = Engine.GetService<ICameraManager>();
		if (service != null && service.Camera != null)
		{
			service.Camera.SetRenderFeatureActive(POST_EFFECT_GAUSSIAN_BLUR, active: false);
			service.Camera.SetRenderFeatureActive(POST_EFFECT_DISTORTION1, active: false);
			service.Camera.SetRenderFeatureActive(POST_EFFECT_DISTORTION2, active: false);
		}
		SSReport.ssReportNani.Reset();
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			SSReport.ssReportNani.dungeonId = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.ID;
		}
		SSReport.ssReportNani.name = in_naniScriptName;
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
		{
			if (MonoSingleton<GameMain>.Get().MainCamera.targetTexture == null)
			{
				MonoSingleton<GameMain>.Get().MainCamera.Render();
			}
			if (MonoSingleton<GameMain>.Get().MainCamera.targetTexture != null)
			{
				_screenShot = new RenderTexture(MonoSingleton<GameMain>.Get().MainCamera.targetTexture);
				Graphics.CopyTexture(MonoSingleton<GameMain>.Get().MainCamera.targetTexture, _screenShot);
				new BlurFilter(2, downsample: true).BlurTexture(_screenShot, 1f);
			}
		}
		if (MonoSingleton<GameMain>.Valid())
		{
			Transform transform = MonoSingleton<GameMain>.Get().MainCamera.transform;
			if (transform != null)
			{
				GLMisc.SetActive(transform, in_enable: false);
			}
		}
		Singleton<OverlayCameraManager>.Get().SwitchCamera(CameraMode.Nani);
		IInputManager service2 = Engine.GetService<IInputManager>();
		if (service2 != null)
		{
			service2.ProcessInput = true;
		}
		_bgmWhileStart = VecStr2.zero;
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().SetState("GameRate", "Normal");
			_bgmWhileStart = MonoSingleton<WwiseAudioMgr>.Get().GetNowPlayingBgm();
		}
		if (MonoSingleton<WorldSceneMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopBGM();
		}
		string playerName = GLMisc.GetPlayerName();
		playerName = GLMisc.GetVeryLegalString(playerName);
		IScriptPlayer scriptPlayer = Engine.GetService<IScriptPlayer>();
		if (scriptPlayer != null)
		{
			string text = $"@set P_name=\"{playerName}\"";
			string text2 = "\n@back 全黑 appearance:especial_bg/全黑\n@back 透明 id:CG appearance:CGespecial/透明";
			text += text2;
			await new ScriptPlaylist(Script.FromScriptText("tmp", text)).ExecuteAsync();
			await scriptPlayer.PreloadAndPlayAsync(in_naniScriptName);
			ICustomVariableManager service3 = Engine.GetService<ICustomVariableManager>();
			if (service3 != null)
			{
				string value = ((GLMisc.GetPlayerSex() == 1) ? "_男" : "_女");
				service3.SetVariableValue("PlayerSex", value);
			}
		}
		_nowPlayingScenarioName = in_naniScriptName;
		_nowPlayingScenarioEndInfo = string.Empty;
		_disabledSceneLight.Clear();
		if (MonoSingleton<WorldSceneMgr>.Valid() && MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveLight != null)
		{
			Light[] currentWorldActiveLight = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveLight;
			for (int i = 0; i < currentWorldActiveLight.Length; i++)
			{
				if (GLMisc.GetActive(currentWorldActiveLight[i].gameObject))
				{
					_disabledSceneLight.Add(currentWorldActiveLight[i]);
					GLMisc.SetActive(currentWorldActiveLight[i].gameObject, in_enable: false);
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Scenario__playStart>()?.Invoke(_nowPlayingScenarioName);
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().BtPause(in_pause: true);
		}
		if (int.TryParse(in_naniScriptName.Replace(_PREFIX_LEVEL_SCENARIO, "").Replace(_PREFIX_END_SCENARIO, ""), out var result))
		{
			Singleton<SignalManager>.Get().Find<Signal_Play__RefreshDialogueBook>()?.Invoke(result);
		}
		Singleton<SignalManager>.Get().Find<Signal_Volume_NaniUI_SetOldMovie>()?.Invoke(isOpen: false);
		TempSkipEnd = false;
		_scenarioBeginTime = Time.realtimeSinceStartup;
	}

	private async void sig_scenarioEnd()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().BtPause(in_pause: false);
		}
		IScriptPlayer service = Engine.GetService<IScriptPlayer>();
		if (service != null)
		{
			SSReport.ssReportNani.auto = service.AutoPlayActive;
			_ = service.PlaybackSpot;
			SSReport.ssReportNani.lineRead = service.PlaybackSpot.LineIndex;
			if (service.PlayedScript != null && service.PlayedScript.Lines != null)
			{
				SSReport.ssReportNani.lineTotal = service.PlayedScript.Lines.Count;
			}
			if (Mathf.Abs(SSReport.ssReportNani.lineTotal - SSReport.ssReportNani.lineRead) < 5)
			{
				SSReport.ssReportNani.lineRead = SSReport.ssReportNani.lineTotal;
			}
		}
		SSReport.NaniPlay();
		await endscenario();
	}

	private void sig_Scenario__fakeEnd()
	{
		if (!_nowPlayingScenarioName.IsNullOrEmpty())
		{
			Singleton<SignalManager>.Get().Find<Signal_Scenario__playEnd>()?.Invoke(_nowPlayingScenarioName);
			_nowPlayingScenarioName = string.Empty;
		}
	}

	private void sig_setEndInfo(string in_info)
	{
		_nowPlayingScenarioEndInfo = in_info;
	}

	private async UniTask endscenario()
	{
		if (_screenShot != null)
		{
			_screenShot.Release();
			_screenShot = null;
		}
		IInputManager service = Engine.GetService<IInputManager>();
		if (service != null)
		{
			service.ProcessInput = false;
		}
		Engine.GetService<IScriptPlayer>()?.Stop();
		IStateManager service2 = Engine.GetService<IStateManager>();
		if (service2 != null)
		{
			await service2.ResetStateAsync();
		}
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
		{
			Transform transform = MonoSingleton<GameMain>.Get().MainCamera.transform;
			if (transform != null)
			{
				GLMisc.SetActive(transform, in_enable: true);
			}
		}
		Singleton<OverlayCameraManager>.Get().SwitchCamera(CameraMode.Common);
		if (!_nowPlayingScenarioName.IsNullOrEmpty())
		{
			string nowPlayingScenarioName = _nowPlayingScenarioName;
			_nowPlayingScenarioName = string.Empty;
			Singleton<SignalManager>.Get().Find<Signal_Scenario__playEnd>()?.Invoke(nowPlayingScenarioName);
		}
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopBGM();
			if (!_bgmWhileStart.x.IsNullOrEmpty() && !_bgmWhileStart.y.IsNullOrEmpty())
			{
				MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(_bgmWhileStart.x, _bgmWhileStart.y);
			}
			else if (MonoSingleton<WorldSceneMgr>.Valid())
			{
				int currentWorldID = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldID;
				GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(currentWorldID);
				if (data != null)
				{
					MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(data.bgm);
				}
			}
		}
		for (int i = 0; i < _disabledSceneLight.Count; i++)
		{
			GLMisc.SetActive(_disabledSceneLight.get_Item(i).gameObject, in_enable: true);
		}
		_disabledSceneLight.Clear();
		cuLight.Execute(cuLight.DEFAULT_LIGHT);
		cuVolume.Execute(cuVolume.DEFAULT_VOLUME);
		foreach (KeyValuePair<string, CommonEffect> item in _dictScenarioEffect)
		{
			if (item.Value != null)
			{
				item.Value.Term();
			}
		}
		_dictScenarioEffect.Clear();
		if (MonoSingleton<VGMain>.Valid())
		{
			MonoSingleton<VGMain>.Get().Purge(unloadUnusedResources: true, null);
		}
		clearScenarioParam();
		if (_naniEngineNode != null)
		{
			_naniEngineNode.SetActive(value: false);
		}
		if (!_nowPlayingScenarioEndInfo.IsNullOrEmpty())
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(4, 0, _nowPlayingScenarioEndInfo);
			_nowPlayingScenarioEndInfo = string.Empty;
		}
	}

	private void clearScenarioParam()
	{
		cuWwiseVoice.StopNowVoice();
		cuWwiseSE.StopPlaying();
		cuWwiseCommand.StopPlaying();
		cuManualSetName.CharacterNameFrom = string.Empty;
		cuManualSetName.CharacterNameTo = string.Empty;
	}

	public void ScreenShotSetting(bool in_beforeScreenShot)
	{
		Singleton<OverlayCameraManager>.Get().SwitchCamera(CameraMode.Common);
		for (int i = 0; i < _disabledSceneLight.Count; i++)
		{
			GLMisc.SetActive(_disabledSceneLight.get_Item(i).gameObject, in_beforeScreenShot);
		}
	}

	public void UpdateEffectWhilePause()
	{
		if (_dictScenarioEffect.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, CommonEffect> item in DictScenarioEffect)
		{
			if (item.Value != null)
			{
				item.Value.Tick(Time.deltaTime);
			}
		}
	}

	public void Effect_add(string in_name, CommonEffect in_effect)
	{
		if (!string.IsNullOrEmpty(in_name) && !(in_effect == null) && !_dictScenarioEffect.ContainsKey(in_name))
		{
			_dictScenarioEffect.Add(in_name, in_effect);
		}
	}

	public void Effect_remove(string in_name)
	{
		if (string.IsNullOrEmpty(in_name) || !_dictScenarioEffect.ContainsKey(in_name))
		{
			return;
		}
		if (_dictScenarioEffect.get_Item(in_name) != null)
		{
			_dictScenarioEffect.get_Item(in_name).Term();
			if (_dictScenarioEffect.get_Item(in_name).gameObject.activeSelf)
			{
				_dictScenarioEffect.get_Item(in_name).gameObject.SetActive(value: false);
			}
		}
		_dictScenarioEffect.Remove(in_name);
	}
}
