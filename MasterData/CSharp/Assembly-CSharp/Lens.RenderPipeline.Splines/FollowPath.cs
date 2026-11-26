using UnityEngine;

namespace Lens.RenderPipeline.Splines;

[ExecuteAlways]
public class FollowPath : MonoBehaviour
{
	[Header("Reference")]
	[SerializeField]
	private SplinePath spline;

	public Transform trans;

	[Header("Anim")]
	[SerializeField]
	[Range(0f, 1f)]
	private float animPos;

	private void Update()
	{
		if (!(spline == null) && !(trans == null))
		{
			float t = animPos;
			Vector3 position = spline.GetPosition(t);
			Quaternion rotation = spline.GetRotation(t);
			trans.position = position;
			trans.rotation = rotation;
		}
	}
}
