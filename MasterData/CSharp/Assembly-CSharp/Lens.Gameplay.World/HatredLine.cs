using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.World;

public class HatredLine : MonoBehaviour
{
	private LineRenderer _line;

	private Transform from;

	private Transform target;

	private float fromHeight;

	private float targetHeight;

	public void SetInfo(Transform from, Transform target, float fromHeight = 1f, float targetHeight = 1f)
	{
		if (_line == null)
		{
			_line = gameObject.GetComponent<LineRenderer>();
		}
		this.from = from;
		this.target = target;
		this.fromHeight = fromHeight;
		this.targetHeight = targetHeight;
	}

	public void Update()
	{
		if (!from.IsNull() && !target.IsNull())
		{
			List<Vector3> list = new List<Vector3>();
			Vector3 vector = from.position + new Vector3(0f, fromHeight, 0f);
			Vector3 vector2 = target.position + new Vector3(0f, targetHeight, 0f);
			Vector3 p = Bezier.BezierCurve(vector, vector + (vector2 - vector) * 0.3f + new Vector3(0f, 5f, 0f), vector2, 0.2f);
			list.Add(vector);
			int num = Mathf.CeilToInt(Vector3.Distance(vector, vector2)) + 5;
			for (int i = 0; i < num; i++)
			{
				Vector3 item = Bezier.BezierCurve(vector, p, vector2, (float)(i + 1) / (float)(num + 1));
				list.Add(item);
			}
			list.Add(vector2);
			_line.positionCount = list.Count;
			_line.SetPositions(list.ToArray());
		}
	}

	private Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		float num = 1f - t;
		float num2 = t * t;
		return num * num * p0 + 2f * num * t * p1 + num2 * p2;
	}

	public void OnDestroy()
	{
	}
}
