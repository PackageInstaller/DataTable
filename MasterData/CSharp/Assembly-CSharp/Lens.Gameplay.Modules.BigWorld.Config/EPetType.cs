using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Flags]
public enum EPetType
{
	[Description("普通")]
	Normal = 2,
	[Description("精英")]
	Elite = 4,
	[Description("Boss")]
	Boss = 8,
	[Description("防御塔")]
	Tower = 0x10,
	[Description("本阵")]
	ThisClam = 0x20
}
