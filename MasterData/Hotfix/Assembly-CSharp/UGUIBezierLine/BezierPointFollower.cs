using UnityEngine;

namespace UGUIBezierLine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class BezierPointFollower : MonoBehaviour
{
	[SerializeField]
	private BezierLineMesh targetLine;

	[SerializeField]
	[Header("Orientation")]
	private bool autoRotate = true;

	[SerializeField]
	[Tooltip("额外的旋转角度。例如箭头图片朝右，放在终点可能需要+0度，放在起点可能需要+180度")]
	private float angleOffset;

	[Header("Positioning")]
	[Tooltip("本地坐标系的偏移")]
	[SerializeField]
	private Vector2 positionOffset = Vector2.zero;

	private RectTransform ECFLLEGKDAC;

	private bool NEAKNGPCLFG = true;

	private void OnEnable()
	{
		ECFLLEGKDAC = GetComponent<RectTransform>();
		if (targetLine == null)
		{
			targetLine = GetComponentInParent<BezierLineMesh>();
		}
		HKJAFOPHIKH();
	}

	public void BGICJNKDNEK(bool EJJFBLDDIJP)
	{
		NEAKNGPCLFG = EJJFBLDDIJP;
		HKJAFOPHIKH();
	}

	private void LateUpdate()
	{
		HKJAFOPHIKH();
	}

	private void HKJAFOPHIKH()
	{
		if (!(targetLine == null))
		{
			if (ECFLLEGKDAC == null)
			{
				ECFLLEGKDAC = GetComponent<RectTransform>();
			}
			Vector2 OPADFCOKLIM;
			Vector2 OKNEOPAPHGO;
			if (NEAKNGPCLFG)
			{
				targetLine.NHBLCCCGPOE(out OPADFCOKLIM, out OKNEOPAPHGO);
			}
			else
			{
				targetLine.JAJHBEIIDKH(out OPADFCOKLIM, out OKNEOPAPHGO);
			}
			ECFLLEGKDAC.anchoredPosition = OPADFCOKLIM + positionOffset;
			if (autoRotate && OKNEOPAPHGO != Vector2.zero)
			{
				float num = Mathf.Atan2(OKNEOPAPHGO.y, OKNEOPAPHGO.x) * 57.29578f;
				ECFLLEGKDAC.localRotation = Quaternion.Euler(0f, 0f, num + angleOffset);
			}
		}
	}
}
