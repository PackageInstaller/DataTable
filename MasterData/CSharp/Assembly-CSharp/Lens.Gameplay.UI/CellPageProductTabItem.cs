using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPageProductTabItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NAME_EN = "txt_nameEn";

	protected const string IMG_ICON = "img_icon";

	protected const string COLOR_ICON = "color_icon";

	protected const string TAB_ID = "tabId";

	protected const string ACTIVE_LINE = "active_line";

	protected const string ACTIVE_TASK_NODE = "active_taskNode";

	protected const string IMG_TASK_TYPE = "img_taskType";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameEn;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrapColor m_colorIcon;

	protected LTabItemBinderWrapInt m_tabId;

	protected GameObjectBinderWrapBool m_activeLine;

	protected GameObjectBinderWrapBool m_activeTaskNode;

	protected LImageBinderWrap<string> m_imgTaskType;

	private const string EnName = "ATTRIBUTE";

	private int m_id;

	private string m_name;

	private bool m_isSelect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameEn = new LTextMeshProUGUIBinderWrap<string>("txt_nameEn", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_activeTaskNode = new GameObjectBinderWrapBool("active_taskNode", bind);
		m_imgTaskType = new LImageBinderWrap<string>("img_taskType", bind);
	}

	public override void Created()
	{
		m_txtName.Value = "";
		m_txtNameEn.Value = "";
		m_imgIcon.Value = "";
		m_tabId.Value = -1;
		m_activeLine.Value = false;
		m_activeTaskNode.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void InitCell(int id, bool isLast, string redKey)
	{
		m_id = id;
		m_tabId.Value = id;
		TDCommonTab data = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(id);
		m_name = data.name.value;
		m_activeLine.Value = !isLast;
		m_txtName.Value = m_name;
		m_txtNameEn.Value = "ATTRIBUTE";
		m_imgIcon.Value = data.icon[0];
	}

	public void RefreshTraceTaskNode(int traceTaskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(traceTaskId);
		if (data.id != 0)
		{
			m_activeTaskNode.Value = true;
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
			m_imgTaskType.Value = data2.mapIcon.GetValueOrDefault(0);
		}
		else
		{
			m_activeTaskNode.Value = false;
		}
	}

	public void HideTraceTaskNode()
	{
		m_activeTaskNode.Value = false;
	}

	public int GetTabId()
	{
		return m_id;
	}

	public void OnSelect(bool isSelect, string iconColorNormal, string nameColorNormal, string iconColorSelect, string nameColorSelect)
	{
		m_isSelect = isSelect;
		string colorKey = (isSelect ? nameColorSelect : nameColorNormal);
		m_txtName.Value = GameUtil.FillColor(m_name, colorKey);
		m_txtNameEn.Value = GameUtil.FillColor("ATTRIBUTE", colorKey);
		if (ColorUtility.TryParseHtmlString(isSelect ? iconColorSelect : iconColorNormal, out var color))
		{
			m_colorIcon.Value = color;
		}
	}
}
