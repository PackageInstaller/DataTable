using UnityEngine;

public class LookAtTarget : MonoBehaviour
{
	[Header("目标设置")]
	[Tooltip("需要朝向的目标物体")]
	public Transform targetTransform;

	[Header("朝向配置")]
	[Tooltip("是否允许Y轴旋转（垂直方向），true=跟随目标高度变化，false=保持水平朝向")]
	public bool allowYRotation = true;

	[Tooltip("额外的旋转偏移（如需要调整朝向角度）")]
	public Vector3 rotationOffset = Vector3.zero;

	private void Update()
	{
		if (!(targetTransform == null))
		{
			Vector3 forward = targetTransform.position - transform.position;
			if (!allowYRotation)
			{
				forward.y = 0f;
			}
			if (forward.sqrMagnitude > 0.001f)
			{
				Quaternion b = Quaternion.LookRotation(forward);
				b *= Quaternion.Euler(rotationOffset);
				transform.rotation = Quaternion.Lerp(transform.rotation, b, Time.deltaTime * 10f);
			}
		}
	}
}
