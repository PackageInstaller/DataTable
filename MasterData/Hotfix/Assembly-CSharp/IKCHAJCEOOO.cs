using System.Runtime.CompilerServices;
using UnityEngine;

public struct IKCHAJCEOOO
{
	public enum ILNCIEAIMOH
	{
		Role,
		Point
	}

	[CompilerGenerated]
	private ILNCIEAIMOH GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private FOLIEOFGDCF MEEEKINOOJL__BackingField;

	[CompilerGenerated]
	private LKPBLGBPFFJ IGBBGBENDHI__BackingField;

	[CompilerGenerated]
	private Vector3 DMHCGPLFIPH__BackingField;

	[CompilerGenerated]
	private long PIACFMJBPNO__BackingField;

	public ILNCIEAIMOH NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public FOLIEOFGDCF MEPGNAHLAMK
	{
		[CompilerGenerated]
		get
		{
			return MEEEKINOOJL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MEEEKINOOJL__BackingField = value;
		}
	}

	public LKPBLGBPFFJ CJGFCKGHJON
	{
		[CompilerGenerated]
		get
		{
			return IGBBGBENDHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGBBGBENDHI__BackingField = value;
		}
	}

	public Vector3 JBHCKKDDAOO
	{
		[CompilerGenerated]
		get
		{
			return DMHCGPLFIPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMHCGPLFIPH__BackingField = value;
		}
	}

	public long EKOGLCCPAPK
	{
		[CompilerGenerated]
		get
		{
			return PIACFMJBPNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIACFMJBPNO__BackingField = value;
		}
	}

	public IKCHAJCEOOO(Vector3 PLBJLNMMDCI)
	{
		JBHCKKDDAOO = PLBJLNMMDCI;
		NLCEOGLCJCH = ILNCIEAIMOH.Point;
		MEPGNAHLAMK = null;
		CJGFCKGHJON = null;
		EKOGLCCPAPK = 0L;
	}

	public bool AANOMJOAADJ(IKCHAJCEOOO BPNAMLNEDMJ)
	{
		if (NLCEOGLCJCH != BPNAMLNEDMJ.NLCEOGLCJCH)
		{
			return false;
		}
		switch (NLCEOGLCJCH)
		{
		case ILNCIEAIMOH.Point:
			return JBHCKKDDAOO.Equals(BPNAMLNEDMJ.JBHCKKDDAOO);
		case ILNCIEAIMOH.Role:
			if (MEPGNAHLAMK.GPNEDNDNELJ == BPNAMLNEDMJ.MEPGNAHLAMK.GPNEDNDNELJ)
			{
				return EKOGLCCPAPK == BPNAMLNEDMJ.EKOGLCCPAPK;
			}
			return false;
		default:
			return false;
		}
	}

	public IKCHAJCEOOO(FOLIEOFGDCF IOJPEFJHEJM, long CJJKMPMJOGB = 0L)
	{
		NLCEOGLCJCH = ILNCIEAIMOH.Role;
		JBHCKKDDAOO = IOJPEFJHEJM.JILALONNJLE.BMPKMJAHGJB;
		MEPGNAHLAMK = IOJPEFJHEJM;
		CJGFCKGHJON = new LKPBLGBPFFJ(IOJPEFJHEJM, CJJKMPMJOGB);
		EKOGLCCPAPK = CJJKMPMJOGB;
		MEDMPJEBAFC();
	}

	public void MEDMPJEBAFC()
	{
		if (EKOGLCCPAPK != 0L)
		{
			GIINKEMJOJA gIINKEMJOJA = MEPGNAHLAMK.LJLHJLABMOC(EKOGLCCPAPK);
			if (gIINKEMJOJA != null)
			{
				JBHCKKDDAOO = gIINKEMJOJA.KANGBKKPBOB().BMPKMJAHGJB;
			}
		}
	}
}
