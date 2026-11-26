using System;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmAnimConditionData : BaseConditionData
{
	public string name;

	public StateNotifyType stateNotifyType;

	public FsmAnimConditionData Copy()
	{
		return new FsmAnimConditionData
		{
			listIndex = listIndex,
			name = name,
			stateNotifyType = stateNotifyType
		};
	}
}
