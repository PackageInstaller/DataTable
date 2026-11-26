using System;
using System.Collections.Generic;

namespace Gameplay.Modules.BigWorld.Tools.GraphToSkillPreloadTool;

[Serializable]
public class SkillPreloadConfig
{
	public string GraphName;

	public List<SlotPriority> SlotPriority = new List<SlotPriority>();

	public int GetPriority(int slot)
	{
		foreach (SlotPriority item in SlotPriority)
		{
			if (item.IsSlotLowerThan && slot < item.Slot)
			{
				return item.Priority;
			}
			if (item.Slot == slot)
			{
				return item.Priority;
			}
		}
		return 0;
	}
}
