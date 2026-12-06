using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Sirenix.Utilities;
using Unity.Mathematics;
using UnityEngine;

public class IKLGPGLPCHM : Singleton<IKLGPGLPCHM>
{
	public enum DEOMOELBICL
	{
		ActiveSkillFunction = 1,
		LevelUp,
		AddEntry,
		CardInventoryExpend,
		RandomlyDestroyItem,
		RandomlyObtainItem,
		AddBuff,
		ProvideDamageFactor,
		AddCoin,
		ChangeStoreItemPrice,
		ChangeStoreRefreshPrice,
		ElementCountIceIncludeFire,
		ElementCountFireIncludeIce,
		DynamicDamageFactor
	}

	public enum ENBJFPILGOD
	{
		OnAcquired = 1,
		OnBattleEnd,
		OnEnterBattle,
		OnCoinChanged,
		OnPaidForItem,
		OnAnyItemChanged
	}

	public class GKEFILFPFEF
	{
		public uint MCIINMAPGGK;

		public ulong BJPEBNLKAGJ;

		public List<(uint, uint)> DBGPPAOMALA;

		public List<FPBCEDOHOLD> MLAHCOAMDNI;

		public GKEFILFPFEF()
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
	private sealed class NMKMIHOACPJ
	{
		public IKLGPGLPCHM _003C_003E4__this;

		public Action callback;

		public NMKMIHOACPJ()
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

		internal void JHINOCHLFPF(int rtCode)
		{
			if (!rtCode.PDGJBGCPCDD())
			{
				_003C_003E4__this.HLIFMPEAOFM();
				_003C_003E4__this.INCLDHLDOCJ(HKHMJEHONJA: false);
			}
			else
			{
				_003C_003E4__this.INCLDHLDOCJ(HKHMJEHONJA: false);
				callback?.Invoke();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MFFKOPAIKDA
	{
		public int index;

		public IKLGPGLPCHM _003C_003E4__this;
	}

	[CompilerGenerated]
	private sealed class OHIFIAPBFOJ
	{
		public List<double> tmp;

		public IKLGPGLPCHM _003C_003E4__this;

		public int usedExtraTimes;

		public Dictionary<int, List<FPBCEDOHOLD>> cardListMap;

		public Dictionary<int, double> cardFactorMap;

		public double minFactor;

		public int minKey;

		public Action<FPBCEDOHOLD> _003C_003E9__0;

		internal void PLJDAAMIGME(FPBCEDOHOLD card)
		{
			tmp.Clear();
			double num = _003C_003E4__this.MIHJGPAJDHC(card.JKBFIAPPDKF, 11u, tmp);
			uint x = card.BBHEKFMDPOI;
			int num2 = ((tmp.Count > 0) ? ((int)tmp.get_Item(0)) : 0);
			usedExtraTimes += math.min((int)x, num2);
			if (card.AJIIKBKJPND())
			{
				int key = (int)((num2 > 0) ? card.BJHIGAPDGBP : 0);
				if (!cardListMap.ContainsKey(key))
				{
					cardListMap.set_Item(key, new List<FPBCEDOHOLD>());
					cardFactorMap.set_Item(key, 1.0);
				}
				cardListMap.get_Item(key).Add(card);
				cardFactorMap.get_Item(key) *= num / 1000.0;
				if (minFactor > cardFactorMap.get_Item(key))
				{
					minKey = key;
					minFactor = cardFactorMap.get_Item(key);
				}
			}
		}

		public OHIFIAPBFOJ()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ONCHACOIFOG
	{
		public IKLGPGLPCHM _003C_003E4__this;

		public Dictionary<uint, double> tmpCardFactorCounter;
	}

	[CompilerGenerated]
	private sealed class KNCFMBLPCBI
	{
		public IKLGPGLPCHM _003C_003E4__this;

		public uint extra;

		public Action<FPBCEDOHOLD> _003C_003E9__0;

		public KNCFMBLPCBI()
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

		internal void JKGMBEJELKP(FPBCEDOHOLD card)
		{
			string text = _003C_003E4__this.PGMCNPOACJD(card.JKBFIAPPDKF, 4u);
			extra += (uint)(text.StartsWith("#") ? CGEMHMDNGBH.BBENFCPEDII((float)DLPLGNHPJKE.OBMBLPHCNOB(null, null, text)) : ((int)card.DNKINNAGKKE));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FGEHFLNIFOK
	{
		public RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> list;
	}

	[CompilerGenerated]
	private sealed class GDIDHKBFAHK
	{
		public List<(uint, uint)> obtainList;

		public MMHMPMJMHHN card;

		public IKLGPGLPCHM _003C_003E4__this;

		public List<MMHMPMJMHHN> cards;

		public Action callback;

		public GDIDHKBFAHK()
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

		internal void DKKANPNJHEG(uint gunId)
		{
			obtainList.Add((card.IHCHOJFOAAJ, gunId));
			_003C_003E4__this.JMNGICOOGCK(cards, obtainList, callback);
		}
	}

	[CompilerGenerated]
	private sealed class PIOEPPAIPBO
	{
		public bool found;

		public PIOEPPAIPBO()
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

		internal void FCIMPIGHIOA(FPBCEDOHOLD c)
		{
			if (c.AJIIKBKJPND())
			{
				found = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class CFLEIELFFOE
	{
		public IKLGPGLPCHM _003C_003E4__this;

		public FPBCEDOHOLD card;

		public List<(uint, uint)> obtainList;

		public List<FPBCEDOHOLD> lostList;

		internal void GAKCMMPBGJL()
		{
			_003C_003E4__this.LMJOPJGEFII = new GKEFILFPFEF
			{
				MCIINMAPGGK = card.BJHIGAPDGBP,
				BJPEBNLKAGJ = card.DNKINNAGKKE,
				DBGPPAOMALA = obtainList,
				MLAHCOAMDNI = lostList
			};
		}

		public CFLEIELFFOE()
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
	private sealed class HABOEOGGNMK
	{
		public uint[] args;

		public HABOEOGGNMK()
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

		internal bool JOMCHBMEKLM(uint param)
		{
			return param == args[0];
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BJDJAHBFACG
	{
		public IKLGPGLPCHM _003C_003E4__this;

		public RepeatedField<KAFNHLIEPJL> opList;
	}

	public uint CPNDFIDKOMJ;

	public uint ACCHPHKNGDD;

	public uint HEHLNDFKNCN;

	private Dictionary<uint, Dictionary<uint, double>> LMONPJELKCM = new Dictionary<uint, Dictionary<uint, double>>();

	private Dictionary<uint, List<FPBCEDOHOLD>> KMMENDBEDGJ = new Dictionary<uint, List<FPBCEDOHOLD>>();

	private Dictionary<FPBCEDOHOLD, uint> JCCGFMNOELB = new Dictionary<FPBCEDOHOLD, uint>();

	private Dictionary<uint, List<FPBCEDOHOLD>> LODOJOPGEMN = new Dictionary<uint, List<FPBCEDOHOLD>>();

	private Dictionary<uint, List<uint>> DJBAHONFKJL = new Dictionary<uint, List<uint>>();

	private List<FPBCEDOHOLD> KIHJEPLENEE = new List<FPBCEDOHOLD>();

	private List<FPBCEDOHOLD> GEFOINKIMLE = new List<FPBCEDOHOLD>();

	private List<FPBCEDOHOLD> GFDNPKGNGNE = new List<FPBCEDOHOLD>();

	private const int BMDDEJMPNKE = 60;

	private bool MIOPJJPDLJL;

	private AJKNCHEJGEA JGJCAHAFEIL;

	private bool DGNGELLBIIO;

	private uint EGAJCNIEMJL;

	private Dictionary<uint, List<uint>> KAABNIBBHLO = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, List<uint>> BCJAADKGBOH = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, int> BCAAMBMNBPK = new Dictionary<uint, int>();

	public static uint FHIJJKLFAHG;

	public static uint IPPKEKIMFHE = 101u;

	public static uint DBJDAGCJPHI;

	public static uint MGNLICJOJHM;

	public static uint PGJJBAMMDHK;

	public HOIDEJNGKPL FFOLHHEHLBC = HOIDEJNGKPL.Normal;

	public HOIDEJNGKPL EMEDBHICOAE = HOIDEJNGKPL.Normal;

	public static int MIOBMOBOHHL = 4;

	public static bool LHKIHLPBPMC = false;

	public static bool ALKIPJHHIFC = false;

	private List<uint> CNOIPMMJOPB = new List<uint>();

	private GKEFILFPFEF LMJOPJGEFII;

	private Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.DMKCLBMNADB> NKFFOEECCMJ;

	private Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM> KJHEPIONLLM;

	private Dictionary<uint, uint> EKMIPDHPPNF;

	private LHLOIAGEOLL DOFBJOACPKN;

	private List<uint> MOBEMNLBKCI;

	private Dictionary<uint, uint> NIFEMOCFCIE;

	private List<uint> BMBDEFIINNP;

	private List<MMNCHLHLLID> EDNJOMNCJMM;

	private Dictionary<uint, AOLFEMLJIDE> HJDANBIOBJE = new Dictionary<uint, AOLFEMLJIDE>();

	private Dictionary<uint, AOLFEMLJIDE> HMLEEJOPGAB = new Dictionary<uint, AOLFEMLJIDE>();

	private Dictionary<uint, uint> HJGOCLCMEPB = new Dictionary<uint, uint>();

	private Dictionary<uint, double> AGNCGNKCHCC = new Dictionary<uint, double>();

	[CompilerGenerated]
	private uint ELEDGIPCAIN__BackingField;

	[CompilerGenerated]
	private uint AENBNEAKKAL__BackingField;

	[CompilerGenerated]
	private uint BHANPKFNPAK__BackingField;

	public List<uint> PEPAFKJLGOJ = new List<uint>();

	public Dictionary<uint, uint> JAMLOABDOIK = new Dictionary<uint, uint>();

	public uint PNCEGCNFENE;

	[CompilerGenerated]
	private ulong DBMPJMNMPNC__BackingField;

	[CompilerGenerated]
	private ulong DJFFNBHMMEM__BackingField;

	private Dictionary<uint, uint> OLCKOCCPPLJ = new Dictionary<uint, uint>();

	public Dictionary<uint, Dictionary<uint, double>> GOABJFLLEIC => LMONPJELKCM;

	public bool BGMGABCPPFN => MIOPJJPDLJL;

	public EOBNJKIJLHJ AAHAMKPCBFJ => LKPKEOCIFAI.PJODIHMJDKA.GetDataById(IPPKEKIMFHE);

	public Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.DMKCLBMNADB> INIMKBCKKIK => NKFFOEECCMJ;

	public Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM> NAFMLNDGLNP => KJHEPIONLLM;

	public Dictionary<uint, uint> HACBDIIADKA => EKMIPDHPPNF;

	public LHLOIAGEOLL MDNLDCOGPDD => DOFBJOACPKN;

	public List<uint> JHPDILDJHLG => MOBEMNLBKCI;

	public Dictionary<uint, uint> NAMAEIMGDAE => NIFEMOCFCIE;

	public List<uint> KBOIBMIJENE => BMBDEFIINNP;

	public bool GILPIPGFGPG
	{
		get
		{
			string attr = "AutoChessTodayViewed" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
			if (!GameSettingConfig.HasKey(attr))
			{
				return false;
			}
			string text = GameSettingConfig.GetString(attr);
			string value = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString("yyyy-MM-dd");
			if (!text.Equals(value))
			{
				return false;
			}
			return true;
		}
		set
		{
			if (value)
			{
				string attr = "AutoChessTodayViewed" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
				string value2 = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString("yyyy-MM-dd");
				GameSettingConfig.SetString(attr, value2);
			}
		}
	}

	public Dictionary<uint, AOLFEMLJIDE> FFGDANFFDON => HJDANBIOBJE;

	public Dictionary<uint, AOLFEMLJIDE> CIPNFIHOFFE => HMLEEJOPGAB;

	public uint OOPCDMFNNIE
	{
		[CompilerGenerated]
		get
		{
			return ELEDGIPCAIN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ELEDGIPCAIN__BackingField = value;
		}
	}

	public uint JBKOIPPEGJK
	{
		[CompilerGenerated]
		get
		{
			return AENBNEAKKAL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AENBNEAKKAL__BackingField = value;
		}
	}

	public uint GHAALJEGJLP
	{
		[CompilerGenerated]
		get
		{
			return BHANPKFNPAK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BHANPKFNPAK__BackingField = value;
		}
	}

	public ulong ABBPAMNLFBO
	{
		[CompilerGenerated]
		get
		{
			return DBMPJMNMPNC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DBMPJMNMPNC__BackingField = value;
		}
	}

	public ulong ODPNAGCHPJP
	{
		[CompilerGenerated]
		get
		{
			return DJFFNBHMMEM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DJFFNBHMMEM__BackingField = value;
		}
	}

	public void AEJKPCOKKAJ(uint INBEPFFJIJG, List<(uint, uint)> OCLAKILGNFG, Action JJKNCOLEFOO = null)
	{
		int count = CMCALDLFGIF(LCBLEONIMMM.Item).Count;
		INBEPFFJIJG = Math.Max(0u, Math.Min(IHKJGLOKOPE() - (uint)count, INBEPFFJIJG));
		List<MMHMPMJMHHN> list = new List<MMHMPMJMHHN>();
		List<MMHMPMJMHHN> list2 = new List<MMHMPMJMHHN>();
		bool flag = true;
		if (INBEPFFJIJG != 0)
		{
			LKPKEOCIFAI.PBKIOJKNIAI.ForcePreLoadAll();
			Dictionary<MMHMPMJMHHN, uint> dictionary = new Dictionary<MMHMPMJMHHN, uint>();
			for (int i = 0; i < LKPKEOCIFAI.PBKIOJKNIAI.Count; i++)
			{
				MMHMPMJMHHN dataByIndex = LKPKEOCIFAI.PBKIOJKNIAI.GetDataByIndex(i);
				if (dataByIndex.PAPJDGEPNMB == 2)
				{
					uint num = dataByIndex.DICNBHAFLLM;
					uint num2 = JAKAINHIGOB(dataByIndex.IHCHOJFOAAJ);
					num = Math.Max(0u, num - num2);
					if (num != 0)
					{
						dictionary.Add(dataByIndex, 1u);
					}
				}
			}
			uint num3 = 0u;
			foreach (KeyValuePair<MMHMPMJMHHN, uint> item in dictionary)
			{
				num3 += item.Key.HKBKMKOIBMD * item.Value;
			}
			for (int j = 0; j < INBEPFFJIJG; j++)
			{
				if (dictionary.Count == 0)
				{
					break;
				}
				float num4 = UnityEngine.Random.Range(0f, num3);
				float num5 = 0f;
				foreach (KeyValuePair<MMHMPMJMHHN, uint> item2 in dictionary)
				{
					MMHMPMJMHHN key = item2.Key;
					uint value = item2.Value;
					num5 += (float)(key.HKBKMKOIBMD * value);
					if (!(num5 >= num4))
					{
						continue;
					}
					if (flag)
					{
						list2.Add(key);
						dictionary.set_Item(key, 0u);
						num3 -= key.HKBKMKOIBMD * value;
						if (key.BMFGKPOKFFP != 0)
						{
							list.Add(key);
						}
					}
					else
					{
						list2.Add(key);
						dictionary.get_Item(key)--;
						num3 -= key.HKBKMKOIBMD;
						if (key.BMFGKPOKFFP != 0)
						{
							list.Add(key);
						}
					}
					break;
				}
			}
		}
		foreach (MMHMPMJMHHN item3 in list2)
		{
			if (!list.Contains(item3))
			{
				OCLAKILGNFG.Add((item3.IHCHOJFOAAJ, 0u));
			}
		}
		JJKNCOLEFOO?.Invoke();
	}

	private bool EJMKJEOEILL(DEOMOELBICL OJENKFHCNHE)
	{
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			PIOEPPAIPBO CS_0024_003C_003E8__locals3 = new PIOEPPAIPBO();
			CS_0024_003C_003E8__locals3.found = false;
			NHBDEGKHLKI(item, OJENKFHCNHE, (FPBCEDOHOLD c) =>
			{
				if (c.AJIIKBKJPND())
				{
					CS_0024_003C_003E8__locals3.found = true;
				}
			});
			if (CS_0024_003C_003E8__locals3.found)
			{
				return true;
			}
		}
		return false;
	}

	public void EKNCMNOAHPE(PICCAADLCED IOMJJOIODFH)
	{
		if (!CNOIPMMJOPB.Contains(IOMJJOIODFH.IHCHOJFOAAJ))
		{
			CNOIPMMJOPB.Add(IOMJJOIODFH.IHCHOJFOAAJ);
			AGNCGNKCHCC.Add(IOMJJOIODFH.IHCHOJFOAAJ, 0.0);
			LODOJOPGEMN.Add(IOMJJOIODFH.IHCHOJFOAAJ, BOIIHNGHLIB(IOMJJOIODFH.IHCHOJFOAAJ));
		}
	}

	private void LOFNBFEALCJ(KBHFDGGFNMO MKEEPLMCHFD)
	{
		DOFBJOACPKN = MKEEPLMCHFD.LJDLEPMJMDL;
		EDHPCGILGOI();
		AENOJAACKOK();
	}

	public void KNLEGGODLDN(PICCAADLCED IOMJJOIODFH)
	{
		if (CNOIPMMJOPB.Contains(IOMJJOIODFH.IHCHOJFOAAJ))
		{
			CNOIPMMJOPB.Remove(IOMJJOIODFH.IHCHOJFOAAJ);
			AGNCGNKCHCC.Remove(IOMJJOIODFH.IHCHOJFOAAJ);
			LODOJOPGEMN.Remove(IOMJJOIODFH.IHCHOJFOAAJ);
		}
	}

	public void LAJLHLHCNGG(uint MJHPKEMCECN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CMKNHEAACAB cMKNHEAACAB = new CMKNHEAACAB();
		cMKNHEAACAB.FHIJJKLFAHG = FHIJJKLFAHG;
		cMKNHEAACAB.KGBIGGPOJMF = MJHPKEMCECN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cMKNHEAACAB, JJKNCOLEFOO);
	}

	private void GKIDIPDJGJO(OKMEHIHCHML IHIJNGMLPPK)
	{
		DBJDAGCJPHI = IHIJNGMLPPK.GICFPAGICGE;
		DOFBJOACPKN = IHIJNGMLPPK.LJDLEPMJMDL;
		EDHPCGILGOI();
	}

	public List<KFFHFBDADEM> PLOIDMEDILC()
	{
		CDGDCOFEIDO dataById = LKPKEOCIFAI.MICEBONGIBD.GetDataById(AAHAMKPCBFJ.MLDLIHPEINM);
		List<KFFHFBDADEM> list = new List<KFFHFBDADEM>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			KFFHFBDADEM dataById2 = LKPKEOCIFAI.GEJHFGBDAHK.GetDataById(item);
			list.Add(dataById2);
		}
		return list;
	}

	public bool CGFBDMMLKBO()
	{
		foreach (uint item in AAHAMKPCBFJ.KOPEKKOAHAD)
		{
			if (KIPMKILPKIB(item))
			{
				return true;
			}
		}
		return false;
	}

	public void JBNDMODOKCK(uint KOKKEMABOMA, uint INBEPFFJIJG = 1u, ulong IMBDBDFDNLH = 0uL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!BGMGABCPPFN)
		{
			KJAFOMAILDF();
			INCLDHLDOCJ(HKHMJEHONJA: true);
			KLLBGKCCJIB kLLBGKCCJIB = new KLLBGKCCJIB();
			kLLBGKCCJIB.FHIJJKLFAHG = FHIJJKLFAHG;
			kLLBGKCCJIB.GICFPAGICGE = DOFBJOACPKN.GICFPAGICGE;
			kLLBGKCCJIB.CDAMBBCNFED.Add(KOKKEMABOMA, INBEPFFJIJG);
			BDNDPFAINOI((int)((0 - DFANAHMLAPI(KOKKEMABOMA)) * INBEPFFJIJG));
			AJGKIHBPIHC(KOKKEMABOMA, INBEPFFJIJG, IMBDBDFDNLH);
			EBGPLBDNNAI(ENBJFPILGOD.OnPaidForItem, KOKKEMABOMA);
			EBGPLBDNNAI(ENBJFPILGOD.OnAcquired, KOKKEMABOMA);
			EBGPLBDNNAI(ENBJFPILGOD.OnAnyItemChanged, KOKKEMABOMA);
			if (LMJOPJGEFII != null)
			{
				BABOAINBOOD(kLLBGKCCJIB.JIJOKOJKNCG, LMJOPJGEFII);
				LMJOPJGEFII = null;
			}
			HFPLAOCPGHF(kLLBGKCCJIB.GKCKMEJAGEH);
			kLLBGKCCJIB.CPNDFIDKOMJ = CPNDFIDKOMJ;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kLLBGKCCJIB, JJKNCOLEFOO);
		}
	}

	public List<FPBCEDOHOLD> CNPFCNCKBAP(uint GLMHFKJLMDP)
	{
		if (LODOJOPGEMN.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value;
		}
		return new List<FPBCEDOHOLD>();
	}

	private void KFBEHHGIFFM(uint GJJKJBNCPDK, uint CMIJCFHPPEM, uint PHBNMLDOHAM)
	{
		uint num = DCPGOIIBFMK(CMIJCFHPPEM);
		if (!HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			return;
		}
		foreach (JACLJJCBFKK item in value.EIFBEBIFELO)
		{
			uint num2 = DCPGOIIBFMK(item.CMIJCFHPPEM);
			if (num != 0 && num == num2)
			{
				item.DFAPJMAHEKF = PHBNMLDOHAM;
			}
		}
	}

	public void AMIOACBMCJD(uint KOKKEMABOMA, uint INBEPFFJIJG = 1u, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!BGMGABCPPFN)
		{
			KJAFOMAILDF();
			INCLDHLDOCJ(HKHMJEHONJA: true);
			KLLBGKCCJIB kLLBGKCCJIB = new KLLBGKCCJIB();
			kLLBGKCCJIB.FHIJJKLFAHG = FHIJJKLFAHG;
			kLLBGKCCJIB.GICFPAGICGE = DOFBJOACPKN.GICFPAGICGE;
			kLLBGKCCJIB.MLEMPDOAFLA.Add(KOKKEMABOMA, INBEPFFJIJG);
			uint lNMBPJHDCHD = FPBCEDOHOLD.HPNBPLOHCPH(KOKKEMABOMA) * INBEPFFJIJG;
			BDNDPFAINOI((int)lNMBPJHDCHD);
			OFBPEOPBPKP(KOKKEMABOMA, (int)INBEPFFJIJG);
			CCIMOOBDLHH();
			CLHLHEJGPFJ();
			HFPLAOCPGHF(kLLBGKCCJIB.GKCKMEJAGEH);
			kLLBGKCCJIB.CPNDFIDKOMJ = CPNDFIDKOMJ;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kLLBGKCCJIB, JJKNCOLEFOO);
		}
	}

	private void GJMLANEJEBN(CPJNPJCLIOI CONEILLICCH)
	{
		EBGPLBDNNAI(ENBJFPILGOD.OnEnterBattle);
	}

	public bool HEOMBEFKEAD(uint MCIINMAPGGK)
	{
		List<uint> list = JEDAJACLIAD(MCIINMAPGGK);
		if (list == null)
		{
			return false;
		}
		return list.Count > 0;
	}

	public bool LFJKHJBFGEO()
	{
		return DOFBJOACPKN != null;
	}

	public PICOKICCCCL AJBJCJKOPFE(CAHNNGEOBAG DOIHOGIHGIF)
	{
		if (DOFBJOACPKN == null && DOIHOGIHGIF.FHGHOBHELNK == 0)
		{
			return PICOKICCCCL.Doing;
		}
		if (DOFBJOACPKN == null)
		{
			return PICOKICCCCL.Pending;
		}
		if (DOFBJOACPKN.GEHOGGPABCP.Contains(DOIHOGIHGIF.IHCHOJFOAAJ))
		{
			return PICOKICCCCL.Completed;
		}
		if (DOIHOGIHGIF.FHGHOBHELNK != 0 && DOFBJOACPKN.GEHOGGPABCP.Contains(DOIHOGIHGIF.FHGHOBHELNK))
		{
			return PICOKICCCCL.Doing;
		}
		if (DOIHOGIHGIF.FHGHOBHELNK == 0 && DHONKFBBBDI() <= 0)
		{
			return PICOKICCCCL.Doing;
		}
		return PICOKICCCCL.Pending;
	}

	public void CBIDEMCCBDK()
	{
		foreach (FPBCEDOHOLD item in KIHJEPLENEE)
		{
			item.BBDMNEJOPDM();
		}
	}

	public List<FPBCEDOHOLD> CMCALDLFGIF(LCBLEONIMMM PAPJDGEPNMB, bool IFJEAGDBLID = false, bool FBNDDLMEIIE = false)
	{
		List<FPBCEDOHOLD> list = new List<FPBCEDOHOLD>();
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID))
		{
			if ((ulong)item.NLCEOGLCJCH == (ulong)PAPJDGEPNMB)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void BPEEPLEKJII()
	{
		foreach (List<FPBCEDOHOLD> value in KMMENDBEDGJ.Values)
		{
			value.Clear();
		}
		CCIMOOBDLHH();
		CLHLHEJGPFJ();
	}

	public List<FPBCEDOHOLD> PNPHKLLNCIL(uint GLMHFKJLMDP, bool IFJEAGDBLID = false)
	{
		List<FPBCEDOHOLD> list = new List<FPBCEDOHOLD>();
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID))
		{
			if (item.JKBFIAPPDKF.BMFGKPOKFFP == 0 || (uint)item.DNKINNAGKKE == GLMHFKJLMDP)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public uint JNBAFCLLJKI(uint GJJKJBNCPDK, PBLLDDPJBOL GLPNFCLJLKI)
	{
		uint num = 0u;
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			uint key = 0u;
			foreach (NBGFAFICHPM item in value.NPADOJPIPLM)
			{
				if (item.GLPNFCLJLKI == GLPNFCLJLKI)
				{
					key = item.HOPNIEACGGL;
					num = item.CLAODKOENFB;
				}
			}
			if (OLCKOCCPPLJ.TryGetValue(key, out var value2))
			{
				num += value2;
			}
		}
		return num;
	}

	public string PGMCNPOACJD(MMHMPMJMHHN HMKOFCBPMGD, uint NIBPJNFAFLJ)
	{
		return PGMCNPOACJD(HMKOFCBPMGD.LKGEBFIENKA, HMKOFCBPMGD.MCEOMMDFAOD, NIBPJNFAFLJ);
	}

	public bool LIEDJELLKJN(PICCAADLCED IOMJJOIODFH)
	{
		foreach (uint item in CNOIPMMJOPB)
		{
			if (item == IOMJJOIODFH.IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	public (uint, uint) ABHBOKNCFLA(uint JBNLGMDCFFI, uint GOLBJICPKEE, out uint JJDBINEHHEK)
	{
		JJDBINEHHEK = 0u;
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return (0u, 0u);
		}
		uint item = 0u;
		uint item2 = 0u;
		JKEGEFAIOMB dataById2 = LKPKEOCIFAI.MKCPCHGPAGL.GetDataById(dataById.GAKNJLEKKNA);
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			NEKBCONKJAN dataById3 = LKPKEOCIFAI.IOKFMKBGGDM.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (GOLBJICPKEE >= dataById3.GOLBJICPKEE)
			{
				JJDBINEHHEK = dataById3.JJDBINEHHEK;
				item = dataById3.GOLBJICPKEE;
				continue;
			}
			item2 = dataById3.GOLBJICPKEE;
			break;
		}
		return (item, item2);
	}

	public void NMOMPNKNLMK(uint PAPNJOHELJJ, List<uint> DANCNFFEKJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BEHHGBFCLMP bEHHGBFCLMP = new BEHHGBFCLMP();
		bEHHGBFCLMP.FHIJJKLFAHG = FHIJJKLFAHG;
		bEHHGBFCLMP.GICFPAGICGE = PAPNJOHELJJ;
		bEHHGBFCLMP.IHGLDBEGENK.AddRange(DANCNFFEKJG);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bEHHGBFCLMP, JJKNCOLEFOO);
	}

	public bool NDHKIHFJDAJ(uint GLMHFKJLMDP, CNCMMPAFKON JKJFFNKCNIF)
	{
		bool flag = false;
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			if (item.JKBFIAPPDKF.FOALNGBDNFN.Count != 0 && (item.JKBFIAPPDKF.BMFGKPOKFFP == 0 || item.DNKINNAGKKE == GLMHFKJLMDP) && (!HEOMBEFKEAD(item.BJHIGAPDGBP) || PEEAAJKIOFL(GLMHFKJLMDP, item.BJHIGAPDGBP)))
			{
				flag |= item.JKBFIAPPDKF.FOALNGBDNFN.Contains((uint)JKJFFNKCNIF);
			}
		}
		return flag;
	}

	public uint CACHPIPBLBF()
	{
		return PNCEGCNFENE;
	}

	public bool JMJBDJFBAJI(uint CMIJCFHPPEM)
	{
		return GameSettingConfig.GetBool(string.Format("{0}_{1}_{2}", Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, "ChessSkillRedPoint", CMIJCFHPPEM), defaultInt: true);
	}

	public void AENOJAACKOK()
	{
		CNOIPMMJOPB.Clear();
		AGNCGNKCHCC.Clear();
		LODOJOPGEMN.Clear();
	}

	public void JGFGHODLMOG(uint CMIJCFHPPEM)
	{
		GameSettingConfig.SetBool(string.Format("{0}_{1}_{2}", Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, "ChessSkillRedPoint", CMIJCFHPPEM), value: false);
	}

	private uint LPLFLEMOINO(uint GLMHFKJLMDP)
	{
		EGAEFMHBKFJ eGAEFMHBKFJ = Singleton<CCIBFPNNJGO>.Instance.PKBHFINDGGO(GLMHFKJLMDP);
		if (eGAEFMHBKFJ == null)
		{
			return 0u;
		}
		float num = eGAEFMHBKFJ.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Hpmax);
		return (uint)CGEMHMDNGBH.BGIOJLCMCEN(eGAEFMHBKFJ.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Hp) / num * 10000f);
	}

