using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WangZuoParam : MonoBehaviour
{
	public float frontAngle = -90f;

	public float backAngle = 90f;

	public AnimationCurve functionCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	public float time = 1f;

	public float chainBreakTime = 5f;

	public float chainDisappearTime = 1f;
}
