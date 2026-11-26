using UnityEngine;

public class LateUpdateStalker : MonoBehaviour
{
	public Transform target;

	[Header("手动调整偏移值")]
	public Vector3 positionOffset;

	public Vector3 rotationOffset;

	private void LateUpdate()
	{
		if (!(target == null))
		{
			Vector3 direction = Vector3.Scale(positionOffset, target.lossyScale);
			transform.position = target.position + target.TransformDirection(direction);
			transform.rotation = target.rotation * Quaternion.Euler(rotationOffset);
		}
	}
}
