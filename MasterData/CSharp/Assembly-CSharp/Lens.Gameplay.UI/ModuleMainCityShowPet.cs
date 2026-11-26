using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ModuleMainCityShowPet : UIModule
{
	protected const string RATING = "rating";

	protected const string ICON_FLASH = "icon_flash";

	protected const string ICON_SPECIAL = "icon_special";

	protected const string ACTIVE_FLASH_TAG = "active_flashTag";

	protected const string ACTIVE_SPECIAL_TAG = "active_specialTag";

	protected const string ACTIVE_CROWN = "active_crown";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_LV_NOW = "txt_lvNow";

	protected const string TXT_LV_MAX = "txt_lvMax";

	protected const string ACTIVE_SHOW_PET = "active_showPet";

	protected const string IMG_CROWN_BG = "img_crownBg";

	protected const string IMG_CROWN = "img_crown";

	protected const string ACTIVE_DIFF_COLOR_TAG = "active_diffColorTag";

	protected UIBindingBinderWrap<ModulePetBoxRating> m_rating;

	protected LImageBinderWrap<string> m_iconFlash;

	protected LImageBinderWrap<string> m_iconSpecial;

	protected GameObjectBinderWrapBool m_activeFlashTag;

	protected GameObjectBinderWrapBool m_activeSpecialTag;

	protected GameObjectBinderWrapBool m_activeCrown;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLvNow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLvMax;

	protected GameObjectBinderWrapBool m_activeShowPet;

	protected LImageBinderWrap<string> m_imgCrownBg;

	protected LImageBinderWrap<string> m_imgCrown;

	protected GameObjectBinderWrapBool m_activeDiffColorTag;

	private ulong m_curPetGuid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rating = new UIBindingBinderWrap<ModulePetBoxRating>("rating", bind, this);
		m_iconFlash = new LImageBinderWrap<string>("icon_flash", bind);
		m_iconSpecial = new LImageBinderWrap<string>("icon_special", bind);
		m_activeFlashTag = new GameObjectBinderWrapBool("active_flashTag", bind);
		m_activeSpecialTag = new GameObjectBinderWrapBool("active_specialTag", bind);
		m_activeCrown = new GameObjectBinderWrapBool("active_crown", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtLvNow = new LTextMeshProUGUIBinderWrap<string>("txt_lvNow", bind);
		m_txtLvMax = new LTextMeshProUGUIBinderWrap<string>("txt_lvMax", bind);
		m_activeShowPet = new GameObjectBinderWrapBool("active_showPet", bind);
		m_imgCrownBg = new LImageBinderWrap<string>("img_crownBg", bind);
		m_imgCrown = new LImageBinderWrap<string>("img_crown", bind);
		m_activeDiffColorTag = new GameObjectBinderWrapBool("active_diffColorTag", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rating.Dispose();
	}

	public override void Created()
	{
		m_activeShowPet.Value = false;
	}

	public void RegisterEvent()
	{
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeShowPet, _OnShowPetEvent);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPet, _OnPetStoreRefresh);
	}

	private void _OnPetStoreRefresh(EPetStoreEvent id, VarList args)
	{
		if (m_curPetGuid != 0L)
		{
			if (!StoreManager.GetStore<PetStore>().petDic.ContainsKey(m_curPetGuid))
			{
				m_activeShowPet.Value = false;
				m_curPetGuid = 0uL;
			}
			else
			{
				RefreshPet(m_curPetGuid);
			}
		}
	}

	private void _OnShowPetEvent(EHomeEvents id, VarList args)
	{
		if (id != EHomeEvents.HomeShowPet)
		{
			return;
		}
		uint num = args.GetUint(0);
		if (num == 0)
		{
			m_activeShowPet.Value = false;
			return;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(num);
		if (buildData.GetBuildType() == WorldMapBuildType.WmbtPetShow)
		{
			if (buildData.showPetGuid != 0)
			{
				RefreshPet(buildData.showPetGuid);
			}
			else
			{
				m_activeShowPet.Value = false;
			}
		}
	}

	public void RefreshPet(ulong petGuid)
	{
		if (StoreManager.GetStore<PetStore>().petDic.TryGetValue(petGuid, out var value))
		{
			m_curPetGuid = petGuid;
			m_activeShowPet.Value = true;
			m_txtName.Value = value.petName;
			int count = TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance().count;
			m_txtLvNow.Value = value.lv.ToString();
			m_txtLvMax.Value = StringTool.Format("/{0}", count);
			if (m_rating.Value != null)
			{
				m_rating.Value.ApplyTxtColor = true;
				TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(value.configId);
				m_rating.Value.SetGrade((int)value.grade, data.petStage, data.petrare);
			}
			m_activeFlashTag.Value = value.HasFlashGene();
			m_activeSpecialTag.Value = value.IsSpecialPet() != 0;
			m_activeDiffColorTag.Value = value.colorMatId != 0;
			RefreshCrown(petGuid);
		}
	}

	private void RefreshCrown(ulong petGuid)
	{
		m_imgCrown.Value = string.Empty;
		m_imgCrownBg.Value = string.Empty;
		m_activeCrown.Value = false;
		if (GetPetTalentByTotalIV(LuaShitManager.L_PetStore.DoFunc<ulong, int>("getPetSixDimPotentialQualificationByGuid", petGuid), out var cfg))
		{
			string first = GetFirst(cfg.pixelIcon);
			string first2 = GetFirst(cfg.nameBg);
			m_imgCrown.Value = first;
			m_imgCrownBg.Value = first2;
			m_activeCrown.Value = !string.IsNullOrEmpty(first);
		}
	}

	private static string GetFirst(string[] arr)
	{
		if (arr == null || arr.Length == 0)
		{
			return string.Empty;
		}
		return arr[0];
	}

	private static bool GetPetTalentByTotalIV(int totalIV, out TDPetTalent cfg)
	{
		foreach (KeyValuePair<int, TDPetTalent> item in TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance())
		{
			TDPetTalent value = item.Value;
			List<int> grade = value.grade;
			if (grade != null && grade.Count >= 2 && totalIV >= grade.get_Item(0) && totalIV <= grade.get_Item(1))
			{
				cfg = value;
				return true;
			}
		}
		cfg = default;
		return false;
	}

	public override void OnOpen()
	{
		m_activeShowPet.Value = false;
	}

	public override void OnShow()
	{
	}

	public override void OnHide()
	{
	}

	public override void OnClose()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeShowPet, _OnShowPetEvent);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPet, _OnPetStoreRefresh);
	}

	public override void Destroy()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeShowPet, _OnShowPetEvent);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPet, _OnPetStoreRefresh);
		base.Destroy();
	}
}
