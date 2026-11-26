using System;

namespace Azur.Gameplay.EditorTool.DensityDetection;

[Flags]
public enum EDensityDetectionObjType
{
	Monster = 1,
	Npc = 2,
	BreakItem = 4,
	BreakTreeItem = 8,
	Other = 0x10,
	All = Monster | Npc | BreakItem | BreakTreeItem | Other
}
