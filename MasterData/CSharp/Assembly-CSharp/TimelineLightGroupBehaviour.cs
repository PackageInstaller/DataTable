using System;
using System.Collections.Generic;
using UnityEngine.Playables;

[Serializable]
public class TimelineLightGroupBehaviour : PlayableBehaviour
{
	public List<TimelineLightGroupAction> actions = new List<TimelineLightGroupAction>
	{
		new TimelineLightGroupAction()
	};

	private bool hasTriggered;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		hasTriggered = false;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		TimelineLightGroupBridge timelineLightGroupBridge = playerData as TimelineLightGroupBridge;
		if (timelineLightGroupBridge == null || hasTriggered)
		{
			return;
		}
		for (int i = 0; i < actions.Count; i++)
		{
			TimelineLightGroupAction timelineLightGroupAction = actions.get_Item(i);
			if (timelineLightGroupAction != null)
			{
				timelineLightGroupBridge.SetMappedGroupEnabled(timelineLightGroupAction.groupIndex, timelineLightGroupAction.enabledState);
			}
		}
		hasTriggered = true;
	}
}
