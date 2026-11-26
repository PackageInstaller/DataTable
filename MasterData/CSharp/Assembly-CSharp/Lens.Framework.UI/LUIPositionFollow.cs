using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LUIPositionFollow : MonoBehaviour
{
	public Transform followTarget;

	public Vector3 positionOffset;

	public bool hideGraphicWhenTargetIsNull = true;

	public bool hideGraphicWhenTargetIsHide;

	private Graphic m_Graphic;

	private void Awake()
	{
		m_Graphic = GetComponent<Graphic>();
	}

	private void Update()
	{
		UpdateGraphic();
	}

	private void LateUpdate()
	{
		UpdatePosition();
	}

	private void UpdateGraphic()
	{
		if (hideGraphicWhenTargetIsNull && (bool)m_Graphic)
		{
			bool flag = m_Graphic.enabled;
			bool flag2 = followTarget != null;
			if (flag2 && hideGraphicWhenTargetIsHide && !followTarget.gameObject.activeSelf)
			{
				flag2 = false;
			}
			if (flag != flag2)
			{
				m_Graphic.enabled = flag2;
			}
		}
	}

	private void UpdatePosition()
	{
		if (!(followTarget == null))
		{
			Transform transform = base.transform;
			Vector3 position = followTarget.position;
			position += positionOffset;
			transform.position = position;
			Vector3 localPosition = transform.localPosition;
			localPosition.z = 0f;
			transform.localPosition = localPosition;
		}
	}
}
