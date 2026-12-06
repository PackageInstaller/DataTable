using System;
using System.Collections.Generic;

public class LBECDNHKNPL : PLOPDBJNEOF, FOJPBCHNAHH
{
	private Dictionary<uint, ulong> IEJNFHALMKO = new Dictionary<uint, ulong>(100);

	private Dictionary<uint, ulong> EOCNMJBCEEG = new Dictionary<uint, ulong>(100);

	private Dictionary<uint, ulong> HHCIJENLHPI = new Dictionary<uint, ulong>(100);

	private HashSet<KIFBGHNCLDL> KBPHPECOPCE = new HashSet<KIFBGHNCLDL>();

	public override AAMLGCPGCCG DEEJLMOGKGK
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool HNHHOCEACLC(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		uint num = this.JCCBHEGMGMO((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		DMAIBPDOCDD.JOFCDBFLMNO.AFECDLHAGJI.DHELAPBFPMN(num, out var IMBDBDFDNLH);
		if (this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.FullSight) == 1)
		{
			return true;
		}
		HHCIJENLHPI.TryGetValue(num, out var value);
		return value != 0;
	}

	public new void JNOKAIPICNO(KIFBGHNCLDL BOJGDDBFBII)
	{
		ulong[] array = BOJGDDBFBII.OJDLLPPNELP;
		if (array == null || !KBPHPECOPCE.Contains(BOJGDDBFBII))
		{
			return;
		}
		KBPHPECOPCE.Remove(BOJGDDBFBII);
		for (uint num = 0u; num < array.Length; num++)
		{
			uint key = BOJGDDBFBII.AIDFDIJELGP(num);
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.SightFlagHigh) != 0 && EOCNMJBCEEG.TryGetValue(key, out var value))
			{
				EOCNMJBCEEG.set_Item(key, Math.Max(0uL, value - 1));
			}
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.SightFlagLow) != 0 && IEJNFHALMKO.TryGetValue(key, out var value2))
			{
				IEJNFHALMKO.set_Item(key, Math.Max(0uL, value2 - 1));
			}
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.FullSight) != 0 && HHCIJENLHPI.TryGetValue(key, out var value3))
			{
				HHCIJENLHPI.set_Item(key, Math.Max(0uL, value3 - 1));
			}
		}
	}

	public new void BNKNFMMGPKK(KIFBGHNCLDL BOJGDDBFBII)
	{
		ulong[] array = BOJGDDBFBII.OJDLLPPNELP;
		if (array == null || KBPHPECOPCE.Contains(BOJGDDBFBII))
		{
			return;
		}
		KBPHPECOPCE.Add(BOJGDDBFBII);
		for (uint num = 0u; num < array.Length; num++)
		{
			uint key = BOJGDDBFBII.AIDFDIJELGP(num);
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.SightFlagHigh) != 0)
			{
				if (EOCNMJBCEEG.TryGetValue(key, out var value))
				{
					EOCNMJBCEEG.set_Item(key, Math.Max(0uL, value + 1));
				}
				else
				{
					EOCNMJBCEEG.Add(key, 1uL);
				}
			}
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.SightFlagLow) != 0)
			{
				if (IEJNFHALMKO.TryGetValue(key, out var value2))
				{
					IEJNFHALMKO.set_Item(key, Math.Max(0uL, value2 + 1));
				}
				else
				{
					IEJNFHALMKO.Add(key, 1uL);
				}
			}
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.FullSight) != 0)
			{
				if (HHCIJENLHPI.TryGetValue(key, out var value3))
				{
					HHCIJENLHPI.set_Item(key, Math.Max(0uL, value3 + 1));
				}
				else
				{
					HHCIJENLHPI.Add(key, 1uL);
				}
			}
		}
	}

	public bool IDGKCPCCEFO(uint MDLJCPCEJCM, uint JNMGEKPDOCF, int JJDBINEHHEK)
	{
		uint num = this.JCCBHEGMGMO((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		DMAIBPDOCDD.JOFCDBFLMNO.AFECDLHAGJI.DHELAPBFPMN(num, out var IMBDBDFDNLH);
		int num2 = (int)this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.HighLand);
		if (num2 > JJDBINEHHEK)
		{
			return true;
		}
		if (HNHHOCEACLC(MDLJCPCEJCM, JNMGEKPDOCF))
		{
			return true;
		}
		if (num2 != JJDBINEHHEK)
		{
			return false;
		}
		if (this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.SightFlagHigh) == 1)
		{
			return true;
		}
		EOCNMJBCEEG.TryGetValue(num, out var value);
		return value != 0;
	}

	public bool DCPJFGMFMNB(uint MDLJCPCEJCM, uint JNMGEKPDOCF, int JJDBINEHHEK)
	{
		uint num = this.JCCBHEGMGMO((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		DMAIBPDOCDD.JOFCDBFLMNO.AFECDLHAGJI.DHELAPBFPMN(num, out var IMBDBDFDNLH);
		if (HNHHOCEACLC(MDLJCPCEJCM, JNMGEKPDOCF))
		{
			return true;
		}
		if (this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.HighLand) != (uint)JJDBINEHHEK)
		{
			return false;
		}
		if (this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.SightFlagLow) == 1)
		{
			return true;
		}
		IEJNFHALMKO.TryGetValue(num, out var value);
		return value != 0;
	}

	public override void NNMFJHDJDNC()
	{
		EOCNMJBCEEG.Clear();
		IEJNFHALMKO.Clear();
		HHCIJENLHPI.Clear();
		KBPHPECOPCE.Clear();
	}
}
