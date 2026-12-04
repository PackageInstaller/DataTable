using System;
using System.Threading;
using CfgTable;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Extension;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Rendering;
using LFloatMath.Math;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderSceneController : BattleRenderBaseController
{
	private string sceneName;

	public float mapRadius;

	private BattleSceneLoader m_GameSceneLoader = new BattleSceneLoader();

	private ColorAdjustmentsVolume sceneLightVolume;

	private float defaultLightValue;

	private float targetLightValue;

	private bool _isSceneLoaded;

	private bool _needUnload;

	public int sceneExposureSkillId;

	public int sceneId { get; private set; }

	public ObjectBinding objectBinding { get; private set; }

	public CinemachineBrain cinemachineBrain { get; protected set; }

	public CinemachineVirtualCamera vc_Main { get; protected set; }

	public CinemachineVirtualCamera vc_Mid { get; protected set; }

	public CinemachineVirtualCamera vc_Far { get; protected set; }

	public CinemachineVirtualCamera vc_Character { get; protected set; }

	public PlayableDirector tl_MoveFocus { get; protected set; }

	public Transform roleRoot { get; protected set; }

	public Transform targetMain { get; protected set; }

	public Transform targetSelect { get; protected set; }

	public Transform characterFollow { get; protected set; }

	public CinemachineVirtualCamera vc_Monster { get; protected set; }

	public Transform roleFollow { get; protected set; }

	public GameObject scene { get; protected set; }

	public GameObject globalVolume { get; protected set; }

	public GameObject timelineVolume { get; protected set; }

	public CelLight timelineLight { get; protected set; }

	public CinemachineVirtualCamera vc_Main_CrossShoulder { get; protected set; }

	public CinemachineVirtualCamera vc_Mid_CrossShoulder { get; protected set; }

	public CinemachineVirtualCamera vc_Far_CrossShoulder { get; protected set; }

	public CinemachineVirtualCamera vc_StrikeEnemy { get; protected set; }

	public CinemachineVirtualCamera vc_StrikeSelf { get; protected set; }

	public Camera mainCamera { get; protected set; }

	public CinemachineVirtualCamera vc_StrikeEnemyStart { get; protected set; }

	public CinemachineVirtualCamera vc_StrikeSelfStart { get; protected set; }

	public OperableSceneExposure operableSceneExposure { get; protected set; }

	public virtual void InitBinding(ObjectBinding __binding)
	{
		__binding.TryGetVariableValue<CinemachineBrain>("cinemachineBrain", out var value);
		cinemachineBrain = value;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Main", out var value2);
		vc_Main = value2;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Mid", out var value3);
		vc_Mid = value3;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Far", out var value4);
		vc_Far = value4;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Character", out var value5);
		vc_Character = value5;
		__binding.TryGetVariableValue<PlayableDirector>("tl_MoveFocus", out var value6);
		tl_MoveFocus = value6;
		__binding.TryGetVariableValue<Transform>("roleRoot", out var value7);
		roleRoot = value7;
		__binding.TryGetVariableValue<Transform>("targetMain", out var value8);
		targetMain = value8;
		__binding.TryGetVariableValue<Transform>("targetSelect", out var value9);
		targetSelect = value9;
		__binding.TryGetVariableValue<Transform>("characterFollow", out var value10);
		characterFollow = value10;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Monster", out var value11);
		vc_Monster = value11;
		__binding.TryGetVariableValue<Transform>("roleFollow", out var value12);
		roleFollow = value12;
		__binding.TryGetVariableValue<GameObject>("scene", out var value13);
		scene = value13;
		__binding.TryGetVariableValue<GameObject>("globalVolume", out var value14);
		globalVolume = value14;
		__binding.TryGetVariableValue<GameObject>("timelineVolume", out var value15);
		timelineVolume = value15;
		__binding.TryGetVariableValue<CelLight>("timelineLight", out var value16);
		timelineLight = value16;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Main_CrossShoulder", out var value17);
		vc_Main_CrossShoulder = value17;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Mid_CrossShoulder", out var value18);
		vc_Mid_CrossShoulder = value18;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Far_CrossShoulder", out var value19);
		vc_Far_CrossShoulder = value19;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_StrikeEnemy", out var value20);
		vc_StrikeEnemy = value20;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_StrikeSelf", out var value21);
		vc_StrikeSelf = value21;
		__binding.TryGetVariableValue<Camera>("mainCamera", out var value22);
		mainCamera = value22;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_StrikeEnemyStart", out var value23);
		vc_StrikeEnemyStart = value23;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_StrikeSelfStart", out var value24);
		vc_StrikeSelfStart = value24;
		__binding.TryGetVariableValue<OperableSceneExposure>("operableSceneExposure", out var value25);
		operableSceneExposure = value25;
	}

	private async UniTask FirstEnterScene()
	{
		m_GameSceneLoader.AddAsyncPreloadFirst(PreloadScene);
		await ManagerCenter.Scene.LoadAbSceneAsync(sceneName, LoadSceneMode.Additive, m_GameSceneLoader);
	}

	private UniTask PreloadScene()
	{
		GameObject gameObject = GameObject.Find("ObjectBinding");
		if (gameObject == null)
		{
			LogGame.LogError("Can't find ObjectBinding.");
			return UniTask.CompletedTask;
		}
		objectBinding = gameObject.GetComponent<ObjectBinding>();
		try
		{
			InitBinding(objectBinding);
		}
		catch
		{
			LogGame.LogError("战斗场景Objectbinding失效，检查binding");
		}
		return UniTask.CompletedTask;
	}

	protected override async UniTask OnInitialize(CancellationToken cancel)
	{
		await base.OnInitialize(cancel);
		await SetScene(ctrl.data.sceneId);
		cancel.ThrowIfCancellationRequested();
	}

	protected override async UniTask OnAfterRestart(BattleEnterPOD result, CancellationToken cancel)
	{
		CfgBattleScene rConfig = TableCenter.battleScene.Get(result.battleScene);
		if (sceneId == rConfig.Id)
		{
			ResetForRestart();
			return;
		}
		ResetForRestart();
		await Unload();
		cancel.ThrowIfCancellationRequested();
		await SetScene(rConfig.Id);
		cancel.ThrowIfCancellationRequested();
	}

	private async UniTask SetScene(int sceneId)
	{
		CfgBattleScene cfgBattleScene = TableCenter.battleScene.Get(sceneId);
		this.sceneId = cfgBattleScene.Id;
		sceneName = cfgBattleScene.BattleSceneFile;
		BattleSceneConfig sceneConfig = BattleSceneGlobal.GetSceneConfig(sceneName);
		mapRadius = new LFloat(isUseRawVal: true, sceneConfig.radius).ToFloat();
		objectBinding = null;
		sceneLightVolume = null;
		defaultLightValue = 0f;
		targetLightValue = 0f;
		m_GameSceneLoader = new BattleSceneLoader();
		await FirstEnterScene();
		_isSceneLoaded = true;
		if (_needUnload)
		{
			await Unload();
		}
	}

	private void ResetForRestart()
	{
		sceneExposureSkillId = 0;
		SwitchGlobalVolumeVisible(visible: true);
		if (tl_MoveFocus != null)
		{
			tl_MoveFocus.Stop();
		}
		if (operableSceneExposure != null)
		{
			operableSceneExposure.value = 0f;
			operableSceneExposure.enabled = false;
		}
		if (sceneLightVolume != null)
		{
			sceneLightVolume.postExposure.value = defaultLightValue;
			targetLightValue = defaultLightValue;
		}
		HUDNumberRender.Instance.Dispose();
	}

	public void InitHUD()
	{
		HUDNumberRender.Instance.Initialize(PathConstant.GetHUDConfigPath(), cinemachineBrain.GetComponent<Camera>());
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (sceneLightVolume != null)
		{
			float value = sceneLightVolume.postExposure.value;
			if (Math.Abs(value - targetLightValue) > 0.01f)
			{
				SetLight(Mathf.Lerp(value, targetLightValue, 0.1f));
			}
			else if (value != targetLightValue)
			{
				SetLight(targetLightValue);
			}
		}
		if (sceneExposureSkillId > 0)
		{
			operableSceneExposure.enabled = true;
			operableSceneExposure.value = Mathf.Lerp(operableSceneExposure.value, -2f, 0.1f);
		}
		else if (operableSceneExposure.value < -0.01f)
		{
			operableSceneExposure.value = Mathf.Lerp(operableSceneExposure.value, 0f, 0.1f);
		}
		else
		{
			operableSceneExposure.value = 0f;
			operableSceneExposure.enabled = false;
		}
	}

	public void SetLight(bool bOn)
	{
		if (sceneLightVolume == null)
		{
			sceneLightVolume = GameRenderPostProcess.Instance.GetVolume(typeof(ColorAdjustmentsVolume), GameRenderPostProcess.VolumeCameraType.MainCamera) as ColorAdjustmentsVolume;
			defaultLightValue = sceneLightVolume?.postExposure.value ?? 0f;
		}
		if (sceneLightVolume != null)
		{
			targetLightValue = (bOn ? defaultLightValue : 0f);
		}
	}

	public void SetLight(float fValue)
	{
		if (sceneLightVolume == null)
		{
			sceneLightVolume = GameRenderPostProcess.Instance.GetVolume(typeof(ColorAdjustmentsVolume), GameRenderPostProcess.VolumeCameraType.MainCamera) as ColorAdjustmentsVolume;
			defaultLightValue = sceneLightVolume?.postExposure.value ?? 0f;
		}
		if (sceneLightVolume != null)
		{
			sceneLightVolume.postExposure.value = fValue;
		}
	}

	public void SwitchGlobalVolumeVisible(bool visible)
	{
		if ((bool)globalVolume)
		{
			globalVolume.SetActive(visible);
		}
		if ((bool)timelineVolume)
		{
			timelineVolume.SetActive(!visible);
		}
	}

	public async UniTask Unload()
	{
		if (!_isSceneLoaded)
		{
			_needUnload = true;
			return;
		}
		_needUnload = false;
		_isSceneLoaded = false;
		await ManagerCenter.Scene.UnloadSceneAsync(sceneName);
	}

	protected override void OnDispose()
	{
		HUDNumberRender.Instance.Dispose();
		base.OnDispose();
	}
}
