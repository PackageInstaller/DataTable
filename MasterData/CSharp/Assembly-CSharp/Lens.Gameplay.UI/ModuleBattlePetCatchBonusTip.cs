using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleBattlePetCatchBonusTip : UIModule
{
	protected enum RateIndex
	{
		Final,
		Base,
		Hp,
		Graph,
		Food,
		NestCoop,
		Link,
		Guarantee
	}

	private const string BIND_ACTIVE_TIP = "active_tip";

	private const string BIND_ACTIVE_CATCH_RATE_TITLE = "active_catch_rate_title";

	private const string BIND_ACTIVE_CATCH_RATE_INFO = "active_catch_rate_info";

	private const string BIND_MODULE_RATE_TITLE = "module_rate_title";

	private const string BIND_MODULE_PETBOX_RATING = "module_petBox_rating";

	private const string BIND_TXT_BASE_CATCH_RATE = "txt_base_catch_rate";

	private const string BIND_TXT_CARD = "txt_card";

	private const string BIND_TXT_NAME = "txt_name";

	private const string BIND_TXT_LEVEL = "txt_level";

	private const string BIND_ACTIVE_ANNOY = "active_annoy";

	private const string BIND_LIST_CATCH_RATE_INFO = "list_catch_rate_info";

	private const string BIND_LIST_PET_CATCH_BONUS_ICON = "list_petCatchBonueIcon";

	private const string BIND_ACTIVE_CATCH_LINE1 = "active_catch_line1";

	private const string BIND_ACTIVE_CATCH_LINE_BG1 = "active_catch_line_bg1";

	private const string BIND_ACTIVE_CATCH_TITLE_A = "active_catch_TitleA";

	private const string BIND_ACTIVE_CATCH_INFO_A = "active_catch_InfoA";

	private const string BIND_ACTIVE_BTN_INFO = "active_btn_Info";

	private const string BIND_ACTIVE_PROMPT = "active_prompt";

	private const string BIND_TXT_PROMPT_LEVEL = "txt_prompt_level";

	private const string BIND_ON_CLICK_BTN = "onClick_btn";

	private const int CATCH_FORCE_CURRENCY_ID = 22;

	private ModuleBattlePetCatchRateTitle m_moduleRateTitle;

	private ModulePetBoxRating m_modulePetBoxRating;

	protected LList m_rateInfoList;

	protected LList m_bonusIconList;

	private readonly Dictionary<int, CellBattlePetCatchRate> m_rateCellByIndex = new Dictionary<int, CellBattlePetCatchRate>();

	protected readonly List<BattleCatchRateInfo> m_rateInfos = new List<BattleCatchRateInfo>();

	private TableComponent<CellPetCatchBonusIcon> m_bonusIconTable;

	private readonly List<int> m_bonusIconRanks = new List<int>();

	private RectTransform m_lineBgGroup1;

	protected RectTransform m_catchRateInfo;

	protected Animation m_boardAnim;

	protected readonly Dictionary<int, bool> rateInfoMaps = new Dictionary<int, bool>();

	protected List<CatchPetInfo> petInfo;

	protected EntityHandle selectEntityHandle;

	protected MonsterEntity monsterEntity;

	protected KiBoBossEntity kiboBossEntity;

	protected CatchPetInfo catchPetInfo;

	protected bool isDetails;

	protected bool tipVisible;

	public Action onClick;

	protected int petLevel;

	protected EMonsterType monsterType;

	public override void BindComponent()
	{
		base.BindComponent();
		bind.SetAction("onClick_btn", OnClickBtn);
		UIBinding uIBinding = bind.Get<UIBinding>("module_rate_title");
		if (uIBinding != null)
		{
			m_moduleRateTitle = AddModule<ModuleBattlePetCatchRateTitle, GameObject>(this, uIBinding.gameObject);
		}
		UIBinding uIBinding2 = bind.Get<UIBinding>("module_petBox_rating");
		if (uIBinding2 != null)
		{
			m_modulePetBoxRating = AddModule<ModulePetBoxRating, GameObject>(this, uIBinding2.gameObject);
		}
		m_rateInfoList = bind.Get<LList>("list_catch_rate_info");
		m_bonusIconList = bind.Get<LList>("list_petCatchBonueIcon");
		m_lineBgGroup1 = bind.GetComponent<RectTransform>("lineBgGroup1");
		m_catchRateInfo = bind.GetComponent<RectTransform>("catchRateInfo");
		m_boardAnim = bind.GetComponent<Animation>("anim_Board");
	}

	public override void Created()
	{
		m_bonusIconTable = AddComponent<TableComponent<CellPetCatchBonusIcon>>();
		if (m_rateInfoList != null)
		{
			m_rateInfoList.onAddHandler = OnAddRateCell;
			m_rateInfoList.onDeleteHandler = OnDeleteRateCell;
		}
		if (m_bonusIconList != null)
		{
			m_bonusIconList.onAddHandler = OnAddBonusIconCell;
			m_bonusIconList.onDeleteHandler = OnDeleteBonusIconCell;
		}
		bind.SetBool("active_tip", val: false);
		bind.SetBool("active_catch_rate_title", val: true);
		bind.SetBool("active_catch_rate_info", val: false);
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		bind.SetBool("active_btn_Info", isPcPlatformForUI);
		bind.SetBool("active_prompt", val: false);
		bind.SetString("txt_card", TDWordsTable.GetValue("ui_starlink_catch_basic_factor"));
		tipVisible = false;
		monsterEntity = null;
		kiboBossEntity = null;
		catchPetInfo = null;
	}

	public virtual void SetPetData(List<CatchPetInfo> data, bool details = false)
	{
		petInfo = data;
		isDetails = details;
	}

	public virtual float? SetSelectMonster(bool refreshModuleRate = true)
	{
		if (petInfo == null || petInfo.Count == 0)
		{
			return null;
		}
		PetCatchManager petCatchManagerMgr = AzurWorld.PetCatchManagerMgr;
		if (petCatchManagerMgr == null)
		{
			return null;
		}
		int catchCurSelectIndex = petCatchManagerMgr.GetCatchCurSelectIndex();
		List<EntityHandle> selectMonsterList = petCatchManagerMgr.GetSelectMonsterList();
		if (selectMonsterList == null || catchCurSelectIndex < 0 || catchCurSelectIndex >= selectMonsterList.Count)
		{
			return null;
		}
		selectEntityHandle = selectMonsterList.get_Item(catchCurSelectIndex);
		if (selectEntityHandle.entity is MonsterEntity)
		{
			monsterEntity = selectEntityHandle.entity as MonsterEntity;
			if (selectEntityHandle?.entity == null || !monsterEntity.CanBeChosen())
			{
				Hide();
				return null;
			}
		}
		else if (selectEntityHandle.entity is KiBoBossEntity)
		{
			kiboBossEntity = selectEntityHandle.entity as KiBoBossEntity;
			if (selectEntityHandle?.entity == null || !kiboBossEntity.CanBeChosen())
			{
				Hide();
				return null;
			}
		}
		int foodBuffValue = GetFoodBuffValue();
		VarList catchRateInfos = GetCatchRateInfos(selectEntityHandle, foodBuffValue);
		int num = catchRateInfos?.count ?? 0;
		if (num <= 0)
		{
			return null;
		}
		List<float> list = FixCatchRateShowList(catchRateInfos);
		float num2 = list.get_Item(0);
		if (refreshModuleRate)
		{
			m_moduleRateTitle?.SetData(num2);
		}
		RefreshMonsterBasicInfo(selectEntityHandle);
		OnMonsterHistoryCatchInfoUpdate();
		List<BattleCatchRateInfo> infos = BuildRateInfos(list, num);
		float baseShowValue = list.get_Item(1);
		UpdateInfos(baseShowValue, infos);
		ShowTip();
		return num2;
	}

	public void SetModuleRateTitle(float rate)
	{
		m_moduleRateTitle?.SetTxtRate(rate);
	}

	public void Hide()
	{
		bind.SetBool("active_tip", val: false);
		tipVisible = false;
	}

	public virtual void ShowTip()
	{
		bind.SetBool("active_tip", val: true);
		tipVisible = true;
	}

	public virtual void PlayScanAnim()
	{
		m_boardAnim.Stop();
		m_boardAnim.Rewind();
		m_boardAnim?.Play("anim_scan_tips_small_fresh");
		if (tipVisible && parent is ModuleBattlePetCatchBonus { IsCatchEvent: not false } moduleBattlePetCatchBonus)
		{
			moduleBattlePetCatchBonus.SetCatchEventState(state: false);
		}
	}

	protected virtual void UpdateInfos(float baseShowValue, List<BattleCatchRateInfo> infos)
	{
		ShowBaseValue(baseShowValue);
		ShowInfoList(infos);
	}

	protected virtual void ShowInfoList(List<BattleCatchRateInfo> infos)
	{
		int num = infos?.Count ?? 0;
		bind.SetBool("active_catch_line1", num > 4);
		bind.SetBool("active_catch_line_bg1", num > 4);
		m_rateInfos.Clear();
		if (infos != null)
		{
			m_rateInfos.AddRange(infos);
		}
		if (m_rateInfoList != null)
		{
			m_rateInfoList.totalCount = m_rateInfos.Count;
			m_rateInfoList.ReloadData();
		}
		if (m_lineBgGroup1 != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_lineBgGroup1);
		}
		if (m_catchRateInfo != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_catchRateInfo);
		}
	}

	protected void ShowBaseValue(float baseShowValue)
	{
		bind.SetString("txt_base_catch_rate", PetCatchRateDisplayUtil.FormatRateText(baseShowValue));
	}

	protected virtual void OnMonsterHistoryCatchInfoUpdate()
	{
		if (monsterEntity == null && kiboBossEntity == null)
		{
			return;
		}
		PetStore petStore = AzurWorld.HomeMgr?.GetPetStore();
		ulong uuid = 0uL;
		if (monsterEntity != null)
		{
			uuid = monsterEntity.data.UUID;
		}
		if (kiboBossEntity != null)
		{
			uuid = kiboBossEntity.data.UUID;
		}
		catchPetInfo = petStore?.GetTargetMonsterEntityHistoryCatchPetInfo(uuid);
		if (catchPetInfo == null)
		{
			return;
		}
		if (catchPetInfo.rank != 0)
		{
			m_modulePetBoxRating?.SetLockGrade((int)catchPetInfo.rank);
		}
		if (catchPetInfo.petLenId != 0)
		{
			m_modulePetBoxRating?.SetScanLevel((int)catchPetInfo.petLenId);
		}
		else
		{
			m_modulePetBoxRating?.SetLockGradeAndRank();
		}
		int lensLevelById = GetLensLevelById((int)catchPetInfo.petLenId);
		bind.SetBool("active_catch_TitleA", lensLevelById >= 1);
		bind.SetBool("active_catch_InfoA", lensLevelById >= 2);
		switch (lensLevelById)
		{
		case 2:
		{
			int num = Mathf.Max(0, (int)catchPetInfo.geneSize);
			List<int> list2 = new List<int>(num);
			for (int j = 0; j < num; j++)
			{
				list2.Add(0);
			}
			ShowBonusIcons(list2);
			break;
		}
		case 3:
		{
			List<int> list = new List<int>();
			if (catchPetInfo.geneInfos != null)
			{
				for (int i = 0; i < catchPetInfo.geneInfos.Count; i++)
				{
					list.Add(Mathf.Clamp(TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData((int)catchPetInfo.geneInfos.get_Item(i).geneId).rarity, 0, 6));
				}
			}
			ShowBonusIcons(list);
			break;
		}
		default:
			ShowBonusIcons(null);
			break;
		}
	}

	protected List<float> FixCatchRateShowList(VarList list)
	{
		List<float> list2 = new List<float>(8);
		float num = PetCatchRateDisplayUtil.TruncateRateValue(list.GetFloat(0));
		float num2 = FixSingleValue(list.GetFloat(1));
		float num3 = FixSingleValue(list.GetFloat(2));
		float num4 = FixSingleValue(list.GetFloat(3));
		float num5 = FixSingleValue(list.GetFloat(4));
		float num6 = FixSingleValue(list.GetFloat(5));
		float num7 = FixSingleValue(list.GetFloat(6));
		float num8 = FixSingleValue(list.GetFloat(7));
		float num9 = num - num2 - num3 - num7 - num4 - num5 - num8 - num6;
		num2 += num9;
		if (Mathf.Abs(num2) < 1E-07f)
		{
			num2 = 0f;
		}
		list2.Add(num);
		list2.Add(num2);
		list2.Add(num3);
		list2.Add(num4);
		list2.Add(num5);
		list2.Add(num6);
		list2.Add(num7);
		list2.Add(num8);
		return list2;
	}

	protected static float FixSingleValue(float value)
	{
		return PetCatchRateDisplayUtil.TruncateRateValue(value);
	}

	protected virtual CellBattlePetCatchRate SpawnRateCell(GameObject go)
	{
		return AddModuleMulti<CellBattlePetCatchRate, GameObject>(this, go);
	}

	protected virtual void DespawnRateCell(GameObject go)
	{
		RemoveModuleMulti<CellBattlePetCatchRate>(go);
	}

	private void OnAddRateCell(GameObject go, int index, bool isAnim)
	{
		if (go == null)
		{
			return;
		}
		CellBattlePetCatchRate cellBattlePetCatchRate = SpawnRateCell(go);
		if (cellBattlePetCatchRate != null)
		{
			m_rateCellByIndex.set_Item(index, cellBattlePetCatchRate);
			if (index >= 0 && index < m_rateInfos.Count)
			{
				cellBattlePetCatchRate.RefreshInfo(m_rateInfos.get_Item(index));
			}
		}
	}

	private void OnDeleteRateCell(GameObject go, int index, bool isAnim)
	{
		if (go != null)
		{
			DespawnRateCell(go);
		}
		m_rateCellByIndex.Remove(index);
	}

	private void OnAddBonusIconCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_bonusIconRanks.Count)
		{
			m_bonusIconTable.Spawn(go, index)?.SetRank(m_bonusIconRanks.get_Item(index));
		}
	}

	private void OnDeleteBonusIconCell(GameObject go, int index, bool isAnim)
	{
		m_bonusIconTable.Despawn(index);
	}

	private void ShowBonusIcons(List<int> ranks)
	{
		m_bonusIconRanks.Clear();
		if (ranks != null)
		{
			m_bonusIconRanks.AddRange(ranks);
		}
		if (m_bonusIconList != null)
		{
			m_bonusIconList.totalCount = m_bonusIconRanks.Count;
			m_bonusIconList.ReloadData();
		}
	}

	private List<BattleCatchRateInfo> BuildRateInfos(List<float> fixedRateList, int listCount)
	{
		List<BattleCatchRateInfo> list = new List<BattleCatchRateInfo>();
		for (int i = 1; i <= listCount - 1; i++)
		{
			float num = fixedRateList.get_Item(i);
			bool flag = true;
			if ((double)Mathf.Abs(num) < 1E-06)
			{
				if (i == 4 || i == 7 || i == 3)
				{
					flag = false;
				}
				if (i == 5)
				{
					flag = false;
				}
			}
			if (i == 6)
			{
				flag = false;
			}
			if (flag)
			{
				list.Add(new BattleCatchRateInfo
				{
					petCatchRateIndex = i,
					isDetails = isDetails,
					petCatchRateValue = num
				});
			}
		}
		return list;
	}

	private void RefreshMonsterBasicInfo(EntityHandle targetMonster)
	{
		MonsterEntity entity = targetMonster.GetEntity<MonsterEntity>();
		KiBoBossEntity entity2 = targetMonster.GetEntity<KiBoBossEntity>();
		if (entity == null && entity2 == null)
		{
			return;
		}
		petLevel = 0;
		monsterType = EMonsterType.NONE;
		if (entity != null)
		{
			bind.SetString("txt_name", entity.data.GetMonsterNameString());
			if (entity.data.BelongUnit != null)
			{
				petLevel = AzurWorld.ScanMgr?.OnGetScanPetLevel(entity.data.BelongUnit) ?? entity.data.level;
			}
			else
			{
				petLevel = entity.data.level;
			}
			monsterType = entity.data.monsterType;
		}
		if (entity2 != null)
		{
			bind.SetString("txt_name", entity2.data.configName);
			petLevel = entity2.data.level;
			monsterType = (EMonsterType)entity2.data.config.enemyType;
		}
		bind.SetString("txt_level", $"lv.{petLevel}");
		bool petCatchAnnoy = AzurWorld.PetCatchManagerMgr.GetPetCatchAnnoy(petLevel, monsterType);
		bind.SetBool("active_prompt", petCatchAnnoy);
		bind.SetBool("active_annoy", petCatchAnnoy);
	}

	private int GetFoodBuffValue()
	{
		return StarLinkMealUtility.GetFoodItemBuffFortuneVal("STAR_LINK_UI_QUICK_USE_MEAL_LUCKY");
	}

	private VarList GetCatchRateInfos(EntityHandle targetMonster, int foodBuffValue)
	{
		MonsterEntity entity = targetMonster.GetEntity<MonsterEntity>();
		if (entity != null)
		{
			return entity.data.catchProperty.GetCatchRateInfos(entity.data, foodBuffValue);
		}
		KiBoBossEntity entity2 = targetMonster.GetEntity<KiBoBossEntity>();
		return entity2?.data.catchProperty.GetCatchRateInfos(entity2.data, foodBuffValue);
	}

	private int GetLensLevelById(int lensId)
	{
		if (lensId <= 0)
		{
			return 0;
		}
		for (int i = 0; i < ModuleCatchUseBuffItem.LensItemIds.Length; i++)
		{
			if (ModuleCatchUseBuffItem.LensItemIds[i] == lensId)
			{
				return i + 1;
			}
		}
		return 0;
	}

	private void OnClickBtn()
	{
		onClick?.Invoke();
	}
}
