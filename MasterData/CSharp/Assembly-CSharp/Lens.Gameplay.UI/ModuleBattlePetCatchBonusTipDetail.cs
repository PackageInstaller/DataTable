using System.Collections.Generic;
using System.Globalization;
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

public class ModuleBattlePetCatchBonusTipDetail : ModuleBattlePetCatchBonusTip
{
	private const string BIND_ACTIVE_TIP = "active_tip";

	private const string BIND_ACTIVE_CATCH_RATE_TITLE = "active_catch_rate_title";

	private const string BIND_ACTIVE_CATCH_RATE_INFO = "active_catch_rate_info";

	private const string BIND_MODULE_RATE_TITLE = "module_rate_title";

	private const string BIND_MODULE_PETBOX_RATING = "module_petBox_rating";

	private const string BIND_TXT_BASE_CATCH_RATE = "txt_base_catch_rate";

	private const string BIND_TXT_CARD = "txt_card";

	private const string BIND_LIST_CATCH_RATE_INFO = "list_catch_rate_info";

	private const string BIND_LIST_PET_TIPS_GENE = "list_petTipsGene";

	private const string BIND_LIST_PET_CATCH_BONUS_ICON = "list_petCatchBonueIcon";

	private const string BIND_TXT_NAME = "txt_name";

	private const string BIND_TXT_LEVEL = "txt_level";

	private const string BIND_ACTIVE_ANNOY = "active_annoy";

	private const string BIND_ACTIVE_CATCH_LINE1 = "active_catch_line1";

	private const string BIND_ACTIVE_CATCH_LINE2 = "active_catch_line2";

	private const string BIND_ACTIVE_CATCH_LINE3 = "active_catch_line3";

	private const string BIND_ACTIVE_RECOMMAND = "active_recommand";

	private const string BIND_ACTIVE_CATCH_TITLE_A = "active_catch_TitleA";

	private const string BIND_ACTIVE_CATCH_INFO_A = "active_catch_InfoA";

	private const string BIND_ACTIVE_BTN_INFO = "active_btn_Info";

	private const string BIND_ACTIVE_PROMPT = "active_prompt";

	private const string BIND_TXT_PROMPT_LEVEL = "txt_prompt_level";

	private const string BIND_ON_CLICK_BTN = "onClick_btn";

	private const string BIND_TXT_CATCH_FORCE = "txt_catch_force";

	private const string BIND_TXT_PET_LEVEL = "txt_pet_level";

	private const string BIND_TXT_LEVEL_SUPPRESS = "txt_level_suppress";

	private const string BIND_COLOR_LEVEL_SUPPRESS = "color_level_suppress";

	private const string BIND_COLOR_LEVEL_SUPPRESS_DESC = "color_level_suppress_desc";

	private const string COLOR_LEVEL_SUPPRESSED = "#ffa8a8";

	private const string COLOR_LEVEL_NORMAL = "#96e3af";

	private LList m_geneList;

	private TableComponent<CellPetTipsGene> m_geneTable;

	private readonly List<NewGeneInfo> m_geneInfos = new List<NewGeneInfo>();

	private RectTransform m_rectStarLinkTitle;

	private const int CatchForceCurrencyId = 22;

	public override void BindComponent()
	{
		base.BindComponent();
		m_geneList = bind.Get<LList>("list_petTipsGene");
		m_rectStarLinkTitle = bind.GetComponent<RectTransform>("rect_starLinktitle");
	}

