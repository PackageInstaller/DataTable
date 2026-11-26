using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellAttGroup : UIModule
{
	protected const string LIST_ATT = "list_Att";

	protected const string TXT_ATT_GROUP = "txt_att_group";

	protected LListBinderModuleWrap<cellAttItem> m_listAtt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttGroup;

	private CellAttGroupOptions m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listAtt = new LListBinderModuleWrap<cellAttItem>("list_Att", bind, this);
		m_txtAttGroup = new LTextMeshProUGUIBinderWrap<string>("txt_att_group", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAtt.Dispose();
	}

	public override void Created()
	{
		m_listAtt.SetOnAddAction(OnAttItemAdd);
	}

	public void Refresh(CellAttGroupOptions data)
	{
		m_data = data;
		m_txtAttGroup.Value = data.title;
		m_listAtt.Count = (data?.attData?.Count).GetValueOrDefault();
	}

	private void OnAttItemAdd(GameObject go, int index, bool isReload, cellAttItem cell)
	{
		if (m_data?.attData != null && cell != null && index >= 0 && index < m_data.attData.Count)
		{
			cell.Refresh(m_data.attData.get_Item(index), index, m_data.onClickDetail);
		}
	}
}
