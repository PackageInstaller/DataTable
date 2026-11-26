using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePetInfo : UIModule
{
	protected const string TXT_PET_NAME = "txt_petName";

	protected const string TXT_PET_LV = "txt_petLv";

	protected const string LABOR_LIST = "laborList";

	protected const string LABOR_DETAIL_LIST = "laborDetailList";

	protected const string IMG_PET_ICON = "img_petIcon";

	protected const string TXT_PET_HUNGER = "txt_petHunger";

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetLv;

	protected LListBinderModuleWrap<CellLaborGrade> m_laborList;

	protected LListBinderModuleWrap<CellPetLaborDetail> m_laborDetailList;

	protected LImageBinderWrap<string> m_imgPetIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetHunger;

	protected const string ANI_MODULE_PET_INFO_PART = "ani_modulePetInfoPart";

	protected Animation m_aniModulePetInfoPart;

	private PetData m_PetData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniModulePetInfoPart = bind.GetComponent<Animation>("ani_modulePetInfoPart");
		m_txtPetName = new LTextMeshProUGUIBinderWrap<string>("txt_petName", bind);
		m_txtPetLv = new LTextMeshProUGUIBinderWrap<string>("txt_petLv", bind);
		m_laborList = new LListBinderModuleWrap<CellLaborGrade>("laborList", bind, this);
		m_laborDetailList = new LListBinderModuleWrap<CellPetLaborDetail>("laborDetailList", bind, this);
		m_imgPetIcon = new LImageBinderWrap<string>("img_petIcon", bind);
		m_txtPetHunger = new LTextMeshProUGUIBinderWrap<string>("txt_petHunger", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_laborList.Dispose();
		m_laborDetailList.Dispose();
	}

	public override void Created()
	{
		m_laborList.SetOnAddAction(OnLaborAdded);
		m_laborList.SetOnDeleteAction(OnLaborDeleted);
		m_laborDetailList.SetOnAddAction(OnLaborDetailAdded);
		m_laborDetailList.SetOnDeleteAction(OnLaborDetailDeleted);
	}

	private void OnLaborDetailDeleted(GameObject arg0, int arg1, bool arg2, CellPetLaborDetail cell)
	{
		cell.Clear();
	}

	private void OnLaborDeleted(GameObject arg0, int idx, bool arg2, CellLaborGrade cell)
	{
	}

	private void OnLaborDetailAdded(GameObject go, int idx, bool arg2, CellPetLaborDetail cell)
	{
		cell.RefreshUI(m_PetData, idx);
	}

	private void OnLaborAdded(GameObject go, int idx, bool arg2, CellLaborGrade cell)
	{
		cell.RefreshUI(m_PetData, idx);
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
	}

	public void RefreshUI(ulong petGuid)
	{
		if (m_PetData != null && m_PetData.guid == petGuid)
		{
			m_aniModulePetInfoPart.Play("anim_homecenter_pet_info_show");
		}
		else
		{
			if (!StoreManager.GetStore<PetStore>().petDic.TryGetValue(petGuid, out var value))
			{
				return;
			}
			m_PetData = value;
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(value.configId);
			uint num = value.IsSpecialPet();
			string value2 = data.petPixelIcon.SafeGetDataSlient(0);
			if (num != 0)
			{
				List<string> list = data.petPixelIconSp.SafeGetDataSlient((int)(num - 1));
				if (list != null && list.Count > 0)
				{
					value2 = list.get_Item(0);
				}
			}
			m_imgPetIcon.Value = value2;
			TDPetHomeTalent data2 = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(value.configId);
			if (data2 != null)
			{
				m_txtPetHunger.Value = $"{value.satietyVal}<size=22><alpha=#CC>/{data2.satietyScore}</size>";
			}
			else
			{
				m_txtPetHunger.Value = $"{value.satietyVal}/0";
			}
			m_laborDetailList.Count = value.GetLaborInfoList().Count;
			m_laborList.Count = value.GetLaborInfoList().Count;
			m_txtPetName.Value = value.petName;
			m_txtPetLv.Value = StringTool.Format(TDWordsTable.GetValue("ui_homecenter_level"), value.lv);
			m_aniModulePetInfoPart.Play("anim_homecenter_pet_info_fresh");
		}
	}

	public void PlayHideAni()
	{
		m_aniModulePetInfoPart.Play("anim_homecenter_pet_info_hide");
	}
}
