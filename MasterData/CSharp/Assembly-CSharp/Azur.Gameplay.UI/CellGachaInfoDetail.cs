using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellGachaInfoDetail : UIModule
{
	private const string TXT_TITLE = "txt_title";

	private const string LIST_DETAIL_INFO = "list_detailInfo";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LListBinderModuleWrap<CellGachaInfoDetailItem> m_listDetailInfo;

	private List<string> contents;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_listDetailInfo = new LListBinderModuleWrap<CellGachaInfoDetailItem>("list_detailInfo", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDetailInfo.Dispose();
	}

	public override void Created()
	{
		m_listDetailInfo.SetOnAddAction(OnAddCellDetailInfoItem);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(DescParagraph data)
	{
		contents = data.content;
		m_txtTitle.Value = data.title;
		m_listDetailInfo.Count = data.content.Count;
	}

	private void OnAddCellDetailInfoItem(GameObject go, int index, bool isNew, CellGachaInfoDetailItem cell)
	{
		cell.SetData(contents.get_Item(index));
	}
}
