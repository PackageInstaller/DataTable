using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Cinemachine;
using Gameplay.Modules.HomeDorm;
using Gameplay.Modules.HomeDorm.Runtime;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.DormProcess;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Story;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeDormRoleInteraction")]
public class PageHomeDormRoleInteraction : Page, IEscSystem, IUISystem
{
	private enum m_interactType
	{
		CLICK = 1,
		DRAG
	}

	private const string BTN_EMPTY = "btn_empty";

	private const string RECT_UI = "rect_ui";

	private const string BTN_CLOSE = "btn_close";

	private const string BTN_NEXT_CAMERA = "btn_nextCamera";

	private const string BTN_HIDE_HUD = "btn_hideHud";

	private const string RECT_INTERACT_POINTS = "rect_interactPoints";

	private const string IMG_INTERACT_POINT = "img_interactPoint";

	private const string TRANS_LOOK_AT_POINT = "trans_lookAtPoint";

	private const string VIRTUAL_CAMERA_PAGE_HOME_DORM_ROLE_INTERACTION = "virtualCamera_pageHomeDormRoleInteraction";

	private const string BTN_EXIT_STOCKING = "btn_exit_stocking";

	private const string BTN_RESET_STOCKING = "btn_reset_stocking";

	private const string RECT_STOCKING_INTERACT = "rect_stockingInteract";

	private const string STOCKING_INTERACT_L = "stockingInteract_L";

	private const string STOCKING_INTERACT_R = "stockingInteract_R";

	private LButton m_btnEmpty;

	private RectTransform m_rectUi;

	private LButton m_btnNextCamera;

	private RectTransform m_rectInteractPoints;

	private LImage m_imgInteractPoint;

	private Transform m_transLookAtPoint;

	private CinemachineVirtualCamera m_virtualCameraPageHomeDormRoleInteraction;

	private LButton m_btnExitStocking;

	private LButton m_btnResetStocking;

	private RectTransform m_rectStockingInteract;

	private RectTransform m_stockingInteractL;

	private RectTransform m_stockingInteractR;

	private int m_curDragInteractPointId = -1;

	private bool m_isInDrag;

	private Vector2 m_dragStartPos;

	private Vector2 m_dragLength;

	private HomeDormRole m_homeDormRole = AzurWorld.HomeDormMgr.OnGetDormRole();

	private TDHomeDormFurniture m_tdHomeDormFurniture = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(AzurWorld.HomeDormMgr.CurInteractionFurnitureId);

	private EntityHandle m_homeDormFurnitureEntity = AzurWorld.HomeDormMgr.OnGetCurInteractionFurniture();

	private HomeDormRoleStockingsController m_stockingController;

	private bool m_isInBlackMask;

	private bool m_isStockingMode;

	private TDHomeDormFurnitureInteractpoint m_curTDHomeDormFurnitureInteractPoint;

	private GameObject m_curCameraInteractTimelineGo;

	private PlayableDirector m_curCameraInteractTimelinePlayableDirector;

	private Dictionary<int, GameObject> m_interactPointId2CameraInteractTimelineGoDic = new Dictionary<int, GameObject>();

	private Dictionary<string, int> m_colliderName2InteractPointIdDic = new Dictionary<string, int>();

	private float m_interactDeltaTime;

	private List<Vector2> m_interactPointLocalPosList = new List<Vector2>();

	private List<GameObject> m_interactPointGoList = new List<GameObject>();

	private Queue<GameObject> m_interactPointGoPool = new Queue<GameObject>();

	private float m_updateInterval = 0.02f;

	private TimerComponent m_timerComponent;

	private bool m_previousCameraColliderEnableStatus;

	private const string StockingColliderName = "StockingInteractive";

	private bool m_isInteracting;

	private float audioEventCoolDown;

	private List<GameObject> m_modelInteractPointGoList = new List<GameObject>();

	public LButton m_btnClose { get; private set; }

	public LButton m_btnHideHud { get; private set; }

	public bool isShowInteractPoint { get; private set; } = true;

