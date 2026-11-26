using System;

namespace Gameplay.Modules.BigWorld.Tools.GraphToSkillPreloadTool;

[Serializable]
public class SlotPriority
{
	public int Priority;

	public int Slot;

	public bool IsSlotLowerThan;
}
