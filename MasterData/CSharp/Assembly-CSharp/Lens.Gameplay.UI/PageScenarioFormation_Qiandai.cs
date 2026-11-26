using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioFormation_Qiandai")]
public class PageScenarioFormation_Qiandai : PageScenarioFormation
{
	protected const string LIST_SKILLS_104001 = "list_skills_104001";

	protected LGridViewBinderModuleWrap<CellScenarioSkillNode_Qiandai> m_listSkills104001;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listSkills104001 = new LGridViewBinderModuleWrap<CellScenarioSkillNode_Qiandai>("list_skills_104001", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSkills104001.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_listSkills104001.SetOnAddAction(OnSkillAddAction);
	}

	private void OnSkillAddAction(GameObject obj, int index, bool flag, CellScenarioSkillNode_Qiandai cell)
	{
		if (index < m_skills.Count && index >= 0)
		{
			TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(m_skills.get_Item(index));
			if (data != null)
			{
				cell.Style = "style_" + (data.style + 1);
			}
			cell.SetSkill(m_skills.get_Item(index));
			cell.SetToggleInteractable(isInteractable: false);
			cell.RefreshSkillVisual(obtained: true, unlocked: true);
		}
	}

	protected override void RefreshSkillView()
	{
		m_listSkills104001.Count = m_skills.Count;
	}

	protected override void OnClickSkill()
	{
		if (AzurWorld.scenarioManager.EndlessTrial.IsInTrial)
		{
			PageScenarioSkillTreeOptions pageScenarioSkillTreeOptions = ClassManager.Get<PageScenarioSkillTreeOptions>();
			pageScenarioSkillTreeOptions.SaveId = AzurWorld.scenarioManager.EndlessTrial.SaveId;
			pageScenarioSkillTreeOptions.ActivityId = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
			UIManager.Open<PageScenarioSkillTree_Qiandai>(pageScenarioSkillTreeOptions);
		}
		else
		{
			UIManager.Open<PageScenarioSkillTree_Qiandai>();
		}
	}
}
