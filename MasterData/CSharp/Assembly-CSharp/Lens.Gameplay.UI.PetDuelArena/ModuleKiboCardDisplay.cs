using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class ModuleKiboCardDisplay : UIModule
{
	protected const string COST_NUM = "costNum";

	protected const string LEVEL_TEXT = "levelText";

	protected const string SELECT_ACTIVE = "selectActive";

	protected const string TAG_LIST = "tagList";

	protected const string IMG_BG = "img_bg";

	protected const string IMG_PET_ICON = "img_petIcon";

	protected const string IMG_ELEMENT_ICON = "img_elementIcon";

	protected const string IMG_SUB_ELEMENT_ICON = "img_subElementIcon";

	protected const string ACTIVE_SUB_ELEMENT_BG = "active_subElementBg";

	protected const string IMG_ELEMENT_BG = "img_elementBg";

	protected const string IMG_SUB_ELEMENT_BG = "img_subElementBg";

	protected const string TXT_PET_NAME = "txt_petName";

	protected const string IMG_COST_NUM = "img_costNum";

	protected const string IMG_GLOW_DEC = "img_glowDec";

	protected const string IMG_DEC = "img_dec";

	protected const string ACTIVE_SHINING = "activeShining";

	protected const string ACTIVE_SHINING_FX = "activeShiningFx";

	protected const string CELLCON_PET_CARD_EFFECTS = "cellconPetCardEffects";

	protected LImageBinderWrap<string> m_costNum;

	protected LTextMeshProUGUIBinderWrap<string> m_levelText;

	protected GameObjectBinderWrapBool m_selectActive;

	protected LListBinderModuleWrap<CellPetKiboDuelTag> m_tagList;

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgPetIcon;

	protected LImageBinderWrap<string> m_imgElementIcon;

	protected LImageBinderWrap<string> m_imgSubElementIcon;

	protected GameObjectBinderWrapBool m_activeSubElementBg;

	protected LImageBinderWrap<string> m_imgElementBg;

	protected LImageBinderWrap<string> m_imgSubElementBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetName;

	protected LImageBinderWrap<string> m_imgCostNum;

	protected LImageBinderWrap<string> m_imgGlowDec;

	protected LImageBinderWrap<string> m_imgDec;

	protected GameObjectBinderWrapBool m_activeShining;

	protected GameObjectBinderWrapBool m_activeShiningFx;

	protected UIBindingBinderWrap<CellconPetCardEffects> m_cellconPetCardEffects;

	private const string costIconPrefix = "UI/Icon/PetDuelIcon/tex_petduel_num_{0}.png";

	public List<int> tagIDs = new List<int>();

	private int petConfigId;

	private ulong petGuid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_costNum = new LImageBinderWrap<string>("costNum", bind);
		m_levelText = new LTextMeshProUGUIBinderWrap<string>("levelText", bind);
		m_selectActive = new GameObjectBinderWrapBool("selectActive", bind);
		m_tagList = new LListBinderModuleWrap<CellPetKiboDuelTag>("tagList", bind, this);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgPetIcon = new LImageBinderWrap<string>("img_petIcon", bind);
		m_imgElementIcon = new LImageBinderWrap<string>("img_elementIcon", bind);
		m_imgSubElementIcon = new LImageBinderWrap<string>("img_subElementIcon", bind);
		m_activeSubElementBg = new GameObjectBinderWrapBool("active_subElementBg", bind);
		m_imgElementBg = new LImageBinderWrap<string>("img_elementBg", bind);
		m_imgSubElementBg = new LImageBinderWrap<string>("img_subElementBg", bind);
		m_txtPetName = new LTextMeshProUGUIBinderWrap<string>("txt_petName", bind);
		m_imgCostNum = new LImageBinderWrap<string>("img_costNum", bind);
		m_imgGlowDec = new LImageBinderWrap<string>("img_glowDec", bind);
		m_imgDec = new LImageBinderWrap<string>("img_dec", bind);
		m_activeShining = new GameObjectBinderWrapBool("activeShining", bind);
		m_activeShiningFx = new GameObjectBinderWrapBool("activeShiningFx", bind);
		m_cellconPetCardEffects = new UIBindingBinderWrap<CellconPetCardEffects>("cellconPetCardEffects", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tagList.Dispose();
		m_cellconPetCardEffects.Dispose();
	}

	public override void Created()
	{
		m_tagList.SetOnAddAction((GameObject go, int index, bool b, CellPetKiboDuelTag item) =>
		{
			item.SetData(tagIDs.get_Item(index));
		});
	}

	public void SetGuid(ulong guid)
	{
		if (petGuid != guid)
		{
			petGuid = guid;
			PetData pet = StoreManager.GetStore<KiBoDuelStore>().GetPet(guid);
			if (pet != null)
			{
				petConfigId = pet.configId;
				RefreshPlayerPetInfo();
			}
		}
	}

	public void SetData(KiboDuelFormationPetInfo petInfo)
	{
		petConfigId = petInfo.petConfigId;
		petGuid = petInfo.guid;
		if (petInfo.is_trial)
		{
			RefreshSystemPetInfo();
		}
		else
		{
			RefreshPlayerPetInfo();
		}
	}

	public void RefreshSystemPetInfo()
	{
		RefreshPetEffects(null);
		int key = petConfigId;
		TDTrialPet data = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData(key);
		if (data == default(TDTrialPet))
		{
			MJLog.LogError("trialPet表内找不到 id{0}", key.ToString(), ELogModule.KiboDuel);
			return;
		}
		int trialPet = data.trialPet;
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(trialPet);
		if (data2 == default(TDPet))
		{
			MJLog.LogError("pet表内找不到 id{0}", key.ToString(), ELogModule.KiboDuel);
			return;
		}
		string[] kiboCardIcon = data2.kiboCardIcon;
		m_imgPetIcon.Value = kiboCardIcon[0];
		m_imgBg.Value = kiboCardIcon[1];
		RefreshElementInfo(data2);
		m_txtPetName.Value = AzurWorld.KiboDuelSystemMgr.GetPetNameByGuid(petGuid);
		int trialPetLevel = StoreManager.GetStore<KiBoDuelStore>().GetTrialPetLevel(data.trialPetLevel);
		m_levelText.Value = $"Lv {trialPetLevel}";
		RefreshTagList(trialPet);
		int num = LuaShitManager.L_PetStore.DoFunc<int, int>("getPetOriginalCost", trialPet);
		m_imgCostNum.Value = $"UI/Icon/PetDuelIcon/tex_petduel_num_{num}.png";
	}

	public void RefreshPlayerPetInfo()
	{
		ulong num = petGuid;
		PetData pet = StoreManager.GetStore<KiBoDuelStore>().GetPet(num);
		RefreshPetEffects(pet);
		if (pet == null)
		{
			return;
		}
		int configId = pet.configId;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		int num2 = (int)pet.IsSpecialPet();
		List<string> list = null;
		if (num2 != 0)
		{
			if (num2 > 0 && num2 - 1 < data.kiboCardIconSp.Count)
			{
				list = data.kiboCardIconSp.get_Item(num2 - 1);
				if (list.Count > 1)
				{
					m_imgPetIcon.Value = list.get_Item(0);
					m_imgBg.Value = list.get_Item(1);
				}
				else
				{
					string[] array = list.get_Item(0).Split(',');
					m_imgPetIcon.Value = array[0];
					if (array.Length > 1)
					{
						m_imgBg.Value = array[1];
					}
				}
			}
		}
		else
		{
			list = data.kiboCardIcon?.ToList();
			m_imgPetIcon.Value = list.get_Item(0);
			m_imgBg.Value = list.get_Item(1);
		}
		m_txtPetName.Value = AzurWorld.KiboDuelSystemMgr.GetPetNameByGuid(num);
		RefreshElementInfo(data);
		m_levelText.Value = $"Lv {pet.lv}";
		RefreshTagList(configId);
		int num3 = LuaShitManager.L_PetStore.DoFunc<int, int>("getPetOriginalCost", configId);
		m_imgCostNum.Value = $"UI/Icon/PetDuelIcon/tex_petduel_num_{num3}.png";
	}

	private void RefreshPetEffects(PetData petData)
	{
		bool flag = petData?.HasFlashGene() ?? false;
		bool isStarColor = petData != null && petData.colorMatId != 0;
		m_activeShining.Value = flag;
		m_activeShiningFx.Value = flag;
		m_cellconPetCardEffects.Value.SetEffects(flag, isStarColor);
	}

	private void RefreshTagList(int petId)
	{
		List<int> list = (tagIDs = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId).kiboDuelTag);
		m_tagList.Count = list.Count;
	}

	private void RefreshElementInfo(TDPet petTD)
	{
		List<int> element = petTD.element;
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(0));
		m_imgElementBg.Value = data.kiboDuelCard[2];
		m_imgElementIcon.Value = data.kiboDuelCard[3];
		m_imgGlowDec.Value = data.kiboDuelCard[1];
		m_imgDec.Value = data.kiboDuelCard[0];
		if (element.Count > 1)
		{
			m_activeSubElementBg.Value = true;
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(1));
			m_imgSubElementBg.Value = data2.kiboDuelCard[6];
			m_imgSubElementIcon.Value = data2.kiboDuelCard[7];
		}
		else
		{
			m_activeSubElementBg.Value = false;
		}
	}

	public void RefreshSelectByGuid(ulong guid)
	{
		m_selectActive.Value = guid == petGuid;
	}
}
