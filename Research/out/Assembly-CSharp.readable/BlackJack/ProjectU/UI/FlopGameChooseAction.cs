using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameChooseAction : FlopGameAction
{
	protected override void OnStart()
	{
		UIUtility.StopUITask(typeof(FlopGameChooseUITask).Name);
		End();
	}
}
