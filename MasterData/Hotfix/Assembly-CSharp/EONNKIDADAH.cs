using UnityEngine;

public class EONNKIDADAH : GMGEMDBJHBG
{
	public EONNKIDADAH(uint IHCHOJFOAAJ)
		: base(IHCHOJFOAAJ)
	{
	}

	protected override bool HPEKGOLDKMC()
	{
		if (MGOMLMNJBOA() && PlayerPrefs.GetInt(DIOJNKKBDNB()) != 1)
		{
			PlayerPrefs.SetInt(DIOJNKKBDNB(), 1);
			AMJLOGNJABH?.SetInteger("Lock", 1);
			return true;
		}
		GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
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
		return false;
	}
}
