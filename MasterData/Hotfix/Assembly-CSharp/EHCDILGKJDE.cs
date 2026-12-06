using System.Runtime.CompilerServices;
using UnityEngine;

public readonly struct EHCDILGKJDE
{
	[CompilerGenerated]
	private readonly JOAPFHOOMKB ONMIBHLGKEH__BackingField;

	[CompilerGenerated]
	private readonly Vector3 CFGBNKJCLPD__BackingField;

	[CompilerGenerated]
	private readonly Transform CPLAIFCMEEH__BackingField;

	[CompilerGenerated]
	private readonly uint KFKEFDHDNNB__BackingField;

	public JOAPFHOOMKB HPJHGCMDJAB
	{
		[CompilerGenerated]
		get
		{
			return ONMIBHLGKEH__BackingField;
		}
	}

	public Vector3 KCMEGAFMJGO
	{
		[CompilerGenerated]
		get
		{
			return CFGBNKJCLPD__BackingField;
		}
	}

	public Transform BIJDNGKHKAP
	{
		[CompilerGenerated]
		get
		{
			return CPLAIFCMEEH__BackingField;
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

	public bool MIKILPPDFAO
	{
		get
		{
			if (HPJHGCMDJAB == JOAPFHOOMKB.Entity || HPJHGCMDJAB == JOAPFHOOMKB.Player)
			{
				return true;
			}
			return (object)BIJDNGKHKAP != null;
		}
	}

	internal EHCDILGKJDE(JOAPFHOOMKB KAAFGNGLFGL, Vector3 PLBJLNMMDCI, Transform PAHPBBBPIBC, uint BELEJMIPJMO)
	{
		ONMIBHLGKEH__BackingField = KAAFGNGLFGL;
		CFGBNKJCLPD__BackingField = PLBJLNMMDCI;
		CPLAIFCMEEH__BackingField = PAHPBBBPIBC;
		KFKEFDHDNNB__BackingField = BELEJMIPJMO;
	}

	public static EHCDILGKJDE JKFGLOJIBDF(Vector3 PLBJLNMMDCI)
	{
		return new EHCDILGKJDE(JOAPFHOOMKB.Position, PLBJLNMMDCI, null, 0u);
	}
}
