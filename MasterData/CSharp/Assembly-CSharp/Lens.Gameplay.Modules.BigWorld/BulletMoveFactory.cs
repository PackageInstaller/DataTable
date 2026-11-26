using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

public static class BulletMoveFactory
{
	public static BulletBaseMove CreateMoveControl(IBulletMoveData bulletMoveData, IBulletMoveAgent bulletMoveAgent)
	{
		BulletBaseMove bulletBaseMove = null;
		switch (bulletMoveData.curBulletMoveType)
		{
		case EBulletMoveType.Line:
			bulletBaseMove = ClassManager.Get<BulletLineMove>();
			break;
		case EBulletMoveType.Parabola:
			bulletBaseMove = ClassManager.Get<BulletParabolaMove>();
			break;
		case EBulletMoveType.Track:
			bulletBaseMove = ClassManager.Get<BulletTrackMove>();
			break;
		case EBulletMoveType.TransferToTargetPos:
			bulletBaseMove = ClassManager.Get<BulletTransferMove>();
			break;
		case EBulletMoveType.Rotation:
			bulletBaseMove = ClassManager.Get<BulletRotationMove>();
			break;
		case EBulletMoveType.Surround:
			bulletBaseMove = ClassManager.Get<BulletSurroundMove>();
			break;
		case EBulletMoveType.FollowTarget:
			bulletBaseMove = ClassManager.Get<BulletFollowMove>();
			break;
		case EBulletMoveType.Stable:
			bulletBaseMove = ClassManager.Get<BulletStableMove>();
			break;
		}
		bulletBaseMove?.Init(bulletMoveAgent, bulletMoveData);
		if (bulletMoveData.adhereGroundType != BulletAdGroundParameter.EAdhereGroundType.None)
		{
			BulletBaseMoveDecorator bulletBaseMoveDecorator = null;
			bulletBaseMoveDecorator = ((bulletMoveData.curBulletMoveType != EBulletMoveType.TransferToTargetPos) ? ClassManager.Get<BulletGroundMoveDecorator>() : ClassManager.Get<BulletTransferGroundMoveDecorator>());
			bulletBaseMoveDecorator.Init(bulletMoveAgent, bulletMoveData);
			bulletBaseMoveDecorator.Decorator(bulletBaseMove);
			bulletBaseMove = bulletBaseMoveDecorator;
		}
		return bulletBaseMove;
	}
}
