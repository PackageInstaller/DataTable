using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.InputSystem;
using XLua;

namespace Lens.Gameplay.UI;

public class HeroClothingUIScene : UIModule, IUpdateSystem
{
	private int m_unitId;

	private int m_bgId;

	private string m_Path;

	private int m_weaponId;

	private int m_clothingId;

	private bool m_IsCameraLeft;

	private bool m_IsCameraTransitioning;

	private bool m_ShouldKeepViewState;

	private Vector3 m_KeptCameraLocalPosition;

	private Quaternion m_KeptCameraRotation;

	private Quaternion m_KeptCharacterLocalRotation;

	private bool isSceneReady;

	private bool isCharReady;

	private bool isAvatarPartReady;

	private bool isWeaponReady;

	private LuaTable m_entity;

	private GameObject m_CharGo;

	private GameObject m_PendingCharGo;

	private int m_CharacterLoadVersion;

	private GameObject m_SceneGo;

	private List<GameObject> m_WeaponGoList = new List<GameObject>();

	private List<GameObject> m_PendingWeaponGoList;

	private BiologyAvatar m_BiologyAvatar;

	private LoadComponent loader;

	private Transform cameraRoot;

	private Transform modelRoot;

	private bool isNeedPlayFx;

	private bool isModelChange;

	private bool isWeaponChange;

	private CancellationTokenSource m_CameraTransitionCts;

	private AnimationCurve inCurve;

	private AnimationCurve outCurve;

	private float m_lerpPercent;

	private const float IN_DURATION = 1f;

	private const float OUT_DURATION = 1f;

	private HeroClothingInfos info;

	private bool m_isHide;

	private bool m_isInit;

	private bool m_IsOpenCutin;

	private Action m_callback;

	private const string AnimState = "WeaponIdle";

	private const string HideWeaponSlot = "HipsWeapon";

	private Vector3 m_InitialCameraLocalPos;

	private float m_CurrentForwardOffset;

	private float m_CurrentYOffset;

	private const float MobilePinchMutilply = 3f;

	private Vector2 m_LastFramePos;

	private Vector2 m_CurrentFramePos;

	private Vector2 m_FrameDelta;

	private GameObject m_FxGo;

	private InputAction stickAction;

	private InputAction leftTriggerAction;

	private InputAction rightTriggerAction;

	private bool m_UseLeftStick;

	private bool isEnabled;

	private const float gamepadCameraRotateSpeed = -225f;

	private const float gamepadCameraMoveSpeed = 150f;

	private const float gamepadCameraScaleSpeed = 4.7999997f;

	private const float gamepadLeftStickSpeedMultiplier = 3f;

	private const string Common_RStickMove = "Common_RStickMove";

	private const string Common_LStickMove = "Common_LStickMove";

	private const string GamepadUI_L2_Axis = "GamepadUI_L2_Axis";

	private const string GamepadUI_R2_Axis = "GamepadUI_R2_Axis";

	public override void OnShow()
	{
		base.OnShow();
		if (m_isInit && m_isHide)
		{
			m_isHide = false;
			m_IsCameraLeft = true;
			m_lerpPercent = 0f;
			UISceneManager.SetSceneVisible();
			UIManager.OpenCutin(1, 10);
			m_IsOpenCutin = true;
			ChangeBg(m_bgId);
			ChangeModel(m_clothingId, needPlayFx: false);
			EnableTouch();
			EnableGamepad();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_isInit)
		{
			Clear();
			m_isHide = true;
		}
	}

	public void InitScene(int bgId, int clothingId, HeroClothingInfos inInfo, Action callback = null, bool useLeftStick = false)
	{
		loader = AddComponent<LoadComponent>();
		info = inInfo;
		UISceneManager.SetSceneVisible();
		m_callback = callback;
		m_IsCameraLeft = true;
		m_lerpPercent = 0f;
		UIManager.OpenCutin(1, 10);
		m_IsOpenCutin = true;
		ChangeBg(bgId);
		ChangeModel(clothingId, needPlayFx: false);
		EnableTouch();
		m_UseLeftStick = useLeftStick;
		InitGamepad();
		EnableGamepad();
		m_isInit = true;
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
	}

