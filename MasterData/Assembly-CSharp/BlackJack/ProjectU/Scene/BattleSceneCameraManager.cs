using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneCameraManager : MonoSingleton<BattleSceneCameraManager>
{
	private enum CameraMode
	{
		SceneMapCamera,
		BattleCameraA,
		BattleCameraB
	}

	public Action EventOnChangeLightDir;

	public CinemachineBrain m_cinemachineBrain;

	public float m_battleCamera1RotationY;

	public float m_battleCamera2RotationY;

	private BattleCamera m_battleCameraA;

	private BattleCamera m_battleCameraB;

	private ICamera m_camera;

	private Action m_switchModeCallBack;

	private float m_switchModeTime;

	public GameObject m_root;

	public Transform m_sceneMapCameraRoot;

	public Transform m_battleCameraRootA;

	public Transform m_battleCameraRootB;

	private Vector2 m_preScreenPosition;

	private bool m_isInit;

	private Camera m_MainCamera;

	private CameraPostEffectHandler m_postEffectHandler;

	private QualityPostProcess m_qualityPostProcess;

	private SceneMapCamera SceneMapCamera { get; set; }

	public float CameraZoomValue => SceneMapCamera.CurrentZoomValue;

	public Camera MainCamera
	{
		get
		{
			if (m_MainCamera == null)
			{
				m_MainCamera = Camera.main;
			}
			return m_MainCamera;
		}
	}

	public void ResetCamera()
	{
		SceneMapCamera.Reset();
		m_battleCameraA.Reset();
		m_battleCameraB.Reset();
	}

	public bool Initialize(GameObject _1)
	{
		InitializeDefaultValue();
		m_root = _1;
		m_sceneMapCameraRoot = m_root.FindChild("SceneMapCameraRoot").transform;
		m_battleCameraRootA = m_root.FindChild("BattleCameraRootA").transform;
		m_battleCameraRootB = m_root.FindChild("BattleCameraRootB").transform;
		SceneMapCamera = new SceneMapCamera(m_sceneMapCameraRoot.gameObject);
		SceneMapCamera.Initialize();
		SceneMapCamera.EventOnTouchBegan += EventOnTouchBegan;
		SceneMapCamera.EventOnTouchMoved += EventOnTouchMoved;
		SceneMapCamera.EventOnTouchEnded += EventOnTouchEnded;
		SceneMapCamera.EventOnTouchTap += EventOnTouchTap;
		m_battleCameraA = new BattleCamera(m_battleCameraRootA.gameObject);
		m_battleCameraA.Initialize();
		m_battleCameraA.Disable();
		m_battleCameraB = new BattleCamera(m_battleCameraRootB.gameObject);
		m_battleCameraB.Initialize();
		m_battleCameraB.Disable();
		m_postEffectHandler = MainCamera.gameObject.GetOrAddComponent<CameraPostEffectHandler>();
		SwitchCameraMode(CameraMode.SceneMapCamera);
		SceneUtility.IgnoreCameraCullMask(MainCamera);
		m_qualityPostProcess = MainCamera.gameObject.GetOrAddComponent<QualityPostProcess>();
		EventOnSetCameraFar(MapType.E_MAIN);
		Singleton<EventManager>.Instance._0024nNb<MapType>(EventID.Change_BattleScene, EventOnSetCameraFar);
		Singleton<EventManager>.Instance._0024oNb<bool, Vector2, float>(EventID.Timeline_ScreenRadialBlur, EventOnSetScreenRadialBlurByTimeline);
		Singleton<EventManager>.Instance._0024NNb<bool, bool>(EventID.Timeline_ScreenColorReverse, EventOnSetScreenColorReverseByTimeline);
		m_isInit = true;
		RefreshDefaultValue();
		return m_isInit;
	}

	public void Clear(bool _1 = true)
	{
		Singleton<EventManager>.Instance._0024PNb<MapType>(EventID.Change_BattleScene, EventOnSetCameraFar);
		Singleton<EventManager>.Instance._0024QNb<bool, Vector2, float>(EventID.Timeline_ScreenRadialBlur, EventOnSetScreenRadialBlurByTimeline);
		Singleton<EventManager>.Instance._0024qNb<bool, bool>(EventID.Timeline_ScreenColorReverse, EventOnSetScreenColorReverseByTimeline);
		if (SceneMapCamera != null)
		{
			SceneMapCamera.EventOnTouchBegan -= EventOnTouchBegan;
			SceneMapCamera.EventOnTouchMoved -= EventOnTouchMoved;
			SceneMapCamera.EventOnTouchEnded -= EventOnTouchEnded;
			SceneMapCamera.EventOnTouchTap -= EventOnTouchTap;
		}
		m_isInit = false;
		if (SceneMapCamera != null)
		{
			SceneMapCamera.UnInitialize();
		}
		if (m_battleCameraA != null)
		{
			m_battleCameraA.UnInitialize();
		}
		if (m_battleCameraB != null)
		{
			m_battleCameraB.UnInitialize();
		}
		m_camera = null;
		if (m_root != null)
		{
			UnityEngine.Object.DestroyImmediate(m_root);
			m_root = null;
		}
		m_MainCamera = null;
		if (_1)
		{
			MonoSingleton<BattleSceneCameraManager>.DestroyInstance();
		}
	}

	public bool IsInit()
	{
		return m_isInit;
	}

	protected void Update()
	{
		if (m_isInit && !MonoSingleton<TimelineManager>.Instance.IsPlaying())
		{
			if (m_camera != null)
			{
				m_camera.Tick(Time.deltaTime);
			}
			m_switchModeTime -= Time.deltaTime;
			if (m_switchModeTime < 0f && m_switchModeCallBack != null)
			{
				m_switchModeCallBack();
				m_switchModeCallBack = null;
			}
		}
	}

	protected void OnApplicationFocus(bool _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.SceneCameraFingerOnDragEnd, m_preScreenPosition);
	}

	public bool GetGrid2DByScreenPosition(Vector2 _1, out Grid2D _1)
	{
		if (GetPositionByScreenPosition(_1, out var _2))
		{
			BattleGridInfo gridFollowPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetGridFollowPos(_2);
			if (gridFollowPos == null)
			{
				_1 = default;
				return false;
			}
			_1 = new Grid2D(gridFollowPos.X, gridFollowPos.Y);
			return true;
		}
		_1 = default;
		return false;
	}

	public Vector3 GetScreenPositionByGrid2D(Grid2D _1)
	{
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1);
		return MainCamera.WorldToScreenPointByScreenSize(posFollowGrid2D);
	}

	public bool GetPositionByScreenPosition(Vector2 _1, out Vector3 _1)
	{
		Vector3 position = ScreenPosition2ViewPort(_1);
		position.z = MainCamera.nearClipPlane;
		Vector3 normalized = (MainCamera.ViewportToWorldPoint(position) - MainCamera.transform.position).normalized;
		Ray ray = new Ray(MainCamera.transform.position, normalized);
		_1 = Vector3.zero;
		int num = LayerMask.NameToLayer("Terrain");
		int num2 = LayerMask.NameToLayer("Character");
		if (Physics.Raycast(ray, out var hitInfo, 1000f, (1 << num) | (1 << num2)))
		{
			_1 = ((hitInfo.transform.gameObject.layer == num2) ? hitInfo.transform.parent.position : hitInfo.point);
			return true;
		}
		_1 = Vector3.zero * 10000f;
		return false;
	}

	public float SetCameraLookAtPos(Vector3 _1, bool _1 = false, Action _1 = null)
	{
		SwitchCameraMode(CameraMode.SceneMapCamera);
		return ((SceneMapCamera)m_camera).SetCameraPosition(_1, 0f, _1, _1);
	}

	public float SetCameraLookAtPos(Grid2D _1, bool _1, bool _1 = false, Action _1 = null)
	{
		if (!Singleton<BattleSceneManager>.HasInstance)
		{
			return 0f;
		}
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1);
		SwitchCameraMode(CameraMode.SceneMapCamera);
		return ((SceneMapCamera)m_camera).SetCameraPosition(posFollowGrid2D, 0f, _1, _1);
	}

	public float SetCameraLookAtPos(Vector3 _1, float _1, bool _1 = false, Action _1 = null)
	{
		SwitchCameraMode(CameraMode.SceneMapCamera);
		return ((SceneMapCamera)m_camera).SetCameraPosition(_1, _1, _1, _1);
	}

	public float SetCameraLookAtPosByTime(Vector3 _1, float _1, Action _1 = null)
	{
		if (_1 > 0f)
		{
			return ((SceneMapCamera)m_camera).SetCameraPositionByTime(_1, _1, _1);
		}
		return ((SceneMapCamera)m_camera).SetCameraPosition(_1, 0f, _1: true, _1);
	}

	public void ResetCameraZoomValue()
	{
		if (SceneMapCamera != null)
		{
			SceneMapCamera.ResetCameraZoomValue();
		}
	}

	public void SetCameraZoomValue(float _1)
	{
		if (SceneMapCamera != null)
		{
			SceneMapCamera.SetCameraZoomValue(_1);
		}
	}

	public void SetFollowActor(Transform _1, CameraFollowMode _1 = CameraFollowMode.Default)
	{
		if (SceneMapCamera != null)
		{
			SceneMapCamera.SetFollowActorMode(_1, _1);
		}
	}

	public float Switch2BattleCamera(BattleSceneActor _1, BattleSceneActor _1, Action _1 = null)
	{
		if (_1 == null || _1 == null)
		{
			Debug.LogError("攻击者或者受击者为Null");
			if (_1 != null)
			{
				_1();
			}
			return 0f;
		}
		UnitySceneRadialBlur(true);
		Action switchModeCallBack = () =>
		{
			UnitySceneRadialBlur(false);
			if (_1 != null)
			{
				_1();
			}
		};
		BattleSceneActor battleSceneActor = _1;
		BattleSceneActor battleSceneActor2 = _1;
		if (!TeamUtility.IsFriendTeamActorId(_1.ActorId))
		{
			battleSceneActor = _1;
			battleSceneActor2 = _1;
		}
		Transform lookAt = battleSceneActor.LookAt;
		CharacterLookAtBinder component = battleSceneActor.GetComponent<CharacterLookAtBinder>();
		Transform lookAt2 = battleSceneActor2.LookAt;
		CharacterLookAtBinder component2 = battleSceneActor2.GetComponent<CharacterLookAtBinder>();
		float bestAngel = GetBestAngel(battleSceneActor.transform.position, battleSceneActor2.transform.position);
		float targetRadius = battleSceneActor.BattleActorInfo.CharacterShowInfo.TargetRadius;
		float targetRadius2 = battleSceneActor2.BattleActorInfo.CharacterShowInfo.TargetRadius;
		float num;
		if (battleSceneActor2.BattleActorInfo.CharacterInfo.IsGiantism)
		{
			num = targetRadius2;
		}
		else
		{
			num = ((targetRadius2 > targetRadius) ? targetRadius : targetRadius2);
		}
		m_battleCameraA.InitBattleVirtualCamera(bestAngel + m_battleCamera1RotationY, lookAt, component, targetRadius, lookAt2, component2, num);
		m_battleCameraA.Disable();
		if (battleSceneActor.BattleActorInfo.CharacterInfo.IsGiantism)
		{
			num = targetRadius;
		}
		else
		{
			num = ((targetRadius > targetRadius2) ? targetRadius2 : targetRadius);
		}
		m_battleCameraB.InitBattleVirtualCamera(bestAngel + m_battleCamera2RotationY, lookAt2, component2, targetRadius2, lookAt, component, num);
		m_battleCameraB.Disable();
		m_switchModeCallBack = switchModeCallBack;
		m_switchModeTime = GetFadeTime("BaseVCamera", "BattleVCamera");
		if (TeamUtility.IsFriendTeamActorId(_1.ActorId))
		{
			if (_1.BattleActorInfo.CharacterInfo.IsGiantism)
			{
				SwitchCameraMode(CameraMode.BattleCameraB);
			}
			else
			{
				SwitchCameraMode(CameraMode.BattleCameraA);
			}
		}
		else if (_1.BattleActorInfo.CharacterInfo.IsGiantism)
		{
			SwitchCameraMode(CameraMode.BattleCameraA);
		}
		else
		{
			SwitchCameraMode(CameraMode.BattleCameraB);
		}
		return m_switchModeTime;
	}

	public void SwitchBattleCamera(bool _1)
	{
		SwitchCameraMode(_1 ? CameraMode.BattleCameraA : CameraMode.BattleCameraB);
	}

	public float Switch2SceneMapCamera(Action _1 = null)
	{
		m_switchModeTime = GetFadeTime("BattleVCamera", "BaseVCamera");
		CameraFadeOut(m_switchModeTime, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			SwitchCameraMode(CameraMode.SceneMapCamera);
		});
		return m_switchModeTime;
	}

	public void RefreshDefaultValue()
	{
		InitializeDefaultValue();
		SceneMapCamera.InitializeDefaultValue();
		CinamachineCameraSettingData.CameraSettingData settingData = CinamachineCameraSettingData.Instance.SettingData;
		if (settingData != null)
		{
			m_battleCameraA.InitializeDefaultValue(settingData.m_battleCamera1PositionSetting);
			m_battleCameraB.InitializeDefaultValue(settingData.m_battleCamera2PositionSetting);
		}
	}

	public void EnableUnitySceneBlur(bool _1)
	{
	}

	public void UnitySceneRadialBlur(bool _1, float _1 = 0f)
	{
		m_postEffectHandler.UnitySceneRadialBlur(_1, Vector2.one * 0.5f, _1);
	}

	public void UnitySceneColorReverse(float _1, bool _1)
	{
		m_postEffectHandler.UnitySceneColorReverse(_1, _1);
	}

	public void SwitchSceneMapCamera(int _1, bool _1 = false)
	{
		if (SceneMapCamera.SwitchSceneMapCamera(_1, _1))
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.BaseSceneCameraSwitch, _1 == 2);
		}
	}

	public void AddDistortionEffect(GameObject _1)
	{
		m_postEffectHandler.AddDistortionEffect(_1);
	}

	public void DelDistortionEffect(GameObject _1)
	{
		m_postEffectHandler.DelDistortionEffect(_1);
	}

	public bool IsTopCameraView()
	{
		return SceneMapCamera.IsTopCameraView();
	}

	public bool IsBlending()
	{
		if (m_cinemachineBrain != null)
		{
			return m_cinemachineBrain.IsBlending;
		}
		return false;
	}

	public void ResetCameraToDefault()
	{
		RepeatedField<int> cameraVisions = Singleton<BattleManager>.Instance.mainBattle._0024eYC().CameraVisions;
		SwitchSceneMapCamera(cameraVisions.get_Item(0), _1: true);
		ResetCameraZoomValue();
	}

	public void ChangePostProfileByIndex(int _1)
	{
		if (!(m_qualityPostProcess == null))
		{
			m_qualityPostProcess._0024zOb(_1);
		}
	}

	private Vector3 ScreenPosition2ViewPort(Vector2 _1)
	{
		Vector3 vector = new Vector3(_1.x, _1.y, 0f);
		return MainCamera.ScreenToViewportPointByScreenSize(vector);
	}

	private float GetFadeTime(string _1, string _1)
	{
		CinamachineCameraSettingData.CameraSettingData settingData = CinamachineCameraSettingData.Instance.SettingData;
		float result = 0f;
		CinamachineCameraSettingData.CameraBlendSetting[] mainCameraBlendSettings = settingData.m_mainCameraBlendSettings;
		foreach (CinamachineCameraSettingData.CameraBlendSetting cameraBlendSetting in mainCameraBlendSettings)
		{
			if (cameraBlendSetting.m_from == _1 && cameraBlendSetting.m_to == _1)
			{
				result = cameraBlendSetting.m_style.m_Time;
				break;
			}
		}
		return result;
	}

	private void InitializeDefaultValue()
	{
		CinamachineCameraSettingData.CameraSettingData settingData = CinamachineCameraSettingData.Instance.SettingData;
		if (settingData != null)
		{
			m_battleCamera1RotationY = settingData.m_battleCamera1PositionSetting.m_battleCameraRotationY;
			m_battleCamera2RotationY = settingData.m_battleCamera2PositionSetting.m_battleCameraRotationY;
			CinemachineBlenderSettings cinemachineBlenderSettings = ScriptableObject.CreateInstance<CinemachineBlenderSettings>();
			cinemachineBlenderSettings.hideFlags = HideFlags.HideAndDontSave;
			int num = settingData.m_mainCameraBlendSettings.Length;
			cinemachineBlenderSettings.m_CustomBlends = new CinemachineBlenderSettings.CustomBlend[num];
			int num2 = 0;
			CinamachineCameraSettingData.CameraBlendSetting[] mainCameraBlendSettings = settingData.m_mainCameraBlendSettings;
			foreach (CinamachineCameraSettingData.CameraBlendSetting cameraBlendSetting in mainCameraBlendSettings)
			{
				CinemachineBlenderSettings.CustomBlend customBlend = new CinemachineBlenderSettings.CustomBlend
				{
					m_From = cameraBlendSetting.m_from,
					m_To = cameraBlendSetting.m_to,
					m_Blend = cameraBlendSetting.m_style
				};
				cinemachineBlenderSettings.m_CustomBlends[num2++] = customBlend;
			}
			m_cinemachineBrain = MainCamera.gameObject.GetOrAddComponent<CinemachineBrain>();
			m_cinemachineBrain.m_DefaultBlend = new CinemachineBlendDefinition
			{
				m_Style = CinemachineBlendDefinition.Style.Cut
			};
			m_cinemachineBrain.m_CustomBlends = cinemachineBlenderSettings;
			m_cinemachineBrain.m_UpdateMethod = CinemachineBrain.UpdateMethod.SmartUpdate;
			m_cinemachineBrain.m_CameraCutEvent.RemoveListener(EventOnMainCameraCut);
			m_cinemachineBrain.m_CameraCutEvent.AddListener(EventOnMainCameraCut);
		}
	}

	private void SwitchCameraMode(CameraMode _1)
	{
		ICamera camera;
		switch (_1)
		{
		case CameraMode.SceneMapCamera:
			AudioPlayUtility.PlaySoundIndependently("CB_OurRound");
			camera = SceneMapCamera;
			break;
		case CameraMode.BattleCameraA:
			AudioPlayUtility.PlaySoundIndependently("CB_OurRound");
			camera = m_battleCameraA;
			break;
		case CameraMode.BattleCameraB:
			AudioPlayUtility.PlaySoundIndependently("CB_EnemyRound");
			camera = m_battleCameraB;
			break;
		default:
			camera = SceneMapCamera;
			break;
		}
		if (camera != m_camera)
		{
			if (m_camera != null)
			{
				m_camera.Disable();
			}
			m_camera = camera;
			m_camera.Enable();
		}
		m_postEffectHandler.EnableDepthOfFieldEffect(_1 == CameraMode.BattleCameraA || _1 == CameraMode.BattleCameraB);
	}

	private float GetBestAngel(Grid2D _1, Grid2D _1)
	{
		Vector2 vector = new Vector2(_1.m_x - _1.m_x, _1.m_y - _1.m_y);
		vector.x *= -1f;
		return Mathf.Atan2(vector.y, vector.x) * 57.29578f;
	}

	private float GetBestAngel(Vector3 _1, Vector3 _1)
	{
		Vector2 vector = new Vector2(_1.x - _1.x, _1.z - _1.z);
		vector.x *= -1f;
		return Mathf.Atan2(vector.y, vector.x) * 57.29578f;
	}

	private void CameraFadeOut(float _1, Action _1)
	{
		m_postEffectHandler.ExecuteCaptureScreen(() =>
		{
			if (_1 != null)
			{
				_1();
			}
			m_postEffectHandler.ExecuteCameraFadeOut(_1);
		});
	}

	private void EventOnTouchBegan(Vector2 _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.SceneCameraFingerOnDragBegin, _1);
		m_preScreenPosition = _1;
	}

	private void EventOnTouchMoved(Vector2 _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.SceneCameraFingerOnDrag, _1);
		m_preScreenPosition = _1;
	}

	private void EventOnTouchEnded(Vector2 _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.SceneCameraFingerOnDragEnd, _1);
	}

	private void EventOnTouchTap(Vector2 _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.SceneCameraFingerOnClick, _1);
		if (GetGrid2DByScreenPosition(_1, out var _2))
		{
			Debug.Log(string.Format("[EventOnTouchTap] ScreenPos: {1}, ClickGrid: <color=#00ff00ff>{0}</color>", _2, _1));
		}
		else
		{
			Debug.Log(string.Format("[EventOnTouchTap] ScreenPos: {1}, ClickGrid: EmptyGrid, {0}", GetNoClickGridInfo(), _1));
		}
	}

	private string GetNoClickGridInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		UnityEngine.SceneManagement.Scene activeScene = SceneManager.GetActiveScene();
		stringBuilder.Append(string.Format("camera:{0}, activeScene:{1};", (null != MainCamera) ? MainCamera.name : "no camera", activeScene.name));
		if (null == MainCamera)
		{
			return stringBuilder.ToString();
		}
		List<MeshCollider> list = new List<MeshCollider>();
		GameObject[] rootGameObjects = activeScene.GetRootGameObjects();
		if (rootGameObjects != null && rootGameObjects.Length != 0)
		{
			GameObject[] array = rootGameObjects;
			foreach (GameObject gameObject in array)
			{
				for (int j = 0; j < gameObject.transform.childCount; j++)
				{
					MeshCollider component = gameObject.transform.GetChild(j).GetComponent<MeshCollider>();
					if (!(null == component))
					{
						stringBuilder.Append($" Scene:{activeScene.name}, RootName:{gameObject.name}, RootChildCount:{gameObject.transform.childCount},ColliderName={component.name};");
						list.Add(component);
					}
				}
			}
		}
		if (list.Count < 1)
		{
			stringBuilder.Append(" no MeshCollider");
			return stringBuilder.ToString();
		}
		for (int k = 0; k < list.Count; k++)
		{
			MeshCollider meshCollider = list.get_Item(k);
			Vector3 vector = MainCamera.transform.InverseTransformPoint(meshCollider.transform.position);
			stringBuilder.Append($" parent:{meshCollider.transform.parent.name},root:{meshCollider.transform.root.name},camerapos:{vector},enable:{meshCollider.enabled},activeInHierarchy={meshCollider.gameObject.activeInHierarchy},lossyScale:{meshCollider.transform.lossyScale},layer={meshCollider.gameObject.layer};");
			Mesh sharedMesh = meshCollider.sharedMesh;
			if (null == sharedMesh)
			{
				stringBuilder.Append(" no sharedMesh");
				continue;
			}
			int[] triangles = sharedMesh.triangles;
			int num = ((triangles != null) ? (triangles.Length / 3) : 0);
			stringBuilder.Append($" sharedMesh vertexCount:{sharedMesh.vertexCount},triangleCount:{num},bounds:{sharedMesh.bounds};");
		}
		return stringBuilder.ToString();
	}

	private void EventOnMainCameraCut(CinemachineBrain _1)
	{
		if (EventOnChangeLightDir != null)
		{
			EventOnChangeLightDir();
			EventOnChangeLightDir = null;
		}
	}

	private void SetCameraFar(SingleCamera _1, float _1)
	{
		_1?.SetVirtualCameraFar(_1);
	}

	public void SetSceneCameraFar(float _1)
	{
		if (SceneMapCamera != null)
		{
			SetCameraFar(SceneMapCamera, _1);
		}
	}

	public void SetBattleCameraFar(float _1)
	{
		if (m_battleCameraA != null)
		{
			SetCameraFar(m_battleCameraA, _1);
		}
		if (m_battleCameraB != null)
		{
			SetCameraFar(m_battleCameraB, _1);
		}
	}

	private void EventOnSetCameraFar(MapType _1)
	{
		if (RenderSettings.fog)
		{
			switch (_1)
			{
			case MapType.E_MAIN:
				SetSceneCameraFar(RenderSettings.fogEndDistance);
				break;
			case MapType.E_BATTLE:
				SetBattleCameraFar(Mathf.Max(RenderSettings.fogEndDistance, 60f));
				break;
			}
		}
	}

	private void EventOnSetScreenRadialBlurByTimeline(bool _1, Vector2 _1, float _1)
	{
		if (!(m_postEffectHandler == null))
		{
			m_postEffectHandler.UnitySceneRadialBlur(_1, _1, _1);
		}
	}

	private void EventOnSetScreenColorReverseByTimeline(bool _1, bool _1)
	{
		if (!(m_postEffectHandler == null))
		{
			m_postEffectHandler.UnitySceneColorReverse(_1, _1);
		}
	}

	private void Test()
	{
		if (Input.GetKeyDown(KeyCode.F4))
		{
			Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(1f, SceneOverlayType.Test);
		}
		if (Input.GetKeyDown(KeyCode.F5))
		{
			Singleton<BattleSceneManager>.Instance.EnableSceneOverlay(0.2f, 1f, 3f, 1f);
		}
		if (Input.GetKeyDown(KeyCode.F6))
		{
			Singleton<BattleSceneManager>.Instance.StartSceneOverlay(0.2f, 1f, SceneOverlayType.Test);
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			EventOnTouchTap(new Vector2(-1000f, -1000f));
		}
	}
}
