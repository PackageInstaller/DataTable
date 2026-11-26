using Lens.Gameplay.Tools;
using UnityEngine;

namespace Azur.Gameplay.World;

public class TargetFollower : MonoBehaviour
{
	public Transform target;

	public bool targetFollowSelf;

	public bool positionFollow = true;

	public Vector3 positionOffset;

	public bool rotationFollow = true;

	public Vector3 rotationOffset;

	public UpdateMethod updateMode;

	private void Update()
	{
		if (updateMode == UpdateMethod.Update)
		{
			UpdatePosition();
		}
	}

	private void LateUpdate()
	{
		if (updateMode == UpdateMethod.LateUpdate)
		{
			UpdatePosition();
		}
	}

	private void FixedUpdate()
	{
		if (updateMode == UpdateMethod.FixedUpdate)
		{
			UpdatePosition();
		}
	}

	private void UpdatePosition()
	{
		if (!(target == null))
		{
			Transform transform = base.transform;
			Transform transform2 = target;
			if (targetFollowSelf)
			{
				transform = target;
				transform2 = base.transform;
			}
			transform.position = transform2.position + positionOffset;
			transform.rotation = transform2.rotation * Quaternion.Euler(rotationOffset);
		}
	}
}
