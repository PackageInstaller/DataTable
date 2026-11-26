using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.Scenario;

public class PageScenarioSkillTreeOptions : UIOptions
{
	public int SaveId;

	public int ActivityId;

	public override void OnReset()
	{
		base.OnReset();
		SaveId = 0;
		ActivityId = 0;
	}
}
