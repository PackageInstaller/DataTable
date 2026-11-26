using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityJumpToPointActionData : EEPEntityGroupActionData
{
	public EEPPositionFindData posFindData = new EEPPositionFindData();

	[Tooltip("跳跃轨迹最高点比起点与终点之间较高的高出多少")]
	public float jumpHeight = 0.5f;

	public float gravity = 0.5f;

	public bool correctPositionOnFinish;

	public float arrivalAccuracy = 0.1f;
}
