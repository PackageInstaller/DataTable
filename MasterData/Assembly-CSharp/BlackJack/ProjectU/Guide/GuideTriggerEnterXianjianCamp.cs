using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_EnterXianjianCamp)]
public class GuideTriggerEnterXianjianCamp : GuideTrigger
{
	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnEnterCompleted, TryTrigger);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnEnterCompleted, TryTrigger);
	}

	protected override bool CheckTrigger()
	{
		return WorldMapUtil.CurrentStateIsXianJianCamp;
	}

	protected override void OnTriggerFailed()
	{
		base.OnTriggerFailed();
		LogCondition();
	}
}
