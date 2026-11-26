using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ECombineType
{
	None,
	[Description("共存")]
	Coexist,
	[Description("互斥")]
	MutuallyExclusive,
	[Description("覆盖")]
	Cover,
	[Description("叠加")]
	Overlying,
	[Description("阻挡")]
	Block
}
