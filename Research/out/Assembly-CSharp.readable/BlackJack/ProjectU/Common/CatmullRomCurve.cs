using System;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CatmullRomCurve
{
	[Serializable]
	public struct CatmullRomPoint(Vector3 p1, Vector3 p2, Vector3 p3)
	{
		public Vector3 position = p1;

		public Vector3 tangent = p2;

		public Vector3 normal = p3;
	}

	private int _0024NYA;

	private bool _0024oYA;

	private Vector3[] _0024OYA;

	private float _0024pYA;

	public CatmullRomPoint[] splinePoints;

	public float TotalDistance => _0024pYA;

	public CatmullRomPoint[] _0024lqb()
	{
		if (splinePoints == null)
		{
			throw new NullReferenceException("Spline not Initialized!");
		}
		return splinePoints;
	}

	public CatmullRomCurve(Transform[] p1, int p2, bool p3)
	{
		if (p1 == null || p1.Length <= 2 || p2 < 2)
		{
			throw new ArgumentException("Catmull Rom Error: Too few control points or resolution too small");
		}
		_0024OYA = new Vector3[p1.Length];
		for (int i = 0; i < p1.Length; i++)
		{
			_0024OYA[i] = p1[i].position;
		}
		_0024NYA = p2;
		_0024oYA = p3;
		_0024Qqb();
	}

	public void _0024Lqb(Transform[] p1)
	{
		if (p1.Length == 0 || p1 == null)
		{
			throw new ArgumentException("Invalid control points");
		}
		_0024OYA = new Vector3[p1.Length];
		for (int i = 0; i < p1.Length; i++)
		{
			_0024OYA[i] = p1[i].position;
		}
		_0024Qqb();
	}

	public void _0024mqb(int p1, bool p2)
	{
		if (p1 < 2)
		{
			throw new ArgumentException("Invalid Resolution. Make sure it's >= 1");
		}
		_0024NYA = p1;
		_0024oYA = p2;
		_0024Qqb();
	}

	public void _0024Mqb(Color p1)
	{
		if (!_0024Pqb())
		{
			return;
		}
		for (int i = 0; i < splinePoints.Length; i++)
		{
			if (i == splinePoints.Length - 1 && _0024oYA)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[0].position, p1);
			}
			else if (i < splinePoints.Length - 1)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i + 1].position, p1);
			}
		}
	}

	public void _0024nqb(float p1)
	{
		for (int i = 0; i < _0024OYA.Length; i++)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(_0024OYA[i], p1);
		}
	}

	public void _0024Nqb(float p1)
	{
		for (int i = 0; i < splinePoints.Length; i++)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(splinePoints[i].position, p1);
		}
	}

	public void _0024oqb(float p1, Color p2)
	{
		if (_0024Pqb())
		{
			for (int i = 0; i < splinePoints.Length; i++)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i].position + splinePoints[i].normal * p1, p2);
			}
		}
	}

	public void _0024Oqb(float p1, Color p2)
	{
		if (_0024Pqb())
		{
			for (int i = 0; i < splinePoints.Length; i++)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i].position + splinePoints[i].tangent * p1, p2);
			}
		}
	}

	public void _0024pqb(int p1, float p2, float p3, out int p4, out float p5)
	{
		float num = 0f;
		int num2 = splinePoints.Length - 1;
		if (p1 >= num2)
		{
			p4 = num2;
			p5 = 0f;
			return;
		}
		while (num < p3)
		{
			if (p1 >= num2)
			{
				p4 = num2;
				p5 = 0f;
				return;
			}
			float num3 = p3 - num;
			float num4 = Vector3.Distance(splinePoints[p1].position, splinePoints[p1 + 1].position);
			if (num4 > p2 + num3)
			{
				p5 = p2 + num3;
				p4 = p1;
				return;
			}
			num += num4 - p2;
			p2 = 0f;
			p1++;
		}
		p4 = p1;
		p5 = 0f;
	}

	private bool _0024Pqb()
	{
		if (splinePoints == null)
		{
			throw new NullReferenceException("Spline not initialized!");
		}
		return splinePoints != null;
	}

	private void _0024qqb()
	{
		int num = ((!_0024oYA) ? (_0024NYA * (_0024OYA.Length - 1)) : (_0024NYA * _0024OYA.Length));
		splinePoints = new CatmullRomPoint[num];
	}

	private void _0024Qqb()
	{
		_0024qqb();
		int num = ((!_0024oYA) ? 1 : 0);
		for (int i = 0; i < _0024OYA.Length - num; i++)
		{
			bool flag = _0024oYA && i == _0024OYA.Length - 1;
			Vector3 vector = _0024OYA[i];
			Vector3 vector2 = ((!flag) ? _0024OYA[i + 1] : _0024OYA[0]);
			Vector3 p;
			if (i != 0)
			{
				p = vector2 - _0024OYA[i - 1];
			}
			else
			{
				p = ((!_0024oYA) ? (vector2 - vector) : (vector2 - _0024OYA[_0024OYA.Length - 1]));
			}
			Vector3 p2;
			if (_0024oYA)
			{
				if (i == _0024OYA.Length - 1)
				{
					p2 = _0024OYA[(i + 2) % _0024OYA.Length] - vector;
				}
				else
				{
					p2 = ((i != 0) ? (_0024OYA[(i + 2) % _0024OYA.Length] - vector) : (_0024OYA[i + 2] - vector));
				}
			}
			else
			{
				p2 = ((i >= _0024OYA.Length - 2) ? (vector2 - vector) : (_0024OYA[(i + 2) % _0024OYA.Length] - vector));
			}
			p *= 0.5f;
			p2 *= 0.5f;
			float num2 = 1f / (float)_0024NYA;
			if ((i == _0024OYA.Length - 2 && !_0024oYA) | flag)
			{
				num2 = 1f / (float)(_0024NYA - 1);
			}
			for (int j = 0; j < _0024NYA; j++)
			{
				float p3 = (float)j * num2;
				CatmullRomPoint catmullRomPoint = _0024rqb(vector, vector2, p, p2, p3);
				splinePoints[i * _0024NYA + j] = catmullRomPoint;
			}
		}
		float num3 = 0f;
		for (int k = 0; k < splinePoints.Length - 1; k++)
		{
			num3 += Vector3.Distance(splinePoints[k].position, splinePoints[k + 1].position);
		}
		_0024pYA = num3;
	}

	public static CatmullRomPoint _0024rqb(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, float p5)
	{
		Vector3 p6 = _0024Rqb(p1, p2, p3, p4, p5);
		Vector3 vector = _0024sqb(p1, p2, p3, p4, p5);
		Vector3 p7 = _0024Sqb(vector);
		return new CatmullRomPoint(p6, vector, p7);
	}

	public static Vector3 _0024Rqb(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, float p5)
	{
		return (2f * p5 * p5 * p5 - 3f * p5 * p5 + 1f) * p1 + (p5 * p5 * p5 - 2f * p5 * p5 + p5) * p3 + (-2f * p5 * p5 * p5 + 3f * p5 * p5) * p2 + (p5 * p5 * p5 - p5 * p5) * p4;
	}

	public static Vector3 _0024sqb(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, float p5)
	{
		return ((6f * p5 * p5 - 6f * p5) * p1 + (3f * p5 * p5 - 4f * p5 + 1f) * p3 + (-6f * p5 * p5 + 6f * p5) * p2 + (3f * p5 * p5 - 2f * p5) * p4).normalized;
	}

	public static Vector3 _0024Sqb(Vector3 p1)
	{
		return Vector3.Cross(p1, Vector3.up).normalized / 2f;
	}
}
