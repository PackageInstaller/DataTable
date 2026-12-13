using UnityEngine;

namespace BlackJack.ProjectU.Camp;

internal class CampMovePathNode : MonoBehaviour
{
	[Tooltip("停留时间")]
	public float StayTime;

	[Tooltip("旋转速度")]
	public float RotSpeed;

	[Tooltip("去下一点的移动速度")]
	public float MoveSpeedNext;

	[Tooltip("回上一点的移动速度")]
	public float MoveSpeedPrev;

	[Tooltip("停留动作")]
	public string StayAnimation;

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireCube(transform.position, new Vector3(0.2f, 0.2f, 0.2f));
	}
}
