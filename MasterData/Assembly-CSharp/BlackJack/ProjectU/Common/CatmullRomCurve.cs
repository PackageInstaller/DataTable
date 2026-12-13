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

	private int _0024zwA;

	private bool _0024ZwA;

	private Vector3[] _0024aWA;

	private float _0024AWA;

	public CatmullRomPoint[] splinePoints;

	public float TotalDistance => _0024AWA;

	public CatmullRomPoint[] _0024aPb()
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
		_0024aWA = new Vector3[_1.Length];
		for (int i = 0; i < _1.Length; i++)
		{
			_0024aWA[i] = _1[i].position;
		}
		_0024zwA = _1;
		_0024ZwA = _1;
		_0024FPb();
	}

	public void _0024APb(Transform[] _1)
	{
		if (_1.Length == 0 || _1 == null)
		{
			throw new ArgumentException("Invalid control points");
		}
		_0024aWA = new Vector3[_1.Length];
		for (int i = 0; i < _1.Length; i++)
		{
			_0024aWA[i] = _1[i].position;
		}
		_0024FPb();
	}

	public void _0024bPb(int _1, bool _1)
	{
		if (_1 < 2)
		{
			throw new ArgumentException("Invalid Resolution. Make sure it's >= 1");
		}
		_0024zwA = _1;
		_0024ZwA = _1;
		_0024FPb();
	}

	public void _0024BPb(Color _1)
	{
		if (!_0024EPb())
		{
			return;
		}
		for (int i = 0; i < splinePoints.Length; i++)
		{
			if (i == splinePoints.Length - 1 && _0024ZwA)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[0].position, _1);
			}
			else if (i < splinePoints.Length - 1)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i + 1].position, _1);
			}
		}
	}

	public void _0024cPb(float _1)
	{
		for (int i = 0; i < _0024aWA.Length; i++)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(_0024aWA[i], _1);
		}
	}

	public void _0024CPb(float _1)
	{
		for (int i = 0; i < splinePoints.Length; i++)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(splinePoints[i].position, _1);
		}
	}

	public void _0024dPb(float _1, Color _1)
	{
		if (_0024EPb())
		{
			for (int i = 0; i < splinePoints.Length; i++)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i].position + splinePoints[i].normal * _1, _1);
			}
		}
	}

	public void _0024DPb(float _1, Color _1)
	{
		if (_0024EPb())
		{
			for (int i = 0; i < splinePoints.Length; i++)
			{
				Debug.DrawLine(splinePoints[i].position, splinePoints[i].position + splinePoints[i].tangent * _1, _1);
			}
		}
	}

	public void _0024ePb(int _1, float _1, float _1, out int _1, out float _1)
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

	private bool _0024EPb()
	{
		if (splinePoints == null)
		{
			throw new NullReferenceException("Spline not initialized!");
		}
		return splinePoints != null;
	}

	private void _0024fPb()
	{
		int num = ((!_0024ZwA) ? (_0024zwA * (_0024aWA.Length - 1)) : (_0024zwA * _0024aWA.Length));
		splinePoints = new CatmullRomPoint[num];
	}

	private void _0024FPb()
	{
		_0024fPb();
		int num = ((!_0024ZwA) ? 1 : 0);
		for (int i = 0; i < _0024aWA.Length - num; i++)
		{
			bool flag = _0024ZwA && i == _0024aWA.Length - 1;
			Vector3 vector = _0024aWA[i];
			Vector3 vector2 = ((!flag) ? _0024aWA[i + 1] : _0024aWA[0]);
			Vector3 vector3;
			if (i != 0)
			{
				vector3 = vector2 - _0024aWA[i - 1];
			}
			else
			{
				vector3 = ((!_0024ZwA) ? (vector2 - vector) : (vector2 - _0024aWA[_0024aWA.Length - 1]));
			}
			Vector3 vector4;
			if (_0024ZwA)
			{
				if (i == _0024aWA.Length - 1)
				{
					vector4 = _0024aWA[(i + 2) % _0024aWA.Length] - vector;
				}
				else
				{
					vector4 = ((i != 0) ? (_0024aWA[(i + 2) % _0024aWA.Length] - vector) : (_0024aWA[i + 2] - vector));
				}
			}
			else
			{
				vector4 = ((i >= _0024aWA.Length - 2) ? (vector2 - vector) : (_0024aWA[(i + 2) % _0024aWA.Length] - vector));
			}
			vector3 *= 0.5f;
			vector4 *= 0.5f;
			float num2 = 1f / (float)_0024zwA;
			if ((i == _0024aWA.Length - 2 && !_0024ZwA) | flag)
			{
				num2 = 1f / (float)(_0024zwA - 1);
			}
			for (int j = 0; j < _0024zwA; j++)
			{
				float num3 = (float)j * num2;
				CatmullRomPoint catmullRomPoint = _0024gPb(vector, vector2, vector3, vector4, num3);
				splinePoints[i * _0024zwA + j] = catmullRomPoint;
			}
		}
		float num4 = 0f;
		for (int k = 0; k < splinePoints.Length - 1; k++)
		{
			num4 += Vector3.Distance(splinePoints[k].position, splinePoints[k + 1].position);
		}
		_0024AWA = num4;
	}

	public static CatmullRomPoint _0024gPb(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1, float _1)
	{
		Vector3 vector = _0024GPb(_1, _1, _1, _1, _1);
		Vector3 vector2 = _0024hPb(_1, _1, _1, _1, _1);
		Vector3 vector3 = _0024HPb(vector2);
		return new CatmullRomPoint(vector, vector2, vector3);
	}

	public static Vector3 _0024GPb(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1, float _1)
	{
		return (2f * _1 * _1 * _1 - 3f * _1 * _1 + 1f) * _1 + (_1 * _1 * _1 - 2f * _1 * _1 + _1) * _1 + (-2f * _1 * _1 * _1 + 3f * _1 * _1) * _1 + (_1 * _1 * _1 - _1 * _1) * _1;
	}

	public static Vector3 _0024hPb(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1, float _1)
	{
		return ((6f * _1 * _1 - 6f * _1) * _1 + (3f * _1 * _1 - 4f * _1 + 1f) * _1 + (-6f * _1 * _1 + 6f * _1) * _1 + (3f * _1 * _1 - 2f * _1) * _1).normalized;
	}

	public static Vector3 _0024HPb(Vector3 _1)
	{
		return Vector3.Cross(_1, Vector3.up).normalized / 2f;
	}
}
