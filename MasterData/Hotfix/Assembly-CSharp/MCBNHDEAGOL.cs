using System;
using UnityEngine;

public static class MCBNHDEAGOL
{
	public static Bounds FJCDIFFNDPK(this Bounds ALFCDDFNDGI, float KJPONPJAMFI)
	{
		float f = KJPONPJAMFI * ((float)Math.PI / 180f);
		float x = Mathf.Abs(ALFCDDFNDGI.size.x * Mathf.Cos(f)) + Mathf.Abs(ALFCDDFNDGI.size.z * Mathf.Sin(f));
		float z = Mathf.Abs(ALFCDDFNDGI.size.x * Mathf.Sin(f)) + Mathf.Abs(ALFCDDFNDGI.size.z * Mathf.Cos(f));
		return new Bounds(ALFCDDFNDGI.center, new Vector3(x, ALFCDDFNDGI.size.y, z));
	}
}
