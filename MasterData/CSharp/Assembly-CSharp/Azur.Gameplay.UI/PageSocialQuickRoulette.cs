using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Azur.Gameplay.UI;

[CSPage("pageSocialQuickRoulette")]
public class PageSocialQuickRoulette : Page, IUpdateSystem, ICheckable, IModuleEventSystem<ESocialRoulette>, IUISystem
{
	private const string ON_CLICK_MASK = "onClick_mask";

	private const string ON_CLICK_EDIT = "onClick_edit";

	private const string ON_CLICK_CHANGE = "onClick_change";

	private const string ACTIVE_CHANGE = "active_change";

	private const string ACTIVE_TITLE_1 = "active_title_1";

	private const string ACTIVE_TITLE_2 = "active_title_2";

	private const string ACTIVE_EDITOR_SINGLE = "active_editor_single";

	private const string ACTIVE_EDITOR_MULTI = "active_editor_multi";

	private const string TXT_ROULETTE_TITLE = "txt_rouletteTitle";

	protected const string RECT_ROULETTE = "rect_roulette";

	private LButtonBinderWrap<UnityAction> m_onClickMask;

	private LButtonBinderWrap<UnityAction> m_onClickEdit;

	private LButtonBinderWrap<UnityAction> m_onClickChange;

	private GameObjectBinderWrapBool m_activeChange;

	private GameObjectBinderWrapBool m_activeTitle1;

	private GameObjectBinderWrapBool m_activeTitle2;

	private GameObjectBinderWrapBool m_activeEditorSingle;

	private GameObjectBinderWrapBool m_activeEditorMulti;

	private LTextMeshProUGUIBinderWrap<string> m_txtRouletteTitle;

	protected RectTransformBinderWrapVector2 m_rectRoulette;

	private const string ANI_PAGE_MOUNT_ROULETTE = "ani_pageMountRoulette";

	private const string ANI_MODULE_ROULETTE = "ani_moduleMountRoulette";

	private Animation m_aniPageMountRoulette;

	private Animation m_aniModuleRoulette;

	public const string NAME = "pageSocialQuickRoulette";

	protected LRoulette moduleSocialQuickRoulette;

	private TableComponent<CellSocialRoulette> m_TableActionAndAnim;

	private Dictionary<uint, CellSocialRoulette> m_CacheTableActionAndAnim;

	private bool isPause;

	private TimerComponent m_timerComponent;

	private bool isSelecting;

	private uint lastSelectIdx;

	private bool m_hasSelected;

	private Action<ulong> changeAction;

	private ulong targetPlayerId;

	public bool needChangeSelect;

	public bool isWaitForClose;

