using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public enum ESummonPropertyType
{
	[Description("召唤元素的Attacker")]
	ElementAttacker,
	[Description("召唤元素的Execute")]
	ElementExecute,
	[Description("召唤元素的Source")]
	ElementSource
}
