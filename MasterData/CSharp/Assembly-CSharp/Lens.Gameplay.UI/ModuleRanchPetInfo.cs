using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleRanchPetInfo : UIModule
{
	protected const string TXT_PET_NAME = "txt_petName";

	protected const string TXT_PET_LV = "txt_petLv";

	protected const string LIST_REWARD_PREVIEW = "list_rewardPreview";

	protected const string IMG_PET_ICON = "img_petIcon";

	protected const string TXT_PET_HUNGER = "txt_petHunger";

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetLv;

	protected LListBinderModuleWrap<CellRanchItem> m_listRewardPreview;

	protected LImageBinderWrap<string> m_imgPetIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetHunger;

	protected const string ANI_MODULE_RANCH_PET_INFO_PART2 = "ani_moduleRanchPetInfoPart2";

	protected Animation m_aniModuleRanchPetInfoPart2;

	private PetData m_PetData;

	private List<CommonItem> m_Items;

	private CommonItem m_CountMaxItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniModuleRanchPetInfoPart2 = bind.GetComponent<Animation>("ani_moduleRanchPetInfoPart2");
		m_txtPetName = new LTextMeshProUGUIBinderWrap<string>("txt_petName", bind);
		m_txtPetLv = new LTextMeshProUGUIBinderWrap<string>("txt_petLv", bind);
		m_listRewardPreview = new LListBinderModuleWrap<CellRanchItem>("list_rewardPreview", bind, this);
		m_imgPetIcon = new LImageBinderWrap<string>("img_petIcon", bind);
		m_txtPetHunger = new LTextMeshProUGUIBinderWrap<string>("txt_petHunger", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewardPreview.Dispose();
	}

	public override void Created()
	{
		m_Items = AzurCollectionPool<List<CommonItem>, CommonItem>.Get();
		m_listRewardPreview.SetOnAddAction(OnRewardItemAdd);
	}

	private void OnRewardItemAdd(GameObject go, int idx, bool add, CellRanchItem cell)
	{
		cell.RefreshUI(m_Items.get_Item(idx), idx, m_Items.get_Item(idx) == m_CountMaxItem);
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		AzurCollectionPool<List<CommonItem>, CommonItem>.Release(m_Items);
	}

	public void RefreshUI(ulong petGuid)
	{
		if (!StoreManager.GetStore<PetStore>().petDic.TryGetValue(petGuid, out var value))
		{
			return;
		}
		m_PetData = value;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(value.configId);
		int num = (int)value.IsSpecialPet();
		string value2 = data.petPixelIcon.SafeGetDataSlient(0);
		if (num > 0)
		{
			List<string> list = data.petPixelIconSp.SafeGetDataSlient(num - 1);
			if (list != null && list.Count > 0)
			{
				value2 = list.get_Item(0);
			}
		}
		m_imgPetIcon.Value = value2;
		TDPetHomeTalent data2 = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(value.configId);
		if (data2 != null)
		{
			m_txtPetHunger.Value = $"{value.satietyVal}/<size=22><alpha=#CC>{data2.satietyScore}</size>";
		}
		else
		{
			m_txtPetHunger.Value = $"{value.satietyVal}/0";
		}
		m_txtPetName.Value = value.petName;
		m_txtPetLv.Value = StringTool.Format(TDWordsTable.GetValue("ui_homecenter_level"), value.lv);
		RefreshReward();
		m_aniModuleRanchPetInfoPart2.Play("anim_product_stationedManage_petdropitem_change");
	}

	private void RefreshReward()
	{
		m_Items.Clear();
		m_CountMaxItem = null;
		foreach (int farmProduct in TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(m_PetData.configId).farmProducts)
		{
			TDHomeDrop data = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(farmProduct);
			if (data == null)
			{
				continue;
			}
			foreach (int item in data.itemId)
			{
				int itemNum = Mathf.FloorToInt(3600f * (float)(data.maxValue + data.maxValue) * (float)data.rate / (float)data.dropTime * 100000f);
				CommonItem commonItem = new CommonItem
				{
					itemId = (uint)item,
					itemType = (uint)data.itemType,
					itemNum = (uint)itemNum
				};
				if (m_CountMaxItem == null || commonItem.itemNum > m_CountMaxItem.itemNum)
				{
					m_CountMaxItem = commonItem;
				}
				m_Items.Add(commonItem);
			}
		}
		m_Items.Sort((CommonItem a, CommonItem b) =>
		{
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)a.itemId);
			TDCommonItem data3 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)b.itemId);
			return (data2.rarity != data3.rarity) ? (data3.rarity - data2.rarity) : ((int)(a.itemId - b.itemId));
		});
		m_listRewardPreview.Count = m_Items.Count;
	}

	public void PlayHideAni()
	{
		m_aniModuleRanchPetInfoPart2.Play("anim_product_stationedManage_petdropitem_out");
	}
}
