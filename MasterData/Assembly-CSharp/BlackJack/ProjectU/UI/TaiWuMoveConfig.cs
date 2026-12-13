using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMoveConfig : MonoBehaviour
{
	public TaiWuMapMoveStyle style;

	public float segmentDuration = 0.4f;

	public AnimationCurve progressCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	public AnimationCurve heightCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 0f);

	public float jumpHeight = 1.5f;

	public Vector2 roleStopOffset = new Vector2(-0.5f, 0f);

	public Vector2 twoRoleOffset = new Vector2(0f, 0.5f);

	[Range(0f, 1f)]
	public float arriveEffectProgress = 0.9f;

	public bool enableRoleMoveFollow;

	public float roleMoveFollowRatio = 1f;

	public float roleMoveFollowSmoothTime = 0.08f;
}
