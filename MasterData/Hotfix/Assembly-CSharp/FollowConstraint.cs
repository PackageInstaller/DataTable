using UnityEngine;

public class FollowConstraint : MonoBehaviour
{
	public Transform source;

	public Transform target;

	public float radius = 0.1f;

	public float dampingIntensity = 10f;

	public void MPCNKJNKGOL(Transform IMJEPJKHLDA, Transform IEELGIJIDAL)
	{
		source = IMJEPJKHLDA;
		target = IEELGIJIDAL;
		transform.position = IMJEPJKHLDA.position;
		transform.LookAt(IEELGIJIDAL);
	}

	private void LateUpdate()
	{
		if (source != null && Vector3.Distance(source.position, transform.position) > radius)
		{
			transform.position = Vector3.Lerp(transform.position, source.position, Time.deltaTime * dampingIntensity);
			transform.LookAt(target);
		}
	}

	private void OnEnable()
	{
		if (source != null && target != null)
		{
			transform.position = source.position;
			transform.LookAt(target);
		}
	}
}
