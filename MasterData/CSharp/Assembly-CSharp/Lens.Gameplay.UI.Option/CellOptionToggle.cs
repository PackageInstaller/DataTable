using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Option;

public class CellOptionToggle : UIModule
{
	private const string ITEM_ID = "itemId";

	private const string TXT_TITLE_IN = "txtTitleIn";

	private const string TXT_TITLE_OFF = "txtTitleOff";

	private const string TXT_DECORATION_IN = "txtDecorationIn";

	private const string ICON_IN = "iconIn";

	private const string ICON_OFF = "iconOff";

	private const string TXT_DECORATION_OFF = "txtDecorationOff";

	private const string LINE = "line";

	private LTabItemBinderWrapInt m_itemId;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleIn;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtDecorationIn;

	private LImageBinderWrap<string> m_iconIn;

	private LImageBinderWrap<string> m_iconOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtDecorationOff;

	private GameObjectBinderWrapBool m_line;

	private const string TAB_ITEM = "tabItem";

	private LTabItem m_tabItem;

	private string redDotKey = "";

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_itemId = new LTabItemBinderWrapInt("itemId", bind);
		m_txtTitleIn = new LTextMeshProUGUIBinderWrap<string>("txtTitleIn", bind);
		m_txtTitleOff = new LTextMeshProUGUIBinderWrap<string>("txtTitleOff", bind);
		m_txtDecorationIn = new LTextMeshProUGUIBinderWrap<string>("txtDecorationIn", bind);
		m_iconIn = new LImageBinderWrap<string>("iconIn", bind);
		m_iconOff = new LImageBinderWrap<string>("iconOff", bind);
		m_txtDecorationOff = new LTextMeshProUGUIBinderWrap<string>("txtDecorationOff", bind);
		m_line = new GameObjectBinderWrapBool("line", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int type, bool isLast = false)
	{
		m_itemId.Value = type;
		TDOptionDataClass data = TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetData(type);
		string value = data.optionclassName.value;
		m_txtTitleIn.Value = value;
		m_txtTitleOff.Value = value;
		string englishDecorate = data.englishDecorate;
		m_txtDecorationIn.Value = englishDecorate;
		m_txtDecorationOff.Value = englishDecorate;
		string value2 = data.icon[0];
		m_iconIn.Value = value2;
		m_iconOff.Value = value2;
		m_line.Value = !isLast;
		if (AzurWorld.Instance.inGame)
		{
			redDotKey = $"Setting_Tab{data.id}";
			if (!string.IsNullOrEmpty(redDotKey))
			{
				AzurWorld.RedDotMgr.BindRedDotRenderer(redDotKey, new RedDotRenderConfig(m_tabItem.transform, new Vector2(-50f, 0f)));
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (AzurWorld.Instance.inGame && !string.IsNullOrEmpty(redDotKey))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(redDotKey);
		}
	}
}
