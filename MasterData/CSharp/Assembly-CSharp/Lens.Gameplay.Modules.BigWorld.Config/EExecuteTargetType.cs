using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public enum EExecuteTargetType
{
	[Description("骑乘者")]
	Rider,
	[Description("坐骑")]
	Mount,
	[Description("骑乘者&坐骑")]
	All
}