	private bool interactPointShow => m_interactPointGoList.Count > 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnEmpty = bind.GetComponent<LButton>("btn_empty");
		m_rectUi = bind.GetComponent<RectTransform>("rect_ui");
		m_btnClose = bind.GetComponent<LButton>("btn_close");
		m_btnNextCamera = bind.GetComponent<LButton>("btn_nextCamera");
		m_btnHideHud = bind.GetComponent<LButton>("btn_hideHud");
		m_rectInteractPoints = bind.GetComponent<RectTransform>("rect_interactPoints");
		m_imgInteractPoint = bind.GetComponent<LImage>("img_interactPoint");
		m_transLookAtPoint = bind.GetComponent<Transform>("trans_lookAtPoint");
		m_virtualCameraPageHomeDormRoleInteraction = bind.GetComponent<CinemachineVirtualCamera>("virtualCamera_pageHomeDormRoleInteraction");
		m_btnExitStocking = bind.GetComponent<LButton>("btn_exit_stocking");
		m_btnResetStocking = bind.GetComponent<LButton>("btn_reset_stocking");
		m_rectStockingInteract = bind.GetComponent<RectTransform>("rect_stockingInteract");
		m_stockingInteractL = bind.GetComponent<RectTransform>("stockingInteract_L");
		m_stockingInteractR = bind.GetComponent<RectTransform>("stockingInteract_R");
	}

	private bool GetIsInInteract()
	{
		if (AzurWorld.FreedomDialogMgr.IsPlayFreedom())
		{
			return true;
		}
		if (AzurWorld.DormProcessMgr.OnGetCurFragIndex() != AzurWorld.HomeDormMgr.OnGetCurDormTimelineDefaultFragId())
		{
			return true;
		}
		return false;
	}

	public override void Created()
	{
		m_timerComponent = AddComponent<TimerComponent>();
		AddInteractPoints2HomeDormRole();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_btnEmpty.onClick.AddListener(OnClickEmptyBtn);
		m_btnClose.onClick.AddListener(OnClickCloseBtn);
		m_btnHideHud.onClick.AddListener(OnClickHideHudBtn);
		m_btnNextCamera.onClick.AddListener(OnClickNextCameraBtn);
		m_btnResetStocking.onClick.AddListener(OnResetStockings);
		m_btnExitStocking.onClick.AddListener(ExitStockingMode);
		m_btnNextCamera.gameObject.SetActive(value: false);
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIClosed);
		(m_homeDormRole?.Entity)?.GetEntity<WorldEntity>()?.data?.animator?.stateNotify.Add(OnAnimateChange);
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogueStop);
		m_timerComponent.AddTimer("OnUpdate", OnUpdate, m_updateInterval);
		m_previousCameraColliderEnableStatus = CameraManager.GetCameraColliderEnableStatus();
		CameraManager.SetCameraColliderEnableStatus(isEnabled: false);
		AzurWorld.DormProcessMgr.RegisterEvent(EDormProcessEvents.InteractionTimelineFragChange, OnEventMessageInteractionTimelineFragChange);
		AzurWorld.HomeDormMgr.OnPlayCurDormProcessDefaultFrag();
		ReportAchievementEnter();
		InitDormPlayEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.HomeDormMgr.OnPlayCurDormProcessWorldFrag();
		RemoveInteractPoints();
		foreach (KeyValuePair<int, GameObject> item in m_interactPointId2CameraInteractTimelineGoDic)
		{
			UnityEngine.Object.Destroy(item.Value);
		}
		m_interactPointId2CameraInteractTimelineGoDic.Clear();
		m_interactPointGoList.Clear();
		m_interactPointGoPool.Clear();
		if (m_stockingController != null)
		{
			HomeDormRoleStockingsController stockingController = m_stockingController;
			stockingController.OnStartStockingMove = (Action)System.Delegate.Remove(stockingController.OnStartStockingMove, new Action(PlayStockingStartEvent));
			HomeDormRoleStockingsController stockingController2 = m_stockingController;
			stockingController2.OnStockingMoveConditional = (Action)System.Delegate.Remove(stockingController2.OnStockingMoveConditional, new Action(PlayStockingMoveEvent));
		}
		EntityHandle entityHandle = m_homeDormRole?.Entity;
		entityHandle?.GetEntity<WorldEntity>()?.data?.animator?.stateNotify.Remove(OnAnimateChange);
		entityHandle?.GetEntity<WorldEntity>()?.Transmit(ETransmitType.EnableLookAtIK, null);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIClosed);
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogueStop);
		m_timerComponent.ClearTimer();
		CameraManager.SetCameraColliderEnableStatus(m_previousCameraColliderEnableStatus);
		AzurWorld.DormProcessMgr.UnregisterEvent(EDormProcessEvents.InteractionTimelineFragChange, OnEventMessageInteractionTimelineFragChange);
		FurnitureAndHomeDormRoleIdleUseWorldAnim();
		GetHomeDormRoleStockingController();
		if (!(m_stockingController == null))
		{
			m_stockingController.ResetStockingProgress();
			DisposeDormPlayEvents();
			OnCloseCallback();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		ScreenTouch.OnUI_Click += OnClick;
		ScreenTouch.OnUI_DragStart += OnDragStart;
		ScreenTouch.OnUI_Drag += OnDrag;
		ScreenTouch.OnUI_DragEnd += OnDragEnd;
		AzurWorld.HUDMgr.SetAllVisible(visible: false);
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: false);
		GetHomeDormRoleStockingController();
		InputManager.OnVirtualMouseClick += OnVirtualMouseClick;
		InputManager.OnVirtualMouseDragStart += OnVirtualMouseDragStart;
		InputManager.OnVirtualMouseDrag += OnVirtualMouseDrag;
		InputManager.OnVirtualMouseDragEnd += OnVirtualMouseDragEnd;
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		SetVirtualMouseEnable(enable: false);
	}

	public override void OnHide()
	{
		base.OnHide();
		ScreenTouch.OnUI_Click -= OnClick;
		ScreenTouch.OnUI_DragStart -= OnDragStart;
		ScreenTouch.OnUI_Drag -= OnDrag;
		ScreenTouch.OnUI_DragEnd -= OnDragEnd;
		AzurWorld.HUDMgr.SetAllVisible(visible: true);
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true);
		InputManager.OnVirtualMouseClick -= OnVirtualMouseClick;
		InputManager.OnVirtualMouseDragStart -= OnVirtualMouseDragStart;
		InputManager.OnVirtualMouseDrag -= OnVirtualMouseDrag;
		InputManager.OnVirtualMouseDragEnd -= OnVirtualMouseDragEnd;
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnVirtualMouseLeftButton(InputAction.CallbackContext context)
	{
		if (InputManager.IsEnableGamePad)
		{
			VirtualMouseInput virtualMouseInput = SingletonMono<InputManager>.Instance.VirtualMouseInput;
			if (!(virtualMouseInput == null) && context.phase == InputActionPhase.Started)
			{
				Vector2 screenPos = virtualMouseInput.virtualMouse.position.ReadValue();
				TryTriggerClickInteract(screenPos);
			}
		}
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		if (status == EUIStatus.Showed && string.Equals(args.GetString(0), "pageMask", StringComparison.OrdinalIgnoreCase))
		{
			SetVirtualMouseEnable(enable: false);
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		if (status == EUIStatus.Showed && string.Equals(args.GetString(0), "pageMask", StringComparison.OrdinalIgnoreCase) && InputManager.IsEnableGamePad && m_rectUi.gameObject.activeSelf && OwnsVirtualCursor())
		{
			SetVirtualMouseEnable(enable: true);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		if (!OwnsVirtualCursor())
		{
			return;
		}
		if (!m_rectUi.gameObject.activeSelf)
		{
			SetVirtualMouseEnable(enable: false);
		}
		else if (InputManager.IsEnableGamePad)
		{
			if (GetIsInInteract())
			{
				if (m_isStockingMode)
				{
					SetVirtualMouseEnable(enable: true);
				}
			}
			else
			{
				SetVirtualMouseEnable(enable: true);
			}
		}
		else
		{
			SetVirtualMouseEnable(enable: false);
		}
	}

	private void OnVirtualMouseClick(Vector2 position)
	{
		if (InputManager.IsEnableGamePad)
		{
			TryTriggerClickInteract(position);
		}
	}

	private void OnVirtualMouseDragStart(Vector2 startPos, Vector2 currentPos)
	{
		if (InputManager.IsEnableGamePad)
		{
			OnDragStart(null);
		}
	}

	private void OnVirtualMouseDrag(Vector2 startPos, Vector2 currentPos)
	{
		if (InputManager.IsEnableGamePad)
		{
			OnDrag(null);
		}
	}

	private void OnVirtualMouseDragEnd(Vector2 startPos, Vector2 currentPos)
	{
		if (InputManager.IsEnableGamePad)
		{
			OnDragEnd(null);
		}
	}

	private void ChangeBottomGamepadCuts(string groupName)
	{
		if (m_rectUi.gameObject.activeSelf)
		{
			BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
			{
				moduleOrPageName = name,
				changeGroupName = groupName
			};
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
		}
	}

	private string GetBottomGamepadCutsGroupName()
	{
		if (!m_isInteracting)
		{
			return "Default";
		}
		if (!m_isStockingMode)
		{
			return "Interaction";
		}
		return "InteractionStocking";
	}

	private void SetVirtualMouseEnable(bool enable)
	{
		InputManager.SetVirtualMouseEnable(enable);
		InputManager.SetVirtualCursorVisible(enable);
	}

	private bool OwnsVirtualCursor()
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null)
		{
			return topPage.name == name;
		}
		return true;
	}

	private void OnEventMessageInteractionTimelineFragChange(EDormProcessEvents id, VarList args)
	{
		args.GetInt(0);
		if (args.GetInt(1) == AzurWorld.HomeDormMgr.OnGetCurDormTimelineDefaultFragId())
		{
			OnInteractFinish();
		}
	}

	public void OnUpdate(float dt)
	{
		if (!isShowInteractPoint)
		{
			return;
		}
		audioEventCoolDown -= dt;
		RefreshStockingUI();
		if (m_interactPointGoList.Count <= 0 && !GetIsInInteract())
		{
			if (m_interactDeltaTime < 2f)
			{
				m_interactDeltaTime += m_updateInterval;
				return;
			}
			CalculateInteractPointPosInfo();
			CreateInteractPoint();
		}
	}

	public void OnEsc()
	{
		if (!m_rectUi.gameObject.activeSelf)
		{
			OnClickEmptyBtn();
			return;
		}
		UIManager.Close("PageDormProcess");
		UIManager.Close(name);
	}

	private void RefreshStockingUI()
	{
		if (m_stockingController != null)
		{
			bool canReset = m_stockingController.CanReset;
			m_btnExitStocking.gameObject.ActiveTrans(m_isStockingMode);
			m_btnResetStocking.gameObject.ActiveTrans(canReset && m_isStockingMode);
			bool flag = (m_isStockingMode && !canReset) || interactPointShow;
			m_rectStockingInteract.ActiveTrans(flag);
			if (!flag)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				HomeDormRoleStockingsController.HomeDormRoleStockingsData dataByType = m_stockingController.GetDataByType((HomeDormRoleStockingsController.E_HomeDormRoleStockingsType)i);
				if (dataByType != null && dataByType.HasConfig && dataByType.keyBones.Count >= 3)
				{
					RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectStockingInteract, CameraManager.mainCamera.WorldToScreenPoint(dataByType.keyBones.get_Item(0).position), CameraManager.uiCamera, out var localPoint);
					Transform transform = dataByType.keyBones.get_Item(1);
					RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectStockingInteract, CameraManager.mainCamera.WorldToScreenPoint(transform.position), CameraManager.uiCamera, out var localPoint2);
					RectTransform rectTransform = ((i == 0) ? m_stockingInteractL : m_stockingInteractR);
					Vector2 normalized = (localPoint2 - localPoint).normalized;
					float magnitude = (localPoint2 - localPoint).magnitude;
					float y = rectTransform.sizeDelta.y;
					float num = Mathf.Max(magnitude * 0.7f - y, 20f);
					rectTransform.up = normalized;
					rectTransform.anchoredPosition = localPoint2 - normalized * num;
				}
			}
		}
		else
		{
			m_btnExitStocking.gameObject.ActiveTrans(isActive: false);
			m_btnResetStocking.gameObject.ActiveTrans(isActive: false);
			m_rectStockingInteract.ActiveTrans(isActive: false);
		}
	}

	private void PlayStockingStartEvent()
	{
		if (!(audioEventCoolDown > 0f) && m_isStockingMode && AzurWorld.DormProcessMgr.OnGetCurFragIndex() == m_curTDHomeDormFurnitureInteractPoint.stockingFragId)
		{
			audioEventCoolDown = TDGameTable.GetData("HOME_DORM_STOCKING_COOLDOWN").floatVal;
			int dormStoryId = AzurWorld.HomeDormMgr.OnGetCurDormTimelineId();
			int startStockingFragId = m_curTDHomeDormFurnitureInteractPoint.startStockingFragId;
			AzurWorld.HomeDormMgr.OnPlayDormProcessFragIndex(dormStoryId, startStockingFragId);
		}
	}

	private void PlayStockingMoveEvent()
	{
		if (!(audioEventCoolDown > 0f) && m_isStockingMode && AzurWorld.DormProcessMgr.OnGetCurFragIndex() == m_curTDHomeDormFurnitureInteractPoint.stockingFragId)
		{
			audioEventCoolDown = TDGameTable.GetData("HOME_DORM_STOCKING_COOLDOWN").floatVal;
			int dormStoryId = AzurWorld.HomeDormMgr.OnGetCurDormTimelineId();
			int lastStockingFragId = m_curTDHomeDormFurnitureInteractPoint.lastStockingFragId;
			AzurWorld.HomeDormMgr.OnPlayDormProcessFragIndex(dormStoryId, lastStockingFragId);
		}
	}

	private HomeDormRoleStockingsController GetHomeDormRoleStockingController()
	{
		if (m_stockingController == null)
		{
			m_stockingController = m_homeDormRole.Entity.entity.transform.GetRawTransform().GetComponentInChildren<HomeDormRoleStockingsController>();
			if (m_stockingController == null)
			{
				return null;
			}
			HomeDormRoleStockingsController stockingController = m_stockingController;
			stockingController.OnStartStockingMove = (Action)System.Delegate.Combine(stockingController.OnStartStockingMove, new Action(PlayStockingStartEvent));
			HomeDormRoleStockingsController stockingController2 = m_stockingController;
			stockingController2.OnStockingMoveConditional = (Action)System.Delegate.Combine(stockingController2.OnStockingMoveConditional, new Action(PlayStockingMoveEvent));
		}
		return m_stockingController;
	}

	private void HideStockingUI()
	{
		m_btnExitStocking.gameObject.ActiveTrans(isActive: false);
		m_btnResetStocking.gameObject.ActiveTrans(isActive: false);
		m_rectStockingInteract.ActiveTrans(isActive: false);
	}

	private void AddInteractPoints2HomeDormRole()
	{
		int roleId = AzurWorld.HomeDormMgr.OnGetDormRole().RoleId;
		string text = $"Config/Home/HomeDormRoleInteractPointData_{roleId}.asset";
		if (!AzurAssets.CheckLocationValid(text))
		{
			text = "Config/Home/HomeDormRoleInteractPointData.asset";
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<HomeDormRoleInteractPointDatasScriptableObject>(text, EAssetOperationModule.Home);
		HomeDormRoleInteractPointDatasScriptableObject asset = assetOperation.GetAsset<HomeDormRoleInteractPointDatasScriptableObject>();
		Transform rawTransform = AzurWorld.HomeDormMgr.OnGetDormRole().Entity.GetEntity<WorldEntity>().transform.GetRawTransform();
		m_modelInteractPointGoList.Clear();
		foreach (InteractPointData interactPointData in asset.GetInteractPointDataList())
		{
			Transform transform = rawTransform.FindInChildren(interactPointData.InteractPointRootName, includeHidden: true);
			if (!(transform == null))
			{
				GameObject gameObject = transform.Find(interactPointData.InteractPointName)?.gameObject;
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				gameObject = new GameObject(interactPointData.InteractPointName);
				gameObject.layer = LayerMask.NameToLayer("CharacterHit");
				gameObject.transform.SetParent(transform);
				gameObject.transform.Reset();
				gameObject.transform.localPosition = interactPointData.LocalPosition;
				gameObject.transform.localRotation = Quaternion.Euler(interactPointData.LocalRotation);
				gameObject.AddComponent<BoxCollider>().size = interactPointData.BoxColliderSize;
				m_modelInteractPointGoList.Add(gameObject);
			}
		}
		assetOperation.Dispose();
	}

	private void RemoveInteractPoints()
	{
		for (int i = 0; i < m_modelInteractPointGoList.Count; i++)
		{
			UnityEngine.Object.Destroy(m_modelInteractPointGoList.get_Item(i));
		}
		m_modelInteractPointGoList.Clear();
	}

	public void SetCharacterHitGoActive(bool isActive)
	{
		foreach (GameObject modelInteractPointGo in m_modelInteractPointGoList)
		{
			modelInteractPointGo.TrySetActive(isActive);
		}
	}

	private void FurnitureAndHomeDormRoleIdleUseWorldAnim()
	{
		HomeDormFurnitureEntity entity = AzurWorld.HomeDormMgr.OnGetCurInteractionFurniture().GetEntity<HomeDormFurnitureEntity>();
		if (entity == null)
		{
			MJLog.LogError("InitFurnitureAndHomeDormRoleIdleAnim 家具entity为空");
			return;
		}
		if (!(AzurWorld.HomeDormMgr.OnGetDormRole()?.Entity?.entity is WorldEntity worldEntity))
		{
			MJLog.LogError("InitFurnitureAndHomeDormRoleIdleAnim 宿舍npc entity为空");
			return;
		}
		string text = entity.OnGetRoleAnimName();
		if (worldEntity.data?.animator?.GetCurrentStateName(0) != text)
		{
			worldEntity.data?.animator?.Play(text);
		}
		entity.OnSetAnimState(entity.EntityData.ConfigFurniture.furnitureMontageName);
	}

	private void OnClickEmptyBtn()
	{
		if (!m_rectUi.gameObject.activeSelf)
		{
			m_rectUi.gameObject.SetActive(value: true);
			m_rectInteractPoints.gameObject.SetActive(value: true);
			ChangeBottomGamepadCuts(GetBottomGamepadCutsGroupName());
			if (OwnsVirtualCursor() && InputManager.IsEnableGamePad && (!GetIsInInteract() || m_isStockingMode))
			{
				SetVirtualMouseEnable(enable: true);
			}
		}
	}

	public void TryShowHud()
	{
		if (!m_rectUi.gameObject.activeSelf)
		{
			OnClickEmptyBtn();
		}
	}

	public void TryHideHud()
	{
		if (m_rectUi.gameObject.activeSelf)
		{
			OnClickHideHudBtn();
		}
	}

	private void OnClickCloseBtn()
	{
		UIManager.Close(name);
	}

	private void OnClickHideHudBtn()
	{
		m_rectUi.gameObject.SetActive(value: false);
		m_rectInteractPoints.gameObject.SetActive(value: false);
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange);
		if (OwnsVirtualCursor())
		{
			SetVirtualMouseEnable(enable: false);
		}
	}

	private void OnResetStockings()
	{
		if (!m_isStockingMode)
		{
			return;
		}
		GetHomeDormRoleStockingController();
		if (!(m_stockingController == null))
		{
			m_stockingController.ResetStockingProgress(checkReport: true);
			UIManager.uiListenerMiddleware.TempPauseInput(isPause: true);
			m_timerComponent.AddTimerOnce("ResetStockingProgress", (float dt) =>
			{
				UIManager.uiListenerMiddleware.TempPauseInput(isPause: false);
			}, 0.3f);
		}
	}

	private void OnClickNextCameraBtn()
	{
	}

	private void OnClick(Gesture gesture)
	{
		TryTriggerClickInteract(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
	}

	private void TryTriggerClickInteract(Vector2 screenPos)
	{
		if (AzurWorld.IntegrateMgr.OnIsWaitingNetOption() || !isShowInteractPoint || m_isInBlackMask || GetIsInInteract() || !CameraManager.mainCamera.ScreenRaycastByLayer(screenPos, "CharacterHit", out var hit))
		{
			return;
		}
		string key = hit.collider.gameObject.name;
		if (!m_colliderName2InteractPointIdDic.ContainsKey(key))
		{
			return;
		}
		TDHomeDormFurnitureInteractpoint data = TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetData(m_colliderName2InteractPointIdDic.get_Item(key));
		if (data.type != 1)
		{
			return;
		}
		m_curTDHomeDormFurnitureInteractPoint = data;
		ReportHomeDormFurnitureInteractStatisticPoint();
		ReportAchievementRoleInteractTimes(AzurWorld.HomeDormMgr.OnGetCurRoleId());
		if (m_curTDHomeDormFurnitureInteractPoint.blackin != 0f)
		{
			WorldAdapter.ShowBlackMaskPro(m_curTDHomeDormFurnitureInteractPoint.blackin / 2f, m_curTDHomeDormFurnitureInteractPoint.blackin, m_curTDHomeDormFurnitureInteractPoint.blackin / 2f, forbidInput: true, pauseTime: false);
			m_isInBlackMask = true;
			m_timerComponent.AddTimer("waiteBlackMaskFadeIn", (float time) =>
			{
				StartInteraction();
				m_timerComponent.RemoveTimer("waiteBlackMaskFadeIn");
			}, m_curTDHomeDormFurnitureInteractPoint.blackin);
		}
		else
		{
			StartInteraction();
		}
		m_interactDeltaTime = 0f;
		DestroyInteractPoint();
	}

	private void OnDragStart(Gesture gesture)
	{
		if (AzurWorld.IntegrateMgr.OnIsWaitingNetOption() || !isShowInteractPoint || m_isInBlackMask || GetIsInInteract())
		{
			return;
		}
		Vector2 screenPos = Vector2.zero;
		if (InputManager.IsEnableGamePad)
		{
			screenPos = InputManager.GetVirtualMousePosition();
		}
		else
		{
			screenPos.Set(Input.mousePosition.x, Input.mousePosition.y);
		}
		if (!CameraManager.mainCamera.ScreenRaycastByLayer(screenPos, "CharacterHit", out var hit))
		{
			return;
		}
		string key = hit.collider.gameObject.name;
		if (!m_colliderName2InteractPointIdDic.ContainsKey(key))
		{
			return;
		}
		int num = m_colliderName2InteractPointIdDic.get_Item(key);
		TDHomeDormFurnitureInteractpoint data = TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetData(num);
		if (!(data == null) && data.type == 2)
		{
			m_curDragInteractPointId = num;
			m_isInDrag = true;
			if (InputManager.IsEnableGamePad)
			{
				m_dragStartPos = InputManager.GetVirtualMousePosition();
			}
			else
			{
				m_dragStartPos = gesture.position;
			}
		}
	}

	private void OnDrag(Gesture gesture)
	{
		if (!AzurWorld.IntegrateMgr.OnIsWaitingNetOption() && m_isInDrag)
		{
			if (InputManager.IsEnableGamePad)
			{
				Vector2 vector = InputManager.GetVirtualMousePosition();
				m_dragLength.x = vector.x - m_dragStartPos.x;
				m_dragLength.y = vector.y - m_dragStartPos.y;
			}
			else
			{
				m_dragLength.x = gesture.position.x - m_dragStartPos.x;
				m_dragLength.y = gesture.position.y - m_dragStartPos.y;
			}
		}
	}

	private void OnDragEnd(Gesture gesture)
	{
		if (AzurWorld.IntegrateMgr.OnIsWaitingNetOption() || !m_isInDrag || m_dragLength.x + m_dragLength.y < 400f || m_curDragInteractPointId == -1)
		{
			return;
		}
		TDHomeDormFurnitureInteractpoint data = TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetData(m_curDragInteractPointId);
		if (data == null)
		{
			return;
		}
		m_curTDHomeDormFurnitureInteractPoint = data;
		if (m_curTDHomeDormFurnitureInteractPoint.blackin != 0f)
		{
			WorldAdapter.ShowBlackMaskPro(m_curTDHomeDormFurnitureInteractPoint.blackin / 2f, m_curTDHomeDormFurnitureInteractPoint.blackin, m_curTDHomeDormFurnitureInteractPoint.blackin / 2f, forbidInput: true, pauseTime: false);
			m_isInBlackMask = true;
			m_timerComponent.AddTimer("InteractStartBlackMaskFadeIn", (float time) =>
			{
				StartInteraction();
				m_timerComponent.RemoveTimer("InteractStartBlackMaskFadeIn");
			}, m_curTDHomeDormFurnitureInteractPoint.blackin);
		}
		else
		{
			StartInteraction();
		}
		m_interactDeltaTime = 0f;
		DestroyInteractPoint();
	}

	private void StartInteraction()
	{
		m_isInteracting = true;
		if (InputManager.IsEnableGamePad)
		{
			AudioManager.Play("Play_Motion_Basic_ClickSingle_Soft");
		}
		int dormStoryId = AzurWorld.HomeDormMgr.OnGetCurDormTimelineId();
		int fragid = m_curTDHomeDormFurnitureInteractPoint.fragid;
		AzurWorld.HomeDormMgr.OnPlayDormProcessFragIndex(dormStoryId, fragid);
		if (m_curTDHomeDormFurnitureInteractPoint.stockingFragId > 0)
		{
			m_isStockingMode = true;
		}
		string groupName = (m_isStockingMode ? "InteractionStocking" : "Interaction");
		ChangeBottomGamepadCuts(groupName);
		if (InputManager.IsEnableGamePad && !m_isStockingMode)
		{
			InputManager.SetVirtualMouseEnable(isEnable: false);
			InputManager.SetVirtualCursorVisible(isEnable: false);
		}
	}

	private void ExitStockingMode()
	{
		if (m_isStockingMode)
		{
			int dormStoryId = AzurWorld.HomeDormMgr.OnGetCurDormTimelineId();
			AzurWorld.HomeDormMgr.OnPlayDormProcessFragIndex(dormStoryId, m_curTDHomeDormFurnitureInteractPoint.endStocking);
			CreateInteractPoint();
			m_isStockingMode = false;
		}
	}

	private void OnUIClosed(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "pageMaskNoTimePause"))
		{
			m_isInBlackMask = false;
		}
	}

	private void OnFreedomDialogueStop(EFreedomDialogEvent eFreedomDialogEvent, VarList varList)
	{
		if (eFreedomDialogEvent == EFreedomDialogEvent.Stop && varList.GetInt(0) == m_curTDHomeDormFurnitureInteractPoint.clickText && !GetIsInInteract())
		{
			OnInteractFinish();
		}
	}

	private void OnAnimateChange(int layer, StateNotifyType notifyType, string stateName)
	{
	}

	private void OnInteractFinish()
	{
		if (m_isInteracting)
		{
			m_isInteracting = false;
			ChangeBottomGamepadCuts("Default");
			if (InputManager.IsEnableGamePad && !m_isStockingMode && m_rectUi.gameObject.activeSelf && OwnsVirtualCursor())
			{
				SetVirtualMouseEnable(enable: true);
			}
		}
	}

	private void CalculateInteractPointPosInfo()
	{
		m_interactPointLocalPosList.Clear();
		EntityHandle entityHandle = AzurWorld.HomeDormMgr.OnGetDormRole()?.Entity;
		if (entityHandle?.GetEntity<WorldEntity>() == null)
		{
			return;
		}
		BoxCollider[] componentsInChildren = entityHandle.GetEntity<WorldEntity>().transform.GetRawTransform().GetComponentsInChildren<BoxCollider>();
		foreach (int item in m_tdHomeDormFurniture.interactPoint)
		{
			TDHomeDormFurnitureInteractpoint data = TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetData(item);
			if (data == null)
			{
				continue;
			}
			if (data.stockingFragId > 0)
			{
				m_colliderName2InteractPointIdDic.set_Item("StockingInteractive", item);
				continue;
			}
			string collider = data.collider;
			m_colliderName2InteractPointIdDic.set_Item(collider, item);
			string collider2 = data.collider;
			Transform transform = null;
			BoxCollider[] array = componentsInChildren;
			foreach (BoxCollider boxCollider in array)
			{
				if (boxCollider.gameObject.name == collider2)
				{
					transform = boxCollider.transform;
				}
			}
			if (transform != null)
			{
				Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(transform.position);
				RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectInteractPoints, vector, CameraManager.uiCamera, out var localPoint);
				m_interactPointLocalPosList.Add(localPoint);
			}
		}
	}

	private void DestroyInteractPoint()
	{
		for (int i = 0; i < m_interactPointGoList.Count; i++)
		{
			m_interactPointGoList.get_Item(i).SetActive(value: false);
			m_interactPointGoPool.Enqueue(m_interactPointGoList.get_Item(i));
		}
		m_interactPointGoList.Clear();
	}

	private void CreateInteractPoint()
	{
		foreach (Vector2 interactPointLocalPos in m_interactPointLocalPosList)
		{
			GameObject gameObject;
			if (m_interactPointGoPool.Count > 0)
			{
				gameObject = m_interactPointGoPool.Dequeue();
				gameObject.SetActive(value: true);
			}
			else
			{
				gameObject = AzurAssets.Instantiate(m_imgInteractPoint.gameObject, isAsync: false, m_rectInteractPoints).Result;
			}
			m_interactPointGoList.Add(gameObject);
			gameObject.GetComponent<RectTransform>().anchoredPosition = interactPointLocalPos;
		}
	}

	private void InitDormPlayEvents()
	{
		EventAdapter<EHomeDormInteractPlayEvent>.GetInstance().RegisterEvent(EHomeDormInteractPlayEvent.CtrlShowInteractPoint, OnCtrlShowInteractPoint);
	}

	private void DisposeDormPlayEvents()
	{
		EventAdapter<EHomeDormInteractPlayEvent>.GetInstance().UnregisterEvent(EHomeDormInteractPlayEvent.CtrlShowInteractPoint, OnCtrlShowInteractPoint);
	}

	private void OnCtrlShowInteractPoint(EHomeDormInteractPlayEvent eHomeDormInteractPlayEvent, VarList varList)
	{
		isShowInteractPoint = varList.GetBool(0);
		if (!isShowInteractPoint)
		{
			HideStockingUI();
			DestroyInteractPoint();
		}
	}

	private void ReportHomeDormFurnitureInteractStatisticPoint()
	{
		HomeDormManager homeDormMgr = AzurWorld.HomeDormMgr;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		uint preVisitBuildGuid = homeDormMgr.preVisitBuildGuid;
		HomeBuildData buildData = store.GetBuildData(preVisitBuildGuid);
		uint buildId = buildData.buildId;
		string homeDormName = buildData.GetHomeDormName();
		int hero_id = homeDormMgr.OnGetCurRoleId();
		int curInteractionFurnitureId = homeDormMgr.CurInteractionFurnitureId;
		int id = m_curTDHomeDormFurnitureInteractPoint.id;
		int type = m_curTDHomeDormFurnitureInteractPoint.type;
		StatisticHomeDormFurnitureInteract statisticHomeDormFurnitureInteract = new StatisticHomeDormFurnitureInteract();
		statisticHomeDormFurnitureInteract.building_id = (int)buildId;
		statisticHomeDormFurnitureInteract.building_guid = preVisitBuildGuid.ToString();
		statisticHomeDormFurnitureInteract.dor_name = homeDormName;
		statisticHomeDormFurnitureInteract.hero_id = hero_id;
		statisticHomeDormFurnitureInteract.furniture_id = curInteractionFurnitureId;
		statisticHomeDormFurnitureInteract.act_type = type;
		statisticHomeDormFurnitureInteract.act_point_id = id;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EHomeDormFurnitureInteract, VarList.Get() < statisticHomeDormFurnitureInteract.building_id < statisticHomeDormFurnitureInteract.building_guid < statisticHomeDormFurnitureInteract.dor_name < statisticHomeDormFurnitureInteract.hero_id < statisticHomeDormFurnitureInteract.furniture_id < statisticHomeDormFurnitureInteract.act_type < statisticHomeDormFurnitureInteract.act_point_id);
	}

	private void ReportAchievementEnter()
	{
		AchievementStore.GetStore().Req_clientBehaviourRecord(15076, new int[1] { 1 }, null);
	}

	private void ReportAchievementRoleInteractTimes(int roleId)
	{
		AchievementStore.GetStore().Req_clientBehaviourRecord(15077, new int[2] { roleId, 1 }, null);
	}
}
