namespace CustomGamePlay;

public enum EBulletBehaviorType
{
	[CustomAlias("子弹创建行为")]
	EBulletOnCreate,
	[CustomAlias("子弹命中行为")]
	EBulletOnHit,
	[CustomAlias("子弹移除行为")]
	EBulletOnRemoved,
	[CustomAlias("子弹位移行为")]
	EBulletOnTween,
	[CustomAlias("子弹Tick行为")]
	EBulletTick,
	[CustomAlias("子弹检查行为")]
	EBulletCheckHit
}
