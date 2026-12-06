using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKGIEMBCHEC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum PIIDNDELIIM
	{
		None = 0,
		Barrack = 12000,
		Gacha = 13000,
		Store = 16000,
		RecentActivity = 29202,
		Quest = 24000,
		Activity = 30001,
		BattlePass = 29101
	}

	[CompilerGenerated]
	private sealed class CAMOMLONDLD
	{
		public OLNBBCAONFF anniversaryData;

		public CAMOMLONDLD()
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

		internal void HDPDMGDJHKG(GameObject o)
		{
			if (anniversaryData.IHCHOJFOAAJ == LMJGNPFOAGK.OEILEEOHFNO)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary1stWelfarePanel);
			}
			else if (anniversaryData.IHCHOJFOAAJ == LNDFCONBBBG.OEILEEOHFNO)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISummerActivityWelfarePanel);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary1stWelfarePanel);
			}
		}
	}

	[CompilerGenerated]
	private sealed class PCNNPFCBFGK
	{
		public DFKIFNDGCDC data;

		internal void OGACFIBDHML()
		{
			FOLJPFNDEHN.PIMPIFPGGPL(data.BJHIGAPDGBP);
		}

		public PCNNPFCBFGK()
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

	private Dictionary<PIIDNDELIIM, HKOLINKKINI.BKJICKJCNKP> HABOAPFCCHG = new Dictionary<PIIDNDELIIM, HKOLINKKINI.BKJICKJCNKP>();

	private HNDCIJOKNLO PBAGKEBFMAK;

	private List<HNDCIJOKNLO> IAOGBNIGIPB = new List<HNDCIJOKNLO>();

	private float HMLCNEAJDIL;

	private LuaBindingNew EBPOFLJGDIC;

	private SlideShowHelper BLDHJOPOFMJ;

	private GFButton HIAEMOEPHJE;

	private RectTransform PEKIDMFIGKJ;

	private RectTransform OJKAONPCBKH;

	private GFButton AJCBFBCFCLP;

	private RectTransform BIOOFIHHDAG;

	private RectTransform ENOCCJNCOLM;

	private ScrollListChild LLKJNOPPFOK;

	private GFButton NKHNPMICCPK;

	private RectTransform MAPPKGKABIM;

	private RectTransform FONHEHCLNDE;

	private RectTransform DDKJEHBNIIB;

	private RectTransform KKJIBJOEPIH;

	private GFButton BPECPAOBGOO;

	private Image JBDJLPCFLOH;

	private RectTransform ICOFFOMJJIH;

	private Text GAPBBEOBNKF;

	private Text CDOMPHMGAAG;

	private RectTransform JCIOEJNLNGP;

	private GFButton HOCFEBPOJPG;

	private Text ONIMHJEFGNM;

	private Text DDFCCBFNALL;

	private GFButton MEHPGBLHOLI;

	private GFButton MKMGBEOKPMM;

	private RoundedMask JKAFMAADCHN;

	private Animator MCMKKMPKEJP;

	private RectTransform NDOADDKAIAC;

	private RectTransform MLCBKDKPHDD;

	private RectTransform NKJOKDKCHFN;

	private GFButton CONDAPFJGBH;

	private Image EFBMDANIADG;

	private RectTransform BJDJACNDEKD;

	private RectTransform KHMAEKCFCIB;

	private Text NKJIBEEEMIG;

	private Component BBLFMGADNJE;

	private RectTransform FHPJDPCGBPF;

	private Animator JAEJODLONPH;

	private GFButton POINKOBDMOF;

	private GFButton BFNNLKCMBJO;

	private GFButton LPMIAIHPGEK;

	private GFButton FFEOGGOPAIE;

	private GFButton PICBKACNHMA;

	private GFButton MCMJCFGFILD;

	private GFButton IGKOBBOHIHI;

	private RectTransform HMFCJOEIOIM;

	private RectTransform IEIOEJKOGLF;

	private GFButton IAJPECLMKHL;

	private Text GNGICBNMBFJ;

	private Image AFPALGBLJOH;

	private Animator CNNKNBPAGEB;

	private RectTransform DJEEBKCOKCB;

	private ScrollListChild JDKDPGPBBDI;

	private ScrollListChild IFPEEKIAIJG;

	private RectTransform NKMKNMMLGIM;

	private GFButton FCDHGECFIPH;

	private Text HGAKPMNPOBJ;

	private RectTransform IJDGNDKPHDC;

	private RectTransform DEMMKJJBEFP;

	private RectTransform EMNKHHKHDEM;

	private RectTransform CLEMNPBCLPK;

	private GFButton BCPIINIOIKJ;

	private void EAIELJDFLDI()
	{
		if (HABOAPFCCHG.ContainsKey(PIIDNDELIIM.Gacha) && HABOAPFCCHG.get_Item(PIIDNDELIIM.Gacha).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(PIIDNDELIIM.Gacha).CMKFLNLEABM).onClick = BBBBEAHBMJA;
		}
		if (HABOAPFCCHG.ContainsKey(PIIDNDELIIM.Quest) && HABOAPFCCHG.get_Item(PIIDNDELIIM.Quest).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(PIIDNDELIIM.Quest).CMKFLNLEABM).onClick = HCJCOIILOKM;
		}
		if (HABOAPFCCHG.ContainsKey(PIIDNDELIIM.Barrack) && HABOAPFCCHG.get_Item(PIIDNDELIIM.Barrack).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(PIIDNDELIIM.Barrack).CMKFLNLEABM).onClick = CKIMPKPABEG;
		}
		if (HABOAPFCCHG.ContainsKey(PIIDNDELIIM.Store) && HABOAPFCCHG.get_Item(PIIDNDELIIM.Store).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(PIIDNDELIIM.Store).CMKFLNLEABM).onClick = KLFPMFPDMBC;
		}
		if (HABOAPFCCHG.ContainsKey(PIIDNDELIIM.RecentActivity) && HABOAPFCCHG.get_Item(PIIDNDELIIM.RecentActivity).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(PIIDNDELIIM.RecentActivity).CMKFLNLEABM).onClick = JKJCLDFBNLI;
		}
		MHCKECCEIAH.DCCGIKDBLPO(HOCFEBPOJPG).onClick = ANMKCGKAPGF;
	}

	private void NPPFGIFIKMD()
	{
		if (Singleton<MKEEOCNKMMM>.Instance.CPFDFBDLDFF() && !Singleton<MKEEOCNKMMM>.Instance.MOFJEIECGMD())
		{
			EMNKHHKHDEM.gameObject.SetActive(value: true);
			CLEMNPBCLPK.gameObject.SetActive(Singleton<MKEEOCNKMMM>.Instance.FIHBBJAHPIM(0u) != 0);
			MHCKECCEIAH.DCCGIKDBLPO(BCPIINIOIKJ).onClick = (GameObject o) =>
			{
				Singleton<MKEEOCNKMMM>.Instance.HGDNLAJCGPG();
			};
		}
	}

	private bool GNEBJJHAHIN()
	{
		((int[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 7;
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private bool DIPJMGBMHBI()
	{
		if (JDLLJDHMMGE())
		{
			return true;
		}
		if (Singleton<KILGDGPEMBF>.Instance.PCIKJIPJHFM(4u))
		{
			return true;
		}
		if (Singleton<KILGDGPEMBF>.Instance.LGKGBIEGBOA())
		{
			return true;
		}
		if (Singleton<BPFIACAHPME>.Instance.MAIFJPCNBGP() != 0)
		{
			return true;
		}
		if (FMEBAMIBCNF.MAIFJPCNBGP() > 0)
		{
			return true;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.IANNGGPILMD() != 0)
		{
			return true;
		}
		if (Singleton<EEDEOLNDCFF>.Instance.EMPEKMKALPI() + Singleton<EEDEOLNDCFF>.Instance.CNLLMEHHMLG() != 0)
		{
			return true;
		}
		if (Singleton<JPNCPBHPNLA>.Instance.ENOECEGAJLJ() > 0)
		{
			return true;
		}
		if (Singleton<DMDCDBLCFBL>.Instance.MIDOAJNHGCC() > 0)
		{
			return true;
		}
		if (Singleton<LCHCJLPEHJI>.Instance.CDCOLGGJPLI())
		{
			return true;
		}
		if (Singleton<AFAFONNFOPA>.Instance.FIPOEBEAPNJ() > 0)
		{
			return true;
		}
		if (Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN("Main/Activity"))
		{
			return true;
		}
		if (Singleton<EAEEOLAIHFF>.Instance.IKBDBMMDGGO(OLPOAGEFGMA.All))
		{
			return true;
		}
		if (Singleton<OILGONAIODM>.Instance.DJLHEKJOBGI() > 0)
		{
			return true;
		}
		return false;
	}

	public JKGIEMBCHEC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		IFGEENAEJBN = false;
		NGHOELNANMG = true;
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, EHGDNHLENON);
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, EHGDNHLENON);
	}

	private CLGELBDAINI IFFHGPEIJDB()
	{
		return Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as CLGELBDAINI;
	}

	private void IAEPIBHGFFG()
	{
		CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE oDAKJEIPEDE = Singleton<FKFBKLPKHDB>.Instance.ECHEPHFKBFB;
		if (oDAKJEIPEDE != null)
		{
			JDKDPGPBBDI.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			if (PBAGKEBFMAK == null)
			{
				PBAGKEBFMAK = new HNDCIJOKNLO(JDKDPGPBBDI.GHHMGPGKEBD());
			}
			DFKIFNDGCDC dataById = LKPKEOCIFAI.CPHPFDMEIKK.GetDataById(oDAKJEIPEDE.GAGFDKCIFKI);
			MPEBGEKJGEO(PBAGKEBFMAK, dataById);
		}
		else
		{
			JDKDPGPBBDI.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		List<CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE> list = Singleton<FKFBKLPKHDB>.Instance.KGEFKLPMOOD;
		if (list.Count != 0)
		{
			IFPEEKIAIJG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			for (int i = 0; i < IAOGBNIGIPB.Count; i++)
			{
				IAOGBNIGIPB.get_Item(i).IIOABMACGMK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
			for (int j = 0; j < list.Count; j++)
			{
				DFKIFNDGCDC dataById2 = LKPKEOCIFAI.CPHPFDMEIKK.GetDataById(list.get_Item(j).GAGFDKCIFKI);
				if (j >= IAOGBNIGIPB.Count)
				{
					HNDCIJOKNLO item = new HNDCIJOKNLO(IFPEEKIAIJG.GHHMGPGKEBD());
					IAOGBNIGIPB.Add(item);
				}
				MPEBGEKJGEO(IAOGBNIGIPB.get_Item(j), dataById2);
				IAOGBNIGIPB.get_Item(j).IIOABMACGMK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
		}
		else
		{
			IFPEEKIAIJG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
	}

	private void EHGDNHLENON(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		foreach (KeyValuePair<PIIDNDELIIM, HKOLINKKINI.BKJICKJCNKP> item in HABOAPFCCHG)
		{
			if (item.Value is HKOLINKKINI.BIIIKKLHMCG bIIIKKLHMCG)
			{
				bool value = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIIIKKLHMCG.DMIOBCMDCGG);
				if (bIIIKKLHMCG.HOBEMOAPPDO != null)
				{
					bIIIKKLHMCG.HOBEMOAPPDO.SetBool("Unlock", value);
				}
			}
			else if (item.Value is HKOLINKKINI.EFAPKBFODAB eFAPKBFODAB)
			{
				eFAPKBFODAB.FFCPKNEIDJI();
			}
		}
	}

	private void CKIMPKPABEG(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(12000))
		{
			return;
		}
		KOLLBCBJPCF?.BMEMGGNDHLN();
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.GJFOIOJJPLG) && PGCDLFJOLEL.OOCOIBFDPPE("WatchedBarrackFirstAvg") != 1)
			{
				JMONJFCHFJH jMONJFCHFJH = KECMOMBLHJL.CJCFMJDCPML((uint)LKPKEOCIFAI.HJEOEEHIBHG.GJFOIOJJPLG, (Action a, bool b) =>
				{
					PGCDLFJOLEL.JLMFMPLFJFL("WatchedBarrackFirstAvg", 1);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(1304, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true, CEHPAIFMFEJ: false, null, DJENJBHGKFH: false, () =>
					{
						_ = 5;
						/*Error near IL_0001: Unknown opcode: 0xE2*/;
					});
				});
				if (jMONJFCHFJH != null && jMONJFCHFJH is NJAHFIIIBEB.CEEEABDKJKP cEEEABDKJKP)
				{
					cEEEABDKJKP.LANABCFKEAD((JMONJFCHFJH i, object o) =>
					{
						_ = 5;
						/*Error near IL_0001: Unknown opcode: 0xE2*/;
					});
				}
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(1304, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: false);
			}
		});
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override float GOHGCLHMAKJ()
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG == 548 || Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG == 549)
		{
			return 0.01f;
		}
		return 0f;
	}

	private void IEPCCPNBOEH()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool activeSelf = NKMKNMMLGIM.gameObject.activeSelf;
		bool flag = false;
		using (List<OLNBBCAONFF>.Enumerator enumerator = LKPKEOCIFAI.EGDBLNPADIB.GetList().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CAMOMLONDLD CS_0024_003C_003E8__locals8 = new CAMOMLONDLD();
				CS_0024_003C_003E8__locals8.anniversaryData = enumerator.Current;
				flag = num < CS_0024_003C_003E8__locals8.anniversaryData.EIDLLAIHCCC && num >= CS_0024_003C_003E8__locals8.anniversaryData.ACFFDNHHDGH;
				if (!flag)
				{
					continue;
				}
				IJDGNDKPHDC.gameObject.KLCJCELOAKB(Singleton<AGGGDPHMFMI>.Instance.BNBPICGOBLD(CS_0024_003C_003E8__locals8.anniversaryData.IHCHOJFOAAJ));
				HGAKPMNPOBJ.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals8.anniversaryData.LOFOELMBDBM);
				if (DEMMKJJBEFP.childCount == 0)
				{
					string oICLNGFHCKK = ((CS_0024_003C_003E8__locals8.anniversaryData.IHCHOJFOAAJ != LNDFCONBBBG.OEILEEOHFNO) ? "_UI/CommandCenter/Welfare/CommandCenterActivityWelfareItem_Anniversary1st.prefab" : "_UI/CommandCenter/Welfare/CommandCenterActivityWelfareItem_SummerActivity.prefab");
					_ = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(oICLNGFHCKK, DEMMKJJBEFP).transform;
				}
				MHCKECCEIAH.DCCGIKDBLPO(FCDHGECFIPH).onClick = (GameObject o) =>
				{
					if (CS_0024_003C_003E8__locals8.anniversaryData.IHCHOJFOAAJ == LMJGNPFOAGK.OEILEEOHFNO)
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary1stWelfarePanel);
					}
					else if (CS_0024_003C_003E8__locals8.anniversaryData.IHCHOJFOAAJ == LNDFCONBBBG.OEILEEOHFNO)
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISummerActivityWelfarePanel);
					}
					else
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary1stWelfarePanel);
					}
				};
				break;
			}
		}
		if (flag != activeSelf)
		{
			NKMKNMMLGIM.gameObject.KLCJCELOAKB(flag);
		}
	}

	private void BBBBEAHBMJA(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(13000))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaMainPanel, true);
			});
		}
	}

	protected override void FAGHHFMMNLH()
	{
		LoggerHelper.Info("C#主界面");
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		INFPBDCBPIO();
		CCALGJMEPBM(NMBFAHLNFFF: false);
		EAIELJDFLDI();
		PEFEECLIDJG();
		if (GNEBJJHAHIN())
		{
			MCMKKMPKEJP.ResetTrigger("FadeOut");
			MCMKKMPKEJP.SetTrigger("FadeIn");
		}
		FNHOIPPPNIL();
		OMOHLHHKHIM();
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
	}

	private void MHMAGHHILGG()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Store))
		{
			BJDJACNDEKD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			KHMAEKCFCIB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			return;
		}
		string MLIFPOFBLAD = string.Empty;
		if (Singleton<OILGONAIODM>.Instance.DHBDIEIPALD(out MLIFPOFBLAD, out var _))
		{
			BJDJACNDEKD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			KHMAEKCFCIB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			NKJIBEEEMIG.text = MLIFPOFBLAD;
		}
		else
		{
			bool jMIBAFKJDJF = Singleton<OILGONAIODM>.Instance.MGFJMHPDCBL(out var _);
			BJDJACNDEKD.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
			KHMAEKCFCIB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
	}

	private void CCALGJMEPBM(bool NMBFAHLNFFF)
	{
		HMFCJOEIOIM.gameObject.KLCJCELOAKB(NMBFAHLNFFF);
	}

	private void HCJCOIILOKM(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(24000))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIQuestPanel);
			});
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Time.time - HMLCNEAJDIL >= 1f)
		{
			HMLCNEAJDIL = Time.time;
			KIFGCGBJCNI();
			CDCNNFAABNH();
			MHMAGHHILGG();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ICOENNOMDPO();
		APEBAJJAIOO();
	}

	private bool JDLLJDHMMGE()
	{
		bool flag = false;
		List<AAINJJBBNDM> list = HOMJKCMHFCE.PNJEHNMBAKO();
		for (int i = 0; i < list.Count; i++)
		{
			flag = flag || Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(list.get_Item(i).IHCHOJFOAAJ) != 0;
		}
		bool flag2 = Singleton<KILGDGPEMBF>.Instance.ANIMFDKLFLF() || Singleton<KILGDGPEMBF>.Instance.HCFDCLNFDFI() || Singleton<KILGDGPEMBF>.Instance.GPGELEJNFHM() || Singleton<KILGDGPEMBF>.Instance.PDGBNAGGECM();
		return flag | flag2;
	}

	private void KIFGCGBJCNI()
	{
		int lGBKMADJNPD = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(101u, MDNIILLFDAD: false, 0L);
		ONIMHJEFGNM.text = MHCKECCEIAH.DCGHMCOFJIE(lGBKMADJNPD, 6) + "/" + MHCKECCEIAH.DCGHMCOFJIE(BNGMAKOMKFF.NJCMLCPDGMK(101u), 6);
		DDFCCBFNALL.text = MHCKECCEIAH.DCGHMCOFJIE(Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(1u, MDNIILLFDAD: false, 0L), 6);
	}

	private void OMOHLHHKHIM()
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.ShowCommandGMButton))
		{
			UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("GameCommand/Btn_GMCommandEnter.prefab", MOAEJIFDJCF: false), DDKJEHBNIIB);
		}
	}

	private void EJDFMGKIFPI()
	{
		DALANANJKPD dALANANJKPD = Singleton<LCHCJLPEHJI>.Instance.OEDPLAPDJAL();
		IEIOEJKOGLF.gameObject.KLCJCELOAKB(dALANANJKPD != null && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.RecentActivity));
		if (dALANANJKPD != null)
		{
			DJEEBKCOKCB.gameObject.KLCJCELOAKB(Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(dALANANJKPD.BJHIGAPDGBP, 0u));
			GNGICBNMBFJ.text = dALANANJKPD.MOLMKCBPIAH.EFBNCCHMFCE;
			Sprite sprite = APCFNMEIDEM.ELMBHNGLMGJ("CommandCenter/" + dALANANJKPD.BOGEJNHEPIK);
			if (sprite != null)
			{
				AFPALGBLJOH.sprite = sprite;
			}
			List<BGLPIEGMLGM> list = LKPKEOCIFAI.FPNGIGMFBFG.GetList();
			if (list == null)
			{
				LoggerHelper.Error("[新手任务] GuideQuestPhase新手任务表为空或者读不到！！");
				return;
			}
			uint num = list.get_Item(list.Count - 1).IHCHOJFOAAJ;
			int num2 = Singleton<MGPGAIFINMN>.Instance.EFBAKFBEODP();
			BPECPAOBGOO.gameObject.KLCJCELOAKB(num != num2);
		}
	}

	private void ICOENNOMDPO()
	{
		EJDFMGKIFPI();
		IEPCCPNBOEH();
		IAEPIBHGFFG();
		NPPFGIFIKMD();
	}

	private void CDCNNFAABNH()
	{
		foreach (KeyValuePair<PIIDNDELIIM, HKOLINKKINI.BKJICKJCNKP> item in HABOAPFCCHG)
		{
			if (item.Value is HKOLINKKINI.BIIIKKLHMCG bIIIKKLHMCG)
			{
				bIIIKKLHMCG.HEDIGFCNGPL();
			}
		}
	}

	private unsafe void JKJCLDFBNLI(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29202))
		{
			return;
		}
		KOLLBCBJPCF?.BMEMGGNDHLN();
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			if ((nint)/*Error near IL_0004: Stack underflow*/ != (nint)5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (Unsafe.Read<object>((void*)(nint)/*Error near IL_0007: Stack underflow*/) == null)
			{
				/*Error: Invalid branch target*/;
			}
			((IntPtr[])/*Error near IL_0010: Stack underflow*/)[1529160738] = (IntPtr)/*Error near IL_000e: ldarg 2 (out-of-bounds)*/;
			if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0013: Read out of bounds.*/;
		});
	}

	private void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		IFFHGPEIJDB()?.DKJLAHHEPNA(IMBDBDFDNLH);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BLDHJOPOFMJ = EBPOFLJGDIC.GMBACJEEACH<SlideShowHelper>("mSlideShowHelper_BannerList");
		HIAEMOEPHJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpSimCombat");
		PEKIDMFIGKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BattleRedPoint");
		OJKAONPCBKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SimCombat");
		AJCBFBCFCLP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BgChange");
		BIOOFIHHDAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Indicator");
		ENOCCJNCOLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		NKHNPMICCPK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hud");
		MAPPKGKABIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Currency");
		FONHEHCLNDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HudRedPoint");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		KKJIBJOEPIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChangeRedPoint");
		BPECPAOBGOO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NewTask");
		JBDJLPCFLOH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PhaseReward");
		ICOFFOMJJIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewTaskRedPoint");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		CDOMPHMGAAG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UID");
		JCIOEJNLNGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SettingsRedPoint");
		HOCFEBPOJPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Settings");
		ONIMHJEFGNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StaminaNum");
		DDFCCBFNALL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GemNum");
		MEHPGBLHOLI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Gem");
		MKMGBEOKPMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Stamina");
		JKAFMAADCHN = EBPOFLJGDIC.GMBACJEEACH<RoundedMask>("mMask_Banner");
		MCMKKMPKEJP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Hud");
		NDOADDKAIAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRightBottom");
		MLCBKDKPHDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_GrpBp");
		NKJOKDKCHFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_GrpActivity");
		CONDAPFJGBH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PuppyTips");
		EFBMDANIADG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PuppyTipsIcon");
		BJDJACNDEKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShopNew");
		KHMAEKCFCIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShopTime");
		NKJIBEEEMIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShopTime");
		BBLFMGADNJE = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_LineBp");
		FHPJDPCGBPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LineActivity");
		JAEJODLONPH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_HudTips");
		POINKOBDMOF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArchivesCenter");
		BFNNLKCMBJO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Repository");
		LPMIAIHPGEK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Post");
		FFEOGGOPAIE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CheckIn");
		PICBKACNHMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Mail");
		MCMJCFGFILD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chat");
		IGKOBBOHIHI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSpeak");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		IEIOEJKOGLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RecentActivity");
		IAJPECLMKHL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RecentActivity");
		GNGICBNMBFJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RecentActivity");
		AFPALGBLJOH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RecentActivity");
		CNNKNBPAGEB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_NewTask");
		DJEEBKCOKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RecentActivityRP");
		JDKDPGPBBDI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_GrpBirthday");
		IFPEEKIAIJG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_GrpFestival");
		NKMKNMMLGIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Anniversary1st");
		FCDHGECFIPH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Anniversary1st");
		HGAKPMNPOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Anniversary1st");
		IJDGNDKPHDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Anniversary1stRP");
		DEMMKJJBEFP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WelfareGrpAvatar");
		EMNKHHKHDEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Regress");
		CLEMNPBCLPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RegressRP");
		BCPIINIOIKJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Regress");
	}

	private void MPEBGEKJGEO(HNDCIJOKNLO OIAPNLFMIFI, DFKIFNDGCDC DMLAAAJAFLL)
	{
		PCNNPFCBFGK CS_0024_003C_003E8__locals4 = new PCNNPFCBFGK();
		CS_0024_003C_003E8__locals4.data = DMLAAAJAFLL;
		if (CS_0024_003C_003E8__locals4.data != null)
		{
			OIAPNLFMIFI.OGGCIBGBFGL(JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals4.data.MOLMKCBPIAH));
			OIAPNLFMIFI.GOFECCKNCBK(() =>
			{
				FOLJPFNDEHN.PIMPIFPGGPL(CS_0024_003C_003E8__locals4.data.BJHIGAPDGBP);
			});
			OIAPNLFMIFI.LIECKMJFODD(JMIBAFKJDJF: true);
		}
	}

	private void ANMKCGKAPGF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.FGPAALCAOAD.Count == 0)
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				OOKFJGMHLJB.NIJFPKFILIB lCHDHKPOFMB = new OOKFJGMHLJB.NIJFPKFILIB(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoPanel, lCHDHKPOFMB);
			});
		}
	}

	private void APEBAJJAIOO()
	{
		int num = 0;
		bool flag = Singleton<AFAFONNFOPA>.Instance.LKGHDPDFPGJ();
		if (flag && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Battlepass))
		{
			num++;
		}
		bool flag2 = Singleton<AGGGDPHMFMI>.Instance.MPFMAJLCFGE();
		if (flag2)
		{
			num++;
		}
		FHPJDPCGBPF.gameObject.KLCJCELOAKB(num >= 2);
		if (HABOAPFCCHG.ContainsKey(PIIDNDELIIM.BattlePass) && HABOAPFCCHG.get_Item(PIIDNDELIIM.BattlePass).CMKFLNLEABM != null)
		{
			HABOAPFCCHG.get_Item(PIIDNDELIIM.BattlePass).CMKFLNLEABM.gameObject.KLCJCELOAKB(flag && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Battlepass));
		}
		if (HABOAPFCCHG.ContainsKey(PIIDNDELIIM.Activity) && HABOAPFCCHG.get_Item(PIIDNDELIIM.Activity).CMKFLNLEABM != null)
		{
			HABOAPFCCHG.get_Item(PIIDNDELIIM.Activity).CMKFLNLEABM.gameObject.KLCJCELOAKB(flag2);
		}
	}

	private void KLFPMFPDMBC(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(16000))
		{
			return;
		}
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DKJLAHHEPNA(0f);
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			bool flag = Singleton<OILGONAIODM>.Instance.MGFJMHPDCBL(out var AEMNBFLDPLA);
			bool flag2 = Singleton<OILGONAIODM>.Instance.DHBDIEIPALD(out var _, out var AEMNBFLDPLA2);
			if (flag)
			{
				uint fFILGECDGGI = 0u;
				if (AEMNBFLDPLA != null)
				{
					fFILGECDGGI = AEMNBFLDPLA.LCHEENAAGGA;
				}
				Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(new PMFKKOLKOEO.LEAPIPKKACH(1u, 13u, fFILGECDGGI));
			}
			else if (flag2)
			{
				uint fFILGECDGGI2 = 0u;
				if (AEMNBFLDPLA2 != null)
				{
					fFILGECDGGI2 = AEMNBFLDPLA2.LCHEENAAGGA;
				}
				Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(new PMFKKOLKOEO.LEAPIPKKACH(1u, 13u, fFILGECDGGI2));
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN();
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KeyValuePair<PIIDNDELIIM, HKOLINKKINI.BKJICKJCNKP> item in HABOAPFCCHG)
		{
			item.Value.MHEEICBDOEE();
		}
		HABOAPFCCHG.Clear();
		PBAGKEBFMAK.MHEEICBDOEE();
		PBAGKEBFMAK = null;
		for (int i = 0; i < IAOGBNIGIPB.Count; i++)
		{
			IAOGBNIGIPB.get_Item(i).MHEEICBDOEE();
		}
		IAOGBNIGIPB.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, EHGDNHLENON);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, EHGDNHLENON);
	}

	private void INFPBDCBPIO()
	{
		HABOAPFCCHG.Clear();
		List<JABCCHKOALH> list = LKPKEOCIFAI.BCKNFIOLFJM.GetList();
		List<JABCCHKOALH> list2 = new List<JABCCHKOALH>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).PAPJDGEPNMB == 2)
			{
				list2.Add(list.get_Item(i));
			}
		}
		list2.Sort((JABCCHKOALH a, JABCCHKOALH b) => a.IEHIOEDNFAH.CompareTo(b.IEHIOEDNFAH));
		for (int num = 0; num < list2.Count; num++)
		{
			JABCCHKOALH jABCCHKOALH = list2.get_Item(num);
			HKOLINKKINI.BIIIKKLHMCG bIIIKKLHMCG = new HKOLINKKINI.BIIIKKLHMCG();
			bIIIKKLHMCG.LPGHBBNLIFA(LLKJNOPPFOK, jABCCHKOALH.IHCHOJFOAAJ, jABCCHKOALH);
			HABOAPFCCHG.Add((PIIDNDELIIM)jABCCHKOALH.IHCHOJFOAAJ, bIIIKKLHMCG);
		}
		HKOLINKKINI.EFAPKBFODAB eFAPKBFODAB = new HKOLINKKINI.EFAPKBFODAB();
		eFAPKBFODAB.LPGHBBNLIFA(NKJOKDKCHFN.gameObject, 30001u, "Activity_1");
		HABOAPFCCHG.Add(PIIDNDELIIM.Activity, eFAPKBFODAB);
		HKOLINKKINI.EFAPKBFODAB eFAPKBFODAB2 = new HKOLINKKINI.EFAPKBFODAB();
		eFAPKBFODAB2.LPGHBBNLIFA(MLCBKDKPHDD.gameObject, 29101u, "BP_1");
		HABOAPFCCHG.Add(PIIDNDELIIM.BattlePass, eFAPKBFODAB2);
		ICOENNOMDPO();
	}

	private void FNHOIPPPNIL()
	{
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<PAHMPADHKFO>.Instance.LBNBOAMOMMO(KBLPNDEHMNA: false);
		ICOENNOMDPO();
		Debug.Log("~~~~~~~~~~~~c# OnShowFinish");
		APEBAJJAIOO();
		Singleton<ResUpdateSys>.Instance.KGKCFHPDOCO();
		EHGDNHLENON();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ICOENNOMDPO();
	}
}
