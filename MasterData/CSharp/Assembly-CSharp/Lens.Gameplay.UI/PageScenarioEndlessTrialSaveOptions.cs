using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageScenarioEndlessTrialSaveOptions : UIOptions
{
	public bool ForSave;

	public int SelectedSaveId;

	public override void OnReset()
	{
		base.OnReset();
		ForSave = false;
		SelectedSaveId = 0;
	}
}
