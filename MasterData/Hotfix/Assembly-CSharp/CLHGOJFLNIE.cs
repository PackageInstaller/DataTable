using System.Runtime.CompilerServices;
using UnityEngine;

public struct CLHGOJFLNIE
{
	public Vector3 NLNIOFKGBOH;

	public Vector3? KKGEHCPMFDC;

	[CompilerGenerated]
	private Vector3 JMKELHGAGHE__BackingField;

	[CompilerGenerated]
	private int JGJNKKMBDIL__BackingField;

	public Vector3 EPAKOPAEEKK
	{
		[CompilerGenerated]
		get
		{
			return JMKELHGAGHE__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			JMKELHGAGHE__BackingField = value;
		}
	}

	public int JBKOCGAADFA
	{
		[CompilerGenerated]
		get
		{
			return JGJNKKMBDIL__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			JGJNKKMBDIL__BackingField = value;
		}
	}

	public Vector3 BBOIPMGDLCG
	{
		get
		{
			Vector3 vector = new Vector3(NLNIOFKGBOH.x, 0f, NLNIOFKGBOH.z);
			float magnitude = vector.magnitude;
			if (!(magnitude > 0f))
			{
				return Vector3.zero;
			}
			return vector / magnitude;
		}
	}

	public bool LCLMMGJADCG(int PMPFKPHJBBP)
	{
		if (JBKOCGAADFA >= PMPFKPHJBBP - 1 && JBKOCGAADFA <= PMPFKPHJBBP && LAAJGIMJFAC.KHJMECKLPGG(EPAKOPAEEKK))
		{
			return LAAJGIMJFAC.HCDJGOPBEKF(NLNIOFKGBOH);
		}
		return false;
	}
}
