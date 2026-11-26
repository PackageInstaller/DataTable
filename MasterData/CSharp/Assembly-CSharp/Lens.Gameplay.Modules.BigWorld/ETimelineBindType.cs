using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ETimelineBindType
{
	[Description("本地坐标")]
	Local,
	[Description("世界坐标")]
	World,
	[Description("原点")]
	Origin
}
