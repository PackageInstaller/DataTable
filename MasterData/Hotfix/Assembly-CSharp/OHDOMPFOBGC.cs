using System.Collections.Generic;

public class OHDOMPFOBGC : PENCEDNKCJF, FOJPBCHNAHH
{
	public HashSet<uint> ELCIKPNPCGK = new HashSet<uint>();

	public override AAMLGCPGCCG DEEJLMOGKGK
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public void JNOKAIPICNO(KIFBGHNCLDL BOJGDDBFBII)
	{
		if (BOJGDDBFBII.AHMCCOJIFHM == null || BOJGDDBFBII.AHMCCOJIFHM.AEALHBNDCJL != HCCDCKNOLEH.MGNOKAMHBEC.Grass)
		{
			return;
		}
		ulong[] array = BOJGDDBFBII.EIHJHOPFIBL;
		if (array != null)
		{
			for (uint num = 0u; num < array.Length; num++)
			{
				uint item = BOJGDDBFBII.OJFFKBHGLHO(num);
				ELCIKPNPCGK.Remove(item);
			}
		}
		FNKFHMCMGGJ();
	}

	public void BNKNFMMGPKK(KIFBGHNCLDL BOJGDDBFBII)
	{
		if (BOJGDDBFBII.AHMCCOJIFHM == null || BOJGDDBFBII.AHMCCOJIFHM.AEALHBNDCJL != HCCDCKNOLEH.MGNOKAMHBEC.Grass)
		{
			return;
		}
		KBCCFPEPHBO.MEKONCAOKFG(BOJGDDBFBII.BLBAOLKJKLI.BGHNGDJOPPC);
		ulong[] array = BOJGDDBFBII.EIHJHOPFIBL;
		if (array != null)
		{
			for (uint num = 0u; num < array.Length; num++)
			{
				uint item = BOJGDDBFBII.OJFFKBHGLHO(num);
				if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.GrassLand) != 0)
				{
					ELCIKPNPCGK.Add(item);
				}
			}
		}
		FNKFHMCMGGJ();
	}

	public bool GMJGLEJPPKH(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		uint item = this.ENMFGFLFNMM(MDLJCPCEJCM, DMDHHKAKIGL);
		return ELCIKPNPCGK.Contains(item);
	}

	public override void NNMFJHDJDNC()
	{
		ELCIKPNPCGK?.Clear();
	}
}
