using CommonFrameWork;
using UnityEngine;

public class JFMLPLDMEEB : GMGEMDBJHBG
{
	public DALANANJKPD CNFBCGDDJPI;

	protected override bool GMGDHOOCDEN()
	{
		return Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(CNFBCGDDJPI.IHCHOJFOAAJ, 0u);
	}

	protected override bool HPEKGOLDKMC()
	{
		GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
		if (MGOMLMNJBOA() && PlayerPrefs.GetInt(DIOJNKKBDNB()) != 1)
		{
			PlayerPrefs.SetInt(DIOJNKKBDNB(), 1);
			AMJLOGNJABH?.SetInteger("Lock", 1);
			OKKKBEKNCMN.text = NJLJGIPKOMP.DPNHHMCGAOC(KEBMMDLKJJG);
			return true;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < FEAGEMNHLIM)
		{
			AMJLOGNJABH?.SetInteger("Lock", 2);
		}
		else if (num >= FEAGEMNHLIM && num <= KEBMMDLKJJG)
		{
			AMJLOGNJABH?.SetInteger("Lock", 0);
		}
		else
		{
			AMJLOGNJABH?.SetInteger("Lock", 3);
		}
		OKKKBEKNCMN.text = NJLJGIPKOMP.DPNHHMCGAOC(KEBMMDLKJJG);
		return false;
	}

	protected override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
	{
		NJLJGIPKOMP.DGCBFFDIDHM(LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(CNFBCGDDJPI.DJLAMPPNPGE[0]).JCBIJCJMMHJ, out FEAGEMNHLIM, out KEBMMDLKJJG);
	}

	public JFMLPLDMEEB(uint IHCHOJFOAAJ)
		: base(IHCHOJFOAAJ)
	{
		CNFBCGDDJPI = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BLFOEJILJML.IMBDBDFDNLH);
	}
}
