using System;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

public enum EBulletConditionType
{
	[Obsolete]
	MoveToTargetLayer,
	[Obsolete]
	MoveToTargetLayerCount,
	MoveDistance,
	LifeTime,
	RayCastTarget,
	CurLifeTime,
	NoTarget,
	TargetPosDistance,
	SpecifyElementInjectCount,
	RotationAngle,
	OwnerSkillStop,
	RangeCheckTarget,
	MoveToTargetEntityType,
	MoveToTargetEntityTypeCount,
	SkillBoardEventType,
	TargetAngle,
	LoopCondition,
	CustomVariable,
	RayCastTargetEntityType,
	TargetDir
}
