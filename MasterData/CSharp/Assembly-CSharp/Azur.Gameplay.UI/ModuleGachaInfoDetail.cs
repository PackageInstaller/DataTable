using Azur.Gameplay.PlayerModule;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleGachaInfoDetail : UIModule
{
	private const string LIST_INFO_DETAIL = "list_infoDetail";

	private LListBinderModuleWrap<CellGachaInfoDetail> m_listInfoDetail;

	private DetailDescriptionModule m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listInfoDetail = new LListBinderModuleWrap<CellGachaInfoDetail>("list_infoDetail", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listInfoDetail.Dispose();
	}

	public override void Created()
	{
		m_listInfoDetail.SetOnAddAction(OnAddCellInfoDetail);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(DetailDescriptionModule data)
	{
		m_data = data;
		m_listInfoDetail.Count = ((data.paragraphs != null) ? data.paragraphs.Count : 0);
	}

	private void OnAddCellInfoDetail(GameObject go, int index, bool isNew, CellGachaInfoDetail cell)
	{
		cell.SetData(m_data.paragraphs.get_Item(index));
	}
}
