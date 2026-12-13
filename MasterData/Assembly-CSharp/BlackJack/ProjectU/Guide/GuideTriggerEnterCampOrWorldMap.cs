using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_EnterCampOrWorldMap)]
public class GuideTriggerEnterCampOrWorldMap : GuideTrigger
{
	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnEnterCompleted, TryTrigger);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnEnterMapEnd, TryTrigger);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnEnterCompleted, TryTrigger);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnEnterMapEnd, TryTrigger);
	}

	protected override bool CheckTrigger()
	{
		if (!WorldMapUtil.CurrentStateIsCamp && !WorldMapUtil.CurrentStateIsActivityCamp)
		{
			return WorldMapUtil.IsCurMapWorldMap();
		}
		return true;
	}

	protected override void OnTriggerFailed()
	{
		base.OnTriggerFailed();
		LogCondition();
	}
}
