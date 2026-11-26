using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattleControlMobile : UIModule
{
	private const string ON_DOWN_LOCK = "onDown_Lock";

	private const string ON_UP_LOCK = "onUp_Lock";

	private const string ON_DOWN_FLYUP = "onDown_flyUp";

	private const string ON_UP_FLYUP = "onUp_flyUp";

	private const string ON_DOWN_FLYDOWN = "onDown_flyDown";

	private const string ON_UP_FLYDOWN = "onUp_flyDown";

	protected const string BTN_FLY_UP = "btnFlyUp";

	protected const string BTN_FLY_DOWN = "btnFlyDown";

	protected const string ATTACK_DARKEN = "attack_darken";

	protected LDragButton m_btnFlyUp;

	protected LDragButton m_btnFlyDown;

	private UIDarkenSafeHelper m_attackDarken;

	private LButton m_unlockBtn;

	private LButton m_lockBtn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnFlyUp = bind.GetComponent<LDragButton>("btnFlyUp");
		m_btnFlyDown = bind.GetComponent<LDragButton>("btnFlyDown");
		m_attackDarken = bind.GetComponent<UIDarkenSafeHelper>("attack_darken");
	}

	public override void Created()
	{
		m_attackDarken.SetGray();
		AddModule<ModuleSkyBattleDodgeSkillBtnMobile, GameObject>(this, bind.GetComponent<RectTransform>("transDodge").gameObject);
		AddModule<ModuleSkyBattleRushSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transRushSkill").gameObject);
		bind.SetAction("onDown_Lock", onDown_Lock);
		bind.SetAction("onUp_Lock", onUp_Lock);
		bind.SetAction("onDown_flyUp", DoFireFlyUpDown);
		bind.SetAction("onUp_flyUp", DoFireFlyUpUp);
		bind.SetAction("onDown_flyDown", DoFireFlyFallDown);
		bind.SetAction("onUp_flyDown", DoFireFlyFallUp);
		m_unlockBtn = bind.GetComponent<RectTransform>("bg_unlock").GetComponent<LButton>();
		m_lockBtn = bind.GetComponent<RectTransform>("bg_lock").GetComponent<LButton>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			RectTransform component = bind.GetComponent<RectTransform>("transFlyUp");
			if (component != null)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainFlyUp", 8, component, new Vector3(-8f, 60f, 0f), 1f, LuaCallMode.Self);
			}
			RectTransform component2 = bind.GetComponent<RectTransform>("transFlyDown");
			if (component2 != null)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainFlyFall", 8, component2, new Vector3(-4f, 50f, 0f), 1f, LuaCallMode.Self);
			}
			RectTransform component3 = bind.GetComponent<RectTransform>("transLock");
			if (component3 != null)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainLockTarget", 8, component3, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
			}
		}
		m_btnFlyUp?.BindInputKeyToSimulateDown(EInputKeyType.EMainFlyUp);
		m_btnFlyUp?.BindInputKeyToSimulateUp(EInputKeyType.EMainFlyUp);
		m_btnFlyDown?.BindInputKeyToSimulateDown(EInputKeyType.EMainFlyFall);
		m_btnFlyDown?.BindInputKeyToSimulateUp(EInputKeyType.EMainFlyFall);
		InputManager.AddKeyListener(EInputKeyType.EMainLockTarget, OnMainLockTarget);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		ClearAllModules();
		base.OnClose();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_btnFlyUp?.UnbindInputKeyToSimulateDown(EInputKeyType.EMainFlyUp);
		m_btnFlyUp?.UnbindInputKeyToSimulateUp(EInputKeyType.EMainFlyUp);
		m_btnFlyDown?.UnbindInputKeyToSimulateDown(EInputKeyType.EMainFlyFall);
		m_btnFlyDown?.UnbindInputKeyToSimulateUp(EInputKeyType.EMainFlyFall);
		InputManager.RemoveKeyListener(EInputKeyType.EMainLockTarget, OnMainLockTarget);
	}

	private void onDown_Lock()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainLockTarget, isPress: true);
		PointerEventData eventData = new PointerEventData(EventSystem.current);
		ExecuteEvents.Execute(m_unlockBtn.gameObject, eventData, ExecuteEvents.pointerDownHandler);
		ExecuteEvents.Execute(m_lockBtn.gameObject, eventData, ExecuteEvents.pointerDownHandler);
	}

	private void onUp_Lock()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainLockTarget, isPress: false);
		PointerEventData eventData = new PointerEventData(EventSystem.current);
		ExecuteEvents.Execute(m_unlockBtn.gameObject, eventData, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.Execute(m_unlockBtn.gameObject, eventData, ExecuteEvents.pointerClickHandler);
		ExecuteEvents.Execute(m_lockBtn.gameObject, eventData, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.Execute(m_lockBtn.gameObject, eventData, ExecuteEvents.pointerClickHandler);
	}

	private void OnMainLockTarget(bool isPress)
	{
		if (InputManager.IsEnableGamePad)
		{
			if (isPress)
			{
				m_lockBtn?.SimulateClick();
			}
			else
			{
				m_unlockBtn?.SimulateClick();
			}
		}
	}

	protected void DoFireFlyUpDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyUp, isPress: true);
	}

	protected void DoFireFlyUpUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyUp, isPress: false);
	}

	protected void DoFireFlyFallDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyFall, isPress: true);
	}

	protected void DoFireFlyFallUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyFall, isPress: false);
	}
}
