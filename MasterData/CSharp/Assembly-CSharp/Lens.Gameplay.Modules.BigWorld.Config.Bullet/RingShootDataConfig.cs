using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class RingShootDataConfig
{
	public enum ShotMode
	{
		[Description("发射持续时间")]
		ShotByTotalTime,
		[Description("发射轮数")]
		ShotByRound
	}

	public float angleOfCenter;

	public float outerRadius;

	public float innerRadius;

	public float startAngle;

	public float endAngle;

	public float pointMinDistance;

	public int shotTimeInterval;

	public int pointLifeTime;

	public int shotOnceBulletCount;

	public int shotTotalTime;

	public int shotRoundCount;

	public ShotMode shotMode;

	public int bulletId;
}
