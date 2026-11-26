using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

public enum EBulletTargetRotateType
{
	[Description("子弹自身所有旋转(xyz轴旋转)")]
	Self,
	[Description("子弹旋转得水平投影(y轴旋转)")]
	SelfYaw,
	[Description("技能目标所有旋转(xyz旋转)")]
	Target
}
