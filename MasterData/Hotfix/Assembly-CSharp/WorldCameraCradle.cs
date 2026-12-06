using System.Collections.Generic;
using Cinemachine;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

public class WorldCameraCradle : MonoBehaviour
{
	public delegate void Updator(float deltaTime);

	private class OccludedSceneParam
	{
		public Material[] materials;

		public Material[] sharedMaterials;

		public float cameraDistance;
	}

	private class OccludedModelParam
	{
		public float cameraDistance;
	}

	private const float CAMERAROT_BASE_PITCH = 50f;

	private const float CAMERAROT_BASE_YAW = 300f;

	public WorldCameraRouter active;

	public Character target;

	private int _minusCullingMask;

	private float _posSmooth;

	private float _rotSmooth;

	private float _smoothChangeTime;

	private float _manualLag;

	private float _manualLagSmooth;

	private float _manualLagTime;

	private float _lag;

	private float _lagVelocity;

	private Vector3 _lastActivePosition;

	private float _lastStillTime;

	private Dictionary<CommonModel, OccludedModelParam> _occlussionModel = new Dictionary<CommonModel, OccludedModelParam>();

	private Dictionary<CommonModel, OccludedModelParam> _occlussionModelLast = new Dictionary<CommonModel, OccludedModelParam>();

	private Dictionary<Renderer, OccludedSceneParam> _occlussionScene = new Dictionary<Renderer, OccludedSceneParam>();

	private Dictionary<Renderer, OccludedSceneParam> _occlussionSceneLast = new Dictionary<Renderer, OccludedSceneParam>();

	private int _occlusionCheckLayer;

	private Shader _replacedShader;

	private Vector3 _rawPos;

	private Vector3 _rawDir;

	private Vector2 _manualRotation;

	private List<int> _toggleState = new List<int>();

	private float _changeRouterSmoothTime;

	private VirtualCameraHolder _mainHolder;

	private VirtualCameraHolder _lastHolder;

	private bool _firstInSceneUpdate = true;

	public bool SkipMonsterOcclusionCheck;

	public float ManualLag => _manualLag;

	public float Lag => _lag;

	public Transform CameraCradle { get; private set; }

	public CinemachineBrain CmBrain { get; private set; }

	public Vector3 Position { get; private set; }

	public Quaternion Rotation { get; private set; }

	public Updator EnterOuterUpdate()
	{
		enabled = false;
		return OuterUpdate;
	}

	public void ExitOuterUpdate()
	{
		enabled = true;
	}

	public void ChangeManualRotation(Vector2 speedScale)
	{
		_manualRotation.x = 50f * speedScale.x;
		_manualRotation.y = 300f * speedScale.y;
	}

	public void ChangeRouter(int index, float posSmooth, float rotSmooth)
	{
		WorldCameraRouter[] currentWorldRouters = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldRouters;
		if (currentWorldRouters != null && index < currentWorldRouters.Length)
		{
			WorldCameraRouter router = currentWorldRouters[index];
			ChangeRouter(router, posSmooth, rotSmooth);
		}
	}