	private void DisableTouch()
	{
		ScreenTouch.On_DragStart -= ScreenTouchOn_DragStart;
		ScreenTouch.On_Drag -= ScreenTouchOn_DragUpdate;
		ScreenTouch.On_DragEnd -= ScreenTouchOn_DragEnd;
		ScreenTouch.On_Pinch -= ScreenTouchOn_Pinch;
	}

	private void ScreenTouchOn_Pinch(Gesture gesture)
	{
		if (!m_IsCameraTransitioning && !(cameraRoot == null))
		{
			float num = gesture.deltaPinch;
			if (AppConfigManager.IsMobilePlatform)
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
		if (!m_IsCameraTransitioning)
		{
			m_CurrentFramePos = gesture.position;
			m_FrameDelta = m_CurrentFramePos - m_LastFramePos;
			if (Math.Abs(m_FrameDelta.x) >= Math.Abs(m_FrameDelta.y))
			{
				m_FrameDelta.y = 0f;
			}
			else
			{
				m_FrameDelta.x = 0f;
			}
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
			if (bShow)
			{
				PlayAction();
			}
		}
	}

	public void ChangeBg(int bgId)
	{
		m_ShouldKeepViewState = cameraRoot != null && m_CharGo != null;
		if (m_ShouldKeepViewState)
		{
			m_KeptCameraLocalPosition = cameraRoot.localPosition;
			m_KeptCameraRotation = cameraRoot.rotation;
			m_KeptCharacterLocalRotation = m_CharGo.transform.localRotation;
		}
		m_bgId = bgId;
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(bgId);
		string path = data.sceneResource;
		if (!string.IsNullOrEmpty(data.mobileSceneResource) && AppConfigManager.IsMobilePlatform)
		{
			path = data.mobileSceneResource;
		}
		LoadBg(path).Forget();
	}

	public void ChangeModel(int clothingId, bool needPlayFx = true)
	{
		isNeedPlayFx = needPlayFx;
		int unitId = GetUnitId(clothingId);
		if (m_unitId != unitId)
		{
			isCharReady = false;
		}
		LoadWeapon(clothingId).Forget();
		LoadCharacter(unitId).Forget();
	}

	public void ChangeCameraLeft(bool isLeft, AnimationCurve in_Curve, AnimationCurve out_Curve)
	{
		m_IsCameraLeft = isLeft;
		inCurve = in_Curve;
		outCurve = out_Curve;
		m_CameraTransitionCts?.Cancel();
		m_CameraTransitionCts?.Dispose();
		m_CameraTransitionCts = new CancellationTokenSource();
		SetupCameraWithTransition(m_CameraTransitionCts.Token).Forget();
	}

	private async UniTask LoadBg(string path)
	{
		if (m_Path == path)
		{
			return;
		}
		m_Path = path;
		isSceneReady = false;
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
		isSceneReady = true;
		TrySetup();
	}

	private int GetUnitId(int clothingId)
	{
		return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId).unitId;
	}

