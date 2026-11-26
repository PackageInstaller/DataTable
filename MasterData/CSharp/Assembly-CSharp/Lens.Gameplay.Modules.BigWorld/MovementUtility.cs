using System;
using Lens.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MovementUtility
{
	public static void MoveToPoint(EntityHandle entity, MyVector3 point)
	{
		MoveTransmitArgs moveTransmitArgs = ClassManager.Get<MoveTransmitArgs>();
		moveTransmitArgs.moveStatus = MoveTransmitArgs.EMoveStatus.MoveToPoint;
		moveTransmitArgs.point = point;
		entity.entity.Transmit(ETransmitType.Move, moveTransmitArgs);
		moveTransmitArgs.Free();
	}

	public static void MoveWithDirection(EntityHandle entity, MyVector3 dir)
	{
		MoveTransmitArgs moveTransmitArgs = ClassManager.Get<MoveTransmitArgs>();
		moveTransmitArgs.moveStatus = MoveTransmitArgs.EMoveStatus.MovingDirection;
		moveTransmitArgs.dir = new MyVector2(dir.x, dir.z);
		entity.entity.Transmit(ETransmitType.Move, moveTransmitArgs);
		moveTransmitArgs.Free();
	}

	public static void StopMove(EntityHandle entity)
	{
		MoveTransmitArgs moveTransmitArgs = ClassManager.Get<MoveTransmitArgs>();
		moveTransmitArgs.moveStatus = MoveTransmitArgs.EMoveStatus.StopMove;
		entity.entity.Transmit(ETransmitType.Move, moveTransmitArgs);
		moveTransmitArgs.Free();
	}

	public static void ClearMoveStatus(EntityHandle entity)
	{
		MoveTransmitArgs moveTransmitArgs = ClassManager.Get<MoveTransmitArgs>();
		moveTransmitArgs.moveStatus = MoveTransmitArgs.EMoveStatus.ClearMoveStatus;
		entity.entity.Transmit(ETransmitType.Move, moveTransmitArgs);
		moveTransmitArgs.Free();
	}

	public static void StartMove(EntityHandle entity)
	{
		MoveTransmitArgs moveTransmitArgs = ClassManager.Get<MoveTransmitArgs>();
		moveTransmitArgs.moveStatus = MoveTransmitArgs.EMoveStatus.StartMove;
		entity.entity.Transmit(ETransmitType.Move, moveTransmitArgs);
		moveTransmitArgs.Free();
	}

	public static void WarpToPoint(EntityHandle entity, MyVector3 point)
	{
		MoveTransmitArgs moveTransmitArgs = ClassManager.Get<MoveTransmitArgs>();
		moveTransmitArgs.moveStatus = MoveTransmitArgs.EMoveStatus.MoveToPoint;
		moveTransmitArgs.point = point;
		entity.entity.Transmit(ETransmitType.Warp, moveTransmitArgs);
		moveTransmitArgs.Free();
	}

	public static bool CheckMoveForwardDeadCircle(Vector3 curPosition, Vector3 targetPos, float curSpeed, float angleSpeed, float compensation = 0.2f)
	{
		float num = curSpeed / angleSpeed;
		num += compensation;
		return (targetPos - curPosition).sqrMagnitude < num * num;
	}

	public static bool CheckMoveForwardDeadCircle(Vector3 curPosition, Vector3 targetPos, Vector3 curDir, Vector3 targetDir, float curSpeed, float compensation = 0.2f)
	{
		if (curSpeed == 0f || curPosition == targetPos)
		{
			return true;
		}
		float num = (curPosition - targetPos).magnitude - compensation;
		if (num <= 0f)
		{
			return true;
		}
		float num2 = math.dot(curDir, targetDir);
		if (num2 >= 1f)
		{
			return false;
		}
		return math.cos(math.clamp(curSpeed / num, 0f, MathF.PI)) < num2;
	}
}
