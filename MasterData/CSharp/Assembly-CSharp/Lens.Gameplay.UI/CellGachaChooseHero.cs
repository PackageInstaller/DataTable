using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellGachaChooseHero : UIModule
{
	protected const string CELL_GACHA_CHOOSE_ITEM = "cellGachaChooseItem";

	protected const string GO_SELECT = "go_select";

	protected const string BTN_MINUS = "btn_minus";

	protected const string TXT_SELECT_NUM = "txt_selectNum";

	protected const string GO_MINUS = "go_minus";

	protected const string GO_SELECT_NUM = "go_selectNum";

	protected const string BTN_CHECK = "btn_check";

	protected const string GO_UN_SELECT = "go_unSelect";

	protected UIBindingBinderWrap<CellGachaChooseItem> m_cellGachaChooseItem;

	protected GameObjectBinderWrapBool m_goSelect;

	protected LButtonBinderWrap<UnityAction> m_btnMinus;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectNum;

	protected GameObjectBinderWrapBool m_goMinus;

	protected GameObjectBinderWrapBool m_goSelectNum;

	protected LButtonBinderWrap<UnityAction> m_btnCheck;

	protected GameObjectBinderWrapBool m_goUnSelect;

	private int m_heroId;

	private int m_index;

	private Action<int> m_onMinusClick;

	private Action<int> m_onCellClick;

	private int m_lastMinusFrame = -1;

	private bool m_isMultiSelectMode;

	private bool m_isSingleSelected;

	private bool m_isMultiSelected;

	private bool m_isLongPressVisualActive;

	private bool m_wasBtnCheckActive;

	private bool m_enableMobileLongPress;

	private MobileTabHoverBlocker m_outerHoverBlocker;

	private MobileTabHoverBlocker m_innerHoverBlocker;

	private LTabItem m_tabItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellGachaChooseItem = new UIBindingBinderWrap<CellGachaChooseItem>("cellGachaChooseItem", bind, this);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_btnMinus = new LButtonBinderWrap<UnityAction>("btn_minus", bind);
		m_txtSelectNum = new LTextMeshProUGUIBinderWrap<string>("txt_selectNum", bind);
		m_goMinus = new GameObjectBinderWrapBool("go_minus", bind);
		m_goSelectNum = new GameObjectBinderWrapBool("go_selectNum", bind);
		m_btnCheck = new LButtonBinderWrap<UnityAction>("btn_check", bind);
		m_goUnSelect = new GameObjectBinderWrapBool("go_unSelect", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellGachaChooseItem.Dispose();
	}

	public override void Created()
	{
		m_btnMinus.Add = OnClickMinus;
		m_btnCheck.Add = OnClickCheck;
		m_enableMobileLongPress = !AppConfigManager.IsPcPlatformForUI;
		if (m_enableMobileLongPress)
		{
			CreateMobileHoverBlockers();
			ScreenTouch.OnUI_LongTapStart += OnLongPressStart;
			ScreenTouch.OnUI_StayEnd += OnLongPressEnd;
		}
		m_tabItem = gameObject.GetComponent<LTabItem>();
		m_tabItem.onClick.AddListener(OnClickTab);
		m_tabItem.onSelected.AddListener(OnSelectTab);
	}

	public override void Destroy()
	{
		m_btnMinus.Remove = OnClickMinus;
		m_btnCheck.Remove = OnClickCheck;
		if (m_enableMobileLongPress)
		{
			ScreenTouch.OnUI_LongTapStart -= OnLongPressStart;
			ScreenTouch.OnUI_StayEnd -= OnLongPressEnd;
		}
		EndLongPressVisual();
		DestroyMobileHoverBlockers();
		m_tabItem.onClick.RemoveListener(OnClickTab);
		m_tabItem.onSelected.RemoveListener(OnSelectTab);
		base.Destroy();
	}

	public void SetData(int heroId, int index, LTabGroup tabGroup)
	{
		m_heroId = heroId;
		m_index = index;
		m_isMultiSelectMode = false;
		m_isSingleSelected = false;
		m_isMultiSelected = false;
		m_goSelect.Value = false;
		UpdateUnSelectState();
		m_txtSelectNum.Value = "";
		m_cellGachaChooseItem.Value.onTabItemClick = OnInnerCellClick;
		m_cellGachaChooseItem.Value.SetData(heroId, index, tabGroup);
	}

	public void SetOnMinusClick(Action<int> callback)
	{
		m_onMinusClick = callback;
	}

	public void SetOnCellClick(Action<int> callback)
	{
		m_onCellClick = callback;
	}

	public void SetMultiSelectState(int selectCount, bool isMultiSelectMode)
	{
		bool flag = selectCount > 0;
		m_isMultiSelectMode = isMultiSelectMode;
		m_isMultiSelected = flag;
		m_goSelect.Value = flag;
		m_goMinus.Value = flag & isMultiSelectMode;
		m_goSelectNum.Value = flag;
		m_txtSelectNum.Value = (flag ? selectCount.ToString() : "");
		UpdateUnSelectState();
	}

	public void SetSelect(bool isSelect, bool showFrame, bool playAnimation = true)
	{
		m_isSingleSelected = isSelect;
		m_cellGachaChooseItem.Value.SetSelect(isSelect, showFrame, playAnimation);
		UpdateUnSelectState();
	}

	private void UpdateUnSelectState()
	{
		bool flag = (m_isMultiSelectMode ? m_isMultiSelected : (m_isSingleSelected || m_isMultiSelected));
		m_goUnSelect.Value = !flag;
	}

	private void OnClickMinus()
	{
		m_onMinusClick?.Invoke(m_heroId);
	}

	private void OnLongPressStart(Gesture gesture)
	{
		if (!m_enableMobileLongPress || gesture == null || gesture.go == null)
		{
			return;
		}
		GameObject gameObject = m_cellGachaChooseItem.Value.gameObject;
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		if (!(currentFirstPickedUIElement == null) && (!(currentFirstPickedUIElement != gameObject) || currentFirstPickedUIElement.transform.IsChildOf(gameObject.transform)))
		{
			LButton checkButton = GetCheckButton();
			if (!(checkButton != null) || (!(currentFirstPickedUIElement == checkButton.gameObject) && !currentFirstPickedUIElement.transform.IsChildOf(checkButton.transform)))
			{
				BeginLongPressVisual();
				AzurWorld.FlymsgManager.StartLongPress(gesture, 0.2f, OnLongPressTabItem);
			}
		}
	}

	private void OnLongPressTabItem()
	{
		EndLongPressVisual();
		OnClickCheck();
	}

	private void OnLongPressEnd(Gesture gesture)
	{
		EndLongPressVisual();
	}

	private void BeginLongPressVisual()
	{
		EndLongPressVisual();
		m_isLongPressVisualActive = true;
		SetTabItemHighlighted(highlighted: true);
		LButton checkButton = GetCheckButton();
		if (checkButton != null)
		{
			m_wasBtnCheckActive = checkButton.gameObject.activeSelf;
			checkButton.gameObject.SetActive(value: false);
		}
	}

	private void EndLongPressVisual()
	{
		if (m_isLongPressVisualActive)
		{
			m_isLongPressVisualActive = false;
			SetTabItemHighlighted(highlighted: false);
			LButton checkButton = GetCheckButton();
			if (checkButton != null)
			{
				checkButton.gameObject.SetActive(m_wasBtnCheckActive);
			}
		}
	}

	private void SetTabItemHighlighted(bool highlighted)
	{
		LTabItem component = gameObject.GetComponent<LTabItem>();
		SetTabItemTransitionState(component, highlighted);
		if (m_outerHoverBlocker != null)
		{
			m_outerHoverBlocker.AllowLongPressHighlight = highlighted;
		}
		LTabItem component2 = m_cellGachaChooseItem.Value.gameObject.GetComponent<LTabItem>();
		if (component2 != component)
		{
			SetTabItemTransitionState(component2, highlighted);
		}
		if (m_innerHoverBlocker != null)
		{
			m_innerHoverBlocker.AllowLongPressHighlight = highlighted;
		}
	}

	private void CreateMobileHoverBlockers()
	{
		LTabItem component = gameObject.GetComponent<LTabItem>();
		if (component != null)
		{
			m_outerHoverBlocker = CreateMobileHoverBlocker(component);
		}
		LTabItem component2 = m_cellGachaChooseItem.Value.gameObject.GetComponent<LTabItem>();
		if (component2 != null && component2 != component)
		{
			m_innerHoverBlocker = CreateMobileHoverBlocker(component2);
		}
	}

	private MobileTabHoverBlocker CreateMobileHoverBlocker(LTabItem tabItem)
	{
		MobileTabHoverBlocker mobileTabHoverBlocker = tabItem.gameObject.AddComponent<MobileTabHoverBlocker>();
		mobileTabHoverBlocker.onSuppressHover = () =>
		{
			SetTabItemTransitionState(tabItem, highlighted: false);
		};
		return mobileTabHoverBlocker;
	}

	private void DestroyMobileHoverBlockers()
	{
		if (m_outerHoverBlocker != null)
		{
			UnityEngine.Object.Destroy(m_outerHoverBlocker);
		}
		if (m_innerHoverBlocker != null)
		{
			UnityEngine.Object.Destroy(m_innerHoverBlocker);
		}
		m_outerHoverBlocker = null;
		m_innerHoverBlocker = null;
	}

	private static void SetTabItemTransitionState(LTabItem tabItem, bool highlighted)
	{
		if (tabItem == null || !tabItem.IsActive() || !tabItem.IsInteractable())
		{
			return;
		}
		switch (tabItem.transition)
		{
		case Selectable.Transition.ColorTint:
			if (tabItem.targetGraphic != null)
			{
				ColorBlock colors = tabItem.colors;
				Color color = (highlighted ? colors.highlightedColor : colors.normalColor);
				tabItem.targetGraphic.CrossFadeColor(color * colors.colorMultiplier, colors.fadeDuration, ignoreTimeScale: true, useAlpha: true);
			}
			break;
		case Selectable.Transition.SpriteSwap:
			if (tabItem.targetGraphic is Image image)
			{
				image.overrideSprite = (highlighted ? tabItem.spriteState.highlightedSprite : null);
			}
			break;
		case Selectable.Transition.Animator:
		{
			Animator component = tabItem.GetComponent<Animator>();
			if (!(component == null) && component.isActiveAndEnabled)
			{
				AnimationTriggers animationTriggers = tabItem.animationTriggers;
				component.ResetTrigger(animationTriggers.normalTrigger);
				component.ResetTrigger(animationTriggers.highlightedTrigger);
				component.ResetTrigger(animationTriggers.pressedTrigger);
				component.ResetTrigger(animationTriggers.selectedTrigger);
				component.ResetTrigger(animationTriggers.disabledTrigger);
				component.SetTrigger(highlighted ? animationTriggers.highlightedTrigger : animationTriggers.normalTrigger);
			}
			break;
		}
		}
	}

	private LButton GetCheckButton()
	{
		return m_btnCheck.bindData.obj as LButton;
	}

	private void OnClickCheck()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		using LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, m_heroId);
		luaOptions.table.Set("heroIdList", luaTable);
		luaOptions.table.Set("pageType", 2);
		UIManager.Open("pageHero", luaOptions);
	}

	private void OnInnerCellClick()
	{
		m_onCellClick?.Invoke(m_index);
	}

	private void OnClickTab()
	{
		if (InputManager.IsEnableGamePad)
		{
			m_cellGachaChooseItem.Value.GamepadSubmit();
		}
	}

	private void OnSelectTab()
	{
		(GetParentPage() as PageGachaChoose)?.OnTabHoverEnter(m_index);
	}
}
