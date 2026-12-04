namespace CustomGamePlay;

public enum EInstantFireBehaviorType
{
	[CustomAlias("射线检测子弹创建时的行为")]
	EInstantBulletOnCreate,
	[CustomAlias("射线检测子弹命中时的行为")]
	EInstantBulletOnHit,
	[CustomAlias("射线检测子弹移除时的行为")]
	EInstantBulletOnRemove
}
