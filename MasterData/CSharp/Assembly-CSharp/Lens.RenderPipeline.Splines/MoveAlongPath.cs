using UnityEngine;

namespace Lens.RenderPipeline.Splines;

[AddComponentMenu("Spline/Move Along Path", 100)]
[DisallowMultipleComponent]
public class MoveAlongPath : MonoBehaviour
{
	[Header("Reference")]
	[SerializeField]
	private SplinePath spline;

	public Transform trans;

	[Header("Anim")]
	[SerializeField]
	[Range(0f, 1f)]
	private float animPos;

	[SerializeField]
	private bool autoMove;

	[SerializeField]
	private bool loopMove = true;

	[SerializeField]
	private float speed;

	[Header("Property")]
	public Vector3 pos;

	public Quaternion rot;

	private float dis;

	private void FixedUpdate()
	{
		if (spline == null || trans == null)
		{
			return;
		}
		if (autoMove)
		{
			float num = dis;
			num += Time.fixedDeltaTime * speed;
			if (num < 0f)
			{
				num += spline.PathLength;
			}
			num = ((!loopMove) ? Mathf.Clamp(num, 0f, spline.PathLength) : (num % spline.PathLength));
			float fadeByDis = spline.GetFadeByDis(num);
			pos = spline.GetPosition(fadeByDis);
			rot = spline.GetRotation(fadeByDis);
			dis = num;
			animPos = fadeByDis;
		}
		else
		{
			float t = animPos;
			pos = spline.GetPosition(t);
			rot = spline.GetRotation(t);
		}
		trans.position = Vector3.Lerp(trans.position, pos, Time.fixedDeltaTime);
		trans.rotation = Quaternion.Lerp(trans.rotation, rot, Time.fixedDeltaTime);
	}
}
