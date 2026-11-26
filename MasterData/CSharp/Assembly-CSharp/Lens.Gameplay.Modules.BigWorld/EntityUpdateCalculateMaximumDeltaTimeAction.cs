using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class EntityUpdateCalculateMaximumDeltaTimeAction : BattleDebugAction
{
	public EntityUpdateCalculateMaximumDeltaTimeAction()
	{
		Group = "Preview";
		DisplayName = "Entity Update计算maximumDeltaTime";
		Active = Macro.EntityUpdateCalculateMaximumDeltaTime;
		ShortCut = KeyCode.None;
		SubShortCut = KeyCode.None;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
		Macro.EntityUpdateCalculateMaximumDeltaTime = active;
	}
}
