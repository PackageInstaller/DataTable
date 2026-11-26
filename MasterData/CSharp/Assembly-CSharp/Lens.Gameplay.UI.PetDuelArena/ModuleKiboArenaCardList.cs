using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.LowLevel;

namespace Lens.Gameplay.UI.PetDuelArena;

public class ModuleKiboArenaCardList : UIModule, IModuleEventSystem<ModuleKiboArenaCardList.EUIClickType>, IUISystem
{
	public enum EUIClickType
	{
		Click,
		OnDrag,
		OnDragStart,
		OnDragEnd,
		OnPointerEnter,
		OnPointerExit
	}

	public class ArenaUIClickEventArgs : BaseModuleEventArgs
	{
		public int index;

		public Vector2 pos;

		public Vector3 worldPos;

		public int fingerId;

		public override void OnReset()
		{
			index = 0;
			pos = Vector2.zero;
			worldPos = Vector3.zero;
			fingerId = 0;
		}
	}

	protected const string PET_LIST = "petList";

	protected const string ON_CLICK_CONFIRM = "onClickConfirm";

	protected const string ON_CLICK_CANCEL = "onClickCancel";

	protected const string MOBILE_SUMMON_NODE = "mobileSummonNode";

	protected const string CANCEL_DRAG_AREA = "CancelDragArea";

	protected const string CANCEL_CARD = "CancelCard";

	protected const string CANCEL_CARD_DISPLAY = "cancelCardDisplay";

	protected const string ON_CLICK_PREV_CARD = "onClickPrevCard";

	protected const string ON_CLICK_NEXT_CARD = "onClickNextCard";

	protected const string ON_CLICK_SUMMON_PET = "onClickSummonPet";

	protected LListBinderModuleWrap<CellKiboArenaCard> m_petList;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected LButtonBinderWrap<UnityAction> m_onClickCancel;

	protected GameObjectBinderWrapBool m_mobileSummonNode;

	protected GameObjectBinderWrapBool m_cancelDragArea;

	protected GameObjectBinderWrapBool m_cancelCard;

	protected UIBindingBinderWrap<ModuleKiboCardDisplay> m_cancelCardDisplay;

	protected LButtonBinderWrap<UnityAction> m_onClickPrevCard;

	protected LButtonBinderWrap<UnityAction> m_onClickNextCard;

	protected LButtonBinderWrap<UnityAction> m_onClickSummonPet;

	protected const string CANCEL_DRAG_ANIMATOR = "cancelDragAnimator";

	protected const string ANIMATOR = "animator";

	protected const string RECT_CANCEL_CARD = "rect_CancelCard";

	protected const string RECT_CANCEL_DRAG_AREA = "rectCancelDragArea";

	protected const string CANVAS_GROUP = "canvasGroup";

	protected const string LIST_ARENA_PET = "listArena_pet";

	protected const string DRAG_RECT = "DragRect";

	protected Animator m_cancelDragAnimator;

	protected Animator m_animator;

	protected RectTransform m_rectCancelCard;

	protected RectTransform m_rectCancelDragArea;

	protected CanvasGroup m_canvasGroup;

	protected LList m_listArenaPet;

	protected RectTransform m_dragRect;

	public List<KiboDuelFormationPetInfo> formationList;

	private bool draggingSpawn;

	private ulong selectGuid;

	private int selectIndex;

	private TimerComponent m_timer;

	private int fingerId;

	private const int NO_DRAG_OWNER = -1;

	private int m_dragOwnerIndex = -1;

	private bool m_playingcardFx;

	private bool m_pendingRefresh;

	private HashSet<ulong> m_oldGuids = new HashSet<ulong>();

	private bool m_mainUIShowPlayed;

	private const string MOBILE_MOV_KIBO_GROUP = "Group_MoveKiboPos";

