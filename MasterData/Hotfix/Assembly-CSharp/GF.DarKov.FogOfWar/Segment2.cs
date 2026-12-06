using System;
using UnityEngine;

namespace GF.DarKov.FogOfWar;

[Serializable]
public struct Segment2
{
	public Vector2 A;

	public Vector2 B;

	public int SegmentId;

	public byte Flags;

	public bool Enabled => (Flags & 1) != 0;

	public AABB2 Bounds
	{
		get
		{
			Vector2 aHODKMPDNEP = Vector2.Min(A, B);
			Vector2 hIDMHKCBMGC = Vector2.Max(A, B);
			return new AABB2(aHODKMPDNEP, hIDMHKCBMGC);
		}
	}
}
