using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class Display3COptimization : BattleDebugAction
{
	public Display3COptimization()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_Display3COptimization";
		DisplayName = "开启技能动画追帧";
		ShortCut = KeyCode.F12;
		SubShortCut = KeyCode.LeftAlt;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
	}
}
