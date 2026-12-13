using System;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CatmullRomCurve
{
	[Serializable]
	public struct CatmullRomPoint(Vector3 _1, Vector3 _1, Vector3 _1)
	{
		public Vector3 position = _1;

		public Vector3 tangent = _1;

		public Vector3 normal = _1;
	}

	private int _0024qyA;

	private bool _0024QyA;

	private Vector3[] _0024ryA;

	private float _0024RyA;

	public CatmullRomPoint[] splinePoints;

	public float TotalDistance => _0024RyA;

	public CatmullRomPoint[] _0024DPb()
	{
		if (splinePoints == null)
		{
			throw new NullReferenceException("Spline not Initialized!");
		}
		return splinePoints;
	}

	public CatmullRomCurve(Transform[] _1, int _1, bool _1)
	{
		if (_1 == null || _1.Length <= 2 || _1 < 2)
		{
			throw new ArgumentException("Catmull Rom Error: Too few control points or resolution too small");
		}
		_0024ryA = new Vector3[_1.Length];
		for (int i = 0; i < _1.Length; i++)
		{
			_0024ryA[i] = _1[i].position;
		}
		_0024qyA = _1;
		_0024QyA = _1;
		_0024jPb();
	}

	public void _0024ePb(Transform[] _1)
	{
		if (_1.Length == 0 || _1 == null)
		{
			throw new ArgumentException("Invalid control points");
		}
		_0024ryA = new Vector3[_1.Length];
		for (int i = 0; i < _1.Length; i++)
		{
			_0024ryA[i] = _1[i].position;
		}
		_0024jPb();
	}

	public void _0024EPb(int _1, bool _1)
	{
		if (_1 < 2)
		{
			throw new ArgumentException("Invalid Resolution. Make sure it's >= 1");
		}
		_0024qyA = _1;
		_0024QyA = _1;
		_0024jPb();
	}

	public void _0024fPb(Color _1)
	{
		if (!_0024iPb())
		{
			return;
		}
		for (int i = 0; i < splinePoints.Length; i++)
		{
			if (i == splinePoints.Length - 1 && _0024QyA)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[0].position, _1);
			}
			else if (i < splinePoints.Length - 1)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i + 1].position, _1);
			}
		}
	}

	public void _0024FPb(float _1)
	{
		for (int i = 0; i < _0024ryA.Length; i++)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(_0024ryA[i], _1);
		}
	}

	public void _0024gPb(float _1)
	{
		for (int i = 0; i < splinePoints.Length; i++)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(splinePoints[i].position, _1);
		}
	}

	public void _0024GPb(float _1, Color _1)
	{
		if (_0024iPb())
		{
			for (int i = 0; i < splinePoints.Length; i++)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i].position + splinePoints[i].normal * _1, _1);
			}
		}
	}

	public void _0024hPb(float _1, Color _1)
	{
		if (_0024iPb())
		{
			for (int i = 0; i < splinePoints.Length; i++)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i].position + splinePoints[i].tangent * _1, _1);
			}
		}
	}

	public void _0024HPb(int _1, float _1, float _1, out int _1, out float _1)
	{
		float num = 0f;
		int num2 = splinePoints.Length - 1;
		if (_1 >= num2)
		{
			_1 = num2;
			_1 = 0f;
			return;
		}
		while (num < _1)
		{
			if (_1 >= num2)
			{
				_1 = num2;
				_1 = 0f;
				return;
			}
			float num3 = _1 - num;
			float num4 = Vector3.Distance(splinePoints[_1].position, splinePoints[_1 + 1].position);
			if (num4 > _1 + num3)
			{
				_1 += num3;
				_1 = _1;
				return;
			}
			num += num4 - _1;
			_1 = 0f;
			_1++;
		}
		_1 = _1;
		_1 = 0f;
	}

	private bool _0024iPb()
	{
		if (splinePoints == null)
		{
			throw new NullReferenceException("Spline not initialized!");
		}
		return splinePoints != null;
	}

	private void _0024IPb()
	{
		int num = ((!_0024QyA) ? (_0024qyA * (_0024ryA.Length - 1)) : (_0024qyA * _0024ryA.Length));
		splinePoints = new CatmullRomPoint[num];
	}

	private void _0024jPb()
	{
		_0024IPb();
		int num = ((!_0024QyA) ? 1 : 0);
		for (int i = 0; i < _0024ryA.Length - num; i++)
		{
			bool flag = _0024QyA && i == _0024ryA.Length - 1;
			Vector3 vector = _0024ryA[i];
			Vector3 vector2 = ((!flag) ? _0024ryA[i + 1] : _0024ryA[0]);
			Vector3 vector3;
			if (i != 0)
			{
				vector3 = vector2 - _0024ryA[i - 1];
			}
			else
			{
				vector3 = ((!_0024QyA) ? (vector2 - vector) : (vector2 - _0024ryA[_0024ryA.Length - 1]));
			}
			Vector3 vector4;
			if (_0024QyA)
			{
				if (i == _0024ryA.Length - 1)
				{
					vector4 = _0024ryA[(i + 2) % _0024ryA.Length] - vector;
				}
				else
				{
					vector4 = ((i != 0) ? (_0024ryA[(i + 2) % _0024ryA.Length] - vector) : (_0024ryA[i + 2] - vector));
				}
			}
			else
			{
				vector4 = ((i >= _0024ryA.Length - 2) ? (vector2 - vector) : (_0024ryA[(i + 2) % _0024ryA.Length] - vector));
			}
			vector3 *= 0.5f;
			vector4 *= 0.5f;
			float num2 = 1f / (float)_0024qyA;
			if ((i == _0024ryA.Length - 2 && !_0024QyA) | flag)
			{
				num2 = 1f / (float)(_0024qyA - 1);
			}
			for (int j = 0; j < _0024qyA; j++)
			{
				float num3 = (float)j * num2;
				CatmullRomPoint catmullRomPoint = _0024JPb(vector, vector2, vector3, vector4, num3);
				splinePoints[i * _0024qyA + j] = catmullRomPoint;
			}
		}
		float num4 = 0f;
		for (int k = 0; k < splinePoints.Length - 1; k++)
		{
			num4 += Vector3.Distance(splinePoints[k].position, splinePoints[k + 1].position);
		}
		_0024RyA = num4;
	}

	public static CatmullRomPoint _0024JPb(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1, float _1)
	{
		Vector3 vector = _0024kPb(_1, _1, _1, _1, _1);
		Vector3 vector2 = _0024KPb(_1, _1, _1, _1, _1);
		Vector3 vector3 = _0024lPb(vector2);
		return new CatmullRomPoint(vector, vector2, vector3);
	}

	public static Vector3 _0024kPb(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1, float _1)
	{
		return (2f * _1 * _1 * _1 - 3f * _1 * _1 + 1f) * _1 + (_1 * _1 * _1 - 2f * _1 * _1 + _1) * _1 + (-2f * _1 * _1 * _1 + 3f * _1 * _1) * _1 + (_1 * _1 * _1 - _1 * _1) * _1;
	}

	public static Vector3 _0024KPb(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1, float _1)
	{
		return ((6f * _1 * _1 - 6f * _1) * _1 + (3f * _1 * _1 - 4f * _1 + 1f) * _1 + (-6f * _1 * _1 + 6f * _1) * _1 + (3f * _1 * _1 - 2f * _1) * _1).normalized;
	}

	public static Vector3 _0024lPb(Vector3 _1)
	{
		return Vector3.Cross(_1, Vector3.up).normalized / 2f;
	}
}
