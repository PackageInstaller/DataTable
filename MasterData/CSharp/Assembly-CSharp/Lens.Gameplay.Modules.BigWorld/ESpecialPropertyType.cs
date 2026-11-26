using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESpecialPropertyType
{
	None,
	[Description("全属性伤害增幅")]
	ALL_PROPERTY_SHOOTDMGUP,
	[Description("全属性受伤减免")]
	ALL_PROPERTY_DEFENSE
}
