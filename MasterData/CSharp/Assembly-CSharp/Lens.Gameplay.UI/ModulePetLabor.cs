using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace Lens.Gameplay.UI;

public class ModulePetLabor : UIModule
{
	protected const string LIST_CELL_PET_LABOR = "list_cellPetLabor";

	protected const string ON_CLICK_TOGGLE_BTN = "onClick_toggleBtn";

	protected LListBinderModuleWrap<CellPetLabor> m_listCellPetLabor;

	protected LButtonBinderWrap<UnityAction> m_onClickToggleBtn;

	protected const string ANIM_BTN_TOGGLE = "anim_btnToggle";

	protected Animator m_animBtnToggle;

	private Dictionary<uint, int> m_PetLaborCount;

	private Dictionary<uint, int> m_PetLaborMaxScore;

	private int m_LaborTypeCount;

	private uint m_MaxLaborGrade;

	private List<uint> m_LaborId;

	private bool m_showNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animBtnToggle = bind.GetComponent<Animator>("anim_btnToggle");
		m_listCellPetLabor = new LListBinderModuleWrap<CellPetLabor>("list_cellPetLabor", bind, this);
		m_onClickToggleBtn = new LButtonBinderWrap<UnityAction>("onClick_toggleBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCellPetLabor.Dispose();
	}

	public override void Created()
	{
		m_PetLaborCount = CollectionPool<Dictionary<uint, int>, KeyValuePair<uint, int>>.Get();
		m_PetLaborMaxScore = CollectionPool<Dictionary<uint, int>, KeyValuePair<uint, int>>.Get();
		m_LaborId = CollectionPool<List<uint>, uint>.Get();
		m_listCellPetLabor.SetOnAddAction(OnCellPetLaborAdd);
		m_onClickToggleBtn.Add = OnClickToggleBtn;
		m_showNum = true;
	}

	private void OnClickToggleBtn()
	{
		m_showNum = !m_showNum;
		m_animBtnToggle.SetTrigger(m_showNum ? "Num" : "Max");
		m_listCellPetLabor.Count = m_LaborTypeCount;
	}

	private void OnCellPetLaborAdd(GameObject go, int index, bool isAdd, CellPetLabor cell)
	{
		uint num = m_LaborId.get_Item(index);
		cell.RefreshView(index, num, m_showNum ? m_PetLaborCount.get_Item(num) : m_PetLaborMaxScore.get_Item(num), m_LaborTypeCount);
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
	}

	public override void OnShow()
	{
		if (!m_showNum)
		{
			m_showNum = true;
			m_animBtnToggle.SetTrigger("Num");
			m_listCellPetLabor.Count = m_LaborTypeCount;
		}
	}

	public override void OnClose()
	{
		m_listCellPetLabor.SetOnAddAction(null);
		CollectionPool<Dictionary<uint, int>, KeyValuePair<uint, int>>.Release(m_PetLaborCount);
		CollectionPool<Dictionary<uint, int>, KeyValuePair<uint, int>>.Release(m_PetLaborMaxScore);
		CollectionPool<List<uint>, uint>.Release(m_LaborId);
	}

	public void RefreshUI(HomePetMgrOpenSource openSource, uint blockId = 0u)
	{
		m_MaxLaborGrade = 0u;
		m_PetLaborCount.Clear();
		m_LaborId.Clear();
		foreach (KeyValuePair<int, TDHomeLaborType> item in TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance())
		{
			m_PetLaborCount.set_Item((uint)item.Value.id, 0);
			m_PetLaborMaxScore.set_Item((uint)item.Value.id, 0);
			m_LaborId.Add((uint)item.Value.id);
		}
		List<ulong> list = null;
		switch (openSource)
		{
		case HomePetMgrOpenSource.BUILD_STATIONED:
			list = StoreManager.GetStore<HomeStore>().GetHomeHubStationedPetGuidList();
			break;
		case HomePetMgrOpenSource.RANCH:
		{
			Dictionary<uint, Lens.Gameplay.UI.Home.HomeRanchProductPetInfo> productPets = StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(blockId).productPets;
			list = new List<ulong>(productPets.Count);
			foreach (KeyValuePair<uint, Lens.Gameplay.UI.Home.HomeRanchProductPetInfo> item2 in productPets)
			{
				list.Add(item2.Value.petGuid);
			}
			break;
		}
		}
		foreach (ulong item3 in list)
		{
			StoreManager.GetStore<PetStore>().petDic.get_Item(item3).GetLaborInfoList().ForEach((laborInfo info) =>
			{
				if (m_PetLaborCount.ContainsKey(info.laborId))
				{
					m_PetLaborCount.get_Item(info.laborId)++;
					if (m_PetLaborMaxScore.get_Item(info.laborId) < info.laborGrade)
					{
						m_PetLaborMaxScore.set_Item(info.laborId, (int)info.laborGrade);
					}
					if (info.laborGrade > m_MaxLaborGrade)
					{
						m_MaxLaborGrade = info.laborGrade;
					}
				}
			});
		}
		m_LaborTypeCount = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().count;
		m_listCellPetLabor.Count = m_LaborTypeCount;
	}
}
