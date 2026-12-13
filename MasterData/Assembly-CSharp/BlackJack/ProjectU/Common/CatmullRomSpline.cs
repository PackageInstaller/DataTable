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
		_0024iPb();
	}

	public void _0024iPb()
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

	public void _0024IPb()
	{
		if (m_catmullRomCurve != null)
		{
			m_catmullRomCurve._0024APb(controlPoints);
		}
	}

	private void OnDrawGizmos()
	{
		if (enableGizmos)
		{
			if (m_catmullRomCurve == null)
			{
				_0024iPb();
			}
			m_catmullRomCurve._0024APb(controlPoints);
			m_catmullRomCurve._0024bPb(resolution, closedLoop);
			m_catmullRomCurve._0024BPb(Color.white);
			if (showControlPoints)
			{
				m_catmullRomCurve._0024cPb(controlPointSize);
			}
			if (showSplinePoints)
			{
				m_catmullRomCurve._0024CPb(splinePointSize);
			}
		}
	}

	private Transform _0024jPb()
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
