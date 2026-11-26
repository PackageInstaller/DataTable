using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMainMultiPlayerCity : UIModule
{
	private const string ACTIVE_ROOT = "active_root";

	private const string ACTIVE_SINGLE = "active_single";

	private const string BTN_SINGLE = "btn_single";

	private const string ACTIVE_MULTIPLE = "active_multiple";

	private const string BTN_MULTIPLE = "btn_multiple";

	private const string BTN_MULTIPLE_LINE = "btn_multiple_line";

	private const string TXT_MULTIPLE_LINE = "txt_multiple_line";

	private GameObjectBinderWrapBool m_activeRoot;

	private GameObjectBinderWrapBool m_activeSingle;

	private LButtonBinderWrap<UnityAction> m_btnSingle;

	private GameObjectBinderWrapBool m_activeMultiple;

	private LButtonBinderWrap<UnityAction> m_btnMultiple;

	private LButtonBinderWrap<UnityAction> m_btnMultipleLine;

	private LTextMeshProUGUIBinderWrap<string> m_txtMultipleLine;

	private const string RECT_BTN_SINGLE = "rect_btnSingle";

	private RectTransform m_rectBtnSingle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
		m_activeSingle = new GameObjectBinderWrapBool("active_single", bind);
		m_btnSingle = new LButtonBinderWrap<UnityAction>("btn_single", bind);
		m_activeMultiple = new GameObjectBinderWrapBool("active_multiple", bind);
		m_btnMultiple = new LButtonBinderWrap<UnityAction>("btn_multiple", bind);
		m_btnMultipleLine = new LButtonBinderWrap<UnityAction>("btn_multiple_line", bind);
		m_txtMultipleLine = new LTextMeshProUGUIBinderWrap<string>("txt_multiple_line", bind);
		m_rectBtnSingle = bind.GetComponent<RectTransform>("rect_btnSingle");
	}

	public override void Created()
	{
		m_btnSingle.Add = OnClickSingle;
		m_btnMultiple.Add = OnClickMultiple;
		m_btnMultipleLine.Add = OnClickMultipleLine;
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityAreaChange, OnMultiPlayerCityChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityLineChange, OnMultiPlayerCityChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityForbidChange, OnMultiPlayerCityChange);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	public override void OnShow()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R3_Long, OnKeyEventR3Long);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_rectBtnSingle, GuideConst.InputKey2ActionMap.get_Item(EInputKeyType.EGamepadUI_R3_Long), 7, m_rectBtnSingle, new Vector3(54f, 15f), 0.7f, LuaCallMode.Self);
	}

	public override void OnHide()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R3_Long, OnKeyEventR3Long);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)m_rectBtnSingle, LuaCallMode.Self);
	}

	public override void Destroy()
	{
		base.Destroy();
		m_btnSingle.Remove = OnClickSingle;
		m_btnMultiple.Remove = OnClickMultiple;
		m_btnMultipleLine.Remove = OnClickMultipleLine;
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityAreaChange, OnMultiPlayerCityChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityLineChange, OnMultiPlayerCityChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityForbidChange, OnMultiPlayerCityChange);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		OnRefreshView();
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		OnRefreshView();
	}

	public void OnRefreshView()
	{
		if (!AzurWorld.MultiPlayerCityMgr.IsMultiPlayerCityValid())
		{
			m_activeRoot.Value = false;
			return;
		}
		m_activeRoot.Value = true;
		if (AzurWorld.MultiPlayerCityMgr.GetAreaId() > 0)
		{
			m_activeSingle.Value = false;
			m_activeMultiple.Value = true;
			int lineId = AzurWorld.MultiPlayerCityMgr.GetLineId();
			m_txtMultipleLine.Value = TDWordsTable.Get("ui_multimaincity_currentline", lineId);
		}
		else
		{
			m_activeSingle.Value = true;
			m_activeMultiple.Value = false;
		}
	}

	public void OnClickSingle()
	{
		if (!AzurWorld.MultiPlayerCityMgr.IsMultiPlayerCityValid() || FunctionJumpManager.Instance.IsForbid(40000))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_multimaincity_maincityconflicttip"));
		}
		else if (!StoreManager.GetStore<MultiPlayerCityStore>().IsOpenPageMultipleChange())
		{
			UIManager.Open<PageMultipleChangeGuide>();
		}
		else
		{
			UIManager.Open<PageMultipleChange>();
		}
	}

	public void OnClickMultiple()
	{
		OnClickSingle();
	}

	public void OnClickMultipleLine()
	{
		OnClickSingle();
	}

	private void OnMultiPlayerCityChange(EWorldEvent id, VarList data)
	{
		OnRefreshView();
	}

	private void OnKeyEventR3Long(bool isPress)
	{
		if (m_activeRoot.Value && bShow)
		{
			OnClickSingle();
		}
	}
}
