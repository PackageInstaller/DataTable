using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameDestionAction : FlopGameAction
{
	protected override void OnStart()
	{
		TearlessGateDestinationEventResultInfo tearlessGateDestinationEventResultInfo = GetClassParam<TearlessGateResultInfo>("TearlessGateResultInfo") as TearlessGateDestinationEventResultInfo;
		FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
		if (flopGameUITask != null)
		{
			flopGameUITask.ShowDoorOpen(End);
			if (tearlessGateDestinationEventResultInfo != null && tearlessGateDestinationEventResultInfo.NextLevelInfo == null)
			{
				flopGameUITask.StartEndGameTask();
			}
		}
	}
}
