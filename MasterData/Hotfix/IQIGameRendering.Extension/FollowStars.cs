using UnityEngine;

public class FollowStars : MonoBehaviour
{
	[Header("跟随目标")]
	public Transform target;

	[Header("跟随参数")]
	public float followSpeed = 5f;

	public Vector3 localOffset;

	[Header("选择跟随的坐标轴")]
	public bool followX = true;

	public bool followY = true;

	public bool followZ = true;

	[Header("旋转跟随设置")]
	public bool followRotation;

	public float rotationSpeed = 5f;

	private Vector3 originalPosition;

	private void Start()
	{
		originalPosition = transform.position;
	}

	private void Update()
	{
		if (target == null)
		{
			return;
		}
		if (followX || followY || followZ)
		{
			Vector3 vector = target.TransformPoint(localOffset);
			Vector3 position = transform.position;
			Vector3 b = position;
			if (followX)
			{
				b.x = vector.x;
			}
			if (followY)
			{
				b.y = vector.y;
			}
			if (followZ)
			{
				b.z = vector.z;
			}
			transform.position = Vector3.Lerp(position, b, followSpeed * Time.deltaTime);
		}
		else
		{
			transform.position = Vector3.Lerp(transform.position, originalPosition, followSpeed * Time.deltaTime);
		}
		if (followRotation)
		{
			Quaternion rotation = target.rotation;
			transform.rotation = Quaternion.Lerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
		}
	}

	[ContextMenu("Set Offset to Current Position")]
	public void SetOffsetToCurrentPosition()
	{
		if (target == null)
		{
			Debug.LogError("无法设置偏移量，因为 'target' 尚未赋值！", this);
		}
		else
		{
			localOffset = target.InverseTransformPoint(transform.position);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (target != null)
		{
			Gizmos.color = Color.green;
			Vector3 vector = target.TransformPoint(localOffset);
			Gizmos.DrawLine(target.position, vector);
			Gizmos.DrawWireSphere(vector, 0.1f);
		}
	}
}
