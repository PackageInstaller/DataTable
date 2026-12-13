using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CatmullRomSpline : MonoBehaviour
{
	public CatmullRomCurve m_catmullRomCurve;

	public Transform[] controlPoints;

	[Range(2f, 25f)]
	public int resolution;

	public bool closedLoop;

	public bool enableGizmos;

	public bool showControlPoints = true;

	public float controlPointSize = 1f;

	public bool showSplinePoints = true;

	public float splinePointSize = 1f;

	public void Awake()
	{
		_0024LPb();
	}

	public void _0024LPb()
	{
		if (controlPoints == null || controlPoints.Length == 0)
		{
			Debug.LogError("Catmull曲线 控制点数组为空");
			return;
		}
		for (int i = 0; i < controlPoints.Length; i++)
		{
			if (controlPoints[i] == null)
			{
				Debug.LogError($"Catmull曲线 控制点index:{i.ToString()} 数据为空");
				return;
			}
		}
		m_catmullRomCurve = new CatmullRomCurve(controlPoints, resolution, closedLoop);
	}

	public void _0024mPb()
	{
		if (m_catmullRomCurve != null)
		{
			m_catmullRomCurve._0024ePb(controlPoints);
		}
	}

	private void OnDrawGizmos()
	{
		if (enableGizmos)
		{
			if (m_catmullRomCurve == null)
			{
				_0024LPb();
			}
			m_catmullRomCurve._0024ePb(controlPoints);
			m_catmullRomCurve._0024EPb(resolution, closedLoop);
			m_catmullRomCurve._0024fPb(Color.white);
			if (showControlPoints)
			{
				m_catmullRomCurve._0024FPb(controlPointSize);
			}
			if (showSplinePoints)
			{
				m_catmullRomCurve._0024gPb(splinePointSize);
			}
		}
	}

	private Transform _0024MPb()
	{
		Transform transform = base.transform.Find("ControlPoints");
		if (transform == null)
		{
			GameObject gameObject = new GameObject("ControlPoints");
			gameObject.transform.parent = base.transform;
			transform = gameObject.transform;
		}
		GameObject gameObject2 = new GameObject("SplineControlPoint");
		gameObject2.transform.parent = transform.transform;
		return gameObject2.transform;
	}
}
