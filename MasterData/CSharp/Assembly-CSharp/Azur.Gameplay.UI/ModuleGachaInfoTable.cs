using Azur.Gameplay.PlayerModule;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleGachaInfoTable : UIModule
{
	private const string CELL_GACHA_DETAIL_TITLE = "cell_gachaDetailTitle";

	private const string LIST_INFO_TABLE = "list_infoTable";

	private UIBindingBinderWrap<CellGachaDetailTitle> m_cellGachaDetailTitle;

	private LListBinderModuleWrap<CellGachaInfoTable> m_listInfoTable;

	private ProbabilityDetailModule data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellGachaDetailTitle = new UIBindingBinderWrap<CellGachaDetailTitle>("cell_gachaDetailTitle", bind, this);
		m_listInfoTable = new LListBinderModuleWrap<CellGachaInfoTable>("list_infoTable", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellGachaDetailTitle.Dispose();
		m_listInfoTable.Dispose();
	}

	public override void Created()
	{
		m_listInfoTable.SetOnAddAction(OnAddCellInfoTableItem);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(ProbabilityDetailModule data)
	{
		this.data = data;
		int num = 0;
		if (data != null && data.star5 != null && data.star5.objects != null && !data.star5.hidden)
		{
			num++;
		}
		if (data != null && data.star4 != null && data.star4.objects != null && !data.star4.hidden)
		{
			num++;
		}
		if (data != null && data.star3 != null && data.star3.objects != null && !data.star3.hidden)
		{
			num++;
		}
		m_listInfoTable.Count = num;
	}

	private void OnAddCellInfoTableItem(GameObject go, int index, bool isNew, CellGachaInfoTable cell)
	{
		int num = 0;
		if (data != null && data.star5 != null && data.star5.objects != null && !data.star5.hidden)
		{
			if (index == num)
			{
				cell.SetData(data.star5, 5);
				return;
			}
			num++;
		}
		if (data != null && data.star4 != null && data.star4.objects != null && !data.star4.hidden)
		{
			if (index == num)
			{
				cell.SetData(data.star4, 4);
				return;
			}
			num++;
		}
		if (data != null && data.star3 != null && data.star3.objects != null && !data.star3.hidden && index == num)
		{
			cell.SetData(data.star3, 3);
		}
	}
}
