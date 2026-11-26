using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EPropertyCalculateType
{
	[Description("强制赋值")]
	Force,
	[Description("额外值增加")]
	Extra,
	[Description("百分比提升")]
	Percentage
}
