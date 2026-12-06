using System.Runtime.CompilerServices;
using UnityEngine;

public readonly struct MGAIGMMGKLA
{
	[CompilerGenerated]
	private readonly JOAPFHOOMKB ONMIBHLGKEH__BackingField;

	[CompilerGenerated]
	private readonly string FBJJHIIEKIE__BackingField;

	[CompilerGenerated]
	private readonly uint KFKEFDHDNNB__BackingField;

	[CompilerGenerated]
	private readonly Vector3 EKEELAFAIHB__BackingField;

	public JOAPFHOOMKB HPJHGCMDJAB
	{
		[CompilerGenerated]
		get
		{
			return ONMIBHLGKEH__BackingField;
		}
	}

	public string MDLNJHNCODL
	{
		[CompilerGenerated]
		get
		{
			return FBJJHIIEKIE__BackingField;
		}
	}

	public uint DECAHODEMEC
	{
		[CompilerGenerated]
		get
		{
			return KFKEFDHDNNB__BackingField;
		}
	}

	public Vector3 BMPKMJAHGJB
	{
		[CompilerGenerated]
		get
		{
			return EKEELAFAIHB__BackingField;
		}
	}

	public bool FHIOGJLKMNK
	{
		get
		{
			if (HPJHGCMDJAB == JOAPFHOOMKB.Anchor)
			{
				return !string.IsNullOrEmpty(MDLNJHNCODL);
			}
			if (HPJHGCMDJAB == JOAPFHOOMKB.Entity)
			{
				return DECAHODEMEC != 0;
			}
			return true;
		}
	}

	public static MGAIGMMGKLA HOBPOADFJMG(string HOEDPJFKLGP)
	{
		return new MGAIGMMGKLA(JOAPFHOOMKB.Anchor, HOEDPJFKLGP, 0u, Vector3.zero);
	}

	public static MGAIGMMGKLA PHJIPMKGLOB(Vector3 OPADFCOKLIM)
	{
		return new MGAIGMMGKLA(JOAPFHOOMKB.Position, null, 0u, OPADFCOKLIM);
	}

	public static MGAIGMMGKLA EGPOKHLBGIN(uint BELEJMIPJMO)
	{
		return new MGAIGMMGKLA(JOAPFHOOMKB.Entity, null, BELEJMIPJMO, Vector3.zero);
	}

	public static MGAIGMMGKLA NEPGIDBICHN()
	{
		return new MGAIGMMGKLA(JOAPFHOOMKB.Player, null, 0u, Vector3.zero);
	}

	private MGAIGMMGKLA(JOAPFHOOMKB KAAFGNGLFGL, string HOEDPJFKLGP, uint BELEJMIPJMO, Vector3 OPADFCOKLIM)
	{
		ONMIBHLGKEH__BackingField = KAAFGNGLFGL;
		FBJJHIIEKIE__BackingField = HOEDPJFKLGP;
		KFKEFDHDNNB__BackingField = BELEJMIPJMO;
		EKEELAFAIHB__BackingField = OPADFCOKLIM;
	}
}
