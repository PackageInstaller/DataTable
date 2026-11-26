using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageStarBless")]
public class PageStarBless : Page
{
	protected const string MODULE_UPGRATE_BASE = "module_upgrateBase";

	protected const string ACTIVE_AUTO_BLESS = "active_autoBless";

	protected const string ACTIVE_SINGLE_BLESS = "active_singleBless";

	protected const string AUTO_SKILL_LIST = "autoSkillList";

	protected const string AUTO_ATT_LIST = "autoAttList";

	protected const string SINGLE_SKILL_LIST = "singleSkillList";

	protected const string SINGLE_ATT_LIST = "singleAttList";

	protected UIBindingBinderWrap<ModuleUpgrateBase> m_moduleUpgrateBase;

	protected GameObjectBinderWrapBool m_activeAutoBless;

	protected GameObjectBinderWrapBool m_activeSingleBless;

	protected LListBinderModuleWrap<CellStarSkillUpgrate> m_autoSkillList;

	protected LListBinderModuleWrap<CellAttUpgrate> m_autoAttList;

	protected LListBinderModuleWrap<CellStarSkillUpgrate> m_singleSkillList;

	protected LListBinderModuleWrap<CellAttUpgrate> m_singleAttList;

	private readonly List<CellStarSkillParams> m_autoSkillData = new List<CellStarSkillParams>();

	private readonly List<CellAttUpgrateParams> m_autoAttData = new List<CellAttUpgrateParams>();

	private Action m_callback;

	private string m_txtTitle;

	private string m_txtSubTitle;

	private const string GAMEPAD_AREA_AUTO = "Auto";

	private const string GAMEPAD_AREA_NO_AUTO = "NoAuto";

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleUpgrateBase = new UIBindingBinderWrap<ModuleUpgrateBase>("module_upgrateBase", bind, this);
		m_activeAutoBless = new GameObjectBinderWrapBool("active_autoBless", bind);
		m_activeSingleBless = new GameObjectBinderWrapBool("active_singleBless", bind);
		m_autoSkillList = new LListBinderModuleWrap<CellStarSkillUpgrate>("autoSkillList", bind, this);
		m_autoAttList = new LListBinderModuleWrap<CellAttUpgrate>("autoAttList", bind, this);
		m_singleSkillList = new LListBinderModuleWrap<CellStarSkillUpgrate>("singleSkillList", bind, this);
		m_singleAttList = new LListBinderModuleWrap<CellAttUpgrate>("singleAttList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleUpgrateBase.Dispose();
		m_autoSkillList.Dispose();
		m_autoAttList.Dispose();
		m_singleSkillList.Dispose();
		m_singleAttList.Dispose();
	}

