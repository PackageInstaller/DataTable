using System;
using System.Collections.Generic;
using System.Globalization;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

public class ModelPlayerFashionModel : UIModule, IUpdateSystem
{
	private const float MobilePinchMutilply = 3f;

	private const int GenderSwitchEmptyFrames = 4;

	private int m_bgId;

	private int m_clothingItemId = -1;

	private int m_mallClothingSceneId;

	private string m_Path;

	private bool m_IsCameraLeft;

	private GameObject m_SceneGo;

	private GameObject m_PreviousShopSceneGo;

	private LoadComponent m_loader;

	private Transform m_CameraRoot;

	private Transform m_ModelRoot;

	private LPrefabContainer m_heroMain;

	private ModelControl m_modelCtrl;

	private AvatarController m_avatarCtrl;

	private PlayableAnimator m_avatarAnim;

	private bool m_isUsingDefaultAvatarData;

	private GameObject m_CharGo;

	protected Action m_callback;

	private HeroClothingInfos m_info;

	private Vector3 m_InitialCameraLocalPos;

	private float m_CurrentForwardOffset;

	private float m_CurrentYOffset;

	private Vector2 m_LastFramePos;

	private Vector2 m_CurrentFramePos;

	private Vector2 m_FrameDelta;

	private bool m_uiOverlayMode;

	private bool m_blockOverlayUiClick;

	private bool m_isInit;

	private bool m_isHide;

	private bool m_IsOpenCutin;

	private int m_loadGeneration;

	private int m_genderSwitchGeneration;

	private bool m_isSwitchingGender;

	private const float OverlayClickMoveThresholdSq = 100f;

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

	public int CurrentSex { get; private set; }

	public bool IsSwitchingGender => m_isSwitchingGender;

