using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FlopGameDialogueAction : FlopGameAction
{
	protected override void OnStart()
	{
		TearlessGateEventResultInfo classParam = GetClassParam<TearlessGateEventResultInfo>("TearlessGateResultInfo");
		if (classParam == null)
		{
			End();
			return;
		}
		_ = classParam.EventId;
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(classParam.EventId);
		if (configDataTearlessGateEventInfo == null)
		{
			End();
		}
		else if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataTearlessGateEventInfo.Param1) != null)
		{
			DialogUITask.StartDialogUITask(configDataTearlessGateEventInfo.Param1, DialogCallType.Normal, DialogueEnd, p4: true);
		}
		else
		{
			End();
		}
	}

	private void DialogueEnd(int p1)
	{
		End();
	}
}