	public override void Created()
	{
		m_autoSkillList.SetOnAddAction(OnAutoSkillAdd);
		m_autoAttList.SetOnAddAction(OnAutoAttAdd);
		m_singleSkillList.SetOnAddAction(OnSingleSkillAdd);
		m_singleAttList.SetOnAddAction(OnSingleAttAdd);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_callback = null;
		m_txtTitle = null;
		m_txtSubTitle = null;
		m_autoSkillData.Clear();
		m_autoAttData.Clear();
		bool isAuto = false;
		if (options is PageStarBlessOptions pageStarBlessOptions)
		{
			isAuto = pageStarBlessOptions.auto;
			m_callback = pageStarBlessOptions.callback;
			m_txtTitle = pageStarBlessOptions.txtTitle;
			m_txtSubTitle = pageStarBlessOptions.txtSubTitle;
			if (pageStarBlessOptions.runeIdList != null && pageStarBlessOptions.runeIdList.Count > 0)
			{
				BuildDataFromRuneIds(pageStarBlessOptions.heroGuid, pageStarBlessOptions.runeIdList);
			}
			else
			{
				if (pageStarBlessOptions.skillData != null)
				{
					m_autoSkillData.AddRange(pageStarBlessOptions.skillData);
				}
				if (pageStarBlessOptions.attData != null)
				{
					for (int i = 0; i < pageStarBlessOptions.attData.Count; i++)
					{
						CellAttUpgrateParams cellAttUpgrateParams = pageStarBlessOptions.attData.get_Item(i);
						if (cellAttUpgrateParams != null)
						{
							cellAttUpgrateParams.bCompare = false;
							m_autoAttData.Add(cellAttUpgrateParams);
						}
					}
				}
			}
		}
		RefreshPage(isAuto);
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished += OnUIInputActionBindingInitFinished;
		}
	}

	public override void OnClose()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished -= OnUIInputActionBindingInitFinished;
		}
		m_callback?.Invoke();
		m_callback = null;
		base.OnClose();
	}

	private void RefreshPage(bool isAuto)
	{
		m_activeAutoBless.Value = isAuto;
		m_activeSingleBless.Value = !isAuto;
		m_moduleUpgrateBase.Value?.InitModule(new ModuleUpgrateBaseParams(m_txtTitle ?? string.Empty, m_txtSubTitle ?? string.Empty, TDWordsTable.Get("upgrade_feedback_star_bless_attribute_up"), () =>
		{
			UIManager.Close(name);
		}));
		if (isAuto)
		{
			m_autoSkillList.Count = m_autoSkillData.Count;
			m_autoAttList.Count = m_autoAttData.Count;
			m_singleSkillList.Count = 0;
			m_singleAttList.Count = 0;
		}
		else
		{
			m_singleSkillList.Count = m_autoSkillData.Count;
			m_singleAttList.Count = m_autoAttData.Count;
			m_autoSkillList.Count = 0;
			m_autoAttList.Count = 0;
		}
	}

	private void BuildDataFromRuneIds(ulong heroGuid, List<int> runeIdList)
	{
		BuildSkillDataFromRunes(heroGuid, runeIdList, m_autoSkillData);
		BuildAttDataFromRunes(runeIdList, m_autoAttData);
	}

	private static void BuildSkillDataFromRunes(ulong heroGuid, List<int> runeIdList, List<CellStarSkillParams> result)
	{
		if (heroGuid == 0L || runeIdList == null || runeIdList.Count == 0)
		{
			return;
		}
		HeroPreviewData previewHeroData = AzurWorld.heroMgr.GetPreviewHeroData(heroGuid);
		if (previewHeroData == null)
		{
			return;
		}
		List<HeroSkillMap> heroSystemSkillList = AzurWorld.heroMgr.GetHeroSystemSkillList(previewHeroData);
		if (heroSystemSkillList == null || heroSystemSkillList.Count == 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < runeIdList.Count; i++)
		{
			TDTalentRune data = TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetData(runeIdList.get_Item(i), showErrorTips: false);
			if (data.rowOffset == 0 || data.runeSkill == null)
			{
				continue;
			}
			for (int j = 0; j < data.runeSkill.Count; j++)
			{
				List<int> list = data.runeSkill.get_Item(j);
				if (list != null && list.Count >= 2)
				{
					int key = list.get_Item(0) + 1;
					int num = list.get_Item(1);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.set_Item(key, 0);
					}
					dictionary.get_Item(key) += num;
				}
			}
		}
		List<int> list2 = new List<int>(dictionary.Keys);
		list2.Sort();
		for (int k = 0; k < list2.Count; k++)
		{
			int num2 = list2.get_Item(k);
			if (num2 > 0 && num2 <= heroSystemSkillList.Count)
			{
				HeroSkillMap heroSkillMap = heroSystemSkillList.get_Item(num2 - 1);
				int num3 = dictionary.get_Item(num2);
				result.Add(new CellStarSkillParams
				{
					skillId = heroSkillMap.skillId,
					addLevel = num3,
					heroGuid = heroGuid,
					slot = num2,
					currentLevel = Mathf.Max(1, heroSkillMap.skillLevel - num3)
				});
			}
		}
	}

	private static void BuildAttDataFromRunes(List<int> runeIdList, List<CellAttUpgrateParams> result)
	{
		if (runeIdList == null || runeIdList.Count == 0)
		{
			return;
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		for (int i = 0; i < runeIdList.Count; i++)
		{
			TDTalentRune data = TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetData(runeIdList.get_Item(i), showErrorTips: false);
			if (data.rowOffset == 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, float> item in TDTalentRankTable.ParseTalentRuneAttribute(data))
			{
				if (!dictionary.ContainsKey(item.Key))
				{
					dictionary.set_Item(item.Key, 0f);
				}
				dictionary.get_Item(item.Key) += item.Value;
			}
		}
		foreach (KeyValuePair<int, float> item2 in dictionary)
		{
			result.Add(CreateAttParams(item2.Key, item2.Value));
		}
		SortAttData(result);
	}

	private static CellAttUpgrateParams CreateAttParams(int attId, float attValue)
	{
		return new CellAttUpgrateParams
		{
			attId = attId,
			name = GetAttName(attId),
			bCompare = false,
			curAttr = string.Empty,
			nextAttr = TDBattleInfoTable.getShowTxt(attId, attValue)
		};
	}

	private static string GetAttName(int attId)
	{
		return TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(attId).name.value;
	}

	private static void SortAttData(List<CellAttUpgrateParams> datas)
	{
		if (datas != null && datas.Count > 1)
		{
			List<AttrSortData> list = new List<AttrSortData>(datas.Count);
			for (int i = 0; i < datas.Count; i++)
			{
				list.Add(new AttrSortData
				{
					id = datas.get_Item(i).attId
				});
			}
			AzurWorld.heroMgr.SortAttrById(list);
			Dictionary<int, int> orderMap = new Dictionary<int, int>(list.Count);
			for (int j = 0; j < list.Count; j++)
			{
				orderMap.set_Item(list.get_Item(j).id, j);
			}
			datas.Sort((CellAttUpgrateParams a, CellAttUpgrateParams b) => orderMap.get_Item(a.attId).CompareTo(orderMap.get_Item(b.attId)));
		}
	}

	private void OnAutoSkillAdd(GameObject go, int index, bool isAnim, CellStarSkillUpgrate cellStar)
	{
		RefreshSkillCell(index, cellStar);
	}

	private void OnAutoAttAdd(GameObject go, int index, bool isAnim, CellAttUpgrate cell)
	{
		RefreshAttCell(index, cell);
	}

	private void OnSingleSkillAdd(GameObject go, int index, bool isAnim, CellStarSkillUpgrate cellStar)
	{
		RefreshSkillCell(index, cellStar);
	}

	private void OnSingleAttAdd(GameObject go, int index, bool isAnim, CellAttUpgrate cell)
	{
		RefreshAttCell(index, cell);
	}

	private void RefreshSkillCell(int index, CellStarSkillUpgrate cellStar)
	{
		if (cellStar != null && index >= 0 && index < m_autoSkillData.Count)
		{
			cellStar.Refresh(m_autoSkillData.get_Item(index));
		}
	}

	private void RefreshAttCell(int index, CellAttUpgrate cell)
	{
		if (cell != null && index >= 0 && index < m_autoAttData.Count)
		{
			cell.Refresh(m_autoAttData.get_Item(index), index);
		}
	}

	private void OnUIInputActionBindingInitFinished()
	{
		bool flag = false;
		if (options is PageStarBlessOptions pageStarBlessOptions)
		{
			flag = pageStarBlessOptions.auto;
		}
		string areaName = (flag ? "Auto" : "NoAuto");
		UIPageAreaStateMachine.instance.PushArea(name, areaName);
	}
}
