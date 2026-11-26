using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellHomeScienceTabListItem : UIModule
{
	public class CellHomeScienceTabListItemData
	{
		public int id;

		public bool isLast;

		public string redKey;
	}

	private const string ID = "id";

	private const string GO_OFF = "go_off";

	private const string GO_ON = "go_on";

	private const string TXT_NAME_OFF = "txt_nameOff";

	private const string TXT_NAME_ON = "txt_nameOn";

	private const string IMG_SELECTED = "img_selected";

	private const string IMG_SELECTED_2 = "img_selected_2";

	private const string COLOR_SELECTED = "color_selected";

	private LTabItemBinderWrapInt m_id;

	private GameObjectBinderWrapBool m_goOff;

	private GameObjectBinderWrapBool m_goOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LImageBinderWrap<string> m_imgSelected;

	private LImageBinderWrap<string> m_imgSelected2;

	private LImageBinderWrapColor m_colorSelected;

	private const string TRANS_RED = "transRed";

	private RectTransform m_transRed;

	private const string ACTIVE_LINE = "active_line";

	private static readonly Color DefSelectHighColor = Color.white;

	private CellHomeScienceTabListItemData m_data;

	public CellHomeScienceTabListItemData data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transRed = bind.GetComponent<RectTransform>("transRed");
		m_id = new LTabItemBinderWrapInt("id", bind);
		m_goOff = new GameObjectBinderWrapBool("go_off", bind);
		m_goOn = new GameObjectBinderWrapBool("go_on", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_nameOff", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_nameOn", bind);
		m_imgSelected = new LImageBinderWrap<string>("img_selected", bind);
		m_imgSelected2 = new LImageBinderWrap<string>("img_selected_2", bind);
		m_colorSelected = new LImageBinderWrapColor("color_selected", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ApplyData();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void Refresh(CellHomeScienceTabListItemData data)
	{
		m_data = data;
		ApplyData();
	}

	public void Clear()
	{
		m_data = null;
	}

	private void ApplyData()
	{
		if (m_data == null || bind == null)
		{
			return;
		}
		TDCommonTab tDCommonTab = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(m_data.id);
		if (!(tDCommonTab == default(TDCommonTab)))
		{
			string value = tDCommonTab.name.value;
			m_txtNameOff.Value = value;
			m_txtNameOn.Value = value;
			string value2 = ((tDCommonTab.icon != null && tDCommonTab.icon.Length != 0) ? tDCommonTab.icon[0] : string.Empty);
			m_imgSelected.Value = value2;
			m_imgSelected2.Value = value2;
			m_id.Value = m_data.id;
			bind.SetBool("active_line", !m_data.isLast);
			string color = tDCommonTab.color;
			Color value3 = (string.IsNullOrEmpty(color) ? DefSelectHighColor : LuaUtility.ParseHtmlStringColor(color));
			m_colorSelected.Value = value3;
			if (!string.IsNullOrEmpty(m_data.redKey) && m_transRed != null)
			{
				RegisterRedDot(m_transRed, m_data.redKey);
			}
		}
	}

	private void RegisterRedDot(RectTransform node, string key)
	{
		if (AzurWorld.RedDotMgr != null && !(node == null))
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(key, node.gameObject);
		}
	}
}
