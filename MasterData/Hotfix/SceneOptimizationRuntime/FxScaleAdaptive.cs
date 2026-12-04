using UnityEngine;

public class FxScaleAdaptive : MonoBehaviour
{
	public Transform[] m_TargetTrans;

	public AnimationCurve m_CurveForScale;

	private Camera m_MainCamera;

	private void Update()
	{
		if (m_TargetTrans != null)
		{
			if (m_MainCamera == null)
			{
				m_MainCamera = Camera.main;
			}
			Transform[] targetTrans = m_TargetTrans;
			foreach (Transform obj in targetTrans)
			{
				float magnitude = (obj.position - m_MainCamera.transform.position).magnitude;
				obj.localScale = Vector3.one * m_CurveForScale.Evaluate(magnitude);
			}
		}
	}
}
