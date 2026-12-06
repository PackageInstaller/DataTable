using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class JEHKGONBNID : JJLHGCCHEDD
{
	internal enum KFKAKPKKOKM
	{
		ExistingWins,
		IncomingWins,
		Cancellation,
		Fusion
	}

	internal struct EILCMFPKGGJ
	{
		public KFKAKPKKOKM NLCEOGLCJCH;

		public uint LJINBKAIEPB;

		public KNCABLHLMFD FHOGBCCJLMI;
	}

	private sealed class PMBPABNGPBP : IEqualityComparer<uint[]>
	{
		public static readonly PMBPABNGPBP IMEHFOJFKKB = new PMBPABNGPBP();

		public bool Equals(uint[] MDLJCPCEJCM, uint[] JNMGEKPDOCF)
		{
			if (MDLJCPCEJCM == JNMGEKPDOCF)
			{
				return true;
			}
			if (MDLJCPCEJCM == null || JNMGEKPDOCF == null || MDLJCPCEJCM.Length != JNMGEKPDOCF.Length)
			{
				return false;
			}
			for (int i = 0; i < MDLJCPCEJCM.Length; i++)
			{
				if (MDLJCPCEJCM[i] != JNMGEKPDOCF[i])
				{
					return false;
				}
			}
			return true;
		}

		public int GetHashCode(uint[] BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ == null)
			{
				return 0;
			}
			int num = 17;
			for (int i = 0; i < BPNAMLNEDMJ.Length; i++)
			{
				num = num * 31 + BPNAMLNEDMJ[i].GetHashCode();
			}
			return num;
		}

		public PMBPABNGPBP()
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

	public class EEMJMMGAHFD
	{
		internal uint EEKPIJAHOFK;

		internal uint BMIIGAFHLBN;

		internal uint[] EMFGIIGBGMJ;

		internal bool HEPHPENGOGD;

		internal uint AHNDMKFDFDH;

		internal string MEOONCINJDB;

		public EEMJMMGAHFD()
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

	internal class GANMPPFLMLD
	{
		public uint EEKPIJAHOFK;

		public uint EEIHHPDOLBF;

		[HideInInspector]
		public FMDHBBHPNCD GDCICIPFPMJ;

		public uint[] EMFGIIGBGMJ;

		public float ECPHDCOPOIK;

		public JJHIGFGHGMP HFMEINEPBBE;

		public Vector3 OCIPEFDNGOB;

		public Vector3 BMPKMJAHGJB;

		public NOIBENINIII FOGGPDJOKBP;

		public List<BKLKBBMDOEK> BNNBFGFAFLE;

		public readonly HashSet<NOIBENINIII> CPKAEMIMMKK = new HashSet<NOIBENINIII>();

		public readonly Dictionary<uint, CGKCOENJNOC> JEPNCEMPIPJ = new Dictionary<uint, CGKCOENJNOC>();

		public bool IOPBHEECAFM;

		private long HOHAFBGKICI = long.MinValue;

		public float EAEOCKOMKAO => OCIPEFDNGOB.x;

		public bool Update(float PHLIBECGKMO)
		{
			if (ECPHDCOPOIK > 0f)
			{
				ECPHDCOPOIK -= PHLIBECGKMO;
				if (ECPHDCOPOIK <= 0f)
				{
					ECPHDCOPOIK = 0f;
					return true;
				}
			}
			return false;
		}

		public void Start()
		{
			if (IOPBHEECAFM)
			{
				return;
			}
			MMFNHIGFJHO mMFNHIGFJHO = DMAIBPDOCDD.DFEEPCCOFGG;
			if (mMFNHIGFJHO != null && !(ECPHDCOPOIK <= 0f))
			{
				long num = mMFNHIGFJHO.JFMFGGHDKHK;
				if (HOHAFBGKICI != num)
				{
					HOHAFBGKICI = num;
					IOPBHEECAFM = mMFNHIGFJHO.DBDAFNGCGKE((int)EEKPIJAHOFK, BMPKMJAHGJB, OCIPEFDNGOB.x, EEIHHPDOLBF, CDIIGGJBEFF: true, OKDABHFINID: true);
				}
			}
		}

		public void CIHOBLAFLGL(bool CDIIGGJBEFF = true)
		{
			if (IOPBHEECAFM && DMAIBPDOCDD.DFEEPCCOFGG.PFMOICJIOCH((int)EEKPIJAHOFK, CDIIGGJBEFF))
			{
				IOPBHEECAFM = false;
			}
		}
	}

	private class KEFAOCAGPFD
	{
		public FMDHBBHPNCD MDOEPDEILIN;

		public uint[] PLLDDCKALDD;

		public List<KeyValuePair<uint, uint>> HEJPAHPHHAP;

		public KEFAOCAGPFD()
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

	internal class CGKCOENJNOC
	{
		public readonly FMDHBBHPNCD AKFBPHIKGDJ;

		public double BPOANGDNLAK;

		private readonly double[] MKBNBAKJEHP;

		private readonly bool[] BCJEJMAFACL;

		public CGKCOENJNOC(FMDHBBHPNCD OHOBGIGFMNL)
		{
			AKFBPHIKGDJ = OHOBGIGFMNL;
			MKBNBAKJEHP = new double[OHOBGIGFMNL.BKKGNJFELDE.Count];
			BCJEJMAFACL = new bool[OHOBGIGFMNL.BKKGNJFELDE.Count];
		}

		public bool POMKIHCGMOL(int JFDBEBMJNEE)
		{
			uint num = ((JFDBEBMJNEE < AKFBPHIKGDJ.HECKLMHMFAJ.Count) ? AKFBPHIKGDJ.HECKLMHMFAJ[JFDBEBMJNEE] : 0u);
			if (num == 0)
			{
				if (BCJEJMAFACL[JFDBEBMJNEE])
				{
					return false;
				}
				BCJEJMAFACL[JFDBEBMJNEE] = true;
				return true;
			}
			if (BPOANGDNLAK < MKBNBAKJEHP[JFDBEBMJNEE])
			{
				return false;
			}
			MKBNBAKJEHP[JFDBEBMJNEE] += (double)num / 1000.0;
			return true;
		}
	}

	private class DMFLJMMICOO
	{
		public JLNKGBCMHCC NBEKCGLKCBC;

		public IBEHPBKJDLP MDOEPDEILIN;

		public uint PHOAEDEJBAD;

		public uint CAHCKNCDAGB;

		public uint BAAKDNJOOFG;

		public readonly HashSet<uint> LPKGHIMNKIA = new HashSet<uint>();

		public string NLEEMLFPBCJ;

		public uint BLAAEKGHGPL;

		public string JNLEHAIGBBN;

		public bool FMBHCJAIICO;

		public readonly HashSet<uint> MLHKHDADGHK = new HashSet<uint>();

		public readonly HashSet<string> DJNJEKPMEHP = new HashSet<string>();

		public readonly Dictionary<uint, HMNNDEOKFCD> DIKIAIPKKEG = new Dictionary<uint, HMNNDEOKFCD>();
	}

	private struct PGALIGKNFNB
	{
		public uint JNFJNEEAJCN;

		public uint FEOKCOMBPNB;

		public Vector3 JEDMNALNNFD;

		public List<uint> GLGMPINFLGM;

		public uint KNJFNJDPMPC;

		public uint[] CODJJLADKEM;

		public uint BFCKHOCFGFN;

		public uint[] FIBDNKHGEKD;

		public NOIBENINIII KKGEHCPMFDC;

		public IBEHPBKJDLP MDOEPDEILIN;

		public uint PHOAEDEJBAD;
	}

	private struct BOOHGHMPEEG
	{
		public IBEHPBKJDLP MDOEPDEILIN;

		public uint PHOAEDEJBAD;

		public uint CHIDPBAKPLG;
	}

	[CompilerGenerated]
	private sealed class DHCKDLILGFC
	{
		public DMFLJMMICOO state;

		public DHCKDLILGFC()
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

		internal bool MMHLJMICLDO(EEMJMMGAHFD infusion)
		{
			if (infusion.BMIIGAFHLBN == state.CAHCKNCDAGB)
			{
				if (infusion.HEPHPENGOGD)
				{
					return infusion.AHNDMKFDFDH != 0;
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OOPNKJIAOBF
	{
		public uint sourceCampId;

		public DPKLNJOEOHC effectType;

		public GANMPPFLMLD grid;

		public OOPNKJIAOBF()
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

		internal bool IMNKECOGFOA(NOIBENINIII target)
		{
			if (target == null || target.PCEENLDJAOB || target.OOKDOHDEFMC)
			{
				return false;
			}
			GKLICMGGPHN gKLICMGGPHN = DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(sourceCampId, target.GMFACDDDBBA?.PMNKNAAFMAO ?? 0);
			switch (effectType)
			{
			case DPKLNJOEOHC.Self:
				return target == grid.FOGGPDJOKBP;
			case DPKLNJOEOHC.Enemy:
			case DPKLNJOEOHC.Enemies:
				if (target != grid.FOGGPDJOKBP)
				{
					return gKLICMGGPHN == GKLICMGGPHN.Hostile;
				}
				return false;
			case DPKLNJOEOHC.Ally:
			case DPKLNJOEOHC.Self_Allies:
				return gKLICMGGPHN == GKLICMGGPHN.Friendly;
			case DPKLNJOEOHC.Allies:
				if (target != grid.FOGGPDJOKBP)
				{
					return gKLICMGGPHN == GKLICMGGPHN.Friendly;
				}
				return false;
			case DPKLNJOEOHC.Any:
				return target != grid.FOGGPDJOKBP;
			default:
				return false;
			}
		}
	}

	[CompilerGenerated]
	private sealed class FLKLLGGHHJL
	{
		public JEHKGONBNID _003C_003E4__this;

		public GANMPPFLMLD grid;

		public Dictionary<NOIBENINIII, BOOHGHMPEEG> snapshots;

		public uint cellId;

		public FLKLLGGHHJL()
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

		internal bool KIJNLBDOFMF(NOIBENINIII target)
		{
			if (!_003C_003E4__this.LOPIAIPFIMD && grid.ECPHDCOPOIK > 0f && _003C_003E4__this.FOKDIJGHGEC.TryGetValue(grid.EEKPIJAHOFK, out var value) && value == grid && snapshots.TryGetValue(target, out var value2) && _003C_003E4__this.IDHHFNEKDFH(grid, target, cellId) && _003C_003E4__this.EPBKGADIDNM.TryGetValue(target, out var value3) && value3.MDOEPDEILIN == value2.MDOEPDEILIN && value3.PHOAEDEJBAD == value2.PHOAEDEJBAD)
			{
				return value3.BLAAEKGHGPL == value2.CHIDPBAKPLG;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class CECAFLANPPN
	{
		public PGALIGKNFNB captured;

		public FLKLLGGHHJL CS_0024_003C_003E8__locals1;

		public CECAFLANPPN()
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

		internal bool PCMHEECNENE(NOIBENINIII target)
		{
			if (!CS_0024_003C_003E8__locals1._003C_003E4__this.LOPIAIPFIMD && target == captured.KKGEHCPMFDC && CS_0024_003C_003E8__locals1._003C_003E4__this.FGKPDHHAKFI(target) && target.IJNFJPINLIL == captured.MDOEPDEILIN)
			{
				return captured.MDOEPDEILIN.IAFJDOGNNLM == captured.PHOAEDEJBAD;
			}
			return false;
		}
	}

	private const float LOIJACJEHFJ = 0.1f;

	private readonly Dictionary<uint[], Dictionary<uint[], KNCABLHLMFD>> JKDCNCFCPJH = new Dictionary<uint[], Dictionary<uint[], KNCABLHLMFD>>(PMBPABNGPBP.IMEHFOJFKKB);

	private readonly HashSet<JLNKGBCMHCC> MPKNHMKBFGE = new HashSet<JLNKGBCMHCC>();

	private readonly HashSet<JLNKGBCMHCC> FJCDPJLPBNE = new HashSet<JLNKGBCMHCC>();

	private readonly HashSet<JLNKGBCMHCC> MDADAHCIAIK = new HashSet<JLNKGBCMHCC>();

	private readonly List<JLNKGBCMHCC> GBDBGOEKMEN = new List<JLNKGBCMHCC>();

	private readonly List<JLNKGBCMHCC> FKFEAMIGAMF = new List<JLNKGBCMHCC>();

	private readonly HashSet<GANMPPFLMLD> ENKIMLHHCEK = new HashSet<GANMPPFLMLD>();

	private readonly List<GANMPPFLMLD> DFMIJPFPEKA = new List<GANMPPFLMLD>();

	private readonly List<GANMPPFLMLD> DOJMIHHBAEN = new List<GANMPPFLMLD>();

	private readonly List<GANMPPFLMLD> KGLBOAOHKJI = new List<GANMPPFLMLD>();

	private readonly HashSet<GANMPPFLMLD> JILDCLCJDOJ = new HashSet<GANMPPFLMLD>();

	private readonly List<GANMPPFLMLD> HPJEBMIAKCL = new List<GANMPPFLMLD>();

	private readonly Dictionary<uint, GANMPPFLMLD> FOKDIJGHGEC = new Dictionary<uint, GANMPPFLMLD>();

	private readonly Dictionary<uint, KEFAOCAGPFD> BHAHODPNEOP = new Dictionary<uint, KEFAOCAGPFD>();

	private readonly Dictionary<NOIBENINIII, DMFLJMMICOO> EPBKGADIDNM = new Dictionary<NOIBENINIII, DMFLJMMICOO>();

	private readonly HashSet<NOIBENINIII> CECHKJGJKDJ = new HashSet<NOIBENINIII>();

	private readonly List<NOIBENINIII> IACFPDDNIFD = new List<NOIBENINIII>();

	private readonly List<NOIBENINIII> IHHLFEFLNHK = new List<NOIBENINIII>();

	private readonly List<GANMPPFLMLD> BGFPECOOHIG = new List<GANMPPFLMLD>();

	private readonly List<EEMJMMGAHFD> ODKMJCNBGLJ = new List<EEMJMMGAHFD>(4);

	private readonly List<CGKCOENJNOC> HKKDDNDJAIM = new List<CGKCOENJNOC>();

	private readonly List<NOIBENINIII> GEKABJAGBLC = new List<NOIBENINIII>();

	private readonly HashSet<string> GBJMGMAJKAB = new HashSet<string>();

	private readonly List<PGALIGKNFNB> EIOPHONFAOI = new List<PGALIGKNFNB>();

	private uint BGPBHLNMGEL;

	private uint NCBKAJJBAPE;

	private float ACHJDAFNMFB;

	private bool AMFCGIOIGKL;

	private bool LOPIAIPFIMD;

	private void JAGENCAIHDA(NOIBENINIII IEELGIJIDAL, DMFLJMMICOO DCNCKLOKFJM)
	{
		foreach (GANMPPFLMLD item in ENKIMLHHCEK)
		{
			item.CPKAEMIMMKK.Remove(IEELGIJIDAL);
		}
		CECHKJGJKDJ.Remove(IEELGIJIDAL);
		DCNCKLOKFJM.MDOEPDEILIN?.NIJCKENBIHJ();
		DCNCKLOKFJM.DJNJEKPMEHP.Clear();
		DCNCKLOKFJM.LPKGHIMNKIA.Clear();
		DCNCKLOKFJM.MLHKHDADGHK.Clear();
		DCNCKLOKFJM.NLEEMLFPBCJ = null;
		DCNCKLOKFJM.BLAAEKGHGPL++;
		DCNCKLOKFJM.FMBHCJAIICO = false;
		FBPNCCFFLPM(IEELGIJIDAL, DCNCKLOKFJM);
	}

	private static void JPBNPKECLNE(NOIBENINIII IEELGIJIDAL, HMNNDEOKFCD OCHPJOOGPJG)
	{
		APKDFHKGHHC nPNJFEFMCEN = IEELGIJIDAL.NPNJFEFMCEN;
		if (nPNJFEFMCEN != null && nPNJFEFMCEN.KAMJGIKJPIL(OCHPJOOGPJG.MCECGOJNAPA) == OCHPJOOGPJG)
		{
			nPNJFEFMCEN.LLKMDLBHLIO(OCHPJOOGPJG.MCECGOJNAPA, 1);
		}
	}

	private static CGKCOENJNOC EBECCHMDALJ(GANMPPFLMLD JCMPGFFGENB, FMDHBBHPNCD OHOBGIGFMNL)
	{
		if (!JCMPGFFGENB.JEPNCEMPIPJ.TryGetValue(OHOBGIGFMNL.BJHIGAPDGBP, out var value))
		{
			value = new CGKCOENJNOC(OHOBGIGFMNL);
			JCMPGFFGENB.JEPNCEMPIPJ.Add(OHOBGIGFMNL.BJHIGAPDGBP, value);
		}
		return value;
	}

	private void IMEDDOAAEKA(NOIBENINIII IEELGIJIDAL)
	{
		DHCKDLILGFC CS_0024_003C_003E8__locals25 = new DHCKDLILGFC();
		CS_0024_003C_003E8__locals25.state = EPBKGADIDNM.get_Item(IEELGIJIDAL);
		IBEHPBKJDLP mDOEPDEILIN = CS_0024_003C_003E8__locals25.state.MDOEPDEILIN;
		KEFAOCAGPFD kEFAOCAGPFD = null;
		EEMJMMGAHFD jNLGJJPDOBC = null;
		uint num = 0u;
		string text = null;
		string text2 = CS_0024_003C_003E8__locals25.state.JNLEHAIGBBN;
		CS_0024_003C_003E8__locals25.state.FMBHCJAIICO = false;
		CS_0024_003C_003E8__locals25.state.MLHKHDADGHK.Clear();
		GBJMGMAJKAB.Clear();
		ODKMJCNBGLJ.Clear();
		ODKMJCNBGLJ.AddRange(mDOEPDEILIN.CDACENOOPMK);
		ODKMJCNBGLJ.Sort((EEMJMMGAHFD a, EEMJMMGAHFD b) => a.BMIIGAFHLBN.CompareTo(b.BMIIGAFHLBN));
		bool flag = ODKMJCNBGLJ.Any((EEMJMMGAHFD infusion) => infusion.BMIIGAFHLBN == CS_0024_003C_003E8__locals25.state.CAHCKNCDAGB && (!infusion.HEPHPENGOGD || infusion.AHNDMKFDFDH != 0));
		foreach (EEMJMMGAHFD item in ODKMJCNBGLJ)
		{
			bool flag2 = !item.HEPHPENGOGD;
			if ((!flag2 && item.AHNDMKFDFDH == 0) || !FOKDIJGHGEC.TryGetValue(item.BMIIGAFHLBN, out var value))
			{
				continue;
			}
			KEFAOCAGPFD kEFAOCAGPFD2 = FLCPPMPIOEJ(flag2 ? value.EEIHHPDOLBF : item.AHNDMKFDFDH);
			if (kEFAOCAGPFD2 == null)
			{
				continue;
			}
			string text3 = (flag2 ? item.EEKPIJAHOFK.ToString() : item.MEOONCINJDB);
			if (kEFAOCAGPFD == null)
			{
				KEFAOCAGPFD kEFAOCAGPFD3 = FLCPPMPIOEJ(CS_0024_003C_003E8__locals25.state.BAAKDNJOOFG);
				bool flag3 = kEFAOCAGPFD3 != null && PMBPABNGPBP.IMEHFOJFKKB.Equals(kEFAOCAGPFD3.PLLDDCKALDD, kEFAOCAGPFD2.PLLDDCKALDD);
				if ((!CS_0024_003C_003E8__locals25.state.FMBHCJAIICO && !flag) & flag3)
				{
					text2 = text3;
				}
				if (((((!CS_0024_003C_003E8__locals25.state.FMBHCJAIICO && value.EEKPIJAHOFK > CS_0024_003C_003E8__locals25.state.CAHCKNCDAGB) & flag2) && CS_0024_003C_003E8__locals25.state.LPKGHIMNKIA.Contains(item.EEKPIJAHOFK)) & flag3) && ACIPFGCIAED(value, IEELGIJIDAL, out var LAFOAACMBMJ))
				{
					foreach (uint key in CS_0024_003C_003E8__locals25.state.DIKIAIPKKEG.Keys)
					{
						if (ODEEEIGNOBG(kEFAOCAGPFD2, LAFOAACMBMJ, key))
						{
							CS_0024_003C_003E8__locals25.state.MLHKHDADGHK.Add(key);
						}
					}
				}
				kEFAOCAGPFD = kEFAOCAGPFD2;
				jNLGJJPDOBC = item;
				num = value.EEKPIJAHOFK;
				text = text3;
			}
			else
			{
				if (!JIGEFDGGFDD(kEFAOCAGPFD.MDOEPDEILIN.BJHIGAPDGBP, kEFAOCAGPFD2.MDOEPDEILIN.BJHIGAPDGBP, out var PBDLEPADONJ))
				{
					continue;
				}
				if (PBDLEPADONJ.FHOGBCCJLMI != null)
				{
					GMEJMIGAPLB(jNLGJJPDOBC);
					GMEJMIGAPLB(item);
					if (text2 != null && (text2 == text || text2 == text3))
					{
						CS_0024_003C_003E8__locals25.state.FMBHCJAIICO = true;
						text2 = null;
					}
					CS_0024_003C_003E8__locals25.state.MLHKHDADGHK.Clear();
					KNCABLHLMFD fHOGBCCJLMI = PBDLEPADONJ.FHOGBCCJLMI;
					text = fHOGBCCJLMI.BJHIGAPDGBP + "(" + text + "," + text3 + ")";
					GBJMGMAJKAB.Add(text);
					if (flag2 && KGLBOAOHKJI.Contains(value) && !CS_0024_003C_003E8__locals25.state.DJNJEKPMEHP.Contains(text) && fHOGBCCJLMI.GLGMPINFLGM.Count > 0)
					{
						EIOPHONFAOI.Add(new PGALIGKNFNB
						{
							JNFJNEEAJCN = value.EEKPIJAHOFK,
							FEOKCOMBPNB = num,
							JEDMNALNNFD = value.BMPKMJAHGJB,
							GLGMPINFLGM = fHOGBCCJLMI.GLGMPINFLGM.ToList(),
							KNJFNJDPMPC = kEFAOCAGPFD.MDOEPDEILIN.BJHIGAPDGBP,
							CODJJLADKEM = kEFAOCAGPFD.PLLDDCKALDD,
							BFCKHOCFGFN = kEFAOCAGPFD2.MDOEPDEILIN.BJHIGAPDGBP,
							FIBDNKHGEKD = kEFAOCAGPFD2.PLLDDCKALDD,
							KKGEHCPMFDC = IEELGIJIDAL,
							MDOEPDEILIN = mDOEPDEILIN,
							PHOAEDEJBAD = mDOEPDEILIN.IAFJDOGNNLM
						});
					}
				}
				else if (PMBPABNGPBP.IMEHFOJFKKB.Equals(kEFAOCAGPFD.PLLDDCKALDD, kEFAOCAGPFD2.PLLDDCKALDD))
				{
					if (flag2 && CS_0024_003C_003E8__locals25.state.LPKGHIMNKIA.Contains(item.EEKPIJAHOFK))
					{
						PPCNEFGNNNM(IEELGIJIDAL, CS_0024_003C_003E8__locals25.state, kEFAOCAGPFD, FOKDIJGHGEC.get_Item(num), kEFAOCAGPFD2, value);
					}
					if (PBDLEPADONJ.NLCEOGLCJCH == KFKAKPKKOKM.IncomingWins && text2 == text)
					{
						text2 = text3;
					}
				}
				else if (PBDLEPADONJ.NLCEOGLCJCH == KFKAKPKKOKM.IncomingWins)
				{
					CS_0024_003C_003E8__locals25.state.MLHKHDADGHK.Clear();
				}
				switch (PBDLEPADONJ.NLCEOGLCJCH)
				{
				case KFKAKPKKOKM.IncomingWins:
					kEFAOCAGPFD = kEFAOCAGPFD2;
					jNLGJJPDOBC = item;
					num = value.EEKPIJAHOFK;
					text = text3;
					break;
				case KFKAKPKKOKM.Cancellation:
					kEFAOCAGPFD = null;
					jNLGJJPDOBC = null;
					num = 0u;
					text = null;
					break;
				case KFKAKPKKOKM.Fusion:
					kEFAOCAGPFD = FLCPPMPIOEJ(PBDLEPADONJ.LJINBKAIEPB);
					jNLGJJPDOBC = ((kEFAOCAGPFD == null) ? null : item);
					num = ((kEFAOCAGPFD != null) ? value.EEKPIJAHOFK : 0u);
					if (kEFAOCAGPFD != null)
					{
						item.AHNDMKFDFDH = kEFAOCAGPFD.MDOEPDEILIN.BJHIGAPDGBP;
						item.MEOONCINJDB = text;
					}
					break;
				}
			}
		}
		uint num2 = kEFAOCAGPFD?.MDOEPDEILIN.BJHIGAPDGBP ?? 0;
		if (CS_0024_003C_003E8__locals25.state.NLEEMLFPBCJ != text || mDOEPDEILIN.PGNNHDMHAIK != num || mDOEPDEILIN.IJDDKOAONGF != num2)
		{
			CS_0024_003C_003E8__locals25.state.BLAAEKGHGPL++;
		}
		CS_0024_003C_003E8__locals25.state.NLEEMLFPBCJ = text;
		mDOEPDEILIN.PGNNHDMHAIK = num;
		mDOEPDEILIN.IJDDKOAONGF = num2;
		CS_0024_003C_003E8__locals25.state.LPKGHIMNKIA.Clear();
		CS_0024_003C_003E8__locals25.state.DJNJEKPMEHP.Clear();
		CS_0024_003C_003E8__locals25.state.DJNJEKPMEHP.UnionWith(GBJMGMAJKAB);
		if (kEFAOCAGPFD != null)
		{
			EBECCHMDALJ(FOKDIJGHGEC.get_Item(num), kEFAOCAGPFD.MDOEPDEILIN);
		}
	}

	private void MJJMFNPFDJA()
	{
		for (int i = 0; i < EIOPHONFAOI.Count; i++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			PGALIGKNFNB value = EIOPHONFAOI.get_Item(i);
			if (!FOKDIJGHGEC.TryGetValue(value.JNFJNEEAJCN, out var value2) || !KGLBOAOHKJI.Contains(value2))
			{
				continue;
			}
			foreach (uint item in value.GLGMPINFLGM)
			{
				if (LOPIAIPFIMD || !FGKPDHHAKFI(value.KKGEHCPMFDC) || value.KKGEHCPMFDC.IJNFJPINLIL != value.MDOEPDEILIN || value.MDOEPDEILIN.IAFJDOGNNLM != value.PHOAEDEJBAD || !value2.CPKAEMIMMKK.Contains(value.KKGEHCPMFDC) || !DDLJJFPBHAH(value2, value.KKGEHCPMFDC))
				{
					break;
				}
				GEKABJAGBLC.Clear();
				GEKABJAGBLC.Add(value.KKGEHCPMFDC);
				ALPAOGKHHKF(value.JNFJNEEAJCN, value.KNJFNJDPMPC, item, GEKABJAGBLC, value.JEDMNALNNFD, value);
			}
		}
		EIOPHONFAOI.Clear();
	}

	private void MHEAFMECBIB()
	{
		foreach (KeyValuePair<NOIBENINIII, DMFLJMMICOO> item in EPBKGADIDNM)
		{
			IBEHPBKJDLP iJNFJPINLIL = item.Key.IJNFJPINLIL;
			DMFLJMMICOO value = item.Value;
			if (iJNFJPINLIL != value.MDOEPDEILIN || (iJNFJPINLIL != null && iJNFJPINLIL.IAFJDOGNNLM != value.PHOAEDEJBAD))
			{
				JAGENCAIHDA(item.Key, value);
				if (LOPIAIPFIMD)
				{
					break;
				}
				value.MDOEPDEILIN = iJNFJPINLIL;
				value.PHOAEDEJBAD = iJNFJPINLIL?.IAFJDOGNNLM ?? 0;
				AMFCGIOIGKL = true;
			}
		}
	}

	private static void AMLMCDJOPAA(List<EEMJMMGAHFD> HKAOAFCKCIP, uint OEKPALNHHLG, HashSet<uint> ODHDNDLMAHB)
	{
		for (int num = HKAOAFCKCIP.Count - 1; num >= 0; num--)
		{
			if (HKAOAFCKCIP.get_Item(num).BMIIGAFHLBN == OEKPALNHHLG)
			{
				ODHDNDLMAHB.Remove(HKAOAFCKCIP.get_Item(num).EEKPIJAHOFK);
				HKAOAFCKCIP.RemoveAt(num);
			}
		}
	}

	public void BBLFBNKGGFJ(JLNKGBCMHCC AAKDAINNPBB)
	{
		if (!LOPIAIPFIMD && AAKDAINNPBB != null)
		{
			MDADAHCIAIK.Add(AAKDAINNPBB);
		}
	}

	private static bool ACIPFGCIAED(GANMPPFLMLD JCMPGFFGENB, NOIBENINIII IEELGIJIDAL, out uint LAFOAACMBMJ)
	{
		LAFOAACMBMJ = 0u;
		if (JCMPGFFGENB.FOGGPDJOKBP == null || JCMPGFFGENB.FOGGPDJOKBP.PCEENLDJAOB)
		{
			return false;
		}
		LAFOAACMBMJ = (uint)DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(JCMPGFFGENB.FOGGPDJOKBP.GMFACDDDBBA?.PMNKNAAFMAO ?? 0, IEELGIJIDAL.GMFACDDDBBA?.PMNKNAAFMAO ?? 0);
		return true;
	}

	public override void NHLCAJHFPLF()
	{
		if (LOPIAIPFIMD)
		{
			return;
		}
		HNJEKDIOLLO();
		if (LOPIAIPFIMD)
		{
			return;
		}
		MHEAFMECBIB();
		if (LOPIAIPFIMD)
		{
			return;
		}
		if (AMFCGIOIGKL)
		{
			AMFCGIOIGKL = false;
			BFEKKAMAJGB();
		}
		IACFPDDNIFD.Clear();
		IACFPDDNIFD.AddRange(CECHKJGJKDJ);
		CECHKJGJKDJ.Clear();
		for (int i = 0; i < IACFPDDNIFD.Count; i++)
		{
			NOIBENINIII nOIBENINIII = IACFPDDNIFD.get_Item(i);
			DMFLJMMICOO value;
			if (FGKPDHHAKFI(nOIBENINIII))
			{
				IMEDDOAAEKA(nOIBENINIII);
			}
			else if (EPBKGADIDNM.TryGetValue(nOIBENINIII, out value) && value.MDOEPDEILIN != null)
			{
				value.MDOEPDEILIN.PGNNHDMHAIK = 0u;
				value.MDOEPDEILIN.IJDDKOAONGF = 0u;
				value.NLEEMLFPBCJ = null;
				value.BLAAEKGHGPL++;
				value.LPKGHIMNKIA.Clear();
				value.MLHKHDADGHK.Clear();
				value.DJNJEKPMEHP.Clear();
			}
		}
		IHHLFEFLNHK.Clear();
		IHHLFEFLNHK.AddRange(EPBKGADIDNM.Keys);
		for (int j = 0; j < IHHLFEFLNHK.Count; j++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			NOIBENINIII nOIBENINIII2 = IHHLFEFLNHK.get_Item(j);
			if (EPBKGADIDNM.TryGetValue(nOIBENINIII2, out var value2))
			{
				OADFKEKDBJJ(nOIBENINIII2, value2);
			}
		}
		MJJMFNPFDJA();
		IHHLFEFLNHK.Clear();
		IHHLFEFLNHK.AddRange(EPBKGADIDNM.Keys);
		for (int k = 0; k < IHHLFEFLNHK.Count; k++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			NOIBENINIII nOIBENINIII3 = IHHLFEFLNHK.get_Item(k);
			if (EPBKGADIDNM.TryGetValue(nOIBENINIII3, out var value3))
			{
				HNFLNFOGJLD(nOIBENINIII3, value3);
			}
		}
		if (!LOPIAIPFIMD)
		{
			NEINIPLMCHL();
		}
	}

	public uint IFEIFJNMEHF(uint IHADGKONDPK, float IIHOOPNILOB, JJHIGFGHGMP FJGNLLKNIHD, Vector3 MICLJJNHJEA, Vector3 OPADFCOKLIM, NOIBENINIII IMJEPJKHLDA, List<BKLKBBMDOEK> HHKFHNHNIBE = null)
	{
		if (LOPIAIPFIMD)
		{
			return 0u;
		}
		KEFAOCAGPFD kEFAOCAGPFD = FLCPPMPIOEJ(IHADGKONDPK);
		if (kEFAOCAGPFD == null)
		{
			MLMGJKIELBH("Cell config not found, cell ID={0}", IHADGKONDPK);
			return 0u;
		}
		if (IMJEPJKHLDA != null)
		{
			if (IIHOOPNILOB > 0f)
			{
				IIHOOPNILOB *= 1f + IMJEPJKHLDA.EMNDFIBKDBE(KPNIDJECOML.CellTimeBoostRatio);
			}
			MICLJJNHJEA *= 1f + IMJEPJKHLDA.EMNDFIBKDBE(KPNIDJECOML.CellRangeBoostRatio);
		}
		GANMPPFLMLD gANMPPFLMLD = new GANMPPFLMLD
		{
			EEKPIJAHOFK = ++BGPBHLNMGEL,
			EEIHHPDOLBF = IHADGKONDPK,
			GDCICIPFPMJ = kEFAOCAGPFD.MDOEPDEILIN,
			EMFGIIGBGMJ = kEFAOCAGPFD.PLLDDCKALDD,
			ECPHDCOPOIK = IIHOOPNILOB,
			HFMEINEPBBE = FJGNLLKNIHD,
			OCIPEFDNGOB = MICLJJNHJEA,
			BMPKMJAHGJB = OPADFCOKLIM,
			FOGGPDJOKBP = IMJEPJKHLDA,
			BNNBFGFAFLE = HHKFHNHNIBE?.ConvertAll((BKLKBBMDOEK record) => record.Clone())
		};
		DOJMIHHBAEN.Add(gANMPPFLMLD);
		return gANMPPFLMLD.EEKPIJAHOFK;
	}

	private static bool ODEEEIGNOBG(KEFAOCAGPFD OHOBGIGFMNL, uint LAFOAACMBMJ, uint JDIOPLGDMBD)
	{
		if (OHOBGIGFMNL.HEJPAHPHHAP != null)
		{
			foreach (KeyValuePair<uint, uint> item in OHOBGIGFMNL.HEJPAHPHHAP)
			{
				if (item.Key == LAFOAACMBMJ && item.Value == JDIOPLGDMBD)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void MLMGJKIELBH(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		Debug.LogError("[ElementalGridSystem] " + string.Format(BBKGLKJHKAJ, FJOHFBDLKDH));
	}

	private void BFEKKAMAJGB()
	{
		BGFPECOOHIG.Clear();
		BGFPECOOHIG.AddRange(ENKIMLHHCEK);
		BGFPECOOHIG.Sort((GANMPPFLMLD a, GANMPPFLMLD b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF8*/;
		});
		for (int num = 0; num < BGFPECOOHIG.Count; num++)
		{
			GANMPPFLMLD gANMPPFLMLD = BGFPECOOHIG.get_Item(num);
			EBECCHMDALJ(gANMPPFLMLD, gANMPPFLMLD.GDCICIPFPMJ);
			foreach (KeyValuePair<NOIBENINIII, DMFLJMMICOO> item in EPBKGADIDNM)
			{
				NOIBENINIII key = item.Key;
				bool aHFKBCLPINB = FGKPDHHAKFI(key) && DDLJJFPBHAH(gANMPPFLMLD, key);
				HOMCHNNEIEP(gANMPPFLMLD, key, aHFKBCLPINB);
			}
		}
	}

	public void KDKIIMDDIBM(JLNKGBCMHCC AAKDAINNPBB)
	{
		if (!LOPIAIPFIMD && AAKDAINNPBB != null)
		{
			FJCDPJLPBNE.Add(AAKDAINNPBB);
		}
	}

	private static void FBPNCCFFLPM(NOIBENINIII IEELGIJIDAL, DMFLJMMICOO DCNCKLOKFJM)
	{
		DCNCKLOKFJM.CAHCKNCDAGB = 0u;
		DCNCKLOKFJM.BAAKDNJOOFG = 0u;
		DCNCKLOKFJM.JNLEHAIGBBN = null;
		if (DCNCKLOKFJM.DIKIAIPKKEG.Count != 0)
		{
			HMNNDEOKFCD[] array = DCNCKLOKFJM.DIKIAIPKKEG.Values.ToArray();
			DCNCKLOKFJM.DIKIAIPKKEG.Clear();
			HMNNDEOKFCD[] array2 = array;
			foreach (HMNNDEOKFCD oCHPJOOGPJG in array2)
			{
				JPBNPKECLNE(IEELGIJIDAL, oCHPJOOGPJG);
			}
		}
	}

	private bool CIOMNLOOOMB(NOIBENINIII IEELGIJIDAL, DMFLJMMICOO DCNCKLOKFJM, out GANMPPFLMLD JCMPGFFGENB, out KEFAOCAGPFD OHOBGIGFMNL, out uint LAFOAACMBMJ)
	{
		JCMPGFFGENB = null;
		OHOBGIGFMNL = null;
		LAFOAACMBMJ = 0u;
		IBEHPBKJDLP mDOEPDEILIN = DCNCKLOKFJM.MDOEPDEILIN;
		if (!FGKPDHHAKFI(IEELGIJIDAL) || mDOEPDEILIN == null || IEELGIJIDAL.NPNJFEFMCEN == null || IEELGIJIDAL.IJNFJPINLIL != mDOEPDEILIN || !FOKDIJGHGEC.TryGetValue(mDOEPDEILIN.PGNNHDMHAIK, out JCMPGFFGENB) || !IDHHFNEKDFH(JCMPGFFGENB, IEELGIJIDAL, mDOEPDEILIN.IJDDKOAONGF) || !ACIPFGCIAED(JCMPGFFGENB, IEELGIJIDAL, out LAFOAACMBMJ))
		{
			return false;
		}
		OHOBGIGFMNL = FLCPPMPIOEJ(mDOEPDEILIN.IJDDKOAONGF);
		return OHOBGIGFMNL != null;
	}

	private void HOMCHNNEIEP(GANMPPFLMLD JCMPGFFGENB, NOIBENINIII IEELGIJIDAL, bool AHFKBCLPINB)
	{
		if (JCMPGFFGENB.CPKAEMIMMKK.Contains(IEELGIJIDAL) == AHFKBCLPINB)
		{
			return;
		}
		IBEHPBKJDLP iJNFJPINLIL = IEELGIJIDAL.IJNFJPINLIL;
		DMFLJMMICOO dMFLJMMICOO = EPBKGADIDNM.get_Item(IEELGIJIDAL);
		if (AHFKBCLPINB)
		{
			JCMPGFFGENB.CPKAEMIMMKK.Add(IEELGIJIDAL);
			EEMJMMGAHFD eEMJMMGAHFD = new EEMJMMGAHFD
			{
				EEKPIJAHOFK = ++NCBKAJJBAPE,
				BMIIGAFHLBN = JCMPGFFGENB.EEKPIJAHOFK,
				EMFGIIGBGMJ = JCMPGFFGENB.EMFGIIGBGMJ
			};
			iJNFJPINLIL.CDACENOOPMK.Add(eEMJMMGAHFD);
			dMFLJMMICOO.LPKGHIMNKIA.Add(eEMJMMGAHFD.EEKPIJAHOFK);
		}
		else
		{
			JCMPGFFGENB.CPKAEMIMMKK.Remove(IEELGIJIDAL);
			if (iJNFJPINLIL != null)
			{
				AMLMCDJOPAA(iJNFJPINLIL.CDACENOOPMK, JCMPGFFGENB.EEKPIJAHOFK, dMFLJMMICOO.LPKGHIMNKIA);
			}
		}
		CECHKJGJKDJ.Add(IEELGIJIDAL);
	}

	private bool IDHHFNEKDFH(GANMPPFLMLD JCMPGFFGENB, NOIBENINIII IEELGIJIDAL, uint IHADGKONDPK)
	{
		if (FGKPDHHAKFI(IEELGIJIDAL) && JCMPGFFGENB.CPKAEMIMMKK.Contains(IEELGIJIDAL) && IEELGIJIDAL.IJNFJPINLIL.PGNNHDMHAIK == JCMPGFFGENB.EEKPIJAHOFK)
		{
			return IEELGIJIDAL.IJNFJPINLIL.IJDDKOAONGF == IHADGKONDPK;
		}
		return false;
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		if (LOPIAIPFIMD)
		{
			return;
		}
		foreach (GANMPPFLMLD item in ENKIMLHHCEK)
		{
			if (item.Update(PHLIBECGKMO))
			{
				JILDCLCJDOJ.Add(item);
				continue;
			}
			foreach (CGKCOENJNOC value in item.JEPNCEMPIPJ.Values)
			{
				value.BPOANGDNLAK += PHLIBECGKMO;
			}
		}
		ACHJDAFNMFB += PHLIBECGKMO;
		if (ACHJDAFNMFB >= 0.1f)
		{
			ACHJDAFNMFB %= 0.1f;
			AMFCGIOIGKL = true;
		}
	}

	private Predicate<NOIBENINIII> JCJEOIKDOGP(GANMPPFLMLD JCMPGFFGENB, uint IHADGKONDPK, List<NOIBENINIII> FCCLKAPJDNH, PGALIGKNFNB? AGJAFOOHPFO)
	{
		FLKLLGGHHJL CS_0024_003C_003E8__locals16 = new FLKLLGGHHJL();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.grid = JCMPGFFGENB;
		CS_0024_003C_003E8__locals16.cellId = IHADGKONDPK;
		if (AGJAFOOHPFO.HasValue)
		{
			CECAFLANPPN cECAFLANPPN = new CECAFLANPPN();
			cECAFLANPPN.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals16;
			cECAFLANPPN.captured = AGJAFOOHPFO.Value;
			return (NOIBENINIII target) => !cECAFLANPPN.CS_0024_003C_003E8__locals1._003C_003E4__this.LOPIAIPFIMD && target == cECAFLANPPN.captured.KKGEHCPMFDC && cECAFLANPPN.CS_0024_003C_003E8__locals1._003C_003E4__this.FGKPDHHAKFI(target) && target.IJNFJPINLIL == cECAFLANPPN.captured.MDOEPDEILIN && cECAFLANPPN.captured.MDOEPDEILIN.IAFJDOGNNLM == cECAFLANPPN.captured.PHOAEDEJBAD;
		}
		CS_0024_003C_003E8__locals16.snapshots = new Dictionary<NOIBENINIII, BOOHGHMPEEG>(FCCLKAPJDNH.Count);
		foreach (NOIBENINIII item in FCCLKAPJDNH)
		{
			if (EPBKGADIDNM.TryGetValue(item, out var value))
			{
				CS_0024_003C_003E8__locals16.snapshots.set_Item(item, new BOOHGHMPEEG
				{
					MDOEPDEILIN = value.MDOEPDEILIN,
					PHOAEDEJBAD = value.PHOAEDEJBAD,
					CHIDPBAKPLG = value.BLAAEKGHGPL
				});
			}
		}
		return (NOIBENINIII target) => !CS_0024_003C_003E8__locals16._003C_003E4__this.LOPIAIPFIMD && CS_0024_003C_003E8__locals16.grid.ECPHDCOPOIK > 0f && CS_0024_003C_003E8__locals16._003C_003E4__this.FOKDIJGHGEC.TryGetValue(CS_0024_003C_003E8__locals16.grid.EEKPIJAHOFK, out var value2) && value2 == CS_0024_003C_003E8__locals16.grid && CS_0024_003C_003E8__locals16.snapshots.TryGetValue(target, out var value3) && CS_0024_003C_003E8__locals16._003C_003E4__this.IDHHFNEKDFH(CS_0024_003C_003E8__locals16.grid, target, CS_0024_003C_003E8__locals16.cellId) && CS_0024_003C_003E8__locals16._003C_003E4__this.EPBKGADIDNM.TryGetValue(target, out var value4) && value4.MDOEPDEILIN == value3.MDOEPDEILIN && value4.PHOAEDEJBAD == value3.PHOAEDEJBAD && value4.BLAAEKGHGPL == value3.CHIDPBAKPLG;
	}

	internal bool JIGEFDGGFDD(uint IAHMCDJIAFA, uint ANFGNFAIFIK, out EILCMFPKGGJ PBDLEPADONJ)
	{
		PBDLEPADONJ = default;
		KEFAOCAGPFD kEFAOCAGPFD = FLCPPMPIOEJ(IAHMCDJIAFA);
		KEFAOCAGPFD kEFAOCAGPFD2 = FLCPPMPIOEJ(ANFGNFAIFIK);
		if (kEFAOCAGPFD == null || kEFAOCAGPFD2 == null)
		{
			return false;
		}
		if (KDEDHFNFIEM(kEFAOCAGPFD.PLLDDCKALDD, kEFAOCAGPFD2.PLLDDCKALDD, out var AGJAFOOHPFO))
		{
			bool flag = AGJAFOOHPFO.NLCEOGLCJCH == 1;
			PBDLEPADONJ = new EILCMFPKGGJ
			{
				NLCEOGLCJCH = (flag ? KFKAKPKKOKM.Fusion : KFKAKPKKOKM.Cancellation),
				LJINBKAIEPB = (flag ? AGJAFOOHPFO.JAEAGGNICAA : 0u),
				FHOGBCCJLMI = AGJAFOOHPFO
			};
			return true;
		}
		bool flag2 = !CIGJGKOILEH(kEFAOCAGPFD.MDOEPDEILIN.HMPPCEPNKFM, kEFAOCAGPFD2.PLLDDCKALDD) && (CIGJGKOILEH(kEFAOCAGPFD2.MDOEPDEILIN.APODGNMKILB, kEFAOCAGPFD.PLLDDCKALDD) || kEFAOCAGPFD2.MDOEPDEILIN.AKGLKHCFCON >= kEFAOCAGPFD.MDOEPDEILIN.AKGLKHCFCON);
		PBDLEPADONJ = new EILCMFPKGGJ
		{
			NLCEOGLCJCH = (flag2 ? KFKAKPKKOKM.IncomingWins : KFKAKPKKOKM.ExistingWins),
			LJINBKAIEPB = (flag2 ? kEFAOCAGPFD2.MDOEPDEILIN.BJHIGAPDGBP : kEFAOCAGPFD.MDOEPDEILIN.BJHIGAPDGBP)
		};
		return true;
	}

	private bool KDEDHFNFIEM(uint[] MJCFPGBDPKB, uint[] BBHHMDODMOE, out KNCABLHLMFD AGJAFOOHPFO)
	{
		AGJAFOOHPFO = null;
		if (MJCFPGBDPKB != null && BBHHMDODMOE != null && JKDCNCFCPJH.TryGetValue(MJCFPGBDPKB, out var value))
		{
			return value.TryGetValue(BBHHMDODMOE, out AGJAFOOHPFO);
		}
		return false;
	}

	private KEFAOCAGPFD NHFKHLNFAJA(FMDHBBHPNCD OHOBGIGFMNL)
	{
		KEFAOCAGPFD kEFAOCAGPFD = new KEFAOCAGPFD
		{
			MDOEPDEILIN = OHOBGIGFMNL,
			PLLDDCKALDD = OHOBGIGFMNL.HFJDGJKAABE.ToArray(),
			HEJPAHPHHAP = OHOBGIGFMNL.OJAPPDNHOEN.IHDGGACEADH<uint, uint>()
		};
		BHAHODPNEOP.set_Item(OHOBGIGFMNL.BJHIGAPDGBP, kEFAOCAGPFD);
		return kEFAOCAGPFD;
	}

	private KEFAOCAGPFD FLCPPMPIOEJ(uint IHADGKONDPK)
	{
		if (IHADGKONDPK == 0)
		{
			return null;
		}
		if (BHAHODPNEOP.TryGetValue(IHADGKONDPK, out var value))
		{
			return value;
		}
		FMDHBBHPNCD dataById = LKPKEOCIFAI.KHLABEMHJGP.GetDataById(IHADGKONDPK);
		if (dataById != null)
		{
			return NHFKHLNFAJA(dataById);
		}
		BHAHODPNEOP.set_Item(IHADGKONDPK, (KEFAOCAGPFD)null);
		return null;
	}

	public override void LPGHBBNLIFA()
	{
		LOPIAIPFIMD = false;
		LKPKEOCIFAI.KHLABEMHJGP.ForcePreLoadAll();
		foreach (FMDHBBHPNCD item in LKPKEOCIFAI.KHLABEMHJGP.GetList())
		{
			NHFKHLNFAJA(item);
		}
		LKPKEOCIFAI.DKDOJDLPNDE.ForcePreLoadAll();
		foreach (KNCABLHLMFD item2 in LKPKEOCIFAI.DKDOJDLPNDE.GetList())
		{
			if (DPLAKFGKIDC(item2))
			{
				uint[] key = item2.KAHFIGNOOLA.ToArray();
				uint[] key2 = item2.JMEICFJDPEA.ToArray();
				if (!JKDCNCFCPJH.TryGetValue(key, out var value))
				{
					value = new Dictionary<uint[], KNCABLHLMFD>(PMBPABNGPBP.IMEHFOJFKKB);
					JKDCNCFCPJH.Add(key, value);
				}
				if (value.TryGetValue(key2, out var value2))
				{
					MLMGJKIELBH("Duplicate reaction config, original ID={0}, duplicate ID={1}", value2.BJHIGAPDGBP, item2.BJHIGAPDGBP);
				}
				else
				{
					value.Add(key2, item2);
				}
			}
		}
	}

	private static void PPCNEFGNNNM(NOIBENINIII IEELGIJIDAL, DMFLJMMICOO DCNCKLOKFJM, KEFAOCAGPFD OEGKGAFFDKL, GANMPPFLMLD CFLMICJJPCA, KEFAOCAGPFD AELCNKBMPLD, GANMPPFLMLD AOBHCCNFNGK)
	{
		if (OEGKGAFFDKL.HEJPAHPHHAP == null || AELCNKBMPLD.HEJPAHPHHAP == null || !ACIPFGCIAED(CFLMICJJPCA, IEELGIJIDAL, out var LAFOAACMBMJ) || !ACIPFGCIAED(AOBHCCNFNGK, IEELGIJIDAL, out var LAFOAACMBMJ2))
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in AELCNKBMPLD.HEJPAHPHHAP)
		{
			if (item.Key == LAFOAACMBMJ2 && ODEEEIGNOBG(OEGKGAFFDKL, LAFOAACMBMJ, item.Value))
			{
				DCNCKLOKFJM.MLHKHDADGHK.Add(item.Value);
			}
		}
	}

	private void OADFKEKDBJJ(NOIBENINIII IEELGIJIDAL, DMFLJMMICOO DCNCKLOKFJM)
	{
		if (!CIOMNLOOOMB(IEELGIJIDAL, DCNCKLOKFJM, out var _, out var OHOBGIGFMNL, out var LAFOAACMBMJ))
		{
			FBPNCCFFLPM(IEELGIJIDAL, DCNCKLOKFJM);
			return;
		}
		KEFAOCAGPFD kEFAOCAGPFD = FLCPPMPIOEJ(DCNCKLOKFJM.BAAKDNJOOFG);
		if (DCNCKLOKFJM.FMBHCJAIICO || kEFAOCAGPFD == null || !PMBPABNGPBP.IMEHFOJFKKB.Equals(kEFAOCAGPFD.PLLDDCKALDD, OHOBGIGFMNL.PLLDDCKALDD))
		{
			FBPNCCFFLPM(IEELGIJIDAL, DCNCKLOKFJM);
		}
		else
		{
			if (DCNCKLOKFJM.DIKIAIPKKEG.Count == 0)
			{
				return;
			}
			HMNNDEOKFCD[] array = null;
			foreach (HMNNDEOKFCD value in DCNCKLOKFJM.DIKIAIPKKEG.Values)
			{
				if (IEELGIJIDAL.NPNJFEFMCEN.KAMJGIKJPIL(value.MCECGOJNAPA) != value || !ODEEEIGNOBG(OHOBGIGFMNL, LAFOAACMBMJ, value.MCECGOJNAPA))
				{
					array = DCNCKLOKFJM.DIKIAIPKKEG.Values.ToArray();
					break;
				}
			}
			if (array == null)
			{
				return;
			}
			HMNNDEOKFCD[] array2 = array;
			foreach (HMNNDEOKFCD hMNNDEOKFCD in array2)
			{
				if (IEELGIJIDAL.NPNJFEFMCEN.KAMJGIKJPIL(hMNNDEOKFCD.MCECGOJNAPA) != hMNNDEOKFCD || !ODEEEIGNOBG(OHOBGIGFMNL, LAFOAACMBMJ, hMNNDEOKFCD.MCECGOJNAPA))
				{
					DCNCKLOKFJM.DIKIAIPKKEG.Remove(hMNNDEOKFCD.MCECGOJNAPA);
					JPBNPKECLNE(IEELGIJIDAL, hMNNDEOKFCD);
					if (LOPIAIPFIMD)
					{
						break;
					}
				}
			}
		}
	}

	private void HNJEKDIOLLO()
	{
		GBDBGOEKMEN.Clear();
		GBDBGOEKMEN.AddRange(FJCDPJLPBNE);
		FJCDPJLPBNE.Clear();
		FKFEAMIGAMF.Clear();
		FKFEAMIGAMF.AddRange(MDADAHCIAIK);
		MDADAHCIAIK.Clear();
		KGLBOAOHKJI.Clear();
		KGLBOAOHKJI.AddRange(DOJMIHHBAEN);
		DOJMIHHBAEN.Clear();
		HPJEBMIAKCL.Clear();
		HPJEBMIAKCL.AddRange(JILDCLCJDOJ);
		JILDCLCJDOJ.Clear();
		for (int i = 0; i < GBDBGOEKMEN.Count; i++)
		{
			JLNKGBCMHCC jLNKGBCMHCC = GBDBGOEKMEN.get_Item(i);
			if (jLNKGBCMHCC?.GIHKAGKCKEL != null && MPKNHMKBFGE.Add(jLNKGBCMHCC))
			{
				if (!EPBKGADIDNM.TryGetValue(jLNKGBCMHCC.GIHKAGKCKEL, out var value))
				{
					value = new DMFLJMMICOO();
					EPBKGADIDNM.Add(jLNKGBCMHCC.GIHKAGKCKEL, value);
				}
				value.NBEKCGLKCBC = jLNKGBCMHCC;
				AMFCGIOIGKL = true;
			}
		}
		for (int j = 0; j < FKFEAMIGAMF.Count; j++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			JLNKGBCMHCC jLNKGBCMHCC2 = FKFEAMIGAMF.get_Item(j);
			MPKNHMKBFGE.Remove(jLNKGBCMHCC2);
			if (jLNKGBCMHCC2?.GIHKAGKCKEL != null && EPBKGADIDNM.TryGetValue(jLNKGBCMHCC2.GIHKAGKCKEL, out var value2) && value2.NBEKCGLKCBC == jLNKGBCMHCC2)
			{
				JAGENCAIHDA(jLNKGBCMHCC2.GIHKAGKCKEL, value2);
				EPBKGADIDNM.Remove(jLNKGBCMHCC2.GIHKAGKCKEL);
			}
		}
		for (int k = 0; k < HPJEBMIAKCL.Count; k++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			GANMPPFLMLD gANMPPFLMLD = HPJEBMIAKCL.get_Item(k);
			foreach (NOIBENINIII item in gANMPPFLMLD.CPKAEMIMMKK)
			{
				if (EPBKGADIDNM.TryGetValue(item, out var value3) && value3.MDOEPDEILIN != null)
				{
					AMLMCDJOPAA(value3.MDOEPDEILIN.CDACENOOPMK, gANMPPFLMLD.EEKPIJAHOFK, value3.LPKGHIMNKIA);
					CECHKJGJKDJ.Add(item);
				}
			}
			gANMPPFLMLD.CPKAEMIMMKK.Clear();
			gANMPPFLMLD.JEPNCEMPIPJ.Clear();
			ENKIMLHHCEK.Remove(gANMPPFLMLD);
			DFMIJPFPEKA.Remove(gANMPPFLMLD);
			FOKDIJGHGEC.Remove(gANMPPFLMLD.EEKPIJAHOFK);
			gANMPPFLMLD.CIHOBLAFLGL();
		}
		for (int l = 0; l < DFMIJPFPEKA.Count; l++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			GANMPPFLMLD gANMPPFLMLD2 = DFMIJPFPEKA.get_Item(l);
			if (!gANMPPFLMLD2.IOPBHEECAFM && gANMPPFLMLD2.ECPHDCOPOIK > 0f)
			{
				gANMPPFLMLD2.Start();
			}
			if (gANMPPFLMLD2.IOPBHEECAFM || gANMPPFLMLD2.ECPHDCOPOIK <= 0f)
			{
				DFMIJPFPEKA.RemoveAt(l--);
			}
		}
		for (int m = 0; m < KGLBOAOHKJI.Count; m++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			GANMPPFLMLD gANMPPFLMLD3 = KGLBOAOHKJI.get_Item(m);
			if (!(gANMPPFLMLD3.ECPHDCOPOIK <= 0f))
			{
				ENKIMLHHCEK.Add(gANMPPFLMLD3);
				FOKDIJGHGEC.Add(gANMPPFLMLD3.EEKPIJAHOFK, gANMPPFLMLD3);
				AMFCGIOIGKL = true;
				gANMPPFLMLD3.Start();
				if (!gANMPPFLMLD3.IOPBHEECAFM)
				{
					DFMIJPFPEKA.Add(gANMPPFLMLD3);
				}
			}
		}
	}

	private void NEINIPLMCHL()
	{
		BGFPECOOHIG.Clear();
		BGFPECOOHIG.AddRange(ENKIMLHHCEK);
		BGFPECOOHIG.Sort((GANMPPFLMLD a, GANMPPFLMLD b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF8*/;
		});
		for (int num = 0; num < BGFPECOOHIG.Count; num++)
		{
			if (LOPIAIPFIMD)
			{
				break;
			}
			GANMPPFLMLD gANMPPFLMLD = BGFPECOOHIG.get_Item(num);
			HKKDDNDJAIM.Clear();
			HKKDDNDJAIM.AddRange(gANMPPFLMLD.JEPNCEMPIPJ.Values);
			for (int num2 = 0; num2 < HKKDDNDJAIM.Count; num2++)
			{
				if (LOPIAIPFIMD)
				{
					break;
				}
				CGKCOENJNOC cGKCOENJNOC = HKKDDNDJAIM.get_Item(num2);
				for (int num3 = 0; num3 < cGKCOENJNOC.AKFBPHIKGDJ.BKKGNJFELDE.Count; num3++)
				{
					if (LOPIAIPFIMD)
					{
						break;
					}
					while (!LOPIAIPFIMD && cGKCOENJNOC.POMKIHCGMOL(num3))
					{
						GEKABJAGBLC.Clear();
						foreach (NOIBENINIII item in gANMPPFLMLD.CPKAEMIMMKK)
						{
							if (IDHHFNEKDFH(gANMPPFLMLD, item, cGKCOENJNOC.AKFBPHIKGDJ.BJHIGAPDGBP))
							{
								GEKABJAGBLC.Add(item);
							}
						}
						ALPAOGKHHKF(gANMPPFLMLD.EEKPIJAHOFK, cGKCOENJNOC.AKFBPHIKGDJ.BJHIGAPDGBP, cGKCOENJNOC.AKFBPHIKGDJ.BKKGNJFELDE[num3], GEKABJAGBLC, gANMPPFLMLD.BMPKMJAHGJB);
					}
				}
			}
		}
	}

	private static bool CIGJGKOILEH(IList<uint> FJHGPGFENMA, uint[] BNCPNBFJPAG)
	{
		for (int i = 0; i < FJHGPGFENMA.Count; i++)
		{
			for (int j = 0; j < BNCPNBFJPAG.Length; j++)
			{
				if (FJHGPGFENMA.get_Item(i) == BNCPNBFJPAG[j])
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void GMEJMIGAPLB(EEMJMMGAHFD JNLGJJPDOBC)
	{
		JNLGJJPDOBC.HEPHPENGOGD = true;
		JNLGJJPDOBC.AHNDMKFDFDH = 0u;
		JNLGJJPDOBC.MEOONCINJDB = null;
	}

	private bool FGKPDHHAKFI(NOIBENINIII IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && !IEELGIJIDAL.PCEENLDJAOB)
		{
			AGHPFPLIHLN eFNIKCHMADF = IEELGIJIDAL.EFNIKCHMADF;
			if ((eFNIKCHMADF == null || !eFNIKCHMADF.LADOMFNPHAO) && EPBKGADIDNM.TryGetValue(IEELGIJIDAL, out var value) && value.NBEKCGLKCBC != null && !MDADAHCIAIK.Contains(value.NBEKCGLKCBC) && value.MDOEPDEILIN != null && value.MDOEPDEILIN == IEELGIJIDAL.IJNFJPINLIL)
			{
				return value.PHOAEDEJBAD == value.MDOEPDEILIN.IAFJDOGNNLM;
			}
		}
		return false;
	}

	public override void PAKCEIGMFDA()
	{
	}

	public override void GCOIBHGFMOC()
	{
		if (LOPIAIPFIMD)
		{
			return;
		}
		LOPIAIPFIMD = true;
		foreach (KeyValuePair<NOIBENINIII, DMFLJMMICOO> item in EPBKGADIDNM)
		{
			FBPNCCFFLPM(item.Key, item.Value);
			item.Value.LPKGHIMNKIA.Clear();
			item.Value.MLHKHDADGHK.Clear();
			item.Value.MDOEPDEILIN?.NIJCKENBIHJ();
		}
		foreach (GANMPPFLMLD item2 in ENKIMLHHCEK)
		{
			item2.CIHOBLAFLGL(CDIIGGJBEFF: false);
			item2.CPKAEMIMMKK.Clear();
			item2.JEPNCEMPIPJ.Clear();
		}
		EPBKGADIDNM.Clear();
		MPKNHMKBFGE.Clear();
		FJCDPJLPBNE.Clear();
		MDADAHCIAIK.Clear();
		GBDBGOEKMEN.Clear();
		FKFEAMIGAMF.Clear();
		ENKIMLHHCEK.Clear();
		DFMIJPFPEKA.Clear();
		FOKDIJGHGEC.Clear();
		DOJMIHHBAEN.Clear();
		KGLBOAOHKJI.Clear();
		JILDCLCJDOJ.Clear();
		HPJEBMIAKCL.Clear();
		CECHKJGJKDJ.Clear();
		IACFPDDNIFD.Clear();
		IHHLFEFLNHK.Clear();
		BGFPECOOHIG.Clear();
		ODKMJCNBGLJ.Clear();
		HKKDDNDJAIM.Clear();
		GEKABJAGBLC.Clear();
		EIOPHONFAOI.Clear();
		GBJMGMAJKAB.Clear();
		JKDCNCFCPJH.Clear();
		BHAHODPNEOP.Clear();
		ACHJDAFNMFB = 0f;
		AMFCGIOIGKL = false;
	}

	private static bool DDLJJFPBHAH(GANMPPFLMLD JCMPGFFGENB, NOIBENINIII IEELGIJIDAL)
	{
		if (JCMPGFFGENB.EAEOCKOMKAO <= 0f || JCMPGFFGENB.EMFGIIGBGMJ == null || JCMPGFFGENB.EMFGIIGBGMJ.Length == 0)
		{
			return false;
		}
		Vector3 vector = IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI - JCMPGFFGENB.BMPKMJAHGJB;
		if (vector.y > JCMPGFFGENB.OCIPEFDNGOB.y)
		{
			return false;
		}
		return vector.x * vector.x + vector.z * vector.z < JCMPGFFGENB.EAEOCKOMKAO * JCMPGFFGENB.EAEOCKOMKAO;
	}

	private bool DPLAKFGKIDC(KNCABLHLMFD OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL.KAHFIGNOOLA.Count == 0 || OHOBGIGFMNL.JMEICFJDPEA.Count == 0 || (OHOBGIGFMNL.NLCEOGLCJCH != 1 && OHOBGIGFMNL.NLCEOGLCJCH != 2))
		{
			MLMGJKIELBH("Invalid reaction config, ID={0}, type={1}", OHOBGIGFMNL.BJHIGAPDGBP, OHOBGIGFMNL.NLCEOGLCJCH);
			return false;
		}
		if (OHOBGIGFMNL.NLCEOGLCJCH == 1)
		{
			KEFAOCAGPFD kEFAOCAGPFD = FLCPPMPIOEJ(OHOBGIGFMNL.JAEAGGNICAA);
			if (kEFAOCAGPFD == null || kEFAOCAGPFD.PLLDDCKALDD.Length == 0)
			{
				MLMGJKIELBH("Invalid fusion result, reaction config ID={0}, result cell ID={1}", OHOBGIGFMNL.BJHIGAPDGBP, OHOBGIGFMNL.JAEAGGNICAA);
				return false;
			}
		}
		return true;
	}

	private static List<BKLKBBMDOEK> GCCBCDCNPAD(GANMPPFLMLD JCMPGFFGENB, uint IHADGKONDPK, uint JDIOPLGDMBD)
	{
		List<BKLKBBMDOEK> list = JCMPGFFGENB.BNNBFGFAFLE?.ConvertAll((BKLKBBMDOEK record) => record.Clone()) ?? new List<BKLKBBMDOEK>();
		if (list.Count == 0)
		{
			list.Add(new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity,
				PMFHNCIIDAG = JCMPGFFGENB.FOGGPDJOKBP.EJNJEKKMDMC
			});
		}
		list.Add(new BKLKBBMDOEK
		{
			DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceCell,
			PMFHNCIIDAG = IHADGKONDPK
		});
		list.Add(new BKLKBBMDOEK
		{
			DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff,
			PMFHNCIIDAG = JDIOPLGDMBD
		});
		return list;
	}

	private void ALPAOGKHHKF(uint OEKPALNHHLG, uint IHADGKONDPK, uint CMIJCFHPPEM, List<NOIBENINIII> FCCLKAPJDNH, Vector3 OPADFCOKLIM, PGALIGKNFNB? AGJAFOOHPFO = null)
	{
		OOPNKJIAOBF CS_0024_003C_003E8__locals17 = new OOPNKJIAOBF();
		if (CMIJCFHPPEM == 0 || FCCLKAPJDNH.Count == 0 || !FOKDIJGHGEC.TryGetValue(OEKPALNHHLG, out CS_0024_003C_003E8__locals17.grid) || CS_0024_003C_003E8__locals17.grid.ECPHDCOPOIK <= 0f || CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP?.GPOLBJDHLIF == null || CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP.PCEENLDJAOB)
		{
			return;
		}
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals17.effectType = (DPKLNJOEOHC)dataById.MJFDHLHKEGI;
		CS_0024_003C_003E8__locals17.sourceCampId = CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP.GMFACDDDBBA?.PMNKNAAFMAO ?? 0;
		FCCLKAPJDNH = FCCLKAPJDNH.FindAll((NOIBENINIII target) =>
		{
			if (target == null || target.PCEENLDJAOB || target.OOKDOHDEFMC)
			{
				return false;
			}
			GKLICMGGPHN gKLICMGGPHN = DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(CS_0024_003C_003E8__locals17.sourceCampId, target.GMFACDDDBBA?.PMNKNAAFMAO ?? 0);
			switch (CS_0024_003C_003E8__locals17.effectType)
			{
			case DPKLNJOEOHC.Self:
				return target == CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP;
			case DPKLNJOEOHC.Enemy:
			case DPKLNJOEOHC.Enemies:
				if (target != CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP)
				{
					return gKLICMGGPHN == GKLICMGGPHN.Hostile;
				}
				return false;
			case DPKLNJOEOHC.Ally:
			case DPKLNJOEOHC.Self_Allies:
				return gKLICMGGPHN == GKLICMGGPHN.Friendly;
			case DPKLNJOEOHC.Allies:
				if (target != CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP)
				{
					return gKLICMGGPHN == GKLICMGGPHN.Friendly;
				}
				return false;
			case DPKLNJOEOHC.Any:
				return target != CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP;
			default:
				return false;
			}
		});
		if (FCCLKAPJDNH.Count != 0)
		{
			List<BKLKBBMDOEK> list = CS_0024_003C_003E8__locals17.grid.BNNBFGFAFLE?.ConvertAll((BKLKBBMDOEK record) => record.Clone()) ?? new List<BKLKBBMDOEK>();
			if (AGJAFOOHPFO.HasValue)
			{
				list.Add(new BKLKBBMDOEK
				{
					DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceCell,
					PMFHNCIIDAG = AGJAFOOHPFO.Value.FEOKCOMBPNB
				});
			}
			list.Add(new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceCell,
				PMFHNCIIDAG = CS_0024_003C_003E8__locals17.grid.EEKPIJAHOFK
			});
			Predicate<NOIBENINIII> nKCMEFCMLMF = JCJEOIKDOGP(CS_0024_003C_003E8__locals17.grid, IHADGKONDPK, FCCLKAPJDNH, AGJAFOOHPFO);
			CS_0024_003C_003E8__locals17.grid.FOGGPDJOKBP.GPOLBJDHLIF.GHEOHAIONFO(CMIJCFHPPEM, OPADFCOKLIM, FCCLKAPJDNH, list, nKCMEFCMLMF);
		}
	}

	private void HNFLNFOGJLD(NOIBENINIII IEELGIJIDAL, DMFLJMMICOO DCNCKLOKFJM)
	{
		OADFKEKDBJJ(IEELGIJIDAL, DCNCKLOKFJM);
		if (LOPIAIPFIMD || !CIOMNLOOOMB(IEELGIJIDAL, DCNCKLOKFJM, out var JCMPGFFGENB, out var OHOBGIGFMNL, out var LAFOAACMBMJ))
		{
			DCNCKLOKFJM.MLHKHDADGHK.Clear();
			DCNCKLOKFJM.FMBHCJAIICO = false;
			return;
		}
		IBEHPBKJDLP mDOEPDEILIN = DCNCKLOKFJM.MDOEPDEILIN;
		uint bLAAEKGHGPL = DCNCKLOKFJM.BLAAEKGHGPL;
		DCNCKLOKFJM.CAHCKNCDAGB = mDOEPDEILIN.PGNNHDMHAIK;
		DCNCKLOKFJM.BAAKDNJOOFG = mDOEPDEILIN.IJDDKOAONGF;
		DCNCKLOKFJM.JNLEHAIGBBN = DCNCKLOKFJM.NLEEMLFPBCJ;
		DCNCKLOKFJM.FMBHCJAIICO = false;
		APKDFHKGHHC nPNJFEFMCEN = IEELGIJIDAL.NPNJFEFMCEN;
		if (OHOBGIGFMNL.HEJPAHPHHAP == null || OHOBGIGFMNL.HEJPAHPHHAP.Count == 0)
		{
			DCNCKLOKFJM.MLHKHDADGHK.Clear();
			return;
		}
		foreach (KeyValuePair<uint, uint> item in OHOBGIGFMNL.HEJPAHPHHAP)
		{
			if (LOPIAIPFIMD || !IDHHFNEKDFH(JCMPGFFGENB, IEELGIJIDAL, OHOBGIGFMNL.MDOEPDEILIN.BJHIGAPDGBP) || IEELGIJIDAL.IJNFJPINLIL != mDOEPDEILIN || DCNCKLOKFJM.BLAAEKGHGPL != bLAAEKGHGPL)
			{
				break;
			}
			if (item.Key != LAFOAACMBMJ)
			{
				continue;
			}
			uint value = item.Value;
			HMNNDEOKFCD hMNNDEOKFCD = nPNJFEFMCEN.KAMJGIKJPIL(value);
			if (DCNCKLOKFJM.DIKIAIPKKEG.TryGetValue(value, out var value2))
			{
				if (hMNNDEOKFCD == value2)
				{
					if (DCNCKLOKFJM.MLHKHDADGHK.Remove(value))
					{
						nPNJFEFMCEN.LNHOBFAEBAI(value2);
					}
					continue;
				}
				DCNCKLOKFJM.DIKIAIPKKEG.Remove(value);
			}
			if (hMNNDEOKFCD != null)
			{
				continue;
			}
			DCNCKLOKFJM.MLHKHDADGHK.Remove(value);
			HMNNDEOKFCD hMNNDEOKFCD2 = nPNJFEFMCEN.MGENFCLAJHM(new JHKKLBHNJEL
			{
				MCECGOJNAPA = value,
				PLOJGEPEHHL = 1,
				DIFODMKJDCG = KKIBAKJBOII.Area,
				PMFHNCIIDAG = OHOBGIGFMNL.MDOEPDEILIN.BJHIGAPDGBP,
				LOHJAGBDEKK = JCMPGFFGENB.FOGGPDJOKBP,
				GADJKCPBAOA = new JMIOBPHMOIF(JCMPGFFGENB.FOGGPDJOKBP),
				BNNBFGFAFLE = GCCBCDCNPAD(JCMPGFFGENB, OHOBGIGFMNL.MDOEPDEILIN.BJHIGAPDGBP, value)
			});
			if (hMNNDEOKFCD2 != null && hMNNDEOKFCD2.DIFODMKJDCG == KKIBAKJBOII.Area && hMNNDEOKFCD2.PMFHNCIIDAG == OHOBGIGFMNL.MDOEPDEILIN.BJHIGAPDGBP && hMNNDEOKFCD2.FOGGPDJOKBP == JCMPGFFGENB.FOGGPDJOKBP)
			{
				if (!LOPIAIPFIMD && IDHHFNEKDFH(JCMPGFFGENB, IEELGIJIDAL, OHOBGIGFMNL.MDOEPDEILIN.BJHIGAPDGBP) && IEELGIJIDAL.IJNFJPINLIL == mDOEPDEILIN && DCNCKLOKFJM.BLAAEKGHGPL == bLAAEKGHGPL && nPNJFEFMCEN.KAMJGIKJPIL(value) == hMNNDEOKFCD2)
				{
					DCNCKLOKFJM.DIKIAIPKKEG.set_Item(value, hMNNDEOKFCD2);
				}
				else
				{
					JPBNPKECLNE(IEELGIJIDAL, hMNNDEOKFCD2);
				}
			}
		}
		DCNCKLOKFJM.MLHKHDADGHK.Clear();
	}
}
