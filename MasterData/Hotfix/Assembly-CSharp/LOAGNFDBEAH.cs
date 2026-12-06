using System.Collections.Generic;

public class LOAGNFDBEAH : PENCEDNKCJF, FOJPBCHNAHH
{
	private Dictionary<uint, uint> HNNFNPDJLJM = new Dictionary<uint, uint>(500);

	private Dictionary<uint, FFNNBOMJJOO> EONDEHJGCCE = new Dictionary<uint, FFNNBOMJJOO>(20);

	private HashSet<KIFBGHNCLDL> KBPHPECOPCE = new HashSet<KIFBGHNCLDL>();

	public HashSet<uint> ELCIKPNPCGK = new HashSet<uint>();

	public override AAMLGCPGCCG DEEJLMOGKGK => AAMLGCPGCCG.DzGrassLayer;

	public bool FGEEOABMPJP(uint IHCHOJFOAAJ, out FFNNBOMJJOO MOOIAKONNFG)
	{
		return EONDEHJGCCE.TryGetValue(IHCHOJFOAAJ, out MOOIAKONNFG);
	}

	public LOAGNFDBEAH()
	{
		MEIGKFFGNAO.IIOALGOGCPC.BKLNOBHICGJ(OHFGNBGEAIL);
		MEIGKFFGNAO.KKIOGKHCGII.BKLNOBHICGJ(KKIOGKHCGII);
	}

	public bool GMJGLEJPPKH(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		uint item = this.ENMFGFLFNMM(MDLJCPCEJCM, DMDHHKAKIGL);
		return ELCIKPNPCGK.Contains(item);
	}

	public override void NNMFJHDJDNC()
	{
		HNNFNPDJLJM?.Clear();
		EONDEHJGCCE?.Clear();
		ELCIKPNPCGK?.Clear();
	}

	private void OHFGNBGEAIL(uint OAGECLBGIHB)
	{
		if (EONDEHJGCCE.TryGetValue(OAGECLBGIHB, out var value))
		{
			value.KMCODHDGCKJ();
		}
	}

	public bool CIBKMIOIJED(uint MNJLMHPEONC, out uint OAGECLBGIHB)
	{
		if (!HNNFNPDJLJM.TryGetValue(MNJLMHPEONC, out var value))
		{
			OAGECLBGIHB = 0u;
			return false;
		}
		if ((value & 1) == 0)
		{
			OAGECLBGIHB = 0u;
			return false;
		}
		OAGECLBGIHB = value >> 1;
		return true;
	}

	public bool ENAACEAGMPF(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		uint iHCHOJFOAAJ = this.JCCBHEGMGMO(MDLJCPCEJCM, DMDHHKAKIGL);
		return ENAACEAGMPF(iHCHOJFOAAJ);
	}

	protected override void OONPKLNIDAK()
	{
		MEIGKFFGNAO.IIOALGOGCPC.MODICEEOPPK(OHFGNBGEAIL);
		MEIGKFFGNAO.KKIOGKHCGII.MODICEEOPPK(KKIOGKHCGII);
		base.OONPKLNIDAK();
	}

	public void BNKNFMMGPKK(KIFBGHNCLDL BOJGDDBFBII)
	{
		if (BOJGDDBFBII.AHMCCOJIFHM == null || BOJGDDBFBII.AHMCCOJIFHM.AEALHBNDCJL != HCCDCKNOLEH.MGNOKAMHBEC.Grass)
		{
			return;
		}
		uint num = KBCCFPEPHBO.MEKONCAOKFG(BOJGDDBFBII.BLBAOLKJKLI.BGHNGDJOPPC);
		FFNNBOMJJOO value = null;
		if (!EONDEHJGCCE.TryGetValue(num, out value))
		{
			value = new FFNNBOMJJOO(num);
			EONDEHJGCCE.Add(num, value);
		}
		ulong[] array = BOJGDDBFBII.EIHJHOPFIBL;
		if (array != null)
		{
			for (uint num2 = 0u; num2 < array.Length; num2++)
			{
				uint num3 = BOJGDDBFBII.OJFFKBHGLHO(num2);
				if (this.LHMLJGCBMMK(array[num2], BCHEKAFGDPE.GrassLand) != 0)
				{
					value.HHBNNDILKHK(this.DHGHAMPABEI(num3));
					ELCIKPNPCGK.Add(num3);
				}
			}
		}
		ulong[] array2 = BOJGDDBFBII.OJDLLPPNELP;
		if (array2 == null || KBPHPECOPCE.Contains(BOJGDDBFBII))
		{
			return;
		}
		KBPHPECOPCE.Add(BOJGDDBFBII);
		for (uint num4 = 0u; num4 < array2.Length; num4++)
		{
			uint key = BOJGDDBFBII.AIDFDIJELGP(num4);
			if (this.LHMLJGCBMMK(array2[num4], BCHEKAFGDPE.GrassLand) != 0)
			{
				if (HNNFNPDJLJM.TryGetValue(key, out var value2))
				{
					HNNFNPDJLJM.set_Item(key, (num << 1) | value2);
				}
				else
				{
					HNNFNPDJLJM.Add(key, (num << 1) | 1);
				}
			}
		}
		FNKFHMCMGGJ();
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
				ELCIKPNPCGK.Remove(BOJGDDBFBII.OJFFKBHGLHO(num));
			}
		}
		ulong[] array2 = BOJGDDBFBII.OJDLLPPNELP;
		if (array2 == null)
		{
			return;
		}
		uint key = KBCCFPEPHBO.MEKONCAOKFG(BOJGDDBFBII.BLBAOLKJKLI.BGHNGDJOPPC);
		FFNNBOMJJOO value = null;
		if (!EONDEHJGCCE.TryGetValue(key, out value))
		{
			return;
		}
		EONDEHJGCCE.Remove(key);
		value.KLJMEIAFOCJ();
		if (!KBPHPECOPCE.Contains(BOJGDDBFBII))
		{
			return;
		}
		KBPHPECOPCE.Remove(BOJGDDBFBII);
		for (uint num2 = 0u; num2 < array2.Length; num2++)
		{
			uint key2 = BOJGDDBFBII.AIDFDIJELGP(num2);
			if (this.LHMLJGCBMMK(array2[num2], BCHEKAFGDPE.GrassLand) != 0)
			{
				HNNFNPDJLJM.Remove(key2);
			}
		}
		FNKFHMCMGGJ();
	}

	private void KKIOGKHCGII(uint OAGECLBGIHB, uint BKCKLIKMNFI)
	{
		if (EONDEHJGCCE.TryGetValue(OAGECLBGIHB, out var value))
		{
			value.MJLIBGLOECK(BKCKLIKMNFI);
		}
	}

	public bool ENAACEAGMPF(uint IHCHOJFOAAJ)
	{
		if (HNNFNPDJLJM.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return (value & 1) != 0;
		}
		return false;
	}
}
