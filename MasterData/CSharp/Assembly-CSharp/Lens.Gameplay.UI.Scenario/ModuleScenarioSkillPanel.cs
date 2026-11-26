using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleScenarioSkillPanel : ModuleScenarioSkillPanelBase
{
	protected const string LIST_ATTRIBUTE = "list_attribute";

	protected const string COLOR_LAB_TXT = "color_labTxt";

	protected const string COLOR_LINE_L = "color_line_l";

	protected const string COLOR_LINE_R = "color_line_r";

	protected const string TXT_LAB = "txt_lab";

	protected LListBinderModuleWrap<CellSkillAttributeNeed> m_listAttribute;

	protected UIBindingBinderWrap<CellScenarioSkillNode> m_cellSkillNode;

	protected LTextMeshProUGUIBinderWrapColor m_colorLabTxt;

	protected LImageBinderWrapColor m_colorLineL;

	protected LImageBinderWrapColor m_colorLineR;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLab;

	protected override CellScenarioSkillNodeBase CellSkill => m_cellSkillNode.Value;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listAttribute = new LListBinderModuleWrap<CellSkillAttributeNeed>("list_attribute", bind, this);
		m_cellSkillNode = new UIBindingBinderWrap<CellScenarioSkillNode>("cell_skillNode", bind, this);
		m_colorLabTxt = new LTextMeshProUGUIBinderWrapColor("color_labTxt", bind);
		m_colorLineL = new LImageBinderWrapColor("color_line_l", bind);
		m_colorLineR = new LImageBinderWrapColor("color_line_r", bind);
		m_txtLab = new LTextMeshProUGUIBinderWrap<string>("txt_lab", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAttribute.Dispose();
		m_cellSkillNode.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_listAttribute.SetOnAddAction(OnAddConditionHandle);
	}

	public override void SetSkill(CellScenarioSkillNodeBase cellSkill, int activityId, int saveId)
	{
		base.SetSkill(cellSkill, activityId, saveId);
		m_listAttribute.Count = conditions.Count;
	}

	private void OnAddConditionHandle(GameObject go, int index, bool _, CellSkillAttributeNeed cell)
	{
		cell.SetCondition(conditions.get_Item(index), _activityId, _saveId);
	}
}
