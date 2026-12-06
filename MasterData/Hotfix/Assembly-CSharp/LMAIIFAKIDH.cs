using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using MICASDK;
using UnityEngine;

public class LMAIIFAKIDH : Singleton<LMAIIFAKIDH>
{
	public enum CAIGMFBNPEB
	{
		None = 0,
		Normal = 3,
		Special = 4,
		Rare = 5
	}

	public enum LGOKDIPFCOJ
	{
		NPC = 1,
		Cat,
		NormalGuest,
		SpecialGuest,
		RareGuest
	}

	public enum HCOCHLLPMMM
	{
		SpotOne = 1,
		SpotTwo,
		SpotThree
	}

	public enum GHEONPMNLGE
	{
		SpotOne = 1,
		SpotTwo,
		SpotThree
	}

	public enum MIPDBMGAGNP
	{
		None = 0,
		NormalGuest = 3,
		SpecialGuest = 4,
		RareGuest = 5
	}

	public enum JOJMGDNOHOA
	{
		Preview = 1,
		First,
		Second
	}

	public enum HIOPOCDMPGL
	{
		MeetCustomer = 935,
		RevenueMeets,
		MakingCoffee,
		SpecialGuests
	}

	public struct DJFCCEBALNF
	{
		public uint NPCJOAAEEPN;

		public uint KAMIBMCMPJA;
	}

	private class AMIDPNELMMM
	{
		public uint IHCHOJFOAAJ;

		public AMIDPNELMMM()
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

	public enum LHLFBNEPPLO
	{
		AddTime = 1,
		More,
		Fast,
		Expensive,
		NoError,
		Count
	}

	private Dictionary<uint, KeyValuePair<uint, bool>> BLKOOPJJMIC = new Dictionary<uint, KeyValuePair<uint, bool>>();

	public static uint FHIJJKLFAHG = 2201u;

	private LHGAOFDCKGK JDKJPIEKJHC;

	private HKGHLHBPACG NLIOHMDAEED;

	private uint LINLNNHCCKG;

	private uint NHJJHNICMAI;

	private float ECKBJILMEIL;

	private uint MCAMHJMNDCJ;

	private float FEJPOBFHJHH;

	private int PEGCEHHKDLG;

	private DPGHLAKJKEL IGPGGEIBEBP;

	private CILOMMIAMEI KCLFJGFHDKM;

	private EEFFEJFMIHH LFPPIPHMDKC;

	private BBAKBICEEOF GMBCBBBCLLM;

	private LGGCHPIPLCF ODIJKLMEPBM;

	private int EHBMPLJKJKF;

	private int GDMBOFLDCGI;

	private int KMJNMGFELLD;

	[CompilerGenerated]
	private List<uint> PKABOPKHPKK__BackingField = new List<uint>();

	[CompilerGenerated]
	private uint PPFDPCHODNP__BackingField = 101u;

	[CompilerGenerated]
	private List<uint> LIPCCNMDKLN__BackingField = new List<uint>();

	[CompilerGenerated]
	private ulong NJPLBFJGNEK__BackingField;

	private uint BFJKHOIGBEE;

	private uint MOLNMMCGPBO;

	private uint MCFLDLLJHEB;

	public const uint FMAGNMJNNLF = 3u;

	private Dictionary<uint, AODFIJKINIM> FJKEDHKDPAF = new Dictionary<uint, AODFIJKINIM>();

	private List<AODFIJKINIM> HIEDLMDJGBG = new List<AODFIJKINIM>();

	private Dictionary<uint, AODFIJKINIM> ILIGCPIFIOC = new Dictionary<uint, AODFIJKINIM>();

	private List<AODFIJKINIM> AJONBFPAJNB = new List<AODFIJKINIM>();

	private Dictionary<uint, MGEBOGFNPFB> HMNDCNAGNDA = new Dictionary<uint, MGEBOGFNPFB>();

	private Dictionary<uint, MGEBOGFNPFB> DMONAPAPILJ = new Dictionary<uint, MGEBOGFNPFB>();

	private Dictionary<uint, uint> DHGJDDEGJGC = new Dictionary<uint, uint>();

	private Dictionary<HCOCHLLPMMM, List<MGEBOGFNPFB>> ODEIJKJMEFA = new Dictionary<HCOCHLLPMMM, List<MGEBOGFNPFB>>();

	private Dictionary<HCOCHLLPMMM, EKLGPJFIFEA> APMBJBFIEBL = new Dictionary<HCOCHLLPMMM, EKLGPJFIFEA>();

	private Dictionary<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> FNJNDNCKMBE = new Dictionary<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>>();

	private Dictionary<uint, uint> GPBMLPELHHC = new Dictionary<uint, uint>();

	private MapField<uint, uint> OEONGJOOKEB = new MapField<uint, uint>();

	public Dictionary<uint, MHDPLPOODJA> LODDFGLDPKO = new Dictionary<uint, MHDPLPOODJA>();

	public uint CKGFEMMOLIE;

	public static JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP HHAOMBCNEJN = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2;

	private LAJNNNGBEME BFFPFBCHMJA;

	private List<uint> ABODEFIEKEM = new List<uint>();

	private List<LKIGGIKILNI> ILMDAGGPBPF = new List<LKIGGIKILNI>();

	private MFNFLIEADHP HLIMCGNAHDB;

	private FIIHKPPPKLA JCDICKNBKBA;

	public const uint FOJAPLIKGAH = 22001u;

	private List<APBHBAGHJCD> DIMHGELEAPM;

	private Dictionary<uint, List<uint>> EOEKGKJPPNE;

	private List<uint> FHHJNODBGHF;

	private uint GGOADJMGOJC;

	private List<APBHBAGHJCD> PCAJKENHOGE;

	private Dictionary<uint, APBHBAGHJCD> POHGEMFGFNM = new Dictionary<uint, APBHBAGHJCD>();

	private Dictionary<uint, APBHBAGHJCD> IBCLDECCBIF;

	private Dictionary<uint, APBHBAGHJCD> CLPNEPGEOLO;

	public Dictionary<DJFCCEBALNF, int> LJEFIEGMCOD = new Dictionary<DJFCCEBALNF, int>();

	public Dictionary<DJFCCEBALNF, int> KCKALKPGEEP = new Dictionary<DJFCCEBALNF, int>();

	public Dictionary<DJFCCEBALNF, int> OOOMLDHPOPP = new Dictionary<DJFCCEBALNF, int>();

	public Dictionary<DJFCCEBALNF, int> DBDNAFDOKHA = new Dictionary<DJFCCEBALNF, int>();

	private Dictionary<uint, MPCJNDEBADC> MMHKNELDHOM = new Dictionary<uint, MPCJNDEBADC>();

	public Dictionary<uint, bool> FBCEFMFPHIG = new Dictionary<uint, bool>();

	public Dictionary<uint, uint> KPEFDFHOGCH = new Dictionary<uint, uint>();

	private bool DABFMBMLANA;

	private Dictionary<uint, KeyValuePair<uint, uint>> CCBLGMFHIHF;

	private Dictionary<uint, uint> BKNFDBDABMM;

	private Dictionary<uint, uint> LAOLIJFBAJO;

	private Dictionary<uint, HashSet<uint>> GPCKIJHFHJC;

	private bool MIOIDGEFNKF;

	private HashSet<uint> AIBCIDMFCPK;

	private bool CEMOKPHCIGF;

	public Dictionary<LHLFBNEPPLO, uint> GNMGHPKCDCF = new Dictionary<LHLFBNEPPLO, uint>();

	public LHGAOFDCKGK NLNCFHPKFIK => JDKJPIEKJHC;

	public HKGHLHBPACG IHPAOPDLNDB => NLIOHMDAEED;

	public uint NKGGKGGIAEG => LINLNNHCCKG;

	public uint GANBPFDDHCE => NHJJHNICMAI;

	public float OAGELMLCAEP => ECKBJILMEIL;

	public uint EFFNGJNCFMM => MCAMHJMNDCJ;

	public float AGNPOOOJALM => FEJPOBFHJHH;

	public int KPHIFCKLLDD => PEGCEHHKDLG;

	public DPGHLAKJKEL MHKACDHELAI => IGPGGEIBEBP;

	public CILOMMIAMEI PLNHEHMGLFB => KCLFJGFHDKM;

	public int BNAAJIMDNFG => (int)LKPKEOCIFAI.EIFHGFHBLIO.Count;

	public int CAEDGJFHPHH => EHBMPLJKJKF;

	public int ILCJHCFEJDK => GDMBOFLDCGI;

	public int PONGDOOOEPN => KMJNMGFELLD;

	public uint LNNFHHAFDLN => IGPGGEIBEBP?.LGKIOPEAFFL ?? DOFBDHPABJD;

	public uint OLFLMDKKLEL => IGPGGEIBEBP.OLLHGAKAMBF;

	public uint PJCGOBCOMAA => IGPGGEIBEBP?.JPDDDFABMGH ?? 101;

	public List<uint> PJLLDPFOAAA
	{
		[CompilerGenerated]
		get
		{
			return PKABOPKHPKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PKABOPKHPKK__BackingField = value;
		}
	}

	public uint DOFBDHPABJD
	{
		[CompilerGenerated]
		get
		{
			return PPFDPCHODNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PPFDPCHODNP__BackingField = value;
		}
	}

	public List<uint> KNELNNIAMPA
	{
		[CompilerGenerated]
		get
		{
			return LIPCCNMDKLN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIPCCNMDKLN__BackingField = value;
		}
	}

	public ulong OCIDOHDCKOC
	{
		[CompilerGenerated]
		get
		{
			return NJPLBFJGNEK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NJPLBFJGNEK__BackingField = value;
		}
	}

	public uint OPLLBIHPLLN => IGPGGEIBEBP?.KIAHDDCCKFI ?? 101;

	public string POBAIBNHPAO => IGPGGEIBEBP?.EKONGNFEAPF ?? "Assets/ArtsResource/Scene/ThemeActivity/ActivityKittyCafe/Activity_KittyCafe.unity";

	public uint DEEJIEMKBKB => 101u;

	public uint JOLNEKFDAIF => BFJKHOIGBEE;

	public uint MHHFMANHECB => MOLNMMCGPBO;

	public uint HKNHADGECON
	{
		get
		{
			if (MCFLDLLJHEB == 0)
			{
				DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(DOFBDHPABJD);
				if (dataById == null)
				{
					return 0u;
				}
				IHHDDCMINMF dataById2 = LKPKEOCIFAI.IGFIANFPBND.GetDataById(dataById.LGKIOPEAFFL);
				if (dataById2 == null)
				{
					return 0u;
				}
				foreach (uint item in dataById2.BJHIGAPDGBP)
				{
					if (MCFLDLLJHEB == 0)
					{
						MCFLDLLJHEB = item;
					}
					else
					{
						MCFLDLLJHEB = Math.Min(MCFLDLLJHEB, item);
					}
				}
			}
			return MCFLDLLJHEB;
		}
	}

	public Dictionary<uint, AODFIJKINIM> PFCIHPPDEOL => FJKEDHKDPAF;

	public List<AODFIJKINIM> PICIEEPDBKE => HIEDLMDJGBG;

	public Dictionary<uint, AODFIJKINIM> ALGGJDIMNLN => ILIGCPIFIOC;

	public List<AODFIJKINIM> HOFLHLKELLE => AJONBFPAJNB;

	public Dictionary<uint, MGEBOGFNPFB> PNIEHEKJKOD => DMONAPAPILJ;

	public Dictionary<HCOCHLLPMMM, EKLGPJFIFEA> AMGAEAOMKOD
	{
		get
		{
			if (APMBJBFIEBL.Count == 0)
			{
				HIDKPJLPPPC();
			}
			return APMBJBFIEBL;
		}
	}

	public Dictionary<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> JEFKDFGJJNG => FNJNDNCKMBE;

	public MapField<uint, uint> GIGDNNGFKHN => OEONGJOOKEB;

	public List<APBHBAGHJCD> LEOAAKEMNOE => DIMHGELEAPM;

	public uint KIDKGMADPCF => LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(DOFBDHPABJD).KGDAABCFGNH;

	public List<APBHBAGHJCD> HHEGHHFBKLM => PCAJKENHOGE;

	public Dictionary<uint, APBHBAGHJCD> FCOONLEKODP => POHGEMFGFNM;

	public Dictionary<uint, APBHBAGHJCD> GNHNAIBHAEL => IBCLDECCBIF;

	public Dictionary<uint, APBHBAGHJCD> OLHGFAGBACC => CLPNEPGEOLO;

	public bool EMELEPJJNCI => CEMOKPHCIGF;

	public uint NIKBCHNOEKO()
	{
		uint num = 0u;
		foreach (KeyValuePair<uint, MGEBOGFNPFB> item in DMONAPAPILJ)
		{
			if (item.Value.NJDMPAIDLJC())
			{
				num++;
			}
		}
		return num;
	}

	public (AODFIJKINIM, AODFIJKINIM) KNAJLLLGNJM(MGEBOGFNPFB CBEPNEGIIAF, MGEBOGFNPFB LCFJLLIAECH, MGEBOGFNPFB DENHEJBBCAO, List<uint> LCMBOHOCHGI = null)
	{
		if (BFFPFBCHMJA == null)
		{
			BFFPFBCHMJA = new LAJNNNGBEME();
		}
		(uint, uint) tuple = BFFPFBCHMJA.NMMOFKDAEKN(CBEPNEGIIAF, LCFJLLIAECH, DENHEJBBCAO, LCMBOHOCHGI);
		uint item = tuple.Item1;
		uint item2 = tuple.Item2;
		AODFIJKINIM item3 = null;
		AODFIJKINIM item4 = null;
		if (item != 0)
		{
			item3 = new AODFIJKINIM(item);
		}
		if (item2 != 0)
		{
			item4 = new AODFIJKINIM(item2);
		}
		return (item3, item4);
	}

	public void NMDAGHONNOA(bool LGNBOLHDHNC = true)
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.HBPFBAALMJO(LGNBOLHDHNC);
	}

	public uint GFGAJJLNEGP(uint LJBINOGLNBO)
	{
		if (JCDICKNBKBA == null)
		{
			return 0u;
		}
		NNEAOFHNIFA dataById = LKPKEOCIFAI.HADNDHIOPOM.GetDataById(LJBINOGLNBO);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - JCDICKNBKBA.PJGLDKEOBNI;
		if (dataById.BJOBIOMLHOD < num)
		{
			return 0u;
		}
		return (uint)(dataById.BJOBIOMLHOD - num);
	}

