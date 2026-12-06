using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal abstract class IEGHKLKDCJD
{
	private BFCFKANNMAA[] FDIEKLICBPK = Array.Empty<BFCFKANNMAA>();

	[CompilerGenerated]
	private long KOGBBBOOAGI__BackingField = 1L;

	public long LOJJJJDGOKB
	{
		[CompilerGenerated]
		get
		{
			return KOGBBBOOAGI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KOGBBBOOAGI__BackingField = value;
		}
	}

	public IReadOnlyList<BFCFKANNMAA> CGEIPFNNNGC => FDIEKLICBPK;

	public void KHHAIAPMDAF(OMAMJJNBPBC PJANIOEBMFA, long CGPDPNMJNGG)
	{
		if (PJANIOEBMFA == null)
		{
			throw new ArgumentNullException("projection");
		}
		List<BFCFKANNMAA> list = new List<BFCFKANNMAA>();
		for (int i = 0; i < PJANIOEBMFA.CGEIPFNNNGC.Count; i++)
		{
			BFCFKANNMAA bFCFKANNMAA = PJANIOEBMFA.CGEIPFNNNGC.get_Item(i);
			if (bFCFKANNMAA != null && BJBCDOALOAE(bFCFKANNMAA.KEKELANMDNA))
			{
				list.Add(bFCFKANNMAA);
			}
		}
		FDIEKLICBPK = list.ToArray();
		LOJJJJDGOKB = CGPDPNMJNGG;
	}

	public void LAIPCIAOGNG(OMAMJJNBPBC PJANIOEBMFA, IReadOnlyList<ALMNMNOGBOG> EHOPELNFNEA, long CGPDPNMJNGG)
	{
		if (PJANIOEBMFA == null)
		{
			throw new ArgumentNullException("projection");
		}
		HashSet<ALMNMNOGBOG> hashSet = null;
		for (int i = 0; i < EHOPELNFNEA.Count; i++)
		{
			if (BJBCDOALOAE(EHOPELNFNEA.get_Item(i)))
			{
				if (hashSet == null)
				{
					hashSet = new HashSet<ALMNMNOGBOG>();
				}
				hashSet.Add(EHOPELNFNEA.get_Item(i));
			}
		}
		if (hashSet == null)
		{
			return;
		}
		List<BFCFKANNMAA> list = new List<BFCFKANNMAA>(FDIEKLICBPK.Length + hashSet.Count);
		for (int j = 0; j < FDIEKLICBPK.Length; j++)
		{
			if (!hashSet.Contains(FDIEKLICBPK[j].KEKELANMDNA))
			{
				list.Add(FDIEKLICBPK[j]);
			}
		}
		for (int k = 0; k < PJANIOEBMFA.CGEIPFNNNGC.Count; k++)
		{
			BFCFKANNMAA bFCFKANNMAA = PJANIOEBMFA.CGEIPFNNNGC.get_Item(k);
			if (bFCFKANNMAA != null && bFCFKANNMAA.LHAPGCHAHPP && hashSet.Contains(bFCFKANNMAA.KEKELANMDNA))
			{
				list.Add(bFCFKANNMAA);
			}
		}
		list.Sort((BFCFKANNMAA left, BFCFKANNMAA right) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000b: Stack underflow*/+ /*Error near IL_000b: Stack underflow*/;
			/*Error near IL_000b: Unknown opcode: 0xB2*/;
		});
		FDIEKLICBPK = list.ToArray();
		LOJJJJDGOKB = CGPDPNMJNGG;
	}

	public void GGMBBFPLMHH(long CGPDPNMJNGG)
	{
		FDIEKLICBPK = Array.Empty<BFCFKANNMAA>();
		LOJJJJDGOKB = CGPDPNMJNGG;
	}

	public void DJKOIEHIJBO(long CGPDPNMJNGG)
	{
		LOJJJJDGOKB = CGPDPNMJNGG;
	}

	public abstract bool BJBCDOALOAE(ALMNMNOGBOG IJFEJPCDBKJ);
}
