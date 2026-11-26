using Azur.Gameplay;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioEndlessTrialSave_Qiandai")]
public class PageScenarioEndlessTrialSave_Qiandai : PageScenarioEndlessTrialSave
{
	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	protected override string GetImgByLevel(int activityId, int level)
	{
		TDGameEventsCulFinalrecord data = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetData(activityId, level);
		if (data != null && data.resource1 != null && data.resource1.Length != 0)
		{
			return data.resource1[0];
		}
		return "";
	}
}
