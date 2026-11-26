using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EResonanceCompareType
{
	None,
	[Description("大于")]
	Bigger,
	[Description("小于")]
	Smaller,
	[Description("等于")]
	Equal
}
