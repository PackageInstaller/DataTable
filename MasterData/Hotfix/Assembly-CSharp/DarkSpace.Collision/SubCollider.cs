using System;
using UnityEngine;

namespace DarkSpace.Collision;

[Serializable]
public class SubCollider
{
	public FFKDPHHKPKL type;

	public Vector3 center;

	public Vector3 size = Vector3.one;

	public float radius
	{
		get
		{
			return size.x;
		}
		set
		{
			size.x = value;
		}
	}

	internal bool dirty { get; set; }

	private void EFNKABBDJLN()
	{
		dirty = true;
	}

	internal void DELMMLOKBCI(Collider KILFPECINGN)
	{
		if (!(KILFPECINGN == null))
		{
			if (KILFPECINGN is BoxCollider)
			{
				type = FFKDPHHKPKL.Cube;
				center = (KILFPECINGN as BoxCollider).center;
				size = (KILFPECINGN as BoxCollider).size;
			}
			else if (KILFPECINGN is SphereCollider)
			{
				type = FFKDPHHKPKL.Sphere;
				center = (KILFPECINGN as SphereCollider).center;
				size = Vector3.right * (KILFPECINGN as SphereCollider).radius;
			}
			EFNKABBDJLN();
		}
	}
}
