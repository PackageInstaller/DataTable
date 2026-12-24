namespace Spine.Unity
{
	public class FollowSkeletonUtilityRootRotation : MonoBehaviour
	{
		private const float FLIP_ANGLE_THRESHOLD = 100f;

		public Transform reference;

		private Vector3 prevLocalEulerAngles;

		private void Start()
		{
			prevLocalEulerAngles = transform.localEulerAngles;
		}

		private void FixedUpdate()
		{
			transform.rotation = reference.rotation;
			bool flag = Mathf.Abs(transform.localEulerAngles.y - prevLocalEulerAngles.y) > 100f;
			bool flag2 = Mathf.Abs(transform.localEulerAngles.x - prevLocalEulerAngles.x) > 100f;
			if (flag)
			{
				CompensatePositionToYRotation();
			}
			if (flag2)
			{
				CompensatePositionToXRotation();
			}
			prevLocalEulerAngles = transform.localEulerAngles;
		}

		private void CompensatePositionToYRotation()
		{
			Vector3 position = reference.position + (reference.position - transform.position);
			position.y = transform.position.y;
			transform.position = position;
		}

		private void CompensatePositionToXRotation()
		{
			Vector3 position = reference.position + (reference.position - transform.position);
			position.x = transform.position.x;
			transform.position = position;
		}
	}
}
