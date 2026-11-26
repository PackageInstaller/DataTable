using System;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AnimConditionData2
{
	public string name;

	public StateNotifyType stateNotifyType;

	public AnimConditionData2 Copy()
	{
		return new AnimConditionData2
		{
			name = name,
			stateNotifyType = stateNotifyType
		};
	}
}