	private bool HasDragOwner => m_dragOwnerIndex != -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cancelDragAnimator = bind.GetComponent<Animator>("cancelDragAnimator");
		m_animator = bind.GetComponent<Animator>("animator");
		m_rectCancelCard = bind.GetComponent<RectTransform>("rect_CancelCard");
		m_rectCancelDragArea = bind.GetComponent<RectTransform>("rectCancelDragArea");
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvasGroup");
		m_listArenaPet = bind.GetComponent<LList>("listArena_pet");
		m_dragRect = bind.GetComponent<RectTransform>("DragRect");
		m_petList = new LListBinderModuleWrap<CellKiboArenaCard>("petList", bind, this);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClickConfirm", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("onClickCancel", bind);
		m_mobileSummonNode = new GameObjectBinderWrapBool("mobileSummonNode", bind);
		m_cancelDragArea = new GameObjectBinderWrapBool("CancelDragArea", bind);
		m_cancelCard = new GameObjectBinderWrapBool("CancelCard", bind);
		m_cancelCardDisplay = new UIBindingBinderWrap<ModuleKiboCardDisplay>("cancelCardDisplay", bind, this);
		m_onClickPrevCard = new LButtonBinderWrap<UnityAction>("onClickPrevCard", bind);
		m_onClickNextCard = new LButtonBinderWrap<UnityAction>("onClickNextCard", bind);
		m_onClickSummonPet = new LButtonBinderWrap<UnityAction>("onClickSummonPet", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_petList.Dispose();
		m_cancelCardDisplay.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		RegisterShortKey();
		m_petList.SetOnAddAction(OnPetListAdd);
		selectIndex = -1;
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonTryStart, RefreshSummonControl);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonConfirm, OnSummonConfirmed);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonCancel, OnSummonCanceled);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.RefreshHandCards, OnRefreshHandCards);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonStart, OnSummonStart);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.EnterNormal, OnEnterNormal);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.RefreshCardListSelect, OnRefreshCardListSelect);
		InitPetFormation(isInit: true);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		m_onClickConfirm.Add = OnClickMobileConfirm;
		m_onClickCancel.Add = OnClickMobileCancel;
		m_onClickPrevCard.Add = OnClickPrevCard;
		m_onClickNextCard.Add = OnClickNextCard;
		m_onClickSummonPet.Add = OnClickSummonPet;
		m_mobileSummonNode.Value = false;
		m_cancelDragArea.Value = false;
		m_cancelCard.Value = false;
		m_dragOwnerIndex = -1;
		m_timer.AddTimer("dragOwnerWatchdog", OnDragOwnerWatchdog, 0.2f);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (AzurWorld.KiboArenaSystemMgr.mainUIShowDispatched)
		{
			OnMainUIShow(EKiboArenaSystemEvent.MainUIShow, null);
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_mainUIShowPlayed = false;
		ReleaseDrag();
		m_playingcardFx = false;
		m_pendingRefresh = false;
		AzurWorld.KiboArenaSystemMgr.playingCardAnimation = false;
		m_oldGuids.Clear();
		UnRegisterShortKey();
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonTryStart, RefreshSummonControl);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonConfirm, OnSummonConfirmed);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonCancel, OnSummonCanceled);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.RefreshHandCards, OnRefreshHandCards);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonStart, OnSummonStart);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.EnterNormal, OnEnterNormal);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.RefreshCardListSelect, OnRefreshCardListSelect);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void InitPetFormation(bool isInit = false)
	{
		List<KiboDuelFormationPetInfo> cardList = AzurWorld.KiboArenaSystemMgr.GetCardList();
		formationList = cardList.ToList();
		m_petList.Count = formationList.Count;
	}

	private void OnPetListAdd(GameObject obj, int index, bool isReload, CellKiboArenaCard cell)
	{
		if (index < formationList.Count)
		{
			KiboDuelFormationPetInfo kiboDuelFormationPetInfo = formationList.get_Item(index);
			cell.SetData(kiboDuelFormationPetInfo, kiboDuelFormationPetInfo.guid, index);
		}
	}

	private void RegisterShortKey()
	{
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo1, OnKeyInput1);
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo2, OnKeyInput2);
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo3, OnKeyInput3);
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo4, OnKeyInput4);
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo5, OnKeyInput5);
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo6, OnKeyInput6);
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo7, OnKeyInput7);
		InputManager.AddKeyListener(EInputKeyType.ESelectKiBo8, OnKeyInput8);
	}

	private void UnRegisterShortKey()
	{
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo1, OnKeyInput1);
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo2, OnKeyInput2);
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo3, OnKeyInput3);
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo4, OnKeyInput4);
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo5, OnKeyInput5);
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo6, OnKeyInput6);
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo7, OnKeyInput7);
		InputManager.RemoveKeyListener(EInputKeyType.ESelectKiBo8, OnKeyInput8);
	}

	private void RefreshSummonControl(EKiboArenaSystemEvent e, VarList v)
	{
		int num = v.GetInt(0);
		bool flag = v.GetBool(1);
		bool flag2 = v.GetBool(2);
		if (selectIndex == num || num > formationList.Count - 1 || AzurWorld.KiboArenaSystemMgr.playingCardAnimation)
		{
			return;
		}
		KiboDuelFormationPetInfo kiboDuelFormationPetInfo = formationList.get_Item(num);
		selectGuid = kiboDuelFormationPetInfo.guid;
		if (!flag2 && !flag)
		{
			AzurWorld.KiboDuelSystemMgr.SetIsPlayAnimation(isPlay: true);
			m_timer.AddTimerOnce((float f) =>
			{
				AzurWorld.KiboDuelSystemMgr.SetIsPlayAnimation(isPlay: false);
			}, 0.05f);
		}
		if (!Macro.IsKiboRingSimulator || !(EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.aliveProperty.cost < 1f))
		{
			AudioManager.Play("Play_SFX_System_QiboChallenge_Card_Select");
			AzurWorld.KiboArenaSystemMgr.KiboSummonStart(selectGuid, flag, fingerId, flag2);
			selectIndex = num;
			RefreshPetListSelect(selectGuid);
		}
	}

	private void OnSummonConfirmed(EKiboArenaSystemEvent e, VarList v)
	{
		if (selectIndex == -1)
		{
			return;
		}
		ulong guid = v.GetUlong(0);
		selectIndex = -1;
		selectGuid = 0uL;
		fingerId = 0;
		ReleaseDrag();
		RefreshPetListSelect(0uL);
		CellKiboArenaCard cellKiboArenaCard = FindCellByGuid(guid);
		if (cellKiboArenaCard == null)
		{
			return;
		}
		m_playingcardFx = true;
		AzurWorld.KiboArenaSystemMgr.playingCardAnimation = true;
		cellKiboArenaCard.PlayCastAnim(null);
		m_timer.AddTimerOnce("castComplete", (float f) =>
		{
			m_playingcardFx = false;
			AzurWorld.KiboArenaSystemMgr.playingCardAnimation = false;
			if (m_pendingRefresh)
			{
				m_pendingRefresh = false;
				InitPetFormationWithAnim();
			}
		}, 0.8f);
	}

	private void OnSummonStart(EKiboArenaSystemEvent e, VarList v)
	{
		if (m_canvasGroup != null)
		{
			m_canvasGroup.interactable = false;
			m_canvasGroup.blocksRaycasts = false;
			m_animator?.SetBool("Fade", value: true);
		}
		bool flag = v.GetBool(1);
		if (!AppConfigManager.IsPcPlatformForUI && !flag)
		{
			m_mobileSummonNode.Value = true;
		}
		m_cancelDragArea.Value = flag;
		if (flag)
		{
			m_cancelDragAnimator?.SetBool("Hover", value: false);
			m_cancelDragAnimator?.SetBool("Show", value: true);
			m_timer.RemoveTimer("closeCancelDrag");
		}
		RefreshPageShortcut();
	}

	private void OnEnterNormal(EKiboArenaSystemEvent e, VarList v)
	{
		if (m_canvasGroup != null)
		{
			m_canvasGroup.interactable = true;
			m_canvasGroup.blocksRaycasts = true;
			m_animator?.SetBool("Fade", value: false);
		}
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_mobileSummonNode.Value = false;
		}
		m_cancelCard.Value = false;
		m_cancelDragAnimator?.SetBool("Hover", value: false);
		m_timer.AddTimerOnce("closeCancelDrag", (float f) =>
		{
			m_cancelDragArea.Value = false;
		}, 0.2f);
		RefreshPageShortcut();
	}

	private void OnRefreshHandCards(EKiboArenaSystemEvent e, VarList v)
	{
		m_timer.AddTimerOnce((float f) =>
		{
			if (m_playingcardFx)
			{
				m_pendingRefresh = true;
			}
			else
			{
				InitPetFormationWithAnim();
			}
		}, 0f);
	}

	private void InitPetFormationWithAnim()
	{
		m_oldGuids.Clear();
		if (formationList != null)
		{
			for (int i = 0; i < formationList.Count; i++)
			{
				m_oldGuids.Add(formationList.get_Item(i).guid);
			}
		}
		InitPetFormation();
		RefreshPetListSelect(selectGuid);
		if (m_petList.ModuleTable == null)
		{
			return;
		}
		bool flag = false;
		for (int j = 0; j < formationList.Count; j++)
		{
			ulong guid = formationList.get_Item(j).guid;
			CellKiboArenaCard cellKiboArenaCard = FindCellByGuid(guid);
			if (!m_oldGuids.Contains(guid))
			{
				cellKiboArenaCard?.PlayDrawAnim();
				flag = true;
			}
			else
			{
				cellKiboArenaCard?.PlayInitShow();
			}
		}
		if (!flag)
		{
			return;
		}
		m_playingcardFx = true;
		AzurWorld.KiboArenaSystemMgr.playingCardAnimation = true;
		m_timer.AddTimerOnce("drawComplete", (float f) =>
		{
			m_playingcardFx = false;
			AzurWorld.KiboArenaSystemMgr.playingCardAnimation = false;
			if (m_pendingRefresh)
			{
				m_pendingRefresh = false;
				InitPetFormationWithAnim();
			}
		}, 0.25f);
	}

	private CellKiboArenaCard FindCellByGuid(ulong guid)
	{
		if (m_petList.ModuleTable == null)
		{
			return null;
		}
		foreach (KeyValuePair<GameObject, CellKiboArenaCard> cell in m_petList.ModuleTable.GetCells())
		{
			if (cell.Value.guid == guid)
			{
				return cell.Value;
			}
		}
		return null;
	}

	private void OnSummonCanceled(EKiboArenaSystemEvent e, VarList v)
	{
		selectIndex = -1;
		selectGuid = 0uL;
		fingerId = 0;
		ReleaseDrag();
		m_cancelCard.Value = false;
		RefreshPetListSelect(0uL);
	}

	private void OnServerStatusChanged(EKiboDuelArenaEvent e, VarList v)
	{
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusFinish && gameObject != null)
		{
			ReleaseDrag();
			gameObject.SetActive(value: false);
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ShowKiboDescription, VarList.Get() < -1);
		}
	}

	private void RefreshPetListSelect(ulong guid)
	{
		if (m_petList.ModuleTable == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellKiboArenaCard> cell in m_petList.ModuleTable.GetCells())
		{
			cell.Value.RefreshSelectByGuid(guid);
		}
	}

	public void OnModuleEvent(UIEntity sender, EUIClickType eve, BaseModuleEventArgs args)
	{
		if (!(args is ArenaUIClickEventArgs e))
		{
			return;
		}
		switch (eve)
		{
		case EUIClickType.Click:
			OnCardClick(e.index);
			break;
		case EUIClickType.OnDrag:
			if (IsDragOwner(e.index))
			{
				fingerId = e.fingerId;
				OnCardDrag(e.index, e.pos);
			}
			break;
		case EUIClickType.OnDragStart:
			OnCardDragBegin(e.index);
			break;
		case EUIClickType.OnDragEnd:
			if (IsDragOwner(e.index))
			{
				OnCardDragEnd(e.pos);
				ReleaseDrag();
			}
			break;
		case EUIClickType.OnPointerEnter:
			OnPointerEnter(e);
			break;
		case EUIClickType.OnPointerExit:
			OnPointerExit(e);
			break;
		}
	}

	private void OnCardClick(int index)
	{
		if (AzurWorld.KiboArenaSystemMgr.isInAutoBattle || LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning") || draggingSpawn)
		{
			return;
		}
		if (selectIndex == index)
		{
			if (!LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
			{
				AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
			}
		}
		else
		{
			AzurWorld.KiboArenaSystemMgr.OnKiboCardClick(index);
		}
	}

	private void OnCardDragBegin(int index)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			if (!KiboDuelAPI.CanSummon())
			{
				WorldAdapter.ShowFlyMsg("notice_kibo_duel_in_battle_15", isWordsKey: true, null, 2f);
			}
			else if (!HasDragOwner)
			{
				m_dragOwnerIndex = index;
				AzurWorld.KiboDuelSystemMgr.isDraggingCard = true;
				draggingSpawn = true;
			}
		}
	}

	private bool IsDragOwner(int index)
	{
		if (HasDragOwner)
		{
			return m_dragOwnerIndex == index;
		}
		return false;
	}

	private void ReleaseDrag()
	{
		m_dragOwnerIndex = -1;
		draggingSpawn = false;
		AzurWorld.KiboDuelSystemMgr.isDraggingCard = false;
	}

	private void OnDragOwnerWatchdog(float deltaTime)
	{
		if (HasDragOwner)
		{
			bool flag = ScreenTouch.instance.center.GetFingerCount() > 0;
			if (InputManager.IsEnableGamePad && InputManager.IsEnableVirtualMouse)
			{
				flag = InputManager.GetVirtualMouseButton(MouseButton.Left);
			}
			if (!flag)
			{
				AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
				ReleaseDrag();
			}
		}
	}

	private void OnCardDrag(int index, Vector2 screenPos)
	{
		if (!draggingSpawn)
		{
			m_cancelCard.Value = false;
			return;
		}
		AzurWorld.KiboDuelSystemMgr.isDraggingCard = true;
		RectTransform dragRect = m_dragRect;
		_ = (parent as Page).gameObject.transform;
		Camera uiCamera = CameraManager.uiCamera;
		RectTransform rectCancelDragArea = m_rectCancelDragArea;
		if (AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.Summon)
		{
			bool flag = RectTransformUtility.RectangleContainsScreenPoint(rectCancelDragArea, screenPos, uiCamera);
			m_cancelCard.Value = flag;
			m_cancelDragAnimator?.SetBool("Hover", flag);
			if (flag)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(gameObject.transform as RectTransform, screenPos, uiCamera, out var localPoint);
				m_rectCancelCard.localPosition = localPoint;
				m_cancelCardDisplay.Value.SetGuid(selectGuid);
			}
		}
		else
		{
			m_cancelCard.Value = false;
		}
		if (!RectTransformUtility.RectangleContainsScreenPoint(dragRect, screenPos, uiCamera) && (selectIndex == -1 || (!AzurWorld.KiboDuelSystemMgr.isDragSummoning && selectIndex != index)) && !AzurWorld.KiboArenaSystemMgr.KiboSummonTryStart(index, isDrag: true))
		{
			ReleaseDrag();
		}
	}

	private void OnCardDragEnd(Vector2 screenPos)
	{
		AzurWorld.KiboDuelSystemMgr.isDraggingCard = false;
		if (draggingSpawn)
		{
			draggingSpawn = false;
			RectTransform rectCancelDragArea = m_rectCancelDragArea;
			Camera uiCamera = CameraManager.uiCamera;
			if (!RectTransformUtility.RectangleContainsScreenPoint(rectCancelDragArea, screenPos, uiCamera) && selectIndex != -1)
			{
				AzurWorld.KiboArenaSystemMgr.KiBoSummonTryConfirm(isMobile: false, isDrag: true);
			}
			else
			{
				AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
			}
		}
	}

	private void OnPointerEnter(ArenaUIClickEventArgs param)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle && param.index >= 0 && param.index < formationList.Count)
		{
			int index = param.index;
			KiboDuelFormationPetInfo kiboDuelFormationPetInfo = formationList.get_Item(param.index);
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ShowKiboDescription, VarList.Get() < index < param.worldPos < kiboDuelFormationPetInfo);
		}
	}

	private void OnPointerExit(ArenaUIClickEventArgs param)
	{
		int index = param.index;
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ShowKiboDescription, VarList.Get() < index);
	}

	private void OnKeyInput1(bool press)
	{
		OnKeyInput(0);
	}

	private void OnKeyInput2(bool press)
	{
		OnKeyInput(1);
	}

	private void OnKeyInput3(bool press)
	{
		OnKeyInput(2);
	}

	private void OnKeyInput4(bool press)
	{
		OnKeyInput(3);
	}

	private void OnKeyInput5(bool press)
	{
		OnKeyInput(4);
	}

	private void OnKeyInput6(bool press)
	{
		OnKeyInput(5);
	}

	private void OnKeyInput7(bool press)
	{
		OnKeyInput(6);
	}

	private void OnKeyInput8(bool press)
	{
		OnKeyInput(7);
	}

	private void OnKeyInput(int index)
	{
		AzurWorld.KiboArenaSystemMgr.OnKiboCardClick(index);
	}

	private void OnClickMobileConfirm()
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			AzurWorld.KiboArenaSystemMgr.KiBoSummonTryConfirm();
		}
	}

	private void OnClickMobileCancel()
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
		}
	}

	private void OnMainUIShow(EKiboArenaSystemEvent e, VarList v)
	{
		if (m_mainUIShowPlayed || m_petList.ModuleTable == null)
		{
			return;
		}
		m_mainUIShowPlayed = true;
		AudioManager.Play("Play_SFX_System_QiboBattle_28_GameCard_In");
		m_timer.AddTimerOnce((float time) =>
		{
			m_animator.SetBool("Show", value: true);
			m_animator.SetBool("Fade", value: false);
		}, 0.1f);
		AzurWorld.KiboArenaSystemMgr.playingCardAnimation = true;
		m_playingcardFx = true;
		foreach (KeyValuePair<GameObject, CellKiboArenaCard> cell2 in m_petList.ModuleTable.GetCells())
		{
			cell2.Value.PlayInitHide();
		}
		m_timer.AddTimerOnce((float f) =>
		{
			if (m_petList.ModuleTable != null)
			{
				for (int i = 0; i < formationList.Count; i++)
				{
					CellKiboArenaCard cell = m_petList.ModuleTable.GetCellByIndex(i);
					if (cell != null)
					{
						float interval = (float)i * 0.033f;
						m_timer.AddTimerOnce((float num) =>
						{
							cell?.PlayShow();
						}, interval);
					}
				}
				m_playingcardFx = false;
			}
		}, 0.2f);
		m_canvasGroup.interactable = false;
		m_canvasGroup.blocksRaycasts = false;
		m_timer.AddTimerOnce((float f) =>
		{
			AzurWorld.KiboArenaSystemMgr.playingCardAnimation = false;
			m_canvasGroup.interactable = true;
			m_canvasGroup.blocksRaycasts = true;
		}, 1.25f);
	}

	public bool OnPageGamepadEsc()
	{
		EKiboArenaSystemUIState curStateType = AzurWorld.KiboArenaSystemMgr.CurStateType;
		if ((curStateType == EKiboArenaSystemUIState.Summon || curStateType == EKiboArenaSystemUIState.SwapSummon) && !AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
			return true;
		}
		return false;
	}

	public void RefreshPageShortcut()
	{
		if (parent is PagePetDuel pagePetDuel)
		{
			pagePetDuel.RefreshShortcut();
		}
		RefreshPadShortCuts_Mobile();
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		if (!InputManager.IsEnableGamePad)
		{
			GetCurrentSelectedCard().Item2?.OnPointerExit();
		}
	}

	private void OnRefreshCardListSelect(EKiboArenaSystemEvent e, VarList v)
	{
		if (m_petList.ModuleTable == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellKiboArenaCard> cell in m_petList.ModuleTable.GetCells())
		{
			cell.Value.SetSelected(selected: false);
		}
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ShowKiboDescription, VarList.Get() < -1);
	}

	private (int, CellKiboArenaCard) GetCurrentSelectedCard()
	{
		for (int i = 0; i < m_petList.Count; i++)
		{
			CellKiboArenaCard cellByIndex = m_petList.ModuleTable.GetCellByIndex(i);
			if (cellByIndex != null && cellByIndex.IsSelect)
			{
				return (i, cellByIndex);
			}
		}
		return (-1, null);
	}

	public (int, CellKiboArenaCard) GamepadDeselectCurrentCard()
	{
		var (item, cellKiboArenaCard) = GetCurrentSelectedCard();
		if (cellKiboArenaCard != null)
		{
			if (AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.Summon)
			{
				cellKiboArenaCard.SetSelected(selected: false);
			}
			else
			{
				cellKiboArenaCard.OnPointerExit();
			}
		}
		return (item, cellKiboArenaCard);
	}

	public void GamepadSelectCard(int index)
	{
		if (m_petList.ModuleTable.TryGetCell(index, out var cell))
		{
			if (AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.Summon)
			{
				cell.SetSelected(selected: true);
				OnKeyInput(index);
			}
			else
			{
				cell.OnPointerEnter();
			}
		}
	}

	private void OnClickPrevCard()
	{
		if (InputManager.IsEnableGamePad && !AzurWorld.KiboArenaSystemMgr.isInAutoBattle && AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.Normal)
		{
			int count = m_petList.Count;
			if (count > 0)
			{
				int item = GamepadDeselectCurrentCard().Item1;
				int index = ((item < 0) ? (count - 1) : ((item + count - 1) % count));
				GamepadSelectCard(index);
			}
		}
	}

	private void OnClickNextCard()
	{
		if (InputManager.IsEnableGamePad && !AzurWorld.KiboArenaSystemMgr.isInAutoBattle && AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.Normal)
		{
			int count = m_petList.Count;
			if (count > 0)
			{
				int item = GamepadDeselectCurrentCard().Item1;
				int index = ((item >= 0) ? ((item + 1) % count) : 0);
				GamepadSelectCard(index);
			}
		}
	}

	private void OnClickSummonPet()
	{
		if (!InputManager.IsEnableGamePad || AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			return;
		}
		switch (AzurWorld.KiboArenaSystemMgr.CurStateType)
		{
		case EKiboArenaSystemUIState.SwapSummon:
			return;
		case EKiboArenaSystemUIState.Summon:
			AzurWorld.KiboArenaSystemMgr.KiBoSummonTryConfirm();
			return;
		}
		int item = GetCurrentSelectedCard().Item1;
		if (item >= 0)
		{
			OnKeyInput(item);
		}
	}

	private void RefreshPadShortCuts_Mobile()
	{
		if (AppConfigManager.IsMobilePlatformForUI && inputActionBinding != null)
		{
			EKiboArenaSystemUIState curStateType = AzurWorld.KiboArenaSystemMgr.CurStateType;
			string groupName = string.Empty;
			if (curStateType == EKiboArenaSystemUIState.Summon || curStateType == EKiboArenaSystemUIState.SwapSummon)
			{
				groupName = "Group_MoveKiboPos";
			}
			inputActionBinding.SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		}
	}
}
