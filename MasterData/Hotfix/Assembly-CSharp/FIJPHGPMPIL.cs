using System.Runtime.CompilerServices;
using UnityEngine;

public struct FIJPHGPMPIL
{
	[CompilerGenerated]
	private readonly uint EJPPCOLOMLN__BackingField;

	[CompilerGenerated]
	private readonly uint FDIIDELNOBB__BackingField;

	public uint IGGCGCNCHBD
	{
		[CompilerGenerated]
		get
		{
			return EJPPCOLOMLN__BackingField;
		}
	}

	public uint HDHPJINHOMO
	{
		[CompilerGenerated]
		get
		{
			return FDIIDELNOBB__BackingField;
		}
	}

	public bool CHBHOPHEGHL => IGGCGCNCHBD >= HDHPJINHOMO;

	public FIJPHGPMPIL(uint GPBFNMIBNGM, uint GEHEJEKGCGI)
	{
		EJPPCOLOMLN__BackingField = GPBFNMIBNGM;
		FDIIDELNOBB__BackingField = (uint)Mathf.Max(1f, GEHEJEKGCGI);
	}
}
