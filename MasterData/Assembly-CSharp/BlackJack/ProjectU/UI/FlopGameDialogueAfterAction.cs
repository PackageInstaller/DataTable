using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FlopGameDialogueAfterAction : FlopGameAction
{
	protected override void OnStart()
	{
		int structParam = GetStructParam<int>("EventId");
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(structParam);
		if (configDataTearlessGateEventInfo == null)
		{
			End();
		}
		else if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataTearlessGateEventInfo.PostDialogId) != null)
		{
			DialogUITask.StartDialogUITask(configDataTearlessGateEventInfo.PostDialogId, DialogCallType.Normal, DialogueEnd, p4: true);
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
