using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityRotateToPointActionData : EEPEntityGroupActionData
{
	public EEPPositionFindData posFindData = new EEPPositionFindData();

	[Tooltip("填0则读表")]
	public float angularVelocity;

	[Tooltip("距离目标角度近算到达")]
	public float arrivalThreshold = 0.1f;

	[Tooltip("是否等速度为0才开始旋转，每个实体独立判断")]
	public bool waitSpeedZero = true;

	[Tooltip("等待速度为0的最大时长(秒)，超时后强制将速度设为0并开始旋转")]
	public float maxWaitSpeedZeroTime = 5f;
}
