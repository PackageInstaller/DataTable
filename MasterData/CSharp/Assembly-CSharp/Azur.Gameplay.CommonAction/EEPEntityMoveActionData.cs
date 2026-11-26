using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityMoveActionData : EEPEntityGroupActionData
{
	[Tooltip("每个实体移动到其出生点")]
	public bool moveToBornPos;

	public EEPPositionFindData posFindData = new EEPPositionFindData();

	public EWorldMoveSpeedType moveSpeedType;

	public float moveSpeed = 2f;

	[Tooltip("距离目标点多近算到达")]
	public float arrivalThreshold = 0.7f;

	public float stuckMaxTime = 5f;

	public EStuckProcess stuckProcess;

	[Tooltip("填0则读表")]
	public float speedAcceleration;

	public ESteeringTureMode turnMode = ESteeringTureMode.ModVelSeparated;

	[Tooltip("填0则读表")]
	public float angularVelocity;

	[Tooltip("填0则读表")]
	public float dirChangeSlerpTime;

	public ECornerTurMode cornerturnMode = ECornerTurMode.SpeedDown;

	public float cornerturnAngle = 90f;

	[ShowIf("cornerturnMode", 1, false)]
	public float cornerturnMaxSpeedRatio = 0.6f;

	public bool isAutoChangeThreshold;

	[Tooltip("是否关闭RVO避让")]
	public bool isCloseRVO;
}
