using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

public enum EPositionType
{
	[Description("自身")]
	Self,
	[Description("技能目标原点")]
	SkillLockTarget,
	[Description("技能目标缓存点")]
	SkillTargetPosition,
	[Description("技能目标被击点")]
	SkillLockTargetBeHitPoint,
	[Description("坐标变量")]
	RecordPosition
}
