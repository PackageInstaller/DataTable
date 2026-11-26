using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageUiStarGiftPop")]
public class PageUiStarGiftPop : Page
{
	protected const string GO_CELL_SKILL_SUCCESS = "go_cellSkillSuccess";

	protected const string GO_CELL_ATTRIBUTES_SUCCESS = "go_cellAttributesSuccess";

	protected const string GO_CELL_CHIP_SOURCE_SUCCESS = "go_cellChipSourceSuccess";

	protected const string GO_CELLL_REISHI_SUCCESS = "go_celllReishiSuccess";

	protected const string LIST_SKILL = "list_skill";

	protected const string TXT_NUM_POP_TITLE = "txt_numPopTitle";

	protected const string LIST_PET_SKILL = "list_petSkill";

	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_POP_TITLE = "txt_popTitle";

	protected const string GO_TXT_TOP = "go_txtTop";

	protected const string GO_NUM_TOP = "go_numTop";

	protected const string LAST_STAR_LIST = "lastStarList";

	protected const string CUR_STAR_LIST = "curStarList";

	protected const string LAST_SKILL_LIST = "lastSkillList";

	protected const string CUR_SKILL_LIST = "curSkillList";

	protected GameObjectBinderWrapBool m_goCellSkillSuccess;

	protected GameObjectBinderWrapBool m_goCellAttributesSuccess;

	protected GameObjectBinderWrapBool m_goCellChipSourceSuccess;

	protected GameObjectBinderWrapBool m_goCelllReishiSuccess;

	protected LListBinderModuleWrap<CellRuneUp> m_listSkill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumPopTitle;

	protected LListBinderModuleWrap<CellRuneUp> m_listPetSkill;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPopTitle;

	protected GameObjectBinderWrapBool m_goTxtTop;

	protected GameObjectBinderWrapBool m_goNumTop;

	protected LListBinderModuleWrap<cellStarContainer> m_lastStarList;

	protected LListBinderModuleWrap<cellStarContainer> m_curStarList;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_lastSkillList;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_curSkillList;

	protected const string TABLE_PROPERTY = "table_property";

	protected LTableView m_tableProperty;

	private readonly List<CellAttUpgrateParams> m_attData = new List<CellAttUpgrateParams>();

	private readonly List<CellStarSkillParams> m_autoSkillData = new List<CellStarSkillParams>();

	private readonly List<CellPetSkillUpParams> m_skillData = new List<CellPetSkillUpParams>();

	private readonly List<CellSoulEssenceSkillItemParams> m_lastSoulEssenceSkillData = new List<CellSoulEssenceSkillItemParams>();

	private readonly List<CellSoulEssenceSkillItemParams> m_curSoulEssenceSkillData = new List<CellSoulEssenceSkillItemParams>();

	private TableComponent<CellAttUpgrate> m_attTable;

	private Action m_callback;

	private bool m_scrollLeft = true;

	private bool m_scrollShortcutsRegistered;

