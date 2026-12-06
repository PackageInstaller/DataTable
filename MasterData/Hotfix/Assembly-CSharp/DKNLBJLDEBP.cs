using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class DKNLBJLDEBP
{
	public class OFEODGPIGGO
	{
		private DKNLBJLDEBP LDKFMNDJCKD;

		public readonly Dictionary<int, ulong> LGHBPCGNANK = new Dictionary<int, ulong>();

		public readonly SortedDictionary<uint, uint> AKMCEIMJLAD;

		public readonly Dictionary<MFIBNDNAIKP, uint> FLJCHOMOIJD = new Dictionary<MFIBNDNAIKP, uint>();

		public readonly Dictionary<MFIBNDNAIKP, int> KKDLMIFNMFH = new Dictionary<MFIBNDNAIKP, int>();

		public readonly Dictionary<uint, ALPIPCJHNHH> GOAGBEFGGJL = new Dictionary<uint, ALPIPCJHNHH>();

		public OFEODGPIGGO(DKNLBJLDEBP FMIMJPGEAEL)
		{
			LDKFMNDJCKD = FMIMJPGEAEL;
			AKMCEIMJLAD = new SortedDictionary<uint, uint>(new PPMDABBNPKJ(LDKFMNDJCKD));
		}

		public ALPIPCJHNHH GPJFCFAMFEE(uint KCNFEPHPKNN)
		{
			GOAGBEFGGJL.TryGetValue(KCNFEPHPKNN, out var value);
			return value;
		}

		public uint PIIAHCNDBPE(MFIBNDNAIKP HJBMADMLDLD)
		{
			FLJCHOMOIJD.TryGetValue(HJBMADMLDLD, out var value);
			return value;
		}

		public FKLGDKPLALF ALFNMINFOGN(int LIIAEDJDEMG)
		{
			LGHBPCGNANK.TryGetValue(LIIAEDJDEMG, out var value);
			return Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(value, LDKFMNDJCKD.GHCHBAONKHD);
		}

		public void IHEHPJNPPGK(int MFKPKHGPOCK, ulong OEGDBKGECOP)
		{
			LGHBPCGNANK.TryGetValue(MFKPKHGPOCK, out var value);
			LDKFMNDJCKD.FBODBIECIFE(value, OEGDBKGECOP, MFKPKHGPOCK);
			KKDLMIFNMFH.Clear();
			foreach (KeyValuePair<MFIBNDNAIKP, uint> item in LDKFMNDJCKD.DLGCKCDBMJD)
			{
				uint value2 = item.Value;
				int value3 = (int)(FLJCHOMOIJD.get_Item(item.Key) - value2);
				KKDLMIFNMFH.Add(item.Key, value3);
			}
			LGHBPCGNANK.set_Item(MFKPKHGPOCK, OEGDBKGECOP);
		}
	}

	private class PPMDABBNPKJ : IComparer<uint>
	{
		private readonly DKNLBJLDEBP CJILPEAEDHP;

		public PPMDABBNPKJ(DKNLBJLDEBP FMIMJPGEAEL)
		{
			CJILPEAEDHP = FMIMJPGEAEL;
		}

		public int Compare(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
		{
			List<uint> list = CJILPEAEDHP.NKJEEDKALFJ;
			KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(MDLJCPCEJCM);
			KNILHBPDLDO kNILHBPDLDO2 = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(JNMGEKPDOCF);
			if (kNILHBPDLDO == null || kNILHBPDLDO2 == null)
			{
				return MDLJCPCEJCM.CompareTo(JNMGEKPDOCF);
			}
			int num = 0;
			int value = 0;
			for (int i = 0; i < list.Count; i++)
			{
				uint num2 = list.get_Item(i);
				if (num2 == (uint)kNILHBPDLDO.NLCEOGLCJCH)
				{
					num = i;
				}
				if (num2 == (uint)kNILHBPDLDO2.NLCEOGLCJCH)
				{
					value = i;
				}
			}
			return num.CompareTo(value) * 2 + MDLJCPCEJCM.CompareTo(JNMGEKPDOCF);
		}
	}

	private uint AJOLKBDEEKI;

	private uint KAFHAEBGNAO;

	private uint LDKNBELACBL;

	private uint PGLKNBNCFKP;

	private uint OHNNLKJNPKL;

	private uint AIIPOJONEHE;

	private uint DCFFBNLCOHF;

	private uint CGKBAMDKBOO;

	private List<uint> MKIOGJJGJNP = new List<uint>();

	private LAGPCGHMOKH PCOCGHOCADA;

	private FFEFCPKIPME HAGAGEECIPE;

	private readonly NDHMMAOAIGH GHCHBAONKHD;

	private readonly Dictionary<int, ulong> OLIGODKABOF = new Dictionary<int, ulong>();

	private readonly Dictionary<int, uint> KAGKJAOIKLE = new Dictionary<int, uint>();

	private readonly Dictionary<int, FKLGDKPLALF> PKGEAPNALBJ = new Dictionary<int, FKLGDKPLALF>();

	private readonly List<uint> AINMNMNAEGD = new List<uint>();

	private readonly SortedDictionary<uint, uint> HMHBKIEIFPF;

	private readonly Dictionary<MFIBNDNAIKP, uint> DLGCKCDBMJD = new Dictionary<MFIBNDNAIKP, uint>();

	private readonly Dictionary<uint, ALPIPCJHNHH> LFCPPHJKELN = new Dictionary<uint, ALPIPCJHNHH>();

	public static int LNBMLOJGDML = 6;

	[CompilerGenerated]
	private bool IPOEOHADCIP__BackingField;

	private List<uint> GMKEKIDGMOB = new List<uint>();

	private OFEODGPIGGO HDGAMMEFPHN;

	private SortedDictionary<uint, uint> NPAIIAJNLOE;

	private readonly Dictionary<MFIBNDNAIKP, uint> KHHANFPGNPF = new Dictionary<MFIBNDNAIKP, uint>();

	private readonly List<uint> MCFCACPPOPC = new List<uint>();

	public uint OMPKIALFHKL => AJOLKBDEEKI;

	public uint FMKFMEAFALO => KAFHAEBGNAO;

	public uint IEEJHGJENCK => LDKNBELACBL;

	public uint LAPBEBDGPHM => PGLKNBNCFKP;

	public uint BNOFCKIMCJC => OHNNLKJNPKL;

	public uint PMIPILNEJPJ => AIIPOJONEHE;

	public uint ACPGILMPMHE => DCFFBNLCOHF;

	public uint MENHODCAMHN => PCOCGHOCADA.JCBIJCJMMHJ;

	public string MOLMKCBPIAH => PCOCGHOCADA.MOLMKCBPIAH.EFBNCCHMFCE;

	public uint NLCEOGLCJCH => PCOCGHOCADA.NLCEOGLCJCH;

	public uint AMOIIDJFOIF => GHCHBAONKHD.BJHIGAPDGBP;

	public bool IDGJGFOCDPD => AIIPOJONEHE == DCFFBNLCOHF;

	public List<uint> NKJEEDKALFJ => MKIOGJJGJNP;

	public bool KOEJFACHADG
	{
		[CompilerGenerated]
		get
		{
			return IPOEOHADCIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IPOEOHADCIP__BackingField = value;
		}
	}

	public FFEFCPKIPME CHENDFHAIIL => NAJCDOECOEB();

	public NDHMMAOAIGH NDHMMAOAIGH => GHCHBAONKHD;

	private void FBODBIECIFE(ulong AEIHOIDIHAG, ulong CBAMDCFBHLG, int MFKPKHGPOCK)
	{
		FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(AEIHOIDIHAG, GHCHBAONKHD);
		FKLGDKPLALF fKLGDKPLALF2 = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(CBAMDCFBHLG, GHCHBAONKHD);
		if (fKLGDKPLALF != null && HDGAMMEFPHN.LGHBPCGNANK.ContainsValue(fKLGDKPLALF.EJNJEKKMDMC))
		{
			CDNENJFGKEO(fKLGDKPLALF, HDGAMMEFPHN);
			HDGAMMEFPHN.LGHBPCGNANK.set_Item(MFKPKHGPOCK, 0uL);
		}
		if (fKLGDKPLALF2 != null)
		{
			if (fKLGDKPLALF2.AAFADPIBLFO == OMPKIALFHKL && HDGAMMEFPHN.LGHBPCGNANK.ContainsValue(fKLGDKPLALF2.EJNJEKKMDMC))
			{
				CDNENJFGKEO(fKLGDKPLALF2, HDGAMMEFPHN);
				for (int i = 0; i < LNBMLOJGDML; i++)
				{
					if (HDGAMMEFPHN.LGHBPCGNANK.TryGetValue(i, out var value) && value == CBAMDCFBHLG)
					{
						HDGAMMEFPHN.LGHBPCGNANK.set_Item(i, 0uL);
					}
				}
			}
			ICJFOOKJCIJ(fKLGDKPLALF2, HDGAMMEFPHN);
			HDGAMMEFPHN.LGHBPCGNANK.set_Item(MFKPKHGPOCK, fKLGDKPLALF2.EJNJEKKMDMC);
		}
		COPECCIGOLL(HDGAMMEFPHN);
	}

	public void NFKGNICIGFP(int LIIAEDJDEMG, ulong GNJBJFIDANB)
	{
		FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(GNJBJFIDANB, GHCHBAONKHD);
		if (fKLGDKPLALF != null)
		{
			if (!KOEJFACHADG)
			{
				fKLGDKPLALF.CJNFIBJCGGM(AJOLKBDEEKI);
			}
			ICJFOOKJCIJ(fKLGDKPLALF);
			OLIGODKABOF.set_Item(LIIAEDJDEMG, GNJBJFIDANB);
			KAGKJAOIKLE.set_Item(LIIAEDJDEMG, fKLGDKPLALF.EEIHHPDOLBF);
		}
	}

	public List<uint> FODADNJLKHO()
	{
		MCFCACPPOPC.Clear();
		MCFCACPPOPC.AddRange(AINMNMNAEGD);
		return MCFCACPPOPC;
	}

	public FFEFCPKIPME OFCLEJCCKEG()
	{
		HAGAGEECIPE.DKDMEJBBMDG.Clear();
		for (int i = 0; i < LNBMLOJGDML; i++)
		{
			HAGAGEECIPE.DKDMEJBBMDG.Add(0uL);
		}
		return HAGAGEECIPE;
	}

	public void HBMKLNMCMBP(uint JJDBINEHHEK, bool IJIAEMMHKLE = true)
	{
		AIIPOJONEHE = JJDBINEHHEK;
		HAGAGEECIPE.CMPPNBJHLLP = JJDBINEHHEK;
		CAJICNPLGGM dataById = LKPKEOCIFAI.LFDPPCLJOMP.GetDataById(JJDBINEHHEK);
		LDKNBELACBL = (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.GPEDCDLEGIO * dataById.LGAFLLOLIJH) / 1000f);
		OHNNLKJNPKL = (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.BALFBOJAFPP * dataById.PIGPNDLPAME) / 1000f);
		PGLKNBNCFKP = (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.JDGPHBJLGDN * dataById.OKIGKFLJFHC) / 1000f);
		COPECCIGOLL(null, IJIAEMMHKLE);
	}

	public Dictionary<MFIBNDNAIKP, uint> HJALBFLBOCM()
	{
		KHHANFPGNPF.Clear();
		foreach (KeyValuePair<MFIBNDNAIKP, uint> item in DLGCKCDBMJD)
		{
			KHHANFPGNPF.Add(item.Key, item.Value);
		}
		return KHHANFPGNPF;
	}

	public ALPIPCJHNHH NGJGJMJNEJB(uint IHCHOJFOAAJ)
	{
		LFCPPHJKELN.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public FKLGDKPLALF ALFNMINFOGN(int LIIAEDJDEMG)
	{
		OLIGODKABOF.TryGetValue(LIIAEDJDEMG, out var value);
		return Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(value, GHCHBAONKHD);
	}

	private bool MCJCIKMCNNF(uint KCNFEPHPKNN)
	{
		LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(KCNFEPHPKNN);
		if (dataById != null)
		{
			return dataById.PMIPILNEJPJ > AIIPOJONEHE;
		}
		return false;
	}

	private void CDNENJFGKEO(FKLGDKPLALF AMHNIIGKHFH, OFEODGPIGGO BHNBFNBGGLP = null)
	{
		SortedDictionary<uint, uint> sortedDictionary = ((BHNBFNBGGLP == null) ? HMHBKIEIFPF : BHNBFNBGGLP.AKMCEIMJLAD);
		Dictionary<MFIBNDNAIKP, uint> dictionary = ((BHNBFNBGGLP == null) ? DLGCKCDBMJD : BHNBFNBGGLP.FLJCHOMOIJD);
		if (!((BHNBFNBGGLP == null) ? OLIGODKABOF : BHNBFNBGGLP.LGHBPCGNANK).ContainsValue(AMHNIIGKHFH.EJNJEKKMDMC))
		{
			return;
		}
		GMKEKIDGMOB.Clear();
		foreach (KeyValuePair<uint, uint> item in AMHNIIGKHFH.MFBLBECMLFK)
		{
			uint key = item.Key;
			uint value = item.Value;
			sortedDictionary.TryGetValue(key, out var value2);
			sortedDictionary.set_Item(key, value2 - value);
			if (value2 == value)
			{
				GMKEKIDGMOB.Add(key);
			}
			if (Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(key).DIMJNKMKLIN.TryGetValue(value, out var value3))
			{
				MFIBNDNAIKP key2 = (MFIBNDNAIKP)value3.PAPJDGEPNMB;
				dictionary.TryGetValue(key2, out var value4);
				dictionary.set_Item(key2, value4 - value);
			}
		}
		foreach (uint item2 in GMKEKIDGMOB)
		{
			sortedDictionary.Remove(item2);
		}
	}

	private void KMDPIODFBFL(FFEFCPKIPME FMIMJPGEAEL)
	{
		DLGCKCDBMJD.Clear();
		foreach (object value2 in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			DLGCKCDBMJD.Add((MFIBNDNAIKP)value2, 0u);
		}
		OLIGODKABOF.Clear();
		for (int i = 0; i < FMIMJPGEAEL.DKDMEJBBMDG.Count; i++)
		{
			ulong value = FMIMJPGEAEL.DKDMEJBBMDG[i];
			OLIGODKABOF.Add(i, value);
		}
	}

	public ulong CGNPHDNDJIN(int LIIAEDJDEMG)
	{
		OLIGODKABOF.TryGetValue(LIIAEDJDEMG, out var value);
		return value;
	}

	public OFEODGPIGGO EMGIHFPEFHO()
	{
		if (HDGAMMEFPHN == null)
		{
			HDGAMMEFPHN = new OFEODGPIGGO(this);
		}
		HDGAMMEFPHN.AKMCEIMJLAD.Clear();
		HDGAMMEFPHN.FLJCHOMOIJD.Clear();
		HDGAMMEFPHN.GOAGBEFGGJL.Clear();
		HDGAMMEFPHN.KKDLMIFNMFH.Clear();
		HDGAMMEFPHN.LGHBPCGNANK.Clear();
		foreach (KeyValuePair<int, ulong> item in OLIGODKABOF)
		{
			HDGAMMEFPHN.LGHBPCGNANK.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, uint> item2 in HMHBKIEIFPF)
		{
			HDGAMMEFPHN.AKMCEIMJLAD.Add(item2.Key, item2.Value);
		}
		foreach (KeyValuePair<MFIBNDNAIKP, uint> item3 in DLGCKCDBMJD)
		{
			HDGAMMEFPHN.FLJCHOMOIJD.Add(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<uint, ALPIPCJHNHH> item4 in LFCPPHJKELN)
		{
			HDGAMMEFPHN.GOAGBEFGGJL.Add(item4.Key, item4.Value);
		}
		return HDGAMMEFPHN;
	}

	public uint BPJPLLNENDH(int LIIAEDJDEMG)
	{
		OLIGODKABOF.TryGetValue(LIIAEDJDEMG, out var value);
		FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(value, GHCHBAONKHD);
		if (fKLGDKPLALF != null)
		{
			return fKLGDKPLALF.IILPPJKCLIO;
		}
		KAGKJAOIKLE.TryGetValue(LIIAEDJDEMG, out var value2);
		if (value2 != 0 && KOEJFACHADG)
		{
			return LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(value2)?.LLHOLOLDGHL ?? 0;
		}
		return 0u;
	}

	public static DKNLBJLDEBP CFNAOEAFCEB(DKNLBJLDEBP FMIMJPGEAEL, NDHMMAOAIGH MCMOABFFIMA = null, bool CKGNCHOEGKD = false)
	{
		DKNLBJLDEBP dKNLBJLDEBP = new DKNLBJLDEBP(FMIMJPGEAEL.OMPKIALFHKL, FMIMJPGEAEL.CHENDFHAIIL, MCMOABFFIMA, CKGNCHOEGKD);
		dKNLBJLDEBP.KAGKJAOIKLE.Clear();
		dKNLBJLDEBP.HMHBKIEIFPF.Clear();
		dKNLBJLDEBP.DLGCKCDBMJD.Clear();
		dKNLBJLDEBP.LFCPPHJKELN.Clear();
		foreach (KeyValuePair<int, uint> item in FMIMJPGEAEL.KAGKJAOIKLE)
		{
			dKNLBJLDEBP.KAGKJAOIKLE.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, uint> item2 in FMIMJPGEAEL.HMHBKIEIFPF)
		{
			dKNLBJLDEBP.HMHBKIEIFPF.Add(item2.Key, item2.Value);
		}
		foreach (KeyValuePair<MFIBNDNAIKP, uint> item3 in FMIMJPGEAEL.DLGCKCDBMJD)
		{
			dKNLBJLDEBP.DLGCKCDBMJD.Add(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<uint, ALPIPCJHNHH> item4 in FMIMJPGEAEL.LFCPPHJKELN)
		{
			dKNLBJLDEBP.LFCPPHJKELN.Add(item4.Key, item4.Value);
		}
		return dKNLBJLDEBP;
	}

	public void OPPBBJJBKJM(RepeatedField<DLPPKGMLIID> JPKCIOIHENH)
	{
		DLGCKCDBMJD.Clear();
		LFCPPHJKELN.Clear();
		HMHBKIEIFPF.Clear();
		foreach (object value in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			DLGCKCDBMJD.Add((MFIBNDNAIKP)value, 0u);
		}
		if (JPKCIOIHENH != null)
		{
			int num = 0;
			foreach (DLPPKGMLIID item in JPKCIOIHENH)
			{
				if (item.BJHIGAPDGBP != 0L)
				{
					KAGKJAOIKLE.set_Item(num, item.MCGAGLHLLPG);
					FKLGDKPLALF fKLGDKPLALF = new FKLGDKPLALF(item);
					PKGEAPNALBJ.set_Item(num, fKLGDKPLALF);
					ICJFOOKJCIJ(fKLGDKPLALF);
				}
				num++;
			}
		}
		COPECCIGOLL();
		KOEJFACHADG = true;
	}

	public uint CJDCFKCPNNE(int JJDBINEHHEK)
	{
		CAJICNPLGGM dataById = LKPKEOCIFAI.LFDPPCLJOMP.GetDataById(JJDBINEHHEK);
		return (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.JDGPHBJLGDN * dataById.OKIGKFLJFHC) / 1000f);
	}

	public DKNLBJLDEBP(uint GLMHFKJLMDP, FFEFCPKIPME FMIMJPGEAEL, NDHMMAOAIGH MCMOABFFIMA = null, bool CKGNCHOEGKD = false)
	{
		GJKBNCHJCFD(GLMHFKJLMDP, FMIMJPGEAEL);
		BGJLBMGLBKM();
		KMDPIODFBFL(FMIMJPGEAEL);
		GHCHBAONKHD = MCMOABFFIMA;
		HMHBKIEIFPF = new SortedDictionary<uint, uint>(new PPMDABBNPKJ(this));
		EIFOJDNOELJ();
		KOEJFACHADG = CKGNCHOEGKD;
	}

	private void ICJFOOKJCIJ(FKLGDKPLALF AMHNIIGKHFH, OFEODGPIGGO BHNBFNBGGLP = null)
	{
		SortedDictionary<uint, uint> sortedDictionary = ((BHNBFNBGGLP == null) ? HMHBKIEIFPF : BHNBFNBGGLP.AKMCEIMJLAD);
		Dictionary<MFIBNDNAIKP, uint> dictionary = ((BHNBFNBGGLP == null) ? DLGCKCDBMJD : BHNBFNBGGLP.FLJCHOMOIJD);
		foreach (KeyValuePair<uint, uint> item in AMHNIIGKHFH.MFBLBECMLFK)
		{
			uint key = item.Key;
			uint value = item.Value;
			sortedDictionary.TryGetValue(key, out var value2);
			sortedDictionary.set_Item(key, value + value2);
			KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(key);
			if (kNILHBPDLDO != null && kNILHBPDLDO.DIMJNKMKLIN.TryGetValue(value, out var value3))
			{
				MFIBNDNAIKP key2 = (MFIBNDNAIKP)value3.PAPJDGEPNMB;
				dictionary.TryGetValue(key2, out var value4);
				dictionary.set_Item(key2, value + value4);
			}
		}
	}

	public void EIFOJDNOELJ()
	{
		LFCPPHJKELN.Clear();
		HMHBKIEIFPF.Clear();
		DLGCKCDBMJD.Clear();
		foreach (object value2 in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			DLGCKCDBMJD.Add((MFIBNDNAIKP)value2, 0u);
		}
		foreach (KeyValuePair<int, ulong> item in OLIGODKABOF)
		{
			FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(item.Value);
			uint value = 0u;
			if (fKLGDKPLALF != null)
			{
				ICJFOOKJCIJ(fKLGDKPLALF);
				value = fKLGDKPLALF.EEIHHPDOLBF;
			}
			KAGKJAOIKLE.set_Item(item.Key, value);
		}
		COPECCIGOLL();
	}

	public uint GBEOEFOEOHG(int JFDBEBMJNEE)
	{
		return PCOCGHOCADA.LIIAEDJDEMG[JFDBEBMJNEE];
	}

	public uint IHIGCNGFCOF(int JJDBINEHHEK)
	{
		CAJICNPLGGM dataById = LKPKEOCIFAI.LFDPPCLJOMP.GetDataById(JJDBINEHHEK);
		return (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.GPEDCDLEGIO * dataById.LGAFLLOLIJH) / 1000f);
	}

	public uint ACIDIDMFOPP()
	{
		uint num = 0u;
		try
		{
			foreach (KeyValuePair<uint, uint> item in HMHBKIEIFPF)
			{
				KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(item.Key);
				uint num2 = 0u;
				uint num3 = 0u;
				if (kNILHBPDLDO != null)
				{
					if (kNILHBPDLDO.DIMJNKMKLIN.Count > 0)
					{
						KeyValuePair<uint, NKIPIDONODB> keyValuePair = kNILHBPDLDO.DIMJNKMKLIN.Last();
						num3 = keyValuePair.Key;
						num2 = keyValuePair.Value.BLJABADIBLL;
					}
					if (kNILHBPDLDO.DIMJNKMKLIN.TryGetValue(item.Value, out var value))
					{
						num += value.BLJABADIBLL;
					}
					else if (item.Value > num3)
					{
						num += num2;
					}
				}
			}
			foreach (KeyValuePair<uint, ALPIPCJHNHH> item2 in LFCPPHJKELN)
			{
				if (item2.Value == ALPIPCJHNHH.Finish)
				{
					LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(item2.Key);
					if (dataById != null)
					{
						num += dataById.BLJABADIBLL;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.StackTrace);
		}
		return num;
	}

	public void OFLHPEGFHKI()
	{
		for (int i = 0; i < LNBMLOJGDML; i++)
		{
			OLIGODKABOF.TryGetValue(i, out var value);
			FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(value, GHCHBAONKHD);
			if (!KOEJFACHADG)
			{
				fKLGDKPLALF?.OEDJGFMNFME();
			}
			OLIGODKABOF.set_Item(i, 0uL);
			KAGKJAOIKLE.set_Item(i, 0u);
		}
		DLGCKCDBMJD.Clear();
		LFCPPHJKELN.Clear();
		HMHBKIEIFPF.Clear();
		foreach (object value2 in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			DLGCKCDBMJD.Add((MFIBNDNAIKP)value2, 0u);
		}
		foreach (uint item in AINMNMNAEGD)
		{
			LFCPPHJKELN.set_Item(item, (!MCJCIKMCNNF(item)) ? ALPIPCJHNHH.UnLock : ALPIPCJHNHH.Lock);
		}
	}

	public void HKJGFPBNLAN(uint GLMHFKJLMDP)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
	}

	public FKLGDKPLALF GLDHNLKHKCN(int LIIAEDJDEMG)
	{
		if (PKGEAPNALBJ.TryGetValue(LIIAEDJDEMG, out var value))
		{
			return value;
		}
		OLIGODKABOF.TryGetValue(LIIAEDJDEMG, out var value2);
		return Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(value2, GHCHBAONKHD);
	}

	private void GJKBNCHJCFD(uint GLMHFKJLMDP, FFEFCPKIPME FMIMJPGEAEL)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
		KAFHAEBGNAO = FMIMJPGEAEL.FMKFMEAFALO;
		AIIPOJONEHE = FMIMJPGEAEL.CMPPNBJHLLP;
		PCOCGHOCADA = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(KAFHAEBGNAO);
		string[] array = PCOCGHOCADA.KAOGBPNFODN.Split(',');
		MKIOGJJGJNP.Clear();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				MKIOGJJGJNP.Add(result);
			}
		}
		HAGAGEECIPE = FMIMJPGEAEL;
		foreach (CAJICNPLGGM item in LKPKEOCIFAI.LFDPPCLJOMP.GetList())
		{
			if (item.JJDBINEHHEK == AIIPOJONEHE)
			{
				LDKNBELACBL = (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.GPEDCDLEGIO * item.LGAFLLOLIJH) / 1000f);
				OHNNLKJNPKL = (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.BALFBOJAFPP * item.PIGPNDLPAME) / 1000f);
				PGLKNBNCFKP = (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.JDGPHBJLGDN * item.OKIGKFLJFHC) / 1000f);
			}
			DCFFBNLCOHF = ((DCFFBNLCOHF > item.JJDBINEHHEK) ? DCFFBNLCOHF : item.JJDBINEHHEK);
		}
	}

	private void BGJLBMGLBKM()
	{
		AINMNMNAEGD.Clear();
		LAGPCGHMOKH dataById = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(KAFHAEBGNAO);
		AINMNMNAEGD.Add(dataById.NKKEFCJNGJJ);
		AINMNMNAEGD.Add(dataById.CNCKBLJDCCM);
		AINMNMNAEGD.Add(dataById.EMPPKNHJFGL);
		AINMNMNAEGD.Add(dataById.HMLCNBHLMBP);
		AINMNMNAEGD.Add(dataById.CHPBIJOBICN);
		AINMNMNAEGD.Add(dataById.IKLHENIIDDH);
	}

	public uint MABAEPJDINL(int LIIAEDJDEMG)
	{
		KAGKJAOIKLE.TryGetValue(LIIAEDJDEMG, out var value);
		return value;
	}

	public void MFIMIJGAMGD(ulong GNJBJFIDANB)
	{
		FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(GNJBJFIDANB, GHCHBAONKHD);
		if (fKLGDKPLALF == null)
		{
			return;
		}
		if (!KOEJFACHADG)
		{
			fKLGDKPLALF.CJNFIBJCGGM(0u);
		}
		CDNENJFGKEO(fKLGDKPLALF);
		int key = -1;
		foreach (KeyValuePair<int, ulong> item in OLIGODKABOF)
		{
			if (item.Value == GNJBJFIDANB)
			{
				key = item.Key;
			}
		}
		if (OLIGODKABOF.ContainsKey(key))
		{
			OLIGODKABOF.set_Item(key, 0uL);
		}
		if (KAGKJAOIKLE.ContainsKey(key))
		{
			KAGKJAOIKLE.set_Item(key, 0u);
		}
	}

	public void COPECCIGOLL(OFEODGPIGGO BHNBFNBGGLP = null, bool IJIAEMMHKLE = false)
	{
		Dictionary<MFIBNDNAIKP, uint> dictionary = ((BHNBFNBGGLP == null) ? DLGCKCDBMJD : BHNBFNBGGLP.FLJCHOMOIJD);
		Dictionary<uint, ALPIPCJHNHH> dictionary2 = ((BHNBFNBGGLP == null) ? LFCPPHJKELN : BHNBFNBGGLP.GOAGBEFGGJL);
		uint num = 0u;
		foreach (uint item in AINMNMNAEGD)
		{
			ALPIPCJHNHH aLPIPCJHNHH = ALPIPCJHNHH.Lock;
			if (!MCJCIKMCNNF(item))
			{
				aLPIPCJHNHH = ALPIPCJHNHH.Finish;
				LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(item);
				for (int i = 0; i < dataById.PKCGOFDNHPM.Count; i++)
				{
					uint num2 = dataById.PKCGOFDNHPM[i];
					dictionary.TryGetValue((MFIBNDNAIKP)(i + 1), out var value);
					if (num2 > value)
					{
						aLPIPCJHNHH = ALPIPCJHNHH.UnLock;
						break;
					}
				}
			}
			if (aLPIPCJHNHH == ALPIPCJHNHH.Finish)
			{
				num++;
			}
			dictionary2.set_Item(item, aLPIPCJHNHH);
		}
		if (IJIAEMMHKLE && num != 0)
		{
			Singleton<LIKELBFEHGG>.Instance.FPGIOBMLMNC(num, AJOLKBDEEKI);
		}
	}

	private FFEFCPKIPME NAJCDOECOEB()
	{
		HAGAGEECIPE.DKDMEJBBMDG.Clear();
		for (int i = 0; i < LNBMLOJGDML; i++)
		{
			OLIGODKABOF.TryGetValue(i, out var value);
			HAGAGEECIPE.DKDMEJBBMDG.Add(value);
		}
		return HAGAGEECIPE;
	}

	public SortedDictionary<uint, uint> AFFKDCPJKPC()
	{
		if (NPAIIAJNLOE == null)
		{
			NPAIIAJNLOE = new SortedDictionary<uint, uint>(new PPMDABBNPKJ(this));
		}
		NPAIIAJNLOE.Clear();
		foreach (KeyValuePair<uint, uint> item in HMHBKIEIFPF)
		{
			NPAIIAJNLOE.Add(item.Key, item.Value);
		}
		return NPAIIAJNLOE;
	}

	public uint ALADINMIBNC(int JJDBINEHHEK)
	{
		CAJICNPLGGM dataById = LKPKEOCIFAI.LFDPPCLJOMP.GetDataById(JJDBINEHHEK);
		return (uint)GFMath.CeilToInt((float)(PCOCGHOCADA.BALFBOJAFPP * dataById.PIGPNDLPAME) / 1000f);
	}
}
