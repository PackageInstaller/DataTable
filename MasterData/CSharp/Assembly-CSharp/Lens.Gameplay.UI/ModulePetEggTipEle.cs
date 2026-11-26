using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePetEggTipEle : UIModule
{
	private const string LIST_AFFIX = "list_affix";

	private LListBinderModuleWrap<CellPetEggAffixItem> m_listAffix;

	private readonly List<uint> m_affixDataList = new List<uint>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listAffix = new LListBinderModuleWrap<CellPetEggAffixItem>("list_affix", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAffix.Dispose();
	}

	public override void Created()
	{
		m_listAffix.SetOnAddAction(OnAddAttCell);
	}

	public override void OnClose()
	{
		m_listAffix.SetOnAddAction(null);
		base.OnClose();
	}

	private void OnAddAttCell(GameObject go, int index, bool isAnim, CellPetEggAffixItem cell)
	{
		if (cell != null && index >= 0 && index < m_affixDataList.Count)
		{
			cell.Refresh(m_affixDataList.get_Item(index));
		}
	}

	public void InitModule(int guid)
	{
		m_affixDataList.Clear();
		if (guid != 0)
		{
			PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData((uint)guid);
			if (eggData != null && eggData.affixList != null)
			{
				m_affixDataList.AddRange(eggData.affixList);
			}
		}
		m_listAffix.Count = m_affixDataList.Count;
	}
}
