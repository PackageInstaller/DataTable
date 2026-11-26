using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleLeftBottomFolder : UIModule
{
	protected const string ACTIVE_TOGGLE = "active_toggle";

	protected const string ACTIVE_FOLDER = "active_folder";

	protected const string FOLDER_IS_ON = "folder_isOn";

	protected const string ON_FOLDER_STATE_CHANGED = "on_folderStateChanged";

	protected const string ON_CLICK_BG = "on_clickBg";

	protected const string ACTIVE_LINE1 = "active_line1";

	protected const string ANIM_FOLDER_NAME = "anim_folder_name";

	protected const string ANIM_END = "anim_end";

	protected GameObjectBinderWrapBool m_activeToggle;

	protected GameObjectBinderWrapBool m_activeFolder;

	protected LToggleBinderWrapBool m_folderIsOn;

	protected LToggleBinderWrap<UnityAction<bool>> m_onFolderStateChanged;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected GameObjectBinderWrapBool m_activeLine1;

	protected LAnimationBinderWrap<string> m_animFolderName;

	protected LAnimationBinderWrap<UnityAction<string>> m_animEnd;

	protected const string RECT_FOLDER_CONTENT = "rect_folder_content";

	protected RectTransform m_rectFolderContent;

	private const string FOLDER_OUT_ANIM = "anim_maincity_main_LayoutControl_Folder_out";

	private const string FOLDER_IN_ANIM = "anim_maincity_main_LayoutControl_Folder_in";

	protected bool p_isFolderOpen;

	private bool m_bLeftHudFocus;

	private int m_inTouch;

	private bool m_isShowing;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectFolderContent = bind.GetComponent<RectTransform>("rect_folder_content");
		m_activeToggle = new GameObjectBinderWrapBool("active_toggle", bind);
		m_activeFolder = new GameObjectBinderWrapBool("active_folder", bind);
		m_folderIsOn = new LToggleBinderWrapBool("folder_isOn", bind);
		m_onFolderStateChanged = new LToggleBinderWrap<UnityAction<bool>>("on_folderStateChanged", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("on_clickBg", bind);
		m_activeLine1 = new GameObjectBinderWrapBool("active_line1", bind);
		m_animFolderName = new LAnimationBinderWrap<string>("anim_folder_name", bind);
		m_animEnd = new LAnimationBinderWrap<UnityAction<string>>("anim_end", bind);
	}

	public override void Created()
	{
	}

	private void OnFolderStateChanged(bool isOn)
	{
		if (p_isFolderOpen != isOn)
		{
			p_isFolderOpen = isOn;
			if (isOn)
			{
				m_activeFolder.Value = true;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnMainFolderShow);
				m_animFolderName.Value = "anim_maincity_main_LayoutControl_Folder_in";
				UpdateFolderSize();
				InputManager.AddAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMainMovement);
				InputManager.AddKeyListener(EInputKeyType.EMainEvade, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainJump, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainAttack, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainCountermeasures, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainSkill, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainUltimateSkill, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainPetSkill, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainPetSkillWithoutBattle, OnMainAction);
				InputManager.AddKeyListener(EInputKeyType.EMainPetBreakSkill, OnMainAction);
				m_inTouch = 0;
				ScreenTouch.OnUI_Touch += OnTouchStart;
				ScreenTouch.OnUI_TouchEnd += OnTouchEnd;
			}
			else
			{
				m_isShowing = false;
				m_animFolderName.Value = "anim_maincity_main_LayoutControl_Folder_out";
				m_folderIsOn.Value = false;
				InputManager.RemoveAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMainMovement);
				InputManager.RemoveKeyListener(EInputKeyType.EMainEvade, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainJump, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainAttack, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainCountermeasures, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainSkill, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainUltimateSkill, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainPetSkill, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainPetSkillWithoutBattle, OnMainAction);
				InputManager.RemoveKeyListener(EInputKeyType.EMainPetBreakSkill, OnMainAction);
				ScreenTouch.OnUI_Touch -= OnTouchStart;
				ScreenTouch.OnUI_TouchEnd -= OnTouchEnd;
			}
		}
	}

	private void OnAnimEnd(string animName)
	{
		if (!(animName == "anim_maincity_main_LayoutControl_Folder_in"))
		{
			if (animName == "anim_maincity_main_LayoutControl_Folder_out")
			{
				m_activeFolder.Value = false;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnMainFolderHide);
			}
		}
		else
		{
			m_isShowing = true;
		}
	}

	public override void OnShow()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			m_activeToggle.Value = false;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		OnFolderStateChanged(isOn: false);
		p_isFolderOpen = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_onFolderStateChanged.Add = OnFolderStateChanged;
		m_animEnd.Add = OnAnimEnd;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onFolderStateChanged.Remove = OnFolderStateChanged;
		m_animEnd.Remove = OnAnimEnd;
	}

	private void OnMainMovement(Vector2 axis)
	{
		if (!CheckLock() && !axis.Equals(Vector2.zero))
		{
			OnFolderStateChanged(isOn: false);
		}
	}

	private void OnMainAction(bool isPressed)
	{
		if (!CheckLock() && isPressed)
		{
			OnFolderStateChanged(isOn: false);
		}
	}

	protected bool CheckLock()
	{
		bool playerMouseLock = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.playerMouseLock;
		if (InputManager.ignoreLock)
		{
			return false;
		}
		return playerMouseLock;
	}

	private void OnAnyPageOpened(EUIStatus _, VarList args)
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if ((topPage == null || topPage.config.mode != EUIMode.Coexist) && !(topPage is PageMainCity))
		{
			OnFolderStateChanged(isOn: false);
		}
	}

	public void OnTouchStart(Gesture gesture)
	{
		if (m_isShowing && !(gesture.go == null) && gesture.go.transform.IsChildOf(gameObject.transform))
		{
			m_inTouch = 1;
			if (m_onFolderStateChanged.bindData.obj != null && m_onFolderStateChanged.bindData.obj is Selectable selectable && RectTransformUtility.RectangleContainsScreenPoint(selectable.transform as RectTransform, gesture.position, CameraManager.uiCamera))
			{
				m_inTouch |= 2;
				PointerEventData eventData = new PointerEventData(EventSystem.current);
				ExecuteEvents.Execute(selectable.gameObject, eventData, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute(selectable.gameObject, eventData, ExecuteEvents.selectHandler);
			}
		}
	}

	public void OnTouchEnd(Gesture gesture)
	{
		if (m_inTouch > 0)
		{
			if ((m_inTouch & 2) > 0 && m_onFolderStateChanged.bindData.obj != null && m_onFolderStateChanged.bindData.obj is Selectable selectable)
			{
				PointerEventData eventData = new PointerEventData(EventSystem.current);
				ExecuteEvents.Execute(selectable.gameObject, eventData, ExecuteEvents.pointerUpHandler);
				ExecuteEvents.Execute(selectable.gameObject, eventData, ExecuteEvents.pointerClickHandler);
				ExecuteEvents.Execute(selectable.gameObject, eventData, ExecuteEvents.deselectHandler);
			}
			else
			{
				OnFolderStateChanged(isOn: false);
			}
			m_inTouch = 0;
		}
	}

	public void UpdateFolderSize()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			return;
		}
		int num = 0;
		if (m_rectFolderContent == null)
		{
			return;
		}
		bool flag = false;
		RangeEnumerator enumerator = (0..m_rectFolderContent.childCount).GetEnumerator();
		while (enumerator.MoveNext())
		{
			int current = enumerator.Current;
			Transform child = m_rectFolderContent.GetChild(current);
			LayoutElement orAddComponent = child.gameObject.GetOrAddComponent<LayoutElement>();
			if (TryDetectHidden(child))
			{
				if (!orAddComponent.ignoreLayout)
				{
					orAddComponent.ignoreLayout = true;
					flag = true;
				}
				continue;
			}
			num++;
			if (orAddComponent.ignoreLayout)
			{
				orAddComponent.ignoreLayout = false;
				flag = false;
			}
		}
		bool isInDorm = AzurWorld.HomeDormMgr.IsInDorm;
		bool flag2 = (AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance())?.IsActive ?? false;
		HomeMainMode? homeMainMode = AzurWorld.HomeMgr?.curHomeMainMode;
		bool flag3 = !isInDorm && !flag2 && num > 0 && homeMainMode == HomeMainMode.None && !m_bLeftHudFocus && !InputManager.IsEnableGamePad;
		if (m_activeToggle.Value != flag3)
		{
			_ = $"[ModuleLeftBottomFolder] Toggle value changed: {m_activeToggle.Value} -> {flag3}, IsInDorm={isInDorm}, showCount={num}, IsMobile={AppConfigManager.IsMobilePlatformForUI}, " + $"homeMainMode={homeMainMode}, IsGamePad={InputManager.IsEnableGamePad}";
		}
		m_activeToggle.Value = flag3;
		m_activeLine1.Value = num > 3 && !InputManager.IsEnableGamePad;
		if (flag2 && (p_isFolderOpen || m_activeFolder.Value))
		{
			OnFolderStateChanged(isOn: false);
			m_activeFolder.Value = false;
		}
		if (InputManager.IsEnableGamePad && (p_isFolderOpen || m_activeFolder.Value))
		{
			OnFolderStateChanged(isOn: false);
			m_activeFolder.Value = false;
		}
		if (flag)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectFolderContent);
		}
	}

	private bool TryDetectHidden(Transform trans)
	{
		if (trans.gameObject.activeSelf)
		{
			if (trans.childCount == 0)
			{
				return true;
			}
			if (trans.childCount == 1)
			{
				return TryDetectHidden(trans.GetChild(0));
			}
			return false;
		}
		return true;
	}

	public void SetLeftHudFocus(bool bValue)
	{
		m_bLeftHudFocus = bValue;
	}
}
