using System;
using System.Globalization;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.InputSystem;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMallCommonModel : UIModule, IUpdateSystem
{
	protected int m_unitId;

	protected int m_bgId;

	protected string m_Path;

	protected bool m_IsCameraLeft;

	protected LuaTable m_entity;

	protected GameObject m_CharGo;

	protected GameObject m_SceneGo;

	protected LoadComponent loader;

	protected Transform cameraRoot;

	protected Transform modelRoot;

	protected bool isFirstOpen;

	protected bool isNeedPlayFx;

	protected bool isModelChange;

	protected CancellationTokenSource m_CameraTransitionCts;

	protected float m_CameraTransitionDuration = 0.3f;

	protected const int DEFAULT_MODEL_ID = 200181;

	protected HeroClothingInfos info;

	protected bool m_isHide;

	protected bool m_isInit;

	protected bool m_IsOpenCutin;

	protected bool m_initFlag;

	protected Action m_callback;

	protected TDPetSkin m_skinCfg;

	protected TDVehicle m_vehivleCfg;

	protected Vector3 m_InitialCameraLocalPos;

	protected float m_CurrentForwardOffset;

	protected float m_CurrentYOffset;

	protected const float MobilePinchMutilply = 3f;

	protected Vector2 m_LastFramePos;

	protected Vector2 m_CurrentFramePos;

	protected Vector2 m_FrameDelta;

	private InputAction rightStickAction;

	private InputAction leftTriggerAction;

	private InputAction rightTriggerAction;

	private bool isEnabled;

	private const float gamepadCameraRotateSpeed = -3.75f;

	private const float gamepadCameraMoveSpeed = 2.5f;

	private const float gamepadCameraScaleSpeed = 0.08f;

	private const string Common_RStickMove = "Common_RStickMove";

	private const string GamepadUI_L2 = "GamepadUI_L2";

	private const string GamepadUI_R2 = "GamepadUI_R2";

	public override void Created()
	{
	}

	public override void OnHide()
	{
		base.OnHide();
		Clear();
		m_isHide = true;
	}

	public virtual void InitScene(TDPetSkin skinCfg, HeroClothingInfos inInfo, Action callback = null, int bgId = 1, int specialColor = 0, bool isFlash = false)
	{
	}

	public virtual void InitScene(TDVehicle vehicleCfg, HeroClothingInfos inInfo, Action callback = null, int bgId = 1, int specialColor = 0, bool isFlash = false)
	{
	}

	protected void EnableTouch()
	{
		ScreenTouch.On_DragStart -= ScreenTouchOn_DragStart;
		ScreenTouch.On_DragStart += ScreenTouchOn_DragStart;
		ScreenTouch.On_Drag -= ScreenTouchOn_DragUpdate;
		ScreenTouch.On_Drag += ScreenTouchOn_DragUpdate;
		ScreenTouch.On_DragEnd -= ScreenTouchOn_DragEnd;
		ScreenTouch.On_DragEnd += ScreenTouchOn_DragEnd;
		ScreenTouch.On_Pinch -= ScreenTouchOn_Pinch;
		ScreenTouch.On_Pinch += ScreenTouchOn_Pinch;
	}

	protected void DisableTouch()
	{
		ScreenTouch.On_DragStart -= ScreenTouchOn_DragStart;
		ScreenTouch.On_Drag -= ScreenTouchOn_DragUpdate;
		ScreenTouch.On_DragEnd -= ScreenTouchOn_DragEnd;
		ScreenTouch.On_Pinch -= ScreenTouchOn_Pinch;
	}

	private void ScreenTouchOn_Pinch(Gesture gesture)
	{
		if (!(cameraRoot == null))
		{
			float num = gesture.deltaPinch;
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				float num2 = Mathf.Max(1f, Mathf.Min(Screen.width, Screen.height));
				num /= num2;
				num *= 3f;
			}
			m_CurrentForwardOffset -= num * info.pinchSpeed;
			m_CurrentForwardOffset = Mathf.Clamp(m_CurrentForwardOffset, info.minDistance, info.maxDistance);
			ClampCameraPos();
		}
	}

	private void ClampCameraPos()
	{
		if (!(cameraRoot == null))
		{
			float t = Mathf.InverseLerp(info.minDistance, info.maxDistance, m_CurrentForwardOffset);
			float num = Mathf.Lerp(info.nearRangeY, info.farRangeY, t);
			m_CurrentYOffset = Mathf.Clamp(m_CurrentYOffset, 0f - num, num);
			Vector3 vector = m_InitialCameraLocalPos - m_CharGo.transform.position;
			float num2 = (vector.z + m_CurrentForwardOffset) / vector.z;
			float x = (0f - vector.x) * (1f - num2);
			cameraRoot.position = m_InitialCameraLocalPos + new Vector3(x, m_CurrentYOffset, m_CurrentForwardOffset);
		}
	}

	private void ScreenTouchOn_DragStart(Gesture gesture)
	{
		m_LastFramePos = gesture.position;
		m_CurrentFramePos = m_LastFramePos;
		m_FrameDelta = Vector2.zero;
	}

	private void ScreenTouchOn_DragUpdate(Gesture gesture)
	{
		m_CurrentFramePos = gesture.position;
		m_FrameDelta = m_CurrentFramePos - m_LastFramePos;
		if (m_CharGo != null)
		{
			m_CharGo.transform.Rotate(0f, (0f - m_FrameDelta.x) * info.rotateSpeed, 0f);
		}
		if (cameraRoot != null)
		{
			m_CurrentYOffset += (0f - m_FrameDelta.y) * info.cameraMoveSpeed;
			ClampCameraPos();
		}
		m_LastFramePos = m_CurrentFramePos;
	}

	private void ScreenTouchOn_DragEnd(Gesture gesture)
	{
		m_FrameDelta = Vector2.zero;
		m_LastFramePos = Vector2.zero;
		m_CurrentFramePos = Vector2.zero;
	}

	public void ShowModel(bool bShow)
	{
		if (m_CharGo != null)
		{
			m_CharGo.SetActive(bShow);
		}
	}

	public void ChangeBg(int bgId)
	{
		m_bgId = bgId;
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(bgId);
		string path = data.sceneResource;
		if (!string.IsNullOrEmpty(data.mobileSceneResource) && AppConfigManager.IsMobilePlatform)
		{
			path = data.mobileSceneResource;
		}
		LoadBg(path).Forget();
	}

	public virtual void ChangePetModel(int skinId = 200181, int specialColor = 0, bool isFlash = false, bool needPlayFx = true)
	{
	}

	public void ChangeCameraLeft(bool isLeft)
	{
		m_IsCameraLeft = isLeft;
		m_CameraTransitionCts?.Cancel();
		m_CameraTransitionCts?.Dispose();
		m_CameraTransitionCts = new CancellationTokenSource();
		SetupCameraWithTransition(m_CameraTransitionCts.Token).Forget();
	}

	private async UniTask LoadBg(string path)
	{
		if (m_Path == path && m_SceneGo != null)
		{
			return;
		}
		m_Path = path;
		Transform rootNode = LuaUtility.GetRootNode();
		GameObject gameObject = await loader.LoadAsync(path, rootNode, defaulActive: false, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		if (gameObject == null)
		{
			return;
		}
		if (m_Path != path)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		if (m_SceneGo != null)
		{
			UnityEngine.Object.Destroy(m_SceneGo);
		}
		m_SceneGo = gameObject;
		TrySetup();
	}

	private void SetupCamera()
	{
		m_CameraTransitionCts?.Cancel();
		m_CameraTransitionCts?.Dispose();
		m_CameraTransitionCts = null;
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_bgId);
		string s = (m_IsCameraLeft ? data.skinCameraLeft : data.skinCameraCenter);
		Vector3[] array = ParseVectors(s);
		cameraRoot.transform.localPosition = array[0];
		cameraRoot.transform.rotation = Quaternion.Euler(array[1]);
		m_InitialCameraLocalPos = cameraRoot.position;
		m_CurrentForwardOffset = 0f;
		m_CurrentYOffset = 0f;
	}

	private async UniTask SetupCameraWithTransition(CancellationToken token)
	{
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_bgId);
		string s = (m_IsCameraLeft ? data.skinCameraLeft : data.skinCameraCenter);
		Vector3[] array = ParseVectors(s);
		Vector3 startPos = cameraRoot.transform.localPosition;
		Quaternion startRot = cameraRoot.transform.rotation;
		Vector3 targetPos = array[0];
		Quaternion targetRot = Quaternion.Euler(array[1]);
		float elapsed = 0f;
		while (elapsed < m_CameraTransitionDuration)
		{
			if (token.IsCancellationRequested)
			{
				return;
			}
			float t = elapsed / m_CameraTransitionDuration;
			cameraRoot.transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
			cameraRoot.transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
			elapsed += Time.deltaTime;
			await UniTask.Yield();
		}
		if (!token.IsCancellationRequested)
		{
			cameraRoot.transform.localPosition = targetPos;
			cameraRoot.transform.rotation = targetRot;
			m_InitialCameraLocalPos = cameraRoot.position;
			m_CurrentForwardOffset = 0f;
			m_CurrentYOffset = 0f;
		}
	}

	public void TrySetup()
	{
		if (!(m_SceneGo == null) && !(m_CharGo == null))
		{
			m_SceneGo.SetActive(value: true);
			m_CharGo.SetActive(value: true);
			cameraRoot = m_SceneGo.transform.FindInChildren("camera", includeHidden: true);
			modelRoot = m_SceneGo.transform.FindInChildren("point_charactor", includeHidden: true);
			SetupCamera();
			SetUpPet();
			SetUpVehicle();
			if (isNeedPlayFx)
			{
				PlayFx();
				isNeedPlayFx = false;
			}
			if (m_IsOpenCutin)
			{
				UIManager.CloseCutin(10);
				m_IsOpenCutin = false;
			}
			m_callback?.Invoke();
		}
	}

	protected virtual void SetUpPet()
	{
	}

	protected virtual void SetUpVehicle()
	{
	}

	private Vector3[] ParseVectors(string s)
	{
		string[] array = s.Split('|');
		Vector3[] array2 = new Vector3[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split('#');
			array2[i] = new Vector3(float.Parse(array3[0], CultureInfo.InvariantCulture), float.Parse(array3[1], CultureInfo.InvariantCulture), float.Parse(array3[2], CultureInfo.InvariantCulture));
		}
		return array2;
	}

	private void PlayFx()
	{
	}

	protected virtual void PlayAction()
	{
	}

	public override void Destroy()
	{
		Clear();
		UISceneManager.SetSceneVisible();
		base.Destroy();
	}

	private void Clear()
	{
		if (m_entity != null)
		{
			m_entity.Get<LuaFunction>("clearAnim")?.Action(m_entity);
		}
		if (m_CharGo != null)
		{
			UnityEngine.Object.Destroy(m_CharGo);
			m_CharGo = null;
		}
		if (m_SceneGo != null)
		{
			UnityEngine.Object.Destroy(m_SceneGo);
			m_SceneGo = null;
		}
		if (m_IsOpenCutin)
		{
			UIManager.CloseCutin(10);
			m_IsOpenCutin = false;
		}
		DisableTouch();
		DisableGamepad();
	}

	public void OnUpdate(float time)
	{
		UpdateGamepad();
	}

	protected void InitGamepad()
	{
		InputActionAsset actions = InputManager.PlayerInput.actions;
		if (!(actions == null))
		{
			InputActionMap inputActionMap = actions.FindActionMap("GamepadUI");
			if (inputActionMap != null)
			{
				rightStickAction = inputActionMap.FindAction("Common_RStickMove");
				leftTriggerAction = inputActionMap.FindAction("GamepadUI_L2");
				rightTriggerAction = inputActionMap.FindAction("GamepadUI_R2");
			}
		}
	}

	public void EnableGamepad()
	{
		if (!isEnabled)
		{
			isEnabled = true;
		}
	}

	public void DisableGamepad()
	{
		if (isEnabled)
		{
			isEnabled = false;
		}
	}

	private void UpdateGamepad()
	{
		if (!isEnabled)
		{
			return;
		}
		Vector2 vector = rightStickAction?.ReadValue<Vector2>() ?? Vector2.zero;
		float num = leftTriggerAction?.ReadValue<float>() ?? 0f;
		float num2 = rightTriggerAction?.ReadValue<float>() ?? 0f;
		if (Mathf.Abs(vector.x) > 0f || Mathf.Abs(vector.y) > 0f)
		{
			if (Mathf.Abs(vector.x) > Mathf.Abs(vector.y))
			{
				if (m_CharGo != null && info != null)
				{
					m_CharGo.transform.Rotate(0f, vector.x * -3.75f * info.rotateSpeed, 0f);
				}
			}
			else if (cameraRoot != null && info != null)
			{
				m_CurrentYOffset += vector.y * info.cameraMoveSpeed * 2.5f;
				ClampCameraPos();
			}
		}
		if (Mathf.Abs(num - num2) > 0f && cameraRoot != null && info != null)
		{
			m_CurrentForwardOffset += (num - num2) * 0.08f;
			m_CurrentForwardOffset = Mathf.Clamp(m_CurrentForwardOffset, info.minDistance, info.maxDistance);
			ClampCameraPos();
		}
	}
}
