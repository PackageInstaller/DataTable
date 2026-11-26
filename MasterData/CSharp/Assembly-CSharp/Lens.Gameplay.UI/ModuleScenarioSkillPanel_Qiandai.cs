using Lens.Gameplay.UI.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleScenarioSkillPanel_Qiandai : ModuleScenarioSkillPanelBase
{
	protected const string LIST_ATTRIBUTE = "list_attribute";

	protected const string TXT_LAB = "txt_lab";

	protected const string COND_LIST = "cond_list";

	protected LListBinderModuleWrap<CellScenarioSkillCondItem> m_listAttribute;

	protected UIBindingBinderWrap<CellScenarioSkillNode_Qiandai> m_cellSkillNode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLab;

	protected LListBinderModuleWrap<CellScenarioSkillCondItem> m_condList;

	protected const string RECT_CELL_SKILL = "rect_cell_skill";

	protected RectTransform m_rectCellSkill;

	protected override CellScenarioSkillNodeBase CellSkill => m_cellSkillNode.Value;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectCellSkill = bind.GetComponent<RectTransform>("rect_cell_skill");
		m_listAttribute = new LListBinderModuleWrap<CellScenarioSkillCondItem>("list_attribute", bind, this);
		m_cellSkillNode = new UIBindingBinderWrap<CellScenarioSkillNode_Qiandai>("cell_skillNode", bind, this);
		m_txtLab = new LTextMeshProUGUIBinderWrap<string>("txt_lab", bind);
		m_condList = new LListBinderModuleWrap<CellScenarioSkillCondItem>("cond_list", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAttribute.Dispose();
		m_cellSkillNode.Dispose();
		m_condList.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_condList.SetOnAddAction(OnAddCondition);
	}

	public override void SetSkill(CellScenarioSkillNodeBase cellSkill, int activityId, int saveId)
	{
		base.SetSkill(cellSkill, activityId, saveId);
		m_condList.Count = conditions.Count;
	}

	private void OnAddCondition(GameObject go, int index, bool flag, CellScenarioSkillCondItem cell)
	{
		if (index >= 0 && index < conditions.Count)
		{
			SkillMapCondition skillMapCondition = conditions.get_Item(index);
			if (skillMapCondition.condType == SkillMapCondition.SkillMapCondType.Attr)
			{
				cell.SetAttrCondition(conditions.get_Item(index), _activityId, _saveId);
			}
			else
			{
				cell.SetUnlockCondition(skillMapCondition.condDesc, skillMapCondition.isUnlock);
			}
		}
	}
}
