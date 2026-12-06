using System.Runtime.CompilerServices;
using UnityEngine;

public class GLIINMBDFHA
{
	public readonly EKCFANBOHEA MOBOMJOGPIK;

	public readonly NCNLJOAEJGK IOFMEMLHHPC;

	public readonly NCNLJOAEJGK OOLAJGDDLJA;

	[CompilerGenerated]
	private bool KKLOOEIJNJJ__BackingField;

	[CompilerGenerated]
	private Vector3 FKBGBPPKDNE__BackingField;

	[CompilerGenerated]
	private Vector3 BIBPACJDPNN__BackingField;

	[CompilerGenerated]
	private Vector3 NBLKPCDMGBD__BackingField;

	public bool AIEFNGJIHOA
	{
		[CompilerGenerated]
		get
		{
			return KKLOOEIJNJJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKLOOEIJNJJ__BackingField = value;
		}
	}

	public Vector3 EMIPJPODKKC
	{
		[CompilerGenerated]
		get
		{
			return FKBGBPPKDNE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FKBGBPPKDNE__BackingField = value;
		}
	}

	public Vector3 PGBPKIDOLAC
	{
		[CompilerGenerated]
		get
		{
			return BIBPACJDPNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BIBPACJDPNN__BackingField = value;
		}
	}

	public Vector3 FIBDDINBFMG
	{
		[CompilerGenerated]
		get
		{
			return NBLKPCDMGBD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NBLKPCDMGBD__BackingField = value;
		}
	}

	public void HOCBLFNGGFG(Vector3 NCFIDNMKBBL, Vector3 OHCPOPJBIFG)
	{
		FIBDDINBFMG = Vector3.Normalize(IOFMEMLHHPC.DNDDFBCEICN - OOLAJGDDLJA.DNDDFBCEICN);
		AIEFNGJIHOA = !GLOHNDDICHG.MGIJANNADOK(FIBDDINBFMG, OHCPOPJBIFG);
		PGBPKIDOLAC = OHCPOPJBIFG;
		EMIPJPODKKC = NCFIDNMKBBL;
	}

	public GLIINMBDFHA(NCNLJOAEJGK AIIIIMGLHGH, NCNLJOAEJGK LFNKFBAPPOE, EKCFANBOHEA FGKOBABLIJG)
	{
		MOBOMJOGPIK = FGKOBABLIJG;
		IOFMEMLHHPC = AIIIIMGLHGH;
		OOLAJGDDLJA = LFNKFBAPPOE;
	}
}
