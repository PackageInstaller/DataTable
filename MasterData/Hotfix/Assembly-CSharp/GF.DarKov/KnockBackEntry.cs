using System;

namespace GF.DarKov;

[Serializable]
public class KnockBackEntry
{
	public string Tag;

	public float KnockDistance = 6f;

	public float Radius = 6f;

	public float ApexHeight = 2f;

	public float FallGravityScale = 2f;
}