	private async UniTask LoadCharacter(int unitId)
	{
		if (m_unitId == unitId)
		{
			return;
		}
		ClearAvatarPartListener();
		if (m_PendingCharGo != null)
		{
			UnityEngine.Object.Destroy(m_PendingCharGo);
			m_PendingCharGo = null;
		}
		int loadVersion = ++m_CharacterLoadVersion;
		m_unitId = unitId;
		isCharReady = false;
		isAvatarPartReady = false;
		isModelChange = false;
		string modelPath = TDUnitTable.GetModelPath(unitId);
		GameObject gameObject = await loader.LoadAsync(modelPath, null, defaulActive: false, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		if (gameObject == null)
		{
			return;
		}
		if (m_CharacterLoadVersion != loadVersion)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		m_PendingCharGo = gameObject;
		m_BiologyAvatar = gameObject.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
		if (m_BiologyAvatar != null)
		{
			BiologyAvatar biologyAvatar = m_BiologyAvatar;
			biologyAvatar.isSync = true;
			biologyAvatar.AddAllPartUpdateListener(OnAllAvatarPartUpdated);
			biologyAvatar.Init();
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_clothingId);
			if (data != null)
			{
				List<float> blend_weight = data.blend_weight;
				if (blend_weight != null && blend_weight.Count >= 4)
				{
					List<float> local_inertia = data.local_inertia;
					if (local_inertia != null && local_inertia.Count >= 4)
					{
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Cloth, BiologyAvatar.MagicaClothParamType.BlendWeight, data.blend_weight.get_Item(0));
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Hair, BiologyAvatar.MagicaClothParamType.BlendWeight, data.blend_weight.get_Item(1));
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Tail, BiologyAvatar.MagicaClothParamType.BlendWeight, data.blend_weight.get_Item(2));
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Breast, BiologyAvatar.MagicaClothParamType.BlendWeight, data.blend_weight.get_Item(3));
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Cloth, BiologyAvatar.MagicaClothParamType.LocalIntertia, data.local_inertia.get_Item(0));
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Hair, BiologyAvatar.MagicaClothParamType.LocalIntertia, data.local_inertia.get_Item(1));
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Tail, BiologyAvatar.MagicaClothParamType.LocalIntertia, data.local_inertia.get_Item(2));
						biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Breast, BiologyAvatar.MagicaClothParamType.LocalIntertia, data.local_inertia.get_Item(3));
						biologyAvatar.magicaClothActive = true;
					}
				}
			}
		}
		else
		{
			isAvatarPartReady = true;
		}
		isModelChange = true;
		isCharReady = true;
		TrySetup();
	}

	private void OnAllAvatarPartUpdated()
	{
		if (!isAvatarPartReady)
		{
			isAvatarPartReady = true;
			ClearAvatarPartListener();
			TrySetup();
		}
	}

	private void ClearAvatarPartListener()
	{
		if (m_BiologyAvatar != null)
		{
			m_BiologyAvatar.RemoveAllPartUpdateListener(OnAllAvatarPartUpdated);
			m_BiologyAvatar = null;
		}
	}

	private async UniTask LoadWeapon(int clothingId)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		int weaponDefault = data.weaponDefault;
		if (m_clothingId == clothingId && m_weaponId == weaponDefault && isWeaponReady)
		{
			TrySetup();
			return;
		}
		ClearWeaponList(m_PendingWeaponGoList);
		m_PendingWeaponGoList = null;
		m_clothingId = clothingId;
		m_weaponId = weaponDefault;
		isWeaponChange = true;
		if (weaponDefault == 0)
		{
			m_PendingWeaponGoList = new List<GameObject>();
			isWeaponReady = true;
			TrySetup();
			return;
		}
		isWeaponReady = false;
		List<List<string>> avatar = TDBaseTable<TDWeaponTable, TDWeapon, int>.GetData(weaponDefault).GetAvatar();
		List<string> weaponSlots = data.weaponSlots;
		bool flag = weaponSlots != null && weaponSlots.Count > 0;
		int num = (flag ? weaponSlots.Count : avatar.Count);
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < num; i++)
		{
			int num2 = i;
			if (flag)
			{
				weaponSlots.get_Item(i);
				num2 = int.Parse(weaponSlots.get_Item(i).Split('_')[0]);
			}
			if (num2 < avatar.Count)
			{
				string path = avatar.get_Item(num2).get_Item(0);
				GameObject gameObject = loader.Load(path, null, defaulActive: false);
				if (!(gameObject == null))
				{
					list.Add(gameObject);
				}
			}
		}
		m_PendingWeaponGoList = list;
		isWeaponReady = true;
		isWeaponChange = true;
		TrySetup();
	}

	private void SetupCamera()
	{
		CancelCameraTransition();
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_bgId);
		string s = (m_IsCameraLeft ? data.skinCameraLeft : data.skinCameraCenter);
		Vector3[] array = ParseVectors(s);
		cameraRoot.transform.localPosition = array[0];
		cameraRoot.transform.rotation = Quaternion.Euler(array[1]);
		m_InitialCameraLocalPos = cameraRoot.position;
		m_CurrentForwardOffset = 0f;
		m_CurrentYOffset = 0f;
	}

	private void CancelCameraTransition()
	{
		m_CameraTransitionCts?.Cancel();
		m_CameraTransitionCts?.Dispose();
		m_CameraTransitionCts = null;
		m_IsCameraTransitioning = false;
	}

	private static float InverseEvaluate(AnimationCurve curve, float y, float precision = 0.0001f)
	{
		float num = curve.keys[0].time;
		float num2 = curve.keys[curve.keys.Length - 1].time;
		bool flag = curve.Evaluate(num) <= curve.Evaluate(num2);
		for (int i = 0; i < 30; i++)
		{
			float num3 = (num + num2) * 0.5f;
			float num4 = curve.Evaluate(num3);
			if (flag ? (num4 < y) : (num4 > y))
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
			if (Mathf.Abs(num4 - y) < precision)
			{
				break;
			}
		}
		return (num + num2) * 0.5f;
	}

	private async UniTask SetupCameraWithTransition(CancellationToken token)
	{
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_bgId);
		Vector3[] array = ParseVectors(data.skinCameraLeft);
		Vector3[] array2 = ParseVectors(data.skinCameraCenter);
		Vector3 leftPos = array[0];
		Quaternion leftRot = Quaternion.Euler(array[1]);
		Vector3 centerPos = array2[0];
		Quaternion centerRot = Quaternion.Euler(array2[1]);
		AnimationCurve curve = ((!m_IsCameraLeft) ? outCurve : inCurve);
		float duration = ((!m_IsCameraLeft) ? 1f : 1f);
		float elapsed;
		if (!m_IsCameraLeft)
		{
			elapsed = InverseEvaluate(curve, m_lerpPercent);
		}
		else
		{
			float y = 1f - m_lerpPercent;
			elapsed = InverseEvaluate(curve, y);
		}
		m_IsCameraTransitioning = true;
		while (elapsed < duration)
		{
			if (token.IsCancellationRequested)
			{
				if (m_CameraTransitionCts != null && m_CameraTransitionCts.Token == token)
				{
					m_IsCameraTransitioning = false;
				}
				return;
			}
			elapsed += Time.deltaTime;
			float time = Mathf.Clamp01(elapsed / duration);
			float num = curve.Evaluate(time);
			if (m_IsCameraLeft)
			{
				num = 1f - num;
			}
			cameraRoot.transform.localPosition = Vector3.Lerp(leftPos, centerPos, num);
			cameraRoot.transform.rotation = Quaternion.Lerp(leftRot, centerRot, num);
			m_lerpPercent = num;
			await UniTask.Yield();
		}
		if (m_CameraTransitionCts != null && m_CameraTransitionCts.Token == token)
		{
			m_IsCameraTransitioning = false;
			m_InitialCameraLocalPos = cameraRoot.position;
			m_CurrentForwardOffset = 0f;
			m_CurrentYOffset = 0f;
		}
	}

	private void TrySetup()
	{
		if (isSceneReady && isCharReady && isAvatarPartReady && isWeaponReady)
		{
			GameObject charGo = m_CharGo;
			if (m_PendingCharGo != null)
			{
				m_CharGo = m_PendingCharGo;
				m_PendingCharGo = null;
			}
			m_SceneGo.SetActive(value: true);
			cameraRoot = m_SceneGo.transform.FindInChildren("camera", includeHidden: true);
			modelRoot = m_SceneGo.transform.FindInChildren("point_charactor", includeHidden: true);
			if (m_ShouldKeepViewState)
			{
				CancelCameraTransition();
				cameraRoot.localPosition = m_KeptCameraLocalPosition;
				cameraRoot.rotation = m_KeptCameraRotation;
			}
			else
			{
				SetupCamera();
			}
			m_CharGo.transform.SetParent(modelRoot);
			m_CharGo.transform.localPosition = Vector3.zero;
			m_CharGo.transform.localRotation = (m_ShouldKeepViewState ? m_KeptCharacterLocalRotation : Quaternion.identity);
			m_ShouldKeepViewState = false;
			if (isModelChange)
			{
				GameObject charGo2 = m_CharGo;
				SetIK(charGo2);
				isModelChange = false;
				isWeaponChange = true;
			}
			if (isWeaponChange)
			{
				SetupWeapon();
				isWeaponChange = false;
			}
			if (charGo != null && charGo != m_CharGo)
			{
				charGo.SetActive(value: false);
				UnityEngine.Object.Destroy(charGo);
			}
			m_CharGo.SetActive(value: true);
			PlayAction();
			if (isNeedPlayFx)
			{
				PlayFx();
				isNeedPlayFx = false;
			}
			if (m_IsOpenCutin)
			{
				UIManager.CloseCutin(10);
				m_IsOpenCutin = false;
				m_callback?.Invoke();
			}
		}
	}

	private void SetupWeapon()
	{
		if (m_PendingWeaponGoList != null)
		{
			ClearWeaponList(m_WeaponGoList);
			m_WeaponGoList = m_PendingWeaponGoList;
			m_PendingWeaponGoList = null;
		}
		List<string> weaponSlots = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_clothingId).weaponSlots;
		bool flag = weaponSlots != null && weaponSlots.Count > 0;
		TDWeaponPosition defaultCfg = default;
		TDWeaponPosition weaponCfg = default;
		if (!flag)
		{
			defaultCfg = TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetData(0);
			weaponCfg = TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetData(m_weaponId);
		}
		for (int i = 0; i < m_WeaponGoList.Count; i++)
		{
			string text;
			if (flag)
			{
				string[] array = weaponSlots.get_Item(i).Split('_');
				text = ((array.Length > 1) ? array[1] : array[0]);
			}
			else
			{
				int slotIndex = i * 2 + 1;
				text = GetWeaponSlotName(weaponCfg, defaultCfg, slotIndex);
			}
			GameObject gameObject = m_WeaponGoList.get_Item(i);
			if (text == "HipsWeapon")
			{
				gameObject.SetActive(value: false);
				continue;
			}
			gameObject.SetActive(value: true);
			gameObject.transform.SetParent(m_CharGo.transform);
			FollowTarget followTarget = gameObject.GetComponent<FollowTarget>();
			if (followTarget == null)
			{
				followTarget = gameObject.AddComponent<FollowTarget>();
			}
			followTarget.enabled = true;
			followTarget.targetName = text;
			followTarget.ReTarget(m_CharGo);
			followTarget.ManualUpdate();
			WeaponDissolveControl componentInChildren = gameObject.GetComponentInChildren<WeaponDissolveControl>();
			if (componentInChildren != null)
			{
				componentInChildren.gameObject.SetActive(value: false);
			}
		}
	}

	private string GetWeaponSlotName(TDWeaponPosition weaponCfg, TDWeaponPosition defaultCfg, int slotIndex)
	{
		if (weaponCfg.slot != null && weaponCfg.slot.Count > slotIndex)
		{
			return weaponCfg.slot.get_Item(slotIndex);
		}
		if (defaultCfg.slot != null && defaultCfg.slot.Count > slotIndex)
		{
			return defaultCfg.slot.get_Item(slotIndex);
		}
		if (slotIndex > 1)
		{
			return "LeftHandWeapon";
		}
		return "RightHandWeapon";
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
		if (m_FxGo == null)
		{
			m_FxGo = loader.Load("Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_01.prefab", m_CharGo.transform);
		}
		m_FxGo.transform.SetParent(m_CharGo.transform.parent);
		m_FxGo.SetActive(value: false);
		m_FxGo.SetActive(value: true);
	}

	private void SetIK(GameObject charaGo)
	{
		if ((bool)charaGo)
		{
			if (m_entity != null)
			{
				m_entity.Get<LuaFunction>("onDestroy")?.Action(m_entity);
			}
			charaGo.AddComponent<UISceneModelTool>().SetCharacterBounds();
			charaGo.transform.localPosition = new Vector3(0f, 0f, 0f);
			m_entity = UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitId, charaGo, new string[1] { "WeaponIdle" }, EUIEntityEntranceType.FashionBuy);
		}
	}

	private void PlayAction()
	{
		m_entity.Get<LuaFunction>("play").Action(m_entity, "WeaponIdle");
		m_CharGo.GetComponentInChildren<PlayableAnimator>(includeInactive: true)?.UpdatePlayable(withEvaluate: true);
		foreach (GameObject weaponGo in m_WeaponGoList)
		{
			if (!(weaponGo != null))
			{
				continue;
			}
			Animator componentInChildren = weaponGo.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				int stateID = Animator.StringToHash("WeaponIdle");
				if (componentInChildren.HasState(0, stateID))
				{
					componentInChildren.enabled = true;
					componentInChildren.Play("WeaponIdle", 0, 0f);
					componentInChildren.Update(0f);
				}
				else
				{
					componentInChildren.enabled = false;
				}
			}
		}
	}

	private void Clear()
	{
		isSceneReady = false;
		isCharReady = false;
		isAvatarPartReady = false;
		isWeaponReady = false;
		m_CharacterLoadVersion++;
		ClearAvatarPartListener();
		if (m_PendingCharGo != null)
		{
			UnityEngine.Object.Destroy(m_PendingCharGo);
			m_PendingCharGo = null;
		}
		if (m_entity != null)
		{
			m_entity.Get<LuaFunction>("onDestroy")?.Action(m_entity);
		}
		if (m_CharGo != null)
		{
			UnityEngine.Object.Destroy(m_CharGo);
			m_CharGo = null;
		}
		ClearWeaponList(m_WeaponGoList);
		ClearWeaponList(m_PendingWeaponGoList);
		m_PendingWeaponGoList = null;
		if (m_SceneGo != null)
		{
			UnityEngine.Object.Destroy(m_SceneGo);
			m_SceneGo = null;
		}
		DisableTouch();
		DisableGamepad();
		if (m_IsOpenCutin)
		{
			UIManager.CloseCutin(10);
			m_IsOpenCutin = false;
		}
		m_Path = string.Empty;
		m_unitId = -1;
		m_weaponId = -1;
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		Clear();
		UISceneManager.SetSceneVisible();
		base.Destroy();
	}

	private void ClearWeaponList(List<GameObject> weaponList)
	{
		if (weaponList == null)
		{
			return;
		}
		foreach (GameObject weapon in weaponList)
		{
			if (weapon != null)
			{
				weapon.SetActive(value: false);
				UnityEngine.Object.Destroy(weapon);
			}
		}
		weaponList.Clear();
	}

	public void SetupMallParams()
	{
		if (!(m_CharGo == null))
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_clothingId);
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
				string actionNameOrId = (m_UseLeftStick ? "Common_LStickMove" : "Common_RStickMove");
				stickAction = inputActionMap.FindAction(actionNameOrId);
				leftTriggerAction = inputActionMap.FindAction("GamepadUI_L2_Axis");
				rightTriggerAction = inputActionMap.FindAction("GamepadUI_R2_Axis");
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
		if (!isEnabled || m_IsCameraTransitioning)
		{
			return;
		}
		Vector2 vector = stickAction?.ReadValue<Vector2>() ?? Vector2.zero;
		float num = leftTriggerAction?.ReadValue<float>() ?? 0f;
		float num2 = rightTriggerAction?.ReadValue<float>() ?? 0f;
		if (m_UseLeftStick && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.HasAnyValidSelectableTarget())
		{
			return;
		}
		float num3 = (m_UseLeftStick ? 3f : 1f);
		if (Mathf.Abs(vector.x) > 0f || Mathf.Abs(vector.y) > 0f)
		{
			if (Mathf.Abs(vector.x) > Mathf.Abs(vector.y))
			{
				if (m_CharGo != null && info != null)
				{
					m_CharGo.transform.Rotate(0f, vector.x * -225f * info.rotateSpeed * num3 * Time.deltaTime, 0f);
				}
			}
			else if (cameraRoot != null && info != null)
			{
				m_CurrentYOffset += vector.y * info.cameraMoveSpeed * 150f * num3 * Time.deltaTime;
				ClampCameraPos();
			}
		}
		if (Mathf.Abs(num - num2) > 0f && cameraRoot != null && info != null)
		{
			m_CurrentForwardOffset += (num - num2) * 4.7999997f * Time.deltaTime;
			m_CurrentForwardOffset = Mathf.Clamp(m_CurrentForwardOffset, info.minDistance, info.maxDistance);
			ClampCameraPos();
		}
	}
}