	private readonly Dictionary<CellSoulEssenceSkillItem, (bool left, LButton button)> m_scrollCells = new Dictionary<CellSoulEssenceSkillItem, (bool, LButton)>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableProperty = bind.GetComponent<LTableView>("table_property");
		m_goCellSkillSuccess = new GameObjectBinderWrapBool("go_cellSkillSuccess", bind);
		m_goCellAttributesSuccess = new GameObjectBinderWrapBool("go_cellAttributesSuccess", bind);
		m_goCellChipSourceSuccess = new GameObjectBinderWrapBool("go_cellChipSourceSuccess", bind);
		m_goCelllReishiSuccess = new GameObjectBinderWrapBool("go_celllReishiSuccess", bind);
		m_listSkill = new LListBinderModuleWrap<CellRuneUp>("list_skill", bind, this);
		m_txtNumPopTitle = new LTextMeshProUGUIBinderWrap<string>("txt_numPopTitle", bind);
		m_listPetSkill = new LListBinderModuleWrap<CellRuneUp>("list_petSkill", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtPopTitle = new LTextMeshProUGUIBinderWrap<string>("txt_popTitle", bind);
		m_goTxtTop = new GameObjectBinderWrapBool("go_txtTop", bind);
		m_goNumTop = new GameObjectBinderWrapBool("go_numTop", bind);
		m_lastStarList = new LListBinderModuleWrap<cellStarContainer>("lastStarList", bind, this);
		m_curStarList = new LListBinderModuleWrap<cellStarContainer>("curStarList", bind, this);
		m_lastSkillList = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("lastSkillList", bind, this);
		m_curSkillList = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("curSkillList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSkill.Dispose();
		m_listPetSkill.Dispose();
		m_lastStarList.Dispose();
		m_curStarList.Dispose();
		m_lastSkillList.Dispose();
		m_curSkillList.Dispose();
	}

	public override void Created()
	{
		m_attTable = AddComponent<TableComponent<CellAttUpgrate>>();
		m_listSkill.SetOnAddAction(OnRefreshSkills);
		m_lastStarList.SetOnAddAction(OnLastSoulEssenceStarAdd);
		m_curStarList.SetOnAddAction(OnCurSoulEssenceStarAdd);
		m_lastSkillList.SetOnAddAction(OnLastSoulEssenceSkillAdd);
		m_curSkillList.SetOnAddAction(OnCurSoulEssenceSkillAdd);
		m_lastSkillList.SetOnDeleteAction(OnRemoveSoulEssenceScrollCell);
		m_curSkillList.SetOnDeleteAction(OnRemoveSoulEssenceScrollCell);
		LTableView tableProperty = m_tableProperty;
		tableProperty.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableProperty.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCell));
		m_btnClose.Add = ClosePage;
		InitFromOptions();
	}

	public override void OnClose()
	{
		UnregisterScrollShortcuts();
		m_scrollCells.Clear();
		base.OnClose();
		m_callback?.Invoke();
		m_callback = null;
		m_listSkill.SetOnDeleteAction(OnRefreshSkills);
		m_lastStarList.SetOnAddAction(null);
		m_curStarList.SetOnAddAction(null);
		m_lastSkillList.SetOnAddAction(null);
		m_curSkillList.SetOnAddAction(null);
		m_lastSkillList.SetOnDeleteAction(null);
		m_curSkillList.SetOnDeleteAction(null);
		m_lastSoulEssenceSkillData.Clear();
		m_curSoulEssenceSkillData.Clear();
		LTableView tableProperty = m_tableProperty;
		tableProperty.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableProperty.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCell));
		m_btnClose.Remove = ClosePage;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (inputActionBinding != null)
		{
			inputActionBinding.enableRStickScroll = !(options is PageSoulEssenceStarUpSuccessPopOptions);
		}
		if (!(options is PageSoulEssenceStarUpSuccessPopOptions))
		{
			return;
		}
		if (!m_scrollShortcutsRegistered)
		{
			m_scrollShortcutsRegistered = true;
			InputManager.AddAxisListener(InputManager.EInputAxisType.EGamepadUI_Navigate, OnScrollNavigate);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnScrollControlSchemeChange);
			if (inputActionBinding != null)
			{
				inputActionBinding.OnInitFinished += RefreshScrollSide;
			}
		}
		RefreshScrollSide();
	}

	public override void OnHide()
	{
		UnregisterScrollShortcuts();
		base.OnHide();
	}

	private void UnregisterScrollShortcuts()
	{
		if (m_scrollShortcutsRegistered)
		{
			m_scrollShortcutsRegistered = false;
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EGamepadUI_Navigate, OnScrollNavigate);
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnScrollControlSchemeChange);
			if (inputActionBinding != null)
			{
				inputActionBinding.OnInitFinished -= RefreshScrollSide;
			}
			RefreshScrollSide();
		}
	}

	private void OnScrollNavigate(Vector2 axis)
	{
		if (m_scrollShortcutsRegistered && InputManager.IsEnableGamePad && UIPageAreaStateMachine.instance.IsCurrentArea(name, "Default") && !(Mathf.Abs(axis.x) < 0.5f) && !(Mathf.Abs(axis.x) < Mathf.Abs(axis.y)))
		{
			bool flag = axis.x < 0f;
			if (m_scrollLeft != flag)
			{
				m_scrollLeft = flag;
				RefreshScrollSide();
			}
		}
	}

	private void OnScrollControlSchemeChange(BaseEventArgs args)
	{
		RefreshScrollSide();
	}

	private void RefreshScrollSide()
	{
		bool flag = m_scrollShortcutsRegistered && InputManager.IsEnableGamePad;
		bool flag2 = UIPageAreaStateMachine.instance.IsCurrentArea(name, "Default");
		LButton lButton = null;
		foreach (KeyValuePair<CellSoulEssenceSkillItem, (bool, LButton)> scrollCell in m_scrollCells)
		{
			(bool, LButton) value = scrollCell.Value;
			if (scrollCell.Key.inputActionBinding != null)
			{
				scrollCell.Key.inputActionBinding.enableRStickScroll = flag && value.Item1 == m_scrollLeft;
			}
			if ((bool)value.Item2)
			{
				if (!flag)
				{
					value.Item2.Deselect();
				}
				value.Item2.gameObject.SetActive(flag);
				if ((flag & flag2) && value.Item1 == m_scrollLeft && value.Item2.isActiveAndEnabled && lButton == null)
				{
					lButton = value.Item2;
				}
			}
		}
		if ((bool)lButton && EventSystem.current != null && EventSystem.current.currentSelectedGameObject != lButton.gameObject)
		{
			lButton.Select();
		}
	}

	private void RegisterScrollCell(CellSoulEssenceSkillItem cell, bool left)
	{
		if (cell == null)
		{
			return;
		}
		if (!m_scrollCells.ContainsKey(cell))
		{
			UIInputActionBinding uIInputActionBinding = cell.inputActionBinding;
			if (uIInputActionBinding != null)
			{
				uIInputActionBinding.enableRStickScroll = false;
				uIInputActionBinding.OnModuleDestroyed();
				uIInputActionBinding.m_ModuleName = $"cellSoulEssenceSkill_{cell.gameObject.GetInstanceID()}";
				uIInputActionBinding.ApplyPageBinding(name);
				uIInputActionBinding.OnModuleCreated();
			}
			LButton gamepadScrollButton = cell.GetGamepadScrollButton();
			if ((bool)gamepadScrollButton)
			{
				gamepadScrollButton.SetAutoSubmitAfterNavigate(isEnabled: false);
			}
			m_scrollCells.Add(cell, (left, gamepadScrollButton));
		}
		RefreshScrollSide();
	}

	private void OnRemoveSoulEssenceScrollCell(GameObject go, int index, bool isReload, CellSoulEssenceSkillItem cell)
	{
		if (cell != null && m_scrollCells.TryGetValue(cell, out (bool, LButton) value))
		{
			if (cell.inputActionBinding != null)
			{
				cell.inputActionBinding.enableRStickScroll = false;
			}
			if ((bool)value.Item2)
			{
				value.Item2.Deselect();
				value.Item2.gameObject.SetActive(value: false);
			}
			m_scrollCells.Remove(cell);
		}
	}

	private void InitFromOptions()
	{
		AudioManager.Play("Play_SFX_System_UI_CHAR_LevelUp_Success");
		UIOptions uIOptions = options;
		if (!(uIOptions is PageStarBlessPopOptions opts))
		{
			if (!(uIOptions is PageSoulEssenceStarUpSuccessPopOptions opts2))
			{
				if (!(uIOptions is PageAttUpgradePopOptions opts3))
				{
					if (uIOptions is LuaUIOptions opts4)
					{
						InitFromLua(opts4);
					}
				}
				else
				{
					InitFromAttUpgrade(opts3);
				}
			}
			else
			{
				InitFromSoulEssenceStarUp(opts2);
			}
		}
		else
		{
			InitFromStarBless(opts);
		}
	}

	private void IsShowNumTop(bool isShow, string title)
	{
		m_goNumTop.Value = isShow;
		m_goTxtTop.Value = !isShow;
		if (isShow)
		{
			m_txtNumPopTitle.Value = title;
		}
		else
		{
			m_txtPopTitle.Value = title;
		}
	}

	private void InitFromStarBless(PageStarBlessPopOptions opts)
	{
		m_goCellAttributesSuccess.Value = true;
		m_callback = opts.callback;
		IsShowNumTop(isShow: false, opts.txtSubTitle);
		if (opts.runeIdList != null && opts.runeIdList.Count > 0)
		{
			BuildDataFromRuneIds(opts.heroGuid, opts.runeIdList);
		}
		else
		{
			if (opts.skillData != null)
			{
				m_autoSkillData.AddRange(opts.skillData);
			}
			if (opts.attData != null)
			{
				foreach (CellAttUpgrateParams attDatum in opts.attData)
				{
					if (attDatum != null)
					{
						attDatum.bCompare = false;
						m_attData.Add(attDatum);
					}
				}
			}
		}
		m_goCellSkillSuccess.Value = m_autoSkillData.Count > 0;
		m_listSkill.Count = m_autoSkillData.Count;
		m_tableProperty.totalCount = m_attData.Count;
		m_tableProperty.ReloadData();
	}

	private void InitFromAttUpgrade(PageAttUpgradePopOptions opts)
	{
		m_goCellAttributesSuccess.Value = true;
		m_callback = opts.callback;
		RefreshHeroPage(opts.oldAttDic, opts.newAttDic, opts.txtTitle, opts.txtSubTitle, opts.isNumTop, opts.displayAttIds);
	}

	private void InitFromLua(LuaUIOptions opts)
	{
		if (opts.Get<int>("type") == 2)
		{
			m_goCellAttributesSuccess.Value = true;
			m_callback = opts.Get<Action>("callback");
			RefreshHeroPage(ParseAttDic(opts.table?.Get<LuaTable>("oldAttDic")), ParseAttDic(opts.table?.Get<LuaTable>("newAttDic")), opts.Get<string>("txtTitle"), opts.Get<string>("txtSubTitle"), opts.Get<bool>("isNumTop"));
		}
	}

	private void InitFromSoulEssenceStarUp(PageSoulEssenceStarUpSuccessPopOptions opts)
	{
		m_scrollLeft = true;
		if (inputActionBinding != null)
		{
			inputActionBinding.enableRStickScroll = false;
		}
		m_goCelllReishiSuccess.Value = true;
		m_callback = opts.callback;
		IsShowNumTop(isShow: false, TDWordsTable.GetData("HeroPanel_pageUiStarGiftPop_1006").words.value);
		m_lastSoulEssenceSkillData.Clear();
		m_curSoulEssenceSkillData.Clear();
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(opts.soulEssenceConfigId);
		if (data == null || opts.lastStarLv <= 0 || opts.curStarLv <= 0)
		{
			m_lastStarList.Count = 0;
			m_curStarList.Count = 0;
			m_lastSkillList.Count = 0;
			m_curSkillList.Count = 0;
			return;
		}
		int grade = opts.lastStarLv - 1;
		int grade2 = opts.curStarLv - 1;
		int intVal = TDGameTable.GetData("SOULESSENCE_MAX_GRADE").intVal;
		m_lastStarList.Count = intVal - 1;
		m_curStarList.Count = intVal - 1;
		AccessoryManager.SkillEntry exclusiveSkill = AzurWorld.SoulEssenceMgr.getExclusiveSkill(opts.soulEssenceConfigId, grade);
		if (exclusiveSkill != null)
		{
			m_lastSoulEssenceSkillData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (exclusiveSkill.skillName ?? string.Empty),
				skillLv = exclusiveSkill.skillLv,
				id = exclusiveSkill.id,
				skillEntryId = exclusiveSkill.skillEntryId,
				locked = false,
				bExclusive = true,
				Profession = data.validProfession,
				skillDesc = exclusiveSkill.skillDesc,
				bNeedCompare = false
			});
		}
		AccessoryManager.SkillEntry exclusiveSkill2 = AzurWorld.SoulEssenceMgr.getExclusiveSkill(opts.soulEssenceConfigId, grade2);
		if (exclusiveSkill2 != null)
		{
			m_curSoulEssenceSkillData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (exclusiveSkill2.skillName ?? string.Empty),
				skillLv = exclusiveSkill2.skillLv,
				id = exclusiveSkill2.id,
				skillEntryId = exclusiveSkill2.skillEntryId,
				locked = false,
				bExclusive = true,
				Profession = data.validProfession,
				skillDesc = exclusiveSkill2.skillDesc,
				bNeedCompare = false
			});
		}
		List<AccessoryManager.SkillEntry> skillEntry = AzurWorld.SoulEssenceMgr.getSkillEntry(opts.soulEssenceConfigId, grade);
		if (skillEntry != null)
		{
			for (int i = 0; i < skillEntry.Count; i++)
			{
				AccessoryManager.SkillEntry skill = skillEntry.get_Item(i);
				m_lastSoulEssenceSkillData.Add(CreateSoulEssenceNormalSkillParams(skill));
			}
		}
		List<AccessoryManager.SkillEntry> skillEntry2 = AzurWorld.SoulEssenceMgr.getSkillEntry(opts.soulEssenceConfigId, grade2);
		if (skillEntry2 != null)
		{
			for (int j = 0; j < skillEntry2.Count; j++)
			{
				AccessoryManager.SkillEntry skill2 = skillEntry2.get_Item(j);
				m_curSoulEssenceSkillData.Add(CreateSoulEssenceNormalSkillParams(skill2));
			}
		}
		m_lastSkillList.Count = m_lastSoulEssenceSkillData.Count;
		m_curSkillList.Count = m_curSoulEssenceSkillData.Count;
	}

	private static CellSoulEssenceSkillItemParams CreateSoulEssenceNormalSkillParams(AccessoryManager.SkillEntry skill)
	{
		return new CellSoulEssenceSkillItemParams
		{
			name = (skill.skillName ?? string.Empty),
			skillLv = skill.skillLv,
			id = skill.id,
			skillEntryId = skill.skillEntryId,
			locked = skill.bLock,
			bExclusive = false,
			bNeedCompare = false
		};
	}

	private void OnLastSoulEssenceStarAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		PageSoulEssenceStarUpSuccessPopOptions pageSoulEssenceStarUpSuccessPopOptions = options as PageSoulEssenceStarUpSuccessPopOptions;
		cell?.Refresh(2, pageSoulEssenceStarUpSuccessPopOptions != null && index < pageSoulEssenceStarUpSuccessPopOptions.lastStarLv - 1);
	}

	private void OnCurSoulEssenceStarAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		PageSoulEssenceStarUpSuccessPopOptions pageSoulEssenceStarUpSuccessPopOptions = options as PageSoulEssenceStarUpSuccessPopOptions;
		cell?.Refresh(2, pageSoulEssenceStarUpSuccessPopOptions != null && index < pageSoulEssenceStarUpSuccessPopOptions.curStarLv - 1);
	}

	private void OnLastSoulEssenceSkillAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		RegisterScrollCell(cell, left: true);
		if (cell != null && index >= 0 && index < m_lastSoulEssenceSkillData.Count)
		{
			cell.Refresh(m_lastSoulEssenceSkillData.get_Item(index));
		}
	}

	private void OnCurSoulEssenceSkillAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		RegisterScrollCell(cell, left: false);
		if (cell != null && index >= 0 && index < m_curSoulEssenceSkillData.Count)
		{
			cell.Refresh(m_curSoulEssenceSkillData.get_Item(index));
		}
	}

	private void BuildDataFromRuneIds(ulong heroGuid, List<int> runeIdList)
	{
		BuildSkillDataFromRunes(heroGuid, runeIdList, m_autoSkillData);
		BuildAttDataFromRunes(runeIdList, m_attData);
	}

	private void BuildAttDataFromRunes(List<int> runeIdList, List<CellAttUpgrateParams> result)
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
				dictionary.TryGetValue(item.Key, out var value);
				dictionary.set_Item(item.Key, value + item.Value);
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
			name = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(attId).name.value,
			bCompare = false,
			curAttr = string.Empty,
			nextAttr = TDBattleInfoTable.getShowTxt(attId, attValue)
		};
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
					dictionary.TryGetValue(key, out var value);
					dictionary.set_Item(key, value + list.get_Item(1));
				}
			}
		}
		List<int> list2 = new List<int>(dictionary.Keys);
		list2.Sort();
		for (int k = 0; k < list2.Count; k++)
		{
			int num = list2.get_Item(k);
			if (num > 0 && num <= heroSystemSkillList.Count)
			{
				HeroSkillMap heroSkillMap = heroSystemSkillList.get_Item(num - 1);
				int num2 = dictionary.get_Item(num);
				result.Add(new CellStarSkillParams
				{
					skillId = heroSkillMap.skillId,
					addLevel = num2,
					heroGuid = heroGuid,
					slot = num,
					currentLevel = Mathf.Max(1, heroSkillMap.skillLevel - num2)
				});
			}
		}
	}

	private (string path, string currentLevel, string nextLevel) GetTalentRuneSkillData(int index)
	{
		CellStarSkillParams cellStarSkillParams = m_autoSkillData.get_Item(index);
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(cellStarSkillParams.skillId);
		string item = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
		int num = ((cellStarSkillParams.currentLevel > 0) ? cellStarSkillParams.currentLevel : GetCurrentSkillLevel(cellStarSkillParams.heroGuid, cellStarSkillParams.skillId));
		int maxLevel = TDSkillLevelTable.GetMaxLevel(cellStarSkillParams.skillId);
		int num2 = ((maxLevel > 0) ? Mathf.Min(num + cellStarSkillParams.addLevel, maxLevel) : (num + cellStarSkillParams.addLevel));
		return (path: item, currentLevel: $"lv.{num}", nextLevel: num2.ToString());
	}

	private static int GetCurrentSkillLevel(ulong heroGuid, int skillId)
	{
		if (heroGuid == 0L || skillId == 0)
		{
			return 1;
		}
		HeroPreviewData previewHeroData = AzurWorld.heroMgr.GetPreviewHeroData(heroGuid);
		if (previewHeroData == null)
		{
			return 1;
		}
		List<HeroSkillMap> heroSystemSkillList = AzurWorld.heroMgr.GetHeroSystemSkillList(previewHeroData);
		for (int i = 0; i < heroSystemSkillList.Count; i++)
		{
			if (heroSystemSkillList.get_Item(i).skillId == skillId)
			{
				return heroSystemSkillList.get_Item(i).skillLevel;
			}
		}
		return 1;
	}

	private void OnRefreshSkills(GameObject obj, int index, bool isAnim, CellRuneUp cell)
	{
		(string path, string currentLevel, string nextLevel) talentRuneSkillData = GetTalentRuneSkillData(index);
		string item = talentRuneSkillData.path;
		string item2 = talentRuneSkillData.currentLevel;
		string item3 = talentRuneSkillData.nextLevel;
		string bgPath = "Assets/Arts/UI/Page/HeroPanel/tex_role_talent_ty_skill01.png";
		cell.OnInit(item, item2, item3, bgPath, Color.white);
	}

	private void OnTableViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		m_attTable.Spawn(cell.gameObject, cell.id).Refresh(m_attData.get_Item(cell.id), cell.id);
	}

	private void RefreshHeroPage(Dictionary<int, float> oldAttDic, Dictionary<int, float> newAttDic, string title, string subTitle, bool isNumTop, List<int> displayAttIds = null)
	{
		if (oldAttDic == null || newAttDic == null)
		{
			m_tableProperty.totalCount = 0;
			return;
		}
		IsShowNumTop(isNumTop, subTitle);
		List<int> list = displayAttIds ?? TDBattleInfoTable.getAttIdListByShowTypeLvUp();
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			oldAttDic.TryGetValue(num, out var value);
			newAttDic.TryGetValue(num, out var value2);
			if (!Mathf.Approximately(value, value2))
			{
				m_attData.Add(new CellAttUpgrateParams
				{
					attId = num,
					name = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(num).name.value,
					bCompare = true,
					curAttr = TDBattleInfoTable.getShowTxt(num, value),
					nextAttr = TDBattleInfoTable.getShowTxt(num, value2)
				});
			}
		}
		SortAttData(m_attData);
		m_tableProperty.totalCount = m_attData.Count;
		m_tableProperty.ReloadData();
	}

	private static Dictionary<int, float> ParseAttDic(LuaTable attTable)
	{
		Dictionary<int, float> result = new Dictionary<int, float>();
		if (attTable == null)
		{
			return result;
		}
		attTable.ForEach((int key, double value) =>
		{
			result.set_Item(key, (float)value);
		});
		return result;
	}

	private static void SortAttData(List<CellAttUpgrateParams> datas)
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

	public void ClosePage()
	{
		UIManager.Close(name);
	}
}