	public override void Created()
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_isInit && m_isHide)
		{
			m_isHide = false;
			m_IsCameraLeft = true;
			ResetCameraInteractionState();
			UISceneManager.SetSceneVisible();
			UIManager.OpenCutin(1, 10);
			m_IsOpenCutin = true;
			ChangeBg(m_bgId);
			EnableTouch();
			EnableGamepad();
		}
		else
		{
			UISceneManager.SetSceneVisible();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_isInit)
		{
			m_isHide = true;
			Clear();
		}
	}

	public bool TryConsumeOverlayUiClick()
	{
		if (!m_blockOverlayUiClick)
		{
			return false;
		}
		m_blockOverlayUiClick = false;
		return true;
	}

	public void SetUiOverlayMode(bool uiOverlayVisible)
	{
		if (m_uiOverlayMode != uiOverlayVisible)
		{
			m_uiOverlayMode = uiOverlayVisible;
			DisableTouch();
			EnableTouch();
		}
	}

	public void InitPreview(int clothingItemId, int sex, HeroClothingInfos info, int mallClothingSceneId, LPrefabContainer heroMain, Action callback = null)
	{
		m_loader = AddComponent<LoadComponent>();
		m_clothingItemId = clothingItemId;
		CurrentSex = sex;
		m_info = info;
		m_mallClothingSceneId = mallClothingSceneId;
		m_heroMain = heroMain;
		m_isUsingDefaultAvatarData = true;
		m_IsCameraLeft = true;
		m_callback = callback;
		UISceneManager.SetSceneVisible();
		EnableTouch();
		InitGamepad();
		EnableGamepad();
		InitScene();
		m_isInit = true;
	}

	public void SwitchGender()
	{
		if (!m_isSwitchingGender && !(m_heroMain == null) && m_clothingItemId >= 0)
		{
			m_isSwitchingGender = true;
			CurrentSex = ((CurrentSex != 1) ? 1 : 2);
			SwitchGenderAsync().Forget();
		}
	}

	private async UniTaskVoid SwitchGenderAsync()
	{
		int generation = ++m_genderSwitchGeneration;
		try
		{
			UnloadPreviewAvatar();
			await UniTask.DelayFrame(4);
			if (generation == m_genderSwitchGeneration && IsPreviewActive())
			{
				LoadPreviewAvatar();
				ResetCameraInteractionState();
			}
		}
		finally
		{
			if (generation == m_genderSwitchGeneration)
			{
				m_isSwitchingGender = false;
			}
		}
	}

	public void ToggleAvatarDataSource()
	{
		if (!(m_heroMain == null) && m_clothingItemId >= 0)
		{
			m_isUsingDefaultAvatarData = !m_isUsingDefaultAvatarData;
			PlayerFashionPreviewAvatarHelper.ChangePreviewDefaultState(m_avatarCtrl, m_isUsingDefaultAvatarData, m_clothingItemId);
		}
	}

	public void ResetModelRotation()
	{
		GameObject chaModel = GetChaModel();
		if (!(chaModel == null))
		{
			chaModel.transform.localRotation = Quaternion.identity;
			ResetCameraInteractionState();
		}
	}

	private void ResetCameraInteractionState()
	{
		m_CurrentForwardOffset = 0f;
		m_CurrentYOffset = 0f;
		if (m_CameraRoot != null)
		{
			SetupCamera();
		}
	}

	private bool IsPreviewActive()
	{
		if (m_isInit && !m_isHide)
		{
			return m_heroMain != null;
		}
		return false;
	}

	private void ReloadPreviewAvatar()
	{
		if (IsPreviewActive() && !m_isSwitchingGender)
		{
			UnloadPreviewAvatar();
			if (IsPreviewActive())
			{
				LoadPreviewAvatar();
			}
		}
	}

	private void UnloadPreviewAvatar()
	{
		ReleaseAvatarResources();
		ResetHeroPrefabContainer();
	}

	private void LoadPreviewAvatar()
	{
		if (!IsPreviewActive())
		{
			return;
		}
		m_avatarCtrl = PlayerFashionPreviewAvatarHelper.LoadWithPrefabContainer(m_heroMain, (EPlayerSexType)CurrentSex, m_clothingItemId, m_isUsingDefaultAvatarData);
		if (!IsPreviewActive())
		{
			return;
		}
		m_modelCtrl = ((m_heroMain.prefab != null) ? m_heroMain.prefab.GetComponent<ModelControl>() : null);
		if (m_modelCtrl == null)
		{
			MJLog.LogError("ModelPlayerFashionModel: ModelControl 缺失", ELogModule.UIMgr);
			m_CharGo = null;
			return;
		}
		BiologyAvatar component = m_modelCtrl.transform.GetChild(0).GetComponent<BiologyAvatar>();
		if (component != null)
		{
			component.magicaClothActive = false;
			component.UsePreviewLevel(EntityManager.GetUIEntityLodLevel(EUIEntityEntranceType.FashionBuy), isOffset: false);
			component.Init();
			m_avatarAnim = component.GetComponent<PlayableAnimator>();
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_clothingItemId);
			if (data != null)
			{
				List<float> list = ((CurrentSex == 1) ? data.blend_weight_boy : data.blend_weight_girl);
				List<float> list2 = ((CurrentSex == 1) ? data.local_inertia_boy : data.local_inertia_girl);
				if (list.Count >= 4 && list2.Count >= 4)
				{
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Cloth, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(0));
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Hair, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(1));
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Tail, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(2));
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Breast, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(3));
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Cloth, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(0));
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Hair, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(1));
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Tail, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(2));
					component.SetMagicaClothParam_OnlyUI(EMagicClothType.Breast, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(3));
					component.magicaClothActive = true;
				}
			}
		}
		m_modelCtrl.transform.localPosition = Vector3.zero;
		m_modelCtrl.transform.localRotation = Quaternion.identity;
		m_modelCtrl.transform.localScale = Vector3.one;
		m_CharGo = GetChaModel();
		if (m_CharGo != null && m_ModelRoot != null)
		{
			m_CharGo.transform.SetParent(m_ModelRoot, worldPositionStays: false);
			m_CharGo.transform.localPosition = Vector3.zero;
			m_CharGo.transform.localRotation = Quaternion.identity;
			m_CharGo.transform.localScale = Vector3.one;
		}
		m_callback?.Invoke();
	}

	private GameObject GetChaModel()
	{
		if (!(m_modelCtrl != null))
		{
			return null;
		}
		return m_modelCtrl.gameObject;
	}

	public void SetupMallParams()
	{
		if (!(m_CharGo == null))
		{
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_clothingItemId);
			Vector3 localPosition = Vector3.zero;
			if (data.unitPositionGet.Count > 2)
			{
				localPosition = new Vector3(data.unitPositionGet.get_Item(0), data.unitPositionGet.get_Item(1), data.unitPositionGet.get_Item(2));
			}
			m_CharGo.transform.localPosition = localPosition;
			Quaternion localRotation = Quaternion.identity;
			if (data.unitRotationGet.Count > 2)
			{
				localRotation = Quaternion.Euler(data.unitRotationGet.get_Item(0), data.unitRotationGet.get_Item(1), data.unitRotationGet.get_Item(2));
			}
			m_CharGo.transform.localRotation = localRotation;
			Vector3 localScale = Vector3.one;
			if (data.unitScale > 0)
			{
				localScale = Vector3.one * data.unitScale / 10000f;
			}
			m_CharGo.transform.localScale = localScale;
		}
	}

	private void RefreshAvatarAfterSceneAttach()
	{
		if (IsPreviewActive() && !(m_ModelRoot == null))
		{
			ReloadPreviewAvatar();
			if (m_CameraRoot != null)
			{
				SetupCamera();
			}
		}
	}

	private void InitScene()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDClothingWardrobeScene> item in TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance())
		{
			list.Add(item.Key);
		}
		list.Sort((int a, int b) => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(a).clothingOrder - TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(b).clothingOrder);
		if (list.Count == 0)
		{
			return;
		}
		int id = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(list.get_Item(0)).id;
		m_bgId = id;
		TDClothingWardrobeSceneTable instance = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance();
		if (m_mallClothingSceneId > 0 && instance.HasKey(m_mallClothingSceneId))
		{
			string text = PickClothingWardrobeScenePrefabPath(TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_mallClothingSceneId));
			if (!string.IsNullOrEmpty(text))
			{
				m_bgId = m_mallClothingSceneId;
				LoadBg(text).Forget();
				return;
			}
		}
		ChangeBg(m_bgId);
	}

	private void ChangeBg(int bgId)
	{
		m_bgId = bgId;
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(bgId);
		string text = PickClothingWardrobeScenePrefabPath(data);
		if (string.IsNullOrEmpty(text))
		{
			text = data.sceneResource;
		}
		if (!string.IsNullOrEmpty(text))
		{
			LoadBg(text).Forget();
		}
	}

	private static string PickClothingWardrobeScenePrefabPath(TDClothingWardrobeScene sceneCfg)
	{
		string text;
		if (AppConfigManager.IsMobilePlatform)
		{
			text = (string.IsNullOrEmpty(sceneCfg.mobileSceneResource) ? sceneCfg.sceneResource : sceneCfg.mobileSceneResource);
		}
		else
		{
			text = sceneCfg.sceneResource;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = (AppConfigManager.IsMobilePlatform ? sceneCfg.sceneResource : sceneCfg.mobileSceneResource);
		}
		return text;
	}

	private async UniTask LoadBg(string path)
	{
		if (m_Path == path)
		{
			return;
		}
		m_Path = path;
		int generation = m_loadGeneration;
		Transform rootNode = LuaUtility.GetRootNode();
		GameObject gameObject = await m_loader.LoadAsync(path, rootNode, defaulActive: false, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		if (!(gameObject == null))
		{
			if (!IsLoadStillValid(generation, path))
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			DisposeScene();
			m_SceneGo = gameObject;
			TrySetupScene();
		}
	}

	private bool IsLoadStillValid(int generation, string path)
	{
		if (generation == m_loadGeneration && m_Path == path)
		{
			return IsPreviewActive();
		}
		return false;
	}

	private void TrySetupScene()
	{
		if (!IsPreviewActive() || m_SceneGo == null)
		{
			return;
		}
		HidePreviousShopScene();
		UISceneManager.SetSceneVisible();
		m_SceneGo.SetActive(value: true);
		m_CameraRoot = m_SceneGo.transform.FindInChildren("camera", includeHidden: true);
		m_ModelRoot = m_SceneGo.transform.FindInChildren("point_charactor", includeHidden: true);
		if (m_CameraRoot == null || m_ModelRoot == null)
		{
			MJLog.LogError("ModelPlayerFashionModel: 试衣间场景缺少 camera 或 point_charactor", ELogModule.UIMgr);
			return;
		}
		SetupCamera();
		UpdateModelPos();
		if (m_IsOpenCutin)
		{
			UIManager.CloseCutin(10);
			m_IsOpenCutin = false;
		}
		else
		{
			UIManager.CloseCutin();
		}
	}

	private void UpdateModelPos()
	{
		if (!(m_ModelRoot == null))
		{
			RefreshAvatarAfterSceneAttach();
		}
	}

	private void SetupCamera()
	{
		if (!(m_CameraRoot == null))
		{
			TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_bgId);
			Vector3[] array = ParseVectors(m_IsCameraLeft ? data.skinCameraLeft : data.skinCameraCenter);
			m_CameraRoot.transform.localPosition = array[0];
			m_CameraRoot.transform.rotation = Quaternion.Euler(array[1]);
			m_InitialCameraLocalPos = m_CameraRoot.position;
			m_CurrentForwardOffset = 0f;
			m_CurrentYOffset = 0f;
		}
	}

	private static Vector3[] ParseVectors(string s)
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

	private void HidePreviousShopScene()
	{
		if (m_PreviousShopSceneGo != null)
		{
			m_PreviousShopSceneGo.SetActive(value: false);
			return;
		}
		m_PreviousShopSceneGo = (UIManager.GetPage("PageShopUI") as PageShopUI)?.PreviewSceneGo;
		if (m_PreviousShopSceneGo != null)
		{
			m_PreviousShopSceneGo.SetActive(value: false);
		}
	}

	private void RestorePreviousShopScene()
	{
		if (m_PreviousShopSceneGo != null)
		{
			m_PreviousShopSceneGo.SetActive(value: true);
			m_PreviousShopSceneGo = null;
		}
	}

	private void DisposeScene()
	{
		if (m_SceneGo != null)
		{
			UnityEngine.Object.Destroy(m_SceneGo);
			m_SceneGo = null;
		}
		m_CameraRoot = null;
		m_ModelRoot = null;
		m_Path = null;
	}

	private void ReleaseAvatarResources()
	{
		if (m_avatarCtrl != null)
		{
			AzurWorld.avatarMgr.ReleaseAvatarController(m_avatarCtrl);
			m_avatarCtrl = null;
		}
		m_avatarAnim = null;
		m_modelCtrl = null;
		m_CharGo = null;
	}

	private void ResetHeroPrefabContainer()
	{
		if (!(m_heroMain == null))
		{
			m_heroMain.prefabName = string.Empty;
		}
	}

	private void Clear()
	{
		m_loadGeneration++;
		m_genderSwitchGeneration++;
		m_isSwitchingGender = false;
		DisableTouch();
		DisableGamepad();
		DisposeScene();
		ReleaseAvatarResources();
		ResetHeroPrefabContainer();
		if (m_IsOpenCutin)
		{
			UIManager.CloseCutin(10);
			m_IsOpenCutin = false;
		}
	}

	private void EnableTouch()
	{
		ScreenTouch.On_DragStart -= ScreenTouchOn_DragStart;
		ScreenTouch.On_DragStart += ScreenTouchOn_DragStart;
		ScreenTouch.On_Drag -= ScreenTouchOn_DragUpdate;
		ScreenTouch.On_Drag += ScreenTouchOn_DragUpdate;
		ScreenTouch.On_DragEnd -= ScreenTouchOn_DragEnd;
		ScreenTouch.On_DragEnd += ScreenTouchOn_DragEnd;
		ScreenTouch.On_Pinch -= ScreenTouchOn_Pinch;
		ScreenTouch.On_Pinch += ScreenTouchOn_Pinch;
		if (m_uiOverlayMode)
		{
			ScreenTouch.OnUI_Touch -= ScreenTouchOn_OverlayTouchStart;
			ScreenTouch.OnUI_Touch += ScreenTouchOn_OverlayTouchStart;
			ScreenTouch.OnUI_DragStart -= ScreenTouchOn_DragStart;
			ScreenTouch.OnUI_DragStart += ScreenTouchOn_DragStart;
			ScreenTouch.OnUI_Drag -= ScreenTouchOn_DragUpdate;
			ScreenTouch.OnUI_Drag += ScreenTouchOn_DragUpdate;
			ScreenTouch.OnUI_DragEnd -= ScreenTouchOn_DragEnd;
			ScreenTouch.OnUI_DragEnd += ScreenTouchOn_DragEnd;
			ScreenTouch.OnUI_PinchStart -= ScreenTouchOn_OverlayPinchStart;
			ScreenTouch.OnUI_PinchStart += ScreenTouchOn_OverlayPinchStart;
			ScreenTouch.OnUI_Pinch -= ScreenTouchOn_Pinch;
			ScreenTouch.OnUI_Pinch += ScreenTouchOn_Pinch;
		}
	}

	private void DisableTouch()
	{
		ScreenTouch.On_DragStart -= ScreenTouchOn_DragStart;
		ScreenTouch.On_Drag -= ScreenTouchOn_DragUpdate;
		ScreenTouch.On_DragEnd -= ScreenTouchOn_DragEnd;
		ScreenTouch.On_Pinch -= ScreenTouchOn_Pinch;
		ScreenTouch.OnUI_Touch -= ScreenTouchOn_OverlayTouchStart;
		ScreenTouch.OnUI_DragStart -= ScreenTouchOn_DragStart;
		ScreenTouch.OnUI_Drag -= ScreenTouchOn_DragUpdate;
		ScreenTouch.OnUI_DragEnd -= ScreenTouchOn_DragEnd;
		ScreenTouch.OnUI_PinchStart -= ScreenTouchOn_OverlayPinchStart;
		ScreenTouch.OnUI_Pinch -= ScreenTouchOn_Pinch;
	}

	private void ScreenTouchOn_OverlayTouchStart(Gesture gesture)
	{
		m_blockOverlayUiClick = false;
	}

	private void ScreenTouchOn_OverlayPinchStart(Gesture gesture)
	{
		m_blockOverlayUiClick = true;
	}

	private void ScreenTouchOn_Pinch(Gesture gesture)
	{
		if (!(m_CameraRoot == null) && !(m_info == null))
		{
			float num = gesture.deltaPinch;
			if (AppConfigManager.IsMobilePlatform)
			{
				float num2 = Mathf.Max(1f, Mathf.Min(Screen.width, Screen.height));
				num /= num2;
				num *= 3f;
			}
			m_CurrentForwardOffset -= num * m_info.pinchSpeed;
			m_CurrentForwardOffset = Mathf.Clamp(m_CurrentForwardOffset, m_info.minDistance, m_info.maxDistance);
			ClampCameraPos();
		}
	}

	private void ClampCameraPos()
	{
		if (!(m_CameraRoot == null) && !(m_info == null) && !(m_CharGo == null))
		{
			float t = Mathf.InverseLerp(m_info.minDistance, m_info.maxDistance, m_CurrentForwardOffset);
			float num = Mathf.Lerp(m_info.nearRangeY, m_info.farRangeY, t);
			m_CurrentYOffset = Mathf.Clamp(m_CurrentYOffset, 0f - num, num);
			Vector3 vector = m_InitialCameraLocalPos - m_CharGo.transform.position;
			if (!Mathf.Approximately(vector.z, 0f))
			{
				float num2 = (vector.z + m_CurrentForwardOffset) / vector.z;
				float x = (0f - vector.x) * (1f - num2);
				m_CameraRoot.position = m_InitialCameraLocalPos + new Vector3(x, m_CurrentYOffset, m_CurrentForwardOffset);
			}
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
		if (m_CharGo != null && m_info != null)
		{
			m_CharGo.transform.Rotate(0f, (0f - m_FrameDelta.x) * m_info.rotateSpeed, 0f);
		}
		if (m_CameraRoot != null && m_info != null)
		{
			m_CurrentYOffset += (0f - m_FrameDelta.y) * m_info.cameraMoveSpeed;
			ClampCameraPos();
		}
		m_LastFramePos = m_CurrentFramePos;
	}

	private void ScreenTouchOn_DragEnd(Gesture gesture)
	{
		if (m_uiOverlayMode && (gesture.position - gesture.startPosition).sqrMagnitude > 100f)
		{
			m_blockOverlayUiClick = true;
		}
		m_FrameDelta = Vector2.zero;
		m_LastFramePos = Vector2.zero;
		m_CurrentFramePos = Vector2.zero;
	}

	public override void Destroy()
	{
		Clear();
		m_isInit = false;
		UISceneManager.SetSceneVisible();
		base.Destroy();
	}

	public void OnUpdate(float time)
	{
		UpdateGamepad();
	}

	private void InitGamepad()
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
				if (m_CharGo != null && m_info != null)
				{
					m_CharGo.transform.Rotate(0f, vector.x * -3.75f * m_info.rotateSpeed, 0f);
				}
			}
			else if (m_CameraRoot != null && m_info != null)
			{
				m_CurrentYOffset += vector.y * m_info.cameraMoveSpeed * 2.5f;
				ClampCameraPos();
			}
		}
		if (Mathf.Abs(num - num2) > 0f && m_CameraRoot != null && m_info != null)
		{
			m_CurrentForwardOffset += (num - num2) * 0.08f;
			m_CurrentForwardOffset = Mathf.Clamp(m_CurrentForwardOffset, m_info.minDistance, m_info.maxDistance);
			ClampCameraPos();
		}
	}
}
