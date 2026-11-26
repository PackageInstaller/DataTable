using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRanchItem : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_COUNT = "txt_count";

	protected const string TXT_DESC = "txt_desc";

	protected const string ACTIVE_MAIN_OUT = "active_MainOut";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_activeMainOut;

	protected const string CELL_ICON_BAG = "cellIconBag";

	protected RectTransform m_cellIconBag;

	private int m_ItemId;

	private CellIconCircle m_CellIconBagCom;

	public int m_Index { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconBag = bind.GetComponent<RectTransform>("cellIconBag");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtCount = new LTextMeshProUGUIBinderWrap<string>("txt_count", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_activeMainOut = new GameObjectBinderWrapBool("active_MainOut", bind);
	}

	public override void Created()
	{
		m_CellIconBagCom = AddModule<CellIconCircle, GameObject>(this, m_cellIconBag.gameObject);
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
	}

	public void RefreshUI(CommonItem item, int idx, bool maxCount)
	{
		int itemId = (int)item.itemId;
		m_Index = idx;
		m_ItemId = itemId;
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		m_txtTitle.Value = data.name.value;
		m_txtDesc.Value = data.desc.value;
		m_txtCount.Value = $"{AzurWorld.BagMgr.getItemNumByItemId(itemId)}";
		m_CellIconBagCom.SetGeneralContent(3, itemId, new CellIconCircle.CellIconCircleParams());
		m_activeMainOut.Value = maxCount;
	}
}
