using System;
using System.Collections.Generic;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Extension;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using Lean.Touch;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public abstract class TCameraController : TModuleController
{
	public enum HouseWallFullMode
	{
		RasterCoverage = 0,
		OverallHidden = 1,
		None = 11
	}

	protected class ShakeComponent : IReusableClass
	{
		private float _shakeTimer = -1f;

		private float _shakeFadeOutStartTime;

		private float _shakeTotalTime;

		private CameraShakeAsset.ShakeConfig _shakeConfig;

		public bool isTimeout => _shakeTimer > _shakeTotalTime;

		public uint MaxStore => 2u;

		public void SetData(CameraShakeAsset.ShakeConfig config, float duration)
		{
			_shakeTimer = 0f;
			float keysDuration = config.amplitudeIn.GetKeysDuration();
			float keysDuration2 = config.amplitudeOut.GetKeysDuration();
			_shakeFadeOutStartTime = Mathf.Max(keysDuration, duration - keysDuration2);
			_shakeTotalTime = Mathf.Max(keysDuration + keysDuration2, duration);
			_shakeConfig = config;
		}

		public void Update(CinemachineBasicMultiChannelPerlin noiseComponent, float deltaTime)
		{
			_shakeTimer += deltaTime;
			bool flag = _shakeTimer > _shakeFadeOutStartTime;
			AnimationCurve animationCurve = (flag ? _shakeConfig.amplitudeOut : _shakeConfig.amplitudeIn);
			float time = (flag ? (_shakeTimer - _shakeFadeOutStartTime) : _shakeTimer);
			float amplitudeGain = animationCurve.Evaluate(time);
			noiseComponent.m_AmplitudeGain = amplitudeGain;
			noiseComponent.m_FrequencyGain = _shakeConfig.frequency;
		}

		public void OnReset()
		{
			_shakeTimer = -1f;
			_shakeFadeOutStartTime = 0f;
			_shakeTotalTime = 0f;
			_shakeConfig = null;
		}
	}

	public enum CameraStateType
	{
		None,
		FollowCharacter,
		InOperation,
		ScreenSwitch
	}

	protected CinemachinePOV vcMoveTargetPov;

	protected CinemachineFramingTransposer vcMoveTargetBody;

	protected float _defaultCameraCharacterDistance;

	protected Vector2 _defaultCameraCharacterRotate;

	protected Vector2 _defaultCameraCharRotateMinMax;

	protected float _fixCameraCharacterDistance;

	protected Vector2 _fixCameraCharacterRotate;

	protected Vector2 _fixCameraCharRotateMinMax;

	public const float DistanceThreshold = 10f;

	public const float VcamRotateFactor = 0.2f;

	public const float DragTweenDuration = 0.4f;

	protected HashSet<LeanFinger> noStartGuiFingers = new HashSet<LeanFinger>();

	protected List<LeanFinger> _tempFingers = new List<LeanFinger>();

	protected bool _isActive;

	protected OperableCharacterExposure _allEntityExposure;

	private float _allEntityExposureDefaultValue;

	protected OperableSceneExposure _sceneExposure;

	private float _sceneExposureDefaultValue;

	protected ShakeComponent _shakeData;

	protected CinemachineBasicMultiChannelPerlin _noiseComponent;

	protected float _checkTimeOcclusion;

	protected HouseWallFullMode _occlusionTransparentMode = HouseWallFullMode.None;

	protected Dictionary<GameObject, IHouseWall> occlusionObjects = new Dictionary<GameObject, IHouseWall>();

	protected HashSet<GameObject> _tmpOcclusions = new HashSet<GameObject>();

	private CinemachineFramingTransposer _vcCharTransposer;

	public CinemachineBrain cinemachineBrain { get; protected set; }

	public CinemachineVirtualCamera vc_Character { get; protected set; }

	public CinemachineVirtualCamera vc_MoveTarget { get; protected set; }

	public CinemachineVirtualCamera vc_LookTarget { get; protected set; }

	public PlayableDirector tl_MoveFocus { get; protected set; }

	public Transform targetMain { get; protected set; }

	public PositionConstraint pos_audioListener { get; protected set; }

	public Camera mainCamera { get; protected set; }

	public ObjectBinding cameraRootBinding { get; set; }

	public CameraStateType cameraState { get; protected set; }

	public CinemachineVirtualCamera characterVirtualCamera => vc_Character;

	protected abstract CinemachineVirtualCamera vcCharCamera { get; }

	protected virtual CinemachinePOV vcCharCameraPov { get; }

	protected virtual CinemachineFramingTransposer vcCharCameraBody { get; }

	protected HouseWallTransparentMode standardTransparentMode => (HouseWallTransparentMode)_occlusionTransparentMode;

	public abstract Action<Func<UniTask>> AddPreloadAfterScene { get; }

	public abstract PlayerSightFocus.Priority sightPriority { get; }

	public virtual void InitBinding(ObjectBinding __binding)
	{
		__binding.TryGetVariableValue<CinemachineBrain>("cinemachineBrain", out var value);
		cinemachineBrain = value;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_Character", out var value2);
		vc_Character = value2;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_MoveTarget", out var value3);
		vc_MoveTarget = value3;
		__binding.TryGetVariableValue<CinemachineVirtualCamera>("vc_LookTarget", out var value4);
		vc_LookTarget = value4;
		__binding.TryGetVariableValue<PlayableDirector>("tl_MoveFocus", out var value5);
		tl_MoveFocus = value5;
		__binding.TryGetVariableValue<Transform>("targetMain", out var value6);
		targetMain = value6;
		__binding.TryGetVariableValue<PositionConstraint>("pos_audioListener", out var value7);
		pos_audioListener = value7;
		__binding.TryGetVariableValue<Camera>("mainCamera", out var value8);
		mainCamera = value8;
	}

	protected abstract Transform GetPlayerEntityTransform();

	protected abstract void PreloadCamera(GameObject cameraRoot);

	protected abstract IHouseWall CreateHouseWall(GameObject wallGo);

	protected override void OnModuleGameplayInit()
	{
		AddPreloadAfterScene(Preload);
	}

	private UniTask Preload()
	{
		GameObject gameObject = GameObject.Find("CameraRoot");
		if (gameObject == null)
		{
			LogGame.LogError("场景中找不到 CameraRoot.");
			return UniTask.CompletedTask;
		}
		_allEntityExposure = gameObject.GetComponent<OperableCharacterExposure>();
		_allEntityExposureDefaultValue = _allEntityExposure.value;
		_sceneExposure = gameObject.GetComponent<OperableSceneExposure>();
		_sceneExposureDefaultValue = _sceneExposure.value;
		PreloadCamera(gameObject);
		_vcCharTransposer = vc_Character.GetCinemachineComponent<CinemachineFramingTransposer>();
		_noiseComponent = vc_Character.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		return UniTask.CompletedTask;
	}

	protected override void OnSceneLoaded()
	{
		if (pos_audioListener != null)
		{
			pos_audioListener.gameObject.AddComponent<GameAudioListener>();
			AudioListenerFollowPlayerAvatar();
		}
		PCInputManager.OnMouseScroll += CameraMouseScroll;
		_isActive = true;
	}

	public void AudioListenerFollowPlayerAvatar()
	{
		ConstraintSource source = pos_audioListener.GetSource(0);
		Transform playerEntityTransform = GetPlayerEntityTransform();
		source.sourceTransform = playerEntityTransform ?? pos_audioListener.transform;
		pos_audioListener.SetSource(0, source);
		pos_audioListener.constraintActive = true;
	}

	public virtual void CharacterFllowLook(Transform follow, Transform lookat, bool isInstantly = false)
	{
		vc_Character.Follow = follow;
		vc_Character.LookAt = lookat;
		if (isInstantly)
		{
			ForceRefresh();
		}
		cameraState = CameraStateType.FollowCharacter;
	}

	public void ForceRefresh()
	{
		vcCharCamera.PreviousStateIsValid = false;
		vcCharCamera.InternalUpdateCameraState(cinemachineBrain.DefaultWorldUp, -1f);
		cinemachineBrain.ManualUpdate();
	}

	protected void CameraGesture(List<LeanFinger> fingers)
	{
		_tempFingers.Clear();
		foreach (LeanFinger finger in fingers)
		{
			if (!finger.StartedOverGui && !finger.Up)
			{
				_tempFingers.Add(finger);
				noStartGuiFingers.Add(finger);
			}
		}
		if (_tempFingers.Count != 0 && !OnTryPinchScaleCamera(_tempFingers))
		{
			OnTryDragCamera(_tempFingers);
		}
	}

	protected void CameraMouseScroll(Vector2 mousePosition, float delta)
	{
		if (LeanTouch.RaycastGui(mousePosition).Count <= 0)
		{
			OnTryMouseScrollCamera(delta);
		}
	}

	protected virtual bool OnTryPinchScaleCamera(List<LeanFinger> fingers)
	{
		return false;
	}

	protected virtual void OnTryMouseScrollCamera(float delta)
	{
	}

	protected virtual bool OnTryDragCamera(List<LeanFinger> fingers)
	{
		Vector2 screenDelta = LeanGesture.GetScreenDelta(fingers);
		if (screenDelta != Vector2.zero)
		{
			TrySwitchCameraToManual();
			RotateCamera(screenDelta);
			return true;
		}
		return false;
	}

	protected void TrySwitchCameraToManual()
	{
		CameraStateType cameraStateType = cameraState;
		if (cameraStateType != CameraStateType.FollowCharacter)
		{
			_ = 2;
			return;
		}
		cameraState = CameraStateType.InOperation;
		cinemachineBrain.m_DefaultBlend.m_Time = 0.4f;
		SwitchToManaulVirtualCamera();
	}

	protected virtual void SwitchToManaulVirtualCamera()
	{
	}

	protected abstract void RotateCamera(Vector2 delta);

	protected void CameraTouchUp(LeanFinger finger)
	{
		if (noStartGuiFingers.Remove(finger) && noStartGuiFingers.Count == 0)
		{
			ExitCameraOperation();
		}
	}

	protected void CameraTouchTap(LeanFinger finger)
	{
		if (!finger.StartedOverGui)
		{
			ExitCameraOperation();
		}
	}

	protected virtual void ExitCameraOperation()
	{
		cameraState = CameraStateType.FollowCharacter;
	}

	public void SetPOV(CinemachinePOV pov, Vector2 value, Vector2 yAngleMinMax)
	{
		pov.m_VerticalAxis.Value = value.x;
		pov.m_HorizontalAxis.Value = value.y;
		pov.m_HorizontalAxis.m_MinValue = yAngleMinMax.x;
		pov.m_HorizontalAxis.m_MaxValue = yAngleMinMax.y;
	}

	public void SetCheckCameraOcclusion(bool active, HouseWallTransparentMode wallTransparentMode)
	{
		_occlusionTransparentMode = (HouseWallFullMode)(active ? wallTransparentMode : ((HouseWallTransparentMode)11));
		if (active)
		{
			_checkTimeOcclusion = 0f;
		}
		else
		{
			if (occlusionObjects.Count <= 0)
			{
				return;
			}
			foreach (KeyValuePair<GameObject, IHouseWall> occlusionObject in occlusionObjects)
			{
				ClassPool.PutAutoType(occlusionObject.Value);
			}
			occlusionObjects.Clear();
			_tmpOcclusions.Clear();
		}
	}

	private void AddHitOcclusion(GameObject wallGo)
	{
		if (occlusionObjects.TryGetValue(wallGo, out var value))
		{
			value.MakeTransparent(standardTransparentMode);
		}
		else
		{
			IHouseWall houseWall = CreateHouseWall(wallGo);
			occlusionObjects.Add(wallGo, houseWall);
			houseWall.MakeTransparent(standardTransparentMode);
		}
		_tmpOcclusions.Add(wallGo);
	}

	public void UpdateCameraOcclusion(float deltaTime)
	{
		if (_occlusionTransparentMode == HouseWallFullMode.None)
		{
			return;
		}
		_checkTimeOcclusion += deltaTime;
		if (_checkTimeOcclusion < 0.2f)
		{
			return;
		}
		_checkTimeOcclusion = 0f;
		_tmpOcclusions.Clear();
		Transform playerEntityTransform = GetPlayerEntityTransform();
		if (playerEntityTransform == null)
		{
			return;
		}
		Vector3 position = cinemachineBrain.transform.position;
		Vector3 vector = playerEntityTransform.position + new Vector3(0f, 0.5f, 0f);
		int layer_Wall = LayerMaskConsts.Layer_Wall;
		Vector3 direction = position - vector;
		int num = PhysicsUtility.RaycastNonAlloc10(vector, direction, out var results, direction.magnitude, layer_Wall);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				AddHitOcclusion(results.get_Item(i).collider.gameObject);
			}
		}
		Vector3 direction2 = vector - position;
		num = PhysicsUtility.RaycastNonAlloc10(position, direction2, out results, direction2.magnitude, layer_Wall);
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				AddHitOcclusion(results.get_Item(j).collider.gameObject);
			}
		}
		foreach (KeyValuePair<GameObject, IHouseWall> occlusionObject in occlusionObjects)
		{
			if (!_tmpOcclusions.Contains(occlusionObject.Key))
			{
				occlusionObject.Value.ResetTransparent();
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_isActive)
		{
			UpdateCameraOcclusion(deltaTime);
			UpdateRender();
			UpdateShake(deltaTime);
		}
	}

	private void UpdateShake(float deltaTime)
	{
		if (_shakeData != null && _noiseComponent != null)
		{
			_shakeData.Update(_noiseComponent, deltaTime);
			if (_shakeData.isTimeout)
			{
				EndShake();
			}
		}
	}

	private void UpdateRender()
	{
		Vector3 position;
		if (cameraState == CameraStateType.ScreenSwitch)
		{
			position = mainCamera.transform.position + mainCamera.transform.forward * vcMoveTargetBody.m_CameraDistance;
		}
		else
		{
			if (vcCharCamera.Follow == null)
			{
				return;
			}
			position = vcCharCamera.Follow.position;
		}
		Singleton<PlayerSightFocus>.Instance.SetPlayerSightFocus(position, sightPriority);
	}

	public void SetCameraActive(bool value)
	{
		cameraRootBinding.gameObject.SetActive(value);
	}

	public void ChangeExposure(AdjustExposureType adjustType, float value)
	{
		for (int num = 1; num <= (int)adjustType; num <<= 1)
		{
			if (((uint)adjustType & (uint)num) != 0)
			{
				ChangeSingleExposure((AdjustExposureType)num, value);
			}
		}
	}

	private void ChangeSingleExposure(AdjustExposureType adjustType, float value)
	{
		switch (adjustType)
		{
		case AdjustExposureType.Scene:
			_sceneExposure.enabled = true;
			_sceneExposure.value = value;
			break;
		case AdjustExposureType.Character:
			_allEntityExposure.enabled = true;
			_allEntityExposure.value = value;
			break;
		default:
			LogGame.LogError($"不支持的曝光类型：{adjustType}");
			break;
		}
	}

	public void RevertExposure()
	{
		_allEntityExposure.value = _allEntityExposureDefaultValue;
		_sceneExposure.value = _sceneExposureDefaultValue;
	}

	public void AddMiniGameCameraListerner(MiniGamePadCtrl ctrl)
	{
		ctrl.onTouchGesture += CameraGesture;
		ctrl.onTouchUp += CameraTouchUp;
		ctrl.onTouchTap += CameraTouchTap;
	}

	public void StartShake(CameraShakeAsset.ShakeConfig config, float duration)
	{
		if (config == null)
		{
			LogGame.LogError("config is null");
			return;
		}
		if (_noiseComponent == null)
		{
			_noiseComponent = vc_Character.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		}
		if (_shakeData != null)
		{
			ClassPool<ShakeComponent>.Put(_shakeData);
			_shakeData = null;
		}
		_shakeData = ClassPool<ShakeComponent>.Get();
		_shakeData.SetData(config, duration);
		_noiseComponent.m_NoiseProfile = config.profile;
	}

	protected void EndShake()
	{
		if (_shakeData != null)
		{
			ClassPool<ShakeComponent>.Put(_shakeData);
			_shakeData = null;
		}
		if (_noiseComponent != null)
		{
			_noiseComponent.m_AmplitudeGain = 0f;
			_noiseComponent.m_NoiseProfile = null;
		}
	}

	protected override void OnDispose()
	{
		_isActive = false;
		EndShake();
		PCInputManager.OnMouseScroll -= CameraMouseScroll;
	}
}