	public uint BIMGKDGBLIK(uint MKDJMAOBFPA)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NOLHIAKOPNH.KIMAIGBMALL;
		int count = repeatedField.Count;
		if (MKDJMAOBFPA >= count)
		{
			return repeatedField[count - 1];
		}
		return repeatedField[(int)MKDJMAOBFPA];
	}

	public void DPNMFAJEOLC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GFPPEHHFHKH gFPPEHHFHKH = new GFPPEHHFHKH();
		gFPPEHHFHKH.FHIJJKLFAHG = FHIJJKLFAHG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gFPPEHHFHKH, JJKNCOLEFOO);
	}

	public CAHNNGEOBAG PHMMBNOCGFB(uint JBNLGMDCFFI)
	{
		if (DOFBJOACPKN == null)
		{
			return OPCLGGHAPNE(JBNLGMDCFFI, 0).get_Item(0);
		}
		if (DOFBJOACPKN.GICFPAGICGE != JBNLGMDCFFI)
		{
			return OPCLGGHAPNE(JBNLGMDCFFI, 0).get_Item(0);
		}
		if (DOFBJOACPKN.GEHOGGPABCP == null)
		{
			return OPCLGGHAPNE(JBNLGMDCFFI, 0).get_Item(0);
		}
		int num = 0;
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(DOFBJOACPKN.GICFPAGICGE);
		for (int i = 0; i < dataById.CENIHJNJHLI.Count; i++)
		{
			List<CAHNNGEOBAG> list = OPCLGGHAPNE(DOFBJOACPKN.GICFPAGICGE, i);
			num += list.Count;
			if (num > DOFBJOACPKN.GEHOGGPABCP.Count)
			{
				return list.get_Item(DHONKFBBBDI());
			}
		}
		return OPCLGGHAPNE(DOFBJOACPKN.GICFPAGICGE, dataById.CENIHJNJHLI.Count - 1).get_Item(DHONKFBBBDI());
	}

	public (uint, uint) KIJKAHPPHCM(uint JBNLGMDCFFI, uint CFPDINLKEEA, out string PFBOKALCABJ)
	{
		PFBOKALCABJ = string.Empty;
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return (0u, 0u);
		}
		uint item = 0u;
		uint item2 = 0u;
		JJFEKGKJHJH dataById2 = LKPKEOCIFAI.EHCLINMOLPD.GetDataById(dataById.CFPDINLKEEA);
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			IPJJIBDEKOI dataById3 = LKPKEOCIFAI.BMCGMDIKMOM.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (CFPDINLKEEA >= dataById3.MPHFEJDJNHE)
			{
				PFBOKALCABJ = JPKBLHJDOAI.MEKONCAOKFG(dataById3.BFOKANBHAHP);
				item = dataById3.MPHFEJDJNHE;
				continue;
			}
			item2 = dataById3.MPHFEJDJNHE;
			break;
		}
		return (item, item2);
	}

	public List<FPBCEDOHOLD> LBIOMHBAEBN(uint INBEPFFJIJG)
	{
		List<FPBCEDOHOLD> list = new List<FPBCEDOHOLD>();
		uint num = 1u;
		List<FPBCEDOHOLD> list2 = CMCALDLFGIF(LCBLEONIMMM.Item);
		uint num2 = 0u;
		foreach (FPBCEDOHOLD item in list2)
		{
			_ = item;
			num2 += num;
		}
		for (int i = 0; i < INBEPFFJIJG; i++)
		{
			if (list2.Count == 0)
			{
				break;
			}
			float num3 = UnityEngine.Random.Range(0f, num2);
			float num4 = 0f;
			foreach (FPBCEDOHOLD item2 in list2)
			{
				num4 += (float)num;
				if (num4 >= num3)
				{
					list.Add(item2);
					list2.Remove(item2);
					num2 -= num;
					break;
				}
			}
		}
		return list;
	}

	public void GALFBCDNANP(uint LCHBIFICKIB, uint OILOCBFJNAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FHIJJKLFAHG = LCHBIFICKIB;
		IPPKEKIMFHE = OILOCBFJNAI;
		if (GPLDAPKOKKC())
		{
			JOKEJAPLKJO jOKEJAPLKJO = new JOKEJAPLKJO();
			jOKEJAPLKJO.FHIJJKLFAHG = LCHBIFICKIB;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jOKEJAPLKJO, JJKNCOLEFOO);
		}
	}

	public bool JMEDMFMLOBP(FPBCEDOHOLD FKPCIPALPIM)
	{
		return GFDNPKGNGNE.Contains(FKPCIPALPIM);
	}

	public void PCIMIMHMMBC()
	{
		foreach (uint item in ABEHPMLHEGP().ToList())
		{
			if (!HMLEEJOPGAB.ContainsKey(item))
			{
				CHOOIEHADFA(item, HMLEEJOPGAB);
			}
		}
	}

	public List<FPBCEDOHOLD> KDCEICGGEFH(uint MCIINMAPGGK)
	{
		if (!KMMENDBEDGJ.TryGetValue(MCIINMAPGGK, out var value))
		{
			return null;
		}
		return value;
	}

	private void OFBPEOPBPKP(uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		if (KMMENDBEDGJ.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			INBEPFFJIJG = CGEMHMDNGBH.OLCCKIFEKOG(INBEPFFJIJG, value.Count);
			if (INBEPFFJIJG > 0)
			{
				value.RemoveRange(0, INBEPFFJIJG);
			}
		}
	}

	private uint MCBOBEBFEJK(uint CMIJCFHPPEM, MapField<uint, uint> LEGHHIPHGCA)
	{
		CFGJIDLCGHL dataById = LKPKEOCIFAI.AIHIDDNCANL.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = 0u;
		using (IEnumerator<uint> enumerator = dataById.BJHIGAPDGBP.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				num = LKPKEOCIFAI.GLHEOFGCKNN.GetDataById(current).FIFDALEFCLO;
			}
		}
		if (num != 0 && LEGHHIPHGCA.ContainsKey(num))
		{
			return LEGHHIPHGCA[num];
		}
		return 0u;
	}

	public bool EKJPJDCKMHK(uint JBNLGMDCFFI, out List<uint> NOFFPLPFIDD)
	{
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			Debug.LogError($"自走棋章节{JBNLGMDCFFI}未找到相关数据，请检查配置");
			NOFFPLPFIDD = new List<uint> { 0u, 0u };
			return false;
		}
		if (dataById.AKJFLNJEBCF == string.Empty)
		{
			NOFFPLPFIDD = new List<uint> { 0u, 0u };
			return true;
		}
		string[] array = dataById.AKJFLNJEBCF.Split(':');
		OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM hPPEOIPPKFM = JJFFBKHJBHF(array[0].KBPCOLMMOPB());
		NOFFPLPFIDD = new List<uint>
		{
			array[0].KBPCOLMMOPB(),
			array[1].KBPCOLMMOPB()
		};
		return hPPEOIPPKFM.GCICHIBJGAK >= array[1].KBPCOLMMOPB();
	}

	public uint LPGKJIIEAGP(uint GJJKJBNCPDK)
	{
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			return value.OBPANELPFPI;
		}
		return LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GJJKJBNCPDK)?.EDOPELMMMDO ?? 0;
	}

	public void NHBDEGKHLKI(FPBCEDOHOLD FKPCIPALPIM, DEOMOELBICL NIBPJNFAFLJ, Action<FPBCEDOHOLD> JJKNCOLEFOO = null)
	{
		if (FKPCIPALPIM.JKBFIAPPDKF.MCEOMMDFAOD.Contains((uint)NIBPJNFAFLJ))
		{
			JJKNCOLEFOO?.Invoke(FKPCIPALPIM);
		}
		foreach (FPBCEDOHOLD item in FKPCIPALPIM.FEBMOFCHEKK)
		{
			if (item.JKBFIAPPDKF.MCEOMMDFAOD.Contains((uint)NIBPJNFAFLJ))
			{
				JJKNCOLEFOO?.Invoke(item);
			}
		}
	}

	public void CHOOIEHADFA(uint GJJKJBNCPDK, Dictionary<uint, AOLFEMLJIDE> IJJJIHNBIBN)
	{
		AOLFEMLJIDE aOLFEMLJIDE = new AOLFEMLJIDE();
		aOLFEMLJIDE.GJJKJBNCPDK = GJJKJBNCPDK;
		aOLFEMLJIDE.OBPANELPFPI = 0u;
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GJJKJBNCPDK);
		JACLJJCBFKK item = new JACLJJCBFKK(dataById.EABIIIPHOIB, 1u, AENJCKGJCKF.SkillAttack, NHJFIJAMMCJ: true);
		aOLFEMLJIDE.EIFBEBIFELO.Add(item);
		JACLJJCBFKK item2 = new JACLJJCBFKK(dataById.JBEBPCALEDD, 0u, AENJCKGJCKF.SkillA, NHJFIJAMMCJ: false);
		aOLFEMLJIDE.EIFBEBIFELO.Add(item2);
		JACLJJCBFKK item3 = new JACLJJCBFKK(dataById.GAINDJMAPCO, 0u, AENJCKGJCKF.SkillB, NHJFIJAMMCJ: false);
		aOLFEMLJIDE.EIFBEBIFELO.Add(item3);
		foreach (uint item5 in dataById.KNBHFLHNPHF)
		{
			JACLJJCBFKK item4 = new JACLJJCBFKK(item5, 0u, AENJCKGJCKF.PassiveSkill, NHJFIJAMMCJ: false);
			aOLFEMLJIDE.EIFBEBIFELO.Add(item4);
		}
		IJJJIHNBIBN.Add(GJJKJBNCPDK, aOLFEMLJIDE);
	}

	[CompilerGenerated]
	private void LEHGINAOKDL(FPBCEDOHOLD FKPCIPALPIM, uint GLMHFKJLMDP, ref ONCHACOIFOG P_2)
	{
		bool flag = FKPCIPALPIM.JKBFIAPPDKF.MCEOMMDFAOD.Contains(14u);
		bool flag2 = FKPCIPALPIM.JKBFIAPPDKF.MCEOMMDFAOD.Contains(8u);
		if ((flag || flag2) && (FKPCIPALPIM.JKBFIAPPDKF.BMFGKPOKFFP == 0 || (uint)FKPCIPALPIM.DNKINNAGKKE == GLMHFKJLMDP) && (!HEOMBEFKEAD(FKPCIPALPIM.BJHIGAPDGBP) || PEEAAJKIOFL(GLMHFKJLMDP, FKPCIPALPIM.BJHIGAPDGBP)))
		{
			double num = DLPLGNHPJKE.OBMBLPHCNOB(null, null, FKPCIPALPIM.JKBFIAPPDKF.LKGEBFIENKA);
			if (!P_2.tmpCardFactorCounter.ContainsKey(FKPCIPALPIM.BJHIGAPDGBP))
			{
				P_2.tmpCardFactorCounter.set_Item(FKPCIPALPIM.BJHIGAPDGBP, 0.0);
			}
			if (flag)
			{
				P_2.tmpCardFactorCounter.get_Item(FKPCIPALPIM.BJHIGAPDGBP) += num;
			}
			else if (FKPCIPALPIM.JKBFIAPPDKF.LKGEBFIENKA.StartsWith("#") && FKPCIPALPIM.JKBFIAPPDKF.IICGPCLBPMP != 1)
			{
				P_2.tmpCardFactorCounter.set_Item(FKPCIPALPIM.BJHIGAPDGBP, (double)FKPCIPALPIM.DNKINNAGKKE);
			}
			else
			{
				P_2.tmpCardFactorCounter.get_Item(FKPCIPALPIM.BJHIGAPDGBP) += num * (double)FKPCIPALPIM.BBHEKFMDPOI;
			}
		}
	}

	public List<FPBCEDOHOLD> EAHIMOKBJPC()
	{
		GEFOINKIMLE.Clear();
		foreach (FPBCEDOHOLD item in KIHJEPLENEE)
		{
			if (item.BJHIGAPDGBP != 0)
			{
				GEFOINKIMLE.Add(item);
			}
		}
		GEFOINKIMLE.Sort((FPBCEDOHOLD a, FPBCEDOHOLD b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE6*/;
		});
		return GEFOINKIMLE;
	}

	public void DBMIPBGKCIA(uint PAPNJOHELJJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JCKIMEBBGAL jCKIMEBBGAL = new JCKIMEBBGAL();
		jCKIMEBBGAL.FHIJJKLFAHG = FHIJJKLFAHG;
		jCKIMEBBGAL.GICFPAGICGE = PAPNJOHELJJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jCKIMEBBGAL, JJKNCOLEFOO);
	}

	public List<uint> JEDAJACLIAD(uint MCIINMAPGGK)
	{
		if (DJBAHONFKJL.Count == 0)
		{
			LKPKEOCIFAI.JCFHAKKHNKL.ForcePreLoadAll();
			for (int i = 0; i < LKPKEOCIFAI.JCFHAKKHNKL.Count; i++)
			{
				PICCAADLCED dataByIndex = LKPKEOCIFAI.JCFHAKKHNKL.GetDataByIndex(i);
				foreach (uint item in dataByIndex.NBGGHLPKICG)
				{
					if (!DJBAHONFKJL.ContainsKey(item))
					{
						DJBAHONFKJL.set_Item(item, new List<uint>());
					}
					DJBAHONFKJL.get_Item(item).Add(dataByIndex.IHCHOJFOAAJ);
				}
			}
		}
		if (!DJBAHONFKJL.TryGetValue(MCIINMAPGGK, out var value))
		{
			return null;
		}
		return value;
	}

	public NBGFAFICHPM KOFIMAGJNLG(uint GJJKJBNCPDK, PBLLDDPJBOL GLPNFCLJLKI)
	{
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			foreach (NBGFAFICHPM item in value.NPADOJPIPLM)
			{
				if (item.GLPNFCLJLKI == GLPNFCLJLKI)
				{
					return item;
				}
			}
		}
		return null;
	}

	public bool FONGCBLMMJL(uint GLMHFKJLMDP)
	{
		DBDMDKKLOGK dataById = LKPKEOCIFAI.HEPDEFBKPBN.GetDataById(AAHAMKPCBFJ.MIMIPLKFPGN);
		List<DECNAKOAMAE> list = new List<DECNAKOAMAE>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			DECNAKOAMAE dataById2 = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(item);
			list.Add(dataById2);
		}
		list.Sort((DECNAKOAMAE a, DECNAKOAMAE b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		List<uint> list2 = new List<uint>();
		foreach (DECNAKOAMAE item2 in list)
		{
			bool flag = GKFHGCKMJHH(item2.IHCHOJFOAAJ);
			bool flag2 = EKJPJDCKMHK(item2.IHCHOJFOAAJ);
			if (flag & flag2)
			{
				list2 = new List<uint>(item2.AHIMLLJCLLP);
			}
			if (!flag || !flag2)
			{
				break;
			}
		}
		return list2.Contains(GLMHFKJLMDP);
	}

	public void PGOHMLMACIC()
	{
		DebugCenter.Instance.MLOELOEPCIB(1f);
		BFGKEJIHOAG();
		DAHCOEKPIMK();
		uint jBNLGMDCFFI = ((DBJDAGCJPHI == 0) ? CCIBFPNNJGO.JBNLGMDCFFI : DBJDAGCJPHI);
		uint iPOPMAMCKGL = ((MGNLICJOJHM != 0) ? MGNLICJOJHM : (Singleton<CCIBFPNNJGO>.Instance.PLIAKPIMEOB?.IHCHOJFOAAJ ?? 0));
		CLDLIPLLOMB.KGOJLOGHJFH lCHDHKPOFMB = CLDLIPLLOMB.KGOJLOGHJFH.NLNDEEOIHNC(jBNLGMDCFFI, iPOPMAMCKGL, ABEHPMLHEGP().ToList(), DLPLGNHPJKE.JLNHEHFKHHJ());
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessSettlementDialog, lCHDHKPOFMB);
	}

	private void NCHCJNNDHFL(uint GJJKJBNCPDK, uint MLKAHBFGDKP)
	{
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			value.OBPANELPFPI = MLKAHBFGDKP;
			value.NPADOJPIPLM.Clear();
			LJBNAAILHEL dataById = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(value.OBPANELPFPI);
			for (int i = 0; i < dataById.DHCGOHLGEHM.Length; i++)
			{
				NBGFAFICHPM item = new NBGFAFICHPM(dataById.DHCGOHLGEHM[i], 0u, (PBLLDDPJBOL)i);
				value.NPADOJPIPLM.Add(item);
			}
		}
	}

	private bool DIEMNOBAHFL(uint CMIJCFHPPEM, RepeatedField<uint> DPEPHAICLOO)
	{
		return DPEPHAICLOO.Contains(CMIJCFHPPEM);
	}

	public void BDNDPFAINOI(int LNMBPJHDCHD, bool LDFHBJLFLDF = false)
	{
		if (LNMBPJHDCHD != 0)
		{
			EEJKACFGJNK((uint)Mathf.Max(0, (int)CPNDFIDKOMJ + LNMBPJHDCHD));
			if (LDFHBJLFLDF)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnCoinChangedByTrigger, this, LNMBPJHDCHD);
			}
			uint num = ((LNMBPJHDCHD > 0) ? 1u : 0u);
			EBGPLBDNNAI(ENBJFPILGOD.OnCoinChanged, num);
		}
	}

	public void COAPBGAOLCL(uint MCIINMAPGGK, ulong IMBDBDFDNLH = 0uL)
	{
		if (!KMMENDBEDGJ.TryGetValue(MCIINMAPGGK, out var value))
		{
			KMMENDBEDGJ.set_Item(MCIINMAPGGK, new List<FPBCEDOHOLD>());
		}
		value = KMMENDBEDGJ.get_Item(MCIINMAPGGK);
		value.Add(new FPBCEDOHOLD(MCIINMAPGGK, IMBDBDFDNLH));
		EBGPLBDNNAI(ENBJFPILGOD.OnAcquired, MCIINMAPGGK);
		EBGPLBDNNAI(ENBJFPILGOD.OnAnyItemChanged, MCIINMAPGGK);
		LoggerHelper.Info($"add card id[{MCIINMAPGGK}] with value[{IMBDBDFDNLH}]");
	}

	public AOLFEMLJIDE FGCFDCOAIAK(uint GJJKJBNCPDK)
	{
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			return value;
		}
		return null;
	}

	public bool EKJPJDCKMHK(uint JBNLGMDCFFI)
	{
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			Debug.LogError($"自走棋章节{JBNLGMDCFFI}未找到相关数据，请检查配置");
			return false;
		}
		if (dataById.AKJFLNJEBCF == string.Empty)
		{
			return true;
		}
		string[] array = dataById.AKJFLNJEBCF.Split(':');
		return JJFFBKHJBHF(array[0].KBPCOLMMOPB()).GCICHIBJGAK >= array[1].KBPCOLMMOPB();
	}

	public JACLJJCBFKK FEAOKBIKFLM(uint GJJKJBNCPDK, uint CMIJCFHPPEM)
	{
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			foreach (JACLJJCBFKK item in value.EIFBEBIFELO)
			{
				if (item.CMIJCFHPPEM == CMIJCFHPPEM)
				{
					return item;
				}
			}
		}
		return null;
	}

	public void DEGJOALOKAP()
	{
		JGJCAHAFEIL?.OFCHJEBIIKP();
		JGJCAHAFEIL = null;
	}

	public NEKBCONKJAN DLMKOKFAPLC(uint JBNLGMDCFFI, uint JJDBINEHHEK)
	{
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return null;
		}
		JKEGEFAIOMB dataById2 = LKPKEOCIFAI.MKCPCHGPAGL.GetDataById(dataById.GAKNJLEKKNA);
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			NEKBCONKJAN dataById3 = LKPKEOCIFAI.IOKFMKBGGDM.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (dataById3.JJDBINEHHEK == JJDBINEHHEK)
			{
				return dataById3;
			}
		}
		return null;
	}

	public void FPAOIOPNDBA()
	{
		JCCGFMNOELB.Clear();
	}

	public bool GPLDAPKOKKC()
	{
		FIIHKPPPKLA fIIHKPPPKLA = IIOACKCLELM();
		if (fIIHKPPPKLA == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= fIIHKPPPKLA.PJGLDKEOBNI)
		{
			return num < fIIHKPPPKLA.DPNEGCDHJHI;
		}
		return false;
	}

	public DECNAKOAMAE IHHOBOOGHLF()
	{
		DBDMDKKLOGK dataById = LKPKEOCIFAI.HEPDEFBKPBN.GetDataById(AAHAMKPCBFJ.MIMIPLKFPGN);
		uint num = uint.MaxValue;
		DECNAKOAMAE result = null;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			DECNAKOAMAE dataById2 = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(item);
			if (dataById2.PAPJDGEPNMB == 1 && dataById2.CNIAKPFKFJF == 2 && dataById2.IHCHOJFOAAJ < num)
			{
				num = dataById2.IHCHOJFOAAJ;
				result = dataById2;
			}
		}
		return result;
	}

	public void HLIFMPEAOFM()
	{
		if (!DGNGELLBIIO)
		{
			return;
		}
		CPNDFIDKOMJ = EGAJCNIEMJL;
		foreach (List<FPBCEDOHOLD> value in KMMENDBEDGJ.Values)
		{
			foreach (FPBCEDOHOLD item in value)
			{
				item.HLIFMPEAOFM();
			}
		}
		KJAFOMAILDF(JPBGHPPOIPH: false);
	}

	public void CELEMABFFDM(uint GJJKJBNCPDK, uint CMIJCFHPPEM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (LFJKHJBFGEO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660109));
			return;
		}
		IBAAKBODLCB iBAAKBODLCB = new IBAAKBODLCB();
		iBAAKBODLCB.FHIJJKLFAHG = FHIJJKLFAHG;
		iBAAKBODLCB.IPPIIGEJLDF = GJJKJBNCPDK;
		iBAAKBODLCB.BOEJKPDMCBH = CMIJCFHPPEM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iBAAKBODLCB, JJKNCOLEFOO);
	}

	public void IEJPEGDHOIF(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FKBPCILJKFO fKBPCILJKFO = new FKBPCILJKFO();
		fKBPCILJKFO.FHIJJKLFAHG = FHIJJKLFAHG;
		fKBPCILJKFO.GICFPAGICGE = DBJDAGCJPHI;
		fKBPCILJKFO.LHEMJAPJPEP = false;
		LHLOIAGEOLL lHLOIAGEOLL = new LHLOIAGEOLL();
		OBINJBOJMKG(lHLOIAGEOLL.INIMKBCKKIK, PNDFOLAMDHP: true);
		fKBPCILJKFO.LJDLEPMJMDL = lHLOIAGEOLL;
		NIFEMOCFCIE = null;
		BMBDEFIINNP = null;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fKBPCILJKFO, JJKNCOLEFOO);
	}

	public uint JOOIMBDJMNJ(uint GJJKJBNCPDK)
	{
		if (JAMLOABDOIK.TryGetValue(GJJKJBNCPDK, out var value))
		{
			return value;
		}
		return 10000u;
	}

	public uint DFANAHMLAPI(FPBCEDOHOLD FKPCIPALPIM)
	{
		uint lFMIGOLKPOJ = (uint)DLPLGNHPJKE.OBMBLPHCNOB(null, null, FKPCIPALPIM.JKBFIAPPDKF.HJIEKEMOAPE);
		return NNDLLDHGHIB(FKPCIPALPIM.BJHIGAPDGBP, lFMIGOLKPOJ);
	}

	public uint OGELOHDENEC(uint GLMHFKJLMDP)
	{
		if (HJGOCLCMEPB.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value;
		}
		return 1u;
	}

	public void EHCPJCDCFLI(FPBCEDOHOLD GOBGNNKBKJN, Action JJKNCOLEFOO = null)
	{
		NMKMIHOACPJ CS_0024_003C_003E8__locals6 = new NMKMIHOACPJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		uint cPNDFIDKOMJ = CPNDFIDKOMJ;
		uint num = DFANAHMLAPI(GOBGNNKBKJN);
		if (cPNDFIDKOMJ < num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660167));
			return;
		}
		JBNDMODOKCK(GOBGNNKBKJN.BJHIGAPDGBP, 1u, GOBGNNKBKJN.DNKINNAGKKE, (int rtCode) =>
		{
			if (!rtCode.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.HLIFMPEAOFM();
				CS_0024_003C_003E8__locals6._003C_003E4__this.INCLDHLDOCJ(HKHMJEHONJA: false);
			}
			else
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.INCLDHLDOCJ(HKHMJEHONJA: false);
				CS_0024_003C_003E8__locals6.callback?.Invoke();
			}
		});
	}

	public uint PHECDLHIPEJ(uint GJJKJBNCPDK, uint CMIJCFHPPEM)
	{
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			foreach (JACLJJCBFKK item in value.EIFBEBIFELO)
			{
				if (item.CMIJCFHPPEM == CMIJCFHPPEM)
				{
					return item.DFAPJMAHEKF;
				}
			}
		}
		return 0u;
	}

	private void LEBADKMGJHD(OIJCLJPCJGC MKEEPLMCHFD)
	{
		OLCKOCCPPLJ.Clear();
		DOFBJOACPKN = MKEEPLMCHFD.LJDLEPMJMDL;
		EDHPCGILGOI();
		FAAENDPGACH(MKEEPLMCHFD.LJDLEPMJMDL?.INIMKBCKKIK?.Values);
	}

	public double BFDDLMKHOGP(uint GLMHFKJLMDP, bool AAMMLLMOIEG = false, bool AHMKBACGOLA = false)
	{
		EGAEFMHBKFJ eGAEFMHBKFJ = Singleton<CCIBFPNNJGO>.Instance.PKBHFINDGGO(GLMHFKJLMDP);
		double num = KLHCLMLMAKD(GLMHFKJLMDP);
		if (!AAMMLLMOIEG && (Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE == PCEKHDLEJFP.Gaming || Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE == PCEKHDLEJFP.Pause))
		{
			float num2 = eGAEFMHBKFJ?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Damage_Increase) ?? 0f;
			if (!AHMKBACGOLA)
			{
				return math.max(0.0, (double)num2 + num);
			}
			return (double)(1f + num2) + num;
		}
		if (!AHMKBACGOLA)
		{
			return num;
		}
		return 1.0 + num;
	}

	public void EDHPCGILGOI()
	{
		GHAALJEGJLP = DOFBJOACPKN?.NEPGIDBICHN.LDGIGHCJCIM ?? 0;
		OOPCDMFNNIE = DOFBJOACPKN?.NEPGIDBICHN.OOPCDMFNNIE ?? 0;
		ABBPAMNLFBO = DOFBJOACPKN?.ABBPAMNLFBO ?? 0;
		ACCHPHKNGDD = DOFBJOACPKN?.JHKIEBMGDAE ?? 0;
		EEJKACFGJNK(DOFBJOACPKN?.NEPGIDBICHN.CPNDFIDKOMJ ?? 0);
		PFAOFGMAOKH(DOFBJOACPKN?.FNBAKCLHCIB);
		GFDDJPMDHOO(DOFBJOACPKN?.MCACIJBFFEH, DOFBJOACPKN?.GKCKMEJAGEH);
		if (KJHEPIONLLM != null)
		{
			foreach (KeyValuePair<uint, OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM> item in KJHEPIONLLM)
			{
				if (item.Key == DBJDAGCJPHI)
				{
					JBKOIPPEGJK = item.Value.GCICHIBJGAK;
					ODPNAGCHPJP = item.Value.ABBPAMNLFBO;
					break;
				}
			}
		}
		HMLEEJOPGAB.Clear();
		HJGOCLCMEPB.Clear();
		CNOIPMMJOPB.Clear();
		AGNCGNKCHCC.Clear();
		LODOJOPGEMN.Clear();
		JAMLOABDOIK.Clear();
		if (DOFBJOACPKN != null)
		{
			foreach (KeyValuePair<uint, LHLOIAGEOLL.PIENEKOAFEK.FNBNLPCFHLB> item2 in DOFBJOACPKN.INIMKBCKKIK)
			{
				CHOOIEHADFA(item2.Value.BJHIGAPDGBP, HMLEEJOPGAB);
				if (!JAMLOABDOIK.ContainsKey(item2.Value.BJHIGAPDGBP))
				{
					JAMLOABDOIK.Add(item2.Value.BJHIGAPDGBP, item2.Value.FNLEFMLEHNK);
				}
				CNOIPMMJOPB.Add(item2.Value.BJHIGAPDGBP);
				AGNCGNKCHCC.Add(item2.Value.BJHIGAPDGBP, 0.0);
				LODOJOPGEMN.Add(item2.Value.BJHIGAPDGBP, BOIIHNGHLIB(item2.Value.BJHIGAPDGBP));
			}
			PNCEGCNFENE = DOFBJOACPKN.DDJINOLCCNE;
			ACCHPHKNGDD = DOFBJOACPKN.JHKIEBMGDAE;
		}
		else
		{
			foreach (KeyValuePair<uint, AOLFEMLJIDE> item3 in HJDANBIOBJE)
			{
				HMLEEJOPGAB.Add(item3.Key, item3.Value.HMGMAPBKMEP());
			}
		}
		KJCJBLEAPAP();
		EHKNCDMGAFB();
		CCIMOOBDLHH();
		CLHLHEJGPFJ();
	}

	public void HIEEPMPIBJD()
	{
		NKFFOEECCMJ?.Clear();
		KJHEPIONLLM?.Clear();
		EKMIPDHPPNF?.Clear();
		MOBEMNLBKCI?.Clear();
		KMMENDBEDGJ.Clear();
		DOFBJOACPKN = null;
		LMJOPJGEFII = null;
		DBJDAGCJPHI = 0u;
		MGNLICJOJHM = 0u;
		PGJJBAMMDHK = 0u;
		EDNJOMNCJMM = null;
		FFOLHHEHLBC = HOIDEJNGKPL.Normal;
		EMEDBHICOAE = HOIDEJNGKPL.Normal;
		OOPCDMFNNIE = 0u;
		ABBPAMNLFBO = 0uL;
		ACCHPHKNGDD = 0u;
		EEJKACFGJNK(0u);
		BFGKEJIHOAG();
		DAHCOEKPIMK();
		FPAOIOPNDBA();
		INCLDHLDOCJ(HKHMJEHONJA: false);
		CBIDEMCCBDK();
	}

	public void OKBMNFIOHFJ()
	{
		FPAOIOPNDBA();
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			JCCGFMNOELB.set_Item(item, item.BBHEKFMDPOI);
		}
	}

	private void FAAENDPGACH(ICollection<LHLOIAGEOLL.PIENEKOAFEK.FNBNLPCFHLB> GAKIFKPNFIO)
	{
		if (GAKIFKPNFIO != null)
		{
			Singleton<CCIBFPNNJGO>.Instance.JMKBIEBMPPI.Clear();
			GAKIFKPNFIO.ForEach((LHLOIAGEOLL.PIENEKOAFEK.FNBNLPCFHLB g) =>
			{
				Singleton<CCIBFPNNJGO>.Instance.IJOABDLKKCG(g.BJHIGAPDGBP, LFOGKGMDJOH: true);
				Singleton<CCIBFPNNJGO>.Instance.JMKBIEBMPPI.get_Item(g.BJHIGAPDGBP).set_Item(IDAHHPMGNIM.Damage, (float)g.JMAJMPCCIBF);
				Singleton<CCIBFPNNJGO>.Instance.JMKBIEBMPPI.get_Item(g.BJHIGAPDGBP).set_Item(IDAHHPMGNIM.TakeDamage, (float)g.BOKAMOJCKGP);
				Singleton<CCIBFPNNJGO>.Instance.JMKBIEBMPPI.get_Item(g.BJHIGAPDGBP).set_Item(IDAHHPMGNIM.Heal, (float)g.OOACFAMDEKA);
			});
			Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF.Clear();
		}
	}

	public int IHNOEDAGDOP()
	{
		if (GILPIPGFGPG)
		{
			return 0;
		}
		DBDMDKKLOGK dataById = LKPKEOCIFAI.HEPDEFBKPBN.GetDataById(AAHAMKPCBFJ.MIMIPLKFPGN);
		FIIHKPPPKLA fIIHKPPPKLA = IIOACKCLELM();
		if (dataById == null || fIIHKPPPKLA == null)
		{
			return 0;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			DECNAKOAMAE dataById2 = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(item);
			if (dataById2.PAPJDGEPNMB == 1 || dataById2.PAPJDGEPNMB == 2)
			{
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - fIIHKPPPKLA.PJGLDKEOBNI;
				uint num2 = dataById2.AONOBFFFPFK * 60;
				if (num >= 0 && num >= num2 && KJHEPIONLLM != null && !KJHEPIONLLM.ContainsKey(dataById2.IHCHOJFOAAJ))
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public bool KIPMKILPKIB(uint GLMHFKJLMDP)
	{
		if (HJDANBIOBJE.TryGetValue(GLMHFKJLMDP, out var value))
		{
			foreach (JACLJJCBFKK item in value.EIFBEBIFELO)
			{
				if (item.OOCIJJKLLCI && JMJBDJFBAJI(item.CMIJCFHPPEM))
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<uint> ABEHPMLHEGP(bool LBOHAHPMCJI = true)
	{
		if (LBOHAHPMCJI)
		{
			CNOIPMMJOPB.Sort();
		}
		return CNOIPMMJOPB;
	}

	public uint DCPGOIIBFMK(uint CMIJCFHPPEM)
	{
		uint result = 0u;
		CFGJIDLCGHL dataById = LKPKEOCIFAI.AIHIDDNCANL.GetDataById(CMIJCFHPPEM);
		if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				JCGNBJIGBCG dataById2 = LKPKEOCIFAI.GLHEOFGCKNN.GetDataById(item);
				if (dataById2 != null)
				{
					result = dataById2.JIIEFKICIIB;
					break;
				}
			}
		}
		return result;
	}

	public void MJANOOCMCII(FPBCEDOHOLD FKPCIPALPIM)
	{
		CFLEIELFFOE CS_0024_003C_003E8__locals43 = new CFLEIELFFOE();
		CS_0024_003C_003E8__locals43._003C_003E4__this = this;
		CS_0024_003C_003E8__locals43.card = FKPCIPALPIM;
		RepeatedField<uint> repeatedField = CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF.MCEOMMDFAOD;
		CS_0024_003C_003E8__locals43.obtainList = new List<(uint, uint)>();
		CS_0024_003C_003E8__locals43.lostList = new List<FPBCEDOHOLD>();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (uint item in repeatedField)
		{
			if (item != 10 && item != 11 && !CS_0024_003C_003E8__locals43.card.AJIIKBKJPND())
			{
				continue;
			}
			LoggerHelper.Info($"[ChessCard] trigger触发 card id:{CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF.IHCHOJFOAAJ} resultType[{(DEOMOELBICL)item}]");
			switch (item)
			{
			case 1u:
				if (!flag3)
				{
					CS_0024_003C_003E8__locals43.card.PFECLLKDPBG();
				}
				flag3 = true;
				IANDPCEFPJK(CS_0024_003C_003E8__locals43.card);
				break;
			case 2u:
				if (!flag3)
				{
					CS_0024_003C_003E8__locals43.card.PFECLLKDPBG();
				}
				flag3 = true;
				CIKEBODAFPJ(CS_0024_003C_003E8__locals43.card);
				break;
			case 14u:
			{
				Dictionary<uint, bool> dictionary2 = CCIMOOBDLHH();
				if (CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF.BMFGKPOKFFP != 0)
				{
					uint num7 = (uint)CS_0024_003C_003E8__locals43.card.DNKINNAGKKE;
					if (AGNCGNKCHCC.ContainsKey(num7) && (dictionary2.TryGetValue(num7, out var value3) & value3))
					{
						double num8 = BFDDLMKHOGP(num7, AAMMLLMOIEG: true);
						Singleton<CCIBFPNNJGO>.Instance.FKINIBCFMMI.Enqueue((num7, CGEMHMDNGBH.BGIOJLCMCEN((float)(num8 * 100.0))));
					}
					break;
				}
				List<uint> list2 = AGNCGNKCHCC.Keys.ToList();
				for (int num9 = 0; num9 < list2.Count; num9++)
				{
					uint num10 = list2.get_Item(num9);
					if (dictionary2.TryGetValue(num10, out var value4) & value4)
					{
						double num11 = BFDDLMKHOGP(num10, AAMMLLMOIEG: true);
						Singleton<CCIBFPNNJGO>.Instance.FKINIBCFMMI.Enqueue((num10, CGEMHMDNGBH.BGIOJLCMCEN((float)(num11 * 100.0))));
					}
				}
				break;
			}
			case 8u:
			{
				bool flag4 = CS_0024_003C_003E8__locals43.card.AJIIKBKJPND();
				if (!flag3)
				{
					CS_0024_003C_003E8__locals43.card.PFECLLKDPBG();
				}
				flag3 = true;
				if ((CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF.LKGEBFIENKA.StartsWith("#") && CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF.IICGPCLBPMP != 1) & flag4)
				{
					double iMBDBDFDNLH = DLPLGNHPJKE.OBMBLPHCNOB(null, null, CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF.LKGEBFIENKA);
					CS_0024_003C_003E8__locals43.card.HEFNMPNECFI(CS_0024_003C_003E8__locals43.card.DNKINNAGKKE + (uint)CGEMHMDNGBH.BGIOJLCMCEN(fix64.MEKONCAOKFG(iMBDBDFDNLH)));
				}
				Dictionary<uint, bool> dictionary = CCIMOOBDLHH();
				if (CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF.BMFGKPOKFFP != 0)
				{
					uint num = (uint)CS_0024_003C_003E8__locals43.card.DNKINNAGKKE;
					if (AGNCGNKCHCC.ContainsKey(num) && (dictionary.TryGetValue(num, out var value) & value))
					{
						double num2 = BFDDLMKHOGP(num, AAMMLLMOIEG: true);
						Singleton<CCIBFPNNJGO>.Instance.FKINIBCFMMI.Enqueue((num, CGEMHMDNGBH.BGIOJLCMCEN((float)(num2 * 100.0))));
					}
					break;
				}
				List<uint> list = AGNCGNKCHCC.Keys.ToList();
				for (int i = 0; i < list.Count; i++)
				{
					uint num3 = list.get_Item(i);
					if (dictionary.TryGetValue(num3, out var value2) & value2)
					{
						double num4 = BFDDLMKHOGP(num3, AAMMLLMOIEG: true);
						Singleton<CCIBFPNNJGO>.Instance.FKINIBCFMMI.Enqueue((num3, CGEMHMDNGBH.BGIOJLCMCEN((float)(num4 * 100.0))));
					}
				}
				break;
			}
			case 4u:
				if (!flag3)
				{
					CS_0024_003C_003E8__locals43.card.PFECLLKDPBG();
				}
				flag3 = true;
				CS_0024_003C_003E8__locals43.card.HEFNMPNECFI((uint)MIHJGPAJDHC(CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF, 4u));
				CLHLHEJGPFJ();
				break;
			case 5u:
			{
				if (!flag3)
				{
					CS_0024_003C_003E8__locals43.card.PFECLLKDPBG();
				}
				flag3 = true;
				flag2 = true;
				uint iNBEPFFJIJG2 = (uint)MIHJGPAJDHC(CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF, 5u);
				CS_0024_003C_003E8__locals43.lostList.AddRange(LBIOMHBAEBN(iNBEPFFJIJG2));
				foreach (FPBCEDOHOLD item2 in CS_0024_003C_003E8__locals43.lostList)
				{
					OFBPEOPBPKP(item2.BJHIGAPDGBP, (int)iNBEPFFJIJG2);
					Singleton<CCIBFPNNJGO>.Instance.HGLKJOOCJGI.Enqueue((item2.BJHIGAPDGBP, false));
					EBGPLBDNNAI(ENBJFPILGOD.OnAnyItemChanged, item2.BJHIGAPDGBP);
				}
				break;
			}
			case 6u:
			{
				if (!flag3)
				{
					CS_0024_003C_003E8__locals43.card.PFECLLKDPBG();
				}
				flag3 = true;
				flag = true;
				uint iNBEPFFJIJG = (uint)MIHJGPAJDHC(CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF, 6u);
				AEJKPCOKKAJ(iNBEPFFJIJG, CS_0024_003C_003E8__locals43.obtainList, () =>
				{
					CS_0024_003C_003E8__locals43._003C_003E4__this.LMJOPJGEFII = new GKEFILFPFEF
					{
						MCIINMAPGGK = CS_0024_003C_003E8__locals43.card.BJHIGAPDGBP,
						BJPEBNLKAGJ = CS_0024_003C_003E8__locals43.card.DNKINNAGKKE,
						DBGPPAOMALA = CS_0024_003C_003E8__locals43.obtainList,
						MLAHCOAMDNI = CS_0024_003C_003E8__locals43.lostList
					};
				});
				foreach (var (num5, num6) in CS_0024_003C_003E8__locals43.obtainList)
				{
					AJGKIHBPIHC(num5, 1u, num6);
					Singleton<CCIBFPNNJGO>.Instance.HGLKJOOCJGI.Enqueue((num5, true));
					EBGPLBDNNAI(ENBJFPILGOD.OnAcquired, num5);
					EBGPLBDNNAI(ENBJFPILGOD.OnAnyItemChanged, num5);
				}
				break;
			}
			case 9u:
				if (!flag3)
				{
					CS_0024_003C_003E8__locals43.card.PFECLLKDPBG();
				}
				flag3 = true;
				BDNDPFAINOI((int)MIHJGPAJDHC(CS_0024_003C_003E8__locals43.card.JKBFIAPPDKF, 9u), LDFHBJLFLDF: true);
				break;
			case 10u:
			case 11u:
				CS_0024_003C_003E8__locals43.card.HLCPDEAFGKA();
				CS_0024_003C_003E8__locals43.card.CAAENNAIEPL();
				break;
			default:
				LoggerHelper.Info($"[Chess] 未实现的 card result type: {(DEOMOELBICL)item}");
				break;
			case 3u:
			case 7u:
				break;
			}
		}
		if (flag2 && !flag)
		{
			CS_0024_003C_003E8__locals43.GAKCMMPBGJL();
		}
	}

	public int FEDPANHGHNG(uint GLMHFKJLMDP)
	{
		if (Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE != PCEKHDLEJFP.Finish)
		{
			return CGEMHMDNGBH.BGIOJLCMCEN(Singleton<CCIBFPNNJGO>.Instance.PKBHFINDGGO(GLMHFKJLMDP)?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Attack) ?? 0f);
		}
		uint num = 0u;
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			FFOPFPEHAJF dataById2 = LKPKEOCIFAI.PPCNPJGCJBG.GetDataById(dataById.CHBEHMCJIID);
			if (dataById2 != null && dataById2.BJHIGAPDGBP.Count > 0)
			{
				foreach (uint item in dataById2.BJHIGAPDGBP)
				{
					HGMNBDLHGPF dataById3 = LKPKEOCIFAI.CKECPLAMPCM.GetDataById(item);
					if (dataById3.JJDBINEHHEK == 1)
					{
						num = dataById3.AMJJCFHKBCD;
						break;
					}
				}
			}
		}
		return CGEMHMDNGBH.BGIOJLCMCEN(num);
	}

	public void BABOAINBOOD(RepeatedField<KAFNHLIEPJL> EJLFLJEDEOF, GKEFILFPFEF BLBAOLKJKLI)
	{
		BJDJAHBFACG bJDJAHBFACG = default;
		bJDJAHBFACG._003C_003E4__this = this;
		bJDJAHBFACG.opList = EJLFLJEDEOF;
		uint mCIINMAPGGK = BLBAOLKJKLI.MCIINMAPGGK;
		uint iMBDBDFDNLH = (uint)BLBAOLKJKLI.BJPEBNLKAGJ;
		List<(uint, uint)> dBGPPAOMALA = BLBAOLKJKLI.DBGPPAOMALA;
		List<FPBCEDOHOLD> mLAHCOAMDNI = BLBAOLKJKLI.MLAHCOAMDNI;
		MGLEMMHJIIG(mCIINMAPGGK, iMBDBDFDNLH, KAFNHLIEPJL.DMNKIOEJCKI.CGOBEMIHBLE.Use, ref bJDJAHBFACG);
		if (dBGPPAOMALA != null)
		{
			foreach (var (iHCHOJFOAAJ, iMBDBDFDNLH2) in dBGPPAOMALA)
			{
				MGLEMMHJIIG(iHCHOJFOAAJ, iMBDBDFDNLH2, KAFNHLIEPJL.DMNKIOEJCKI.CGOBEMIHBLE.Add, ref bJDJAHBFACG);
			}
		}
		if (mLAHCOAMDNI == null)
		{
			return;
		}
		foreach (FPBCEDOHOLD item in mLAHCOAMDNI)
		{
			MGLEMMHJIIG(item.BJHIGAPDGBP, (uint)item.DNKINNAGKKE, KAFNHLIEPJL.DMNKIOEJCKI.CGOBEMIHBLE.Remove, ref bJDJAHBFACG);
		}
	}

	private void EDMDDPAIHPI(ELGJGAFLCOJ IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.FHIJJKLFAHG == FHIJJKLFAHG)
		{
			KFBEHHGIFFM(IHIJNGMLPPK.IPPIIGEJLDF, IHIJNGMLPPK.BOEJKPDMCBH, IHIJNGMLPPK.FAPKFNKKECK);
		}
	}

	public void JHGJPAEEJIH(uint GJJKJBNCPDK, uint CMIJCFHPPEM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (LFJKHJBFGEO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660109));
			return;
		}
		KKBNNBPLPJA kKBNNBPLPJA = new KKBNNBPLPJA();
		kKBNNBPLPJA.FHIJJKLFAHG = FHIJJKLFAHG;
		kKBNNBPLPJA.IPPIIGEJLDF = GJJKJBNCPDK;
		kKBNNBPLPJA.LALDGKHDFHG = CMIJCFHPPEM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kKBNNBPLPJA, JJKNCOLEFOO);
	}

	public FIIHKPPPKLA IIOACKCLELM()
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(FHIJJKLFAHG);
		if (dataById == null)
		{
			return null;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null)
		{
			return null;
		}
		return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.HOADMGEFGNP[24002u]);
	}

	public void BFGKEJIHOAG()
	{
		OLCKOCCPPLJ.Clear();
	}

	[CompilerGenerated]
	private void MGLEMMHJIIG(uint IHCHOJFOAAJ, uint IMBDBDFDNLH, KAFNHLIEPJL.DMNKIOEJCKI.CGOBEMIHBLE GBIDLLLDJGL, ref BJDJAHBFACG P_3)
	{
		if (GBIDLLLDJGL == KAFNHLIEPJL.DMNKIOEJCKI.CGOBEMIHBLE.Remove || JAKAINHIGOB(IHCHOJFOAAJ) != 0)
		{
			KAFNHLIEPJL item = new KAFNHLIEPJL
			{
				KPKKJEPOBKD = IHCHOJFOAAJ,
				MAGNCOPIAEO = IMBDBDFDNLH,
				EJGMPDHKDLH = GBIDLLLDJGL
			};
			P_3.opList.Add(item);
		}
	}

	public void EBGPLBDNNAI(ENBJFPILGOD PEDPBELODOD, params uint[] FJOHFBDLKDH)
	{
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			if (OJHPBNFNJDB(item, PEDPBELODOD, FJOHFBDLKDH))
			{
				MJANOOCMCII(item);
			}
			foreach (FPBCEDOHOLD item2 in item.FEBMOFCHEKK)
			{
				if (OJHPBNFNJDB(item2, PEDPBELODOD, FJOHFBDLKDH))
				{
					MJANOOCMCII(item2);
				}
			}
		}
	}

	public List<DECNAKOAMAE> IAOEKHEKOCL(HOIDEJNGKPL CNIAKPFKFJF)
	{
		List<DECNAKOAMAE> list = new List<DECNAKOAMAE>();
		foreach (uint item in LKPKEOCIFAI.HEPDEFBKPBN.GetDataById(AAHAMKPCBFJ.MIMIPLKFPGN).BJHIGAPDGBP)
		{
			DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(item);
			if (dataById.PAPJDGEPNMB == 1 && dataById.CNIAKPFKFJF == (uint)CNIAKPFKFJF)
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	public List<CAHNNGEOBAG> OPCLGGHAPNE(uint JBNLGMDCFFI, int MLFHPNPAIHO)
	{
		List<CAHNNGEOBAG> list = new List<CAHNNGEOBAG>();
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		foreach (uint item in LKPKEOCIFAI.PPBHJLPDKIO.GetDataById(dataById.CENIHJNJHLI[MLFHPNPAIHO]).BJHIGAPDGBP)
		{
			CAHNNGEOBAG dataById2 = LKPKEOCIFAI.ENKCNDCCBJF.GetDataById(item);
			if (dataById2 != null)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	private void OGOLMJHLDCN(MapField<uint, uint> NKCFOECKBKF)
	{
		if (NKCFOECKBKF == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in NKCFOECKBKF)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (!KMMENDBEDGJ.TryGetValue(key, out var value2))
			{
				KMMENDBEDGJ.set_Item(key, new List<FPBCEDOHOLD>((int)value));
			}
			value2 = KMMENDBEDGJ.get_Item(key);
			int count = value2.Count;
			if (value < count)
			{
				value2.RemoveRange(0, (int)value - count);
			}
			else if (value > count)
			{
				for (int i = 0; i < value - count; i++)
				{
					value2.Add(new FPBCEDOHOLD(key, 0uL));
				}
			}
		}
	}

	public void IANDPCEFPJK(FPBCEDOHOLD FKPCIPALPIM)
	{
		if (FKPCIPALPIM == null || !FKPCIPALPIM.JKBFIAPPDKF.MCEOMMDFAOD.Contains(1u))
		{
			return;
		}
		string[] array = PGMCNPOACJD(FKPCIPALPIM.JKBFIAPPDKF, 1u).Split(',');
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		foreach (uint item2 in list)
		{
			if (item2 == 0)
			{
				continue;
			}
			AIDOIOPOLOD dataById = LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(item2);
			if (dataById == null)
			{
				continue;
			}
			uint num = HHJAILBLIKD(item2);
			if (!HMLEEJOPGAB.TryGetValue(num, out var value))
			{
				continue;
			}
			switch (LIILGLBKNKO(dataById.NLNIODAMACF))
			{
			case PBLLDDPJBOL.FunctionA:
			case PBLLDDPJBOL.FunctionB:
			case PBLLDDPJBOL.ExclusiveFunction:
			case PBLLDDPJBOL.AttributeFunction:
				if (value.NPADOJPIPLM.Count == 0)
				{
					LoggerHelper.Info($"[Chess] hero[{num}] 函数组为空，可能未解锁前置函数或技能, skill function Id: [{item2}]");
					break;
				}
				foreach (NBGFAFICHPM item3 in value.NPADOJPIPLM)
				{
					if (item3.HOPNIEACGGL == dataById.NLNIODAMACF)
					{
						item3.CLAODKOENFB = Math.Max(item3.CLAODKOENFB, dataById.JJDBINEHHEK);
						break;
					}
				}
				break;
			case PBLLDDPJBOL.Base:
				foreach (JACLJJCBFKK item4 in value.EIFBEBIFELO)
				{
					if (item4.CMIJCFHPPEM != dataById.PAICNDDONKG)
					{
						continue;
					}
					if (item4.OOCIJJKLLCI)
					{
						break;
					}
					item4.OOCIJJKLLCI = true;
					item4.DFAPJMAHEKF = 1u;
					AENJCKGJCKF aENJCKGJCKF = IHIFLPDMCCL(dataById.PAICNDDONKG);
					if (aENJCKGJCKF == AENJCKGJCKF.SkillA || aENJCKGJCKF == AENJCKGJCKF.SkillB)
					{
						value.OBPANELPFPI = dataById.PAICNDDONKG;
						value.NPADOJPIPLM.Clear();
						LJBNAAILHEL dataById2 = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(dataById.PAICNDDONKG);
						for (int j = 0; j < dataById2.DHCGOHLGEHM.Length; j++)
						{
							NBGFAFICHPM item = new NBGFAFICHPM(dataById2.DHCGOHLGEHM[j], 0u, (PBLLDDPJBOL)j);
							value.NPADOJPIPLM.Add(item);
						}
					}
					break;
				}
				break;
			}
		}
	}

	public PICOKICCCCL CHMEJPDIIOK(uint MCIINMAPGGK)
	{
		if (MOBEMNLBKCI.Contains(MCIINMAPGGK))
		{
			return PICOKICCCCL.Unlock;
		}
		return PICOKICCCCL.Lock;
	}

	public OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM LGMJEGPDDHJ(HOIDEJNGKPL CNIAKPFKFJF)
	{
		DECNAKOAMAE dECNAKOAMAE = NLAPIKPGJBI(CNIAKPFKFJF);
		return JJFFBKHJBHF(dECNAKOAMAE.IHCHOJFOAAJ);
	}

	public string DKHFKJDMNIM(uint GLMHFKJLMDP, bool AAMMLLMOIEG = false, bool AHMKBACGOLA = false)
	{
		double num = BFDDLMKHOGP(GLMHFKJLMDP, AAMMLLMOIEG, AHMKBACGOLA);
		return $"{CGEMHMDNGBH.BGIOJLCMCEN((float)(num * 100.0))}%";
	}

	public void LOFDIPAOOEI(uint PAPNJOHELJJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LIJAILFJDAF lIJAILFJDAF = new LIJAILFJDAF();
		lIJAILFJDAF.FHIJJKLFAHG = FHIJJKLFAHG;
		lIJAILFJDAF.GICFPAGICGE = PAPNJOHELJJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lIJAILFJDAF, JJKNCOLEFOO);
	}

	private void ENPLNEACDNK(KLKIEHEGEMD IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.FHIJJKLFAHG == FHIJJKLFAHG)
		{
			NKFFOEECCMJ = new Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.DMKCLBMNADB>(IHIJNGMLPPK.MDOEPDEILIN.INIMKBCKKIK);
			KJHEPIONLLM = new Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM>(IHIJNGMLPPK.MDOEPDEILIN.NAFMLNDGLNP);
			EKMIPDHPPNF = new Dictionary<uint, uint>(IHIJNGMLPPK.MDOEPDEILIN.HACBDIIADKA);
			MOBEMNLBKCI = new List<uint>(IHIJNGMLPPK.MDOEPDEILIN.LMLFIDJNDKM);
			NIFEMOCFCIE = new Dictionary<uint, uint>(IHIJNGMLPPK.CDLGLPAMBLK);
			BMBDEFIINNP = new List<uint>(IHIJNGMLPPK.BJJKNIFBDJK);
			DOFBJOACPKN = null;
		}
	}

	public int CIILLMEGPHK()
	{
		if (EDNJOMNCJMM == null)
		{
			EDNJOMNCJMM = new List<MMNCHLHLLID>();
			FPNOGMKNFMJ dataById = LKPKEOCIFAI.GAPLGDCDMJE.GetDataById(AAHAMKPCBFJ.OLJNLKIMMFB);
			if (dataById != null)
			{
				foreach (uint item in dataById.BJHIGAPDGBP)
				{
					MMNCHLHLLID dataById2 = LKPKEOCIFAI.JKOHJOMHNDH.GetDataById(item);
					EDNJOMNCJMM.Add(dataById2);
				}
			}
		}
		int num = 0;
		foreach (MMNCHLHLLID item2 in EDNJOMNCJMM)
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item2.IHCHOJFOAAJ);
			bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item2.IHCHOJFOAAJ);
			if (flag && !flag2)
			{
				num++;
			}
		}
		return num;
	}

	public uint DFANAHMLAPI(uint MCIINMAPGGK)
	{
		MMHMPMJMHHN dataById = LKPKEOCIFAI.PBKIOJKNIAI.GetDataById(MCIINMAPGGK);
		uint lFMIGOLKPOJ = (uint)DLPLGNHPJKE.OBMBLPHCNOB(null, null, dataById.HJIEKEMOAPE);
		return NNDLLDHGHIB(MCIINMAPGGK, lFMIGOLKPOJ);
	}

	private void CNKALHENNBE(MJCJLKPFGOH IHIJNGMLPPK)
	{
		NCHCJNNDHFL(IHIJNGMLPPK.IPPIIGEJLDF, IHIJNGMLPPK.LALDGKHDFHG);
	}

	[CompilerGenerated]
	private void KLCJBBBFBFN(object BPHHALPPCME)
	{
		HLIFMPEAOFM();
		INCLDHLDOCJ(HKHMJEHONJA: false);
	}

	public PBLLDDPJBOL LIILGLBKNKO(uint AGIGPCCAELN)
	{
		return (AGIGPCCAELN % 10) switch
		{
			0u => PBLLDDPJBOL.Base, 
			1u => PBLLDDPJBOL.FunctionA, 
			2u => PBLLDDPJBOL.FunctionB, 
			3u => PBLLDDPJBOL.ExclusiveFunction, 
			4u => PBLLDDPJBOL.AttributeFunction, 
			_ => PBLLDDPJBOL.Unknown, 
		};
	}

	public uint HHJAILBLIKD(uint LKICGLNOKJN)
	{
		if (LKICGLNOKJN == 0)
		{
			return 0u;
		}
		uint num = LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(LKICGLNOKJN).PAICNDDONKG;
		List<uint> list = ABEHPMLHEGP();
		LKPKEOCIFAI.JCFHAKKHNKL.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.JCFHAKKHNKL.Count; i++)
		{
			PICCAADLCED dataByIndex = LKPKEOCIFAI.JCFHAKKHNKL.GetDataByIndex(i);
			if (list.Contains(dataByIndex.IHCHOJFOAAJ) && (dataByIndex.EABIIIPHOIB == num || dataByIndex.EDOPELMMMDO == num || dataByIndex.NLEDEMNNOGJ == num))
			{
				return dataByIndex.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public void EEJKACFGJNK(uint IMAICEODEPA)
	{
		CPNDFIDKOMJ = IMAICEODEPA;
		Singleton<MessageSystemEx>.Instance.SendMessage(5000u, LKPKEOCIFAI.NOLHIAKOPNH.LBCBCFACACE);
	}

	public List<FPBCEDOHOLD> CMCALDLFGIF(bool IFJEAGDBLID = false)
	{
		List<FPBCEDOHOLD> list = new List<FPBCEDOHOLD>();
		foreach (List<FPBCEDOHOLD> value in KMMENDBEDGJ.Values)
		{
			list.AddRange(value);
		}
		if (IFJEAGDBLID)
		{
			foreach (uint item in ABEHPMLHEGP().ToList())
			{
				list.AddRange(CNPFCNCKBAP(item));
			}
		}
		return ((IEnumerable<FPBCEDOHOLD>)list).OrderBy((Func<FPBCEDOHOLD, uint>)((FPBCEDOHOLD card) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE6*/;
		})).ToList();
	}

	private void IOKKJBNNFNC(HJPKAMJCGAA IHIJNGMLPPK)
	{
		ACCHPHKNGDD = IHIJNGMLPPK.JHKIEBMGDAE;
		EEJKACFGJNK(IHIJNGMLPPK.CPNDFIDKOMJ);
		PFAOFGMAOKH(IHIJNGMLPPK.CDAMBBCNFED);
	}

	public void HFPLAOCPGHF(RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> JPFCMHEDDEJ)
	{
		FGEHFLNIFOK fGEHFLNIFOK = default;
		fGEHFLNIFOK.list = JPFCMHEDDEJ;
		foreach (FPBCEDOHOLD item in CMCALDLFGIF())
		{
			IMEBCALJFAM(item, ref fGEHFLNIFOK);
			foreach (FPBCEDOHOLD item2 in item.FEBMOFCHEKK)
			{
				IMEBCALJFAM(item2, ref fGEHFLNIFOK);
			}
		}
	}

	private void EJONBLPLDCJ(CGFGFMJBJGJ IHIJNGMLPPK)
	{
	}

	public uint MKKOCKCIPOO(uint GJJKJBNCPDK, uint HOPNIEACGGL)
	{
		uint num = 0u;
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			foreach (NBGFAFICHPM item in value.NPADOJPIPLM)
			{
				if (item.HOPNIEACGGL == HOPNIEACGGL)
				{
					num = item.CLAODKOENFB;
				}
			}
			if (OLCKOCCPPLJ.TryGetValue(HOPNIEACGGL, out var value2))
			{
				num += value2;
			}
		}
		return num;
	}

	public List<FPBCEDOHOLD> LAGHDHOOIGK(uint GLMHFKJLMDP, bool IFJEAGDBLID = false)
	{
		List<FPBCEDOHOLD> list = new List<FPBCEDOHOLD>();
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID))
		{
			if (item.JKBFIAPPDKF.BMFGKPOKFFP != 0 && (item.JKBFIAPPDKF.DDJPDIMEGLI != 0 || item.AJIIKBKJPND() || JMEDMFMLOBP(item)) && (uint)item.DNKINNAGKKE == GLMHFKJLMDP)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<CAHNNGEOBAG> ICCPKJPIHKK(uint JBNLGMDCFFI)
	{
		List<CAHNNGEOBAG> list = new List<CAHNNGEOBAG>();
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		for (int i = 0; i < dataById.CENIHJNJHLI.Count; i++)
		{
			List<CAHNNGEOBAG> collection = OPCLGGHAPNE(JBNLGMDCFFI, i);
			list.AddRange(collection);
		}
		return list;
	}

	public List<CAHNNGEOBAG> DJFIFHJPIDE(uint JBNLGMDCFFI)
	{
		int mLFHPNPAIHO = 0;
		if (DOFBJOACPKN != null && DOFBJOACPKN.GICFPAGICGE == JBNLGMDCFFI && DOFBJOACPKN.GEHOGGPABCP != null)
		{
			int num = 0;
			DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
			for (int i = 0; i < dataById.CENIHJNJHLI.Count; i++)
			{
				List<CAHNNGEOBAG> list = OPCLGGHAPNE(JBNLGMDCFFI, i);
				num += list.Count;
				if (num > DOFBJOACPKN.GEHOGGPABCP.Count)
				{
					mLFHPNPAIHO = i;
					break;
				}
				if (num == DOFBJOACPKN.GEHOGGPABCP.Count)
				{
					mLFHPNPAIHO = i + 1;
					break;
				}
			}
		}
		return OPCLGGHAPNE(JBNLGMDCFFI, mLFHPNPAIHO);
	}

	public int GGBLFGOOOJE()
	{
		if (DOFBJOACPKN != null && DOFBJOACPKN.GEHOGGPABCP != null)
		{
			DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(DOFBJOACPKN.GICFPAGICGE);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < dataById.CENIHJNJHLI.Count; i++)
			{
				List<CAHNNGEOBAG> list = OPCLGGHAPNE(DOFBJOACPKN.GICFPAGICGE, i);
				num2 += list.Count;
				if (num2 > DOFBJOACPKN.GEHOGGPABCP.Count)
				{
					num = i;
					break;
				}
				if (num2 == DOFBJOACPKN.GEHOGGPABCP.Count)
				{
					num = i + 1;
					break;
				}
			}
			if (num >= dataById.CENIHJNJHLI.Count)
			{
				num = dataById.CENIHJNJHLI.Count - 1;
			}
			return num;
		}
		return 0;
	}

	public bool IBJLGPDJCPN()
	{
		if (CIILLMEGPHK() <= 0)
		{
			return IHNOEDAGDOP() > 0;
		}
		return true;
	}

	public double KLHCLMLMAKD(uint GLMHFKJLMDP)
	{
		if (AGNCGNKCHCC.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return math.max(0.0, value - 1.0);
		}
		return 0.0;
	}

	public void OPJPBAAOJMK(uint PAPNJOHELJJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GELJHLDKLIM gELJHLDKLIM = new GELJHLDKLIM();
		gELJHLDKLIM.FHIJJKLFAHG = FHIJJKLFAHG;
		gELJHLDKLIM.GICFPAGICGE = PAPNJOHELJJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gELJHLDKLIM, JJKNCOLEFOO);
	}

	private void GEGNNFOABJD(CNDALFCBGBI CBJNHMPKKCN)
	{
		FHIJJKLFAHG = CBJNHMPKKCN.FHIJJKLFAHG;
		NKFFOEECCMJ = new Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.DMKCLBMNADB>(CBJNHMPKKCN.MDOEPDEILIN.INIMKBCKKIK);
		KJHEPIONLLM = new Dictionary<uint, OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM>(CBJNHMPKKCN.MDOEPDEILIN.NAFMLNDGLNP);
		EKMIPDHPPNF = new Dictionary<uint, uint>(CBJNHMPKKCN.MDOEPDEILIN.HACBDIIADKA);
		MOBEMNLBKCI = new List<uint>(CBJNHMPKKCN.MDOEPDEILIN.LMLFIDJNDKM);
		DOFBJOACPKN = CBJNHMPKKCN.MDOEPDEILIN.LJDLEPMJMDL;
		IPPKEKIMFHE = CBJNHMPKKCN.MDOEPDEILIN.PNHBNHHPGEF;
		NMDMDCJBLIN();
		EDHPCGILGOI();
		FAAENDPGACH(CBJNHMPKKCN.MDOEPDEILIN.LJDLEPMJMDL?.INIMKBCKKIK?.Values);
	}

	public void GFDDJPMDHOO(MapField<uint, uint> NKCFOECKBKF, RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> LCBDFABBGDK = null)
	{
		if (NKCFOECKBKF == null)
		{
			return;
		}
		foreach (List<FPBCEDOHOLD> value10 in KMMENDBEDGJ.Values)
		{
			value10.Clear();
		}
		KAABNIBBHLO.Clear();
		BCJAADKGBOH.Clear();
		BCAAMBMNBPK.Clear();
		if (LCBDFABBGDK != null)
		{
			foreach (LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM item in LCBDFABBGDK)
			{
				if (!KAABNIBBHLO.ContainsKey(item.BJHIGAPDGBP))
				{
					KAABNIBBHLO.set_Item(item.BJHIGAPDGBP, new List<uint>());
					BCJAADKGBOH.set_Item(item.BJHIGAPDGBP, new List<uint>());
					BCAAMBMNBPK.set_Item(item.BJHIGAPDGBP, 0);
				}
				KAABNIBBHLO.get_Item(item.BJHIGAPDGBP).Add(item.DNKINNAGKKE);
				BCJAADKGBOH.get_Item(item.BJHIGAPDGBP).Add(item.PLOJGEPEHHL);
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in NKCFOECKBKF)
		{
			uint key = item2.Key;
			uint value = item2.Value;
			if (!KMMENDBEDGJ.TryGetValue(key, out var value2))
			{
				KMMENDBEDGJ.set_Item(key, new List<FPBCEDOHOLD>((int)value));
			}
			value2 = KMMENDBEDGJ.get_Item(key);
			for (int i = 0; i < value; i++)
			{
				uint num = 0u;
				uint cENDBBIOEPM = 0u;
				if (KAABNIBBHLO.TryGetValue(key, out var value3) && BCJAADKGBOH.TryGetValue(key, out var value4) && BCAAMBMNBPK.TryGetValue(key, out var value5) && value5 < value3.Count)
				{
					num = value3.get_Item(value5);
					cENDBBIOEPM = value4.get_Item(value5);
					BCAAMBMNBPK.get_Item(key)++;
				}
				value2.Add(new FPBCEDOHOLD(key, num, POGCDBJPGOA: false, 0u, cENDBBIOEPM));
			}
		}
		if (LCBDFABBGDK != null)
		{
			foreach (LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM item3 in LCBDFABBGDK)
			{
				uint num2 = AAHDFPKKMKB(item3.BJHIGAPDGBP);
				if (num2 == 0)
				{
					continue;
				}
				uint num3 = 0u;
				uint iNBEPFFJIJG = 0u;
				int num4 = -1;
				if (KAABNIBBHLO.TryGetValue(item3.BJHIGAPDGBP, out var value6) && BCJAADKGBOH.TryGetValue(item3.BJHIGAPDGBP, out var value7) && BCAAMBMNBPK.TryGetValue(item3.BJHIGAPDGBP, out var value8) && value8 < value6.Count)
				{
					num4 = value8;
					num3 = value6.get_Item(num4);
					iNBEPFFJIJG = value7.get_Item(num4);
					BCAAMBMNBPK.get_Item(item3.BJHIGAPDGBP)++;
				}
				if (num4 < 0 || !KMMENDBEDGJ.TryGetValue(num2, out var value9) || value9.Count <= num4)
				{
					continue;
				}
				foreach (FPBCEDOHOLD item4 in value9.get_Item(num4).FEBMOFCHEKK)
				{
					if (item4.BJHIGAPDGBP == item3.BJHIGAPDGBP)
					{
						item4.HEFNMPNECFI(num3);
						item4.HLCPDEAFGKA(iNBEPFFJIJG);
					}
				}
			}
		}
		FEBJEDJCAMK();
	}

	public string PGMCNPOACJD(string HFCJNFNKCHC, RepeatedField<uint> NMCHHCKKFKA, uint NIBPJNFAFLJ)
	{
		int num = NMCHHCKKFKA.IndexOf(NIBPJNFAFLJ);
		if (num == -1)
		{
			return string.Empty;
		}
		string[] array = HFCJNFNKCHC.Split('|');
		if (array.Length <= num)
		{
			return string.Empty;
		}
		return array[num];
	}

	private void KCGIHLEFEKI(NIHEJLLAMKJ IHIJNGMLPPK)
	{
		EEJKACFGJNK(IHIJNGMLPPK.CPNDFIDKOMJ);
		OGOLMJHLDCN(IHIJNGMLPPK.MCACIJBFFEH);
	}

	public uint IMKFLFAPJHK(FPBCEDOHOLD FKPCIPALPIM)
	{
		return (uint)DLPLGNHPJKE.OBMBLPHCNOB(null, null, FKPCIPALPIM.JKBFIAPPDKF.ODJFMEBCBCH);
	}

	public int OJFPCBNLGGL(CNCMMPAFKON JKJFFNKCNIF)
	{
		List<uint> list = ABEHPMLHEGP().ToList();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item in list)
		{
			if (NDHKIHFJDAJ(item, JKJFFNKCNIF))
			{
				hashSet.Add(item);
			}
		}
		if (JKJFFNKCNIF == CNCMMPAFKON.Ice && EJMKJEOEILL(DEOMOELBICL.ElementCountIceIncludeFire))
		{
			foreach (uint item2 in list)
			{
				if (NDHKIHFJDAJ(item2, CNCMMPAFKON.Fire))
				{
					hashSet.Add(item2);
				}
			}
		}
		else if (JKJFFNKCNIF == CNCMMPAFKON.Fire && EJMKJEOEILL(DEOMOELBICL.ElementCountFireIncludeIce))
		{
			foreach (uint item3 in list)
			{
				if (NDHKIHFJDAJ(item3, CNCMMPAFKON.Ice))
				{
					hashSet.Add(item3);
				}
			}
		}
		return hashSet.Count;
	}

	public void JEPEFPPBIMO(LHLOIAGEOLL CBJNHMPKKCN, GEHGNHLMKCG NKNDJACGFIF, Dictionary<uint, uint> JBKICMHJLKK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HPEICPMLGDE hPEICPMLGDE = new HPEICPMLGDE();
		CBJNHMPKKCN.FHIJJKLFAHG = FHIJJKLFAHG;
		hPEICPMLGDE.LJDLEPMJMDL = CBJNHMPKKCN;
		if (JBKICMHJLKK != null)
		{
			foreach (KeyValuePair<uint, uint> item in JBKICMHJLKK)
			{
				hPEICPMLGDE.LKBIHLPMBJG.Add(item.Key, item.Value);
			}
			hPEICPMLGDE.BBCJBCFDLPG = JBKICMHJLKK.TryGetValue(4u, out var value) && value != 0;
		}
		else
		{
			hPEICPMLGDE.BBCJBCFDLPG = false;
		}
		switch (NKNDJACGFIF)
		{
		case GEHGNHLMKCG.Success:
			hPEICPMLGDE.MAAHNFPPCKM = 1u;
			break;
		case GEHGNHLMKCG.Failed:
			hPEICPMLGDE.MAAHNFPPCKM = 3u;
			break;
		case GEHGNHLMKCG.TimeOver:
			hPEICPMLGDE.MAAHNFPPCKM = 4u;
			break;
		case GEHGNHLMKCG.Retreat:
			hPEICPMLGDE.MAAHNFPPCKM = 2u;
			break;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hPEICPMLGDE, JJKNCOLEFOO);
	}

	private void NMDMDCJBLIN()
	{
		HJDANBIOBJE.Clear();
		LKPKEOCIFAI.JCFHAKKHNKL.ForcePreLoadAll();
		foreach (PICCAADLCED item5 in LKPKEOCIFAI.JCFHAKKHNKL.GetList())
		{
			if (item5.PAPJDGEPNMB != 1)
			{
				continue;
			}
			AOLFEMLJIDE aOLFEMLJIDE = new AOLFEMLJIDE();
			aOLFEMLJIDE.GJJKJBNCPDK = item5.IHCHOJFOAAJ;
			aOLFEMLJIDE.OBPANELPFPI = 0u;
			JACLJJCBFKK item = new JACLJJCBFKK(item5.EABIIIPHOIB, 1u, AENJCKGJCKF.SkillAttack, NHJFIJAMMCJ: true);
			aOLFEMLJIDE.EIFBEBIFELO.Add(item);
			JACLJJCBFKK item2 = new JACLJJCBFKK(item5.JBEBPCALEDD, 0u, AENJCKGJCKF.SkillA, NHJFIJAMMCJ: false);
			aOLFEMLJIDE.EIFBEBIFELO.Add(item2);
			JACLJJCBFKK item3 = new JACLJJCBFKK(item5.GAINDJMAPCO, 0u, AENJCKGJCKF.SkillB, NHJFIJAMMCJ: false);
			aOLFEMLJIDE.EIFBEBIFELO.Add(item3);
			foreach (uint item6 in item5.KNBHFLHNPHF)
			{
				JACLJJCBFKK item4 = new JACLJJCBFKK(item6, 0u, AENJCKGJCKF.PassiveSkill, NHJFIJAMMCJ: false);
				aOLFEMLJIDE.EIFBEBIFELO.Add(item4);
			}
			HJDANBIOBJE.Add(aOLFEMLJIDE.GJJKJBNCPDK, aOLFEMLJIDE);
		}
	}

	public void DOBPAACKKAN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FKBPCILJKFO fKBPCILJKFO = new FKBPCILJKFO();
		fKBPCILJKFO.FHIJJKLFAHG = FHIJJKLFAHG;
		fKBPCILJKFO.GICFPAGICGE = DBJDAGCJPHI;
		fKBPCILJKFO.LHEMJAPJPEP = true;
		NIFEMOCFCIE = null;
		BMBDEFIINNP = null;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fKBPCILJKFO, JJKNCOLEFOO);
	}

	public void CIKEBODAFPJ(FPBCEDOHOLD FKPCIPALPIM)
	{
		if (FKPCIPALPIM.JKBFIAPPDKF.MCEOMMDFAOD.Contains(2u))
		{
			uint key = (uint)MIHJGPAJDHC(FKPCIPALPIM.JKBFIAPPDKF, 2u);
			if (HJGOCLCMEPB.ContainsKey(key))
			{
				HJGOCLCMEPB.get_Item(key)++;
			}
		}
	}

	public void GFOFJHMBFKK()
	{
	}

	public (ulong, ulong) CJLDANMBKAL(uint JBNLGMDCFFI)
	{
		return (ABBPAMNLFBO, ODPNAGCHPJP);
	}

	public (uint, uint) KLEMHIKBEJN(uint JBNLGMDCFFI)
	{
		return (OOPCDMFNNIE, JBKOIPPEGJK);
	}

	public void EBMNCCIPJLJ()
	{
		foreach (KeyValuePair<FPBCEDOHOLD, uint> item in JCCGFMNOELB)
		{
			item.Key.HLCPDEAFGKA(item.Value);
		}
	}

	public void DAHCOEKPIMK()
	{
		GFDNPKGNGNE.Clear();
	}

	public bool PEEAAJKIOFL(uint GLMHFKJLMDP, uint MCIINMAPGGK)
	{
		return JEDAJACLIAD(MCIINMAPGGK)?.Contains(GLMHFKJLMDP) ?? false;
	}

	private void AJGKIHBPIHC(uint IHCHOJFOAAJ, uint INBEPFFJIJG = 1u, ulong IMBDBDFDNLH = 0uL)
	{
		if (!KMMENDBEDGJ.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			KMMENDBEDGJ.set_Item(IHCHOJFOAAJ, new List<FPBCEDOHOLD>((int)INBEPFFJIJG));
		}
		value = KMMENDBEDGJ.get_Item(IHCHOJFOAAJ);
		for (int i = 0; i < INBEPFFJIJG; i++)
		{
			value.Add(new FPBCEDOHOLD(IHCHOJFOAAJ, IMBDBDFDNLH));
		}
	}

	private void PGAHGBEDCPE(PGBNLDDIOAN ONCGNJKDCCH)
	{
	}

	public DECNAKOAMAE NLAPIKPGJBI(HOIDEJNGKPL CNIAKPFKFJF)
	{
		foreach (uint item in LKPKEOCIFAI.HEPDEFBKPBN.GetDataById(AAHAMKPCBFJ.MIMIPLKFPGN).BJHIGAPDGBP)
		{
			DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(item);
			if (dataById.PAPJDGEPNMB == 2 && dataById.CNIAKPFKFJF == (uint)CNIAKPFKFJF)
			{
				return dataById;
			}
		}
		Debug.LogError("自走棋无尽关未找到相关关卡，检查配置");
		return null;
	}

	public void FEBJEDJCAMK()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("*------DumpCardsData------*");
		foreach (KeyValuePair<uint, List<FPBCEDOHOLD>> item in KMMENDBEDGJ)
		{
			foreach (FPBCEDOHOLD item2 in item.Value)
			{
				stringBuilder.AppendLine($"|--Card: Id[{item2.BJHIGAPDGBP}] Value[{item2.DNKINNAGKKE}] Count[{item2.BBHEKFMDPOI}]");
				foreach (FPBCEDOHOLD item3 in item2.FEBMOFCHEKK)
				{
					stringBuilder.AppendLine($"|--|--SubCard: Id[{item3.BJHIGAPDGBP}] Value[{item3.DNKINNAGKKE}] Count[{item3.BBHEKFMDPOI}]");
				}
			}
		}
		LoggerHelper.Info(stringBuilder);
	}

	[CompilerGenerated]
	private void EJHCPAHOFPC(uint MCIINMAPGGK, uint INBEPFFJIJG, ref MFFKOPAIKDA P_2)
	{
		if (P_2.index >= KIHJEPLENEE.Count)
		{
			FPBCEDOHOLD item = new FPBCEDOHOLD(MCIINMAPGGK, 0uL, POGCDBJPGOA: true, INBEPFFJIJG);
			KIHJEPLENEE.Add(item);
		}
		else
		{
			FPBCEDOHOLD item = KIHJEPLENEE.get_Item(P_2.index);
			item.BBDMNEJOPDM(MCIINMAPGGK, INBEPFFJIJG);
		}
		P_2.index++;
	}

	public AENJCKGJCKF IHIFLPDMCCL(uint CMIJCFHPPEM)
	{
		return (CMIJCFHPPEM % 10) switch
		{
			0u => AENJCKGJCKF.SkillAttack, 
			1u => AENJCKGJCKF.SkillA, 
			2u => AENJCKGJCKF.SkillB, 
			_ => AENJCKGJCKF.PassiveSkill, 
		};
	}

	public void BANHDIBKFLJ(uint GLMHFKJLMDP)
	{
		if (!HJDANBIOBJE.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return;
		}
		foreach (JACLJJCBFKK item in value.EIFBEBIFELO)
		{
			if (item.OOCIJJKLLCI)
			{
				JGFGHODLMOG(item.CMIJCFHPPEM);
			}
		}
	}

	public void CFDHHOLAGDG(uint GJJKJBNCPDK, PBLLDDPJBOL GLPNFCLJLKI)
	{
		if (!HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			return;
		}
		uint key = 0u;
		foreach (NBGFAFICHPM item in value.NPADOJPIPLM)
		{
			if (item.GLPNFCLJLKI == GLPNFCLJLKI)
			{
				key = item.HOPNIEACGGL;
				break;
			}
		}
		if (!OLCKOCCPPLJ.ContainsKey(key))
		{
			OLCKOCCPPLJ.Add(key, 0u);
		}
		OLCKOCCPPLJ.get_Item(key)++;
	}

	public long PNENCFODMAK(HOIDEJNGKPL CNIAKPFKFJF)
	{
		FIIHKPPPKLA fIIHKPPPKLA = IIOACKCLELM();
		uint num = NLAPIKPGJBI(CNIAKPFKFJF).AONOBFFFPFK * 60;
		return fIIHKPPPKLA.PJGLDKEOBNI + num;
	}

	public uint AAHDFPKKMKB(uint MCIINMAPGGK)
	{
		LKPKEOCIFAI.PBKIOJKNIAI.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.PBKIOJKNIAI.Count; i++)
		{
			MMHMPMJMHHN dataByIndex = LKPKEOCIFAI.PBKIOJKNIAI.GetDataByIndex(i);
			if (!MFOJJCADFLK.FNGCCMMKDEK(dataByIndex.MPOLADIEAHM) && dataByIndex.MPOLADIEAHM.Split(',').Contains(MCIINMAPGGK.ToString()))
			{
				return dataByIndex.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public uint NNDLLDHGHIB(uint MCIINMAPGGK, uint LFMIGOLKPOJ)
	{
		double num = 10000.0;
		double num2 = 0.0;
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			if (!item.JKBFIAPPDKF.MCEOMMDFAOD.Contains(10u) || !item.AJIIKBKJPND())
			{
				continue;
			}
			List<double> list = new List<double>(4);
			double num3 = MIHJGPAJDHC(item.JKBFIAPPDKF, 10u, list);
			if (!(list.get_Item(0) > 0.0) || (uint)list.get_Item(0) == MCIINMAPGGK)
			{
				int num4 = ((list.get_Item(1) == 0.0) ? 1 : (-1));
				if (list.get_Item(2) == 0.0)
				{
					num2 += (double)num4 * num3;
				}
				else
				{
					num += (double)num4 * num3;
				}
			}
		}
		if (num2 != 0.0)
		{
			return (uint)CGEMHMDNGBH.BBENFCPEDII((float)math.max(0.0, (double)LFMIGOLKPOJ + num2));
		}
		return (uint)CGEMHMDNGBH.BBENFCPEDII((float)LFMIGOLKPOJ * (float)math.max(0.0, num / 10000.0));
	}

	public void DEPBBBDFPHM()
	{
		DEGJOALOKAP();
		JGJCAHAFEIL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(60f, (object BPHHALPPCME) =>
		{
			HLIFMPEAOFM();
			INCLDHLDOCJ(HKHMJEHONJA: false);
		});
	}

	public bool FLBKLDOALLA(FPBCEDOHOLD FKPCIPALPIM)
	{
		if (FKPCIPALPIM == null || !FKPCIPALPIM.JKBFIAPPDKF.MCEOMMDFAOD.Contains(1u))
		{
			return false;
		}
		string[] array = PGMCNPOACJD(FKPCIPALPIM.JKBFIAPPDKF, 1u).Split(',');
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		foreach (uint item in list)
		{
			if (item == 0)
			{
				continue;
			}
			AIDOIOPOLOD dataById = LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(item);
			if (dataById != null)
			{
				PBLLDDPJBOL pBLLDDPJBOL = LIILGLBKNKO(dataById.NLNIODAMACF);
				if (pBLLDDPJBOL == PBLLDDPJBOL.Base)
				{
					return true;
				}
			}
		}
		return false;
	}

	private uint CNJKFPBBMKF(uint GLMHFKJLMDP)
	{
		EGAEFMHBKFJ eGAEFMHBKFJ = Singleton<CCIBFPNNJGO>.Instance.PKBHFINDGGO(GLMHFKJLMDP);
		if (eGAEFMHBKFJ == null)
		{
			return 0u;
		}
		return (uint)CGEMHMDNGBH.BGIOJLCMCEN(fix64.MEKONCAOKFG(KLHCLMLMAKD(eGAEFMHBKFJ.IMMJDDPMPDO) * 10000.0));
	}

	public void GBHOCMELJPA(bool DCEJBBHADLK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!BGMGABCPPFN)
		{
			KJAFOMAILDF();
			INCLDHLDOCJ(HKHMJEHONJA: true);
			if (!DCEJBBHADLK)
			{
				int num = (int)ACMOKGCFKGC(ILJNLCNOLMM: true);
				BDNDPFAINOI(-num);
			}
			DDCOFAPCFNC dDCOFAPCFNC = new DDCOFAPCFNC();
			dDCOFAPCFNC.FHIJJKLFAHG = FHIJJKLFAHG;
			dDCOFAPCFNC.GICFPAGICGE = DOFBJOACPKN.GICFPAGICGE;
			dDCOFAPCFNC.CPNDFIDKOMJ = CPNDFIDKOMJ;
			dDCOFAPCFNC.AEGLHKANJBO = DCEJBBHADLK;
			if (!DCEJBBHADLK)
			{
				HFPLAOCPGHF(dDCOFAPCFNC.GKCKMEJAGEH);
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dDCOFAPCFNC, JJKNCOLEFOO);
		}
	}

	[CompilerGenerated]
	internal static void IMEBCALJFAM(FPBCEDOHOLD FKPCIPALPIM, ref FGEHFLNIFOK P_1)
	{
		if (FKPCIPALPIM.DNKINNAGKKE != 0L || FKPCIPALPIM.BBHEKFMDPOI != 0)
		{
			P_1.list.Add(new LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM
			{
				BJHIGAPDGBP = FKPCIPALPIM.BJHIGAPDGBP,
				DNKINNAGKKE = (uint)FKPCIPALPIM.DNKINNAGKKE,
				PLOJGEPEHHL = FKPCIPALPIM.BBHEKFMDPOI
			});
		}
	}

	public uint IHKJGLOKOPE()
	{
		return HEHLNDFKNCN;
	}

	public DECNAKOAMAE BJCFDIKINPN(HOIDEJNGKPL CNIAKPFKFJF)
	{
		if (KJHEPIONLLM == null)
		{
			return null;
		}
		List<DECNAKOAMAE> list = IAOEKHEKOCL(CNIAKPFKFJF);
		FIIHKPPPKLA fIIHKPPPKLA = IIOACKCLELM();
		foreach (DECNAKOAMAE item in list)
		{
			uint num = item.AONOBFFFPFK * 60;
			long num2 = fIIHKPPPKLA.PJGLDKEOBNI + num;
			if (KJHEPIONLLM != null && !KJHEPIONLLM.ContainsKey(item.IHCHOJFOAAJ) && EKJPJDCKMHK(item.IHCHOJFOAAJ) && num2 <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
			{
				return item;
			}
		}
		return null;
	}

	private void NJPABACBJMM(DEPOFKLEDLF IHIJNGMLPPK)
	{
		foreach (uint item in IHIJNGMLPPK.IHGLDBEGENK)
		{
			if (HJDANBIOBJE.TryGetValue(item, out var value) && !HMLEEJOPGAB.ContainsKey(item))
			{
				HMLEEJOPGAB.Add(item, value.HMGMAPBKMEP());
			}
		}
	}

	public PICOKICCCCL HFJNGLHDLPP(uint CKAPODJLBBL)
	{
		if (EKMIPDHPPNF.ContainsKey(CKAPODJLBBL))
		{
			return PICOKICCCCL.Unlock;
		}
		return PICOKICCCCL.Lock;
	}

	public void CLHLHEJGPFJ()
	{
		KNCFMBLPCBI CS_0024_003C_003E8__locals5 = new KNCFMBLPCBI();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.extra = 0u;
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			NHBDEGKHLKI(item, DEOMOELBICL.CardInventoryExpend, (FPBCEDOHOLD card) =>
			{
				string text = CS_0024_003C_003E8__locals5._003C_003E4__this.PGMCNPOACJD(card.JKBFIAPPDKF, 4u);
				CS_0024_003C_003E8__locals5.extra += (uint)(text.StartsWith("#") ? CGEMHMDNGBH.BBENFCPEDII((float)DLPLGNHPJKE.OBMBLPHCNOB(null, null, text)) : ((int)card.DNKINNAGKKE));
			});
		}
		HEHLNDFKNCN = LKPKEOCIFAI.NOLHIAKOPNH.KJLLPIOILPH + CS_0024_003C_003E8__locals5.extra;
	}

	public void EHKNCDMGAFB()
	{
		List<FPBCEDOHOLD> list = CMCALDLFGIF(IFJEAGDBLID: true);
		foreach (FPBCEDOHOLD item in list)
		{
			if (item.JKBFIAPPDKF.MCEOMMDFAOD.Contains(1u) && FLBKLDOALLA(item))
			{
				IANDPCEFPJK(item);
			}
		}
		foreach (FPBCEDOHOLD item2 in list)
		{
			if (item2.JKBFIAPPDKF.MCEOMMDFAOD.Contains(1u) && !FLBKLDOALLA(item2))
			{
				IANDPCEFPJK(item2);
			}
		}
	}

	public void ILHAIILEEHF(FPBCEDOHOLD FKPCIPALPIM)
	{
		GFDNPKGNGNE.Add(FKPCIPALPIM);
	}

	public double MIHJGPAJDHC(MMHMPMJMHHN HMKOFCBPMGD, uint NIBPJNFAFLJ, List<double> FBNLGGFOPGG = null)
	{
		string text = PGMCNPOACJD(HMKOFCBPMGD.LKGEBFIENKA, HMKOFCBPMGD.MCEOMMDFAOD, NIBPJNFAFLJ);
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return 0.0;
		}
		switch ((DEOMOELBICL)NIBPJNFAFLJ)
		{
		case DEOMOELBICL.CardInventoryExpend:
		{
			if (text.StartsWith("#"))
			{
				return CGEMHMDNGBH.BBENFCPEDII((float)DLPLGNHPJKE.OBMBLPHCNOB(null, null, text));
			}
			string[] array2 = text.Split(',');
			if (array2.Length < 2)
			{
				LoggerHelper.Info($"[ChessCard] result value 参数不足 {HMKOFCBPMGD.IHCHOJFOAAJ}, need[2]has[{array2.Length}]");
				return 0.0;
			}
			if (DLPLGNHPJKE.MOLNBGJGIPN(array2[0].PEJFEFKAJNC() / 1000f))
			{
				return array2[1].KBPCOLMMOPB();
			}
			return 0.0;
		}
		case DEOMOELBICL.AddCoin:
		{
			string[] array4 = text.Split(',');
			if (array4.Length < 1)
			{
				LoggerHelper.Error($"[ChessCard] result value 参数不足 {HMKOFCBPMGD.IHCHOJFOAAJ}, need[2]has[{array4.Length}]");
				return 0.0;
			}
			if (array4.Length < 2)
			{
				LoggerHelper.Info("[ChessCard] add coin 唯一参数将作为数值, 符号将缺省为+(增加)");
				return CGEMHMDNGBH.BBENFCPEDII((float)DLPLGNHPJKE.OBMBLPHCNOB(null, null, array4[0]));
			}
			int num3 = ((array4[0].BGEHJPHGIKO() == 0) ? 1 : (-1));
			int num4 = CGEMHMDNGBH.BBENFCPEDII((float)DLPLGNHPJKE.OBMBLPHCNOB(null, null, array4[1]));
			return num3 * num4;
		}
		case DEOMOELBICL.ChangeStoreItemPrice:
		{
			string[] array3 = text.Split(',');
			if (array3.Length < 3)
			{
				LoggerHelper.Info($"[ChessCard] result value 参数不足 {HMKOFCBPMGD.IHCHOJFOAAJ}, need[3or4]has[{array3.Length}]");
				return 0.0;
			}
			uint num2 = array3[0].KBPCOLMMOPB();
			FBNLGGFOPGG?.Add(num2);
			bool flag = array3[1].BGEHJPHGIKO() == 0;
			FBNLGGFOPGG?.Add((!flag) ? 1 : 0);
			bool flag2 = array3[2].BGEHJPHGIKO() == 0;
			FBNLGGFOPGG?.Add((!flag2) ? 1 : 0);
			if (array3.Length >= 3)
			{
				return array3[3].KBPCOLMMOPB();
			}
			LoggerHelper.Error($"[ChessCard] result value 配置参数不足 {HMKOFCBPMGD.IHCHOJFOAAJ}, need[4]has[{array3.Length}]");
			return 0.0;
		}
		case DEOMOELBICL.ChangeStoreRefreshPrice:
		{
			string[] array = text.Split(',');
			if (array.Length < 3)
			{
				LoggerHelper.Info($"[ChessCard] result value 参数不足 {HMKOFCBPMGD.IHCHOJFOAAJ}, need[3]has[{array.Length}]");
				return 0.0;
			}
			int num = (int)DLPLGNHPJKE.OBMBLPHCNOB(null, null, array[1]);
			double item = DLPLGNHPJKE.OBMBLPHCNOB(null, null, array[2]);
			FBNLGGFOPGG?.Add(item);
			return 1 * num;
		}
		default:
			return (uint)DLPLGNHPJKE.OBMBLPHCNOB(null, null, text);
		}
	}

	public Dictionary<uint, bool> CCIMOOBDLHH()
	{
		ONCHACOIFOG oNCHACOIFOG = default;
		oNCHACOIFOG._003C_003E4__this = this;
		Dictionary<uint, double> dictionary = new Dictionary<uint, double>();
		Dictionary<uint, bool> dictionary2 = new Dictionary<uint, bool>();
		LMONPJELKCM.Clear();
		foreach (uint item in AGNCGNKCHCC.Keys.ToList())
		{
			dictionary.set_Item(item, (AGNCGNKCHCC.get_Item(item) <= 0.0) ? 1.0 : AGNCGNKCHCC.get_Item(item));
			AGNCGNKCHCC.set_Item(item, 0.0);
			if (LMONPJELKCM.ContainsKey(item))
			{
				LMONPJELKCM.get_Item(item).Clear();
			}
			else
			{
				LMONPJELKCM.set_Item(item, new Dictionary<uint, double>());
			}
		}
		foreach (uint item2 in ABEHPMLHEGP().ToList())
		{
			oNCHACOIFOG.tmpCardFactorCounter = LMONPJELKCM.get_Item(item2);
			foreach (FPBCEDOHOLD item3 in PNPHKLLNCIL(item2, IFJEAGDBLID: true))
			{
				LEHGINAOKDL(item3, item2, ref oNCHACOIFOG);
				foreach (FPBCEDOHOLD item4 in item3.FEBMOFCHEKK)
				{
					LEHGINAOKDL(item4, item2, ref oNCHACOIFOG);
				}
			}
			foreach (KeyValuePair<uint, double> item5 in oNCHACOIFOG.tmpCardFactorCounter)
			{
				if (AGNCGNKCHCC.get_Item(item2) <= 0.0)
				{
					AGNCGNKCHCC.set_Item(item2, 1.0);
				}
				AGNCGNKCHCC.get_Item(item2) += item5.Value / 1000.0;
			}
		}
		foreach (uint item6 in AGNCGNKCHCC.Keys.ToList())
		{
			dictionary2.set_Item(item6, dictionary.ContainsKey(item6) && AGNCGNKCHCC.get_Item(item6) > dictionary.get_Item(item6));
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnCardDamageFactorChanged, this, null);
		return dictionary2;
	}

	public void KJAFOMAILDF(bool JPBGHPPOIPH = true)
	{
		DGNGELLBIIO = JPBGHPPOIPH;
		EGAJCNIEMJL = (JPBGHPPOIPH ? CPNDFIDKOMJ : 0u);
		foreach (List<FPBCEDOHOLD> value in KMMENDBEDGJ.Values)
		{
			foreach (FPBCEDOHOLD item in value)
			{
				item.AAFCEDKPNEI();
			}
		}
	}

	public void OBINJBOJMKG(MapField<uint, LHLOIAGEOLL.PIENEKOAFEK.FNBNLPCFHLB> GAKIFKPNFIO, bool PNDFOLAMDHP = false)
	{
		foreach (KeyValuePair<uint, AOLFEMLJIDE> item in HMLEEJOPGAB)
		{
			Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF.TryGetValue(item.Key, out var value);
			if (PNDFOLAMDHP)
			{
				GAKIFKPNFIO.Add(item.Key, new LHLOIAGEOLL.PIENEKOAFEK.FNBNLPCFHLB
				{
					BJHIGAPDGBP = item.Key,
					BGJBFPMDLLO = item.Value.OBPANELPFPI,
					FNLEFMLEHNK = LPLFLEMOINO(item.Key)
				});
			}
			else
			{
				GAKIFKPNFIO.Add(item.Key, new LHLOIAGEOLL.PIENEKOAFEK.FNBNLPCFHLB
				{
					BJHIGAPDGBP = item.Key,
					FNLEFMLEHNK = LPLFLEMOINO(item.Key),
					BGJBFPMDLLO = item.Value.OBPANELPFPI,
					JMAJMPCCIBF = (uint)CGEMHMDNGBH.BGIOJLCMCEN(value?.get_Item(IDAHHPMGNIM.Damage) ?? 0f),
					BOKAMOJCKGP = (uint)CGEMHMDNGBH.BGIOJLCMCEN(value?.get_Item(IDAHHPMGNIM.TakeDamage) ?? 0f),
					OOACFAMDEKA = (uint)CGEMHMDNGBH.BGIOJLCMCEN(value?.get_Item(IDAHHPMGNIM.Heal) ?? 0f),
					CBLHHMLLKCE = OGELOHDENEC(item.Key),
					LBDGHMGBFPJ = CNJKFPBBMKF(item.Key)
				});
			}
			GAKIFKPNFIO[item.Key].FMAHAJBOPCJ.Add(0u, JNBAFCLLJKI(item.Key, PBLLDDPJBOL.FunctionA));
			GAKIFKPNFIO[item.Key].FMAHAJBOPCJ.Add(1u, JNBAFCLLJKI(item.Key, PBLLDDPJBOL.FunctionB));
			GAKIFKPNFIO[item.Key].FMAHAJBOPCJ.Add(2u, JNBAFCLLJKI(item.Key, PBLLDDPJBOL.ExclusiveFunction));
			GAKIFKPNFIO[item.Key].FMAHAJBOPCJ.Add(3u, JNBAFCLLJKI(item.Key, PBLLDDPJBOL.AttributeFunction));
		}
	}

	public List<FPBCEDOHOLD> BOIIHNGHLIB(uint GLMHFKJLMDP)
	{
		List<FPBCEDOHOLD> list = new List<FPBCEDOHOLD>();
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.NBGGHLPKICG)
		{
			list.Add(new FPBCEDOHOLD(item, 0uL));
		}
		return list;
	}

	public void IOPOKNAIFCF(uint KOKKEMABOMA, uint INBEPFFJIJG = 1u)
	{
		foreach (FPBCEDOHOLD item in KIHJEPLENEE)
		{
			if (item.BJHIGAPDGBP == KOKKEMABOMA)
			{
				item.ELOKNFPNKHI -= INBEPFFJIJG;
				break;
			}
		}
	}

	private void HAFLIIPDOGB(FMMBHFAAMGC IHIJNGMLPPK)
	{
		if (DOFBJOACPKN == null)
		{
			Debug.LogError("数据错误，在进入房间战斗前就选择了赐福");
			return;
		}
		DOFBJOACPKN.BJJKNIFBDJK.Clear();
		DOFBJOACPKN.BJJKNIFBDJK.Add(IHIJNGMLPPK.CGGLKOOFIGN);
	}

	public long KCDPJBPJPNA()
	{
		FIIHKPPPKLA fIIHKPPPKLA = IIOACKCLELM();
		uint num = IHHOBOOGHLF().AONOBFFFPFK * 60;
		return fIIHKPPPKLA.PJGLDKEOBNI + num;
	}

	public void PFAOFGMAOKH(MapField<uint, uint> GLJCEGGBFHC)
	{
		MFFKOPAIKDA mFFKOPAIKDA = default;
		mFFKOPAIKDA._003C_003E4__this = this;
		if (GLJCEGGBFHC == null)
		{
			return;
		}
		CBIDEMCCBDK();
		mFFKOPAIKDA.index = 0;
		foreach (KeyValuePair<uint, uint> item in GLJCEGGBFHC)
		{
			if (item.Value != 0)
			{
				for (int i = 0; i < item.Value; i++)
				{
					EJHCPAHOFPC(item.Key, 1u, ref mFFKOPAIKDA);
				}
			}
			else
			{
				EJHCPAHOFPC(item.Key, 0u, ref mFFKOPAIKDA);
			}
		}
	}

	public bool MPMCPDFJFCF(uint GJJKJBNCPDK, uint CMIJCFHPPEM)
	{
		if (HMLEEJOPGAB.TryGetValue(GJJKJBNCPDK, out var value))
		{
			foreach (JACLJJCBFKK item in value.EIFBEBIFELO)
			{
				if (item.CMIJCFHPPEM == CMIJCFHPPEM)
				{
					return item.OOCIJJKLLCI;
				}
			}
		}
		return false;
	}

	private void ANDECGCPIAK(OKMPHBMDAOB IHIJNGMLPPK)
	{
		PNCEGCNFENE = IHIJNGMLPPK.ABLBIFOMEDF;
	}

	public int DHONKFBBBDI()
	{
		if (DOFBJOACPKN != null && DOFBJOACPKN.GEHOGGPABCP != null)
		{
			DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(DOFBJOACPKN.GICFPAGICGE);
			int result = 1;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < dataById.CENIHJNJHLI.Count; i++)
			{
				List<CAHNNGEOBAG> list = OPCLGGHAPNE(DOFBJOACPKN.GICFPAGICGE, i);
				num += list.Count;
				if (num > DOFBJOACPKN.GEHOGGPABCP.Count)
				{
					result = DOFBJOACPKN.GEHOGGPABCP.Count - num2;
					break;
				}
				if (num == DOFBJOACPKN.GEHOGGPABCP.Count)
				{
					result = 0;
					break;
				}
				num2 += list.Count;
			}
			return result;
		}
		return 0;
	}

	public (JCGNBJIGBCG, JCGNBJIGBCG) FPKGABJFHLO(uint GJJKJBNCPDK, uint CMIJCFHPPEM)
	{
		JCGNBJIGBCG item = null;
		JCGNBJIGBCG item2 = null;
		uint num = PHECDLHIPEJ(GJJKJBNCPDK, CMIJCFHPPEM);
		CFGJIDLCGHL dataById = LKPKEOCIFAI.AIHIDDNCANL.GetDataById(CMIJCFHPPEM);
		if (dataById != null)
		{
			foreach (uint item3 in dataById.BJHIGAPDGBP)
			{
				JCGNBJIGBCG dataById2 = LKPKEOCIFAI.GLHEOFGCKNN.GetDataById(item3);
				if (dataById2.JJDBINEHHEK == num)
				{
					item = dataById2;
				}
				if (dataById2.JJDBINEHHEK == num + 1)
				{
					item2 = dataById2;
				}
			}
		}
		return (item, item2);
	}

	private void JMNGICOOGCK(List<MMHMPMJMHHN> KPOPKPJAHIE, List<(uint, uint)> OCLAKILGNFG, Action JJKNCOLEFOO = null)
	{
		GDIDHKBFAHK CS_0024_003C_003E8__locals17 = new GDIDHKBFAHK();
		CS_0024_003C_003E8__locals17.obtainList = OCLAKILGNFG;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.cards = KPOPKPJAHIE;
		CS_0024_003C_003E8__locals17.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals17.cards.Count == 0)
		{
			CS_0024_003C_003E8__locals17.callback?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals17.card = CS_0024_003C_003E8__locals17.cards.get_Item(CS_0024_003C_003E8__locals17.cards.Count - 1);
		CS_0024_003C_003E8__locals17.cards.RemoveAt(CS_0024_003C_003E8__locals17.cards.Count - 1);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessChrSelectPanel, new EMABKICELEI.NDIJMIDNGOO
		{
			CLCGHAHIJOM = (uint gunId) =>
			{
				CS_0024_003C_003E8__locals17.obtainList.Add((CS_0024_003C_003E8__locals17.card.IHCHOJFOAAJ, gunId));
				CS_0024_003C_003E8__locals17._003C_003E4__this.JMNGICOOGCK(CS_0024_003C_003E8__locals17.cards, CS_0024_003C_003E8__locals17.obtainList, CS_0024_003C_003E8__locals17.callback);
			}
		});
	}

	public void LGMAPBJNIAM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ABHNCCJLNNC aBHNCCJLNNC = new ABHNCCJLNNC();
		aBHNCCJLNNC.FHIJJKLFAHG = FHIJJKLFAHG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aBHNCCJLNNC, JJKNCOLEFOO);
	}

	public List<uint> GECJLCAMAFM()
	{
		List<uint> result = new List<uint>();
		if (DOFBJOACPKN != null)
		{
			result = new List<uint>(DOFBJOACPKN.BJJKNIFBDJK);
		}
		return result;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CNDALFCBGBI>(AFKDMDMGOAJ.MsgScThemeYunTuInfo, GEGNNFOABJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKMEHIHCHML>(AFKDMDMGOAJ.MsgScThemeYunTuStageStart, GKIDIPDJGJO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KLKIEHEGEMD>(AFKDMDMGOAJ.MsgScThemeYunTuStageFinish, ENPLNEACDNK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ELGJGAFLCOJ>(AFKDMDMGOAJ.MsgScThemeYunTuSkillLvUp, EDMDDPAIHPI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MJCJLKPFGOH>(AFKDMDMGOAJ.MsgScThemeYunTuSelectSkill, CNKALHENNBE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OIJCLJPCJGC>(AFKDMDMGOAJ.MsgScThemeYunTuStageRoomSettle, LEBADKMGJHD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KBHFDGGFNMO>(AFKDMDMGOAJ.MsgScThemeYunTuStageRoomRestart, LOFNBFEALCJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKMPHBMDAOB>(AFKDMDMGOAJ.MsgScThemeYunTuStageFunctionRefresh, ANDECGCPIAK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FMMBHFAAMGC>(AFKDMDMGOAJ.MsgScThemeYunTuStageSelectAth, HAFLIIPDOGB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGBNLDDIOAN>(AFKDMDMGOAJ.MsgScThemeYunTuStageLeave, PGAHGBEDCPE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CPJNPJCLIOI>(AFKDMDMGOAJ.MsgScThemeYunTuStageRoomBattleStart, GJMLANEJEBN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DEPOFKLEDLF>(AFKDMDMGOAJ.MsgScThemeYunTuLineUp, NJPABACBJMM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJPKAMJCGAA>(AFKDMDMGOAJ.MsgScThemeYunTuRefreshStoreBuy, IOKKJBNNFNC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NIHEJLLAMKJ>(AFKDMDMGOAJ.MsgScThemeYunTuStoreBuy, KCGIHLEFEKI);
	}

	public void KJCJBLEAPAP()
	{
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			if (item.JKBFIAPPDKF.MCEOMMDFAOD.Contains(2u))
			{
				CIKEBODAFPJ(item);
			}
		}
	}

	public bool GKFHGCKMJHH(uint JBNLGMDCFFI)
	{
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			Debug.LogError($"自走棋章节{JBNLGMDCFFI}未找到相关数据，请检查配置");
			return false;
		}
		FIIHKPPPKLA fIIHKPPPKLA = IIOACKCLELM();
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - fIIHKPPPKLA.PJGLDKEOBNI;
		uint num2 = dataById.AONOBFFFPFK * 60;
		if (num >= 0)
		{
			return num >= num2;
		}
		return false;
	}

	public void JCIBKDPACKK()
	{
		LHLOIAGEOLL dOFBJOACPKN = DOFBJOACPKN;
		if (dOFBJOACPKN != null && dOFBJOACPKN.FNBAKCLHCIB?.Count > 0)
		{
			LHKIHLPBPMC = true;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessStorePanel);
		}
		else
		{
			LHKIHLPBPMC = false;
		}
	}

	public List<FPBCEDOHOLD> EHGOEDGHJDI()
	{
		List<FPBCEDOHOLD> list = new List<FPBCEDOHOLD>();
		foreach (FPBCEDOHOLD item in CMCALDLFGIF())
		{
			if ((uint)DLPLGNHPJKE.OBMBLPHCNOB(null, null, item.JKBFIAPPDKF.ODJFMEBCBCH) != 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public uint ACMOKGCFKGC(bool ILJNLCNOLMM = false)
	{
		OHIFIAPBFOJ CS_0024_003C_003E8__locals29 = new OHIFIAPBFOJ();
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		CS_0024_003C_003E8__locals29.cardListMap = new Dictionary<int, List<FPBCEDOHOLD>>();
		CS_0024_003C_003E8__locals29.cardFactorMap = new Dictionary<int, double>();
		CS_0024_003C_003E8__locals29.tmp = new List<double>();
		CS_0024_003C_003E8__locals29.minKey = -1;
		CS_0024_003C_003E8__locals29.minFactor = double.MaxValue;
		CS_0024_003C_003E8__locals29.usedExtraTimes = 0;
		foreach (FPBCEDOHOLD item in CMCALDLFGIF(IFJEAGDBLID: true))
		{
			NHBDEGKHLKI(item, DEOMOELBICL.ChangeStoreRefreshPrice, (FPBCEDOHOLD card) =>
			{
				CS_0024_003C_003E8__locals29.tmp.Clear();
				double num = CS_0024_003C_003E8__locals29._003C_003E4__this.MIHJGPAJDHC(card.JKBFIAPPDKF, 11u, CS_0024_003C_003E8__locals29.tmp);
				uint x = card.BBHEKFMDPOI;
				int num2 = ((CS_0024_003C_003E8__locals29.tmp.Count > 0) ? ((int)CS_0024_003C_003E8__locals29.tmp.get_Item(0)) : 0);
				CS_0024_003C_003E8__locals29.usedExtraTimes += math.min((int)x, num2);
				if (card.AJIIKBKJPND())
				{
					int num3 = (int)((num2 > 0) ? card.BJHIGAPDGBP : 0);
					if (!CS_0024_003C_003E8__locals29.cardListMap.ContainsKey(num3))
					{
						CS_0024_003C_003E8__locals29.cardListMap.set_Item(num3, new List<FPBCEDOHOLD>());
						CS_0024_003C_003E8__locals29.cardFactorMap.set_Item(num3, 1.0);
					}
					CS_0024_003C_003E8__locals29.cardListMap.get_Item(num3).Add(card);
					CS_0024_003C_003E8__locals29.cardFactorMap.get_Item(num3) *= num / 1000.0;
					if (CS_0024_003C_003E8__locals29.minFactor > CS_0024_003C_003E8__locals29.cardFactorMap.get_Item(num3))
					{
						CS_0024_003C_003E8__locals29.minKey = num3;
						CS_0024_003C_003E8__locals29.minFactor = CS_0024_003C_003E8__locals29.cardFactorMap.get_Item(num3);
					}
				}
			});
		}
		uint mKDJMAOBFPA = (uint)math.max(0, (int)ACCHPHKNGDD - CS_0024_003C_003E8__locals29.usedExtraTimes);
		if (CS_0024_003C_003E8__locals29.minKey >= 0)
		{
			if (ILJNLCNOLMM)
			{
				foreach (FPBCEDOHOLD item2 in CS_0024_003C_003E8__locals29.cardListMap.get_Item(CS_0024_003C_003E8__locals29.minKey))
				{
					item2.PFECLLKDPBG();
				}
			}
			if (CS_0024_003C_003E8__locals29.minFactor <= 0.0)
			{
				return 0u;
			}
			return (uint)CGEMHMDNGBH.BBENFCPEDII((float)CS_0024_003C_003E8__locals29.minFactor * (float)BIMGKDGBLIK(mKDJMAOBFPA));
		}
		return BIMGKDGBLIK(mKDJMAOBFPA);
	}

	public uint JAKAINHIGOB(uint IHCHOJFOAAJ, bool FDGMNOCLCCI = false)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return 0u;
		}
		List<FPBCEDOHOLD> list = KDCEICGGEFH(IHCHOJFOAAJ);
		if (list == null)
		{
			if (!FDGMNOCLCCI)
			{
				return 0u;
			}
			uint num = 0u;
			{
				foreach (List<FPBCEDOHOLD> value in KMMENDBEDGJ.Values)
				{
					foreach (FPBCEDOHOLD item in value)
					{
						foreach (FPBCEDOHOLD item2 in item.FEBMOFCHEKK)
						{
							if (item2.BJHIGAPDGBP == IHCHOJFOAAJ)
							{
								num++;
							}
						}
					}
				}
				return num;
			}
		}
		return (uint)list.Count;
	}

	public void INCLDHLDOCJ(bool HKHMJEHONJA)
	{
		MIOPJJPDLJL = HKHMJEHONJA;
		if (MIOPJJPDLJL)
		{
			DEPBBBDFPHM();
		}
		else
		{
			DEGJOALOKAP();
		}
	}

	public OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM JJFFBKHJBHF(uint PAPNJOHELJJ)
	{
		if (KJHEPIONLLM != null && KJHEPIONLLM.ContainsKey(PAPNJOHELJJ))
		{
			return KJHEPIONLLM.get_Item(PAPNJOHELJJ);
		}
		return new OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM
		{
			BJHIGAPDGBP = PAPNJOHELJJ,
			PLOJGEPEHHL = 0u,
			GCICHIBJGAK = 0u
		};
	}

	private bool OJHPBNFNJDB(FPBCEDOHOLD FKPCIPALPIM, ENBJFPILGOD PEDPBELODOD, params uint[] FJOHFBDLKDH)
	{
		HABOEOGGNMK CS_0024_003C_003E8__locals9 = new HABOEOGGNMK();
		CS_0024_003C_003E8__locals9.args = FJOHFBDLKDH;
		if (FKPCIPALPIM.JKBFIAPPDKF.CANDAPLNOMJ != (uint)PEDPBELODOD)
		{
			LoggerHelper.Info($"[ChessCard] trigger失败，type不匹配, card:{(ENBJFPILGOD)FKPCIPALPIM.JKBFIAPPDKF.CANDAPLNOMJ}, need:{PEDPBELODOD}");
			return false;
		}
		string[] array = FKPCIPALPIM.JKBFIAPPDKF.GDAFJOLCDNH.Split('|');
		switch (PEDPBELODOD)
		{
		case ENBJFPILGOD.OnAcquired:
		{
			if (CS_0024_003C_003E8__locals9.args.Length < 1)
			{
				return false;
			}
			uint num = CS_0024_003C_003E8__locals9.args[0];
			if (FKPCIPALPIM.JKBFIAPPDKF.IHCHOJFOAAJ != num)
			{
				FPBCEDOHOLD fPBCEDOHOLD = FKPCIPALPIM.KGBJHCMHADB;
				while (fPBCEDOHOLD != null && fPBCEDOHOLD.JKBFIAPPDKF.IHCHOJFOAAJ != num)
				{
					fPBCEDOHOLD = fPBCEDOHOLD.KGBJHCMHADB;
				}
			}
			return true;
		}
		case ENBJFPILGOD.OnPaidForItem:
			if (CS_0024_003C_003E8__locals9.args.Length < 1)
			{
				return false;
			}
			return FKPCIPALPIM.JKBFIAPPDKF.IHCHOJFOAAJ == CS_0024_003C_003E8__locals9.args[0];
		case ENBJFPILGOD.OnEnterBattle:
		case ENBJFPILGOD.OnAnyItemChanged:
			return true;
		case ENBJFPILGOD.OnBattleEnd:
		case ENBJFPILGOD.OnCoinChanged:
		{
			if (array.Length < 1 || CS_0024_003C_003E8__locals9.args.Length < 1)
			{
				return false;
			}
			string[] array2 = array[0].Split(',');
			List<uint> list = new List<uint>();
			string[] array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
				if (uint.TryParse(array3[i], out var result))
				{
					list.Add(result);
				}
			}
			if (list.Count < 1)
			{
				return CS_0024_003C_003E8__locals9.args[0] == 0;
			}
			if (list.Count == 1)
			{
				return list.get_Item(0) == CS_0024_003C_003E8__locals9.args[0];
			}
			return list.Any((uint param) => param == CS_0024_003C_003E8__locals9.args[0]);
		}
		default:
			LoggerHelper.Info($"[Chess] 未实现的 card trigger type: {PEDPBELODOD}");
			return false;
		}
	}
}
