using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_TickTrigger)]
public class GuideTriggerTickTrigger : GuideTrigger
{
	protected override void OnTriggerFailed()
	{
		base.OnTriggerFailed();
		TryTriggerWaitOneTick();
	}

	protected override void OnSetTrigger()
	{
		base.OnSetTrigger();
		TryTriggerWaitOneTick();
	}

	protected override bool CheckTrigger()
	{
		return true;
	}
}
