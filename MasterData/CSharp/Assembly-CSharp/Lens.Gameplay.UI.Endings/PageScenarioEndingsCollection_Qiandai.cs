using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Scenario;

namespace Lens.Gameplay.UI.Endings;

[CSPage("pageScenarioEndingsCollection_Qiandai")]
public class PageScenarioEndingsCollection_Qiandai : PageScenarioEndingsCollection
{
	protected override void OnTryShowEndingDetail(int endingIndex)
	{
		UIManager.Open<PageScenarioSettlementEndInfo_Qiandai>(new PageScenarioSettlementEndingOption
		{
			Type = PageScenarioSettlementEndingOption.EndInfoType.EndBook,
			EndBookId = endingIndex
		});
	}
}