	public void ChangeRouter(WorldCameraRouter router, float posSmooth, float rotSmooth)
	{
		if (!(router != null) || !(active != router))
		{
			return;
		}
		bool flag = false;
		if (active != null)
		{
			router.SetModeChangeDelta(active.DeltaLag, 0f, active.DeltaRotateX, active.DeltaPosY, 0f);
			active.SetActive(active: false);
		}
		else
		{
			flag = true;
		}
		bool flag2 = active == null;
		active = router;
		active.SetActive(active: true);
		if (flag2)
		{
			Callback_CameraModeChange(GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaLag), 0f, GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaXRotate), GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaYOffset), 0f);
		}
		_posSmooth = posSmooth;
		_rotSmooth = rotSmooth;
		_changeRouterSmoothTime = Mathf.Max(posSmooth, rotSmooth);
		_lag = active.Lag;
		if (target != null)
		{
			if (flag)
			{
				_rawPos = target.Position;
				_rawDir = target.Rotation * Vector3.forward;
				_rawDir.y = 0f;
				Quaternion quaternion = Quaternion.Euler(active.rotation);
				Rotation = Quaternion.LookRotation(_rawDir) * quaternion;
				Position = _rawPos + active.GetOffset() - Rotation * Vector3.forward * active.Lag;
			}
			if (((MonoSingleton<VGMain>.Get().BootMode != VGMain.Mode.Dev_ActorPreview) & flag2) && active != null)
			{
				active.SetModeChangeDelta(0f, 0f, 0f, 0f, 0f);
			}
		}
	}

	public void ChangePath(int index)
	{
		if (active != null)
		{
			active.SetActivePath(index);
		}
	}

	public bool IsCameraStill(float checkTime)
	{
		if (active != null && target != null && target.ActiveModel.CachedTrans.position == _lastActivePosition)
		{
			return Time.realtimeSinceStartup - _lastStillTime > checkTime;
		}
		return false;
	}

	public Vector3 AxisToDirInWorld(Vector2 axis)
	{
		if (axis == Vector2.zero)
		{
			return Vector3.zero;
		}
		Vector3 vector = CameraCradle.TransformDirection(new Vector3(axis.x, 0f, axis.y));
		vector.y = 0f;
		return vector.normalized;
	}

	public void InitMainCameras()
	{
		Camera[] cameras = MonoSingleton<GameMain>.Get().Cameras;
		if (cameras == null)
		{
			return;
		}
		for (int i = 0; i < cameras.Length; i++)
		{
			Transform transform = cameras[i].transform;
			if (transform.parent != CameraCradle)
			{
				Misc.SetParent(transform, CameraCradle);
				cameras[i].cullingMask &= ~_minusCullingMask;
			}
		}
	}

	public void ResetCameraTransform(Vector3 pos, Quaternion rot)
	{
		Position = pos;
		Rotation = rot;
	}

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(Callback_WorldChangeTarget);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraLagChange>(Callback_WorldCameraLagChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSmoothPause>(Callback_WorldCameraSmoothPause);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraToggle>(Callback_WorldCameraToggle);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraModeChange>(Callback_CameraModeChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__SetPositionImmediate>(Callback_SetPositionImmediate);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__ActivateStartRouter>(Callback_ActivateStartRouter);
		_minusCullingMask = LayerMask.GetMask("CustomUI", "CustomFrontUI", "UI", "NaniUI", "UICharacter", "UIScene");
		_occlusionCheckLayer = LayerMask.GetMask("Scene0", "Scene1", "Character0", "Character1", "CharacterSpecial");
		CameraCradle = new GameObject("CameraCradle").transform;
		Misc.SetLayer(CameraCradle.gameObject, 15);
		Misc.SetParent(CameraCradle, transform, keepLayer: true);
		CameraCradle.parent = null;
		SmoothTransform.Enable(CameraCradle, value: false);
		_rawPos = Vector3.zero;
		_rawDir = Vector3.forward;
		Position = CameraCradle.position;
		Rotation = CameraCradle.rotation;
		InitMainCameras();
		CmBrain = CameraCradle.gameObject.AddComponent<CinemachineBrain>();
		CinemachineBlenderSettings cinemachineBlenderSettings = Singleton<AssetsManager>.Get().Load<CinemachineBlenderSettings>("CinemachineBlend/CommonBlends");
		if (cinemachineBlenderSettings != null)
		{
			CmBrain.m_CustomBlends = Object.Instantiate(cinemachineBlenderSettings);
		}
		_replacedShader = Shader.Find("VN/Unlit/TransparentDiffuse");
		if (_replacedShader == null)
		{
			Debug.LogError("Lack of Replace shader");
		}
	}

	public void InitMainVC()
	{
		if (_mainHolder == null)
		{
			SwitchVC();
			_mainHolder?.Off();
		}
	}

	private void LateUpdate()
	{
		Tick(Time.deltaTime);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(Callback_WorldChangeTarget);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraLagChange>(Callback_WorldCameraLagChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSmoothPause>(Callback_WorldCameraSmoothPause);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraToggle>(Callback_WorldCameraToggle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraModeChange>(Callback_CameraModeChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__SetPositionImmediate>(Callback_SetPositionImmediate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__ActivateStartRouter>(Callback_ActivateStartRouter);
	}

	private void OuterUpdate(float deltaTime)
	{
		if (!enabled)
		{
			Tick(deltaTime);
		}
	}

	public void SwitchOn(VirtualCameraHolder vcam)
	{
		VirtualCameraHolder vCHolder = CmBrain.ActiveVirtualCamera.GetVCHolder();
		if (vCHolder != null && !vCHolder.noOff)
		{
			vCHolder.Off();
			_lastHolder = vCHolder;
		}
		vcam.On();
	}

	public void SwitchOff(VirtualCameraHolder vcam)
	{
		vcam.Off();
		if (_lastHolder != null)
		{
			_lastHolder.On();
		}
		else
		{
			_mainHolder?.On();
		}
		_lastHolder = null;
	}

	public void SwitchVC(GameObject router = null, string vcName = "MainVC")
	{
		if (router == null)
		{
			Transform transform = MonoSingleton<VGMain>.Get()?.GameScenePrefab;
			if (transform?.gameObject == null)
			{
				Debug.LogError("No sceneNode");
				return;
			}
			router = transform.gameObject;
		}
		VirtualCameraHolder componentInChildren = router.transform.GetComponentInChildren<VirtualCameraHolder>();
		if (componentInChildren == null)
		{
			Debug.LogError("No VirtualCameraHolder");
			return;
		}
		CinemachineVirtualCamera componentInChildren2 = componentInChildren.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren2 == null)
		{
			Debug.LogError("No CinemachineVirtualCamera");
			return;
		}
		componentInChildren2.name = vcName;
		if (vcName == "MainVC")
		{
			_mainHolder = componentInChildren;
		}
		SwitchOn(componentInChildren);
	}

	public void ChangeBlendTime(string from, string to, float time)
	{
		CinemachineBlenderSettings.CustomBlend[] customBlends = CmBrain.m_CustomBlends.m_CustomBlends;
		for (int i = 0; i < customBlends.Length; i++)
		{
			CinemachineBlenderSettings.CustomBlend customBlend = customBlends[i];
			if (customBlend.m_From == from && customBlend.m_To == to)
			{
				customBlend.m_Blend.m_Time = time;
				customBlends[i] = customBlend;
				break;
			}
		}
	}

	private void Tick(float deltaTime)
	{
		if (CmBrain.ActiveVirtualCamera != null)
		{
			InitMainVC();
			CmBrain.ActiveVirtualCamera.GetVCHolder()?.Tick(deltaTime);
		}
		CheckOcclusion();
	}

	private void CheckOcclusion()
	{
		if (target == null || Camera.main == null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		float num = 1f;
		for (int i = 0; i < 5; i++)
		{
			Vector3 vector = Vector3.zero;
			switch (i)
			{
			case 1:
				vector = target.transform.forward * num;
				break;
			case 2:
				vector = -target.transform.forward * num;
				break;
			case 3:
				vector = target.transform.right * num;
				break;
			case 4:
				vector = -target.transform.right * num;
				break;
			}
			Vector3 vector2 = target.Position + vector + new Vector3(0f, 1.6f, 0f);
			Vector3 position = Camera.main.transform.position;
			float maxDistance = Vector3.Distance(position, vector2);
			RaycastHit[] array = Physics.RaycastAll(new Ray(vector2, position - vector2), maxDistance, _occlusionCheckLayer);
			for (int j = 0; j < array.Length; j++)
			{
				if (!list.Contains(array[j].collider.gameObject))
				{
					list.Add(array[j].collider.gameObject);
				}
			}
		}
		Misc.Swap(ref _occlussionModel, ref _occlussionModelLast);
		Misc.Swap(ref _occlussionScene, ref _occlussionSceneLast);
		Vector3 position2 = Camera.main.transform.position;
		Vector3 forward = Camera.main.transform.forward;
		forward.y = 0f;
		for (int k = 0; k < list.Count; k++)
		{
			GameObject gameObject = list.get_Item(k);
			CommonModel component = gameObject.GetComponent<CommonModel>();
			if (component == target.ActiveModel)
			{
				continue;
			}
			if (component != null)
			{
				if (SkipMonsterOcclusionCheck)
				{
					continue;
				}
				Vector3 position3 = gameObject.transform.position;
				if (!component.GetComponentInParent<Character>().Trait.Check(TagEnum.Ally))
				{
					if (CmBrain.ActiveVirtualCamera?.GetVCHolder() is VirtualCameraHolderCloseup)
					{
						continue;
					}
					float num2 = Vector3.Distance(position3, position2);
					float num3 = Vector3.Distance(target.Position, position2);
					if (num2 > num3)
					{
						continue;
					}
				}
				if (_occlussionModelLast.TryGetValue(component, out var value))
				{
					_occlussionModel.set_Item(component, value);
					_occlussionModelLast.Remove(component);
				}
				else
				{
					value = new OccludedModelParam();
					_occlussionModel.set_Item(component, value);
				}
				float cameraDistance = Vector3.Dot(position3 - position2, forward);
				value.cameraDistance = cameraDistance;
				continue;
			}
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (_occlussionScene.TryGetValue(renderer, out var value2))
				{
					continue;
				}
				if (_occlussionSceneLast.TryGetValue(renderer, out value2))
				{
					_occlussionScene.set_Item(renderer, value2);
					_occlussionSceneLast.Remove(renderer);
					continue;
				}
				value2 = new OccludedSceneParam
				{
					sharedMaterials = renderer.sharedMaterials,
					materials = renderer.materials
				};
				Material[] materials = value2.materials;
				foreach (Material material in materials)
				{
					Texture mainTexture = material.mainTexture;
					material.shader = _replacedShader;
					if (material.mainTexture != mainTexture)
					{
						material.mainTexture = mainTexture;
					}
				}
				_occlussionScene.set_Item(renderer, value2);
			}
		}
		if (_occlussionModelLast.Count > 0)
		{
			foreach (KeyValuePair<CommonModel, OccludedModelParam> item in _occlussionModelLast)
			{
				if (item.Key != null)
				{
					item.Key.RemoveRenderingLayerMask(RenderingLayerMask.Fade);
					item.Key.AddRenderingLayerMask(RenderingLayerMask.Base);
					item.Key.ResetMatProperty("_FadeCameraDistance");
				}
			}
			_occlussionModelLast.Clear();
		}
		if (_occlussionSceneLast.Count > 0)
		{
			foreach (KeyValuePair<Renderer, OccludedSceneParam> item2 in _occlussionSceneLast)
			{
				if (item2.Key != null)
				{
					item2.Key.materials = item2.Value.sharedMaterials;
				}
			}
			_occlussionSceneLast.Clear();
		}
		foreach (KeyValuePair<Renderer, OccludedSceneParam> item3 in _occlussionScene)
		{
			Material[] materials = item3.Value.materials;
			foreach (Material obj in materials)
			{
				Color color = obj.color;
				color.a = 0.04f;
				obj.color = color;
			}
		}
		foreach (KeyValuePair<CommonModel, OccludedModelParam> item4 in _occlussionModel)
		{
			if (item4.Key != null)
			{
				item4.Key.RemoveRenderingLayerMask(RenderingLayerMask.Base);
				item4.Key.AddRenderingLayerMask(RenderingLayerMask.Fade);
				item4.Key.SetMatProperty("_FadeCameraDistance", item4.Value.cameraDistance);
			}
		}
	}

	private void Callback_WorldChangeTarget(Character character)
	{
		target = character;
	}

	private void Callback_WorldCameraLagChange(float lagChange, float lagChangeSmooth, float lagChangeTime)
	{
		_manualLag = lagChange;
		_manualLagSmooth = lagChangeSmooth;
		_manualLagTime = lagChangeTime;
		if (lagChangeTime <= 0f)
		{
			_posSmooth = 0f;
			_rotSmooth = 0f;
		}
	}

	private void Callback_WorldCameraSmoothPause(float time)
	{
		_smoothChangeTime = time;
	}

	private void Callback_WorldCameraToggle(bool value, Object instigator)
	{
		if (instigator == null)
		{
			_toggleState.Clear();
			if (CameraCradle != null)
			{
				CameraCradle.gameObject.SetActive(value);
			}
			return;
		}
		if (!value)
		{
			if (!_toggleState.Contains(instigator.GetHashCode()))
			{
				_toggleState.Add(instigator.GetHashCode());
			}
		}
		else
		{
			_toggleState.Remove(instigator.GetHashCode());
		}
		if (!value && _toggleState.Count == 1)
		{
			if (CameraCradle != null)
			{
				CameraCradle.gameObject.SetActive(value: false);
			}
		}
		else if (value && _toggleState.Count == 0 && CameraCradle != null)
		{
			CameraCradle.gameObject.SetActive(value: true);
		}
	}

	private void Callback_CameraModeChange(float lagTo, float lagSmooth, float rotateXTo, float posYTo, float fixSmooth)
	{
		if (active != null)
		{
			active.SetModeChangeDelta(lagTo, lagSmooth, rotateXTo, posYTo, fixSmooth);
		}
	}

	private void Callback_SetPositionImmediate()
	{
		_firstInSceneUpdate = true;
	}

	private void Callback_ActivateStartRouter(Vector3 startPos, Quaternion startRot)
	{
		if (CameraCradle != null)
		{
			CameraCradle.position = startPos;
			CameraCradle.rotation = startRot;
		}
	}
}
