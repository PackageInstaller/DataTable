using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellGachaInfoTable : UIModule
{
	private const string TXT_TITLE = "txt_title";

	private const string TXT_DETAIL = "txt_detail";

	private const string LIST_TABLE_ITEM = "list_tableItem";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtDetail;

	private LListBinderModuleWrap<CellGachaInfoTableItem> m_listTableItem;

	private StarProbDetail m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtDetail = new LTextMeshProUGUIBinderWrap<string>("txt_detail", bind);
		m_listTableItem = new LListBinderModuleWrap<CellGachaInfoTableItem>("list_tableItem", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTableItem.Dispose();
	}

	public override void Created()
	{
		m_listTableItem.SetOnAddAction(OnAddCellGachaInfoTableItem);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(StarProbDetail data, int star)
	{
		m_data = data;
		m_txtTitle.Value = TDWordsTable.GetValue("gacha_history_star_" + star);
		m_txtDetail.Value = data.text;
		m_listTableItem.Count = Mathf.CeilToInt((float)data.objects.Count / 3f);
	}

	private void OnAddCellGachaInfoTableItem(GameObject go, int index, bool isNew, CellGachaInfoTableItem cell)
	{
		List<ProbDetailObject> objects = m_data.objects;
		int num = index * 3;
		int num2 = index * 3 + 1;
		int num3 = index * 3 + 2;
		ProbDetailObject role = ((num < objects.Count) ? objects.get_Item(num) : null);
		ProbDetailObject role2 = ((num2 < objects.Count) ? objects.get_Item(num2) : null);
		ProbDetailObject role3 = ((num3 < objects.Count) ? objects.get_Item(num3) : null);
		cell.SetData(role, role2, role3);
	}
}
