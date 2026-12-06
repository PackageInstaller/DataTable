using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class OMAMJJNBPBC
{
	private readonly BFCFKANNMAA[] FDIEKLICBPK;

	private readonly Dictionary<ALMNMNOGBOG, BFCFKANNMAA> EGGAIAKCJFC;

	private readonly Dictionary<OEMMKKMNBFF, BFCFKANNMAA[]> MJGDHMKMEHI;

	[CompilerGenerated]
	private readonly long KOGBBBOOAGI__BackingField;

	[CompilerGenerated]
	private readonly bool FLMDPDGLHGC__BackingField;

	[CompilerGenerated]
	private readonly uint KODOCKONOPD__BackingField;

	[CompilerGenerated]
	private readonly bool MHBGBDMBIFI__BackingField;

	[CompilerGenerated]
	private readonly bool IHNJLHBAEOG__BackingField;

	[CompilerGenerated]
	private readonly int MIKNMFAEJOJ__BackingField;

	public long LOJJJJDGOKB
	{
		[CompilerGenerated]
		get
		{
			return KOGBBBOOAGI__BackingField;
		}
	}

	public bool COEJDPICPHN
	{
		[CompilerGenerated]
		get
		{
			return FLMDPDGLHGC__BackingField;
		}
	}

	public uint FDINEFJJAFO
	{
		[CompilerGenerated]
		get
		{
			return KODOCKONOPD__BackingField;
		}
	}

	public bool HNCGCILCGNF
	{
		[CompilerGenerated]
		get
		{
			return MHBGBDMBIFI__BackingField;
		}
	}

	public bool OMNAFNJIDLD
	{
		[CompilerGenerated]
		get
		{
			return IHNJLHBAEOG__BackingField;
		}
	}

	public int PJMCOAELPMC
	{
		[CompilerGenerated]
		get
		{
			return MIKNMFAEJOJ__BackingField;
		}
	}

	public IReadOnlyList<BFCFKANNMAA> CGEIPFNNNGC => FDIEKLICBPK;

	public OMAMJJNBPBC LMIJFOAANCG(long CGPDPNMJNGG, bool AKNCLIAODDB, uint HDNJPFBLHDG, bool GCKHPLFNGBA, bool IFLCPHFAFIF, int HNGOLFFANKC)
	{
		if (LOJJJJDGOKB == CGPDPNMJNGG && COEJDPICPHN == AKNCLIAODDB && FDINEFJJAFO == HDNJPFBLHDG && HNCGCILCGNF == GCKHPLFNGBA && OMNAFNJIDLD == IFLCPHFAFIF && PJMCOAELPMC == HNGOLFFANKC)
		{
			return this;
		}
		return new OMAMJJNBPBC(this, CGPDPNMJNGG, AKNCLIAODDB, HDNJPFBLHDG, GCKHPLFNGBA, IFLCPHFAFIF, HNGOLFFANKC);
	}

	public bool GCJLLKLOLJH(int BGDOLMNJGOA, out CMJBPEFDOOH JFAPFGPBLIB)
	{
		if (NGHAKBKGOLE(new ALMNMNOGBOG(OEMMKKMNBFF.Weapon, BGDOLMNJGOA, 0), out var LIIAEDJDEMG) && LIIAEDJDEMG.FHLKDIACLAG && LIIAEDJDEMG.BBIPLPPPFFN.HPJHGCMDJAB == NENAPOBBMCO.Weapon)
		{
			JFAPFGPBLIB = LIIAEDJDEMG.BBIPLPPPFFN;
			return true;
		}
		JFAPFGPBLIB = null;
		return false;
	}

	private OMAMJJNBPBC(OMAMJJNBPBC IMJEPJKHLDA, long CGPDPNMJNGG, bool AKNCLIAODDB, uint HDNJPFBLHDG, bool GCKHPLFNGBA, bool IFLCPHFAFIF, int HNGOLFFANKC)
	{
		KOGBBBOOAGI__BackingField = CGPDPNMJNGG;
		FLMDPDGLHGC__BackingField = AKNCLIAODDB;
		KODOCKONOPD__BackingField = HDNJPFBLHDG;
		MHBGBDMBIFI__BackingField = GCKHPLFNGBA;
		IHNJLHBAEOG__BackingField = IFLCPHFAFIF;
		MIKNMFAEJOJ__BackingField = HNGOLFFANKC;
		FDIEKLICBPK = IMJEPJKHLDA.FDIEKLICBPK;
		EGGAIAKCJFC = IMJEPJKHLDA.EGGAIAKCJFC;
		MJGDHMKMEHI = IMJEPJKHLDA.MJGDHMKMEHI;
	}

	public bool NGHAKBKGOLE(ALMNMNOGBOG IJFEJPCDBKJ, out BFCFKANNMAA LIIAEDJDEMG)
	{
		if (IJFEJPCDBKJ.IAHBOAKDDCK || IJFEJPCDBKJ.KHIFOHEADAK)
		{
			LIIAEDJDEMG = null;
			return false;
		}
		return EGGAIAKCJFC.TryGetValue(IJFEJPCDBKJ, out LIIAEDJDEMG);
	}

	public OMAMJJNBPBC(long CGPDPNMJNGG, bool AKNCLIAODDB, uint HDNJPFBLHDG, bool GCKHPLFNGBA, bool IFLCPHFAFIF, IEnumerable<BFCFKANNMAA> NFKHNKCGMMP, int HNGOLFFANKC = -1)
	{
		KOGBBBOOAGI__BackingField = CGPDPNMJNGG;
		FLMDPDGLHGC__BackingField = AKNCLIAODDB;
		KODOCKONOPD__BackingField = HDNJPFBLHDG;
		MHBGBDMBIFI__BackingField = GCKHPLFNGBA;
		IHNJLHBAEOG__BackingField = IFLCPHFAFIF;
		MIKNMFAEJOJ__BackingField = HNGOLFFANKC;
		List<BFCFKANNMAA> list = ((NFKHNKCGMMP == null) ? new List<BFCFKANNMAA>() : new List<BFCFKANNMAA>(NFKHNKCGMMP));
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
		EGGAIAKCJFC = new Dictionary<ALMNMNOGBOG, BFCFKANNMAA>();
		Dictionary<OEMMKKMNBFF, List<BFCFKANNMAA>> dictionary = new Dictionary<OEMMKKMNBFF, List<BFCFKANNMAA>>();
		for (int num = 0; num < FDIEKLICBPK.Length; num++)
		{
			BFCFKANNMAA bFCFKANNMAA = FDIEKLICBPK[num];
			if (bFCFKANNMAA != null && !bFCFKANNMAA.KEKELANMDNA.KHIFOHEADAK && bFCFKANNMAA.LHAPGCHAHPP)
			{
				if (EGGAIAKCJFC.ContainsKey(bFCFKANNMAA.KEKELANMDNA))
				{
					throw new ArgumentException($"Duplicate bag address: {bFCFKANNMAA.KEKELANMDNA}", "slots");
				}
				EGGAIAKCJFC.Add(bFCFKANNMAA.KEKELANMDNA, bFCFKANNMAA);
				if (!dictionary.TryGetValue(bFCFKANNMAA.KEKELANMDNA.MJIMGKGBCKN, out var value))
				{
					value = new List<BFCFKANNMAA>();
					dictionary.Add(bFCFKANNMAA.KEKELANMDNA.MJIMGKGBCKN, value);
				}
				value.Add(bFCFKANNMAA);
			}
		}
		MJGDHMKMEHI = new Dictionary<OEMMKKMNBFF, BFCFKANNMAA[]>();
		foreach (KeyValuePair<OEMMKKMNBFF, List<BFCFKANNMAA>> item in dictionary)
		{
			MJGDHMKMEHI.Add(item.Key, item.Value.ToArray());
		}
	}

	public IReadOnlyList<BFCFKANNMAA> NHKOHIHINDJ(OEMMKKMNBFF DFLIAOLCMKP)
	{
		if (!MJGDHMKMEHI.TryGetValue(DFLIAOLCMKP, out var value))
		{
			return Array.Empty<BFCFKANNMAA>();
		}
		return value;
	}
}
