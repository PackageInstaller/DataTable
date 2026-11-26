using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("PageAdvancedIncubator")]
public class PageAdvancedIncubator : CheckBattleStatePageBase
{
	public class PageAdvancedIncubatorData
	{
		public List<PetEggData> EggList;

		public List<int> SelectedEgg;

		public bool IsMutiSelect;
	}

	protected const string LIST_BAG_EGG = "list_bagEgg";

	protected const string IMG_EGG_ICON = "img_eggIcon";

	protected const string IMG_EGG_QUALITY = "img_eggQuality";

	protected const string LIST_EGG_STAR = "list_eggStar";

	protected const string TXT_EGG_ENV_NAME = "txt_eggEnvName";

	protected const string TXT_EGG_NAME = "txt_eggName";

	protected const string TXT_EGG_DESC = "txt_eggDesc";

	protected const string LIST_HATCH_EGG = "list_hatchEgg";

	protected const string BTN_ONE_KEY_HARVEST = "btn_oneKeyHarvest";

	protected const string BTN_ONE_KEY_PUT_IN = "btn_oneKeyPutIn";

	protected const string BTN_PUT_IN = "btn_putIn";

	protected const string TOGGLE_MUTI_SELECT = "toggle_mutiSelect";

	protected const string TOGGLE_EGG_SELECTED = "toggle_eggSelected";

	protected const string TXT_PREVIEW_TIME = "txt_previewTime";

	protected const string TXT_TIME = "txt_time";

	protected const string ACTIVE_TOGGLE_MUTI_SELECT = "active_toggleMutiSelect";

	protected LGridViewBinderModuleWrap<CellPetEggItem> m_listBagEgg;

	protected LImageBinderWrap<string> m_imgEggIcon;

	protected LImageBinderWrap<string> m_imgEggQuality;

	protected LListBinderModuleWrap<CellStar> m_listEggStar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEggEnvName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEggName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEggDesc;

	protected LListBinderModuleWrap<CellPetEggItem> m_listHatchEgg;

	protected LButtonBinderWrap<UnityAction> m_btnOneKeyHarvest;

	protected LButtonBinderWrap<UnityAction> m_btnOneKeyPutIn;

	protected LButtonBinderWrap<UnityAction> m_btnPutIn;

	protected LToggleBinderWrap<UnityAction<bool>> m_toggleMutiSelect;

	protected LToggleBinderWrapBool m_toggleEggSelected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPreviewTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LToggleBinderWrapBool m_activeToggleMutiSelect;

	protected const string LIST_BAG_EGG_COM = "list_bagEggCom";

	protected LGridView m_listBagEggCom;