	public bool IFILMMKDEAL(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2, IHCHOJFOAAJ);
	}

	public void GNMPPBCIGGN()
	{
		LJEFIEGMCOD.Clear();
		KCKALKPGEEP.Clear();
		OOOMLDHPOPP.Clear();
		DBDNAFDOKHA.Clear();
	}

	public bool IDGJGFOCDPD(uint JJDBINEHHEK)
	{
		return KDLHEGJGMFH() == JJDBINEHHEK;
	}

	public void FNJIBOFJBDB(HIOPOCDMPGL OJDJAILLJOA, uint KPMFGFFEPOG, uint IFEJFMKCIBB, int FPHFPONMKOG)
	{
		switch (OJDJAILLJOA)
		{
		case HIOPOCDMPGL.MeetCustomer:
		{
			DJFCCEBALNF key3 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = KPMFGFFEPOG,
				KAMIBMCMPJA = IFEJFMKCIBB
			};
			if (!LJEFIEGMCOD.ContainsKey(key3))
			{
				LJEFIEGMCOD.Add(key3, FPHFPONMKOG);
			}
			else
			{
				LJEFIEGMCOD.get_Item(key3) += FPHFPONMKOG;
			}
			break;
		}
		case HIOPOCDMPGL.RevenueMeets:
		{
			DJFCCEBALNF key2 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = KPMFGFFEPOG,
				KAMIBMCMPJA = IFEJFMKCIBB
			};
			if (!KCKALKPGEEP.ContainsKey(key2))
			{
				KCKALKPGEEP.Add(key2, FPHFPONMKOG);
			}
			else
			{
				KCKALKPGEEP.get_Item(key2) += FPHFPONMKOG;
			}
			break;
		}
		case HIOPOCDMPGL.MakingCoffee:
		{
			DJFCCEBALNF key4 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = KPMFGFFEPOG,
				KAMIBMCMPJA = IFEJFMKCIBB
			};
			if (!OOOMLDHPOPP.ContainsKey(key4))
			{
				OOOMLDHPOPP.Add(key4, FPHFPONMKOG);
			}
			else
			{
				OOOMLDHPOPP.get_Item(key4) += FPHFPONMKOG;
			}
			break;
		}
		case HIOPOCDMPGL.SpecialGuests:
		{
			DJFCCEBALNF key = new DJFCCEBALNF
			{
				NPCJOAAEEPN = KPMFGFFEPOG,
				KAMIBMCMPJA = IFEJFMKCIBB
			};
			if (!DBDNAFDOKHA.ContainsKey(key))
			{
				DBDNAFDOKHA.Add(key, FPHFPONMKOG);
			}
			else
			{
				DBDNAFDOKHA.get_Item(key) += FPHFPONMKOG;
			}
			break;
		}
		}
	}

	private void BOHLBHKNEGJ(List<uint> NPDIPDFGCCA)
	{
	}

	public List<uint> FBIBJFEAJGN(int DONIJOKCEHD, LGOKDIPFCOJ PAPJDGEPNMB)
	{
		List<uint> list = new List<uint>(4);
		EIGCGNIDKJC dataById = LKPKEOCIFAI.KFINDPFNGCH.GetDataById(DONIJOKCEHD);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.OMAPAFHFMIK.Count; i++)
			{
				FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(dataById.OMAPAFHFMIK[i]);
				if (dataById2.NMNNDHHFFIC == (uint)PAPJDGEPNMB)
				{
					list.Add(dataById2.OMAPAFHFMIK);
				}
			}
		}
		return list;
	}

	public void FHGAOHMAOPN(uint CFPDINLKEEA)
	{
		MCAMHJMNDCJ = NHJJHNICMAI;
		NHJJHNICMAI += CFPDINLKEEA;
		JDKJPIEKJHC.GANBPFDDHCE += CFPDINLKEEA;
		KCCHJIFCIFJ();
	}

	public bool HCCMACEGMII()
	{
		foreach (KeyValuePair<uint, KeyValuePair<uint, bool>> item in BLKOOPJJMIC)
		{
			if (item.Value.Value)
			{
				return true;
			}
		}
		return false;
	}

	public bool JEAKEIFFFGO()
	{
		if (POHGEMFGFNM == null || POHGEMFGFNM.Count == 0)
		{
			return false;
		}
		return true;
	}

	private void HDFOODKKCMJ()
	{
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(DOFBDHPABJD);
		if (dataById != null)
		{
			Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<OOGILLBKFDC>(OPAIOHOAACK.ActivityKittyCafe, dataById.JFALKJFCCDE + ".unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		}
	}

	private int JJNLFOGPLCK(MGEBOGFNPFB ACCGGGPIHAM, MGEBOGFNPFB FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null)
		{
			return 0;
		}
		if (FMDHHEJLPML == null)
		{
			return 0;
		}
		if (ACCGGGPIHAM.HFECNFHCGGM == 0)
		{
			return -1;
		}
		if (FMDHHEJLPML.HFECNFHCGGM == 0)
		{
			return 1;
		}
		if (ACCGGGPIHAM.IGDJIDFKLLN && !FMDHHEJLPML.IGDJIDFKLLN)
		{
			return -1;
		}
		if (!ACCGGGPIHAM.IGDJIDFKLLN && FMDHHEJLPML.IGDJIDFKLLN)
		{
			return 1;
		}
		if (ACCGGGPIHAM.NJDMPAIDLJC() && !FMDHHEJLPML.NJDMPAIDLJC())
		{
			return -1;
		}
		if (!ACCGGGPIHAM.NJDMPAIDLJC() && FMDHHEJLPML.NJDMPAIDLJC())
		{
			return 1;
		}
		if (ACCGGGPIHAM.JDINFHELIPJ.IILPPJKCLIO > FMDHHEJLPML.JDINFHELIPJ.IILPPJKCLIO)
		{
			return -1;
		}
		if (ACCGGGPIHAM.JDINFHELIPJ.IILPPJKCLIO == FMDHHEJLPML.JDINFHELIPJ.IILPPJKCLIO && ACCGGGPIHAM.JDINFHELIPJ.BJHIGAPDGBP > FMDHHEJLPML.JDINFHELIPJ.BJHIGAPDGBP)
		{
			return -1;
		}
		return 1;
	}

	public void EKEEKIIPNPC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK == null || IHIJNGMLPPK.PGLIFEADPLM == null)
		{
			return;
		}
		uint num = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		BCEIKPOGAMP dataById = LKPKEOCIFAI.OODJAOEOPJE.GetDataById(num, ignoreEmpty: true);
		if (dataById != null && !DMONAPAPILJ.ContainsKey(num))
		{
			MGEBOGFNPFB mGEBOGFNPFB = new MGEBOGFNPFB(num);
			DMONAPAPILJ.set_Item(num, mGEBOGFNPFB);
			if (!ODEIJKJMEFA.ContainsKey((HCOCHLLPMMM)dataById.BBAEMGFFILK))
			{
				ODEIJKJMEFA.set_Item((HCOCHLLPMMM)dataById.BBAEMGFFILK, new List<MGEBOGFNPFB>());
			}
			ODEIJKJMEFA.get_Item((HCOCHLLPMMM)dataById.BBAEMGFFILK).Add(mGEBOGFNPFB);
			List<MGEBOGFNPFB> list = KEGONCNJIOI();
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnGetNewitem, list.Count, mGEBOGFNPFB);
		}
	}

	public bool EFKHHDEDAMH(uint IHCHOJFOAAJ)
	{
		bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2, IHCHOJFOAAJ);
		bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2, IHCHOJFOAAJ);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	public void ILJLKAMPOGD(uint EMIJMJEIPGP)
	{
		EFLOHFJNOLG(new List<uint> { EMIJMJEIPGP });
	}

	public List<AODFIJKINIM> PLALBBOFEGL(List<AODFIJKINIM> HLHDOKNLOLL)
	{
		HLHDOKNLOLL.Sort(KDPCOILPMOD);
		return HLHDOKNLOLL;
	}

	public void KKPHIBBKABB(LHLFBNEPPLO PAICNDDONKG)
	{
		if (GNMGHPKCDCF.ContainsKey(PAICNDDONKG))
		{
			GNMGHPKCDCF.set_Item(PAICNDDONKG, 0u);
		}
	}

	private void OPCEAFNNKJD(OCBHHDEGNNI IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.HNNCOJEHLPO != 0 && !FJKEDHKDPAF.ContainsKey(IHIJNGMLPPK.HNNCOJEHLPO) && ILIGCPIFIOC.TryGetValue(IHIJNGMLPPK.HNNCOJEHLPO, out var value))
		{
			value.KACLMKODKLH(OOCIJJKLLCI: true);
			FJKEDHKDPAF.set_Item(IHIJNGMLPPK.HNNCOJEHLPO, value);
			HIEDLMDJGBG.Add(value);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnGetNewCat, this, IHIJNGMLPPK.HNNCOJEHLPO);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.UpdateNpcPools, null, null);
			LoggerHelper.Info($"[KittyCafe] 解锁新的猫猫，Id = {IHIJNGMLPPK.HNNCOJEHLPO}");
			CKPFCGNJFKN();
		}
	}

	private void JMPEKEPEPPA(NDMMHBPPIJP BPNAMLNEDMJ)
	{
		BOHLBHKNEGJ(BPNAMLNEDMJ.IPJCCOOAOHC.ToList());
	}

	public void HIEEPMPIBJD()
	{
		BFJKHOIGBEE = 0u;
		MOLNMMCGPBO = 0u;
		MCFLDLLJHEB = 0u;
		PEGCEHHKDLG = 0;
		FJKEDHKDPAF.Clear();
		HIEDLMDJGBG.Clear();
		FNJNDNCKMBE.Clear();
		DMONAPAPILJ.Clear();
		ODEIJKJMEFA.Clear();
		HMNDCNAGNDA.Clear();
		APMBJBFIEBL.Clear();
		EHBMPLJKJKF = 0;
		GDMBOFLDCGI = 0;
		KMJNMGFELLD = 0;
		BFFPFBCHMJA = null;
		NHJJHNICMAI = 0u;
		ECKBJILMEIL = 0f;
		MCAMHJMNDCJ = 0u;
		FEJPOBFHJHH = 0f;
		ABODEFIEKEM.Clear();
		HJNNDKNDLLP();
	}

	public void GMHIEMLILOH(DKDLPIJGIFB IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null)
		{
			DABFMBMLANA = true;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("KittyCatRedRoot/KittyAllCollectionHandbook");
		}
	}

	private void KONDJJLBPIG(JHIJHPNFMKA BPNAMLNEDMJ)
	{
		BFJKHOIGBEE = MOLNMMCGPBO;
		MOLNMMCGPBO = BPNAMLNEDMJ.KONOAELJELG;
		JDKJPIEKJHC.KONOAELJELG = MOLNMMCGPBO;
		MCAMHJMNDCJ = NHJJHNICMAI;
		NHJJHNICMAI = BPNAMLNEDMJ.GANBPFDDHCE;
		JDKJPIEKJHC.GANBPFDDHCE = NHJJHNICMAI;
		KCCHJIFCIFJ();
		LAHKBEHPBPH();
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnKittyCafeUpgrade, MOLNMMCGPBO, null);
	}

	public void DBHCCHFBLCP()
	{
		if (PCAJKENHOGE == null || PCAJKENHOGE.Count == 0)
		{
			return;
		}
		POHGEMFGFNM.Clear();
		foreach (APBHBAGHJCD item in PCAJKENHOGE)
		{
			if (POHGEMFGFNM.ContainsKey(item.IHNJPCIMJAN) || POHGEMFGFNM.ContainsKey(item.IHNJPCIMJAN))
			{
				continue;
			}
			switch (item.IHNJPCIMJAN)
			{
			case 1u:
				POHGEMFGFNM.Add(item.IHNJPCIMJAN, item);
				break;
			case 2u:
				POHGEMFGFNM.Add(item.IHNJPCIMJAN, item);
				break;
			case 3u:
				POHGEMFGFNM.Add(item.IHNJPCIMJAN, item);
				break;
			case 4u:
			{
				bool flag = true;
				foreach (uint item2 in item.OBLCBPDOBOI)
				{
					if (LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(item2).GNIDCNLIIBE == 2 && !DCACEPOKFOJ(item2))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					POHGEMFGFNM.Add(item.IHNJPCIMJAN, item);
				}
				break;
			}
			case 5u:
				POHGEMFGFNM.Add(item.IHNJPCIMJAN, item);
				break;
			}
		}
	}

	public bool CPKINJELNNM()
	{
		_ = LKPKEOCIFAI.MEMFGCNAAMO.KGEPCACAAFB;
		if (LODDFGLDPKO.Count <= 0)
		{
			return false;
		}
		if (NKGGKGGIAEG != 0)
		{
			return false;
		}
		int num = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_KittyCafe2LimitedPlayRedPoint");
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			return false;
		}
		return true;
	}

	public List<uint> DFNPBBMMBIL()
	{
		return ABODEFIEKEM;
	}

	private int CADOACNHFMN(AODFIJKINIM ACCGGGPIHAM, AODFIJKINIM FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.NCDOFJMKNEO.LPJIPKBBGEL > FMDHHEJLPML.NCDOFJMKNEO.LPJIPKBBGEL)
		{
			return -1;
		}
		if (ACCGGGPIHAM.NCDOFJMKNEO.LPJIPKBBGEL == FMDHHEJLPML.NCDOFJMKNEO.LPJIPKBBGEL && ACCGGGPIHAM.NCDOFJMKNEO.OBLCBPDOBOI > FMDHHEJLPML.NCDOFJMKNEO.OBLCBPDOBOI)
		{
			return -1;
		}
		return 1;
	}

	public void GHKPMGNHPHO(MapField<uint, uint> GPNHGGLCHAC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FKECMPHCCPM fKECMPHCCPM = new FKECMPHCCPM();
		fKECMPHCCPM.FHIJJKLFAHG = FHIJJKLFAHG;
		fKECMPHCCPM.FBCJHFOGPBE.Add(GPNHGGLCHAC);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fKECMPHCCPM, JJKNCOLEFOO);
	}

	public uint GDJPGBAFEAB(uint PEFADPLBLEE)
	{
		NANICCLEEDG();
		if (BKNFDBDABMM.TryGetValue(PEFADPLBLEE, out var value))
		{
			return value;
		}
		return 0u;
	}

	public uint AGGCLOPNFEC(uint DONIJOKCEHD)
	{
		OMDLMHGHICJ dataById = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(DONIJOKCEHD);
		if (dataById != null && dataById.BJHIGAPDGBP != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				LKIGGIKILNI dataById2 = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(item);
				if (dataById2 != null)
				{
					FNMBMMLEPIP dataById3 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(dataById2.OBLCBPDOBOI);
					if ((dataById3 != null && dataById3.HAKLEJAHAPC == 5) || dataById3.HAKLEJAHAPC == 4)
					{
						return item;
					}
				}
			}
		}
		return 0u;
	}

	public void AMFNICMDHAM(MapField<uint, uint> GKCPIDBNDGN)
	{
		GHKPMGNHPHO(GKCPIDBNDGN);
	}

	public void HDHADPODBOP()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KPPFMIONELJ>(AFKDMDMGOAJ.MsgScKittyCafe2Info, OGIEDEHHKAN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OCBHHDEGNNI>(AFKDMDMGOAJ.MsgScKittyCafe2UnlockCat, OPCEAFNNKJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NNEHOJIDDCI>(AFKDMDMGOAJ.MsgScKittyCafe2SetStaff, ANDMCKKCOBH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEHEMHELDOO>(AFKDMDMGOAJ.MsgScKittyCafe2CollectionReward, JCBBHFBCGEC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AOOEGMMGCIC>(AFKDMDMGOAJ.MsgScKittyCafe2SettleLevel, HCACLLDKEAD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CGPPIOMKFFM>(AFKDMDMGOAJ.MsgScKittyCafe2Upgrade, MMOIHOBMDBF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<POLMJAOJOJC>(AFKDMDMGOAJ.MsgScKittyCafe2DailyEarningsUpdate, DMBICNJCPDN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DKDLPIJGIFB>(AFKDMDMGOAJ.MsgScKittyCafe2AllCollectionReward, GMHIEMLILOH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JKAGOCEKPBC>(AFKDMDMGOAJ.MsgScKittyCafe2SettleDailyLevel, HAOOILJOPLE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GPLNOKFJAPP>(AFKDMDMGOAJ.MsgScKittyCafe2InterfaceWithCat, EKHJAPODKMA);
	}

	public int CKKHMDBOPEJ(uint PJMBHGEABBN)
	{
		foreach (KeyValuePair<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> item in FNJNDNCKMBE)
		{
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item2 in item.Value)
			{
				GHEONPMNLGE key = item2.Key;
				NNGBDOIDJFE value = item2.Value;
				if (value != null && value.JDLGPEPNBAJ != null && value.JDLGPEPNBAJ.ODOOGKNMLHD == PJMBHGEABBN)
				{
					return (int)key;
				}
			}
		}
		return -1;
	}

	private void MMOIHOBMDBF(CGPPIOMKFFM IHIJNGMLPPK)
	{
		BFJKHOIGBEE = MOLNMMCGPBO;
		MOLNMMCGPBO = IHIJNGMLPPK.KONOAELJELG;
		NLIOHMDAEED.KONOAELJELG = MOLNMMCGPBO;
		KCCHJIFCIFJ();
		LAHKBEHPBPH();
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnKittyCafeUpgrade, MOLNMMCGPBO, null);
	}

	private void AFIFMJPMNGD(List<uint> CABJKCMOGIN)
	{
		bool flag = false;
		foreach (uint item in CABJKCMOGIN)
		{
			if (!FJKEDHKDPAF.ContainsKey(item))
			{
				flag = true;
				AODFIJKINIM aODFIJKINIM = new AODFIJKINIM(item);
				FJKEDHKDPAF.set_Item(item, aODFIJKINIM);
				HIEDLMDJGBG.Add(aODFIJKINIM);
			}
		}
		if (flag)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.KPEMGGOPIAG();
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnGetNewCat, this, CABJKCMOGIN);
		}
	}

	public bool HCCMACEGMII(uint PHPKCJOBLLG)
	{
		if (BLKOOPJJMIC.TryGetValue(PHPKCJOBLLG, out var value))
		{
			return value.Value;
		}
		return false;
	}

	private List<uint> GJJFCAFCOGO(uint FKAFGHGIMIM)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		uint num = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(FKAFGHGIMIM).JHNKHJBCFJM;
		EEFFEJFMIHH dataById = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(num);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			CILOMMIAMEI dataById2 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 == null || dataById2.OAECAMNLCID == null)
			{
				continue;
			}
			foreach (uint item in dataById2.OAECAMNLCID)
			{
				JAJFPFMAKBI dataById3 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
				if (dataById3 == null || dataById3.JMPIDLEGGNB == null)
				{
					continue;
				}
				foreach (uint item2 in dataById3.JMPIDLEGGNB)
				{
					hashSet.Add(item2);
				}
			}
		}
		return hashSet.ToList();
	}

	public uint HPNIKAPKPNC()
	{
		return LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(HMAOAJGOOEK()).KIDKGMADPCF;
	}

	public bool IJFPOMCBEHE(int JJDBINEHHEK)
	{
		List<CILOMMIAMEI> list = LKPKEOCIFAI.IBKDKLEHJFF.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).HBAJGBJBAAD == JJDBINEHHEK)
			{
				return true;
			}
		}
		return false;
	}

	public void MOECEDPBAMA(uint ONKDJCNNNMK)
	{
		APBHBAGHJCD dataById = LKPKEOCIFAI.GCOKLNHBLMP.GetDataById(ONKDJCNNNMK);
		if (dataById == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById.OBLCBPDOBOI;
		if (repeatedField == null)
		{
			return;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(repeatedField[i]);
			if (dataById2 != null && (dataById2.NMNNDHHFFIC == 5 || dataById2.NMNNDHHFFIC == 4))
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.BIMPPNHBIPG(repeatedField[i]));
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("KittyCatRedRoot/KittyAllCollectionHandbook");
	}

	public bool EILOBDBCBDO(uint PEFADPLBLEE)
	{
		if (FBCEFMFPHIG.TryGetValue(PEFADPLBLEE, out var _))
		{
			return true;
		}
		if (LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(PEFADPLBLEE) != null)
		{
			if (KPEFDFHOGCH.TryGetValue(PEFADPLBLEE, out var value2) && value2 != 0)
			{
				return true;
			}
			if (AMPNNABGFFE(PEFADPLBLEE) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void CDNDGFPONDB()
	{
		int num = HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		List<uint> list = FBIBJFEAJGN((int)dataById.OCJHLDHJBDC, LGOKDIPFCOJ.Cat);
		for (int i = 0; i < list.Count; i++)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.KBGHGGBPNPB(list.get_Item(i)));
		}
	}

	private void KCCHJIFCIFJ()
	{
		LFPPIPHMDKC = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(OPLLBIHPLLN);
		KCLFJGFHDKM = EJENDMJMANP(MOLNMMCGPBO);
		if (IDGJGFOCDPD(MOLNMMCGPBO))
		{
			ECKBJILMEIL = 1f;
			return;
		}
		CILOMMIAMEI cILOMMIAMEI = EJENDMJMANP(MOLNMMCGPBO + 1);
		FEJPOBFHJHH = 1f * (float)MCAMHJMNDCJ / (float)cILOMMIAMEI.CFPDINLKEEA;
		ECKBJILMEIL = 1f * (float)NHJJHNICMAI / (float)cILOMMIAMEI.CFPDINLKEEA;
	}

	private void MCLNHAOAADP()
	{
		if (LAOLIJFBAJO != null)
		{
			return;
		}
		LAOLIJFBAJO = new Dictionary<uint, uint>();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(HMAOAJGOOEK());
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IGFIANFPBND.GetDataById(dataById.JIIEFKICIIB).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			MCBADPAOMJF dataById2 = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(repeatedField[i]);
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(dataById2.LNOPKIOKCKE).BJHIGAPDGBP;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				LKIGGIKILNI dataById3 = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(repeatedField2[j]);
				if (!LAOLIJFBAJO.TryGetValue(dataById3.OMAPAFHFMIK, out var _))
				{
					LAOLIJFBAJO.Add(dataById3.OMAPAFHFMIK, repeatedField[i]);
				}
			}
		}
	}

	public List<MGEBOGFNPFB> KEGONCNJIOI()
	{
		List<MGEBOGFNPFB> list = new List<MGEBOGFNPFB>();
		foreach (KeyValuePair<uint, MGEBOGFNPFB> item in DMONAPAPILJ)
		{
			if (item.Value.NJDMPAIDLJC())
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public MCBADPAOMJF NNPECBAFAGO()
	{
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(HKNHADGECON);
		MCBADPAOMJF dataById2 = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(HKNHADGECON + 1, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return null;
		}
		if (Singleton<LMAIIFAKIDH>.Instance.LODDFGLDPKO.Count <= 0)
		{
			return dataById;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById2.BJOBIOMLHOD)
		{
			return dataById2;
		}
		return dataById;
	}

	private void HIDKPJLPPPC()
	{
		foreach (HCOCHLLPMMM value in Enum.GetValues(typeof(HCOCHLLPMMM)))
		{
			APMBJBFIEBL.set_Item(value, new EKLGPJFIFEA(value));
			if (!DMONAPAPILJ.ContainsKey(APMBJBFIEBL.get_Item(value).KLKCBNIDKIC.HFECNFHCGGM))
			{
				APMBJBFIEBL.get_Item(value).IDAGOFHHMCK(0u);
			}
		}
	}

	public uint LEBODLAGEDD()
	{
		List<AODFIJKINIM> list = new List<AODFIJKINIM>();
		foreach (AODFIJKINIM item in HOFLHLKELLE)
		{
			if (item.LBMALCOBPLO <= MHHFMANHECB)
			{
				list.Add(item);
			}
		}
		uint num = 0u;
		foreach (AODFIJKINIM item2 in list)
		{
			if (item2.NGGFAINNFAH())
			{
				num++;
			}
		}
		return num;
	}

	public bool ICGHIDPAAAD(uint PJMBHGEABBN, uint IEHCKDJIKOF)
	{
		return LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(IEHCKDJIKOF)?.NKFDEMCELGA.Contains(PJMBHGEABBN) ?? false;
	}

	public CILOMMIAMEI FJKHBIBHLJF(int JJDBINEHHEK)
	{
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(HMAOAJGOOEK());
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(dataById.KIAHDDCCKFI).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			CILOMMIAMEI dataById2 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(repeatedField[i]);
			if (dataById2.HBAJGBJBAAD == JJDBINEHHEK)
			{
				return dataById2;
			}
		}
		return null;
	}

	public void JCBBHFBCGEC(OEHEMHELDOO IHIJNGMLPPK)
	{
		KMFENBBOMIJ();
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.PEBPKMBEJLF != null && IHIJNGMLPPK.PEBPKMBEJLF.Count > 0)
		{
			foreach (KeyValuePair<uint, bool> item in IHIJNGMLPPK.PEBPKMBEJLF)
			{
				uint key = item.Key;
				bool value = item.Value;
				bool flag = false;
				if (FBCEFMFPHIG.TryGetValue(key, out var value2))
				{
					FBCEFMFPHIG.set_Item(key, value);
					if (value2 != value)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
					FBCEFMFPHIG.Add(key, value);
				}
				if (flag && MMHKNELDHOM.TryGetValue(key, out var value3))
				{
					switch (value3)
					{
					case MPCJNDEBADC.Cat:
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.KBGHGGBPNPB(key));
						break;
					case MPCJNDEBADC.Coffee:
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.IEDOCHAOOFK(key));
						break;
					case MPCJNDEBADC.Guest:
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.BIMPPNHBIPG(key));
						break;
					}
				}
			}
		}
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.BNEPDCLKHPN != null && IHIJNGMLPPK.BNEPDCLKHPN.Count > 0)
		{
			foreach (KeyValuePair<uint, uint> item2 in IHIJNGMLPPK.BNEPDCLKHPN)
			{
				if (KPEFDFHOGCH.TryGetValue(item2.Key, out var _))
				{
					KPEFDFHOGCH.set_Item(item2.Key, item2.Value);
				}
				else
				{
					KPEFDFHOGCH.Add(item2.Key, item2.Value);
				}
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.BIMPPNHBIPG(item2.Key));
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("KittyCatRedRoot/KittyAllCollectionHandbook");
	}

	public bool LDBJCBPKCPD()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public int MIDJKPPPMGL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!(CBJNHMPKKCN.LCHDHKPOFMB is AMIDPNELMMM aMIDPNELMMM))
		{
			return 0;
		}
		int num = (IBGFEFJEPMM(aMIDPNELMMM.IHCHOJFOAAJ) ? 1 : 0);
		if (AIBCIDMFCPK != null && AIBCIDMFCPK.Contains(aMIDPNELMMM.IHCHOJFOAAJ))
		{
			if (num == 1)
			{
				AIBCIDMFCPK.Remove(aMIDPNELMMM.IHCHOJFOAAJ);
			}
			else if (JKILPLJGNJD(aMIDPNELMMM.IHCHOJFOAAJ))
			{
				AIBCIDMFCPK.Remove(aMIDPNELMMM.IHCHOJFOAAJ);
			}
		}
		return num;
	}

	public bool HHMBKKOJOKC(uint IEHCKDJIKOF)
	{
		return CADDKGINFAP().Contains(IEHCKDJIKOF);
	}

	public int AMPNNABGFFE(uint PEFADPLBLEE)
	{
		int result = 0;
		List<uint> value;
		switch (LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(PEFADPLBLEE).NMNNDHHFFIC)
		{
		case 4u:
			if (EOEKGKJPPNE != null && EOEKGKJPPNE.TryGetValue(PEFADPLBLEE, out value))
			{
				foreach (uint item in value)
				{
					APBHBAGHJCD dataById = LKPKEOCIFAI.GCOKLNHBLMP.GetDataById(item);
					if (dataById.IHNJPCIMJAN == 2 && IFILMMKDEAL(dataById.ACKKEJFBADC))
					{
						result = 1;
					}
					if (dataById.IHNJPCIMJAN == 3 && IFILMMKDEAL(dataById.ACKKEJFBADC))
					{
						result = 2;
					}
				}
			}
			return result;
		case 5u:
			if (EOEKGKJPPNE != null && EOEKGKJPPNE.TryGetValue(PEFADPLBLEE, out value))
			{
				foreach (uint item2 in value)
				{
					if (LKPKEOCIFAI.GCOKLNHBLMP.GetDataById(item2).IHNJPCIMJAN == 5 && IFILMMKDEAL(item2))
					{
						result = 1;
						break;
					}
				}
			}
			return result;
		default:
			return result;
		}
	}

	public void CKPFCGNJFKN()
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item in LKPKEOCIFAI.GEPANKBOLHN.GetDataById(3L).KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (dataById == null || !Singleton<LMAIIFAKIDH>.Instance.KKJLIJBBOLP(item))
			{
				continue;
			}
			hashSet.Clear();
			uint num = 0u;
			uint num2 = 0u;
			uint num3 = dataById.MEADJEFAKLH;
			foreach (uint item2 in dataById.JMPIDLEGGNB)
			{
				foreach (uint item3 in LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(item2).OBDAFOGHPIO)
				{
					hashSet.Add(item3);
				}
			}
			uint num4 = AMEPCGHMHKC(num3);
			if (num4 != 0)
			{
				num = num4;
				num2 = PFCIHPPDEOL.get_Item(num).NCDOFJMKNEO.HAKLEJAHAPC;
				BLKOOPJJMIC.set_Item(num3, new KeyValuePair<uint, bool>(num2, value: false));
			}
			foreach (uint item4 in hashSet)
			{
				if (PFCIHPPDEOL.TryGetValue(item4, out var value) && value.NCDOFJMKNEO.HAKLEJAHAPC > num2)
				{
					num = item4;
					num2 = value.NCDOFJMKNEO.HAKLEJAHAPC;
				}
			}
			if (BLKOOPJJMIC.TryGetValue(num3, out var value2))
			{
				if (value2.Key < num2)
				{
					BLKOOPJJMIC.set_Item(num3, new KeyValuePair<uint, bool>(num2, value: true));
				}
			}
			else if (num != 0)
			{
				BLKOOPJJMIC.Add(num3, new KeyValuePair<uint, bool>(num2, value: true));
			}
		}
	}

	public void JCEKBLPEAKO()
	{
		int num = HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		List<uint> list = EFLCBICIFBF((int)dataById.OCJHLDHJBDC);
		for (int i = 0; i < list.Count; i++)
		{
			FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(list.get_Item(i));
			if (dataById2.NMNNDHHFFIC == 5 || dataById2.NMNNDHHFFIC == 4)
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.BIMPPNHBIPG(list.get_Item(i)));
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("KittyCatRedRoot/KittyAllCollectionHandbook");
	}

	public void CMCLEIFFEGD(uint LJBINOGLNBO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JOOGBPIEBCO jOOGBPIEBCO = new JOOGBPIEBCO();
		jOOGBPIEBCO.FHIJJKLFAHG = FHIJJKLFAHG;
		jOOGBPIEBCO.OIOGIAAKIGN = LJBINOGLNBO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jOOGBPIEBCO, JJKNCOLEFOO);
	}

	public int DBDCHOAKJPH(int BDMPKEADFEG)
	{
		string[] array = LKPKEOCIFAI.MEMFGCNAAMO.JDKPDAMNLLG.Split(':');
		if (array.Length != 2)
		{
			Debug.LogError("DailyExchangeRate参数错误！");
			return 0;
		}
		float num = array[0].PEJFEFKAJNC();
		float num2 = array[1].PEJFEFKAJNC();
		return (int)((float)BDMPKEADFEG / num * num2);
	}

	public void FJHNFOBCJCG(Dictionary<HCOCHLLPMMM, EKLGPJFIFEA> DHJFONGHCOD)
	{
		foreach (KeyValuePair<HCOCHLLPMMM, EKLGPJFIFEA> item in DHJFONGHCOD)
		{
			APMBJBFIEBL.get_Item(item.Key).IDAGOFHHMCK(item.Value.KLKCBNIDKIC.HFECNFHCGGM);
		}
		foreach (KeyValuePair<HCOCHLLPMMM, EKLGPJFIFEA> item2 in APMBJBFIEBL)
		{
			item2.Value.FJHNFOBCJCG();
		}
	}

	public AODFIJKINIM BNHABMOKPOG(uint PJMBHGEABBN)
	{
		if (FJKEDHKDPAF.TryGetValue(PJMBHGEABBN, out var value))
		{
			return value;
		}
		return null;
	}

	public void LAHKBEHPBPH()
	{
		ABODEFIEKEM = new List<uint>();
		if (!MDEMDFINAHI())
		{
			return;
		}
		uint num = 10101u;
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		OMDLMHGHICJ dataById2 = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(dataById.LNOPKIOKCKE);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			ABODEFIEKEM.Add(item);
		}
		ABODEFIEKEM.Sort();
	}

	private void HMHOMAANGMD(List<uint> BPONNEFMNIO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	public List<uint> OEMAIEFKACA(uint DONIJOKCEHD)
	{
		List<uint> list = new List<uint>();
		FCLCPGDKKFJ dataById = LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(DONIJOKCEHD);
		if (dataById != null && dataById.AEBGIGLHENM != null)
		{
			foreach (uint item in dataById.AEBGIGLHENM)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void KALIHFCIHCB(uint HDECGLPMGKM)
	{
		AODFIJKINIM aODFIJKINIM = new AODFIJKINIM(HDECGLPMGKM);
		FJKEDHKDPAF.set_Item(HDECGLPMGKM, aODFIJKINIM);
		HIEDLMDJGBG.Add(aODFIJKINIM);
	}

	public bool DKDHDGNCONF(uint PJMBHGEABBN)
	{
		foreach (KeyValuePair<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> item in FNJNDNCKMBE)
		{
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item2 in item.Value)
			{
				_ = item2.Key;
				NNGBDOIDJFE value = item2.Value;
				if (value != null && value.JDLGPEPNBAJ != null && value.JDLGPEPNBAJ.ODOOGKNMLHD == PJMBHGEABBN)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void NILEDGLPNJB()
	{
		BLKOOPJJMIC.Clear();
	}

	public (List<MGEBOGFNPFB>, List<MGEBOGFNPFB>, List<MGEBOGFNPFB>) MMFKDKGDLLP(MGEBOGFNPFB CBEPNEGIIAF, MGEBOGFNPFB LCFJLLIAECH, MGEBOGFNPFB DENHEJBBCAO, List<MGEBOGFNPFB> JMCOPOKPMNJ, List<MGEBOGFNPFB> CIIBFIBPNHG, List<MGEBOGFNPFB> IMHHGIFPDDB)
	{
		if (BFFPFBCHMJA == null)
		{
			BFFPFBCHMJA = new LAJNNNGBEME();
		}
		if (CBEPNEGIIAF.HFECNFHCGGM == 0 && LCFJLLIAECH.HFECNFHCGGM == 0 && DENHEJBBCAO.HFECNFHCGGM == 0)
		{
			return BFFPFBCHMJA.PJBCNLGJFNM(JMCOPOKPMNJ, CIIBFIBPNHG, IMHHGIFPDDB, PICIEEPDBKE.Select((AODFIJKINIM c) => c.ODOOGKNMLHD).ToList());
		}
		List<MGEBOGFNPFB> list = new List<MGEBOGFNPFB>();
		List<MGEBOGFNPFB> list2 = new List<MGEBOGFNPFB>();
		List<MGEBOGFNPFB> list3 = new List<MGEBOGFNPFB>();
		if (CBEPNEGIIAF.HFECNFHCGGM != 0)
		{
			list.Add(CBEPNEGIIAF);
		}
		else
		{
			list = JMCOPOKPMNJ;
		}
		if (LCFJLLIAECH.HFECNFHCGGM != 0)
		{
			list2.Add(LCFJLLIAECH);
		}
		else
		{
			list2 = CIIBFIBPNHG;
		}
		if (DENHEJBBCAO.HFECNFHCGGM != 0)
		{
			list3.Add(DENHEJBBCAO);
		}
		else
		{
			list3 = IMHHGIFPDDB;
		}
		return BFFPFBCHMJA.NHKGIEDPLDE(list, list2, list3, PICIEEPDBKE.Select((AODFIJKINIM c) => c.ODOOGKNMLHD).ToList());
	}

	private int HLGKNAPFHND(AODFIJKINIM ACCGGGPIHAM, AODFIJKINIM FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null)
		{
			return 0;
		}
		if (FMDHHEJLPML == null)
		{
			return 0;
		}
		bool flag = Singleton<LMAIIFAKIDH>.Instance.JKILPLJGNJD(ACCGGGPIHAM.ODOOGKNMLHD);
		bool flag2 = Singleton<LMAIIFAKIDH>.Instance.JKILPLJGNJD(FMDHHEJLPML.ODOOGKNMLHD);
		if (ACCGGGPIHAM.NGGFAINNFAH() && !FMDHHEJLPML.NGGFAINNFAH())
		{
			return -1;
		}
		if (!ACCGGGPIHAM.NGGFAINNFAH() && FMDHHEJLPML.NGGFAINNFAH())
		{
			return 1;
		}
		if (!flag & flag2)
		{
			return -1;
		}
		if (!flag2 & flag)
		{
			return 1;
		}
		return CADOACNHFMN(ACCGGGPIHAM, FMDHHEJLPML);
	}

	public bool MDEMDFINAHI()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (JCDICKNBKBA == null)
		{
			return false;
		}
		if (num > JCDICKNBKBA.PJGLDKEOBNI)
		{
			return num < JCDICKNBKBA.DPNEGCDHJHI;
		}
		return false;
	}

	public void FNKPDNIBNOD()
	{
		CEMOKPHCIGF = false;
	}

	public void ILFHJHEGHFE()
	{
		PCAJKENHOGE = new List<APBHBAGHJCD>();
		IBCLDECCBIF = new Dictionary<uint, APBHBAGHJCD>();
		POHGEMFGFNM = new Dictionary<uint, APBHBAGHJCD>();
		CLPNEPGEOLO = new Dictionary<uint, APBHBAGHJCD>();
		foreach (APBHBAGHJCD item in DIMHGELEAPM)
		{
			if (item.IHNJPCIMJAN == 1)
			{
				CLPNEPGEOLO.Add(item.OBLCBPDOBOI[0], item);
				continue;
			}
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2, item.JFNDJMMLDHM);
			bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2, item.JFNDJMMLDHM);
			if (flag && !flag2)
			{
				PCAJKENHOGE.Add(item);
			}
			if (!(flag & flag2))
			{
				continue;
			}
			foreach (uint item2 in item.OBLCBPDOBOI)
			{
				FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(item2);
				if (dataById.GNIDCNLIIBE == 2)
				{
					IBCLDECCBIF.IOBENOIMPFL(dataById.OBLCBPDOBOI, item);
					break;
				}
			}
		}
		DBHCCHFBLCP();
	}

	public void LPGHBBNLIFA()
	{
		HDHADPODBOP();
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.FavorUpdate, FHJJIMDHABJ);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, JOHPFIOFKFG);
	}

	private void OGIEDEHHKAN(KPPFMIONELJ IHIJNGMLPPK)
	{
		LKPKEOCIFAI.EIKMPICLICC.ForcePreLoadAll();
		NLIOHMDAEED = IHIJNGMLPPK.GNFCOGGNDKE;
		FHIJJKLFAHG = IHIJNGMLPPK.FHIJJKLFAHG;
		BFJKHOIGBEE = NLIOHMDAEED.KONOAELJELG;
		MOLNMMCGPBO = NLIOHMDAEED.KONOAELJELG;
		NHJJHNICMAI = NLIOHMDAEED.OOPCDMFNNIE;
		MCAMHJMNDCJ = NHJJHNICMAI;
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(FHIJJKLFAHG);
		LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC).IHKPHLFBMKJ.TryGetValue(22003u, out var value);
		uint num = DOFBDHPABJD;
		DOFBDHPABJD = value;
		IGPGGEIBEBP = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(DOFBDHPABJD);
		if (num != DOFBDHPABJD)
		{
			KNELNNIAMPA = JFAHNBEOGHG(DOFBDHPABJD);
			PJLLDPFOAAA = GJJFCAFCOGO(DOFBDHPABJD);
			DBGLMIGOBEO();
		}
		DABFMBMLANA = NLIOHMDAEED.JFFBPMCFMLB;
		LINLNNHCCKG = IHIJNGMLPPK.GNFCOGGNDKE.NKGGKGGIAEG;
		KCCHJIFCIFJ();
		IKKBMBBFEAL();
		GFAMICKAMGM();
		GMOFMFHILHG(NLIOHMDAEED.AKIBNHMDLIK);
		IEMECGHBOLF(NLIOHMDAEED.IPJCCOOAOHC);
		KMFOKOLKOFN();
		ICJODHEGBGI();
		ILFHJHEGHFE();
		GNMPPBCIGGN();
		LBOPBCOMMDA(NLIOHMDAEED.IBMGOGOLHJH);
		DJHOCKMOMGC(NLIOHMDAEED.MHCNHPCFMEJ);
		CKPFCGNJFKN();
	}

	public LKIGGIKILNI EEBBBJNJKHB()
	{
		if (ILMDAGGPBPF.Count <= 0)
		{
			KGODNGEIGND();
		}
		int num = (int)ILMDAGGPBPF.Sum((LKIGGIKILNI item) => item.HKBKMKOIBMD);
		if (num <= 0)
		{
			return null;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		int num3 = 0;
		foreach (LKIGGIKILNI item in ILMDAGGPBPF)
		{
			num3 += (int)item.HKBKMKOIBMD;
			if (num2 < num3)
			{
				ILMDAGGPBPF.Remove(item);
				return item;
			}
		}
		return null;
	}

	public int PGAANFJIANN()
	{
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KIDKGMADPCF, 0L);
	}

	public bool EFNHEMDLPMK(uint LOFLACBIOLH)
	{
		return Singleton<LMAIIFAKIDH>.Instance.EILOBDBCBDO(LOFLACBIOLH);
	}

	public int LNKBINEIGEB(int DONIJOKCEHD)
	{
		return DLANFBCDOOB(DONIJOKCEHD, LGOKDIPFCOJ.NormalGuest) + DLANFBCDOOB(DONIJOKCEHD, LGOKDIPFCOJ.RareGuest) + DLANFBCDOOB(DONIJOKCEHD, LGOKDIPFCOJ.SpecialGuest);
	}

	public uint NFIONIGGFKH(uint GFBGIKLPMID)
	{
		if (DHGJDDEGJGC.ContainsKey(GFBGIKLPMID))
		{
			return DHGJDDEGJGC.get_Item(GFBGIKLPMID);
		}
		return 0u;
	}

	public uint HNFODFMILLI(uint EMIJMJEIPGP)
	{
		NANICCLEEDG();
		if (CCBLGMFHIHF.TryGetValue(EMIJMJEIPGP, out var value))
		{
			return value.Key;
		}
		return 0u;
	}

	private void AEAJJFLJEHC()
	{
		if (GPCKIJHFHJC != null)
		{
			return;
		}
		GPCKIJHFHJC = new Dictionary<uint, HashSet<uint>>();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(HMAOAJGOOEK());
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KFINDPFNGCH.GetDataById(dataById.OLLHGAKAMBF).OMAPAFHFMIK;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(repeatedField[i]);
			if (dataById2.NMNNDHHFFIC != 2 || dataById2.KFMMBJLBDJC == null)
			{
				continue;
			}
			RepeatedField<uint> repeatedField2 = dataById2.KFMMBJLBDJC;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				if (!GPCKIJHFHJC.ContainsKey(repeatedField2[j]))
				{
					GPCKIJHFHJC.Add(repeatedField2[j], new HashSet<uint>());
				}
				GPCKIJHFHJC.get_Item(repeatedField2[j]).Add(repeatedField[i]);
			}
		}
	}

	private void HAOOILJOPLE(JKAGOCEKPBC JJDBINEHHEK)
	{
	}

	public CILOMMIAMEI EJENDMJMANP(uint JJDBINEHHEK)
	{
		if (LFPPIPHMDKC == null)
		{
			return null;
		}
		foreach (uint item in LFPPIPHMDKC.BJHIGAPDGBP)
		{
			CILOMMIAMEI dataById = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(item);
			if (dataById != null && dataById.HBAJGBJBAAD == JJDBINEHHEK)
			{
				return dataById;
			}
		}
		return null;
	}

	public string EHPAPOJPKPD()
	{
		uint num = 0u;
		foreach (AODFIJKINIM item in HIEDLMDJGBG)
		{
			num += item.PFFNCOIFGHN();
		}
		foreach (MIACDPAEBHD item2 in LKPKEOCIFAI.JNLHLMKEPJK.GetList())
		{
			if (num >= item2.LLHOLOLDGHL[0] && num <= item2.LLHOLOLDGHL[1])
			{
				return JPKBLHJDOAI.MEKONCAOKFG(item2.LAOALHEMACB);
			}
		}
		return "";
	}

	public bool ALIGDIAJFKA(uint PJMBHGEABBN)
	{
		if (FJKEDHKDPAF == null)
		{
			return false;
		}
		if (FJKEDHKDPAF.TryGetValue(PJMBHGEABBN, out var value))
		{
			return value.PCPFALMGEFF;
		}
		return false;
	}

	public bool AHAHNAIPLFC(DJFCCEBALNF FJIEFLGFHPN, Dictionary<DJFCCEBALNF, int> JJAFHAHKNAI, uint CCFNJIAIHMB)
	{
		if (JJAFHAHKNAI.ContainsKey(FJIEFLGFHPN))
		{
			return JJAFHAHKNAI.get_Item(FJIEFLGFHPN) >= CCFNJIAIHMB;
		}
		return false;
	}

	public bool FPBAJDPLGHD()
	{
		if (BFFPFBCHMJA == null)
		{
			BFFPFBCHMJA = new LAJNNNGBEME();
		}
		List<MGEBOGFNPFB> list = new List<MGEBOGFNPFB>
		{
			new MGEBOGFNPFB(0u)
		};
		List<MGEBOGFNPFB> list2 = new List<MGEBOGFNPFB>
		{
			new MGEBOGFNPFB(0u)
		};
		List<MGEBOGFNPFB> list3 = new List<MGEBOGFNPFB>
		{
			new MGEBOGFNPFB(0u)
		};
		if (ODEIJKJMEFA.ContainsKey(HCOCHLLPMMM.SpotOne))
		{
			list.AddRange(ODEIJKJMEFA.get_Item(HCOCHLLPMMM.SpotOne));
		}
		if (ODEIJKJMEFA.ContainsKey(HCOCHLLPMMM.SpotTwo))
		{
			list2.AddRange(ODEIJKJMEFA.get_Item(HCOCHLLPMMM.SpotTwo));
		}
		if (ODEIJKJMEFA.ContainsKey(HCOCHLLPMMM.SpotThree))
		{
			list3.AddRange(ODEIJKJMEFA.get_Item(HCOCHLLPMMM.SpotThree));
		}
		return BFFPFBCHMJA.KIKPHFPONPM(list, list2, list3, PICIEEPDBKE.Select((AODFIJKINIM c) => c.ODOOGKNMLHD).ToList());
	}

	public bool DGPCMCMCDEB()
	{
		if (!LODDFGLDPKO.ContainsKey(HKNHADGECON))
		{
			return true;
		}
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(HKNHADGECON + 1, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.BJOBIOMLHOD)
		{
			return true;
		}
		return false;
	}

	public bool JOFMDJDMOMI(uint LOFLACBIOLH)
	{
		if (FNJNDNCKMBE == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> item in FNJNDNCKMBE)
		{
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item2 in item.Value)
			{
				if (item2.Value.JDLGPEPNBAJ.ODOOGKNMLHD == LOFLACBIOLH)
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint NPJOGPAAPOI(uint PEFADPLBLEE)
	{
		MCLNHAOAADP();
		if (LAOLIJFBAJO.TryGetValue(PEFADPLBLEE, out var value))
		{
			return value;
		}
		return 0u;
	}

	private void OEOFDOHNLIB(RepeatedField<uint> KEHGLOHKPDF)
	{
	}

	public void JOMAMAIMPMH(uint PHPKCJOBLLG)
	{
		if (BLKOOPJJMIC.TryGetValue(PHPKCJOBLLG, out var value))
		{
			BLKOOPJJMIC.set_Item(PHPKCJOBLLG, new KeyValuePair<uint, bool>(value.Key, value: false));
		}
	}

	public int OGILLAGFNAL()
	{
		int num = 0;
		foreach (KeyValuePair<LHLFBNEPPLO, uint> item in GNMGHPKCDCF)
		{
			if (item.Value != 0)
			{
				num++;
			}
		}
		return num;
	}

	public bool GOAENMHGIFA(uint NAJIIMOICOE)
	{
		return HEKFOBNMBGD(NAJIIMOICOE);
	}

	public List<uint> LAILPDNPNPN(uint NAJIIMOICOE)
	{
		ABODEFIEKEM = new List<uint>();
		if (!MDEMDFINAHI())
		{
			return null;
		}
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(NAJIIMOICOE);
		if (dataById == null)
		{
			return null;
		}
		OMDLMHGHICJ dataById2 = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(dataById.LNOPKIOKCKE);
		if (dataById2 == null)
		{
			return null;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			ABODEFIEKEM.Add(item);
		}
		ABODEFIEKEM.Sort();
		return ABODEFIEKEM;
	}

	public void JKHJFJOFKMB(uint NAJIIMOICOE, List<uint> FCCLKAPJDNH, Dictionary<uint, PHHCLFGIMAM> PFGKIMOHBHB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OIPHONHKAHE oIPHONHKAHE = new OIPHONHKAHE();
		oIPHONHKAHE.FHIJJKLFAHG = FHIJJKLFAHG;
		oIPHONHKAHE.KJCIKGFCDEP = NAJIIMOICOE;
		oIPHONHKAHE.BODNNCHHAEJ.AddRange(FCCLKAPJDNH);
		foreach (KeyValuePair<uint, PHHCLFGIMAM> item in PFGKIMOHBHB)
		{
			oIPHONHKAHE.GINMNHLIDDD.Add(item.Key, item.Value);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oIPHONHKAHE, JJKNCOLEFOO);
	}

	public (int, int) NMNDJGNEFKB(KGJMLFKNLBC CGPKBOLDIDH)
	{
		if (CGPKBOLDIDH == null)
		{
			return (0, 0);
		}
		switch ((HIOPOCDMPGL)CGPKBOLDIDH.KBHJLPGODFN)
		{
		case HIOPOCDMPGL.MeetCustomer:
		{
			DJFCCEBALNF key3 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = CGPKBOLDIDH.KCPPDJDPNHJ,
				KAMIBMCMPJA = 0u
			};
			if (LJEFIEGMCOD.ContainsKey(key3))
			{
				return (LJEFIEGMCOD.get_Item(key3), (int)CGPKBOLDIDH.HBKAGACFDJP);
			}
			return (0, (int)CGPKBOLDIDH.HBKAGACFDJP);
		}
		case HIOPOCDMPGL.RevenueMeets:
		{
			DJFCCEBALNF key2 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = CGPKBOLDIDH.KCPPDJDPNHJ,
				KAMIBMCMPJA = 0u
			};
			if (KCKALKPGEEP.ContainsKey(key2))
			{
				return (KCKALKPGEEP.get_Item(key2), (int)CGPKBOLDIDH.HBKAGACFDJP);
			}
			return (0, (int)CGPKBOLDIDH.HBKAGACFDJP);
		}
		case HIOPOCDMPGL.MakingCoffee:
		{
			DJFCCEBALNF key4 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = CGPKBOLDIDH.KCPPDJDPNHJ,
				KAMIBMCMPJA = CGPKBOLDIDH.NMILCOEHABC
			};
			if (OOOMLDHPOPP.ContainsKey(key4))
			{
				return (OOOMLDHPOPP.get_Item(key4), (int)CGPKBOLDIDH.HBKAGACFDJP);
			}
			return (0, (int)CGPKBOLDIDH.HBKAGACFDJP);
		}
		case HIOPOCDMPGL.SpecialGuests:
		{
			DJFCCEBALNF key = new DJFCCEBALNF
			{
				NPCJOAAEEPN = CGPKBOLDIDH.KCPPDJDPNHJ,
				KAMIBMCMPJA = CGPKBOLDIDH.NMILCOEHABC
			};
			if (DBDNAFDOKHA.ContainsKey(key))
			{
				return (DBDNAFDOKHA.get_Item(key), (int)CGPKBOLDIDH.HBKAGACFDJP);
			}
			return (0, (int)CGPKBOLDIDH.HBKAGACFDJP);
		}
		default:
			return (0, 0);
		}
	}

	public int DLANFBCDOOB(int DONIJOKCEHD, LGOKDIPFCOJ PAPJDGEPNMB)
	{
		int num = 0;
		EIGCGNIDKJC dataById = LKPKEOCIFAI.KFINDPFNGCH.GetDataById(DONIJOKCEHD);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.OMAPAFHFMIK.Count; i++)
			{
				FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(dataById.OMAPAFHFMIK[i]);
				if (dataById2.NMNNDHHFFIC == (uint)PAPJDGEPNMB)
				{
					bool flag = false;
					switch (dataById2.NMNNDHHFFIC)
					{
					case 2u:
						flag = JKILPLJGNJD(dataById.OMAPAFHFMIK[i]);
						break;
					case 3u:
					case 4u:
					case 5u:
						flag = EILOBDBCBDO(dataById.OMAPAFHFMIK[i]);
						break;
					}
					if (flag)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public void PIGPBHEECBL(uint LCHBIFICKIB, MFNFLIEADHP LNMMGEBFIAF, FIIHKPPPKLA KNPGPGKIGOM, uint DONIJOKCEHD)
	{
		FHIJJKLFAHG = LCHBIFICKIB;
		HLIMCGNAHDB = LNMMGEBFIAF;
		JCDICKNBKBA = KNPGPGKIGOM;
		uint num = DOFBDHPABJD;
		DOFBDHPABJD = DONIJOKCEHD;
		if (num != DONIJOKCEHD)
		{
			KNELNNIAMPA = JFAHNBEOGHG(DOFBDHPABJD);
			PJLLDPFOAAA = GJJFCAFCOGO(DOFBDHPABJD);
			DBGLMIGOBEO();
		}
		LAHKBEHPBPH();
		HDFOODKKCMJ();
	}

	private bool ENBBMIBCNIB(uint LEMJJFPJGCG)
	{
		if (JCDICKNBKBA == null)
		{
			Debug.LogError("mylog:planData 空");
		}
		if (JCDICKNBKBA == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - JCDICKNBKBA.PJGLDKEOBNI;
		return LEMJJFPJGCG < num;
	}

	public Dictionary<GHEONPMNLGE, NNGBDOIDJFE> GGHGKMNNMKM(uint MJLLEPHPENL)
	{
		if (FNJNDNCKMBE.ContainsKey(MJLLEPHPENL))
		{
			return FNJNDNCKMBE.get_Item(MJLLEPHPENL);
		}
		return new Dictionary<GHEONPMNLGE, NNGBDOIDJFE>
		{
			[GHEONPMNLGE.SpotOne] = new NNGBDOIDJFE(GHEONPMNLGE.SpotOne, new AODFIJKINIM(0u)),
			[GHEONPMNLGE.SpotTwo] = new NNGBDOIDJFE(GHEONPMNLGE.SpotTwo, new AODFIJKINIM(0u)),
			[GHEONPMNLGE.SpotThree] = new NNGBDOIDJFE(GHEONPMNLGE.SpotThree, new AODFIJKINIM(0u))
		};
	}

	public int FFEAJCCKPJG()
	{
		return CADDKGINFAP().Count;
	}

	public Dictionary<uint, uint> AJBJDKIFJKC()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(HMAOAJGOOEK());
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(dataById.KIAHDDCCKFI).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			CILOMMIAMEI dataById2 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(num);
			if (dataById2.OAECAMNLCID == null)
			{
				continue;
			}
			int count = dataById2.OAECAMNLCID.Count;
			for (int j = 0; j < count; j++)
			{
				JAJFPFMAKBI dataById3 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(dataById2.OAECAMNLCID[j]);
				if (dataById3 == null || dataById3.GPDDACIFEMK != 3)
				{
					continue;
				}
				RepeatedField<uint> repeatedField2 = dataById3.JMPIDLEGGNB;
				if (repeatedField2 == null || repeatedField2.Count <= 0)
				{
					continue;
				}
				for (int k = 0; k < repeatedField2.Count; k++)
				{
					if (!dictionary.ContainsKey(repeatedField2[k]))
					{
						dictionary.Add(repeatedField2[k], num);
					}
				}
			}
		}
		return dictionary;
	}

	public void NMEBHGKLIAD(uint PJMBHGEABBN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AFNMDNPOEDC aFNMDNPOEDC = new AFNMDNPOEDC();
		aFNMDNPOEDC.FHIJJKLFAHG = FHIJJKLFAHG;
		aFNMDNPOEDC.ODOOGKNMLHD = PJMBHGEABBN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aFNMDNPOEDC, JJKNCOLEFOO);
	}

	private void GMOFMFHILHG(RepeatedField<uint> CABJKCMOGIN)
	{
		FJKEDHKDPAF.Clear();
		HIEDLMDJGBG.Clear();
		foreach (uint item in CABJKCMOGIN)
		{
			if (!FJKEDHKDPAF.ContainsKey(item) && ILIGCPIFIOC.TryGetValue(item, out var value))
			{
				value.KACLMKODKLH(OOCIJJKLLCI: true);
				FJKEDHKDPAF.set_Item(item, value);
				HIEDLMDJGBG.Add(value);
			}
		}
	}

	public (AODFIJKINIM, AODFIJKINIM) KMGHJBPIEOB(Dictionary<HCOCHLLPMMM, EKLGPJFIFEA> NCDAKEHEDJA)
	{
		return KNAJLLLGNJM(NCDAKEHEDJA.get_Item(HCOCHLLPMMM.SpotOne).KLKCBNIDKIC, NCDAKEHEDJA.get_Item(HCOCHLLPMMM.SpotTwo).KLKCBNIDKIC, NCDAKEHEDJA.get_Item(HCOCHLLPMMM.SpotThree).KLKCBNIDKIC, PICIEEPDBKE.Select((AODFIJKINIM c) => c.ODOOGKNMLHD).ToList());
	}

	public void NODAHOHNCDP()
	{
		IGPGGEIBEBP = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(DOFBDHPABJD);
		LKPKEOCIFAI.EIFHGFHBLIO.ForcePreLoadAll();
		List<uint> list = new List<uint>();
		foreach (ENFFKNKIJEO item in LKPKEOCIFAI.EIFHGFHBLIO.GetList())
		{
			list.Add(item.BJHIGAPDGBP);
		}
		LFPPIPHMDKC = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(OPLLBIHPLLN);
		KCLFJGFHDKM = EJENDMJMANP(7u);
		CILOMMIAMEI cILOMMIAMEI = EJENDMJMANP(8u);
		ECKBJILMEIL = 1f * (float)NHJJHNICMAI / (float)cILOMMIAMEI.CFPDINLKEEA;
		IJCENKPOENA();
		AFIFMJPMNGD(list);
		HIDKPJLPPPC();
	}

	public List<AODFIJKINIM> BCLLNAIKEJM(List<AODFIJKINIM> HLHDOKNLOLL)
	{
		HLHDOKNLOLL.Sort(HLGKNAPFHND);
		return HLHDOKNLOLL;
	}

	public void GFAMICKAMGM()
	{
		GNMGHPKCDCF.Clear();
		GNMGHPKCDCF.Add(LHLFBNEPPLO.Fast, 0u);
		GNMGHPKCDCF.Add(LHLFBNEPPLO.Expensive, 0u);
		GNMGHPKCDCF.Add(LHLFBNEPPLO.NoError, 0u);
		GNMGHPKCDCF.Add(LHLFBNEPPLO.More, 0u);
		GNMGHPKCDCF.Add(LHLFBNEPPLO.AddTime, 0u);
	}

	public bool IDCOADIGHNC(uint CDJFKNFLADM)
	{
		foreach (MHDPLPOODJA value in LODDFGLDPKO.Values)
		{
			if (value.BNJDFMEJPJJ.Contains(CDJFKNFLADM))
			{
				return true;
			}
		}
		return false;
	}

	public int ENLIAALDFCL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!(CBJNHMPKKCN.LCHDHKPOFMB is AMIDPNELMMM aMIDPNELMMM))
		{
			return 0;
		}
		int num = (MJNBNPALKLG(aMIDPNELMMM.IHCHOJFOAAJ) ? 1 : 0);
		if (AIBCIDMFCPK != null && AIBCIDMFCPK.Contains(aMIDPNELMMM.IHCHOJFOAAJ))
		{
			if (num == 1)
			{
				AIBCIDMFCPK.Remove(aMIDPNELMMM.IHCHOJFOAAJ);
			}
			else if (IKFJAMNDNFA(aMIDPNELMMM.IHCHOJFOAAJ))
			{
				AIBCIDMFCPK.Remove(aMIDPNELMMM.IHCHOJFOAAJ);
			}
		}
		return num;
	}

	private void NANICCLEEDG()
	{
		if (CCBLGMFHIHF != null)
		{
			return;
		}
		CCBLGMFHIHF = new Dictionary<uint, KeyValuePair<uint, uint>>();
		BKNFDBDABMM = new Dictionary<uint, uint>();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(HMAOAJGOOEK());
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IGFIANFPBND.GetDataById(dataById.JIIEFKICIIB).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			MCBADPAOMJF dataById2 = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(repeatedField[i]);
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(dataById2.LNOPKIOKCKE).BJHIGAPDGBP;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				LKIGGIKILNI dataById3 = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(repeatedField2[j]);
				List<uint> list = (from s in dataById3.GGEPGFMGEBP.Split(',')
					select uint.Parse(s)).ToList();
				List<uint> list2 = null;
				if (!MFOJJCADFLK.FNGCCMMKDEK(dataById3.LGCMLGGFHCJ))
				{
					list2 = (from s in dataById3.LGCMLGGFHCJ.Split(',')
						select uint.Parse(s)).ToList();
				}
				for (int num = 0; num < list.Count; num++)
				{
					if (!CCBLGMFHIHF.TryGetValue(list.get_Item(num), out var _))
					{
						CCBLGMFHIHF.Add(list.get_Item(num), new KeyValuePair<uint, uint>(repeatedField[i], repeatedField2[j]));
					}
				}
				if (list2 != null)
				{
					for (int num2 = 0; num2 < list2.Count; num2++)
					{
						if (!CCBLGMFHIHF.TryGetValue(list2.get_Item(num2), out var _))
						{
							CCBLGMFHIHF.Add(list2.get_Item(num2), new KeyValuePair<uint, uint>(repeatedField[i], repeatedField2[j]));
						}
					}
				}
				if (!BKNFDBDABMM.TryGetValue(dataById3.OMAPAFHFMIK, out var _))
				{
					BKNFDBDABMM.Add(dataById3.OMAPAFHFMIK, list.get_Item(0));
				}
			}
		}
	}

	public bool MJNBNPALKLG(uint EMIJMJEIPGP)
	{
		//IL_0004: Invalid comparison between I and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((nint)/*Error near IL_0003: Stack underflow*/) <= (nint)/*Error near IL_0003: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)((Array)/*Error near IL_000b: Stack underflow*/).LongLength != 49)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ == /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0013: Invalid branch target*/;
	}

	public int HMDDPKEFFIP(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (DABFMBMLANA)
		{
			return 0;
		}
		if (!MILOPPKPPBJ())
		{
			return 0;
		}
		return 1;
	}

	public int IEOCDOCMKKE(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!(CBJNHMPKKCN.LCHDHKPOFMB is AMIDPNELMMM aMIDPNELMMM))
		{
			return 0;
		}
		int num = (GEJAJHGGJLI(aMIDPNELMMM.IHCHOJFOAAJ) ? 1 : 0);
		if (AIBCIDMFCPK != null && AIBCIDMFCPK.Contains(aMIDPNELMMM.IHCHOJFOAAJ))
		{
			if (num == 1)
			{
				AIBCIDMFCPK.Remove(aMIDPNELMMM.IHCHOJFOAAJ);
			}
			else if (EILOBDBCBDO(aMIDPNELMMM.IHCHOJFOAAJ))
			{
				AIBCIDMFCPK.Remove(aMIDPNELMMM.IHCHOJFOAAJ);
			}
		}
		return num;
	}

	public bool IBJLGPDJCPN()
	{
		if (!DGPCMCMCDEB())
		{
			return Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN("KittyCatRedRoot");
		}
		return true;
	}

	public bool AHAHNAIPLFC(uint IHCHOJFOAAJ)
	{
		KGJMLFKNLBC dataById = LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(IHCHOJFOAAJ);
		switch ((HIOPOCDMPGL)dataById.KBHJLPGODFN)
		{
		case HIOPOCDMPGL.MeetCustomer:
		{
			DJFCCEBALNF fJIEFLGFHPN4 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = dataById.KCPPDJDPNHJ,
				KAMIBMCMPJA = 0u
			};
			return AHAHNAIPLFC(fJIEFLGFHPN4, LJEFIEGMCOD, dataById.HBKAGACFDJP);
		}
		case HIOPOCDMPGL.RevenueMeets:
		{
			DJFCCEBALNF fJIEFLGFHPN3 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = dataById.KCPPDJDPNHJ,
				KAMIBMCMPJA = 0u
			};
			return AHAHNAIPLFC(fJIEFLGFHPN3, KCKALKPGEEP, dataById.HBKAGACFDJP);
		}
		case HIOPOCDMPGL.MakingCoffee:
		{
			DJFCCEBALNF fJIEFLGFHPN2 = new DJFCCEBALNF
			{
				NPCJOAAEEPN = dataById.KCPPDJDPNHJ,
				KAMIBMCMPJA = dataById.NMILCOEHABC
			};
			return AHAHNAIPLFC(fJIEFLGFHPN2, OOOMLDHPOPP, dataById.HBKAGACFDJP);
		}
		case HIOPOCDMPGL.SpecialGuests:
		{
			DJFCCEBALNF fJIEFLGFHPN = new DJFCCEBALNF
			{
				NPCJOAAEEPN = dataById.KCPPDJDPNHJ,
				KAMIBMCMPJA = dataById.NMILCOEHABC
			};
			return AHAHNAIPLFC(fJIEFLGFHPN, DBDNAFDOKHA, dataById.HBKAGACFDJP);
		}
		default:
			return false;
		}
	}

	public void FNJIBOFJBDB(HIOPOCDMPGL OJDJAILLJOA, uint KPMFGFFEPOG, int FPHFPONMKOG)
	{
		FNJIBOFJBDB(OJDJAILLJOA, KPMFGFFEPOG, 0u, FPHFPONMKOG);
	}

	private void HCACLLDKEAD(AOOEGMMGCIC IHIJNGMLPPK)
	{
		if (LODDFGLDPKO.TryGetValue(IHIJNGMLPPK.KJCIKGFCDEP, out var value))
		{
			value.NPOHCEBFPFI(IHIJNGMLPPK.BNJDFMEJPJJ);
		}
		else
		{
			MHDPLPOODJA value2 = new MHDPLPOODJA(IHIJNGMLPPK.KJCIKGFCDEP, IHIJNGMLPPK.BNJDFMEJPJJ);
			LODDFGLDPKO.Add(IHIJNGMLPPK.KJCIKGFCDEP, value2);
		}
		if (IHIJNGMLPPK.KJCIKGFCDEP > MCFLDLLJHEB)
		{
			MCFLDLLJHEB = IHIJNGMLPPK.KJCIKGFCDEP;
		}
	}

	public uint NGJOMOJOHPN()
	{
		List<CILOMMIAMEI> list = LKPKEOCIFAI.IBKDKLEHJFF.GetList();
		int num = DALEDAADLBE();
		uint result = 0u;
		for (int i = 0; i < list.Count; i++)
		{
			CILOMMIAMEI cILOMMIAMEI = list.get_Item(i);
			if (num >= cILOMMIAMEI.OOPCDMFNNIE)
			{
				result = cILOMMIAMEI.BJHIGAPDGBP;
				break;
			}
		}
		return result;
	}

	public (int, int) NMNDJGNEFKB(uint PBCFNHDFBKI)
	{
		return NMNDJGNEFKB(LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(PBCFNHDFBKI));
	}

	public void JOHPFIOFKFG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is uint num && num == 58 && IHIJNGMLPPK.NGKDJOAJPGD is uint oNKDJCNNNMK)
		{
			MOECEDPBAMA(oNKDJCNNNMK);
		}
	}

	public void EFLOHFJNOLG(List<uint> AFJPCAAPBLG)
	{
		GNOBALOBHMI gNOBALOBHMI = new GNOBALOBHMI();
		gNOBALOBHMI.FHIJJKLFAHG = FHIJJKLFAHG;
		foreach (uint item in AFJPCAAPBLG)
		{
			gNOBALOBHMI.MMABGJHKGAM.Add(item);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gNOBALOBHMI);
	}

	public void DJHOCKMOMGC(MapField<uint, JBGOAMOLHIJ> AGJMFDEMKIE)
	{
		FBCEFMFPHIG.Clear();
		KPEFDFHOGCH.Clear();
		KMFENBBOMIJ();
		if (AGJMFDEMKIE == null || AGJMFDEMKIE.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, JBGOAMOLHIJ> item in AGJMFDEMKIE)
		{
			if (item.Value.DHLEFHMCBMG == JBGOAMOLHIJ.LGGDBNDIGHK.IsCollected)
			{
				FBCEFMFPHIG.Add(item.Key, item.Value.MCEDIPDMMJO);
				if (MMHKNELDHOM.TryGetValue(item.Key, out var value))
				{
					switch (value)
					{
					case MPCJNDEBADC.Cat:
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.KBGHGGBPNPB(item.Key));
						break;
					case MPCJNDEBADC.Coffee:
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.IEDOCHAOOFK(item.Key));
						break;
					case MPCJNDEBADC.Guest:
						Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.BIMPPNHBIPG(item.Key));
						break;
					}
				}
			}
			else if (item.Value.DHLEFHMCBMG == JBGOAMOLHIJ.LGGDBNDIGHK.CollectedPhase)
			{
				KPEFDFHOGCH.Add(item.Key, item.Value.FNIKILLBOGN);
			}
		}
		JCEKBLPEAKO();
	}

	public void FJLMANLCDKJ(uint PJMBHGEABBN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LJFOFMDLEGB lJFOFMDLEGB = new LJFOFMDLEGB();
		lJFOFMDLEGB.FHIJJKLFAHG = FHIJJKLFAHG;
		lJFOFMDLEGB.ODOOGKNMLHD = PJMBHGEABBN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lJFOFMDLEGB, JJKNCOLEFOO);
	}

	private void ANDMCKKCOBH(NNEHOJIDDCI IHIJNGMLPPK)
	{
		IEMECGHBOLF(IHIJNGMLPPK.FBCJHFOGPBE);
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnUpdatedStaffsInfo, null, null);
	}

	public int FEIBPEGCMNO(uint DONIJOKCEHD)
	{
		return LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(DONIJOKCEHD).BJHIGAPDGBP.Count;
	}

	public HashSet<uint> JNHBOAHEPIE(int JJDBINEHHEK)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		if (JJDBINEHHEK <= 0)
		{
			return hashSet;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(HMAOAJGOOEK());
		EEFFEJFMIHH dataById2 = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(dataById.KIAHDDCCKFI);
		if (JJDBINEHHEK >= dataById2.BJHIGAPDGBP.Count)
		{
			JJDBINEHHEK = dataById2.BJHIGAPDGBP.Count - 1;
		}
		for (int i = 0; i < JJDBINEHHEK; i++)
		{
			CILOMMIAMEI dataById3 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (dataById3.OAECAMNLCID == null)
			{
				continue;
			}
			int count = dataById3.OAECAMNLCID.Count;
			for (int j = 0; j < count; j++)
			{
				JAJFPFMAKBI dataById4 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(dataById3.OAECAMNLCID[j]);
				if (dataById4 != null && dataById4.GPDDACIFEMK == 3)
				{
					if (dictionary.TryGetValue(dataById4.OGBHEEJGMBK, out var _))
					{
						dictionary.set_Item(dataById4.OGBHEEJGMBK, dataById4.OAECAMNLCID);
					}
					else
					{
						dictionary.Add(dataById4.OGBHEEJGMBK, dataById4.OAECAMNLCID);
					}
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item in dictionary)
		{
			JAJFPFMAKBI dataById5 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item.Value);
			if (dataById5.JMPIDLEGGNB == null)
			{
				continue;
			}
			foreach (uint item2 in dataById5.JMPIDLEGGNB)
			{
				hashSet.Add(item2);
			}
		}
		return hashSet;
	}

	public bool CIOHLCDKADJ(uint NAJIIMOICOE)
	{
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(NAJIIMOICOE);
		if (dataById != null)
		{
			if (LODDFGLDPKO.Count == 0)
			{
				return dataById.CHGBBMFBFFN == 0;
			}
			bool flag = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.BJOBIOMLHOD;
			return (dataById.CHGBBMFBFFN <= HKNHADGECON) & flag;
		}
		return false;
	}

	public List<uint> PJPAFPPGGHG(uint DONIJOKCEHD)
	{
		List<uint> list = new List<uint>();
		OMDLMHGHICJ dataById = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(DONIJOKCEHD);
		if (dataById != null && dataById.BJHIGAPDGBP != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public string HELKEBNONIB(Dictionary<uint, uint> ALNEGKPDFMN)
	{
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in ALNEGKPDFMN)
		{
			JEDEKMJOHBA dataById = LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(item.Key);
			FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(item.Value);
			if (dataById.MJGMHOHPELL == dataById2.NPHIFIMDPEA)
			{
				num += dataById2.MPLHCPEPGOJ;
			}
		}
		foreach (MIACDPAEBHD item2 in LKPKEOCIFAI.JNLHLMKEPJK.GetList())
		{
			if (num >= item2.LLHOLOLDGHL[0] && num <= item2.LLHOLOLDGHL[1])
			{
				return JPKBLHJDOAI.MEKONCAOKFG(item2.LAOALHEMACB);
			}
		}
		return "";
	}

	private int KDPCOILPMOD(AODFIJKINIM ACCGGGPIHAM, AODFIJKINIM FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null)
		{
			return 0;
		}
		if (FMDHHEJLPML == null)
		{
			return 0;
		}
		if (ACCGGGPIHAM.KJHELFHBGBB != FMDHHEJLPML.KJHELFHBGBB)
		{
			if (!ACCGGGPIHAM.KJHELFHBGBB)
			{
				return 1;
			}
			return -1;
		}
		if (ACCGGGPIHAM.PAIJGOBEIGO != FMDHHEJLPML.PAIJGOBEIGO)
		{
			if (!ACCGGGPIHAM.PAIJGOBEIGO)
			{
				return 1;
			}
			return -1;
		}
		if (ACCGGGPIHAM.JMPIDLEGGNB != FMDHHEJLPML.JMPIDLEGGNB)
		{
			if (ACCGGGPIHAM.JMPIDLEGGNB == 0)
			{
				return -1;
			}
			return 1;
		}
		if (ACCGGGPIHAM.NJDMPAIDLJC() && !FMDHHEJLPML.NJDMPAIDLJC())
		{
			return -1;
		}
		if (!ACCGGGPIHAM.NJDMPAIDLJC() && FMDHHEJLPML.NJDMPAIDLJC())
		{
			return 1;
		}
		if (ACCGGGPIHAM.NCDOFJMKNEO.LPJIPKBBGEL != FMDHHEJLPML.NCDOFJMKNEO.LPJIPKBBGEL)
		{
			if (ACCGGGPIHAM.NCDOFJMKNEO.LPJIPKBBGEL <= FMDHHEJLPML.NCDOFJMKNEO.LPJIPKBBGEL)
			{
				return 1;
			}
			return -1;
		}
		if (ACCGGGPIHAM.NCDOFJMKNEO.OBLCBPDOBOI != FMDHHEJLPML.NCDOFJMKNEO.OBLCBPDOBOI)
		{
			if (ACCGGGPIHAM.NCDOFJMKNEO.OBLCBPDOBOI >= FMDHHEJLPML.NCDOFJMKNEO.OBLCBPDOBOI)
			{
				return 1;
			}
			return -1;
		}
		return 1;
	}

	public void KGODNGEIGND()
	{
		ILMDAGGPBPF.Clear();
		LKPKEOCIFAI.FIGPAAHJIEM.ForcePreLoadAll();
		List<LKIGGIKILNI> list = LKPKEOCIFAI.FIGPAAHJIEM.GetList();
		List<uint> list2 = new List<uint>();
		foreach (uint item in LKPKEOCIFAI.IGFIANFPBND.GetDataById(MHKACDHELAI.FIFDALEFCLO).BJHIGAPDGBP)
		{
			if (item <= HKNHADGECON)
			{
				MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(item);
				list2.Add(dataById.LNOPKIOKCKE);
			}
		}
		foreach (LKIGGIKILNI item2 in list)
		{
			bool flag = list2.Contains(item2.LNOPKIOKCKE);
			bool flag2 = Singleton<LMAIIFAKIDH>.Instance.EILOBDBCBDO(item2.OBLCBPDOBOI);
			if ((flag & flag2) && item2.HKBKMKOIBMD != 0)
			{
				ILMDAGGPBPF.Add(item2);
			}
		}
	}

	private void LBOPBCOMMDA(MapField<uint, NMHEDPFIJCD> PFNBGHKFDLP)
	{
		LODDFGLDPKO = PFNBGHKFDLP.ToDictionary((KeyValuePair<uint, NMHEDPFIJCD> x) => x.Key, (KeyValuePair<uint, NMHEDPFIJCD> x) => new MHDPLPOODJA(x.Key, x.Value));
		foreach (KeyValuePair<uint, MHDPLPOODJA> item in LODDFGLDPKO)
		{
			if (item.Key > MCFLDLLJHEB)
			{
				MCFLDLLJHEB = item.Key;
			}
		}
	}

	private void IJCENKPOENA()
	{
		EHBMPLJKJKF = 0;
		GDMBOFLDCGI = 0;
		KMJNMGFELLD = 0;
		LKPKEOCIFAI.EIFHGFHBLIO.ForcePreLoadAll();
		foreach (ENFFKNKIJEO item in LKPKEOCIFAI.EIFHGFHBLIO.GetList())
		{
			if (item.MFMILBNKCPM == 3)
			{
				EHBMPLJKJKF++;
			}
			else if (item.MFMILBNKCPM == 4)
			{
				GDMBOFLDCGI++;
			}
			else if (item.MFMILBNKCPM == 5)
			{
				KMJNMGFELLD++;
			}
		}
	}

	public bool MILOPPKPPBJ()
	{
		return AIBCIDMFCPK.Count == 0;
	}

	public RepeatedField<uint> HEADNLLPICI()
	{
		int num = HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		return LKPKEOCIFAI.IGFIANFPBND.GetDataById(dataById.JIIEFKICIIB).BJHIGAPDGBP;
	}

	private List<uint> JFAHNBEOGHG(uint FKAFGHGIMIM)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(FKAFGHGIMIM);
		if (dataById == null)
		{
			return hashSet.ToList();
		}
		IHHDDCMINMF dataById2 = LKPKEOCIFAI.IGFIANFPBND.GetDataById(dataById.FIFDALEFCLO);
		if (dataById2 == null)
		{
			return hashSet.ToList();
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			MCBADPAOMJF dataById3 = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (dataById3 == null)
			{
				continue;
			}
			uint num = dataById3.LNOPKIOKCKE;
			OMDLMHGHICJ dataById4 = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(num);
			if (dataById4 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById4.BJHIGAPDGBP.Count; j++)
			{
				LKIGGIKILNI dataById5 = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(dataById4.BJHIGAPDGBP[j]);
				if (dataById5 == null)
				{
					continue;
				}
				List<uint> list = (from s in dataById5.GGEPGFMGEBP.Split(',')
					select uint.Parse(s)).ToList();
				List<uint> list2 = null;
				if (!MFOJJCADFLK.FNGCCMMKDEK(dataById5.LGCMLGGFHCJ))
				{
					list2 = (from s in dataById5.LGCMLGGFHCJ.Split(',')
						select uint.Parse(s)).ToList();
				}
				foreach (uint item in list)
				{
					hashSet.Add(item);
				}
				if (list2 == null)
				{
					continue;
				}
				foreach (uint item2 in list2)
				{
					hashSet.Add(item2);
				}
			}
		}
		return hashSet.ToList();
	}

	public HashSet<uint> HDECGBFFKIL(uint PEFADPLBLEE)
	{
		AEAJJFLJEHC();
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(PEFADPLBLEE);
		if (dataById == null || dataById.KFMMBJLBDJC == null || dataById.KFMMBJLBDJC.Count == 0)
		{
			return null;
		}
		GPCKIJHFHJC.TryGetValue(dataById.KFMMBJLBDJC[0], out var value);
		return value;
	}

	public bool EFKHHDEDAMH(LKIGGIKILNI ONGLHHLABHN)
	{
		if (OLHGFAGBACC.ContainsKey(ONGLHHLABHN.OBLCBPDOBOI))
		{
			APBHBAGHJCD aPBHBAGHJCD = OLHGFAGBACC.get_Item(ONGLHHLABHN.OBLCBPDOBOI);
			return EFKHHDEDAMH(aPBHBAGHJCD.JFNDJMMLDHM);
		}
		return false;
	}

	public (int, int) JFNJLFJFAIK()
	{
		int num = PGAANFJIANN();
		CILOMMIAMEI cILOMMIAMEI = GFFPJINGBPH();
		CILOMMIAMEI dataById = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(cILOMMIAMEI.BJHIGAPDGBP + 1, ignoreEmpty: true);
		if (dataById == null)
		{
			return ((int)cILOMMIAMEI.CFPDINLKEEA, (int)cILOMMIAMEI.CFPDINLKEEA);
		}
		return ((int)Mathf.Min(num - cILOMMIAMEI.CFPDINLKEEA, dataById.CFPDINLKEEA - cILOMMIAMEI.CFPDINLKEEA), (int)(dataById.CFPDINLKEEA - cILOMMIAMEI.CFPDINLKEEA));
	}

	public bool KKJLIJBBOLP(uint GFBGIKLPMID)
	{
		if (DHGJDDEGJGC.ContainsKey(GFBGIKLPMID))
		{
			return DHGJDDEGJGC.get_Item(GFBGIKLPMID) <= MOLNMMCGPBO;
		}
		return false;
	}

	public bool LFLIHNMPCOC()
	{
		bool flag = NIKBCHNOEKO() != 0;
		bool flag2 = FPBAJDPLGHD();
		return flag | flag2;
	}

	private void DMBICNJCPDN(POLMJAOJOJC IHIJNGMLPPK)
	{
		LINLNNHCCKG = IHIJNGMLPPK.LNONEEENDCO;
	}

	public void ICJODHEGBGI()
	{
		if (DIMHGELEAPM != null && DIMHGELEAPM.Count > 0)
		{
			return;
		}
		if (EOEKGKJPPNE == null)
		{
			EOEKGKJPPNE = new Dictionary<uint, List<uint>>();
		}
		FHHJNODBGHF = new List<uint>();
		DIMHGELEAPM = new List<APBHBAGHJCD>();
		NICBAOGDKPC dataById = LKPKEOCIFAI.GIEEFBFFNMD.GetDataById(MHKACDHELAI.OCFFOEAMHPL);
		if (dataById == null || dataById.ACKKEJFBADC.Length == 0)
		{
			return;
		}
		foreach (uint item in dataById.ACKKEJFBADC)
		{
			APBHBAGHJCD dataById2 = LKPKEOCIFAI.GCOKLNHBLMP.GetDataById(item);
			if (dataById2 == null)
			{
				continue;
			}
			DIMHGELEAPM.Add(dataById2);
			if (dataById2.OBLCBPDOBOI != null)
			{
				foreach (uint item2 in dataById2.OBLCBPDOBOI)
				{
					FNMBMMLEPIP dataById3 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(item2);
					if (dataById3 != null && (dataById3.NMNNDHHFFIC == 4 || dataById3.NMNNDHHFFIC == 5))
					{
						if (!EOEKGKJPPNE.ContainsKey(item2))
						{
							EOEKGKJPPNE.Add(item2, new List<uint>());
						}
						EOEKGKJPPNE.get_Item(item2).Add(item);
					}
				}
			}
			if (dataById2.IHNJPCIMJAN == 4)
			{
				FHHJNODBGHF.Add(item);
			}
		}
	}

	public void BCFPBHNMAOC()
	{
		LGKCELHIAON();
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.FavorUpdate, FHJJIMDHABJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, JOHPFIOFKFG);
	}

	public int GBEDBMJKOOI()
	{
		List<CILOMMIAMEI> list = LKPKEOCIFAI.IBKDKLEHJFF.GetList();
		int num = DALEDAADLBE();
		int result = 0;
		for (int i = 0; i < list.Count; i++)
		{
			CILOMMIAMEI cILOMMIAMEI = list.get_Item(i);
			if (num < cILOMMIAMEI.OOPCDMFNNIE)
			{
				break;
			}
			result = (int)cILOMMIAMEI.OCIDOHDCKOC;
		}
		return result;
	}

	public int PJGMFLGGNID(int DONIJOKCEHD)
	{
		return DLANFBCDOOB(DONIJOKCEHD, LGOKDIPFCOJ.Cat);
	}

	private void EKHJAPODKMA(GPLNOKFJAPP IHIJNGMLPPK)
	{
		uint pJMBHGEABBN = IHIJNGMLPPK.ODOOGKNMLHD;
		MapField<uint, uint> mJBEIBBKNIN = IHIJNGMLPPK.CDLGLPAMBLK;
		if (MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.LKPGGHGNAOF(pJMBHGEABBN, mJBEIBBKNIN);
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		}
	}

	public bool DCACEPOKFOJ(uint LOFLACBIOLH)
	{
		if (GPBMLPELHHC == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, uint> item in GPBMLPELHHC)
		{
			if (item.Value == LOFLACBIOLH)
			{
				return true;
			}
		}
		return false;
	}

	public void FHJJIMDHABJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.NGKDJOAJPGD != null && IHIJNGMLPPK.PGLIFEADPLM != null)
		{
			uint iHCHOJFOAAJ = (uint)IHIJNGMLPPK.PGLIFEADPLM;
			int num = (int)IHIJNGMLPPK.NGKDJOAJPGD;
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
			if (num2 > 0 || num2 > num)
			{
				JICEBKJMKHE.LMHCDKGOIIN(num, num2);
			}
		}
	}

	private void CEIFIGNEJBC(CELFJGPFJFK BPNAMLNEDMJ)
	{
	}

	public void PFFEJIMKDCM(LHLFBNEPPLO PAICNDDONKG, uint PJMBHGEABBN)
	{
		if (GNMGHPKCDCF.ContainsKey(PAICNDDONKG))
		{
			GNMGHPKCDCF.set_Item(PAICNDDONKG, PJMBHGEABBN);
		}
	}

	public bool CGMBJFIFAAO()
	{
		if (KCLFJGFHDKM == null)
		{
			return false;
		}
		if (FNJNDNCKMBE.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> item in FNJNDNCKMBE)
		{
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item2 in item.Value)
			{
				if (item2.Value.NJDMPAIDLJC())
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<uint> CADDKGINFAP()
	{
		List<uint> list = new List<uint>();
		foreach (uint item in LKPKEOCIFAI.GEPANKBOLHN.GetDataById(3L).KJDGFOJPJCL)
		{
			if (!KKJLIJBBOLP(item))
			{
				continue;
			}
			foreach (uint item2 in LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item).AIPMEHDLOGA)
			{
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public AODFIJKINIM KBAIHFBPCEL(uint PJMBHGEABBN)
	{
		foreach (AODFIJKINIM item in AJONBFPAJNB)
		{
			if (item.ODOOGKNMLHD == PJMBHGEABBN)
			{
				return item;
			}
		}
		return null;
	}

	public int LJJECFHMOJO()
	{
		int num = 0;
		foreach (KeyValuePair<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> item in FNJNDNCKMBE)
		{
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item2 in item.Value)
			{
				if (item2.Value.JDLGPEPNBAJ.ODOOGKNMLHD != 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void KMFENBBOMIJ()
	{
		if (MIOIDGEFNKF)
		{
			return;
		}
		MIOIDGEFNKF = true;
		bool flag = MMHKNELDHOM.Count == 0;
		int num = HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		List<uint> list = FBIBJFEAJGN((int)dataById.OCJHLDHJBDC, LGOKDIPFCOJ.Cat);
		for (int i = 0; i < list.Count; i++)
		{
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.KBGHGGBPNPB(list.get_Item(i)), MIDJKPPPMGL, 0u, BPKBEEDKILM: false, new AMIDPNELMMM
			{
				IHCHOJFOAAJ = list.get_Item(i)
			});
			if (flag)
			{
				MMHKNELDHOM.Add(list.get_Item(i), MPCJNDEBADC.Cat);
			}
		}
		List<uint> list2 = EFLCBICIFBF((int)dataById.OCJHLDHJBDC);
		for (int j = 0; j < list2.Count; j++)
		{
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.BIMPPNHBIPG(list2.get_Item(j)), IEOCDOCMKKE, 0u, BPKBEEDKILM: false, new AMIDPNELMMM
			{
				IHCHOJFOAAJ = list2.get_Item(j)
			});
			if (flag)
			{
				MMHKNELDHOM.Add(list2.get_Item(j), MPCJNDEBADC.Guest);
			}
		}
		List<uint> list3 = JFAHNBEOGHG((uint)num);
		for (int k = 0; k < list3.Count; k++)
		{
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.IEDOCHAOOFK(list3.get_Item(k)), ENLIAALDFCL, 0u, BPKBEEDKILM: false, new AMIDPNELMMM
			{
				IHCHOJFOAAJ = list3.get_Item(k)
			});
			if (flag)
			{
				MMHKNELDHOM.Add(list3.get_Item(k), MPCJNDEBADC.Coffee);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("KittyCatRedRoot/KittyAllCollectionHandbook", HMDDPKEFFIP);
	}

	public void LOJCDBCPOJB(uint MFCLCLGAPAO, List<uint> PFGKIMOHBHB, double LJGOCMJBICO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PEKEBCBCFBB pEKEBCBCFBB = new PEKEBCBCFBB();
		pEKEBCBCFBB.FHIJJKLFAHG = FHIJJKLFAHG;
		uint num = LKPKEOCIFAI.MEMFGCNAAMO.EKMLBGPKBFK;
		uint num2 = LKPKEOCIFAI.MEMFGCNAAMO.KGEPCACAAFB;
		if (MFCLCLGAPAO > num)
		{
			MFCLCLGAPAO = num;
		}
		uint num3 = num2 - NKGGKGGIAEG;
		if (MFCLCLGAPAO > num3)
		{
			MFCLCLGAPAO = num3;
		}
		pEKEBCBCFBB.IJAGBLAGNNJ = MFCLCLGAPAO;
		pEKEBCBCFBB.GINMNHLIDDD.AddRange(PFGKIMOHBHB);
		pEKEBCBCFBB.BAJAODKNKLN = LJGOCMJBICO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pEKEBCBCFBB, JJKNCOLEFOO);
	}

	public void ENNADNIFCMO()
	{
		LKPKEOCIFAI.OODJAOEOPJE.ForcePreLoadAll();
		LGGCHPIPLCF dataById = LKPKEOCIFAI.OEGFBBNHPAB.GetDataById(DEEJIEMKBKB);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			HMNDCNAGNDA.set_Item(item, new MGEBOGFNPFB(item));
		}
		DMONAPAPILJ = HMNDCNAGNDA;
	}

	public (List<MGEBOGFNPFB>, List<MGEBOGFNPFB>, List<MGEBOGFNPFB>) FFFHAEOGGNI(List<MGEBOGFNPFB> JMCOPOKPMNJ, List<MGEBOGFNPFB> CIIBFIBPNHG, List<MGEBOGFNPFB> IMHHGIFPDDB)
	{
		if (BFFPFBCHMJA == null)
		{
			BFFPFBCHMJA = new LAJNNNGBEME();
		}
		return BFFPFBCHMJA.PJBCNLGJFNM(JMCOPOKPMNJ, CIIBFIBPNHG, IMHHGIFPDDB, PICIEEPDBKE.Select((AODFIJKINIM c) => c.ODOOGKNMLHD).ToList());
	}

	public void ALFDIMAPLKL(uint LCHBIFICKIB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CNIFMGPAJHA cNIFMGPAJHA = new CNIFMGPAJHA();
		cNIFMGPAJHA.FHIJJKLFAHG = LCHBIFICKIB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cNIFMGPAJHA, JJKNCOLEFOO);
	}

	public int BDDEALFPDMJ()
	{
		int num = 0;
		List<uint> list = KNELNNIAMPA;
		for (int i = 0; i < list.Count; i++)
		{
			if (IKFJAMNDNFA(list.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	public bool KALALEIPNKB()
	{
		return DABFMBMLANA;
	}

	public bool JKILPLJGNJD(uint PJMBHGEABBN)
	{
		return ALIGDIAJFKA(PJMBHGEABBN);
	}

	public int BNLKNOICNFF()
	{
		List<MIACDPAEBHD> list = LKPKEOCIFAI.JNLHLMKEPJK.GetList();
		long num = NHLAABCLLEL();
		int num2 = -1;
		for (int i = 0; i < list.Count; i++)
		{
			MIACDPAEBHD mIACDPAEBHD = list.get_Item(i);
			if (num >= mIACDPAEBHD.IILPPJKCLIO[0] && num <= mIACDPAEBHD.IILPPJKCLIO[1])
			{
				num2 = (int)mIACDPAEBHD.BJHIGAPDGBP;
				break;
			}
		}
		if (num2 == -1 && num > list.Last().IILPPJKCLIO[0])
		{
			num2 = (int)list.Last().BJHIGAPDGBP;
		}
		return num2;
	}

	public void NBLGANPMABC()
	{
		List<uint> list = new List<uint>();
		int num = HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		List<uint> list2 = FBIBJFEAJGN((int)dataById.OCJHLDHJBDC, LGOKDIPFCOJ.Cat);
		for (int i = 0; i < list2.Count; i++)
		{
			if (IBGFEFJEPMM(list2.get_Item(i)))
			{
				list.Add(list2.get_Item(i));
			}
		}
		List<uint> list3 = EFLCBICIFBF((int)dataById.OCJHLDHJBDC);
		for (int j = 0; j < list3.Count; j++)
		{
			if (GEJAJHGGJLI(list3.get_Item(j)))
			{
				list.Add(list3.get_Item(j));
			}
		}
		List<uint> list4 = KNELNNIAMPA;
		for (int k = 0; k < list4.Count; k++)
		{
			if (MJNBNPALKLG(list4.get_Item(k)))
			{
				list.Add(list4.get_Item(k));
			}
		}
		if (list.Count > 0)
		{
			EFLOHFJNOLG(list);
		}
	}

	public bool IKFJAMNDNFA(uint EMIJMJEIPGP)
	{
		if (FBCEFMFPHIG.TryGetValue(EMIJMJEIPGP, out var _))
		{
			return true;
		}
		return false;
	}

	public bool GEJAJHGGJLI(uint PEFADPLBLEE)
	{
		if (FBCEFMFPHIG.TryGetValue(PEFADPLBLEE, out var value))
		{
			return !value;
		}
		if (EILOBDBCBDO(PEFADPLBLEE))
		{
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(PEFADPLBLEE);
			if (dataById != null)
			{
				if (dataById.NMNNDHHFFIC == 4)
				{
					if (KPEFDFHOGCH.TryGetValue(PEFADPLBLEE, out var value2))
					{
						return value2 switch
						{
							0u => AMPNNABGFFE(PEFADPLBLEE) > 0, 
							1u => AMPNNABGFFE(PEFADPLBLEE) > 1, 
							_ => false, 
						};
					}
					return AMPNNABGFFE(PEFADPLBLEE) > 0;
				}
				if (dataById.NMNNDHHFFIC == 5)
				{
					if (KPEFDFHOGCH.TryGetValue(PEFADPLBLEE, out var value3))
					{
						if (value3 == 0)
						{
							return AMPNNABGFFE(PEFADPLBLEE) > 0;
						}
						return false;
					}
					return AMPNNABGFFE(PEFADPLBLEE) > 0;
				}
			}
		}
		return false;
	}

	public List<uint> EFLCBICIFBF(int DONIJOKCEHD)
	{
		List<uint> list = FBIBJFEAJGN(DONIJOKCEHD, LGOKDIPFCOJ.NormalGuest);
		list.AddRange(FBIBJFEAJGN(DONIJOKCEHD, LGOKDIPFCOJ.RareGuest));
		list.AddRange(FBIBJFEAJGN(DONIJOKCEHD, LGOKDIPFCOJ.SpecialGuest));
		return list;
	}

	public void LOMILNOJAIC()
	{
		int num = HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		List<uint> list = FBIBJFEAJGN((int)dataById.OCJHLDHJBDC, LGOKDIPFCOJ.Cat);
		for (int i = 0; i < list.Count; i++)
		{
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(DIMDDAKHCEB.KBGHGGBPNPB(list.get_Item(i)));
		}
		List<uint> list2 = EFLCBICIFBF((int)dataById.OCJHLDHJBDC);
		for (int j = 0; j < list2.Count; j++)
		{
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(DIMDDAKHCEB.BIMPPNHBIPG(list2.get_Item(j)));
		}
		LKPKEOCIFAI.EIKMPICLICC.ForcePreLoadAll();
		List<uint> list3 = KNELNNIAMPA;
		for (int k = 0; k < list3.Count; k++)
		{
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(DIMDDAKHCEB.IEDOCHAOOFK(list3.get_Item(k)));
		}
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("KittyCatRedRoot/KittyAllCollectionHandbook");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("KittyCatRedRoot");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("KittyCatRedRoot/KittyCatRedHandbook");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("KittyCatRedRoot/KittyCatRedHandbook/KittyOneKeyRewardHandbook");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("KittyCatRedRoot/KittyCatRedHandbook/KittyOneKeyRewardHandbook/KittyCatRedHandbook_Cat");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("KittyCatRedRoot/KittyCatRedHandbook/KittyOneKeyRewardHandbook/KittyCatRedHandbook_Guest");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("KittyCatRedRoot/KittyCatRedHandbook/KittyOneKeyRewardHandbook/KittyCatRedHandbook_Coffee");
		MIOIDGEFNKF = false;
	}

	public void MMLOGCDOLIB()
	{
		uint value = NJLJGIPKOMP.MLKPLLMDONJ();
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_KittyCafe2LimitedPlayRedPoint", (int)value);
		PlayerPrefs.Save();
	}

	public bool HEKFOBNMBGD(uint NAJIIMOICOE)
	{
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(NAJIIMOICOE);
		MHDPLPOODJA value = null;
		if (LODDFGLDPKO.TryGetValue(NAJIIMOICOE, out value))
		{
			foreach (uint item in OEMAIEFKACA(dataById.NNOABMEPPBB))
			{
				if (!value.BNJDFMEJPJJ.Contains(item))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public bool IBGFEFJEPMM(uint PJMBHGEABBN)
	{
		//IL_0004: Invalid comparison between I and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((nint)/*Error near IL_0003: Stack underflow*/) <= (nint)/*Error near IL_0003: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)((Array)/*Error near IL_000b: Stack underflow*/).LongLength != 49)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ == /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0013: Invalid branch target*/;
	}

	public void EIAIOPDOEBN(uint PJMBHGEABBN, List<int> BICHLBNJLDL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	public uint AMEPCGHMHKC(uint GFBGIKLPMID)
	{
		if (FNJNDNCKMBE.TryGetValue(GFBGIKLPMID, out var value))
		{
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item in value)
			{
				if (item.Value.JDLGPEPNBAJ.ODOOGKNMLHD != 0)
				{
					return item.Value.JDLGPEPNBAJ.ODOOGKNMLHD;
				}
			}
		}
		return 0u;
	}

	public void HJNNDKNDLLP()
	{
		CEMOKPHCIGF = false;
		DABFMBMLANA = false;
		FBCEFMFPHIG.Clear();
		KPEFDFHOGCH.Clear();
		LOMILNOJAIC();
	}

	public (AODFIJKINIM, AODFIJKINIM) KNAJLLLGNJM(uint JBOLHKMOEEL, uint KJMPNFGGCKL, uint OFDJCBLBJIL, List<uint> LCMBOHOCHGI = null)
	{
		if (BFFPFBCHMJA == null)
		{
			BFFPFBCHMJA = new LAJNNNGBEME();
		}
		(uint, uint) tuple = BFFPFBCHMJA.HBOHBPEJLMJ(JBOLHKMOEEL, KJMPNFGGCKL, OFDJCBLBJIL, LCMBOHOCHGI);
		uint item = tuple.Item1;
		uint item2 = tuple.Item2;
		AODFIJKINIM item3 = null;
		AODFIJKINIM item4 = null;
		if (item != 0)
		{
			item3 = new AODFIJKINIM(item);
		}
		if (item2 != 0)
		{
			item4 = new AODFIJKINIM(item2);
		}
		return (item3, item4);
	}

	public void GIBINDHGCLH()
	{
		LKPKEOCIFAI.EIKMPICLICC.ForcePreLoadAll();
		NILEDGLPNJB();
		DBGLMIGOBEO();
	}

	private void IKKBMBBFEAL()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		EEFFEJFMIHH dataById = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(OPLLBIHPLLN);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			CILOMMIAMEI dataById2 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(dataById.BJHIGAPDGBP[i]);
			foreach (uint item in dataById2.LKOBCJJMNGH)
			{
				if (!dictionary.ContainsKey(item))
				{
					dictionary.Add(item, dataById2.HBAJGBJBAAD);
				}
				else
				{
					dictionary.set_Item(item, dataById2.HBAJGBJBAAD);
				}
			}
		}
		AJONBFPAJNB.Clear();
		ILIGCPIFIOC.Clear();
		foreach (uint item2 in LKPKEOCIFAI.OKIEKJGFNIO.GetDataById(2L).OMAPAFHFMIK)
		{
			AODFIJKINIM aODFIJKINIM = new AODFIJKINIM(item2);
			if (dictionary.TryGetValue(item2, out var value))
			{
				aODFIJKINIM.POBHIFIJLCD(value);
			}
			if (aODFIJKINIM.NCDOFJMKNEO.OCJHLDHJBDC == OLFLMDKKLEL)
			{
				AJONBFPAJNB.Add(aODFIJKINIM);
				ILIGCPIFIOC.Add(item2, aODFIJKINIM);
			}
		}
	}

	private void OJILBPLHOGJ(PBIIKGHOCHN BPNAMLNEDMJ)
	{
		AFIFMJPMNGD(new List<uint> { BPNAMLNEDMJ.HNNCOJEHLPO });
	}

	public Vector3 DNAPMHGODMK()
	{
		if (GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.WIN)
		{
			return GFInput.mousePosition;
		}
		if (GFInput.touchCount > 0)
		{
			return GFInput.touches[0].position;
		}
		return Vector3.zero;
	}

	public CILOMMIAMEI GFFPJINGBPH(int GOLBJICPKEE = -1)
	{
		int num = PGAANFJIANN();
		if (GOLBJICPKEE > 0)
		{
			num = GOLBJICPKEE;
		}
		LKPKEOCIFAI.IBKDKLEHJFF.ForcePreLoadAll();
		List<CILOMMIAMEI> list = LKPKEOCIFAI.IBKDKLEHJFF.GetList();
		list.Sort((CILOMMIAMEI a, CILOMMIAMEI b) => a.HBAJGBJBAAD.CompareTo(b.HBAJGBJBAAD));
		CILOMMIAMEI result = list.get_Item(0);
		foreach (CILOMMIAMEI item in list)
		{
			if (num < item.CFPDINLKEEA)
			{
				break;
			}
			result = item;
		}
		return result;
	}

	public void JFCKJOFPADJ(uint LCHBIFICKIB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	public int KDLHEGJGMFH()
	{
		return LFPPIPHMDKC.BJHIGAPDGBP.Length;
	}

	public int GEHLIHEGFDH(uint OFHCJKGJBPB)
	{
		float num = 1f;
		if (GNMGHPKCDCF.ContainsKey(LHLFBNEPPLO.Expensive) && GNMGHPKCDCF.get_Item(LHLFBNEPPLO.Expensive) != 0)
		{
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(GNMGHPKCDCF.get_Item(LHLFBNEPPLO.Expensive));
			if (dataById != null)
			{
				float num2 = (float)dataById.MJBGOAHCLND / 100f;
				num += num2;
			}
		}
		return CGEMHMDNGBH.CHFJFDPPDAG((float)OFHCJKGJBPB * num);
	}

	public void EEDNKIEJDAJ()
	{
		ELEKLAMIEFG eLEKLAMIEFG = new ELEKLAMIEFG();
		eLEKLAMIEFG.FHIJJKLFAHG = FHIJJKLFAHG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eLEKLAMIEFG);
	}

	public int DALEDAADLBE()
	{
		return Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(HPNIKAPKPNC(), MDNIILLFDAD: false, 0L);
	}

	public void KKPPDMBEOAF(uint PEFADPLBLEE)
	{
		EFLOHFJNOLG(new List<uint> { PEFADPLBLEE });
	}

	public long NHLAABCLLEL()
	{
		long num = 0L;
		foreach (KeyValuePair<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> item in FNJNDNCKMBE)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item2 in item.Value)
			{
				if (item2.Value.JDLGPEPNBAJ.ODOOGKNMLHD != 0)
				{
					uint num2 = item2.Value.JDLGPEPNBAJ.ODOOGKNMLHD;
					FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(num2);
					if (ICGHIDPAAAD(num2, item2.Value.JDLGPEPNBAJ.JMPIDLEGGNB))
					{
						num += dataById.FEHGECFACHE;
					}
				}
			}
		}
		return num;
	}

	private void PFILGNJEOFJ()
	{
		if (AIBCIDMFCPK == null)
		{
			AIBCIDMFCPK = new HashSet<uint>();
		}
		AIBCIDMFCPK.Clear();
		int num = HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		List<uint> list = FBIBJFEAJGN((int)dataById.OCJHLDHJBDC, LGOKDIPFCOJ.Cat);
		for (int i = 0; i < list.Count; i++)
		{
			AIBCIDMFCPK.Add(list.get_Item(i));
		}
		List<uint> list2 = EFLCBICIFBF((int)dataById.OCJHLDHJBDC);
		for (int j = 0; j < list2.Count; j++)
		{
			AIBCIDMFCPK.Add(list2.get_Item(j));
		}
		List<uint> list3 = JFAHNBEOGHG((uint)num);
		for (int k = 0; k < list3.Count; k++)
		{
			AIBCIDMFCPK.Add(list3.get_Item(k));
		}
	}

	public int MPFLCGONHCP()
	{
		return FJKEDHKDPAF.Count;
	}

	public Dictionary<uint, uint> KPDDCLIDNFG()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, Dictionary<GHEONPMNLGE, NNGBDOIDJFE>> item in FNJNDNCKMBE)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<GHEONPMNLGE, NNGBDOIDJFE> item2 in item.Value)
			{
				if (item2.Value.JDLGPEPNBAJ.ODOOGKNMLHD != 0 && !dictionary.TryGetValue(item2.Value.JDLGPEPNBAJ.JMPIDLEGGNB, out var _))
				{
					dictionary.Add(item2.Value.JDLGPEPNBAJ.JMPIDLEGGNB, item2.Value.JDLGPEPNBAJ.ODOOGKNMLHD);
				}
			}
		}
		return dictionary;
	}

	private void KKEJGILHHLF(LEHGENOLBNH BPNAMLNEDMJ)
	{
	}

	private void OEOFDOHNLIB(uint LJBINOGLNBO)
	{
	}

	public void LMIFIJCNMNP()
	{
		CEMOKPHCIGF = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnFavorPopSetupBarrier, null, null);
	}

	private void GBELDNMLMPF()
	{
		DMONAPAPILJ.Clear();
		ODEIJKJMEFA.Clear();
		foreach (KeyValuePair<uint, int> item in Singleton<EEDEOLNDCFF>.Instance.ELBPONJNNOP(LGKMAACCKOO.NormalItem))
		{
			uint key = item.Key;
			BCEIKPOGAMP dataById = LKPKEOCIFAI.OODJAOEOPJE.GetDataById(key, ignoreEmpty: true);
			if (dataById != null)
			{
				MGEBOGFNPFB mGEBOGFNPFB = new MGEBOGFNPFB(key);
				DMONAPAPILJ.set_Item(key, mGEBOGFNPFB);
				if (!ODEIJKJMEFA.ContainsKey((HCOCHLLPMMM)dataById.BBAEMGFFILK))
				{
					ODEIJKJMEFA.set_Item((HCOCHLLPMMM)dataById.BBAEMGFFILK, new List<MGEBOGFNPFB>());
				}
				ODEIJKJMEFA.get_Item((HCOCHLLPMMM)dataById.BBAEMGFFILK).Add(mGEBOGFNPFB);
			}
		}
	}

	public void LGKCELHIAON()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KPPFMIONELJ>(AFKDMDMGOAJ.MsgScKittyCafe2Info, OGIEDEHHKAN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OCBHHDEGNNI>(AFKDMDMGOAJ.MsgScKittyCafe2UnlockCat, OPCEAFNNKJD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NNEHOJIDDCI>(AFKDMDMGOAJ.MsgScKittyCafe2SetStaff, ANDMCKKCOBH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OEHEMHELDOO>(AFKDMDMGOAJ.MsgScKittyCafe2CollectionReward, JCBBHFBCGEC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AOOEGMMGCIC>(AFKDMDMGOAJ.MsgScKittyCafe2SettleLevel, HCACLLDKEAD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CGPPIOMKFFM>(AFKDMDMGOAJ.MsgScKittyCafe2Upgrade, MMOIHOBMDBF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<POLMJAOJOJC>(AFKDMDMGOAJ.MsgScKittyCafe2DailyEarningsUpdate, DMBICNJCPDN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GPLNOKFJAPP>(AFKDMDMGOAJ.MsgScKittyCafe2InterfaceWithCat, EKHJAPODKMA);
	}

	public int HMAOAJGOOEK()
	{
		return (int)DOFBDHPABJD;
	}

	private void IEMECGHBOLF(MapField<uint, uint> GPNHGGLCHAC)
	{
		OEONGJOOKEB = GPNHGGLCHAC;
		foreach (KeyValuePair<uint, AODFIJKINIM> item in FJKEDHKDPAF)
		{
			item.Value.BIPAMPJBFKO(0u);
		}
		FNJNDNCKMBE.Clear();
		GPBMLPELHHC.Clear();
		for (int i = 1; i < 6; i++)
		{
			PFFEJIMKDCM((LHLFBNEPPLO)i, 0u);
		}
		if (GPNHGGLCHAC == null || GPNHGGLCHAC.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item2 in GPNHGGLCHAC)
		{
			uint key = item2.Key;
			uint value = item2.Value;
			if (FJKEDHKDPAF.TryGetValue(value, out var value2))
			{
				value2.BIPAMPJBFKO(key);
			}
			JEDEKMJOHBA dataById = LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(key);
			if (dataById.MJGMHOHPELL != 6)
			{
				if (value2.NCDOFJMKNEO.NPHIFIMDPEA == dataById.MJGMHOHPELL)
				{
					PFFEJIMKDCM((LHLFBNEPPLO)dataById.MJGMHOHPELL, value);
				}
			}
			else
			{
				GPBMLPELHHC.Add(dataById.AIPMEHDLOGA, value);
			}
			if (value2 == null)
			{
				continue;
			}
			foreach (uint item3 in LKPKEOCIFAI.GEPANKBOLHN.GetDataById(3L).KJDGFOJPJCL)
			{
				JAJFPFMAKBI dataById2 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item3);
				if (dataById2 != null && dataById2.AIPMEHDLOGA.Contains(key))
				{
					GHEONPMNLGE gHEONPMNLGE = (GHEONPMNLGE)(dataById2.AIPMEHDLOGA.IndexOf(key) + 1);
					if (!FNJNDNCKMBE.ContainsKey(dataById2.MEADJEFAKLH))
					{
						Dictionary<GHEONPMNLGE, NNGBDOIDJFE> value3 = new Dictionary<GHEONPMNLGE, NNGBDOIDJFE>
						{
							[GHEONPMNLGE.SpotOne] = new NNGBDOIDJFE(GHEONPMNLGE.SpotOne, new AODFIJKINIM(0u)),
							[GHEONPMNLGE.SpotTwo] = new NNGBDOIDJFE(GHEONPMNLGE.SpotTwo, new AODFIJKINIM(0u)),
							[GHEONPMNLGE.SpotThree] = new NNGBDOIDJFE(GHEONPMNLGE.SpotThree, new AODFIJKINIM(0u))
						};
						FNJNDNCKMBE.Add(dataById2.MEADJEFAKLH, value3);
					}
					FNJNDNCKMBE.get_Item(dataById2.MEADJEFAKLH).set_Item(gHEONPMNLGE, new NNGBDOIDJFE(gHEONPMNLGE, value2));
					break;
				}
			}
		}
	}

	public List<MGEBOGFNPFB> BCFOHHJOMFI(List<MGEBOGFNPFB> NIPDKEICEBJ)
	{
		NIPDKEICEBJ.Sort(JJNLFOGPLCK);
		return NIPDKEICEBJ;
	}

	public void LMFPNEILDJF(uint PJMBHGEABBN)
	{
		EFLOHFJNOLG(new List<uint> { PJMBHGEABBN });
	}

	public void CPABKIPFJMH(uint NAJIIMOICOE)
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MHPEFIHCPBJ(NAJIIMOICOE);
	}

	public void KMFOKOLKOFN()
	{
		DHGJDDEGJGC.Clear();
		EEFFEJFMIHH dataById = LKPKEOCIFAI.PKPEJKLBEAH.GetDataById(OPLLBIHPLLN);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			CILOMMIAMEI dataById2 = LKPKEOCIFAI.IBKDKLEHJFF.GetDataById(dataById.BJHIGAPDGBP[i]);
			foreach (uint item in dataById2.OAECAMNLCID)
			{
				if (!DHGJDDEGJGC.ContainsKey(item))
				{
					DHGJDDEGJGC.Add(item, dataById2.HBAJGBJBAAD);
				}
				else
				{
					DHGJDDEGJGC.set_Item(item, dataById2.HBAJGBJBAAD);
				}
			}
		}
	}

	private void DBGLMIGOBEO()
	{
		PFILGNJEOFJ();
	}
}
