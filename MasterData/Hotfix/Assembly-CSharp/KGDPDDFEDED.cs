using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class KGDPDDFEDED : PFBMJGNNMAN
{
	public class ADABCMAOIEJ
	{
		public uint GPNEDNDNELJ;

		public uint BHKOIFOOOLB;

		[CompilerGenerated]
		private int CDGHBHEHFJB__BackingField;

		public int IOGPPMLPBDE;

		public uint EEHHHEGCGAC;

		public uint GMMDDKGEFAI;

		public int LFBGOBBCKDE
		{
			[CompilerGenerated]
			get
			{
				return CDGHBHEHFJB__BackingField;
			}
			[CompilerGenerated]
			set
			{
				CDGHBHEHFJB__BackingField = value;
			}
		}

		public ADABCMAOIEJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private class JLFHLDBKGBI : IComparer<(uint, uint)>
	{
		public int Compare((uint, uint) MDLJCPCEJCM, (uint, uint) JNMGEKPDOCF)
		{
			return JNMGEKPDOCF.Item1.CompareTo(MDLJCPCEJCM.Item1);
		}

		public JLFHLDBKGBI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public class EFDDANALCFB
	{
		[CompilerGenerated]
		private uint COPPFOHDDKI__BackingField;

		private float MICNGOBMAEA;

		private float AFBCAAPGAIL;

		public uint FFLDLHLGKPA
		{
			[CompilerGenerated]
			get
			{
				return COPPFOHDDKI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				COPPFOHDDKI__BackingField = value;
			}
		}

		public EFDDANALCFB(uint HOGCFNNGDGE, float MICNGOBMAEA)
		{
			FFLDLHLGKPA = HOGCFNNGDGE;
			this.MICNGOBMAEA = MICNGOBMAEA;
			AFBCAAPGAIL = 0f;
		}

		public bool MGMLPIHIEBF()
		{
			return AFBCAAPGAIL >= MICNGOBMAEA;
		}

		public void Update(float LNMBPJHDCHD)
		{
			AFBCAAPGAIL += LNMBPJHDCHD;
		}
	}

	private readonly DzCameraSettingData OIBACBFGBGF = new DzCameraSettingData();

	[CompilerGenerated]
	private ADABCMAOIEJ MLAGMKHEOAB__BackingField;

	private readonly Dictionary<uint, ADABCMAOIEJ> MFJOJHAONIN = new Dictionary<uint, ADABCMAOIEJ>();

	private readonly SortedDictionary<(uint, uint), int> IIMJLLNIKKM = new SortedDictionary<(uint, uint), int>(new JLFHLDBKGBI());

	private int LBCLGFPCHCO;

	private int JLECOGKOJJB;

	private OGOEBMNDMNN KFOGEPMGBIJ;

	private (int, int) LEPCMKJPAPC;

	private (int, int) ODBIACEOAFP;

	private const int BLPDHOIMLGI = 1;

	private List<EFDDANALCFB> CLEFGJKGCBE = new List<EFDDANALCFB>();

	private int CIDFCGMECFO;

	private ADABCMAOIEJ ABPHJEAHLFI
	{
		[CompilerGenerated]
		get
		{
			return MLAGMKHEOAB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MLAGMKHEOAB__BackingField = value;
		}
	}

	private void MOJCPJOKNKD(float MKBOEKHCAHF = 1f, Transform IEELGIJIDAL = null)
	{
		int num = LBCLGFPCHCO;
		int num2 = JLECOGKOJJB;
		if (JHLBCBIHBAH())
		{
			num += ABPHJEAHLFI.LFBGOBBCKDE;
			num2 += ABPHJEAHLFI.IOGPPMLPBDE;
			num = LACLIAFNBKE(num, LEPCMKJPAPC.Item1, LEPCMKJPAPC.Item2);
			num2 = LACLIAFNBKE(num2, ODBIACEOAFP.Item1, ODBIACEOAFP.Item2);
		}
		OIBACBFGBGF.Damping = MKBOEKHCAHF;
		OGOEBMNDMNN kFOGEPMGBIJ = KFOGEPMGBIJ;
		bool flag = false;
		float num3 = (float)num / 100f;
		if (!OIBACBFGBGF.Distance.Equals(num3))
		{
			OIBACBFGBGF.Distance = num3;
			flag = true;
		}
		float num4 = (float)num2 / 100f;
		if (!OIBACBFGBGF.Range.Equals(num4))
		{
			OIBACBFGBGF.Range = num4;
			flag = true;
		}
		if (!OIBACBFGBGF.FocusType.Equals(kFOGEPMGBIJ))
		{
			OIBACBFGBGF.FocusType = kFOGEPMGBIJ;
			flag = true;
		}
		if (kFOGEPMGBIJ == OGOEBMNDMNN.TriggerSelf)
		{
			OIBACBFGBGF.Follow = IEELGIJIDAL;
		}
		else
		{
			OIBACBFGBGF.Follow = null;
		}
		if (flag)
		{
			LoggerHelper.Info($"[B_LOG] 迷雾计算. 最终结果. 目标:[{OIBACBFGBGF.Follow}] 视野:[{OIBACBFGBGF.Distance}] 范围:[{OIBACBFGBGF.Range}]");
			KNKPFKLKGFE();
		}
	}

	private void KLMHJOEHJCL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ABPHJEAHLFI = AMEOHDNPHNJ();
		MOJCPJOKNKD();
	}

	public override void FLEEKHBILKG()
	{
	}

	public uint MNJNGKAMJCG()
	{
		if (IIMJLLNIKKM.Count == 0)
		{
			return 0u;
		}
		return IIMJLLNIKKM.First().Key.Item2;
	}

	public float JBEAHFDLHAI()
	{
		return OIBACBFGBGF.Range;
	}

	public override void GHPCAEGMIMN()
	{
		LEPCMKJPAPC = ((int)LKPKEOCIFAI.FNDKCHDODEH.OAJHFGMECLO, (int)LKPKEOCIFAI.FNDKCHDODEH.EMGICJGMFAE);
		ODBIACEOAFP = ((int)LKPKEOCIFAI.FNDKCHDODEH.HMJAFGGDEIM, (int)LKPKEOCIFAI.FNDKCHDODEH.OOJIMKJNIGL);
		OIBACBFGBGF.IsEnable = true;
		ABPHJEAHLFI = AMEOHDNPHNJ();
		MOJCPJOKNKD();
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1000062u, KLMHJOEHJCL);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1101002u, KLMHJOEHJCL);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1001001u, KLMHJOEHJCL);
	}

	private bool JHLBCBIHBAH()
	{
		uint key = MNJNGKAMJCG();
		if (MFJOJHAONIN.TryGetValue(key, out var value))
		{
			return value.EEHHHEGCGAC == 1;
		}
		return true;
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		for (int num = CLEFGJKGCBE.Count - 1; num >= 0; num--)
		{
			EFDDANALCFB eFDDANALCFB = CLEFGJKGCBE.get_Item(num);
			eFDDANALCFB.Update(PHLIBECGKMO);
			if (eFDDANALCFB.MGMLPIHIEBF())
			{
				BLGNBFGDCJO(eFDDANALCFB.FFLDLHLGKPA);
				CLEFGJKGCBE.RemoveAt(num);
			}
		}
	}

	private bool EEHHHEGCGAC(uint KLAPBPDELBA)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public List<uint> EIFAOPKDPDM()
	{
		return MFJOJHAONIN.Keys.ToList();
	}

	private ADABCMAOIEJ HMDNHKACBNM(int JKGKBGCPPDN, int FMDDONDECMJ)
	{
		return new ADABCMAOIEJ
		{
			GPNEDNDNELJ = 0u,
			BHKOIFOOOLB = 2u,
			LFBGOBBCKDE = JKGKBGCPPDN,
			IOGPPMLPBDE = FMDDONDECMJ,
			EEHHHEGCGAC = 0u,
			GMMDDKGEFAI = 0u
		};
	}

	private void KNKPFKLKGFE()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1110014u, OIBACBFGBGF);
	}

	public void GPGEDOKFPDC(uint IHCHOJFOAAJ, float MKBOEKHCAHF = 1f, Transform IEELGIJIDAL = null)
	{
		PEFHFPNAHAL dataById = LKPKEOCIFAI.PHGEJIPLAGF.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			ADABCMAOIEJ aDABCMAOIEJ = ELMCIJDFFIF(dataById);
			uint gMMDDKGEFAI = aDABCMAOIEJ.GMMDDKGEFAI;
			KPEKLPLMIEJ(IHCHOJFOAAJ, gMMDDKGEFAI);
			if (!MFJOJHAONIN.ContainsKey(aDABCMAOIEJ.GPNEDNDNELJ))
			{
				MFJOJHAONIN.Add(aDABCMAOIEJ.GPNEDNDNELJ, aDABCMAOIEJ);
			}
			JJAGACEEOAL();
			MOJCPJOKNKD(MKBOEKHCAHF, IEELGIJIDAL);
		}
	}

	private void KPEKLPLMIEJ(uint KLOFBAPOCMD, uint OFEAMDIDEMG)
	{
		if (IIMJLLNIKKM.TryGetValue((OFEAMDIDEMG, KLOFBAPOCMD), out var value))
		{
			IIMJLLNIKKM.set_Item((OFEAMDIDEMG, KLOFBAPOCMD), value + 1);
		}
		else
		{
			IIMJLLNIKKM.Add((OFEAMDIDEMG, KLOFBAPOCMD), 1);
		}
	}

	public ADABCMAOIEJ CJHIMFBFGLM()
	{
		return ABPHJEAHLFI;
	}

	public void JLOJKPMJHAM(int GPIINCJAECH)
	{
		CIDFCGMECFO = GPIINCJAECH;
		ABPHJEAHLFI = AMEOHDNPHNJ();
		JJAGACEEOAL();
		MOJCPJOKNKD();
	}

	private void JJAGACEEOAL()
	{
		LBCLGFPCHCO = 0;
		JLECOGKOJJB = 0;
		KFOGEPMGBIJ = OGOEBMNDMNN.Player;
		if (IIMJLLNIKKM.Count <= 0)
		{
			return;
		}
		uint key = MNJNGKAMJCG();
		if (!MFJOJHAONIN.TryGetValue(key, out var value))
		{
			return;
		}
		bool flag = value.EEHHHEGCGAC == 1;
		KFOGEPMGBIJ = (OGOEBMNDMNN)value.BHKOIFOOOLB;
		if (flag)
		{
			foreach (KeyValuePair<(uint, uint), int> item in IIMJLLNIKKM)
			{
				if (item.Value > 0)
				{
					(uint, uint) key2 = item.Key;
					if (MFJOJHAONIN.TryGetValue(key2.Item2, out var value2) && value2.EEHHHEGCGAC == 1)
					{
						LBCLGFPCHCO += value2.LFBGOBBCKDE;
						JLECOGKOJJB += value2.IOGPPMLPBDE;
					}
				}
			}
			return;
		}
		LBCLGFPCHCO = value.LFBGOBBCKDE;
		JLECOGKOJJB = value.IOGPPMLPBDE;
	}

	private ADABCMAOIEJ ELMCIJDFFIF(PEFHFPNAHAL EPIGBJAKIKC)
	{
		return new ADABCMAOIEJ
		{
			GPNEDNDNELJ = EPIGBJAKIKC.IHCHOJFOAAJ,
			BHKOIFOOOLB = EPIGBJAKIKC.FACMABGMPMI,
			LFBGOBBCKDE = EPIGBJAKIKC.JKGKBGCPPDN * 100,
			IOGPPMLPBDE = EPIGBJAKIKC.FMDDONDECMJ,
			EEHHHEGCGAC = EPIGBJAKIKC.OAEKOHMPPFP,
			GMMDDKGEFAI = EPIGBJAKIKC.OFEAMDIDEMG
		};
	}

	public void OPHOAJDFPLO(DzCameraSettingData EABKAOABJKM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1110014u, EABKAOABJKM);
	}

	public void MFGGFIOFNMG(uint IHCHOJFOAAJ, bool CNBLKAKAPCP = false)
	{
		PEFHFPNAHAL dataById = LKPKEOCIFAI.PHGEJIPLAGF.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			float num = dataById.FNOCOEMHNBG;
			if (!CNBLKAKAPCP && num != 0f)
			{
				EFDDANALCFB item = new EFDDANALCFB(IHCHOJFOAAJ, num * 0.001f);
				CLEFGJKGCBE.Add(item);
			}
			else
			{
				BLGNBFGDCJO(IHCHOJFOAAJ);
			}
		}
	}

	private void BLGNBFGDCJO(uint IHCHOJFOAAJ)
	{
		PEFHFPNAHAL dataById = LKPKEOCIFAI.PHGEJIPLAGF.GetDataById(IHCHOJFOAAJ);
		ADABCMAOIEJ aDABCMAOIEJ = ELMCIJDFFIF(dataById);
		uint gMMDDKGEFAI = aDABCMAOIEJ.GMMDDKGEFAI;
		FFOHFDIMGAP(IHCHOJFOAAJ, gMMDDKGEFAI);
		if (!BBHHKCOJADP(gMMDDKGEFAI, IHCHOJFOAAJ))
		{
			if (MFJOJHAONIN.ContainsKey(aDABCMAOIEJ.GPNEDNDNELJ))
			{
				MFJOJHAONIN.Remove(aDABCMAOIEJ.GPNEDNDNELJ);
			}
			JJAGACEEOAL();
			MOJCPJOKNKD();
		}
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000062u, KLMHJOEHJCL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1101002u, KLMHJOEHJCL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1001001u, KLMHJOEHJCL);
	}

	public void KFLOKCIJPHC()
	{
		foreach (EFDDANALCFB item in CLEFGJKGCBE)
		{
			BLGNBFGDCJO(item.FFLDLHLGKPA);
		}
		CLEFGJKGCBE.Clear();
	}

	private void FFOHFDIMGAP(uint KLOFBAPOCMD, uint OFEAMDIDEMG)
	{
		if (IIMJLLNIKKM.TryGetValue((OFEAMDIDEMG, KLOFBAPOCMD), out var value))
		{
			if (value == 1)
			{
				IIMJLLNIKKM.Remove((OFEAMDIDEMG, KLOFBAPOCMD));
			}
			else
			{
				IIMJLLNIKKM.set_Item((OFEAMDIDEMG, KLOFBAPOCMD), value - 1);
			}
		}
	}

	private int LACLIAFNBKE(int IMBDBDFDNLH, int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		if (IMBDBDFDNLH >= AHODKMPDNEP)
		{
			if (IMBDBDFDNLH <= HIDMHKCBMGC)
			{
				return IMBDBDFDNLH;
			}
			return HIDMHKCBMGC;
		}
		return AHODKMPDNEP;
	}

	private ADABCMAOIEJ AMEOHDNPHNJ()
	{
		(int, int) tuple = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.JFBOIHFDOCL.DNPJFLMCHPM();
		return HMDNHKACBNM(tuple.Item1, tuple.Item2);
	}

	private bool BBHHKCOJADP(uint KLOFBAPOCMD, uint OFEAMDIDEMG)
	{
		return IIMJLLNIKKM.ContainsKey((OFEAMDIDEMG, KLOFBAPOCMD));
	}
}
