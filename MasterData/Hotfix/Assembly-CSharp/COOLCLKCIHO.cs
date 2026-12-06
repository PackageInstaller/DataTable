using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class COOLCLKCIHO
{
	private sealed class ECBNBIEMCKJ
	{
		public MFKHBIPFIKJ OMLJOLDNBOE;

		public ECBNBIEMCKJ()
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

	private sealed class GIIJDCLJPBM
	{
		private readonly NEBHGIIIPAJ[] DMDLPOAJLHA = new NEBHGIIIPAJ[1000];

		private int PBHPJDHCBAE;

		private int NKECONKLHPB;

		public MFKHBIPFIKJ OMLJOLDNBOE;

		public IHJNDLNKEPK BFNMHCFDELN;

		public bool HAGICACOPEF;

		public long AEMEIPKBABJ;

		public int PLOJGEPEHHL => NKECONKLHPB;

		public OFJDAIFPGKK BPOPOGGLEFD()
		{
			return new OFJDAIFPGKK
			{
				OMLJOLDNBOE = OMLJOLDNBOE,
				BFNMHCFDELN = BFNMHCFDELN,
				PLOJGEPEHHL = NKECONKLHPB,
				HAGICACOPEF = HAGICACOPEF,
				AEMEIPKBABJ = AEMEIPKBABJ
			};
		}

		public List<NEBHGIIIPAJ> AOKHNOKFMIC()
		{
			List<NEBHGIIIPAJ> list = new List<NEBHGIIIPAJ>(NKECONKLHPB);
			for (int i = 0; i < NKECONKLHPB; i++)
			{
				list.Add(DMDLPOAJLHA[(PBHPJDHCBAE + i) % 1000]);
			}
			return list;
		}

		public void NIJCKENBIHJ()
		{
			Array.Clear(DMDLPOAJLHA, 0, DMDLPOAJLHA.Length);
			PBHPJDHCBAE = 0;
			NKECONKLHPB = 0;
			HAGICACOPEF = false;
		}

		public void KIPLBJAPPDH(NEBHGIIIPAJ HBPIDIGCCAA)
		{
			BFNMHCFDELN = IHJNDLNKEPK.Active;
			if (NKECONKLHPB < 1000)
			{
				DMDLPOAJLHA[(PBHPJDHCBAE + NKECONKLHPB) % 1000] = HBPIDIGCCAA;
				NKECONKLHPB++;
			}
			else
			{
				DMDLPOAJLHA[PBHPJDHCBAE] = HBPIDIGCCAA;
				PBHPJDHCBAE = (PBHPJDHCBAE + 1) % 1000;
				HAGICACOPEF = true;
			}
		}
	}

	private sealed class OCHDKJCAEDC
	{
		private readonly NEBHGIIIPAJ[] DMDLPOAJLHA = new NEBHGIIIPAJ[1000];

		private int PBHPJDHCBAE;

		private int NKECONKLHPB;

		public int PLOJGEPEHHL => NKECONKLHPB;

		public List<NEBHGIIIPAJ> AOKHNOKFMIC()
		{
			List<NEBHGIIIPAJ> list = new List<NEBHGIIIPAJ>(NKECONKLHPB);
			for (int i = 0; i < NKECONKLHPB; i++)
			{
				list.Add(DMDLPOAJLHA[(PBHPJDHCBAE + i) % 1000]);
			}
			return list;
		}

		public void KIPLBJAPPDH(NEBHGIIIPAJ HBPIDIGCCAA)
		{
			if (NKECONKLHPB < 1000)
			{
				DMDLPOAJLHA[(PBHPJDHCBAE + NKECONKLHPB) % 1000] = HBPIDIGCCAA;
				NKECONKLHPB++;
			}
			else
			{
				DMDLPOAJLHA[PBHPJDHCBAE] = HBPIDIGCCAA;
				PBHPJDHCBAE = (PBHPJDHCBAE + 1) % 1000;
			}
		}

		public void NIJCKENBIHJ()
		{
			Array.Clear(DMDLPOAJLHA, 0, DMDLPOAJLHA.Length);
			PBHPJDHCBAE = 0;
			NKECONKLHPB = 0;
		}
	}

	public const int NBPKAJPNKKK = 1000;

	public const int HLFCDLJELGP = 1000;

	public const int DCDIDHFPHLP = 64;

	public static readonly COOLCLKCIHO IMEHFOJFKKB = new COOLCLKCIHO();

	private readonly Dictionary<uint, ECBNBIEMCKJ> FNPMNMIGANK = new Dictionary<uint, ECBNBIEMCKJ>();

	private readonly Dictionary<MFKHBIPFIKJ, GIIJDCLJPBM> NKDOGPEDDLI = new Dictionary<MFKHBIPFIKJ, GIIJDCLJPBM>();

	private readonly HashSet<uint> BOOIGPBKJNB = new HashSet<uint>();

	private uint FOPIBMOJLDC;

	private bool NEIHLOCDCKJ;

	private bool FJGPEJFNHOF;

	private readonly Dictionary<object, uint> PLKODBPEOAI = new Dictionary<object, uint>();

	private readonly HashSet<uint> ECGAEICFABM = new HashSet<uint>();

	private readonly HashSet<uint> FJHIOMPOHHG = new HashSet<uint>();

	private readonly HashSet<uint> CANCCHHBJIO = new HashSet<uint>();

	private readonly OCHDKJCAEDC HBHLJBAEPDK = new OCHDKJCAEDC();

	private ulong LPKDDLAODLJ;

	private long JMBINPHMLIJ;

	[CompilerGenerated]
	private bool KMLBJNHFEOF__BackingField;

	[CompilerGenerated]
	private int DBHPGDGDIAF__BackingField = 64;

	public bool CJKJGHJFENA
	{
		get
		{
			if (!NEIHLOCDCKJ)
			{
				return PLKODBPEOAI.Count > 0;
			}
			return true;
		}
	}

	public bool DBAPLGLNCIC
	{
		[CompilerGenerated]
		get
		{
			return KMLBJNHFEOF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KMLBJNHFEOF__BackingField = value;
		}
	}

	public int JOHNJFFNPKI
	{
		[CompilerGenerated]
		get
		{
			return DBHPGDGDIAF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DBHPGDGDIAF__BackingField = value;
		}
	}

	public int GDANOPMKBNL => HBHLJBAEPDK.PLOJGEPEHHL;

	private static int OBFDOIDPLJM(OFJDAIFPGKK MDANKFBCFDK, OFJDAIFPGKK KOKKONFAHHP)
	{
		int num = MDANKFBCFDK.OMLJOLDNBOE.JMMBCAFFMFE.CompareTo(KOKKONFAHHP.OMLJOLDNBOE.JMMBCAFFMFE);
		if (num != 0)
		{
			return num;
		}
		int num2 = MDANKFBCFDK.OMLJOLDNBOE.EEIHHPDOLBF.CompareTo(KOKKONFAHHP.OMLJOLDNBOE.EEIHHPDOLBF);
		if (num2 != 0)
		{
			return num2;
		}
		int num3 = MDANKFBCFDK.OMLJOLDNBOE.DECAHODEMEC.CompareTo(KOKKONFAHHP.OMLJOLDNBOE.DECAHODEMEC);
		if (num3 == 0)
		{
			return MDANKFBCFDK.OMLJOLDNBOE.FELIKKDCHBJ.CompareTo(KOKKONFAHHP.OMLJOLDNBOE.FELIKKDCHBJ);
		}
		return num3;
	}

	public bool DKFBCMMBHFB(uint BELEJMIPJMO, out MFKHBIPFIKJ JJHIEGJDPCP)
	{
		if (FNPMNMIGANK.TryGetValue(BELEJMIPJMO, out var value))
		{
			JJHIEGJDPCP = value.OMLJOLDNBOE;
			return true;
		}
		bool flag = false;
		JJHIEGJDPCP = default;
		foreach (MFKHBIPFIKJ key in NKDOGPEDDLI.Keys)
		{
			if (key.DECAHODEMEC == BELEJMIPJMO && (!flag || key.FELIKKDCHBJ > JJHIEGJDPCP.FELIKKDCHBJ))
			{
				JJHIEGJDPCP = key;
				flag = true;
			}
		}
		return flag;
	}

	public List<uint> MGINHKCGLLB()
	{
		List<uint> list = new List<uint>(FJHIOMPOHHG);
		list.Sort();
		return list;
	}

	public void OIJIKNDDDPM()
	{
		NEIHLOCDCKJ = false;
		KPICFDAOKIL();
	}

	private bool NNKEDFOCCBP(BHOCEFCGHKB MOOIAKONNFG, CIMGEFIEKLF IMJEPJKHLDA, string CLPIBAHMDDP, string DKMPBDOFJNA, CGAGGOOPBHF KDIAENFNHGN, bool EFKAMBMEDKB)
	{
		NEBHGIIIPAJ hBPIDIGCCAA = NOAKAPAGHLE(default, MOOIAKONNFG, IMJEPJKHLDA, CLPIBAHMDDP, DKMPBDOFJNA, KDIAENFNHGN);
		HBHLJBAEPDK.KIPLBJAPPDH(hBPIDIGCCAA);
		FMNPDOGKMPD(hBPIDIGCCAA, EFKAMBMEDKB);
		return true;
	}

	public MFKHBIPFIKJ DDGCAGBOHIK(uint IMMJDDPMPDO, uint MHNEDBJJAJC, uint BELEJMIPJMO)
	{
		if (BELEJMIPJMO == 0)
		{
			return default;
		}
		BOOIGPBKJNB.Remove(BELEJMIPJMO);
		ECGAEICFABM.Add(IMMJDDPMPDO);
		if (MHNEDBJJAJC != 0)
		{
			FJHIOMPOHHG.Add(MHNEDBJJAJC);
		}
		CANCCHHBJIO.Add(BELEJMIPJMO);
		if (FNPMNMIGANK.TryGetValue(BELEJMIPJMO, out var value))
		{
			if (value.OMLJOLDNBOE.EEIHHPDOLBF == IMMJDDPMPDO && value.OMLJOLDNBOE.JMMBCAFFMFE == MHNEDBJJAJC)
			{
				return value.OMLJOLDNBOE;
			}
			PPHJMOHJBDH(value.OMLJOLDNBOE);
		}
		MFKHBIPFIKJ mFKHBIPFIKJ = new MFKHBIPFIKJ(IMMJDDPMPDO, MHNEDBJJAJC, BELEJMIPJMO, ++LPKDDLAODLJ);
		FNPMNMIGANK.set_Item(BELEJMIPJMO, new ECBNBIEMCKJ
		{
			OMLJOLDNBOE = mFKHBIPFIKJ
		});
		return mFKHBIPFIKJ;
	}

	private GIIJDCLJPBM CNDAKCHPBKP(MFKHBIPFIKJ JJHIEGJDPCP)
	{
		if (NKDOGPEDDLI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		MLNAMEAGNIJ();
		value = new GIIJDCLJPBM
		{
			OMLJOLDNBOE = JJHIEGJDPCP,
			BFNMHCFDELN = IHJNDLNKEPK.Active,
			AEMEIPKBABJ = JMBINPHMLIJ
		};
		NKDOGPEDDLI.Add(JJHIEGJDPCP, value);
		return value;
	}

	private bool JLMOCFGCCJA(MFKHBIPFIKJ JJHIEGJDPCP)
	{
		if (!NEIHLOCDCKJ || !MFOOLICKPJK(JJHIEGJDPCP))
		{
			return GBMPEDPAMIP(JJHIEGJDPCP.DECAHODEMEC);
		}
		return true;
	}

	private void PPHJMOHJBDH(MFKHBIPFIKJ JJHIEGJDPCP)
	{
		if (NKDOGPEDDLI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value.BFNMHCFDELN = IHJNDLNKEPK.Frozen;
		}
	}

	public void GDEKMFKIOGE(object AGFOOEIJDHF, uint BELEJMIPJMO)
	{
		if (AGFOOEIJDHF == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (BELEJMIPJMO == 0)
		{
			if (!PLKODBPEOAI.Remove(AGFOOEIJDHF))
			{
				return;
			}
		}
		else
		{
			if (PLKODBPEOAI.TryGetValue(AGFOOEIJDHF, out var value) && value == BELEJMIPJMO)
			{
				return;
			}
			PLKODBPEOAI.set_Item(AGFOOEIJDHF, BELEJMIPJMO);
		}
		KPICFDAOKIL();
	}

	private bool MFOOLICKPJK(MFKHBIPFIKJ JJHIEGJDPCP)
	{
		if (FOPIBMOJLDC != 0)
		{
			return JJHIEGJDPCP.JMMBCAFFMFE == FOPIBMOJLDC;
		}
		return false;
	}

	private COOLCLKCIHO()
	{
	}

	public void AELNCDPLDII()
	{
		List<MFKHBIPFIKJ> list = new List<MFKHBIPFIKJ>();
		foreach (KeyValuePair<MFKHBIPFIKJ, GIIJDCLJPBM> item in NKDOGPEDDLI)
		{
			if (item.Value.BFNMHCFDELN == IHJNDLNKEPK.Active && CJKJGHJFENA)
			{
				item.Value.NIJCKENBIHJ();
			}
			else
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			NKDOGPEDDLI.Remove(list.get_Item(i));
		}
		HBHLJBAEPDK.NIJCKENBIHJ();
	}

	private void KPICFDAOKIL()
	{
		bool flag = (PCLKIPPKHDH.JEKKLONAJKK = (HIIGJCANFIE.JEKKLONAJKK = CJKJGHJFENA));
		if (flag && !FJGPEJFNHOF)
		{
			PCLKIPPKHDH.IPGCBPDBGPE = (Action<string>)Delegate.Combine(PCLKIPPKHDH.IPGCBPDBGPE, new Action<string>(DEKOOPKGHHA));
			PCLKIPPKHDH.OIONPMGFGGK = 16;
			FJGPEJFNHOF = true;
		}
		else if (!flag && FJGPEJFNHOF)
		{
			PCLKIPPKHDH.IPGCBPDBGPE = (Action<string>)Delegate.Remove(PCLKIPPKHDH.IPGCBPDBGPE, new Action<string>(DEKOOPKGHHA));
			FJGPEJFNHOF = false;
		}
		foreach (GIIJDCLJPBM value in NKDOGPEDDLI.Values)
		{
			if (!JLMOCFGCCJA(value.OMLJOLDNBOE))
			{
				value.BFNMHCFDELN = IHJNDLNKEPK.Frozen;
			}
		}
	}

	public bool HGLLCMIKHHE(uint BELEJMIPJMO)
	{
		if (!CJKJGHJFENA || BELEJMIPJMO == 0 || BOOIGPBKJNB.Contains(BELEJMIPJMO))
		{
			return false;
		}
		MFKHBIPFIKJ jJHIEGJDPCP = PDHLCINHFNC(BELEJMIPJMO);
		return JLMOCFGCCJA(jJHIEGJDPCP);
	}

	public bool CFAGEAGKLIM(uint BELEJMIPJMO, BHOCEFCGHKB MOOIAKONNFG, CIMGEFIEKLF IMJEPJKHLDA, string CLPIBAHMDDP, string DKMPBDOFJNA, CGAGGOOPBHF KDIAENFNHGN = CGAGGOOPBHF.Info, bool EFKAMBMEDKB = false)
	{
		if (EMDJOLFHCFD.IMEHFOJFKKB.KFKNBJHFHGD(CLPIBAHMDDP))
		{
			JMEGHHFNDGI(BELEJMIPJMO);
			return false;
		}
		if (!CJKJGHJFENA)
		{
			return false;
		}
		if (BELEJMIPJMO == 0)
		{
			return NNKEDFOCCBP(MOOIAKONNFG, IMJEPJKHLDA, CLPIBAHMDDP, DKMPBDOFJNA, KDIAENFNHGN, EFKAMBMEDKB);
		}
		if (BOOIGPBKJNB.Contains(BELEJMIPJMO))
		{
			return false;
		}
		MFKHBIPFIKJ jJHIEGJDPCP = PDHLCINHFNC(BELEJMIPJMO);
		if (!JLMOCFGCCJA(jJHIEGJDPCP))
		{
			return false;
		}
		NEBHGIIIPAJ hBPIDIGCCAA = NOAKAPAGHLE(jJHIEGJDPCP, MOOIAKONNFG, IMJEPJKHLDA, CLPIBAHMDDP, DKMPBDOFJNA, KDIAENFNHGN);
		CNDAKCHPBKP(jJHIEGJDPCP).KIPLBJAPPDH(hBPIDIGCCAA);
		FMNPDOGKMPD(hBPIDIGCCAA, EFKAMBMEDKB);
		return true;
	}

	public void PBEMKELKKPM(uint MHNEDBJJAJC)
	{
		FOPIBMOJLDC = MHNEDBJJAJC;
	}

	private static void DEKOOPKGHHA(string ODKPJDPIGOE)
	{
		JOFBCPPKIEF.IMEHFOJFKKB.MICGBNKMJKE.MNGCNLJBDCF(PCLKIPPKHDH.DDDCGBPHHKN, ODKPJDPIGOE);
	}

	public List<uint> NOMCAJCOEJM()
	{
		List<uint> list = new List<uint>(ECGAEICFABM);
		list.Sort();
		return list;
	}

	private void MLNAMEAGNIJ()
	{
		int num = ((JOHNJFFNPKI < 1) ? 64 : JOHNJFFNPKI);
		if (NKDOGPEDDLI.Count < num)
		{
			return;
		}
		bool flag = false;
		MFKHBIPFIKJ key = default;
		long num2 = long.MaxValue;
		foreach (KeyValuePair<MFKHBIPFIKJ, GIIJDCLJPBM> item in NKDOGPEDDLI)
		{
			if (item.Value.BFNMHCFDELN == IHJNDLNKEPK.Frozen && item.Value.AEMEIPKBABJ < num2)
			{
				key = item.Key;
				num2 = item.Value.AEMEIPKBABJ;
				flag = true;
			}
		}
		if (flag)
		{
			NKDOGPEDDLI.Remove(key);
		}
	}

	private void FMNPDOGKMPD(NEBHGIIIPAJ HBPIDIGCCAA, bool EFKAMBMEDKB)
	{
		if (!EFKAMBMEDKB && DBAPLGLNCIC)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
	}

	public List<OFJDAIFPGKK> BJIGCMLDCEA()
	{
		List<OFJDAIFPGKK> list = new List<OFJDAIFPGKK>(NKDOGPEDDLI.Count);
		foreach (GIIJDCLJPBM value in NKDOGPEDDLI.Values)
		{
			if (MFOOLICKPJK(value.OMLJOLDNBOE))
			{
				list.Add(value.BPOPOGGLEFD());
			}
		}
		list.Sort(OBFDOIDPLJM);
		return list;
	}

	public void JMEGHHFNDGI(uint BELEJMIPJMO)
	{
		if (BELEJMIPJMO != 0)
		{
			if (FNPMNMIGANK.TryGetValue(BELEJMIPJMO, out var value))
			{
				FNPMNMIGANK.Remove(BELEJMIPJMO);
				PPHJMOHJBDH(value.OMLJOLDNBOE);
			}
			BOOIGPBKJNB.Add(BELEJMIPJMO);
		}
	}

	public List<OFJDAIFPGKK> LJIJMBIOMKA(uint MHNEDBJJAJC)
	{
		List<OFJDAIFPGKK> list = new List<OFJDAIFPGKK>();
		if (MHNEDBJJAJC == 0)
		{
			return list;
		}
		foreach (GIIJDCLJPBM value in NKDOGPEDDLI.Values)
		{
			if (value.OMLJOLDNBOE.JMMBCAFFMFE == MHNEDBJJAJC)
			{
				list.Add(value.BPOPOGGLEFD());
			}
		}
		list.Sort(OBFDOIDPLJM);
		return list;
	}

	public void HNBMELBCGKH(MFKHBIPFIKJ JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP.DECAHODEMEC != 0)
		{
			if (FNPMNMIGANK.TryGetValue(JJHIEGJDPCP.DECAHODEMEC, out var value) && value.OMLJOLDNBOE.Equals(JJHIEGJDPCP))
			{
				FNPMNMIGANK.Remove(JJHIEGJDPCP.DECAHODEMEC);
			}
			BOOIGPBKJNB.Add(JJHIEGJDPCP.DECAHODEMEC);
			PPHJMOHJBDH(JJHIEGJDPCP);
		}
	}

	public List<uint> AJBOGIDINEI()
	{
		List<uint> list = new List<uint>(CANCCHHBJIO);
		list.Sort();
		return list;
	}

	private NEBHGIIIPAJ NOAKAPAGHLE(MFKHBIPFIKJ JJHIEGJDPCP, BHOCEFCGHKB MOOIAKONNFG, CIMGEFIEKLF IMJEPJKHLDA, string CLPIBAHMDDP, string DKMPBDOFJNA, CGAGGOOPBHF KDIAENFNHGN)
	{
		return new NEBHGIIIPAJ
		{
			EJINJNLEOFD = ++JMBINPHMLIJ,
			FJGEBJEBPJG = DateTime.Now,
			JBKOCGAADFA = Time.frameCount,
			NENHHLCOHPF = JJHIEGJDPCP,
			MPGDGALNHOB = MOOIAKONNFG,
			FOGGPDJOKBP = IMJEPJKHLDA,
			LJGBNPFFJDM = KDIAENFNHGN,
			FKDGELDHGHP = (CLPIBAHMDDP ?? string.Empty),
			FDGEILFLDCM = (DKMPBDOFJNA ?? string.Empty)
		};
	}

	public List<NEBHGIIIPAJ> GEJBOBMHDCP()
	{
		return HBHLJBAEPDK.AOKHNOKFMIC();
	}

	private static BHOCEFCGHKB GPHOFNHLMJO(string AJNPHCGIAKE)
	{
		if (string.IsNullOrEmpty(AJNPHCGIAKE))
		{
			return BHOCEFCGHKB.Execution;
		}
		if (AJNPHCGIAKE.StartsWith("ani.", StringComparison.Ordinal) || AJNPHCGIAKE.StartsWith("fsm.", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "run.evt", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "move.anim", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "move.branch", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "turn.seg", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "turn.segEnd", StringComparison.Ordinal))
		{
			return BHOCEFCGHKB.Animation;
		}
		if (AJNPHCGIAKE.StartsWith("move.", StringComparison.Ordinal))
		{
			return BHOCEFCGHKB.Navigation;
		}
		if (AJNPHCGIAKE.StartsWith("bt.", StringComparison.Ordinal))
		{
			return BHOCEFCGHKB.Decision;
		}
		return BHOCEFCGHKB.Execution;
	}

	public List<NEBHGIIIPAJ> AOKHNOKFMIC(MFKHBIPFIKJ JJHIEGJDPCP)
	{
		if (!NKDOGPEDDLI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return new List<NEBHGIIIPAJ>();
		}
		return value.AOKHNOKFMIC();
	}

	public bool JKJNKFEFBEJ(uint BELEJMIPJMO, string AJNPHCGIAKE, string DMLAAAJAFLL, bool BOAGOHBBDAA)
	{
		return CFAGEAGKLIM(BELEJMIPJMO, GPHOFNHLMJO(AJNPHCGIAKE), CIMGEFIEKLF.TurnMoveProbe, AJNPHCGIAKE, DMLAAAJAFLL, BOAGOHBBDAA ? CGAGGOOPBHF.Warning : CGAGGOOPBHF.Info);
	}

	public bool GBMPEDPAMIP(uint BELEJMIPJMO)
	{
		if (BELEJMIPJMO != 0)
		{
			return PLKODBPEOAI.ContainsValue(BELEJMIPJMO);
		}
		return false;
	}

	private MFKHBIPFIKJ PDHLCINHFNC(uint BELEJMIPJMO)
	{
		if (FNPMNMIGANK.TryGetValue(BELEJMIPJMO, out var value))
		{
			return value.OMLJOLDNBOE;
		}
		return DDGCAGBOHIK(0u, 0u, BELEJMIPJMO);
	}

	public void MFCHBHCAILI()
	{
		NEIHLOCDCKJ = true;
		KPICFDAOKIL();
	}

	public bool ACLLHBGNOFA(MFKHBIPFIKJ JJHIEGJDPCP, out OFJDAIFPGKK CBJNHMPKKCN)
	{
		if (NKDOGPEDDLI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			CBJNHMPKKCN = value.BPOPOGGLEFD();
			return true;
		}
		CBJNHMPKKCN = default;
		return false;
	}
}
