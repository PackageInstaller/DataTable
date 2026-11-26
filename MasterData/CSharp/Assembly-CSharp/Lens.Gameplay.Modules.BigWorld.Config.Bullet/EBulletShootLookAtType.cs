using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

public enum EBulletShootLookAtType
{
	[Description("不指向目标")]
	None,
	[Description("三维旋转指向目标")]
	XYZLookAt,
	[Description("仅世界Y轴指向目标")]
	YLookAt
}
