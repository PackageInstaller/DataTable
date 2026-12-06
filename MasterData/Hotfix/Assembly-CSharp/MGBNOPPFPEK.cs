using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class MGBNOPPFPEK : Singleton<MGBNOPPFPEK>
{
	[CompilerGenerated]
	private sealed class MNAEKNCLINP
	{
		public MGBNOPPFPEK _003C_003E4__this;

		public uint achievementId;

		internal void PMCFCFMMDFG(object o)
		{
			_003C_003E4__this.DBGONEAPLBB(achievementId);
		}

		public MNAEKNCLINP()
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

	[CompilerGenerated]
	private sealed class ODPIHKBGKEC
	{
		public MGBNOPPFPEK _003C_003E4__this;

		public uint challengeId;

		internal void KKOMENNMCCM(object o)
		{
			_003C_003E4__this.KIJMPLPHAFH(challengeId);
		}

		public ODPIHKBGKEC()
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

	[CompilerGenerated]
	private sealed class FKMCPCCAOJN
	{
		public uint cmd;

		public MGBNOPPFPEK _003C_003E4__this;

		public FKMCPCCAOJN()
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

		internal void GCJEDEGONHE(object o)
		{
			_003C_003E4__this.DBGONEAPLBB(cmd);
		}
	}

	[CompilerGenerated]
	private sealed class LPANPLDBHIN
	{
		public uint cmd;

		public MGBNOPPFPEK _003C_003E4__this;

		public LPANPLDBHIN()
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

		internal void AEKEOJMMOPE(object o)
		{
			_003C_003E4__this.KIJMPLPHAFH(cmd);
		}
	}

	private Dictionary<uint, DBLBIMMFHMH> GMMIGGJGEOP = new Dictionary<uint, DBLBIMMFHMH>();

	private Dictionary<uint, List<DBLBIMMFHMH>> CHIJDMMHFOG = new Dictionary<uint, List<DBLBIMMFHMH>>();

	private uint GLINONNKMPN;

	private List<string> JPKJOGBJNLE = new List<string>();

	private Dictionary<uint, bool> NHFECPIENDA = new Dictionary<uint, bool>();

	private List<uint> PFIPKFALACH = new List<uint>();

	private List<uint> DGGPNIKFDGF = new List<uint>();

	private bool BLAEAMCCJCK;

	private Dictionary<uint, List<DBLBIMMFHMH>> NLCPPGFGEJC = new Dictionary<uint, List<DBLBIMMFHMH>>();

	private static uint DLBABICHOOF = 501u;

	public int IMFMKLGPHBM => (int)LKPKEOCIFAI.DMMDEAKOMFH.Count;

	public long EKHKBOPHLGM
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<uint, DBLBIMMFHMH> item in GMMIGGJGEOP)
			{
				if (item.Value.ANCLLGMIGPE)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int MJJLJMCAFIM(uint PJBJIBDEEAL, bool NHLHMJJEBPK = false)
	{
		int num = 0;
		DNIICCDDNEN dataById = LKPKEOCIFAI.FGIMCEBCIBE.GetDataById(PJBJIBDEEAL, ignoreEmpty: true);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (!HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
				{
					continue;
				}
				DJINAHNHCPP dataById2 = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(item, ignoreEmpty: true);
				if (dataById2 == null || dataById2.LAKJHALFLBJ == 1 || !EDLALKJILIH(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, dataById2.BJHIGAPDGBP))
				{
					continue;
				}
				if (NHLHMJJEBPK)
				{
					if (dataById2.AGIAEBKPEIM.TryGetValue(DLBABICHOOF, out var value))
					{
						num += (int)value;
					}
				}
				else
				{
					num++;
				}
			}
		}
		return num;
	}

	public int PMMLPCLGFPM()
	{
		int num = 0;
		List<HFNGFKHEJMG> list = LCMHBPECADB();
		for (uint num2 = 0u; num2 < list.Count; num2++)
		{
			if (NHFECPIENDA.ContainsKey(list.get_Item((int)num2).IHCHOJFOAAJ))
			{
				num += HPIONEBBPAL(list.get_Item((int)num2).IHCHOJFOAAJ);
			}
		}
		return num;
	}

	public bool NKAOGMDPPCM(uint IHCHOJFOAAJ)
	{
		return ANCLLGMIGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, IHCHOJFOAAJ);
	}

	public bool CKEMKFBCMPG(DBLBIMMFHMH DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, DMLAAAJAFLL.BJHIGAPDGBP);
	}

	public uint CFGCPCKAMNN(uint GMFDGLLPILG)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, GMFDGLLPILG);
	}

	public int OMMPEJNAGLO()
	{
		int num = 0;
		foreach (HFNGFKHEJMG item in LKPKEOCIFAI.CBJLLPDEMMA.GetList())
		{
			num += Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(item.MBNFGOEKDCB);
		}
		return num;
	}

	public unsafe List<uint> ODBEHEHLNNI(uint DLLNHEHNJLO)
	{
		//Discarded unreachable code: IL_0013, IL_0024
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and F8
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and F8
		//IL_0024->IL0024: Incompatible stack heights: 1 vs 0
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ - *unchecked((int*)(nint)/*Error near IL_0001: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_0024*/;
			}
			if ((double)/*Error near IL_000d: Stack underflow*/ < (double)(*unchecked((ulong*)(nint)/*Error near IL_000a: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (!((double)/*Error near IL_0012: Stack underflow*/ > ((double[])/*Error near IL_0010: Stack underflow*/)[(short)unchecked(/*Error near IL_000e: Stack underflow*/ + /*Error near IL_000e: Stack underflow*/)]))
			{
				if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((sbyte[])/*Error near IL_001a: Stack underflow*/)[/*Error near IL_001a: Stack underflow*/] = 8;
				if (unchecked((int)/*Error near IL_001f: Stack underflow*/) == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_001f: stloc 65 (out-of-bounds)*/;
				if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: Could not find block for branch target IL_0024*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ < /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool KPHONIGDLKG(uint DLLNHEHNJLO)
	{
		foreach (DBLBIMMFHMH item in NCBIBMBFPGF(DLLNHEHNJLO))
		{
			if (item.BAAFFGEDLBK.Count > 0 && item.MMHKPEPPICO)
			{
				return true;
			}
		}
		return false;
	}

	public int EOCFLLHOMFK(uint DGNLLBJGOIM)
	{
		DJINAHNHCPP dataById = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(DGNLLBJGOIM);
		int num = 0;
		for (int i = 0; i < dataById.PNHBNHHPGEF.Count; i++)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(dataById.PNHBNHHPGEF[i], HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
			{
				num++;
			}
		}
		return num;
	}

	private bool JHCLEMKHBOK()
	{
		bool flag = KECMOMBLHJL.DDKKIEHMBEG || BFKNODAKDKC.GCKEKIHDCJN || BLAEAMCCJCK;
		if (!flag)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP)
			{
				return oFFJEHPJNCP.JNPLIJFMHMB == JNPLIJFMHMB.eEnd;
			}
			return true;
		}
		return !flag;
	}

	public List<DJINAHNHCPP> DPPOEHBDDNK(uint PJBJIBDEEAL)
	{
		List<DJINAHNHCPP> list = new List<DJINAHNHCPP>();
		DNIICCDDNEN dataById = LKPKEOCIFAI.FGIMCEBCIBE.GetDataById(PJBJIBDEEAL, ignoreEmpty: true);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
				{
					DJINAHNHCPP dataById2 = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(item, ignoreEmpty: true);
					if (dataById2 != null && dataById2.LAKJHALFLBJ != 1 && (dataById2.KKPPGNAGBME != 1 || NKAOGMDPPCM(item)) && dataById2.AGIAEBKPEIM.Count > 0 && (dataById2.FHGHOBHELNK == 0 || ODJIFJANIJI(dataById2.FHGHOBHELNK)))
					{
						list.Add(dataById2);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			list.Sort((DJINAHNHCPP a, DJINAHNHCPP b) =>
			{
				if (a.HDLBLNMJEIF < b.HDLBLNMJEIF)
				{
					return 1;
				}
				if (a.HDLBLNMJEIF > b.HDLBLNMJEIF)
				{
					return -1;
				}
				if (a.IHCHOJFOAAJ > b.IHCHOJFOAAJ)
				{
					return 1;
				}
				return (a.IHCHOJFOAAJ < b.IHCHOJFOAAJ) ? (-1) : 0;
			});
			list = (from DMLAAAJAFLL in list
				orderby ODJIFJANIJI(DMLAAAJAFLL.BJHIGAPDGBP), NKAOGMDPPCM(DMLAAAJAFLL.BJHIGAPDGBP) descending
				select DMLAAAJAFLL).ToList();
		}
		return list;
	}

	public List<HFNGFKHEJMG> LCMHBPECADB()
	{
		List<HFNGFKHEJMG> list = new List<HFNGFKHEJMG>();
		if (NHFECPIENDA != null)
		{
			foreach (HFNGFKHEJMG item in LKPKEOCIFAI.CBJLLPDEMMA.GetList())
			{
				if (NHFECPIENDA.ContainsKey(item.IHCHOJFOAAJ))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private bool EDLALKJILIH(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(PAPJDGEPNMB, IHCHOJFOAAJ);
	}

	public int HMKBDJCFFAG()
	{
		int num = 0;
		List<HFNGFKHEJMG> list = LCMHBPECADB();
		for (uint num2 = 0u; num2 < list.Count; num2++)
		{
			if (NHFECPIENDA.ContainsKey(list.get_Item((int)num2).IHCHOJFOAAJ))
			{
				num += DBACKKKGPEG(list.get_Item((int)num2).IHCHOJFOAAJ);
			}
		}
		return num;
	}

	private bool ANCLLGMIGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(PAPJDGEPNMB, IHCHOJFOAAJ);
	}

	public void CPDJPDMOCMF(uint[] IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, IHCHOJFOAAJ, JJKNCOLEFOO);
	}

	public List<DBLBIMMFHMH> MNPFOBOPAJM(uint DLLNHEHNJLO)
	{
		List<DBLBIMMFHMH> source;
		if (CHIJDMMHFOG.ContainsKey(DLLNHEHNJLO))
		{
			source = CHIJDMMHFOG.get_Item(DLLNHEHNJLO);
			source = source.Where((DBLBIMMFHMH data) => data.BAAFFGEDLBK.Count > 0).ToList();
			return ((IEnumerable<DBLBIMMFHMH>)source).OrderByDescending((Func<DBLBIMMFHMH, bool>)((DBLBIMMFHMH data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ != 1)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			})).ThenBy((Func<DBLBIMMFHMH, bool>)((DBLBIMMFHMH data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ != 4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			})).ThenByDescending((Func<DBLBIMMFHMH, bool>)((DBLBIMMFHMH data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ != 6)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}))
				.ToList();
		}
		source = new List<DBLBIMMFHMH>();
		List<uint> list = new List<uint>();
		if (CHIJDMMHFOG != null && CHIJDMMHFOG.ContainsKey(DLLNHEHNJLO))
		{
			foreach (DBLBIMMFHMH item in CHIJDMMHFOG.get_Item(DLLNHEHNJLO))
			{
				if (list.Contains(item.BJHIGAPDGBP / 100))
				{
					continue;
				}
				if (item.ANCLLGMIGPE || item.EDLALKJILIH)
				{
					source.Add(item);
					continue;
				}
				source.Add(item);
				if ((!item.ANCLLGMIGPE && item.GMIACNLMPAB) || (item.ANCLLGMIGPE && item.EDLALKJILIH && !item.GMIACNLMPAB))
				{
					list.Add(item.BJHIGAPDGBP / 100);
				}
			}
			source = source.Where((DBLBIMMFHMH data) => data.BAAFFGEDLBK.Count > 0).ToList();
			IOrderedEnumerable<DBLBIMMFHMH> source2 = ((IEnumerable<DBLBIMMFHMH>)source).OrderByDescending((Func<DBLBIMMFHMH, bool>)((DBLBIMMFHMH data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ != 1)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			})).ThenBy((Func<DBLBIMMFHMH, bool>)((DBLBIMMFHMH data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ != 4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			})).ThenByDescending((Func<DBLBIMMFHMH, bool>)((DBLBIMMFHMH data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ != 6)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}));
			CHIJDMMHFOG.set_Item(DLLNHEHNJLO, source);
			return source2.ToList();
		}
		return source;
	}

	public float AHPEBOECPCI(HFNGFKHEJMG KNPPFIOIELF)
	{
		List<DBLBIMMFHMH> source = CHIJDMMHFOG.get_Item(KNPPFIOIELF.IHCHOJFOAAJ);
		source = source.Where((DBLBIMMFHMH d) => d.BAAFFGEDLBK.Count > 0).ToList();
		if (source.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		foreach (DBLBIMMFHMH item in source)
		{
			if (item.ANCLLGMIGPE)
			{
				num++;
			}
		}
		return num / (float)source.Count;
	}

	public bool HHEMBAKAKHN(uint PJBJIBDEEAL)
	{
		DNIICCDDNEN dataById = LKPKEOCIFAI.FGIMCEBCIBE.GetDataById(PJBJIBDEEAL, ignoreEmpty: true);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
				{
					DJINAHNHCPP dataById2 = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(item, ignoreEmpty: true);
					if (dataById2 != null && dataById2.LAKJHALFLBJ != 1 && dataById2.AGIAEBKPEIM.Count > 0 && ANCLLGMIGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, dataById2.BJHIGAPDGBP) && !EDLALKJILIH(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, dataById2.BJHIGAPDGBP))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public int DBACKKKGPEG(uint DLLNHEHNJLO)
	{
		int num = 0;
		List<uint> list = new List<uint>();
		if (CHIJDMMHFOG.ContainsKey(DLLNHEHNJLO))
		{
			foreach (DBLBIMMFHMH item in CHIJDMMHFOG.get_Item(DLLNHEHNJLO))
			{
				if (!list.Contains(item.BJHIGAPDGBP / 100) && item.BAAFFGEDLBK.Count > 0)
				{
					if (item.EDLALKJILIH)
					{
						num++;
					}
					else if (!item.ANCLLGMIGPE && item.GMIACNLMPAB)
					{
						list.Add(item.BJHIGAPDGBP / 100);
					}
				}
			}
		}
		return num;
	}

	public bool EHHCKIKPOPL(uint DLLNHEHNJLO)
	{
		HFNGFKHEJMG dataById = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(DLLNHEHNJLO);
		int num = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(dataById.MBNFGOEKDCB);
		foreach (CNELBGNBNPF item in HOMJKCMHFCE.JAJHKDPGGGK(DLLNHEHNJLO))
		{
			if (num < item.HMHPLNEPPHP)
			{
				return false;
			}
		}
		return true;
	}

	public uint GFMLNLHILGP(uint GMFDGLLPILG)
	{
		return CFGCPCKAMNN(GMFDGLLPILG);
	}

	public int JLGKCADJBLL(uint DLLNHEHNJLO)
	{
		HFNGFKHEJMG dataById = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(DLLNHEHNJLO);
		int num = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(dataById.MBNFGOEKDCB);
		List<CNELBGNBNPF> list = HOMJKCMHFCE.JAJHKDPGGGK(DLLNHEHNJLO);
		for (int i = 0; i < list.Count; i++)
		{
			CNELBGNBNPF cNELBGNBNPF = list.get_Item(i);
			bool flag = Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, DLLNHEHNJLO);
			if (cNELBGNBNPF.HMHPLNEPPHP <= num && cNELBGNBNPF.NLDIEBOKMDP.Count > 0 && !flag)
			{
				return (int)cNELBGNBNPF.IHCHOJFOAAJ;
			}
		}
		return -1;
	}

	private void MPCNKJNKGOL()
	{
		if (NHFECPIENDA == null)
		{
			NHFECPIENDA = new Dictionary<uint, bool>();
		}
		if (GMMIGGJGEOP == null)
		{
			GMMIGGJGEOP = new Dictionary<uint, DBLBIMMFHMH>();
		}
		if (CHIJDMMHFOG == null)
		{
			CHIJDMMHFOG = new Dictionary<uint, List<DBLBIMMFHMH>>();
		}
		foreach (JMOONBMAMLJ item in LKPKEOCIFAI.EGJDKMPOBFA.GetList())
		{
			NHFECPIENDA.set_Item(item.OBMPCABEPHF, true);
		}
		foreach (uint item2 in LKPKEOCIFAI.EGJDKMPOBFA.GetDataById(0L).BJHIGAPDGBP)
		{
			DBLBIMMFHMH dMLAAAJAFLL = new DBLBIMMFHMH(LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(item2));
			BHKEGHLAAEO(dMLAAAJAFLL);
		}
		foreach (HFNGFKHEJMG item3 in LKPKEOCIFAI.CBJLLPDEMMA.GetList())
		{
			if (!NHFECPIENDA.ContainsKey(item3.IHCHOJFOAAJ))
			{
				continue;
			}
			foreach (uint item4 in LKPKEOCIFAI.EGJDKMPOBFA.GetDataById(item3.IHCHOJFOAAJ).BJHIGAPDGBP)
			{
				DBLBIMMFHMH dMLAAAJAFLL2 = new DBLBIMMFHMH(LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(item4));
				BHKEGHLAAEO(dMLAAAJAFLL2);
			}
			MNPFOBOPAJM(item3.IHCHOJFOAAJ);
		}
	}

	public void KLKIHNNPNDG()
	{
	}

	public bool MMHKPEPPICO(DBLBIMMFHMH DMLAAAJAFLL)
	{
		if (!ILHHHFJDEOA(DMLAAAJAFLL))
		{
			return false;
		}
		return !Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, DMLAAAJAFLL.BJHIGAPDGBP);
	}

	private void BHKEGHLAAEO(DBLBIMMFHMH DMLAAAJAFLL)
	{
		if (!GMMIGGJGEOP.ContainsKey(DMLAAAJAFLL.BJHIGAPDGBP))
		{
			if (CHIJDMMHFOG.ContainsKey(DMLAAAJAFLL.OBMPCABEPHF))
			{
				CHIJDMMHFOG.get_Item(DMLAAAJAFLL.OBMPCABEPHF).Add(DMLAAAJAFLL);
			}
			else
			{
				List<DBLBIMMFHMH> list = new List<DBLBIMMFHMH>();
				list.Add(DMLAAAJAFLL);
				CHIJDMMHFOG.set_Item(DMLAAAJAFLL.OBMPCABEPHF, list);
			}
			GMMIGGJGEOP.set_Item(DMLAAAJAFLL.BJHIGAPDGBP, DMLAAAJAFLL);
		}
	}

	private void HIDLIDBANIO(uint JGIHCCOFGFO)
	{
		ODPIHKBGKEC CS_0024_003C_003E8__locals5 = new ODPIHKBGKEC();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.challengeId = JGIHCCOFGFO;
		if (!JHCLEMKHBOK())
		{
			DGGPNIKFDGF.Add(CS_0024_003C_003E8__locals5.challengeId);
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.KIJMPLPHAFH(CS_0024_003C_003E8__locals5.challengeId);
		});
	}

	public int FMJDDPBAGCG(uint DLLNHEHNJLO)
	{
		HFNGFKHEJMG dataById = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(DLLNHEHNJLO);
		int num = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(dataById.MBNFGOEKDCB);
		List<CNELBGNBNPF> list = HOMJKCMHFCE.JAJHKDPGGGK(DLLNHEHNJLO);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).HMHPLNEPPHP > num)
			{
				return (int)list.get_Item(i - 1).IHCHOJFOAAJ;
			}
		}
		return (int)list.get_Item(list.Count - 1).IHCHOJFOAAJ;
	}

	public bool HMHAJAKMNKF(RepeatedField<uint> CJNGNFKPNBF)
	{
		if (GMMIGGJGEOP == null)
		{
			return false;
		}
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			uint key = CJNGNFKPNBF[i];
			if (GMMIGGJGEOP.ContainsKey(key))
			{
				if (!GMMIGGJGEOP.get_Item(key).ANCLLGMIGPE)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	public uint[] EEIEFCNLEOJ()
	{
		List<HFNGFKHEJMG> list = LCMHBPECADB();
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < list.Count; i++)
		{
			List<uint> list3 = ODBEHEHLNNI(list.get_Item(i).IHCHOJFOAAJ);
			for (int j = 0; j < list3.Count; j++)
			{
				list2.Add(list3.get_Item(j));
			}
		}
		return list2.ToArray();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
		PFIPKFALACH = new List<uint>(10);
	}

	public DBLBIMMFHMH LHFMFADLKKJ(DBLBIMMFHMH DMLAAAJAFLL)
	{
		foreach (DBLBIMMFHMH item in CHIJDMMHFOG.get_Item(DMLAAAJAFLL.OBMPCABEPHF))
		{
			if (item.BJHCINKIEBB == DMLAAAJAFLL.BJHCINKIEBB && item.OBMPCABEPHF == DMLAAAJAFLL.OBMPCABEPHF && DMLAAAJAFLL.BJHIGAPDGBP < item.BJHIGAPDGBP)
			{
				return item;
			}
		}
		return null;
	}

	public bool GOFLGPCOFCO(uint IHCHOJFOAAJ)
	{
		if (NKAOGMDPPCM(IHCHOJFOAAJ))
		{
			return false;
		}
		return !ODJIFJANIJI(IHCHOJFOAAJ);
	}

	[CompilerGenerated]
	private bool LLANJJCFOAG(DJINAHNHCPP DMLAAAJAFLL)
	{
		return ODJIFJANIJI(DMLAAAJAFLL.BJHIGAPDGBP);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
	}

	public DBLBIMMFHMH DMHEKKHNCIP(uint CPMKHMGLLBN)
	{
		if (GMMIGGJGEOP == null)
		{
			Debug.LogError("成就系统还未初始化");
			return null;
		}
		if (GMMIGGJGEOP.TryGetValue(CPMKHMGLLBN, out var value))
		{
			return value;
		}
		return null;
	}

	public void NHEKKADGINK(uint[] IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, IHCHOJFOAAJ, JJKNCOLEFOO);
	}

	public bool PJDOBIFHIMF()
	{
		List<PEMMOHFFODA> list = MNEFIHBJODH();
		for (int i = 0; i < list.Count; i++)
		{
			uint pJBJIBDEEAL = list.get_Item(i).IHCHOJFOAAJ;
			if (HHEMBAKAKHN(pJBJIBDEEAL))
			{
				return true;
			}
		}
		return false;
	}

	public uint EKKBJCPFCCJ(uint IHCHOJFOAAJ)
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
		{
			return 0u;
		}
		DJINAHNHCPP dataById = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0u;
		}
		if (dataById.LAKJHALFLBJ == 1)
		{
			return 0u;
		}
		if (dataById.PNHBNHHPGEF.Count == 0)
		{
			return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, dataById.BJHIGAPDGBP);
		}
		uint num = 0u;
		for (int i = 0; i < dataById.PNHBNHHPGEF.Count; i++)
		{
			uint num2 = dataById.PNHBNHHPGEF[i];
			JOANEOHKIJK dataById2 = LKPKEOCIFAI.OBAGNMAMIMJ.GetDataById(num2);
			if (dataById2 != null)
			{
				uint iHCHOJFOAAJ = dataById2.PHFLBOFBCPL;
				if (Singleton<MGBNOPPFPEK>.Instance.ODJIFJANIJI(iHCHOJFOAAJ))
				{
					num++;
				}
			}
		}
		return num;
	}

	public int HLMEBIOGOFD(uint FIHIHACOAJA, List<uint> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		DJINAHNHCPP dataById = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(FIHIHACOAJA);
		for (int i = 0; i < dataById.PNHBNHHPGEF.Count; i++)
		{
			if (LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(dataById.PNHBNHHPGEF[i]).LAKJHALFLBJ != 1 && HOMJKCMHFCE.LCKCNCHCODK(dataById.PNHBNHHPGEF[i], HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
			{
				PLDNADKNAIA.Add(dataById.PNHBNHHPGEF[i]);
			}
		}
		return PLDNADKNAIA.Count;
	}

	public bool ILHHHFJDEOA(DBLBIMMFHMH DMLAAAJAFLL)
	{
		return ILHHHFJDEOA(DMLAAAJAFLL.BJHIGAPDGBP);
	}

	public bool ODJIFJANIJI(uint IHCHOJFOAAJ)
	{
		return EDLALKJILIH(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, IHCHOJFOAAJ);
	}

	public float OIKKCBJGPPP(uint GMFDGLLPILG, int CHLOOJCBMLD)
	{
		return Mathf.Min((float)Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, GMFDGLLPILG) / (float)CHLOOJCBMLD, 1f);
	}

	public void PNMGCPLDDNA()
	{
		if (BLAEAMCCJCK)
		{
			BLAEAMCCJCK = false;
			KCICICOFFCI();
		}
	}

	public int DJPEEIEKJOC()
	{
		int num = 0;
		List<PEMMOHFFODA> list = MNEFIHBJODH();
		for (uint num2 = 0u; num2 < list.Count; num2++)
		{
			num += HEICNKGACBE(list.get_Item((int)num2).IHCHOJFOAAJ, NHLHMJJEBPK: true);
		}
		return num;
	}

	public uint[] MDLIABLNOCA()
	{
		List<uint> list = new List<uint>();
		List<PEMMOHFFODA> list2 = MNEFIHBJODH();
		for (int i = 0; i < list2.Count; i++)
		{
			uint num = list2.get_Item(i).IHCHOJFOAAJ;
			DNIICCDDNEN dataById = LKPKEOCIFAI.FGIMCEBCIBE.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
				{
					DJINAHNHCPP dataById2 = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(item, ignoreEmpty: true);
					if (dataById2 != null && dataById2.LAKJHALFLBJ != 1 && dataById2.AGIAEBKPEIM.Count > 0 && ANCLLGMIGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, dataById2.BJHIGAPDGBP) && !EDLALKJILIH(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, dataById2.BJHIGAPDGBP))
					{
						list.Add(dataById2.BJHIGAPDGBP);
					}
				}
			}
		}
		return list.ToArray();
	}

	public List<DBLBIMMFHMH> NCBIBMBFPGF(uint DLLNHEHNJLO)
	{
		if (CHIJDMMHFOG.ContainsKey(DLLNHEHNJLO))
		{
			return CHIJDMMHFOG.get_Item(DLLNHEHNJLO);
		}
		return new List<DBLBIMMFHMH>();
	}

	public int HPIONEBBPAL(uint DLLNHEHNJLO)
	{
		List<DBLBIMMFHMH> list = ((!CHIJDMMHFOG.ContainsKey(DLLNHEHNJLO)) ? MNPFOBOPAJM(DLLNHEHNJLO) : CHIJDMMHFOG.get_Item(DLLNHEHNJLO));
		return list.Count;
	}

	public void KCDNADCLGOC()
	{
		BLAEAMCCJCK = true;
	}

	public void MDIHBKKINFO(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, IHCHOJFOAAJ);
	}

	public int JJJALFFELEN(DBLBIMMFHMH DMLAAAJAFLL)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<PEMMOHFFODA> MNEFIHBJODH()
	{
		List<PEMMOHFFODA> list = new List<PEMMOHFFODA>();
		foreach (PEMMOHFFODA item in LKPKEOCIFAI.NOIGDAAFEEE.GetList())
		{
			list.Add(item);
		}
		return list;
	}

	public string CMGFILEPHLK(uint IHCHOJFOAAJ)
	{
		return DKPKAKAEJLO.ODOGCFLNIEM(AELAFLKDHGL(IHCHOJFOAAJ)).ToString("yyyy/MM/dd");
	}

	private void KIJMPLPHAFH(uint JGIHCCOFGFO)
	{
		if (HOMJKCMHFCE.LCKCNCHCODK(JGIHCCOFGFO, HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
		{
			DJINAHNHCPP dataById = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(JGIHCCOFGFO);
			PEMMOHFFODA dataById2 = LKPKEOCIFAI.NOIGDAAFEEE.GetDataById(dataById.LKOFFGEAJNJ);
			PDOCNHDPILG.EFFOHMDCBMA(dataById.BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH), JPKBLHJDOAI.MEKONCAOKFG(dataById.LFGKLDPELDJ), dataById2?.GPCAEFFCAME);
		}
	}

	public int ELLNJIIHBBL(uint DLLNHEHNJLO)
	{
		HFNGFKHEJMG dataById = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(DLLNHEHNJLO);
		int num = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(dataById.MBNFGOEKDCB);
		int num2 = 0;
		foreach (CNELBGNBNPF item in HOMJKCMHFCE.JAJHKDPGGGK(DLLNHEHNJLO))
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, DLLNHEHNJLO);
			if (num >= item.HMHPLNEPPHP && item.NLDIEBOKMDP.Count > 0 && !flag)
			{
				return num2 + 1;
			}
		}
		return num2;
	}

	public int HEICNKGACBE(uint PJBJIBDEEAL, bool NHLHMJJEBPK = false)
	{
		int num = 0;
		DNIICCDDNEN dataById = LKPKEOCIFAI.FGIMCEBCIBE.GetDataById(PJBJIBDEEAL, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				if (!HOMJKCMHFCE.LCKCNCHCODK(dataById.BJHIGAPDGBP[i], HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
				{
					continue;
				}
				DJINAHNHCPP dataById2 = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
				if (dataById2 == null || dataById2.LAKJHALFLBJ == 1 || (!ANCLLGMIGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, dataById2.BJHIGAPDGBP) && dataById2.AOJLKMGGJCD != 0))
				{
					continue;
				}
				if (NHLHMJJEBPK)
				{
					if (dataById2.AGIAEBKPEIM.TryGetValue(DLBABICHOOF, out var value))
					{
						num += (int)value;
					}
				}
				else
				{
					num++;
				}
			}
		}
		return num;
	}

	public void KCICICOFFCI()
	{
		if (!JHCLEMKHBOK())
		{
			return;
		}
		using (List<uint>.Enumerator enumerator = PFIPKFALACH.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				FKMCPCCAOJN CS_0024_003C_003E8__locals7 = new FKMCPCCAOJN();
				CS_0024_003C_003E8__locals7._003C_003E4__this = this;
				CS_0024_003C_003E8__locals7.cmd = enumerator.Current;
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.DBGONEAPLBB(CS_0024_003C_003E8__locals7.cmd);
				});
			}
		}
		PFIPKFALACH.Clear();
		using (List<uint>.Enumerator enumerator = DGGPNIKFDGF.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				LPANPLDBHIN CS_0024_003C_003E8__locals9 = new LPANPLDBHIN();
				CS_0024_003C_003E8__locals9._003C_003E4__this = this;
				CS_0024_003C_003E8__locals9.cmd = enumerator.Current;
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.KIJMPLPHAFH(CS_0024_003C_003E8__locals9.cmd);
				});
			}
		}
		DGGPNIKFDGF.Clear();
	}

	public bool MMHKPEPPICO()
	{
		List<HFNGFKHEJMG> list = LCMHBPECADB();
		for (int i = 0; i < list.Count; i++)
		{
			foreach (DBLBIMMFHMH item in MNPFOBOPAJM(list.get_Item(i).BJHIGAPDGBP))
			{
				if (item.MMHKPEPPICO)
				{
					return true;
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	private bool OLHCJCCIDIG(DJINAHNHCPP DMLAAAJAFLL)
	{
		return NKAOGMDPPCM(DMLAAAJAFLL.BJHIGAPDGBP);
	}

	private void KKBNLKFFOAK(uint GMFDGLLPILG)
	{
		MNAEKNCLINP CS_0024_003C_003E8__locals7 = new MNAEKNCLINP();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.achievementId = GMFDGLLPILG;
		Singleton<ANLAMDLLMCM>.Instance.PNEDPIBAHPI(CS_0024_003C_003E8__locals7.achievementId);
		Singleton<CECLLHOIFED>.Instance.JNJKDLCMFBC(CS_0024_003C_003E8__locals7.achievementId);
		if (!JHCLEMKHBOK())
		{
			PFIPKFALACH.Add(CS_0024_003C_003E8__locals7.achievementId);
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.DBGONEAPLBB(CS_0024_003C_003E8__locals7.achievementId);
		});
	}

	public bool AJCOHBPODMD(uint DLLNHEHNJLO)
	{
		HFNGFKHEJMG dataById = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(DLLNHEHNJLO);
		int num = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(dataById.MBNFGOEKDCB);
		foreach (CNELBGNBNPF item in HOMJKCMHFCE.JAJHKDPGGGK(DLLNHEHNJLO))
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, DLLNHEHNJLO);
			if (num >= item.HMHPLNEPPHP && item.NLDIEBOKMDP.Count > 0 && !flag)
			{
				return true;
			}
		}
		return false;
	}

	public void DFMAAGNNFOK(uint DLLNHEHNJLO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HFNGFKHEJMG dataById = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(DLLNHEHNJLO);
		int num = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(dataById.MBNFGOEKDCB);
		foreach (CNELBGNBNPF item in HOMJKCMHFCE.JAJHKDPGGGK(DLLNHEHNJLO))
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, DLLNHEHNJLO);
			if (num >= item.HMHPLNEPPHP && item.NLDIEBOKMDP.Count > 0 && !flag)
			{
				MDIHBKKINFO(item.IHCHOJFOAAJ, JJKNCOLEFOO);
				break;
			}
		}
	}

	public unsafe List<uint> FGIHJINCPCE(uint PJBJIBDEEAL)
	{
		//Discarded unreachable code: IL_0013, IL_0024
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and F8
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and F8
		//IL_0024->IL0024: Incompatible stack heights: 1 vs 0
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ - *unchecked((int*)(nint)/*Error near IL_0001: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_0024*/;
			}
			if ((double)/*Error near IL_000d: Stack underflow*/ < (double)(*unchecked((ulong*)(nint)/*Error near IL_000a: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (!((double)/*Error near IL_0012: Stack underflow*/ > ((double[])/*Error near IL_0010: Stack underflow*/)[(short)unchecked(/*Error near IL_000e: Stack underflow*/ + /*Error near IL_000e: Stack underflow*/)]))
			{
				if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((sbyte[])/*Error near IL_001a: Stack underflow*/)[/*Error near IL_001a: Stack underflow*/] = 8;
				if (unchecked((int)/*Error near IL_001f: Stack underflow*/) == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_001f: stloc 65 (out-of-bounds)*/;
				if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: Could not find block for branch target IL_0024*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ < /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool KEAPMBGCMOI(uint OHIMDGMPGPH)
	{
		IDACGGJGIGJ dataById = LKPKEOCIFAI.LMPJAFJMPBF.GetDataById(OHIMDGMPGPH, ignoreEmpty: true);
		if (dataById != null)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
			{
				return Singleton<MGPGAIFINMN>.Instance.EIFJHKHAKLF(OHIMDGMPGPH);
			}
			return false;
		}
		return false;
	}

	public bool CMCPNLKJALB(RepeatedField<uint> OBPGOHEPDJN)
	{
		return HMHAJAKMNKF(OBPGOHEPDJN);
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MPCNKJNKGOL();
	}

	public int KOAFPEKBPJD(HFNGFKHEJMG DMLAAAJAFLL)
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.ONDCOHOJDEC(DMLAAAJAFLL.MBNFGOEKDCB);
		List<CNELBGNBNPF> list = HOMJKCMHFCE.JAJHKDPGGGK(DMLAAAJAFLL.IHCHOJFOAAJ);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).HMHPLNEPPHP > num)
			{
				return num - (int)list.get_Item(i - 1).HMHPLNEPPHP;
			}
		}
		return num;
	}

	public void HIEEPMPIBJD()
	{
		GMMIGGJGEOP?.Clear();
		CHIJDMMHFOG?.Clear();
		JPKJOGBJNLE?.Clear();
		PFIPKFALACH?.Clear();
		DGGPNIKFDGF?.Clear();
		NHFECPIENDA?.Clear();
		NLCPPGFGEJC?.Clear();
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && GMMIGGJGEOP != null)
		{
			uint num = DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
			uint num2 = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0u);
			switch (num)
			{
			case 10u:
				KKBNLKFFOAK(num2);
				Singleton<MessageSystemEx>.Instance.SendMessage(6006u, null, num2);
				break;
			case 50u:
				HIDLIDBANIO(num2);
				break;
			}
		}
	}

	public bool JILPJOLLMOG(ICollection<uint> OBPGOHEPDJN)
	{
		if (OBPGOHEPDJN == null || OBPGOHEPDJN.Count == 0)
		{
			return false;
		}
		foreach (uint item in OBPGOHEPDJN)
		{
			if (GMMIGGJGEOP.ContainsKey(item) && GMMIGGJGEOP.get_Item(item).ANCLLGMIGPE)
			{
				return true;
			}
		}
		return false;
	}

	public int EIGFFABDPFP()
	{
		int num = 0;
		List<PEMMOHFFODA> list = MNEFIHBJODH();
		for (uint num2 = 0u; num2 < list.Count; num2++)
		{
			num += MJJLJMCAFIM(list.get_Item((int)num2).IHCHOJFOAAJ, NHLHMJJEBPK: true);
		}
		return num;
	}

	public long AELAFLKDHGL(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.AELAFLKDHGL(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AchievementChallenge, IHCHOJFOAAJ);
	}

	private void DBGONEAPLBB(uint GMFDGLLPILG)
	{
		if (JPKJOGBJNLE == null)
		{
			JPKJOGBJNLE = new List<string>();
		}
		if (GMMIGGJGEOP != null && GMMIGGJGEOP.ContainsKey(GMFDGLLPILG))
		{
			DBLBIMMFHMH dBLBIMMFHMH = GMMIGGJGEOP.get_Item(GMFDGLLPILG);
			PDOCNHDPILG.FAEMHBBAFIJ("成就", dBLBIMMFHMH.MOLMKCBPIAH, dBLBIMMFHMH.JHEKKJEKJGB);
		}
	}

	public int EEGODJCJOEI(uint DLLNHEHNJLO)
	{
		int num = 0;
		List<uint> list = new List<uint>();
		if (CHIJDMMHFOG.ContainsKey(DLLNHEHNJLO))
		{
			foreach (DBLBIMMFHMH item in CHIJDMMHFOG.get_Item(DLLNHEHNJLO))
			{
				if (list.Contains(item.BJHIGAPDGBP / 100) || item.BAAFFGEDLBK.Count <= 0)
				{
					continue;
				}
				if (item.ANCLLGMIGPE || item.EDLALKJILIH)
				{
					num++;
					continue;
				}
				num++;
				if ((!item.ANCLLGMIGPE && item.GMIACNLMPAB) || (item.ANCLLGMIGPE && item.EDLALKJILIH && !item.GMIACNLMPAB))
				{
					list.Add(item.BJHIGAPDGBP / 100);
				}
			}
		}
		return num;
	}

	public int HFCFCGDGDFD()
	{
		if (KEAPMBGCMOI(4u))
		{
			return 1;
		}
		if (KEAPMBGCMOI(5u))
		{
			return 1;
		}
		return 0;
	}

	public uint POIIGMOMBGB(uint FPFBCCPHMNH)
	{
		uint num = 0u;
		if (GMMIGGJGEOP == null)
		{
			return num;
		}
		foreach (KeyValuePair<uint, DBLBIMMFHMH> item in GMMIGGJGEOP)
		{
			if (item.Value.ANCLLGMIGPE)
			{
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(item.Value.BJHIGAPDGBP);
				if (dataById.OBMPCABEPHF != 0 && dataById != null && dataById.OBMPCABEPHF - 1 == FPFBCCPHMNH)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool ILHHHFJDEOA(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return false;
		}
		return Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, IHCHOJFOAAJ);
	}
}
