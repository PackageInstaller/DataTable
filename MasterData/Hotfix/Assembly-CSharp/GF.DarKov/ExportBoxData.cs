using System;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
public struct ExportBoxData
{
	public int id;

	public int surfaceType;

	public float[] d;

	public Vector3 Position => new Vector3(d[0], d[1], d[2]);

	public Quaternion Rotation => IPCOMGMNIIL.BEJFCNHFLDE(new Quaternion(d[3], d[4], d[5], d[6]));

	public Vector3 Size => new Vector3(d[7], d[8], d[9]);
}
