using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueSelectType
{
	[Description("获得")]
	GetItems,
	[Description("选择")]
	SelectFlag,
	[Description("进化")]
	Evolution,
	[Description("掉阶")]
	Degradation
}
