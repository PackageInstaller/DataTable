using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

public enum EBulletTargetLocateType
{
	[Description("继承父级坐标")]
	Parent,
	[Description("使用已有坐标")]
	LocateID,
	[Description("技能释放者")]
	Caster,
	[Description("发射器")]
	Shoot,
	[Description("子弹自身")]
	Self,
	[Description("技能目标")]
	SkillTarget
}
