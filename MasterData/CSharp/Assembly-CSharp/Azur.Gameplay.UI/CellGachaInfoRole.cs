using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellGachaInfoRole : UIModule
{
	private const string LIST_STAR = "list_star";

	private const string TXT_RATE = "txt_rate";

	private const string LIST_ROLE_ITEM = "list_roleItem";

	private const string IMG_COLOR = "img_color";

	private LListBinderModuleWrap<CellIconUnitStar> m_listStar;

	private LTextMeshProUGUIBinderWrap<string> m_txtRate;

	private LListBinderModuleWrap<CellGachaInfoRoleItem> m_listRoleItem;

	private LImageBinderWrapColor m_imgColor;

	private StarUpTarget data;

	private int star;

	private List<UpTargetObject> showObjects = new List<UpTargetObject>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listStar = new LListBinderModuleWrap<CellIconUnitStar>("list_star", bind, this);
		m_txtRate = new LTextMeshProUGUIBinderWrap<string>("txt_rate", bind);
		m_listRoleItem = new LListBinderModuleWrap<CellGachaInfoRoleItem>("list_roleItem", bind, this);
		m_imgColor = new LImageBinderWrapColor("img_color", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
		m_listRoleItem.Dispose();
	}

	public override void Created()
	{
		m_listRoleItem.SetOnAddAction(OnAddRoleItem);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(StarUpTarget data, int star, int selectedId)
	{
		this.data = data;
		this.star = star;
		showObjects.Clear();
		if (star == 5 && selectedId != 0)
		{
			TDSoulessence value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(selectedId);
			string text = ((value != null) ? value.name.value : null);
			for (int i = 0; i < data.objects.Count; i++)
			{
				if (data.objects.get_Item(i).name == text)
				{
					showObjects.Add(data.objects.get_Item(i));
				}
			}
		}
		else
		{
			showObjects.AddRange(data.objects);
		}
		m_listRoleItem.Count = showObjects.Count;
		m_listStar.Count = star;
		ColorUtility.TryParseHtmlString((star == 5) ? "#FFB72B" : "#958afa", out var color);
		m_imgColor.Value = color;
		string text2 = ((star == 5) ? "#ffa800" : "#928ef2");
		m_txtRate.Value = TDWordsTable.Get("ui_gacha_details_title_" + star, "<color=" + text2 + ">" + data.ratio + "%</color>");
	}

	private void OnAddRoleItem(GameObject go, int index, bool isNew, CellGachaInfoRoleItem cell)
	{
		cell.SetData(showObjects.get_Item(index), star);
	}
}
