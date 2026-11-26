using UnityEngine;

namespace Lens.Gameplay.Tools;

public class RelativeTransformationReceiver : MonoBehaviour
{
	[Header("静态参照物：")]
	public Transform staticRoot;

	[Header("动态运动物体：")]
	public Transform dynamicObject;

	[Header("位置额外偏移：")]
	public Vector3 positionOffset;

	[Header("旋转额外偏移：")]
	public Vector3 rotationOffset;

	private Vector3 m_RelativePosition;

	private Quaternion m_RelativeRotation;

	private void OnEnable()
	{
		UpdateRelativeInfo();
	}

	private void Update()
	{
		UpdateRelativeInfo();
	}

	private void UpdateRelativeInfo()
	{
		if (!staticRoot || !dynamicObject)
		{
			m_RelativePosition = Vector3.zero;
			m_RelativeRotation = Quaternion.identity;
			return;
		}
		Matrix4x4 worldToLocalMatrix = staticRoot.worldToLocalMatrix;
		m_RelativePosition = worldToLocalMatrix.MultiplyPoint(dynamicObject.position);
		m_RelativeRotation = worldToLocalMatrix.rotation * dynamicObject.rotation;
		m_RelativePosition += positionOffset;
		m_RelativeRotation *= Quaternion.Euler(rotationOffset);
		transform.localPosition = m_RelativePosition;
		transform.localRotation = m_RelativeRotation;
	}
}