	private PageAdvancedIncubatorData m_UIData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listBagEggCom = bind.GetComponent<LGridView>("list_bagEggCom");
		m_listBagEgg = new LGridViewBinderModuleWrap<CellPetEggItem>("list_bagEgg", bind, this);
		m_imgEggIcon = new LImageBinderWrap<string>("img_eggIcon", bind);
		m_imgEggQuality = new LImageBinderWrap<string>("img_eggQuality", bind);
		m_listEggStar = new LListBinderModuleWrap<CellStar>("list_eggStar", bind, this);
		m_txtEggEnvName = new LTextMeshProUGUIBinderWrap<string>("txt_eggEnvName", bind);
		m_txtEggName = new LTextMeshProUGUIBinderWrap<string>("txt_eggName", bind);
		m_txtEggDesc = new LTextMeshProUGUIBinderWrap<string>("txt_eggDesc", bind);
		m_listHatchEgg = new LListBinderModuleWrap<CellPetEggItem>("list_hatchEgg", bind, this);
		m_btnOneKeyHarvest = new LButtonBinderWrap<UnityAction>("btn_oneKeyHarvest", bind);
		m_btnOneKeyPutIn = new LButtonBinderWrap<UnityAction>("btn_oneKeyPutIn", bind);
		m_btnPutIn = new LButtonBinderWrap<UnityAction>("btn_putIn", bind);
		m_toggleMutiSelect = new LToggleBinderWrap<UnityAction<bool>>("toggle_mutiSelect", bind);
		m_toggleEggSelected = new LToggleBinderWrapBool("toggle_eggSelected", bind);
		m_txtPreviewTime = new LTextMeshProUGUIBinderWrap<string>("txt_previewTime", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_activeToggleMutiSelect = new LToggleBinderWrapBool("active_toggleMutiSelect", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBagEgg.Dispose();
		m_listEggStar.Dispose();
		m_listHatchEgg.Dispose();
	}

	public override void Created()
	{
		m_UIData = new PageAdvancedIncubatorData();
		m_UIData.SelectedEgg = new List<int>();
		m_listBagEgg.SetOnAddAction(_OnListBagEggAdded);
		m_listHatchEgg.SetOnAddAction(_OnListHatchEggAdded);
		m_toggleMutiSelect.Add = _OnMutiSelectChanged;
	}

	private void _OnMutiSelectChanged(bool selected)
	{
		m_UIData.IsMutiSelect = selected;
		int selectedEgg = ((m_UIData.SelectedEgg.Count > 0) ? m_UIData.SelectedEgg.get_Item(0) : (-1));
		ClearSelectedEgg();
		SetSelectedEgg(selectedEgg);
	}

	private void _OnListHatchEggAdded(GameObject go, int idx, bool arg2, CellPetEggItem item)
	{
		item.RefreshView(idx, null);
	}

	private void _OnListBagEggAdded(GameObject go, int index, bool arg2, CellPetEggItem item)
	{
		item.RefreshView(index, m_UIData.EggList.get_Item(index));
		if (m_UIData.SelectedEgg.Count == 0 && index == 0)
		{
			SetSelectedEgg(index);
		}
		item.onSelected = SetSelectedEgg;
		int num = m_UIData.SelectedEgg.IndexOf(index);
		item.RefreshSelected(num >= 0, num + 1);
	}

	public override void OnPreOpen()
	{
		m_activeToggleMutiSelect.Value = false;
		RefreshData();
		RefreshView();
	}

	private void RefreshData()
	{
		Dictionary<uint, PetEggData> allEgg = StoreManager.GetStore<PetStore>().GetAllEgg();
		m_UIData.EggList = new List<PetEggData>(allEgg.Count);
		foreach (KeyValuePair<uint, PetEggData> item in allEgg)
		{
			m_UIData.EggList.Add(item.Value);
		}
	}

	private void RefreshView()
	{
		m_listBagEgg.Count = m_UIData.EggList.Count;
		m_listHatchEgg.Count = 10;
		if (m_listBagEgg.Count == 0)
		{
			SetSelectedEgg(-1);
		}
	}

	private void ClearSelectedEgg()
	{
		m_UIData.SelectedEgg.ForEach((int index) =>
		{
			m_listBagEgg.ModuleTable.GetCellByIndex(index)?.RefreshSelected(isSelect: false, 0);
		});
		m_UIData.SelectedEgg.Clear();
	}

	private void RefreshSelectedEgg()
	{
		for (int i = 0; i < m_UIData.SelectedEgg.Count; i++)
		{
			int index = m_UIData.SelectedEgg.get_Item(i);
			m_listBagEgg.ModuleTable.GetCellByIndex(index)?.RefreshSelected(m_UIData.IsMutiSelect, i + 1);
		}
	}

	public void SetSelectedEgg(int itemIndex)
	{
		if (!m_UIData.IsMutiSelect)
		{
			ClearSelectedEgg();
		}
		if (itemIndex < 0 && m_UIData.SelectedEgg.Count == 0)
		{
			m_toggleEggSelected.Value = false;
			return;
		}
		m_toggleEggSelected.Value = true;
		int num = m_UIData.SelectedEgg.IndexOf(itemIndex);
		if (num >= 0)
		{
			if (m_UIData.SelectedEgg.Count <= 1)
			{
				return;
			}
			m_UIData.SelectedEgg.RemoveAt(num);
			m_listBagEgg.ModuleTable.GetCellByIndex(itemIndex)?.RefreshSelected(isSelect: false, 0);
			itemIndex = m_UIData.SelectedEgg.get_Item(0);
		}
		else
		{
			int num2 = 5;
			if (m_UIData.SelectedEgg.Count >= num2)
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("advanced_incubator_full_cannot_add_egg"));
				return;
			}
			m_UIData.SelectedEgg.Add(itemIndex);
		}
		CellPetEggItem cellByIndex = m_listBagEgg.ModuleTable.GetCellByIndex(itemIndex);
		if (cellByIndex != null)
		{
			RefreshSelectedEgg();
			PetEggData eggData = cellByIndex.m_EggData;
			m_toggleEggSelected.Value = true;
			TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)eggData.configId);
			m_imgEggIcon.Value = data.eggImg.SafeGetData(0);
			m_txtEggEnvName.Value = TDWordsTable.GetValue("ui_modulePetHatchEggInfoNew_01");
			m_txtEggName.Value = data.name.value;
			m_txtEggDesc.Value = data.desc.value;
			m_imgEggQuality.Value = "UI/Atlas/BSCommon/tex_homecommontip_bg_quality_0.png";
			m_listEggStar.Count = AzurWorld.ItemMgr.GetItemShowStarNum(14, (int)eggData.configId);
			PetStore store = StoreManager.GetStore<PetStore>();
			int num3 = 0;
			int eggIncubationTime = store.GetEggIncubationTime((int)eggData.configId, eggData.hatchBuildGuid, isProduct: false, 0uL);
			m_txtTime.Value = TimeUtility.SecondToLangString(eggIncubationTime);
			if (num3 > 0)
			{
				int eggIncubationTime2 = store.GetEggIncubationTime((int)eggData.configId, eggData.hatchBuildGuid, isProduct: false, (ulong)num3);
				m_txtPreviewTime.Value = TimeUtility.SecondToLangString(eggIncubationTime2);
			}
			else
			{
				m_txtPreviewTime.Value = "";
			}
		}
	}
}
