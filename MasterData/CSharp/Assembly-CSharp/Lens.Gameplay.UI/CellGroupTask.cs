using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellGroupTask : UIModule
{
	private class PageType
	{
		public const int SubTask = 2;

		public const int Activity = 4;
	}

	private const string TAB_ID = "tabId";

	private const string TXT_NAME_ON = "txtNameOn";

	private const string TXT_NAME_OFF = "txtNameOff";

	private const string ACTIVE_NO_TACK_ON = "activeNoTackOn";

	private const string ACTIVE_NO_TACK_OFF = "activeNoTackOff";

	private const string ACTIVE_TACKING_ON = "activeTackingOn";

	private const string ACTIVE_TACKING_OFF = "activeTackingOff";

	private const string ACTIVE_RED = "activeRed";

	private const string TXT_MAP_ON = "txtMapOn";

	private const string TXT_MAP_OFF = "txtMapOff";

	private const string ACTIVE_TIME_LIMIT = "activeTimeLimit";

	private const string TXT_TIME_LIMIT = "txtTimeLimit";

	private const string SHOW_LIMIT = "showLimit";

	private const string TXT_LIMIT = "txtLimit";

	private const string ACTIVE_LIMIT_ICON = "activeLimitIcon";

	private const string ANCHORED_POS_NAME_ON = "anchoredPosNameOn";

	private const string ANCHORED_POS_NAME_OFF = "anchoredPosNameOff";

	private LTabItemBinderWrapInt m_tabId;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	private GameObjectBinderWrapBool m_activeNoTackOn;

	private GameObjectBinderWrapBool m_activeNoTackOff;

	private GameObjectBinderWrapBool m_activeTackingOn;

	private GameObjectBinderWrapBool m_activeTackingOff;

	private GameObjectBinderWrapBool m_activeRed;

	private LTextMeshProUGUIBinderWrap<string> m_txtMapOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtMapOff;

	private GameObjectBinderWrapBool m_activeTimeLimit;

	private LTextMeshProUGUIBinderWrap<string> m_txtTimeLimit;

	private GameObjectBinderWrapBool m_showLimit;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	private GameObjectBinderWrapBool m_activeLimitIcon;

	private RectTransformBinderWrapVector2 m_anchoredPosNameOn;

	private RectTransformBinderWrapVector2 m_anchoredPosNameOff;

	private const string GROUP_TIME_LIMIT = "groupTimeLimit";

	private const string TAB_ITEM = "tabItem";

	private LGraphicGroup m_groupTimeLimit;

	private LTabItem m_tabItem;

	private CellGroupTaskData m_data;

	private int m_refreshTimerId = -1;

	public int tabId => m_tabId.Value;

	public CellGroupTaskData Data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_groupTimeLimit = bind.GetComponent<LGraphicGroup>("groupTimeLimit");
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txtNameOn", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txtNameOff", bind);
		m_activeNoTackOn = new GameObjectBinderWrapBool("activeNoTackOn", bind);
		m_activeNoTackOff = new GameObjectBinderWrapBool("activeNoTackOff", bind);
		m_activeTackingOn = new GameObjectBinderWrapBool("activeTackingOn", bind);
		m_activeTackingOff = new GameObjectBinderWrapBool("activeTackingOff", bind);
		m_activeRed = new GameObjectBinderWrapBool("activeRed", bind);
		m_txtMapOn = new LTextMeshProUGUIBinderWrap<string>("txtMapOn", bind);
		m_txtMapOff = new LTextMeshProUGUIBinderWrap<string>("txtMapOff", bind);
		m_activeTimeLimit = new GameObjectBinderWrapBool("activeTimeLimit", bind);
		m_txtTimeLimit = new LTextMeshProUGUIBinderWrap<string>("txtTimeLimit", bind);
		m_showLimit = new GameObjectBinderWrapBool("showLimit", bind);
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("txtLimit", bind);
		m_activeLimitIcon = new GameObjectBinderWrapBool("activeLimitIcon", bind);
		m_anchoredPosNameOn = new RectTransformBinderWrapVector2("anchoredPosNameOn", bind);
		m_anchoredPosNameOff = new RectTransformBinderWrapVector2("anchoredPosNameOff", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.SetCurrentTracedTask, RefreshTrackState);
		if (m_data != null && m_data.endTime > 0.0)
		{
			m_activeTimeLimit.Value = true;
			RefreshTimeLimit(0f);
			m_refreshTimerId = TimerMgr.instance.Repeat(RefreshTimeLimit, 1f, -1, "TaskCellTimeLimit");
		}
		else
		{
			m_activeTimeLimit.Value = false;
		}
		RefreshTrace(m_data != null && m_data.tacking);
		RefreshSelected();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.SetCurrentTracedTask, RefreshTrackState);
		if (m_refreshTimerId > 0)
		{
			TimerMgr.instance.Stop(m_refreshTimerId);
			m_refreshTimerId = -1;
		}
	}

	public void InitData(CellGroupTaskData data)
	{
		m_data = data;
		if (data != null)
		{
			m_tabId.Value = data.tabId;
			m_txtNameOn.Value = data.txtNameOn ?? string.Empty;
			m_txtNameOff.Value = data.txtNameOff ?? string.Empty;
			m_txtMapOn.Value = data.txtMapOn ?? string.Empty;
			m_txtMapOff.Value = data.txtMapOff ?? string.Empty;
			m_activeRed.Value = data.activeRed;
			m_anchoredPosNameOn.Value = data.anchoredPosNameOn;
			m_anchoredPosNameOff.Value = data.anchoredPosNameOff;
			m_showLimit.Value = data.showLimit;
			m_txtLimit.Value = data.txtLimit ?? string.Empty;
			m_activeLimitIcon.Value = data.activeLimitIcon;
			m_activeTimeLimit.Value = data.endTime > 0.0;
			RefreshTrace(data.tacking);
			RefreshSelected();
		}
	}

	public void RefreshSelected()
	{
		if (m_data != null && m_data.endTime > 0.0)
		{
			RefreshTimeLimit(0f);
		}
		if (m_tabItem != null && m_tabItem.isOn)
		{
			ClearRed();
		}
	}

	public void ClearRed()
	{
		m_activeRed.Value = false;
		if (m_data != null)
		{
			m_data.activeRed = false;
			AzurWorld.TaskMgr.GetTaskUIModule().MarkTabReddotStatus(m_data.typeId);
		}
	}

	public void RefreshTrace(bool tracking)
	{
		if (m_data != null && m_data.activeLimitIcon)
		{
			m_activeTackingOn.Value = false;
			m_activeTackingOff.Value = false;
			m_activeNoTackOn.Value = false;
			m_activeNoTackOff.Value = false;
			return;
		}
		m_activeTackingOn.Value = tracking;
		m_activeTackingOff.Value = tracking;
		m_activeNoTackOn.Value = !tracking;
		m_activeNoTackOff.Value = !tracking;
		if (m_data != null)
		{
			m_data.tacking = tracking;
		}
	}

	private void RefreshTrackState(ETaskEvent id, VarList args)
	{
		if (m_data != null)
		{
			m_data.tacking = AzurWorld.TaskMgr.GetIsTraceTask(m_data.tabId);
			RefreshTrace(m_data.tacking);
		}
	}

	private void RefreshTimeLimit(float _)
	{
		if (m_data == null || m_data.endTime <= 0.0)
		{
			return;
		}
		if (m_data.endTime - TimeUtility.NowServer >= 0.0)
		{
			if (m_data.typeId == 2)
			{
				m_txtTimeLimit.Value = TimeUtility.LeftCountdownShow(m_data.endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			}
			else if (m_data.typeId == 4)
			{
				m_txtTimeLimit.Value = TimeUtility.LeftCountdownShow(m_data.endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			}
		}
		m_data.refreshRightPage?.Invoke(m_data.endTime);
	}
}