	public override void Created()
	{
		base.Created();
		m_geneTable = AddComponent<TableComponent<CellPetTipsGene>>();
		if (m_geneList != null)
		{
			m_geneList.onAddHandler = OnAddGeneCell;
			m_geneList.onDeleteHandler = OnDeleteGeneCell;
		}
		bind.SetBool("active_catch_rate_info", val: true);
		bind.SetBool("active_btn_Info", !AppConfigManager.IsMobilePlatformForUI);
		bind.SetBool("active_recommand", val: false);
		m_rateInfos.Clear();
		for (int i = 0; i < 5; i++)
		{
			m_rateInfos.Add(null);
		}
		if (m_rateInfoList != null)
		{
			m_rateInfoList.totalCount = m_rateInfos.Count;
			m_rateInfoList.ReloadData();
		}
		if (m_catchRateInfo != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_catchRateInfo);
		}
	}

	protected override CellBattlePetCatchRate SpawnRateCell(GameObject go)
	{
		return AddModuleMulti<CellBattlePetCatchDetailRate, GameObject>(this, go);
	}

	protected override void DespawnRateCell(GameObject go)
	{
		RemoveModuleMulti<CellBattlePetCatchDetailRate>(go);
	}

	protected override void UpdateInfos(float baseShowValue, List<BattleCatchRateInfo> infos)
	{
		VarList catchRateBaseContribution = GetCatchRateBaseContribution(selectEntityHandle);
		Dictionary<int, int> dictionary = new Dictionary<int, int>
		{
			[1] = 0,
			[2] = 1,
			[3] = 2
		};
		Dictionary<int, bool> dictionary2 = new Dictionary<int, bool>();
		if (infos != null)
		{
			for (int i = 0; i < infos.Count; i++)
			{
				BattleCatchRateInfo battleCatchRateInfo = infos.get_Item(i);
				if (dictionary.TryGetValue(battleCatchRateInfo.petCatchRateIndex, out var value) && catchRateBaseContribution != null && value < catchRateBaseContribution.count)
				{
					battleCatchRateInfo.recommand = catchRateBaseContribution.GetFloat(value) >= 0.4f;
				}
				battleCatchRateInfo.isNew = !rateInfoMaps.ContainsKey(battleCatchRateInfo.petCatchRateIndex);
				dictionary2.set_Item(battleCatchRateInfo.petCatchRateIndex, true);
			}
		}
		rateInfoMaps.Clear();
		foreach (KeyValuePair<int, bool> item in dictionary2)
		{
			rateInfoMaps.set_Item(item.Key, item.Value);
		}
		if (m_rectStarLinkTitle != null)
		{
			Vector3 localPosition = m_rectStarLinkTitle.localPosition;
			m_rectStarLinkTitle.localPosition = new Vector3(localPosition.x, -14.5f, localPosition.z);
		}
		ShowBaseValue(baseShowValue);
		ShowInfoList(infos);
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(22);
		float num = Mathf.Floor(AzurWorld.PetCatchManagerMgr.GetPetCatchLevelSuppress(petLevel, monsterType) * 100f) / 100f;
		bool petCatchLevelIsSuppressed = AzurWorld.PetCatchManagerMgr.GetPetCatchLevelIsSuppressed(petLevel, monsterType);
		bind.SetString("txt_catch_force", TDWordsTable.Get("ui_starlink_board_text_01", currencyNum.ToString()));
		bind.SetString("txt_pet_level", TDWordsTable.Get("ui_starlink_board_text_02", petLevel.ToString()));
		bind.SetString("txt_level_suppress", "×" + num.ToString("F2", CultureInfo.InvariantCulture));
		Color color = Color.white;
		ColorUtility.TryParseHtmlString(petCatchLevelIsSuppressed ? "#ffa8a8" : "#96e3af", out color);
		bind.SetColor("color_level_suppress", color);
		bind.SetColor("color_level_suppress_desc", color);
	}

	protected override void ShowInfoList(List<BattleCatchRateInfo> infos)
	{
		int num = infos?.Count ?? 0;
		bind.SetBool("active_catch_line1", num > 4);
		bind.SetBool("active_catch_line2", num > 4);
		bind.SetBool("active_catch_line3", num > 3);
		base.ShowInfoList(infos);
	}

	protected override void OnMonsterHistoryCatchInfoUpdate()
	{
		base.OnMonsterHistoryCatchInfoUpdate();
		m_geneInfos.Clear();
		if (catchPetInfo == null)
		{
			RefreshGeneList();
			return;
		}
		if (GetLensLevelById((int)catchPetInfo.petLenId) == 3 && catchPetInfo.geneInfos != null)
		{
			for (int i = 0; i < catchPetInfo.geneInfos.Count; i++)
			{
				m_geneInfos.Add(catchPetInfo.geneInfos.get_Item(i));
			}
		}
		RefreshGeneList();
	}

	public override void PlayScanAnim()
	{
		m_boardAnim.Stop();
		m_boardAnim.Rewind();
		m_boardAnim?.Play("anim_scan_tips_large_fresh");
	}

	private void RefreshGeneList()
	{
		if (!(m_geneList == null))
		{
			m_geneList.totalCount = m_geneInfos.Count;
			m_geneList.ReloadData();
		}
	}

	private void OnAddGeneCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_geneInfos.Count)
		{
			m_geneTable.Spawn(go, index)?.SetData(m_geneInfos.get_Item(index));
		}
	}

	private void OnDeleteGeneCell(GameObject go, int index, bool isAnim)
	{
		m_geneTable.Despawn(index);
	}

	private static VarList GetCatchRateBaseContribution(EntityHandle targetMonster)
	{
		if (targetMonster == null)
		{
			return null;
		}
		MonsterEntity entity = targetMonster.GetEntity<MonsterEntity>();
		if (entity != null)
		{
			return entity.data.catchProperty.GetCatchRateBaseContribution(entity.data);
		}
		KiBoBossEntity entity2 = targetMonster.GetEntity<KiBoBossEntity>();
		return entity2?.data.catchProperty.GetCatchRateBaseContribution(entity2.data);
	}

	private static int GetLensLevelById(int lensId)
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
}
