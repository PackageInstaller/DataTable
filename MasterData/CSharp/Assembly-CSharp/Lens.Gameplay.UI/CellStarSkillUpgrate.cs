using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellStarSkillUpgrate : UIModule
{
	private enum SkillDisplayType
	{
		Normal = 0,
		Skill = 1,
		SuperSkill = 2,
		PassiveSkill = 3,
		ProductionSkill = 4,
		ExpandSkill = 5,
		TalentSkill = 6,
		WeaponSkill = 10
	}

	protected const string IMG_SKILL = "img_skill";

	protected const string TXT_SKILL = "txt_skill";

	protected const string TXT_SKILL_TYPE_NAME = "txt_skillTypeName";

	protected const string TXT_CUR_LEVEL = "txt_curLevel";

	protected const string TXT_NEXT_LEVEL = "txt_nextLevel";

	protected const string ATT_LIST = "att_list";

	protected const string ACTIVE_CUR_LV = "active_curLv";

	protected const string ACTIVE_ARROW = "Active_arrow";

	protected LImageBinderWrap<string> m_imgSkill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkillTypeName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLevel;

	protected LTableViewBinderWrapTable m_attList;

	protected GameObjectBinderWrapBool m_activeCurLv;

	protected GameObjectBinderWrapBool m_activeArrow;

	private UnityAction<GameObject, int, bool, CellAttUpgrate> m_att_list_CellAttUpgrate_action;

	private TableComponent<CellAttUpgrate> m_att_listCellAttUpgrateTable;

	protected const string RECT_SKILL_CONTENT = "rectSkillContent";

	protected RectTransform m_rectSkillContent;

	private readonly List<CellAttUpgrateParams> m_attData = new List<CellAttUpgrateParams>();

	private void AddattListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellAttUpgrateItem")
		{
			CellAttUpgrate arg = m_att_listCellAttUpgrateTable.Spawn(go, index);
			m_att_list_CellAttUpgrate_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectSkillContent = bind.GetComponent<RectTransform>("rectSkillContent");
		m_imgSkill = new LImageBinderWrap<string>("img_skill", bind);
		m_txtSkill = new LTextMeshProUGUIBinderWrap<string>("txt_skill", bind);
		m_txtSkillTypeName = new LTextMeshProUGUIBinderWrap<string>("txt_skillTypeName", bind);
		m_txtCurLevel = new LTextMeshProUGUIBinderWrap<string>("txt_curLevel", bind);
		m_txtNextLevel = new LTextMeshProUGUIBinderWrap<string>("txt_nextLevel", bind);
		m_attList = new LTableViewBinderWrapTable("att_list", bind);
		m_activeCurLv = new GameObjectBinderWrapBool("active_curLv", bind);
		m_activeArrow = new GameObjectBinderWrapBool("Active_arrow", bind);
		m_att_listCellAttUpgrateTable = AddComponent<TableComponent<CellAttUpgrate>>();
		m_attList.SetOnAddAction(AddattListAction);
	}

	public override void Created()
	{
		m_att_list_CellAttUpgrate_action = OnAttListAdd;
	}

	public void Refresh(CellStarSkillParams data)
	{
		if (data != null)
		{
			int num = ((data.currentLevel > 0) ? data.currentLevel : GetCurrentSkillLevel(data.heroGuid, data.skillId));
			int maxLevel = TDSkillLevelTable.GetMaxLevel(data.skillId);
			int num2 = ((maxLevel > 0) ? Mathf.Min(num + data.addLevel, maxLevel) : (num + data.addLevel));
			TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(data.skillId);
			m_imgSkill.Value = ((data2.icon != null && data2.icon.Length != 0) ? data2.icon[0] : string.Empty);
			m_txtSkill.Value = data2.name.value;
			m_txtSkillTypeName.Value = GetDisplayTypeName(data2.skillDisplayType);
			m_txtCurLevel.Value = $"Lv.{num}";
			m_txtNextLevel.Value = $"Lv.{num2}";
			m_activeCurLv.Value = true;
			m_activeArrow.Value = data.addLevel > 0;
			RefreshAttList(data.skillId, num, num2);
			ResetSkillContentLayout();
		}
	}

	private void RefreshAttList(int skillId, int currentLevel, int nextLevel)
	{
		m_attData.Clear();
		BuildSkillAttrData(skillId, currentLevel, nextLevel, m_attData);
		m_attList.Count = m_attData.Count;
	}

	private static void BuildSkillAttrData(int skillId, int currentLevel, int nextLevel, List<CellAttUpgrateParams> result)
	{
		TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, currentLevel);
		TDSkillLevel skillLevel2 = TDSkillLevelTable.GetSkillLevel(skillId, nextLevel);
		if (skillLevel.skillId != skillId || skillLevel2.skillId != skillId)
		{
			return;
		}
		List<LangString> name = skillLevel.name;
		List<string> value = skillLevel.value;
		List<string> value2 = skillLevel2.value;
		if (name == null || value == null || value2 == null)
		{
			return;
		}
		int count = name.Count;
		for (int i = 0; i < count; i++)
		{
			string valueAt = GetValueAt(value, i);
			string valueAt2 = GetValueAt(value2, i);
			if (!(valueAt == valueAt2))
			{
				result.Add(new CellAttUpgrateParams
				{
					attId = 0,
					name = GetLangStringAt(name, i),
					bCompare = true,
					curAttr = valueAt,
					nextAttr = valueAt2
				});
			}
		}
	}

	private void OnAttListAdd(GameObject go, int index, bool isAnim, CellAttUpgrate cell)
	{
		if (cell != null && index >= 0 && index < m_attData.Count)
		{
			cell.Refresh(m_attData.get_Item(index), index);
		}
	}

	private void ResetSkillContentLayout()
	{
		NewOrResetTimer("resetSkillContent", (float _) =>
		{
			if (!(m_rectSkillContent == null))
			{
				m_rectSkillContent.pivot = new Vector2(0f, 1f);
				m_rectSkillContent.anchoredPosition = Vector2.zero;
			}
		}, 0.1f);
	}

	private static string GetLangStringAt(List<LangString> list, int index)
	{
		if (list == null || index < 0 || index >= list.Count)
		{
			return string.Empty;
		}
		return list.get_Item(index).value ?? string.Empty;
	}

	private static string GetValueAt(List<string> list, int index)
	{
		if (list == null || index < 0 || index >= list.Count)
		{
			return string.Empty;
		}
		return list.get_Item(index) ?? string.Empty;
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

	private static string GetDisplayTypeName(int displayType)
	{
		return displayType switch
		{
			1 => TDWordsTable.GetValue("talent_page_skill_type_2"), 
			2 => TDWordsTable.GetValue("talent_page_skill_type_3"), 
			5 => TDWordsTable.GetValue("talent_page_skill_type_4"), 
			_ => TDWordsTable.GetValue("talent_page_skill_type_1"), 
		};
	}
}
