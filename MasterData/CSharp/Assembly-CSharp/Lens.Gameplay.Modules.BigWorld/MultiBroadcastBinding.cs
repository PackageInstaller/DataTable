using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
public class MultiBroadcastBinding : MonoBehaviour
{
	public MultiStateBinding[] targets;

	public MultiBroadcastBinding[] broadcasts;

	public void Dispatch(ETimelineCycleType cycleType, ETimelineEventType type, object str)
	{
		for (int i = 0; i < targets.Length; i++)
		{
			if (targets[i] != null)
			{
				((ITimeline)targets[i]).Dispatch(cycleType, type, str);
			}
		}
		for (int j = 0; j < broadcasts.Length; j++)
		{
			if (broadcasts[j] != null)
			{
				broadcasts[j].Dispatch(cycleType, type, str);
			}
		}
	}
}
