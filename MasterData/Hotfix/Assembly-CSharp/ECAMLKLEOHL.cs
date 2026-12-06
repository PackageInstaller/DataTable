using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECAMLKLEOHL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class LENGOBKNPNB
	{
		public FKLGDKPLALF remouldChip;

		public LENGOBKNPNB()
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

		internal void JKBIPCBNADO()
		{
			NLMJDPDDGON.DKHPDKOECKH(remouldChip);
		}
	}

	[CompilerGenerated]
	private sealed class LIIJEKLACOL
	{
		public CCACJCMPLPE supportChip;

		public LIIJEKLACOL()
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

		internal void JMLMIGKKJKO()
		{
			NLMJDPDDGON.ICIBCFEDLAD(supportChip);
		}
	}

	[CompilerGenerated]
	private sealed class GPJDBPFEJJP
	{
		public ECAMLKLEOHL _003C_003E4__this;

		public uint levelUp;

		public Action onTriggerLevelUp;

		public uint curLevel;

		public int maxLevel;

		public GPJDBPFEJJP()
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

		internal void FABKJDHIPLL()
		{
			_003C_003E4__this.HCLKLGOGBMF(curLevel);
		}

		internal void PHHPHHDEMNA()
		{
			_003C_003E4__this.BHLDFIGIMBM = null;
			if (levelUp != 0)
			{
				onTriggerLevelUp?.Invoke();
			}
			if (curLevel >= maxLevel)
			{
				_003C_003E4__this.JHHJGNMNHLE();
			}
		}
	}

	private const float PKCIBOMEANH = 0.5f;

	private int FFCNIKOPEIA;

	private Color CNHADNDKFAB;

	private Color KIDNNEFCHDE;

	private List<CPCHHGOFGPK.DFADGOHHMJC> MOLLBAIAKEA = new List<CPCHHGOFGPK.DFADGOHHMJC>();

	private List<PGCEMCDNEJI> GNDDBFCGKMN = new List<PGCEMCDNEJI>();

	private readonly List<OIJFLKHENML> FODIDFDGLEH = new List<OIJFLKHENML>();

	private readonly List<ulong> HLMBJHGLJMA = new List<ulong>();

	private readonly List<MJHJCPICCOD> KKABKMHIAMB = new List<MJHJCPICCOD>();

	private bool KKHNOJPFJBK;

	private Action ANJOHJCAHBJ;

	private bool OPHHLCKMMBN;

	private uint NGPHOCLACNO;

	private Sequence BHLDFIGIMBM;

	private DBINMACLOFB ECGMNJDFOAL;

	private Action DFPPCAAKGGD;

	private Action OKPKIKKEOAB;

	private bool KFEIFCBHBLE;

	private AJKNCHEJGEA CGKPEEFAKBI;

	private bool IHHCDKKDGCC;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private List<uint> ADHOLKILPMH;

	private List<uint> IAOCOELGPBG;

	private List<uint> NLNPMHIIGLP;

	private int HGICMPDBAPM;

	private HOFJDJDNLAN MHLFKPJECGK;

	private MPCAEBJJGFD NEDFIHHLFFB;

	private LuaBindingNew JPMCONNBFOB;

	private Button EFLKPKGDCPF;

	private Text KPPJMBJHOID;

	private RectTransform OAKKBEIPNEH;

	private RectTransform ANKGEDLCFNL;

	private RectTransform NGCLLOHLDPA;

	private Button LNBCPIMEHFM;

	private Image LGPPMMPBMMC;

	private Image NBDJEEGMFEF;

	private Text LPKHGDEKLLJ;

	private Text OBFEHLJJOJK;

	private ScrollListChild EOGGIAPBADG;

	private Text NEFKHLHHGGB;

	private MonoScrollerFadeManager BCMENGFACOK;

	private RectTransform AMFOMLHDJHH;

	private Component DHNBHBJFLDO;

	private RectTransform JPDJHJOGAEP;

	private Text BBNILMIPPND;

	private Image DFANDAJCOFC;

	private Text CEBCLCFDBDK;

	protected virtual void HCLKLGOGBMF(uint MGGLMBMIOLE)
	{
		GBBOKHHMDPN("Lv." + MGGLMBMIOLE);
	}

	protected virtual void GBBOKHHMDPN(string JJDBINEHHEK)
	{
		LPKHGDEKLLJ.text = JJDBINEHHEK;
	}

	private void DGNNIDKADBE()
	{
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
	}

	[CompilerGenerated]
	private void GAJBBGEHJFC(object BPNAMLNEDMJ)
	{
		EFLKPKGDCPF.interactable = true;
		DLODMMBEMDK(NGADOECMJMP: true);
		if (OPHHLCKMMBN)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	[CompilerGenerated]
	private void OKDAMKAFODH(object BPNAMLNEDMJ)
	{
		checked
		{
			MHCKECCEIAH.DCCGIKDBLPO(EFLKPKGDCPF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (unchecked((long)/*Error near IL_0006: Stack underflow*/) >= (long)unchecked((nuint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			};
			JPMCONNBFOB.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, (HIDInputActionBinding BPHHALPPCME) =>
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (unchecked((long)/*Error near IL_0006: Stack underflow*/) >= (long)unchecked((nuint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
		}
	}

	protected void JHHJGNMNHLE()
	{
		LPKHGDEKLLJ.text = HOMJKCMHFCE.OEFJKLGKDEC(160012);
		LPKHGDEKLLJ.color = OGHFECDKBND.MEDJBLNGOHO;
		LGPPMMPBMMC.color = OGHFECDKBND.MEDJBLNGOHO;
		LGPPMMPBMMC.fillAmount = 1f;
	}

	[CompilerGenerated]
	private void OBHIEFDJMLN(HIDInputActionBinding BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ >= checked((long)unchecked((nuint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public static PBAGCMJFFDJ JGKADBFGEHF(object HEOHPEAKKPJ)
	{
		if (HEOHPEAKKPJ != null)
		{
			PBAGCMJFFDJ pBAGCMJFFDJ = HEOHPEAKKPJ as PBAGCMJFFDJ;
			if (pBAGCMJFFDJ == null)
			{
				LACJHPEEBJD lACJHPEEBJD = HEOHPEAKKPJ as LACJHPEEBJD;
				Action gABHIJJKEOE = HNPDKPBBNJF.PIANMPLONCF(lACJHPEEBJD.JOKJKBCBJAG((object)1));
				Action eCAOBGBFAAL = HNPDKPBBNJF.PIANMPLONCF(lACJHPEEBJD.JOKJKBCBJAG((object)2));
				bool eGNEOBEKBEO = HNPDKPBBNJF.HPMPMEAOIDN(lACJHPEEBJD.JOKJKBCBJAG((object)3));
				bool flag = HNPDKPBBNJF.HPMPMEAOIDN(lACJHPEEBJD.JOKJKBCBJAG((object)4));
				List<Dictionary<string, uint>> nMADCNHILHG = null;
				if (flag)
				{
					if ((LACJHPEEBJD)lACJHPEEBJD.JOKJKBCBJAG((object)5) != null)
					{
						Debug.LogError("目前不支持自律的奖励界面手动传入物品列表");
					}
				}
				else
				{
					nMADCNHILHG = HNPDKPBBNJF.JAGLKDNKNOJ<string, uint>(lACJHPEEBJD.JOKJKBCBJAG((object)5));
				}
				List<PGCEMCDNEJI> dGENDJHBAOM = HNPDKPBBNJF.EOLMDKKLNLC<PGCEMCDNEJI>(lACJHPEEBJD.JOKJKBCBJAG((object)6));
				DBINMACLOFB mJEDOEIJGNA = HNPDKPBBNJF.FJPIPGCNEAJ(lACJHPEEBJD.JOKJKBCBJAG((object)7), DBINMACLOFB.Dialog);
				pBAGCMJFFDJ = new PBAGCMJFFDJ(gABHIJJKEOE, eCAOBGBFAAL, eGNEOBEKBEO, flag, nMADCNHILHG, dGENDJHBAOM, mJEDOEIJGNA);
			}
			if (pBAGCMJFFDJ.NBGJBKAKGMN == null)
			{
				pBAGCMJFFDJ.NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>();
				if (pBAGCMJFFDJ.HDOBFDBCADK)
				{
					pBAGCMJFFDJ.NJLKOLJPEPD();
				}
				else
				{
					pBAGCMJFFDJ.CEKCHDFLCKG(Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ());
				}
			}
			if (pBAGCMJFFDJ.AIHNOHMJAKL == null)
			{
				pBAGCMJFFDJ.AIHNOHMJAKL = Singleton<EEDEOLNDCFF>.Instance.KCNPJFEMCGF().ToList();
			}
			return pBAGCMJFFDJ;
		}
		PBAGCMJFFDJ pBAGCMJFFDJ2 = new PBAGCMJFFDJ(null, null, EGNEOBEKBEO: false, KGLOKKNMGBF: false, null, Singleton<EEDEOLNDCFF>.Instance.KCNPJFEMCGF().ToList());
		pBAGCMJFFDJ2.NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		pBAGCMJFFDJ2.CEKCHDFLCKG(Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ());
		return pBAGCMJFFDJ2;
	}

	public ECAMLKLEOHL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void CFLLDHMABPN()
	{
		ANJOHJCAHBJ?.Invoke();
		HNPDKPBBNJF.BOCNBCKMHOI(ANKGEDLCFNL, ECACABAAFDJ: true);
	}

	protected void PJFJBIGMJOG()
	{
		LGPPMMPBMMC.fillAmount = 0f;
		NBDJEEGMFEF.fillAmount = 1f;
		NBDJEEGMFEF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
	}

	protected void GMIOLLDPLNO(uint AHNPJPCHCPF, uint JNBGDIEACLI, int LOCPFFJHBNF)
	{
		NGCLLOHLDPA.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		OBFEHLJJOJK.text = "+" + NGPHOCLACNO;
		HCLKLGOGBMF(AHNPJPCHCPF);
		AMFOMLHDJHH.gameObject.BOCNBCKMHOI(AHNPJPCHCPF < LOCPFFJHBNF);
		NBDJEEGMFEF.gameObject.BOCNBCKMHOI(JNBGDIEACLI < LOCPFFJHBNF);
		if (AHNPJPCHCPF >= FFCNIKOPEIA)
		{
			JHHJGNMNHLE();
		}
	}

	private void CAIPFJMHLGP()
	{
		KKHNOJPFJBK = false;
		if (GNDDBFCGKMN.Count > 0)
		{
			RepeatedField<PGCEMCDNEJI> repeatedField = new RepeatedField<PGCEMCDNEJI>();
			for (int i = 0; i < GNDDBFCGKMN.Count; i++)
			{
				PGCEMCDNEJI pGCEMCDNEJI = new PGCEMCDNEJI();
				pGCEMCDNEJI.HFECNFHCGGM = GNDDBFCGKMN.get_Item(i).HFECNFHCGGM;
				repeatedField.Add(pGCEMCDNEJI);
			}
			KKHNOJPFJBK = true;
			Action eHOPGDOEALH = () =>
			{
				ANJOHJCAHBJ?.Invoke();
				HNPDKPBBNJF.BOCNBCKMHOI(ANKGEDLCFNL, ECACABAAFDJ: true);
			};
			AFLGNMIKNBO.DOMLIONKEHL lCHDHKPOFMB = new AFLGNMIKNBO.DOMLIONKEHL(repeatedField, 0, ILHKILMMMBA: false, eHOPGDOEALH);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonGetGunPanel, lCHDHKPOFMB);
			HNPDKPBBNJF.BOCNBCKMHOI(ANKGEDLCFNL, ECACABAAFDJ: false);
		}
	}

	[CompilerGenerated]
	private void NIHPLADHFLM(object BPNAMLNEDMJ)
	{
		EFLKPKGDCPF.interactable = true;
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	public static void PKIJDNIBIIC(MJHJCPICCOD IIAFALNHEHI, PGCEMCDNEJI FNBNICJINAG, CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD LMHAKMJOBEO, bool IBKGIMEHCIL = false, int MIGNINMBJFH = -1)
	{
		uint num = FNBNICJINAG.HFECNFHCGGM;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		IIAFALNHEHI.LLMACIJAHGJ.gameObject.SetActive(value: false);
		if (dataById.PAPJDGEPNMB == LGKMAACCKOO.GunWeapon.GetHashCode())
		{
			IIAFALNHEHI.HGPHAOJIIHC(dataById.FJOHFBDLKDH[0], 1, null, NCJKIJFDPJD: true, null);
		}
		else if (dataById.PAPJDGEPNMB == LGKMAACCKOO.WeaponPart.GetHashCode())
		{
			PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(FNBNICJINAG.DADPFNOEOJC);
			if (pACDLCIAFCK == null)
			{
				pACDLCIAFCK = ((FNBNICJINAG.INGCEHCDNBL == null) ? new PACDLCIAFCK(dataById.IHCHOJFOAAJ) : new PACDLCIAFCK(dataById.IHCHOJFOAAJ, FNBNICJINAG.INGCEHCDNBL.MOLPHLKCLKJ));
			}
			IIAFALNHEHI.EDBLIIGIEDE(pACDLCIAFCK, FEGCIFHONOH: true);
			HNPDKPBBNJF.BOCNBCKMHOI(IIAFALNHEHI.BKMNGIDKECM, ECACABAAFDJ: true);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IIAFALNHEHI.IBLKJPFNKJE.gameObject, dataById, 1, FHLACNJDNDM: false, NIIFDJDJMNP: false, FNBNICJINAG.DADPFNOEOJC, null, null, FGIKNNIFKND: true);
		}
		else if (dataById.PAPJDGEPNMB == LGKMAACCKOO.RemouldingPattern.GetHashCode())
		{
			LENGOBKNPNB CS_0024_003C_003E8__locals10 = new LENGOBKNPNB();
			CS_0024_003C_003E8__locals10.remouldChip = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(FNBNICJINAG.DADPFNOEOJC);
			IIAFALNHEHI.ANNIBBKJHLA(CS_0024_003C_003E8__locals10.remouldChip.EJNJEKKMDMC, CS_0024_003C_003E8__locals10.remouldChip.EEIHHPDOLBF, CS_0024_003C_003E8__locals10.remouldChip.NLCEOGLCJCH, CS_0024_003C_003E8__locals10.remouldChip.AAFADPIBLFO, CS_0024_003C_003E8__locals10.remouldChip.CJDBGAAANPA, () =>
			{
				NLMJDPDDGON.DKHPDKOECKH(CS_0024_003C_003E8__locals10.remouldChip);
			});
			HNPDKPBBNJF.BOCNBCKMHOI(IIAFALNHEHI.BKMNGIDKECM, ECACABAAFDJ: true);
		}
		else if (dataById.PAPJDGEPNMB == LGKMAACCKOO.SupportStandardpart.GetHashCode())
		{
			LIIJEKLACOL CS_0024_003C_003E8__locals11 = new LIIJEKLACOL();
			CS_0024_003C_003E8__locals11.supportChip = Singleton<CDKEAIBCBLG>.Instance.BGHEIDDKDMP((uint)FNBNICJINAG.DADPFNOEOJC);
			IIAFALNHEHI.HIEGOIPGMAI(CS_0024_003C_003E8__locals11.supportChip, () =>
			{
				NLMJDPDDGON.ICIBCFEDLAD(CS_0024_003C_003E8__locals11.supportChip);
			});
			HNPDKPBBNJF.BOCNBCKMHOI(IIAFALNHEHI.BKMNGIDKECM, ECACABAAFDJ: true);
		}
		else if (dataById.PAPJDGEPNMB == LGKMAACCKOO.SupportFoundationpart.GetHashCode())
		{
			GFPDJEOLCMC dMLAAAJAFLL = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO((uint)FNBNICJINAG.DADPFNOEOJC);
			IIAFALNHEHI.CCHABJBDALL(dMLAAAJAFLL);
			HNPDKPBBNJF.BOCNBCKMHOI(IIAFALNHEHI.BKMNGIDKECM, ECACABAAFDJ: true);
		}
		else if (dataById.PAPJDGEPNMB == LGKMAACCKOO.WeaponSkin.GetHashCode() || dataById.PAPJDGEPNMB == LGKMAACCKOO.WeaponModSkin.GetHashCode())
		{
			IIAFALNHEHI.OEFDOBHINHI(num, 0, 0L);
			IIAFALNHEHI.LLMACIJAHGJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else if (Singleton<FDBHFFLALCK>.Instance.DGJMKNMIMIL)
		{
			NIBDDEKOMCL nIBDDEKOMCL = Singleton<EEDEOLNDCFF>.Instance.MFMBIPNGOFH(num);
			if (nIBDDEKOMCL != null)
			{
				MJHJCPICCOD.KGBALLOEHNG nLAAMLBEDBF = MJHJCPICCOD.LAMMHPFMGNJ(nIBDDEKOMCL, FNBNICJINAG.MBDABOECGJH);
				IIAFALNHEHI.BFDNIMKCBJB(nLAAMLBEDBF, null);
			}
			else
			{
				IIAFALNHEHI.OEFDOBHINHI(num, (int)FNBNICJINAG.MBDABOECGJH, 0L);
			}
		}
		else
		{
			IIAFALNHEHI.OEFDOBHINHI(num, (int)FNBNICJINAG.MBDABOECGJH, (long)FNBNICJINAG.DADPFNOEOJC);
			if (IBKGIMEHCIL)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(IIAFALNHEHI.KDPIAODPNDL, ECACABAAFDJ: true);
				APCFNMEIDEM.KCDPEBICDPI("Icon_ItemExtra", IIAFALNHEHI.KDPIAODPNDL);
			}
			if (MIGNINMBJFH != -1)
			{
				Sprite sprite = APCFNMEIDEM.MIKPJGDINJI((uint)MIGNINMBJFH);
				HNPDKPBBNJF.BOCNBCKMHOI(IIAFALNHEHI.KDPIAODPNDL, ECACABAAFDJ: true);
				IIAFALNHEHI.KDPIAODPNDL.sprite = sprite;
			}
		}
		IIAFALNHEHI.KDPIAODPNDL.KJKHOEOBEPE(FNBNICJINAG.LIEJIFELFGJ);
		switch (LMHAKMJOBEO)
		{
		case CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtralUpAct:
			HNPDKPBBNJF.BOCNBCKMHOI(IIAFALNHEHI.BLDNEEEOHAB, ECACABAAFDJ: true);
			APCFNMEIDEM.KCDPEBICDPI("Icon_Dropup", IIAFALNHEHI.BLDNEEEOHAB);
			break;
		case CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.LobbyStaminaTransfer:
			IIAFALNHEHI.PFCPJLGOLFJ(CMBIENOKPJB: true);
			break;
		}
	}

	private void CABFAEFNFJI()
	{
		JPMCONNBFOB = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EFLKPKGDCPF = JPMCONNBFOB.GMBACJEEACH<Button>("mBtn_Confirm");
		KPPJMBJHOID = JPMCONNBFOB.GMBACJEEACH<Text>("mText_Title");
		OAKKBEIPNEH = JPMCONNBFOB.GMBACJEEACH<RectTransform>("mTrans_ItemList");
		ANKGEDLCFNL = JPMCONNBFOB.GMBACJEEACH<RectTransform>("mTrans_Receive");
		NGCLLOHLDPA = JPMCONNBFOB.GMBACJEEACH<RectTransform>("mTrans_RaidPanel");
		LNBCPIMEHFM = JPMCONNBFOB.GMBACJEEACH<Button>("mBtn_Close");
		LGPPMMPBMMC = JPMCONNBFOB.GMBACJEEACH<Image>("mImage_ExpAfter");
		NBDJEEGMFEF = JPMCONNBFOB.GMBACJEEACH<Image>("mImage_ExpBefore");
		LPKHGDEKLLJ = JPMCONNBFOB.GMBACJEEACH<Text>("mText_Lv");
		OBFEHLJJOJK = JPMCONNBFOB.GMBACJEEACH<Text>("mText_ExpAdd");
		EOGGIAPBADG = JPMCONNBFOB.GMBACJEEACH<ScrollListChild>("mScrollItem_ComItem");
		NEFKHLHHGGB = JPMCONNBFOB.GMBACJEEACH<Text>("mText_LvFull");
		BCMENGFACOK = JPMCONNBFOB.GMBACJEEACH<MonoScrollerFadeManager>("mFadeManager");
		AMFOMLHDJHH = JPMCONNBFOB.GMBACJEEACH<RectTransform>("mTrans_GrpAdd");
		DHNBHBJFLDO = JPMCONNBFOB.GMBACJEEACH<Component>("mScrollFade");
		JPDJHJOGAEP = JPMCONNBFOB.GMBACJEEACH<RectTransform>("mTrans_WeaponPartsTrans");
		BBNILMIPPND = JPMCONNBFOB.GMBACJEEACH<Text>("mText_WeaponPartsTransTip");
		DFANDAJCOFC = JPMCONNBFOB.GMBACJEEACH<Image>("mImg_WeaponPartsTrans");
		CEBCLCFDBDK = JPMCONNBFOB.GMBACJEEACH<Text>("mText_WeaponPartsTransNum");
	}

	private void ODBPKBNFDHE()
	{
		if (CGKPEEFAKBI != null)
		{
			CGKPEEFAKBI.OFCHJEBIIKP();
			CGKPEEFAKBI = null;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (OKPKIKKEOAB != null)
		{
			OKPKIKKEOAB();
			OKPKIKKEOAB = null;
		}
	}

	protected void GLHDADIJNEE(float JBOAOHKAOPP, float LHKONEKOKMN, uint CMLJILLAJDF, uint JNBGDIEACLI, int LOCPFFJHBNF, Action AEAOFDHALDH)
	{
		GPJDBPFEJJP CS_0024_003C_003E8__locals14 = new GPJDBPFEJJP();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.levelUp = CMLJILLAJDF;
		CS_0024_003C_003E8__locals14.onTriggerLevelUp = AEAOFDHALDH;
		CS_0024_003C_003E8__locals14.curLevel = JNBGDIEACLI;
		CS_0024_003C_003E8__locals14.maxLevel = LOCPFFJHBNF;
		LGPPMMPBMMC.fillAmount = JBOAOHKAOPP;
		BHLDFIGIMBM = FLDPHCBCHLC.HPLKAKHPFFE(NBDJEEGMFEF, LGPPMMPBMMC, CS_0024_003C_003E8__locals14.levelUp != 0, JBOAOHKAOPP, LHKONEKOKMN, () =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.BHLDFIGIMBM = null;
			if (CS_0024_003C_003E8__locals14.levelUp != 0)
			{
				CS_0024_003C_003E8__locals14.onTriggerLevelUp?.Invoke();
			}
			if (CS_0024_003C_003E8__locals14.curLevel >= CS_0024_003C_003E8__locals14.maxLevel)
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.JHHJGNMNHLE();
			}
		}, () =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.HCLKLGOGBMF(CS_0024_003C_003E8__locals14.curLevel);
		});
		UITweenManager.BBJEFPBLAOO(BHLDFIGIMBM);
	}

	protected override void CBNHIAGIGNK()
	{
		DGNNIDKADBE();
	}

	protected override void HEIOIBOCHLK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1601u, null);
		if (IHHCDKKDGCC)
		{
			return;
		}
		EFLKPKGDCPF.interactable = false;
		DLODMMBEMDK(NGADOECMJMP: false);
		LBCCEJJHPBL();
		IHHCDKKDGCC = true;
		DGNNIDKADBE();
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
		{
			EFLKPKGDCPF.interactable = true;
			DLODMMBEMDK(NGADOECMJMP: true);
			if (OPHHLCKMMBN)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
		CanvasGroup component = EANLGNOHIBE.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.blocksRaycasts = true;
		}
		BCMENGFACOK.NFJLLNCJIPI();
		if (HGICMPDBAPM > 0)
		{
			KPPJMBJHOID.text = HOMJKCMHFCE.OEFJKLGKDEC(HGICMPDBAPM);
		}
	}

	protected void ANAFJFGEGDI()
	{
		if (BHLDFIGIMBM != null && UITweenManager.JMPMDLNJKKJ(BHLDFIGIMBM) && !UITweenManager.KELAGKMBLLE(BHLDFIGIMBM))
		{
			return;
		}
		try
		{
			DFPPCAAKGGD?.Invoke();
		}
		catch (Exception arg)
		{
			Debug.LogError($"Exception:{arg} in UICommonReceivePanel.OnConfirmClicked() callback");
		}
		finally
		{
			DFPPCAAKGGD = null;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			Singleton<MessageSystemEx>.Instance.SendMessage(1805u, null);
		}
	}

	protected virtual void IBKMHKHLBIJ()
	{
		BKOCEAKNIHO.BBFMIHHBNBB bBFMIHHBNBB = new BKOCEAKNIHO.BBFMIHHBNBB();
		bBFMIHHBNBB.NCKJEFLCKJB = BKOCEAKNIHO.HJNNBCGFBMN.CommanderLevelUp;
		if (!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComCommanderLvUpPanelV2, bBFMIHHBNBB);
		}
	}

	private void LBCCEJJHPBL()
	{
		if (MOLLBAIAKEA.Count > 0)
		{
			foreach (CPCHHGOFGPK.DFADGOHHMJC item in MOLLBAIAKEA)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.FFHELMIJJNE.HFECNFHCGGM);
				if (LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB).HIOLAOAHEHF == 0)
				{
					if (MHLFKPJECGK == HOFJDJDNLAN.SkinGacha)
					{
						uint num = ((item.FFHELMIJJNE.MBDABOECGJH == 0) ? 1u : item.FFHELMIJJNE.MBDABOECGJH);
						for (int i = 0; i < num; i++)
						{
							MEIOMLCAPKL(item.FFHELMIJJNE, item.PGCIBMAGMCI, item.CLKKKGMFCLD, item.OCIDOHDCKOC);
						}
					}
					else
					{
						for (int j = 0; j < item.FFHELMIJJNE.MBDABOECGJH; j++)
						{
							MEIOMLCAPKL(item.FFHELMIJJNE, item.PGCIBMAGMCI, item.CLKKKGMFCLD, item.OCIDOHDCKOC);
						}
					}
				}
				else
				{
					MEIOMLCAPKL(item.FFHELMIJJNE, item.PGCIBMAGMCI, item.CLKKKGMFCLD, item.OCIDOHDCKOC);
				}
			}
		}
		CAIPFJMHLGP();
		EPKDKLOPHLG();
		if (NGPHOCLACNO != 0)
		{
			BFNAMHMIGOA();
		}
	}

	protected override void CADMIGPKNIM()
	{
		CCCEDIBMMAM();
		EFLKPKGDCPF.interactable = false;
		DLODMMBEMDK(NGADOECMJMP: false);
		DGNNIDKADBE();
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
		{
			EFLKPKGDCPF.interactable = true;
			DLODMMBEMDK(NGADOECMJMP: true);
		});
		BCMENGFACOK.NFJLLNCJIPI();
		PIAKAGOBOBF();
		if (Singleton<EEDEOLNDCFF>.Instance.EEBEKJOMPBJ)
		{
			Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
		}
	}

	private void EPKDKLOPHLG()
	{
		if (NEDFIHHLFFB != null && NEDFIHHLFFB.INBEPFFJIJG > 0)
		{
			JPDJHJOGAEP.KJKHOEOBEPE(JLDANEKNAAH: true);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(NEDFIHHLFFB.IMJMMNPMIEH);
			if (dataById != null)
			{
				BBNILMIPPND.text = HOMJKCMHFCE.OEFJKLGKDEC(320116, dataById.LOFOELMBDBM.EFBNCCHMFCE);
				DFANDAJCOFC.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.IHCHOJFOAAJ);
				CEBCLCFDBDK.text = NEDFIHHLFFB.INBEPFFJIJG.ToString();
			}
		}
		else
		{
			JPDJHJOGAEP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected virtual void BFNAMHMIGOA()
	{
		uint num = Singleton<AccountNetCmdHandler>.Instance.MAACONMLGJM;
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		uint num2 = level - num;
		GMIOLLDPLNO(num2, level, FFCNIKOPEIA);
		if (num2 < FFCNIKOPEIA)
		{
			float jBOAOHKAOPP = Singleton<AccountNetCmdHandler>.Instance.FFOJLEHFFIM();
			float lHKONEKOKMN = Singleton<AccountNetCmdHandler>.Instance.DPAOBPBONMP();
			GLHDADIJNEE(jBOAOHKAOPP, lHKONEKOKMN, num, level, FFCNIKOPEIA, IBKMHKHLBIJ);
		}
	}

	protected void JHHJGNMNHLE(int KFHKDLHKMLC, Color BFMGDCKPBKF, Color AHCGGNHKLHI)
	{
		LPKHGDEKLLJ.text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		LPKHGDEKLLJ.color = BFMGDCKPBKF;
		LGPPMMPBMMC.color = AHCGGNHKLHI;
		LGPPMMPBMMC.fillAmount = 1f;
	}

	private void CIHPGOEADFO(GameObject PJIBLJBPEAO)
	{
		Animator componentInChildren = PJIBLJBPEAO.GetComponentInChildren<Animator>();
		if (!componentInChildren.Equals(null))
		{
			componentInChildren.SetTrigger("FadeIn");
		}
	}

	protected override void FAGHHFMMNLH()
	{
		CABFAEFNFJI();
		FFCNIKOPEIA = LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP;
		CNHADNDKFAB = LPKHGDEKLLJ.color;
		KIDNNEFCHDE = LGPPMMPBMMC.color;
		ANJOHJCAHBJ = null;
		DFPPCAAKGGD = null;
		OKPKIKKEOAB = null;
		MOLLBAIAKEA.Clear();
		GNDDBFCGKMN.Clear();
		FODIDFDGLEH.Clear();
		HLMBJHGLJMA.Clear();
		KKABKMHIAMB.Clear();
		KKHNOJPFJBK = false;
		NGPHOCLACNO = 0u;
		KFEIFCBHBLE = false;
		BHLDFIGIMBM = null;
		ADHOLKILPMH = null;
		IAOCOELGPBG = null;
		NLNPMHIIGLP = null;
		NEDFIHHLFFB = null;
		LPKHGDEKLLJ.color = CNHADNDKFAB;
		LGPPMMPBMMC.color = KIDNNEFCHDE;
		BCMENGFACOK.GBGLDCNNAEG += CIHPGOEADFO;
		OOCBIHBMDFA();
		ECGMNJDFOAL = NLCEOGLCJCH;
		MHLFKPJECGK = HOFJDJDNLAN.None;
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			if (MMCIMBBDCPD.CEGOMBCLFEM is PBAGCMJFFDJ pBAGCMJFFDJ)
			{
				OPHHLCKMMBN = pBAGCMJFFDJ.AGNDHMKHCAB;
				ANJOHJCAHBJ = pBAGCMJFFDJ.FLENMJFHPKK;
				DFPPCAAKGGD = pBAGCMJFFDJ.APMIGDHILLE;
				OKPKIKKEOAB = pBAGCMJFFDJ.GJNCJNCJIGG;
				MOLLBAIAKEA = pBAGCMJFFDJ.NBGJBKAKGMN;
				GNDDBFCGKMN = ((pBAGCMJFFDJ.AIHNOHMJAKL != null) ? pBAGCMJFFDJ.AIHNOHMJAKL : Singleton<EEDEOLNDCFF>.Instance.KCNPJFEMCGF().ToList());
				NLCEOGLCJCH = pBAGCMJFFDJ.EMJFPDEDCPB;
				NGPHOCLACNO = pBAGCMJFFDJ.IAAOJEJAHFN;
				KFEIFCBHBLE = pBAGCMJFFDJ.HDOBFDBCADK;
				ADHOLKILPMH = new List<uint>();
				if (pBAGCMJFFDJ.KGFHFMONKJF != null)
				{
					foreach (uint item in pBAGCMJFFDJ.KGFHFMONKJF)
					{
						ADHOLKILPMH.Add(item);
					}
				}
				IAOCOELGPBG = new List<uint>();
				if (pBAGCMJFFDJ.JCHAGNCBHFJ != null)
				{
					foreach (uint item2 in pBAGCMJFFDJ.JCHAGNCBHFJ)
					{
						IAOCOELGPBG.Add(item2);
					}
				}
				NLNPMHIIGLP = new List<uint>();
				if (pBAGCMJFFDJ.HAJGHKCJBOO != null)
				{
					foreach (uint item3 in pBAGCMJFFDJ.HAJGHKCJBOO)
					{
						NLNPMHIIGLP.Add(item3);
					}
				}
				HGICMPDBAPM = pBAGCMJFFDJ.HDELJFCBLNC;
				MHLFKPJECGK = pBAGCMJFFDJ.LHDBHFGNLEJ;
			}
			else
			{
				Debug.LogError("UIParam.UserData is not UICommonReceivePanelParam in UICommonReceivePanel.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UserData == null in UICommonReceivePanel.OnInit()! Please Use UISystem.Instance.OpenCommonReceivePanel()");
		}
		EFLKPKGDCPF.interactable = false;
		ODBPKBNFDHE();
		checked
		{
			CGKPEEFAKBI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPNAMLNEDMJ) =>
			{
				MHCKECCEIAH.DCCGIKDBLPO(EFLKPKGDCPF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
				{
					//IL_0004: Invalid comparison between Unknown and I8
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((long)/*Error near IL_0006: Stack underflow*/) >= (long)unchecked((nuint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				};
				JPMCONNBFOB.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, (HIDInputActionBinding BPHHALPPCME) =>
				{
					//IL_0004: Invalid comparison between Unknown and I8
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((long)/*Error near IL_0006: Stack underflow*/) >= (long)unchecked((nuint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				});
			});
			IHHCDKKDGCC = false;
			PDOCNHDPILG.LCJDKNCDOIF();
		}
		if (ADHOLKILPMH != null && ADHOLKILPMH.Count > 0)
		{
			for (int num = 0; num < ADHOLKILPMH.Count; num++)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(ADHOLKILPMH.get_Item(num));
				if (oIJFLKHENML != null)
				{
					PDOCNHDPILG.IBMGGCHEHPB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(45023), oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE), oIJFLKHENML.LLHOLOLDGHL, oIJFLKHENML.IHCHOJFOAAJ);
				}
			}
		}
		if (IAOCOELGPBG != null && IAOCOELGPBG.Count > 0)
		{
			for (int num2 = 0; num2 < IAOCOELGPBG.Count; num2++)
			{
				OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(IAOCOELGPBG.get_Item(num2));
				if (oIJFLKHENML2 != null)
				{
					PDOCNHDPILG.IBMGGCHEHPB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(45024), oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE), oIJFLKHENML2.LLHOLOLDGHL, oIJFLKHENML2.IHCHOJFOAAJ);
				}
			}
		}
		if (NLNPMHIIGLP != null && NLNPMHIIGLP.Count > 0)
		{
			for (int num3 = 0; num3 < NLNPMHIIGLP.Count; num3++)
			{
				OIJFLKHENML oIJFLKHENML3 = HOMJKCMHFCE.OMFPOKKFHHO(NLNPMHIIGLP.get_Item(num3));
				if (oIJFLKHENML3 != null)
				{
					PDOCNHDPILG.LGCACKAABFM(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(45023), oIJFLKHENML3.LOFOELMBDBM.EFBNCCHMFCE), oIJFLKHENML3.LLHOLOLDGHL);
				}
			}
		}
		if (MMCIMBBDCPD.CEGOMBCLFEM is PBAGCMJFFDJ { HNCAAGMAKBM: not null } pBAGCMJFFDJ2)
		{
			for (int num4 = 0; num4 < pBAGCMJFFDJ2.HNCAAGMAKBM.Count; num4++)
			{
				PDOCNHDPILG.DOFMCHCDPEL(pBAGCMJFFDJ2.HNCAAGMAKBM.get_Item(num4));
			}
		}
		PDOCNHDPILG.LGKMEIPNHIE();
	}

	private void MEIOMLCAPKL(PGCEMCDNEJI FNBNICJINAG, CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD LMHAKMJOBEO, bool IBKGIMEHCIL, int MIGNINMBJFH)
	{
		uint num = FNBNICJINAG.HFECNFHCGGM;
		if (num == 200)
		{
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EOGGIAPBADG.GHHMGPGKEBD());
		PKIJDNIBIIC(mJHJCPICCOD, FNBNICJINAG, LMHAKMJOBEO, IBKGIMEHCIL, MIGNINMBJFH);
		if (MHLFKPJECGK == HOFJDJDNLAN.SkinGacha)
		{
			if (dataById.PAPJDGEPNMB == LGKMAACCKOO.WeaponSkin.GetHashCode() || dataById.PAPJDGEPNMB == LGKMAACCKOO.WeaponModSkin.GetHashCode() || dataById.PAPJDGEPNMB == LGKMAACCKOO.Costume.GetHashCode() || dataById.PAPJDGEPNMB == LGKMAACCKOO.ClothesPart.GetHashCode())
			{
				if (FNBNICJINAG.MHKEFAALEGD != null && FNBNICJINAG.MHKEFAALEGD.Count > 0)
				{
					uint iHCHOJFOAAJ = 0u;
					uint iNBEPFFJIJG = 0u;
					foreach (KeyValuePair<uint, uint> item in FNBNICJINAG.MHKEFAALEGD)
					{
						iHCHOJFOAAJ = item.Key;
						iNBEPFFJIJG = item.Value;
					}
					mJHJCPICCOD.IBLKJPFNKJE.interactable = false;
					mJHJCPICCOD.LLMACIJAHGJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
					mJHJCPICCOD.MDNMPHICDCM(iHCHOJFOAAJ, iNBEPFFJIJG);
				}
				else
				{
					mJHJCPICCOD.OLFBJKKJLAN(KGLHBNLBMMA: true);
				}
			}
			DBMCFCHIPCG dataById2 = LKPKEOCIFAI.OAADKCHOIIE.GetDataById(dataById.IHCHOJFOAAJ);
			if (dataById2 != null && dataById2.IILPPJKCLIO >= 4)
			{
				mJHJCPICCOD.EMEKLHGJJBL(JMIBAFKJDJF: true);
			}
		}
		else if (FNBNICJINAG.EMFJIGCCBJK.Count > 0)
		{
			uint num2 = 0u;
			uint num3 = 0u;
			foreach (KeyValuePair<uint, uint> item2 in FNBNICJINAG.EMFJIGCCBJK)
			{
				num2 = item2.Key;
				num3 = item2.Value;
			}
			mJHJCPICCOD.IBLKJPFNKJE.interactable = false;
			mJHJCPICCOD.MDNMPHICDCM(num2, num3);
			if (dataById.PAPJDGEPNMB == 21)
			{
				if (NEDFIHHLFFB == null)
				{
					NEDFIHHLFFB = new MPCAEBJJGFD();
					NEDFIHHLFFB.IMJMMNPMIEH = (int)num2;
				}
				if (NEDFIHHLFFB.IMJMMNPMIEH == num2)
				{
					NEDFIHHLFFB.INBEPFFJIJG += (int)num3;
				}
				else
				{
					LoggerHelper.Error("配件分解道具非唯一道具，与原定需求已不吻合，需要更改设计！！！");
				}
			}
		}
		if (HFAKLOGEFPC == KOOODOBOGBA.OFPKOLFGBEM.BattleUI)
		{
			mJHJCPICCOD.IBLKJPFNKJE.interactable = false;
		}
		FODIDFDGLEH.Add(dataById);
		HLMBJHGLJMA.Add(FNBNICJINAG.DADPFNOEOJC);
		KKABKMHIAMB.Add(mJHJCPICCOD);
	}

	protected override void FALCDMCOLAO()
	{
		if (ANJOHJCAHBJ != null)
		{
			ANJOHJCAHBJ();
			ANJOHJCAHBJ = null;
		}
		DFPPCAAKGGD = null;
		ODBPKBNFDHE();
		DGNNIDKADBE();
		if (BHLDFIGIMBM != null)
		{
			UITweenManager.KIGGLBFMIML(BHLDFIGIMBM, PNPKGJGDIMB: true);
			BHLDFIGIMBM = null;
		}
		NLCEOGLCJCH = ECGMNJDFOAL;
		MHCKECCEIAH.DCCGIKDBLPO(EFLKPKGDCPF.gameObject).onClick = null;
		IHHCDKKDGCC = false;
		MOLLBAIAKEA.Clear();
		GNDDBFCGKMN.Clear();
		FODIDFDGLEH.Clear();
		HLMBJHGLJMA.Clear();
		foreach (MJHJCPICCOD item in KKABKMHIAMB)
		{
			item?.MHEEICBDOEE();
		}
		KKABKMHIAMB.Clear();
		NGCLLOHLDPA.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		BCMENGFACOK.GBGLDCNNAEG -= CIHPGOEADFO;
		PDOCNHDPILG.LCJDKNCDOIF();
		try
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1383u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(5000u, null);
		}
		catch (Exception arg)
		{
			Debug.LogError($"Exception:{arg} in UICommonReceivePanel.OnClose()");
		}
	}

	[CompilerGenerated]
	private void CNFECJNGEKA(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ >= checked((long)unchecked((nuint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEKGDJBHLCE()
	{
		for (int i = 0; i < KKABKMHIAMB.Count; i++)
		{
			if (i < FODIDFDGLEH.Count && i < HLMBJHGLJMA.Count)
			{
				OIJFLKHENML oIJFLKHENML = FODIDFDGLEH.get_Item(i);
				ulong num = HLMBJHGLJMA.get_Item(i);
				MJHJCPICCOD mJHJCPICCOD = KKABKMHIAMB.get_Item(i);
				if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.WeaponPart.GetHashCode())
				{
					PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(num);
					if (pACDLCIAFCK != null)
					{
						mJHJCPICCOD.EDBLIIGIEDE(pACDLCIAFCK, FEGCIFHONOH: true);
					}
				}
				if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Talent.GetHashCode())
				{
					PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.HDMNIKBALDO(num);
					if (pBABGDFGAPJ != null)
					{
						mJHJCPICCOD.NEKENOLFAJM(pBABGDFGAPJ.INKLLJLDMCA);
						mJHJCPICCOD.NHFJKPLEHLN(IPOOJMGOLIE.DGNFHLBIGKF() && Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(num));
					}
				}
			}
			else
			{
				Debug.LogError($"i:{i} is not less than _itemDataList.Count:{FODIDFDGLEH.Count} and _relateIdList.Count:{HLMBJHGLJMA.Count}" + "in UICommonReceivePanel.OnTop()!");
			}
		}
	}
}
