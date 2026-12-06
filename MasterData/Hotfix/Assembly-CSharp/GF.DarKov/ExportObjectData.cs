using System;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
public struct ExportObjectData
{
	public float[] d;

	public int cellX;

	public int cellY;

	public int cellZ;

	public ExportBoxData[] boxes;

	public Vector3 Position => new Vector3(d[0], d[1], d[2]);

	public Quaternion Rotation => IPCOMGMNIIL.BEJFCNHFLDE(new Quaternion(d[3], d[4], d[5], d[6]));
}
