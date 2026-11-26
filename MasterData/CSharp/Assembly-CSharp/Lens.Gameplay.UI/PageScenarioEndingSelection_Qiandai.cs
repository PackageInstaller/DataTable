using Azur.Gameplay;
using Lens.Gameplay.UI.EndingSelection;

namespace Lens.Gameplay.UI;

[CSPage("pageScenarioEndingSelection_Qiandai")]
public class PageScenarioEndingSelection_Qiandai : PageScenarioEndingSelection
{
	protected override void InitializeEndingListByType()
	{
		InitializeEndingList<ModuleEndingCardList_Qiandai>();
	}

	protected override string GetSelectionChangeAnim()
	{
		return "anim_ScenarioEndingSelection_change_cul104001";
	}
}
