using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class LinkBulletInfo
{
	public enum ELinkType
	{
		[Description("并联")]
		ParallelConnection,
		[Description("串联")]
		LineConnection
	}

	public enum ELinkBulletCollisionType
	{
		None,
		Box,
		Capsule,
		PhyCast
	}

	public enum EStartPointType
	{
		Owner,
		Shooter,
		FirstBullet
	}

	public ELinkBulletCollisionType collisionType;

	public ELinkBulletCollisionType preCollisionType;

	public EStartPointType startPointType;

	public ELinkType linkType;

	public bool closeLink;

	public int maxLimit;

	public int interval;

	public EForkedTargetDeadProcess forkedTargetDeadProcess;

	public ELinkTargetDeadProcess linkTargetDeadProcess;

	public int time;

	public LinkElementEffect linkElementEffect;
}
