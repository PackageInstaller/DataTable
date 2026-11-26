using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum ESearchTargetInfoType
{
	[Description("无属性")]
	None = 0,
	[Description("火属性")]
	Fire = 2,
	[Description("风属性")]
	Wind = 4,
	[Description("地属性")]
	Earth = 8,
	[Description("木属性")]
	Wood = 0x10,
	[Description("冰属性")]
	Ice = 0x20,
	[Description("水属性")]
	Water = 0x40,
	[Description("雷属性")]
	Thunder = 0x80,
	[Description("光属性")]
	Light = 0x100,
	[Description("暗属性")]
	Dark = 0x200
}
