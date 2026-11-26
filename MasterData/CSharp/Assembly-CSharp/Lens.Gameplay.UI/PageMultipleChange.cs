using System;
using Azur.Gameplay;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageMultipleChange")]
public class PageMultipleChange : Page
{
	private const string BTN_CLOSE = "btn_close";

	private const string ON_SELECT_TIP_TYPE_TAB = "onSelectTipTypeTab";

	private const string CUR_SELECT_TAD_TYPE_TAB = "cur_select_type_tab";

	private const string BTN_CONFIRM = "btn_confirm";

	private const string BTN_LINE = "btn_line";

	private const string TXT_LINE = "txt_line";

	private const string BTN_UNSELECT_CONFIRM = "btn_unselect_line";

	private const string TXT_UNSELECT_LINE = "txt_unselect_line";

	private const string BTN_SINGLE_OFF = "btn_sinle_off";

	private const string BTN_MULTI_OFF = "btn_multi_off";

	private const string ACTIVE_MULTI_EFFECT = "active_multi_effect";

	private const string ACTIVE_SINGLE_EFFECT = "active_single_effect";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTipTypeTab;

	private LTabGroupBinderWrapInt m_curSelectTadTypeTab;

	private LButtonBinderWrap<UnityAction> m_btnConfirm;

	private LButtonBinderWrap<UnityAction> m_btnLine;

	private LTextMeshProUGUIBinderWrap<string> m_txtLine;

	private LButtonBinderWrap<UnityAction> m_btnUnselectLine;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnselectLine;

	private LButtonBinderWrap<UnityAction> m_btnSingleOff;

	private LButtonBinderWrap<UnityAction> m_btnMultiOff;

	private GameObjectBinderWrapBool m_activeMultiEffect;

	private GameObjectBinderWrapBool m_activeSingleEffect;

	private int m_tabId;

	private int m_curLine;

	private Action m_onInputInitFinished;

	private Action m_onNavInitCompleted;