	public bool isShow;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniPageMountRoulette = bind.GetComponent<Animation>("ani_pageMountRoulette");
		m_aniModuleRoulette = bind.GetComponent<Animation>("ani_moduleMountRoulette");
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
		m_onClickEdit = new LButtonBinderWrap<UnityAction>("onClick_edit", bind);
		m_onClickChange = new LButtonBinderWrap<UnityAction>("onClick_change", bind);
		m_activeChange = new GameObjectBinderWrapBool("active_change", bind);
		m_activeTitle1 = new GameObjectBinderWrapBool("active_title_1", bind);
		m_activeTitle2 = new GameObjectBinderWrapBool("active_title_2", bind);
		m_activeEditorSingle = new GameObjectBinderWrapBool("active_editor_single", bind);
		m_activeEditorMulti = new GameObjectBinderWrapBool("active_editor_multi", bind);
		m_txtRouletteTitle = new LTextMeshProUGUIBinderWrap<string>("txt_rouletteTitle", bind);
		m_rectRoulette = new RectTransformBinderWrapVector2("rect_roulette", bind);
	}

	public override void Created()
	{
		needChangeSelect = true;
		m_TableActionAndAnim = AddComponent<TableComponent<CellSocialRoulette>>();
		m_CacheTableActionAndAnim = new Dictionary<uint, CellSocialRoulette>();
		moduleSocialQuickRoulette = bind.GetComponent<LRoulette>("moduleSocialQuickRoulette");
		m_timerComponent = AddComponent<TimerComponent>();
		EventAdapter<EQuickRouletteEvent>.instance.Listen(EQuickRouletteEvent.updateWheelData, OnEventRefreshSocialWheel);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		m_onClickMask.Add = OnClickBack;
		m_onClickEdit.Add = OnEditPage;
		m_onClickChange.Add = OnChangePage;
		bind.GetComponent<RectTransform>("reddotSmall").gameObject.SetActive(value: false);
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (changeAction != null)
		{
			m_aniModuleRoulette.Play("anim_mountwheel_switch_in1");
		}
		else
		{
			m_aniModuleRoulette.Play("anim_mountwheel_in");
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (!InputManager.IsEnableGamePad)
		{
			float y = Screen.height / 2;
			float x = Screen.width / 2;
			Mouse.current.WarpCursorPosition(new Vector2(x, y));
		}
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRStickMove);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerRouletteSwitcherEdit, OnPageControllerRouletteSwitcherEdit);
		if (options is SocialQuickRouletteOptions socialQuickRouletteOptions)
		{
			changeAction = socialQuickRouletteOptions.changeAction;
			targetPlayerId = socialQuickRouletteOptions.targetPlayerId;
		}
		if (changeAction != null)
		{
			m_activeChange.Value = true;
			m_activeTitle1.Value = false;
			m_activeTitle2.Value = false;
			m_activeEditorSingle.Value = false;
			m_activeEditorMulti.Value = true;
		}
		else
		{
			m_activeChange.Value = false;
			m_activeTitle1.Value = true;
			m_activeTitle2.Value = true;
			m_activeEditorSingle.Value = true;
			m_activeEditorMulti.Value = false;
		}
		isShow = true;
		isPause = false;
		isWaitForClose = false;
		InitData();
		if ((bool)inputActionBinding)
		{
			inputActionBinding.RefreshActiveControlObjects();
		}
		AzurWorld.Instance.PauseWorld();
		RefreshGamePadVisible();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterListeners();
	}

	public override void OnHide()
	{
		base.OnHide();
		isShow = false;
		AzurWorld.Instance.ResumeWorld();
	}

	public override void OnClose()
	{
		base.OnClose();
		isShow = false;
		AzurWorld.Instance.ResumeWorld();
		moduleSocialQuickRoulette = null;
		if (m_timerComponent != null)
		{
			m_timerComponent.ClearTimer();
		}
		m_onClickMask.Remove = OnClickBack;
		m_onClickEdit.Remove = OnEditPage;
		m_onClickChange.Remove = OnChangePage;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		EventAdapter<EQuickRouletteEvent>.instance.Cancel(EQuickRouletteEvent.updateWheelData, OnEventRefreshSocialWheel);
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRStickMove);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerRouletteSwitcherEdit, OnPageControllerRouletteSwitcherEdit);
		RemoveListeners();
		OnCloseCallback();
		if (!UIManager.IsPageShowed("pageControllerRouletteSwitcher"))
		{
			UIManager.RecoverMainCityPage();
		}
	}

	public void OnUpdate(float time)
	{
		if (moduleSocialQuickRoulette != null && !isPause)
		{
			moduleSocialQuickRoulette.CallUpdateRouletteEffect();
			int selectIndex = moduleSocialQuickRoulette.GetSelectIndex();
			if (selectIndex > 0)
			{
				lastSelectIdx = (uint)selectIndex;
			}
		}
	}

	public void OnModuleEvent(UIEntity sender, ESocialRoulette eve, BaseModuleEventArgs args)
	{
		if (eve == ESocialRoulette.ClickSelected)
		{
			SocialRouletteArgs socialRouletteArgs = args as SocialRouletteArgs;
			if (options != null && options is SocialQuickRouletteOptions socialQuickRouletteOptions && socialQuickRouletteOptions.forbiddenType.Contains(socialRouletteArgs.type))
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_nestcoop_no_social_action"));
				return;
			}
			if (socialRouletteArgs.id == 0)
			{
				UIManager.Close("pageSocialQuickRoulette");
				return;
			}
			AudioManager.Play("Play_SFX_System_UI_SocialRoulette_Tab_Use");
			StoreManager.GetStore<SocialRouletteStore>().SetCurrentIndex(socialRouletteArgs.index);
			StoreManager.GetStore<SocialRouletteStore>().RequestPlayByWheelSlot(socialRouletteArgs.index);
		}
	}

	public void InitData()
	{
		moduleSocialQuickRoulette.InitMountList(ECommonRouletteType.QuickRoulette, AddSocialActionAndAnim);
		m_hasSelected = false;
		UpdateTitleText("ui_controller_roulette_title_select");
	}

	private string GetText(string textKey)
	{
		TDWords data = TDWordsTable.GetData(textKey);
		if (!(data != null))
		{
			return textKey;
		}
		return data.words?.value;
	}

	private void AddSocialActionAndAnim(GameObject go, int index, bool isAnim)
	{
		CellSocialRoulette cellSocialRoulette = m_TableActionAndAnim.Spawn(go, index);
		cellSocialRoulette.InitCell(isInit: true, index);
		if (options != null && options is SocialQuickRouletteOptions socialQuickRouletteOptions)
		{
			cellSocialRoulette.SetForbidden(socialQuickRouletteOptions.forbiddenType);
		}
		index++;
		m_CacheTableActionAndAnim.Add((uint)index, cellSocialRoulette);
	}

	private void OnEventRefreshSocialWheel(EQuickRouletteEvent id, VarList args)
	{
		for (int i = 0; i < moduleSocialQuickRoulette.maxCount; i++)
		{
			uint key = (uint)(i + 1);
			m_CacheTableActionAndAnim.get_Item(key).InitCell(isInit: false, i);
			if (options != null && options is SocialQuickRouletteOptions socialQuickRouletteOptions)
			{
				m_CacheTableActionAndAnim.get_Item(key).SetForbidden(socialQuickRouletteOptions.forbiddenType);
			}
		}
	}

	private void OnClickBack()
	{
		UIManager.Close(name);
	}

	private void OnRStickMove(Vector2 data)
	{
		if (!m_hasSelected && InputManager.IsEnableGamePad)
		{
			if (!isSelecting && !data.isZero())
			{
				isSelecting = true;
				UpdateTitleText("ui_controller_roulette_title_confirm");
			}
			else if (isSelecting && data.isZero())
			{
				UpdateTitleText("ui_controller_roulette_title_select");
				DetermineRouletteTarget(lastSelectIdx);
				m_hasSelected = true;
			}
		}
	}

	private void DetermineRouletteTarget(uint targetIdx)
	{
		if (moduleSocialQuickRoulette != null && !isPause && m_CacheTableActionAndAnim.TryGetValue(targetIdx, out var value))
		{
			value.ControllerSelected();
		}
	}

	private void OnPageControllerRouletteSwitcherEdit(bool isPress)
	{
		if (isPress)
		{
			OnEditPage();
		}
	}

	private void RefreshGamePadVisible()
	{
		if (InputManager.IsEnableGamePad)
		{
			m_rectRoulette.Value = new Vector2(1.1f, 72.1f);
		}
		else
		{
			m_rectRoulette.Value = new Vector2(3f, 72.1f);
		}
	}

	private void UpdateTitleText(string key)
	{
		m_txtRouletteTitle.Value = ControllerRouletteCommon.GetText(key);
	}

	private void OnEditPage()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer) && !AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_social_battle_forbidden"));
			return;
		}
		isPause = true;
		m_aniPageMountRoulette.Stop();
		m_aniPageMountRoulette.Play("anim_mountwheel_hide");
		SocialQuickRouletteOptions options = ClassManager.Get<SocialQuickRouletteOptions>();
		options.OnReset();
		if (!InputManager.IsEnableGamePad)
		{
			options.socialQuickEditCloseCallback = () =>
			{
				if (this != null)
				{
					isPause = false;
					m_aniPageMountRoulette.Stop();
					m_aniPageMountRoulette.Play("anim_mountwheel_show");
				}
			};
		}
		if (m_timerComponent != null)
		{
			m_timerComponent.AddTimerOnce("social_quick_open_edit", (float deltaTime) =>
			{
				UIManager.Open("pageSocialEditRoulette", options);
			}, 0.1f);
		}
		else
		{
			UIManager.Open("pageSocialEditRoulette", options);
		}
	}

	private void OnChangePage()
	{
		UIManager.Close(name);
		changeAction?.Invoke(targetPlayerId);
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RefreshGamePadVisible();
	}
}