	private bool m_inputBindingInited;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_onSelectTipTypeTab = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTipTypeTab", bind);
		m_curSelectTadTypeTab = new LTabGroupBinderWrapInt("cur_select_type_tab", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_btnLine = new LButtonBinderWrap<UnityAction>("btn_line", bind);
		m_txtLine = new LTextMeshProUGUIBinderWrap<string>("txt_line", bind);
		m_btnUnselectLine = new LButtonBinderWrap<UnityAction>("btn_unselect_line", bind);
		m_txtUnselectLine = new LTextMeshProUGUIBinderWrap<string>("txt_unselect_line", bind);
		m_btnSingleOff = new LButtonBinderWrap<UnityAction>("btn_sinle_off", bind);
		m_btnMultiOff = new LButtonBinderWrap<UnityAction>("btn_multi_off", bind);
		m_activeMultiEffect = new GameObjectBinderWrapBool("active_multi_effect", bind);
		m_activeSingleEffect = new GameObjectBinderWrapBool("active_single_effect", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_btnClose.Add = OnClickClose;
		m_btnConfirm.Add = OnClickConfirm;
		m_btnLine.Add = OnClickChangeLine;
		m_btnUnselectLine.Add = OnClickUnselectLine;
		m_btnSingleOff.Add = OnClickSingleOff;
		m_btnMultiOff.Add = OnClickMultiOff;
		m_onSelectTipTypeTab.Add = OnSelectTabId;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		GameAudioManager.PlaySound("Play_SFX_System_UI_MultiplayerHub_Open");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_tabId = (AzurWorld.MultiPlayerCityMgr.IsUISwitchOn() ? 1 : 0);
		m_curSelectTadTypeTab.Value = m_tabId;
		m_curLine = AzurWorld.MultiPlayerCityMgr.GetLineId();
		OnRefreshLine();
		SetEffectShow(isShow: true);
		SyncGamepadFocusToCurMode();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClose.Remove = OnClickClose;
		m_btnConfirm.Remove = OnClickConfirm;
		m_btnLine.Remove = OnClickChangeLine;
		m_btnUnselectLine.Remove = OnClickUnselectLine;
		m_btnSingleOff.Remove = OnClickSingleOff;
		m_btnMultiOff.Remove = OnClickMultiOff;
		m_onSelectTipTypeTab.Remove = OnSelectTabId;
		if (m_onInputInitFinished != null)
		{
			inputActionBinding.OnInitFinished -= m_onInputInitFinished;
		}
		if (m_onNavInitCompleted != null && navigationBinding != null)
		{
			navigationBinding.OnInitCompleted -= m_onNavInitCompleted;
		}
		navigationBinding?.SetSkipAutoSubmitOnRestoreSelected(skip: false);
	}

	private void OnSelectTabId(int tabId)
	{
		if (m_tabId != tabId)
		{
			m_tabId = tabId;
			GameAudioManager.PlaySound("Play_SFX_System_UI_MultiplayerHub_ItemSelect");
		}
	}

	private void OnRefreshLine()
	{
		string empty = string.Empty;
		empty = ((m_curLine <= 0) ? TDWordsTable.GetValue("ui_multimaincity_selectline") : string.Format(TDWordsTable.GetValue("ui_multimaincity_currentline"), m_curLine));
		m_txtLine.Value = empty;
		m_txtUnselectLine.Value = empty;
	}

	private void SetEffectShow(bool isShow)
	{
		m_activeMultiEffect.Value = isShow;
		m_activeSingleEffect.Value = isShow;
	}

	private void OnClickConfirm()
	{
		if (AzurWorld.MultiPlayerCityMgr.IsMultiPlayerCityValid() && !FunctionJumpManager.Instance.IsForbid(40000))
		{
			if (m_tabId == 0)
			{
				AzurWorld.MultiPlayerCityMgr.SetMultiPlayerCityModel(isOpenMulti: false, 0);
			}
			else
			{
				AzurWorld.MultiPlayerCityMgr.SetMultiPlayerCityModel(isOpenMulti: true, m_curLine);
			}
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_multimaincity_maincityconflicttip"));
		}
		OnClickClose();
	}

	private void OnClickChangeLine()
	{
		MultiplePeopleStore store = StoreManager.GetStore<MultiplePeopleStore>();
		int areaId = AzurWorld.MultiPlayerCityMgr.CalcCurPosAreaId();
		store.ReqCSWorldGetMaxArealine((uint)areaId, (uint maxLine) =>
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			int num = m_curLine;
			if (num < 1 || num > maxLine)
			{
				num = 1;
			}
			luaOptions.Set("txtTitle", TDWordsTable.Get("multiple_people_switch_channel"));
			luaOptions.Set("txtContent", num.ToString());
			luaOptions.Set("limit", maxLine);
			luaOptions.Set("textBoxType", 4);
			luaOptions.Set("tip", string.Format(TDWordsTable.GetValue("ui_multimaincity_enterlinenum"), maxLine));
			luaOptions.Set<string, Action<string>>("confirmCallback", (string str) =>
			{
				if (str == null || str == string.Empty)
				{
					return;
				}
				try
				{
					m_curLine = int.Parse(str);
					OnRefreshLine();
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			});
			luaOptions.Set<string, Action>("pageClosedCallback", () =>
			{
				SetEffectShow(isShow: true);
			});
			luaOptions.Set<string, Action>("pageOpenCallback", () =>
			{
				SetEffectShow(isShow: false);
			});
			GameUtil.ShowNormalTextBox(luaOptions);
		});
	}

	private void OnClickUnselectLine()
	{
		m_curSelectTadTypeTab.Value = 1;
		OnClickChangeLine();
	}

	private void OnClickSingleOff()
	{
		m_curSelectTadTypeTab.Value = 0;
	}

	private void OnClickMultiOff()
	{
		m_curSelectTadTypeTab.Value = 1;
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void SyncGamepadFocusToCurMode()
	{
		if (inputActionBinding == null || navigationBinding == null)
		{
			return;
		}
		navigationBinding.SetSkipAutoSubmitOnRestoreSelected(skip: true);
		m_inputBindingInited = false;
		if (navigationBinding.IsInitialized && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.pageName == name)
		{
			m_inputBindingInited = true;
			SwitchToCurModeArea();
			return;
		}
		if (m_onInputInitFinished == null)
		{
			m_onInputInitFinished = OnInputBindingInitFinished;
		}
		inputActionBinding.OnInitFinished -= m_onInputInitFinished;
		inputActionBinding.OnInitFinished += m_onInputInitFinished;
		if (m_onNavInitCompleted == null)
		{
			m_onNavInitCompleted = OnNavBindingInitCompleted;
		}
		navigationBinding.OnInitCompleted -= m_onNavInitCompleted;
		navigationBinding.OnInitCompleted += m_onNavInitCompleted;
	}

	private void OnInputBindingInitFinished()
	{
		inputActionBinding.OnInitFinished -= m_onInputInitFinished;
		m_inputBindingInited = true;
		TrySwitchToCurModeArea();
	}

	private void OnNavBindingInitCompleted()
	{
		navigationBinding.OnInitCompleted -= m_onNavInitCompleted;
		TrySwitchToCurModeArea();
	}

	private void TrySwitchToCurModeArea()
	{
		if (m_inputBindingInited && navigationBinding.IsInitialized)
		{
			SwitchToCurModeArea();
		}
	}

	private void SwitchToCurModeArea()
	{
		string areaName = ((m_tabId == 1) ? "Right" : "Left");
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, areaName, isReplace: true);
		navigationBinding.SetSkipAutoSubmitOnRestoreSelected(skip: false);
	}
}
