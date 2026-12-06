using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDJCNPDMCME : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PJPNPDICAMG
	{
		public uint LPMNBACOMDP;

		public uint GKAJGGPDEPI;

		public uint CIHOBLAFLGL;

		public bool OCDHCBCPJLK;

		public GJDLNEPIBDK NJFJFGNKMOL;

		public PJPNPDICAMG()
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

	private class MMNJLICKGNF : NMLFELCLBME
	{
		private Text MDPHBEDHNFI;

		public override void OOBMAFNFHCM()
		{
			base.OOBMAFNFHCM();
			if (JGHOMMNALCB == 0)
			{
				MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(397025));
				return;
			}
			if (JGHOMMNALCB == 1)
			{
				MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(397026));
				return;
			}
			MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(397025));
			ICGIBJMKKJL.HCACLDKOOCC($"预期外的索引! Index{JGHOMMNALCB}.");
		}

		public MMNJLICKGNF(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
		}

		public void MEGBENKDIPG(string LOFOELMBDBM)
		{
			MDPHBEDHNFI.text = LOFOELMBDBM;
		}

		protected override void IBFLLHDMMKE()
		{
			if (LNHBGBEAHIP)
			{
				LJIFGCCBABD(NGADOECMJMP: true);
			}
			base.IBFLLHDMMKE();
		}
	}

	[CompilerGenerated]
	private sealed class JIALKFDIBKI
	{
		public List<HACMPHIEALO.HJANBGNEEHM> missingInfos;

		public BDJCNPDMCME _003C_003E4__this;

		public ulong whoId;

		public List<HACMPHIEALO.JCKFOPOPHJN> copyGunInfos;

		public List<uint> gunIds;

		internal void DLBCPBLNPFP(int copyIndex, List<uint> formationIds)
		{
			AONLKDFPCDL CS_0024_003C_003E8__locals7 = new AONLKDFPCDL();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals7.formationIds = formationIds;
			if (missingInfos != null)
			{
				BOIEDEKHAPJ.JHKEPIJKCDB lCHDHKPOFMB = BOIEDEKHAPJ.JHKEPIJKCDB.OACDILKFKNL(missingInfos, () =>
				{
					CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.whoId, CS_0024_003C_003E8__locals7.formationIds, CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.copyGunInfos);
				}, () =>
				{
					HACMPHIEALO.HCGHKOGNJPI(whoId, gunIds, IPJEBGDPLAL.StakeScoreStage);
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationCopyHintDialog, lCHDHKPOFMB);
			}
			else
			{
				_003C_003E4__this.CPHNJLGMJNA(whoId, CS_0024_003C_003E8__locals7.formationIds, copyGunInfos);
			}
		}

		internal void ILDCMMDODAF()
		{
			HACMPHIEALO.HCGHKOGNJPI(whoId, gunIds, IPJEBGDPLAL.StakeScoreStage);
		}

		public JIALKFDIBKI()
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
	private sealed class AONLKDFPCDL
	{
		public List<uint> formationIds;

		public JIALKFDIBKI CS_0024_003C_003E8__locals1;

		internal void MJLMDDOFHKH()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals1.whoId, formationIds, CS_0024_003C_003E8__locals1.copyGunInfos);
		}

		public AONLKDFPCDL()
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
	private sealed class FFMBIGDCEJP
	{
		public List<uint> formationIds;

		public BDJCNPDMCME _003C_003E4__this;

		public ulong whoId;

		public List<HACMPHIEALO.JCKFOPOPHJN> copyGunInfos;

		public FFMBIGDCEJP()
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

		internal void HFAIMJLLNLA(object obj)
		{
			EKNILHOEMAN();
		}

		internal void EKNILHOEMAN()
		{
			for (int i = 0; i < formationIds.Count; i++)
			{
				uint jONOLPJOCKG = formationIds.get_Item(i);
				_003C_003E4__this.JEPJMFBDAPM(whoId, jONOLPJOCKG, copyGunInfos);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FGNDDKKGKFG
	{
		public List<HACMPHIEALO.JCKFOPOPHJN> copyGunInfos;

		public ulong whoId;

		public uint formationId;

		public FGNDDKKGKFG()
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

		internal void CPAELDNFCKP(int errorcodeno)
		{
			if (errorcodeno == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390519)));
				List<uint> eGEPAPIPAOE = HACMPHIEALO.JCKFOPOPHJN.ECFMKHIMGBC(copyGunInfos);
				HACMPHIEALO.MHGKGEDFLHH(whoId, eGEPAPIPAOE, formationId, IPJEBGDPLAL.StakeScoreStage);
			}
		}
	}

	private const string GGNKGPONOPL = "LastTargetPracticeRankWeaknessSelect";

	public const int JGGGBAFGJCE = 100;

	private const int DGJNEKMPOBC = 30;

	private const int IALNICGLEMH = 12;

	private const int PHAALHENEMM = 4;

	private HashSet<KMLOADLNMGB> BCHNAMNGFOI = new HashSet<KMLOADLNMGB>();

	private HashSet<MEDHHEEDJBP> CFDEIGOPNNN = new HashSet<MEDHHEEDJBP>();

	private List<PJPNPDICAMG> LKAKDFDGGGN = new List<PJPNPDICAMG>();

	private const float IMEJIFAKFHK = 1.1f;

	private float GCOGKFLDMOE;

	private float JIBCDDGPPHK;

	private bool OMOGFNILMLP;

	private float DHNEPMDAFHN;

	private List<ANJGPPHLCLF> JOLDLIMEEJI;

	private int HMOBKKEIPKA = -1;

	private FHBBKBEFOKC JOIECMJNKIB;

	private uint HHEDFFCLHCK;

	private Dictionary<uint, Dictionary<GJDLNEPIBDK, BPHOHFFAMAH>> LFIFBAFAOHE = new Dictionary<uint, Dictionary<GJDLNEPIBDK, BPHOHFFAMAH>>();

	private Dictionary<uint, Dictionary<GJDLNEPIBDK, BPHOHFFAMAH[]>> DEJMFKLDFLE = new Dictionary<uint, Dictionary<GJDLNEPIBDK, BPHOHFFAMAH[]>>();

	private Dictionary<uint, Dictionary<GJDLNEPIBDK, int>> FCMKEJAMJLK = new Dictionary<uint, Dictionary<GJDLNEPIBDK, int>>();

	private Dictionary<uint, Dictionary<GJDLNEPIBDK, int>> IHCAKAAJGJI = new Dictionary<uint, Dictionary<GJDLNEPIBDK, int>>();

	private Dictionary<GJDLNEPIBDK, MapField<uint, uint>> NNNILBJNMKB = new Dictionary<GJDLNEPIBDK, MapField<uint, uint>>();

	private GJDLNEPIBDK JBMEBNKDADL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private SuperGridScrollerController JBHOLICHCOC;

	private Image FJAPOGFHKIP;

	private Text FGDPAFIIIPG;

	private RectTransform ABDALNLHEPI;

	private SuperGridScrollerController FMOKGCEIBLE;

	private RectTransform LHMPKPGDBCJ;

	private RectTransform AELBBLEEDKE;

	private Animator IIELBLPBLKC;

	private ScrollListChild BLDEOIBJPAG;

	private RectTransform NCDFEKJBIBL;

	private RectTransform ELIGCDGAJHH;

	private MEDHHEEDJBP LDFGMCCAAPO;

	private readonly global::HPDPDBICJFG<MMNJLICKGNF> MJPGHMECBDF = new global::HPDPDBICJFG<MMNJLICKGNF>();

	private ANJGPPHLCLF IBHPCPGMBAB => JOLDLIMEEJI.get_Item(HMOBKKEIPKA);

	private bool CBFGJKFPOBG
	{
		get
		{
			if (!IHCAKAAJGJI.TryGetValue(HHEDFFCLHCK, out var value))
			{
				return false;
			}
			value.TryGetValue(JBMEBNKDADL, out var value2);
			return value2 > 0;
		}
	}

	private void CDJOPJIEFOJ(KJIJDJJBKMD GLGNFCLLIKL)
	{
		if (!GLGNFCLLIKL.JOECGJJLBAB)
		{
			PDOCNHDPILG.LMNJKPJOPIG(397016);
			return;
		}
		CEAEFDODDFO aHIMLLJCLLP = CEAEFDODDFO.IDHIIDONIOL.ParseFrom(GLGNFCLLIKL.DABAJNOONEE);
		EOICOPLMKAL hFFBNOLPGEK = new EOICOPLMKAL().PKBKGFGNFBL(aHIMLLJCLLP, FLFEPEIKMCB: true);
		Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(hFFBNOLPGEK);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MJPGHMECBDF?.GCOIBHGFMOC();
		BLDEOIBJPAG.PNIJEOPHBEE();
		JNEOFFNONEJ();
		LDFGMCCAAPO.MHEEICBDOEE();
		AGAKLCLLJEN.IHDPIKDLLLP(OMBLGEKENFA, LGAPNPIOIEO);
		HBOFFMCBFLO(KeyCode.Escape);
		HBOFFMCBFLO(KeyCode.None);
		foreach (KMLOADLNMGB item in BCHNAMNGFOI)
		{
			item.MHEEICBDOEE();
		}
		JBHOLICHCOC.NBMOCKPCHGI();
		FMOKGCEIBLE.NDHGHLJMJKB = 0;
		foreach (MEDHHEEDJBP item2 in CFDEIGOPNNN)
		{
			item2.MHEEICBDOEE();
		}
		FMOKGCEIBLE.NBMOCKPCHGI();
		LPODCIIGHID.GGBAEPMBPOH<POKHIPBEIFI>(AFKDMDMGOAJ.MsgScTargetBossGetRank, LNCODJKIEBH);
		LPODCIIGHID.GGBAEPMBPOH<KJIJDJJBKMD>(AFKDMDMGOAJ.MsgScTargetBossGunDetail, CDJOPJIEFOJ);
		LPODCIIGHID.GGBAEPMBPOH<BGLCCDPOBON>(AFKDMDMGOAJ.MsgScTargetBossGetInfo, ILICJACHFJA);
		LPODCIIGHID.GGBAEPMBPOH<NFKDDJOHFNJ>(AFKDMDMGOAJ.MsgScTargetBossGunDetailList, PFEMBMAOLCI);
	}

	private void BFEKGIHCDGM()
	{
		bool flag = true;
		uint hHEDFFCLHCK = HHEDFFCLHCK;
		uint num = 0u;
		uint num2 = 0u;
		GJDLNEPIBDK jBMEBNKDADL = JBMEBNKDADL;
		if (!LELNMHNINPL(hHEDFFCLHCK, flag, num, num2, jBMEBNKDADL))
		{
			PJPNPDICAMG item = new PJPNPDICAMG
			{
				LPMNBACOMDP = hHEDFFCLHCK,
				GKAJGGPDEPI = num,
				CIHOBLAFLGL = num2,
				OCDHCBCPJLK = flag,
				NJFJFGNKMOL = jBMEBNKDADL
			};
			LKAKDFDGGGN.Add(item);
		}
	}

	private void HJMDLKHGMIC(LoopGridViewItem HPPBJHDCLJE)
	{
		KMLOADLNMGB item = (KMLOADLNMGB)(HPPBJHDCLJE.DMLAAAJAFLL = new KMLOADLNMGB(HPPBJHDCLJE.transform));
		BCHNAMNGFOI.Add(item);
	}

	private void KPMDFHELGPO(int JFDBEBMJNEE)
	{
		LINDKPHPCGM(HMOBKKEIPKA, JFDBEBMJNEE);
		IBMHFGPPDBE(HHEDFFCLHCK, JBMEBNKDADL);
		ICMBPMPAKOF(JFDBEBMJNEE);
		FHAIFFINOAJ(HMOBKKEIPKA);
		if (IBHPCPGMBAB.DIJPMCDBIFM)
		{
			MJPGHMECBDF.MLOGMAKDOEA(1);
			KIEFGIJJDDC(IDJOLHPECMD: false);
		}
		else
		{
			MJPGHMECBDF.MLOGMAKDOEA(0);
			KIEFGIJJDDC(IDJOLHPECMD: true);
		}
		EBOAEGEBIAB();
		NLONEIBILEI();
		PJOKFJAKDKA();
		MIELMNDMNKP(OJAPHCCAHGE: true, 1);
	}

	private void PAGBIOFMGNJ(int INBEPFFJIJG, bool LDMHEHEFKNL = false)
	{
		FMOKGCEIBLE.FHFAPLPACHG(INBEPFFJIJG);
		if (LDMHEHEFKNL)
		{
			FMOKGCEIBLE.HCGEOCMKBIB();
		}
	}

	private void EDJOKOOPFMI(GJDLNEPIBDK OIALAHJEHLH)
	{
		JBMEBNKDADL = OIALAHJEHLH;
	}

	private void CEIHLGJMMKH(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		IBMHFGPPDBE(HHEDFFCLHCK, JBMEBNKDADL);
		GJDLNEPIBDK gJDLNEPIBDK = GJDLNEPIBDK.None;
		switch (MBJFDNPFFDM)
		{
		case 0:
			gJDLNEPIBDK = GJDLNEPIBDK.TargetBossPureTeam;
			break;
		case 1:
			gJDLNEPIBDK = GJDLNEPIBDK.TargetBoss;
			break;
		default:
			gJDLNEPIBDK = GJDLNEPIBDK.TargetBossPureTeam;
			ICGIBJMKKJL.HCACLDKOOCC($"预期外的索引! Index{MBJFDNPFFDM}.");
			break;
		}
		EDJOKOOPFMI(gJDLNEPIBDK);
		NLONEIBILEI();
		PJOKFJAKDKA();
		MIELMNDMNKP(OJAPHCCAHGE: true, 1);
	}

	public void CPHNJLGMJNA(ulong OOKNCEDFDAB, List<uint> LOPCOIDKNNB, List<HACMPHIEALO.JCKFOPOPHJN> AGPKHECDENL)
	{
		FFMBIGDCEJP CS_0024_003C_003E8__locals7 = new FFMBIGDCEJP();
		CS_0024_003C_003E8__locals7.formationIds = LOPCOIDKNNB;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.whoId = OOKNCEDFDAB;
		CS_0024_003C_003E8__locals7.copyGunInfos = AGPKHECDENL;
		if (HACMPHIEALO.KMGAKJFKNCI(CS_0024_003C_003E8__locals7.formationIds))
		{
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(390509), HOMJKCMHFCE.OEFJKLGKDEC(390518), (object obj) =>
			{
				CS_0024_003C_003E8__locals7.EKNILHOEMAN();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals7.EKNILHOEMAN();
		}
	}

	private void FHAIFFINOAJ(int HEOBKHELGFA)
	{
		PlayerPrefs.SetInt(IJNGNNBCAON.PIJJJKMCLNF("LastTargetPracticeRankWeaknessSelect"), HEOBKHELGFA);
	}

	private int OGPBJNNBKJD()
	{
		int value = 0;
		if (!IHCAKAAJGJI.TryGetValue(HHEDFFCLHCK, out var value2))
		{
			return value;
		}
		value2.TryGetValue(JBMEBNKDADL, out value);
		return value;
	}

	private void MIAAKIBLPDG(uint GIOGBPOAHOL, bool OJAPHCCAHGE, uint CONEILLICCH, uint JCECOLIPJCB, GJDLNEPIBDK NJFJFGNKMOL)
	{
		ENEKFFFMEFJ eNEKFFFMEFJ = new ENEKFFFMEFJ();
		eNEKFFFMEFJ.OINLJGAIAHL = GIOGBPOAHOL;
		eNEKFFFMEFJ.IIHEANKAEAO = OJAPHCCAHGE;
		eNEKFFFMEFJ.KPGNGBOPEAB = CONEILLICCH;
		eNEKFFFMEFJ.BADNHLIGBMF = JCECOLIPJCB;
		eNEKFFFMEFJ.NLCEOGLCJCH = NJFJFGNKMOL;
		OMOGFNILMLP = true;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eNEKFFFMEFJ, JEJPBGGCGDA);
	}

	private int JMIDJCAMNPO()
	{
		int value = 0;
		if (!FCMKEJAMJLK.TryGetValue(HHEDFFCLHCK, out var value2))
		{
			return value;
		}
		value2.TryGetValue(JBMEBNKDADL, out value);
		return value;
	}

	private bool NFCIIAIPHAI(out BPHOHFFAMAH[] MDCAICEEGNN)
	{
		if (!DEJMFKLDFLE.TryGetValue(HHEDFFCLHCK, out var value))
		{
			MDCAICEEGNN = null;
			return false;
		}
		return value.TryGetValue(JBMEBNKDADL, out MDCAICEEGNN);
	}

	private bool KMAFEBJOHGA(uint GIOGBPOAHOL, GJDLNEPIBDK OIALAHJEHLH, out BPHOHFFAMAH GGELCJBEGHB)
	{
		if (!LFIFBAFAOHE.TryGetValue(GIOGBPOAHOL, out var value))
		{
			GGELCJBEGHB = null;
			return false;
		}
		return value.TryGetValue(OIALAHJEHLH, out GGELCJBEGHB);
	}

	private void LIEPIMJDAKH(uint GIOGBPOAHOL, GJDLNEPIBDK OIALAHJEHLH, BPHOHFFAMAH FOKCCMBPPMC)
	{
		if (!LFIFBAFAOHE.TryGetValue(GIOGBPOAHOL, out var value))
		{
			value = new Dictionary<GJDLNEPIBDK, BPHOHFFAMAH>();
			LFIFBAFAOHE.Add(GIOGBPOAHOL, value);
		}
		value.set_Item(OIALAHJEHLH, FOKCCMBPPMC);
	}

	private void EJKCAFNNNMK(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		KCADCMFCLFJ(JFDBEBMJNEE);
		MEDHHEEDJBP mEDHHEEDJBP = (MEDHHEEDJBP)HPPBJHDCLJE.DMLAAAJAFLL;
		BPHOHFFAMAH bPHOHFFAMAH = FCPAIJIANMF(JFDBEBMJNEE);
		if (bPHOHFFAMAH == null)
		{
			mEDHHEEDJBP.AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		mEDHHEEDJBP.AGHHMENBCAK(IDJOLHPECMD: true);
		mEDHHEEDJBP.BEMAMNEMKBJ(bPHOHFFAMAH.IILPPJKCLIO);
		mEDHHEEDJBP.LFNCHMAJOPH(bPHOHFFAMAH.FMGBEOFMIDM);
		int hGPEGKKJKDC = PFJFKJLKEDP.GJPCNIIEGBF(JOIECMJNKIB, (int)bPHOHFFAMAH.FMGBEOFMIDM) + 1;
		mEDHHEEDJBP.EGLJGOFGGEE(hGPEGKKJKDC);
		mEDHHEEDJBP.ILPPGLBPLAA(bPHOHFFAMAH.LGCHOCFKNFG, CMBGOOCBMDN, DBJECDIAIIF);
		FAKAOGGEFPN fAKAOGGEFPN = FAKAOGGEFPN.IDHIIDONIOL.ParseFrom(bPHOHFFAMAH.ELNACDAMPEL.MDOEPDEILIN);
		if (!fAKAOGGEFPN.GMDCNGCFFBD())
		{
			mEDHHEEDJBP.MMBIDCEALEK(fAKAOGGEFPN);
		}
		else
		{
			mEDHHEEDJBP.MMBIDCEALEK(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
		}
	}

	protected override void FGIGFEIJEMG()
	{
		base.FGIGFEIJEMG();
		OMOGFNILMLP = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		NPGLOBLBMMK();
		GNPMEPJBKBM();
		BECGLGNGOJH();
		MIELMNDMNKP(OJAPHCCAHGE: true, 1);
	}

	private void MGJOIGBDDPF(Action<LoopGridViewItem> FNDPOPNPFMI, Action<int, LoopGridViewItem> PLPAJEHLGFB)
	{
		FMOKGCEIBLE.FNDPOPNPFMI = FNDPOPNPFMI;
		FMOKGCEIBLE.PLPAJEHLGFB = PLPAJEHLGFB;
	}

	private void IBMHFGPPDBE(uint GIOGBPOAHOL, GJDLNEPIBDK OIALAHJEHLH)
	{
		for (int num = LKAKDFDGGGN.Count - 1; num >= 0; num--)
		{
			PJPNPDICAMG pJPNPDICAMG = LKAKDFDGGGN.get_Item(num);
			if (pJPNPDICAMG.LPMNBACOMDP == GIOGBPOAHOL && pJPNPDICAMG.NJFJFGNKMOL == OIALAHJEHLH)
			{
				LKAKDFDGGGN.RemoveAt(num);
			}
		}
	}

	private void KJLDMIPIEKC(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		ANJGPPHLCLF aNJGPPHLCLF = AGHFGLIDIAK(JFDBEBMJNEE);
		KMLOADLNMGB kMLOADLNMGB = (KMLOADLNMGB)HPPBJHDCLJE.DMLAAAJAFLL;
		kMLOADLNMGB.FNIIHAPIDGB(JFDBEBMJNEE, KPMDFHELGPO);
		kMLOADLNMGB.HACMGHNIMIE(aNJGPPHLCLF.HJANMMINPGN);
		kMLOADLNMGB.GHFBIPNAGJM(JFDBEBMJNEE != HMOBKKEIPKA);
	}

	private void PGOFOBOPIDA()
	{
		LDFGMCCAAPO.MMBIDCEALEK(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
		if (KMAFEBJOHGA(HHEDFFCLHCK, JBMEBNKDADL, out var GGELCJBEGHB))
		{
			LDFGMCCAAPO.BEMAMNEMKBJ(GGELCJBEGHB.IILPPJKCLIO);
			LDFGMCCAAPO.LFNCHMAJOPH(GGELCJBEGHB.FMGBEOFMIDM);
			int hGPEGKKJKDC = PFJFKJLKEDP.GJPCNIIEGBF(JOIECMJNKIB, (int)GGELCJBEGHB.FMGBEOFMIDM) + 1;
			LDFGMCCAAPO.EGLJGOFGGEE(hGPEGKKJKDC);
			LDFGMCCAAPO.ILPPGLBPLAA(GGELCJBEGHB.LGCHOCFKNFG, CMBGOOCBMDN, DBJECDIAIIF);
		}
		else
		{
			LDFGMCCAAPO.BEMAMNEMKBJ(uint.MaxValue);
			uint cFPDINLKEEA = BFGIIICFNLK(HHEDFFCLHCK, JBMEBNKDADL);
			LDFGMCCAAPO.LFNCHMAJOPH(cFPDINLKEEA);
			int hGPEGKKJKDC2 = PFJFKJLKEDP.GJPCNIIEGBF(JOIECMJNKIB, 0) + 1;
			LDFGMCCAAPO.EGLJGOFGGEE(hGPEGKKJKDC2);
			LDFGMCCAAPO.ILPPGLBPLAA(null, null, null);
		}
	}

	private void DBJECDIAIIF(ulong OOKNCEDFDAB)
	{
		if (!(DHNEPMDAFHN + 1.1f > Time.realtimeSinceStartup))
		{
			DHNEPMDAFHN = Time.realtimeSinceStartup;
			IHFNOEHLMPP(OOKNCEDFDAB);
		}
	}

	private void BECGLGNGOJH()
	{
		int iNBEPFFJIJG = HPAGFEFLCEJ();
		GDGBJPBNPLC(iNBEPFFJIJG);
		EBOAEGEBIAB();
		PGOFOBOPIDA();
		MJPGHMECBDF.CPJBEGADIPP();
		if (IBHPCPGMBAB.DIJPMCDBIFM)
		{
			MJPGHMECBDF.MLOGMAKDOEA(1);
			KIEFGIJJDDC(IDJOLHPECMD: false);
		}
		else
		{
			MJPGHMECBDF.MLOGMAKDOEA(0);
			KIEFGIJJDDC(IDJOLHPECMD: true);
		}
		EBPOFLJGDIC.DHNDPMHPEJB(FMOKGCEIBLE.transform);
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

	private void OJCLIFPNAKI(int CONEILLICCH, int JKGKBGCPPDN)
	{
		bool flag = CBFGJKFPOBG;
		IFEIJADIPFO(!flag);
		if (flag)
		{
			for (int i = 0; i < JKGKBGCPPDN; i++)
			{
				int jFDBEBMJNEE = i + CONEILLICCH;
				FMOKGCEIBLE.GDHKJHHKLAN(jFDBEBMJNEE);
			}
		}
		EBPOFLJGDIC.KNLHDKELCAF(FMOKGCEIBLE.transform);
	}

	private void NLONEIBILEI()
	{
		PGOFOBOPIDA();
		JNEOFFNONEJ();
		int num = OGPBJNNBKJD();
		PAGBIOFMGNJ(num, LDMHEHEFKNL: true);
		OJCLIFPNAKI(0, num);
	}

	private void PJOKFJAKDKA()
	{
		string mGECHKNIMJO = "Tab_FadeIn";
		AGAKLCLLJEN.EHMDJBPDNHP(IIELBLPBLKC, mGECHKNIMJO);
		AGAKLCLLJEN.CIAEDPEJOJI(IIELBLPBLKC, mGECHKNIMJO);
	}

	private void CMBGOOCBMDN(FAKAOGGEFPN OJMMBKNFBDC, GBFPBLJIDCP EJCDDLFFGEH)
	{
		if (!(JIBCDDGPPHK + 1.1f > Time.realtimeSinceStartup) && OJMMBKNFBDC != null && EJCDDLFFGEH != null)
		{
			JIBCDDGPPHK = Time.realtimeSinceStartup;
			CFFJGJFHMFJ cFFJGJFHMFJ = new CFFJGJFHMFJ();
			cFFJGJFHMFJ.OINLJGAIAHL = HHEDFFCLHCK;
			cFFJGJFHMFJ.OMPKIALFHKL = EJCDDLFFGEH.BJHIGAPDGBP;
			cFFJGJFHMFJ.JKOMPEJJNBC = OJMMBKNFBDC.EEKPIJAHOFK;
			cFFJGJFHMFJ.NLCEOGLCJCH = JBMEBNKDADL;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cFFJGJFHMFJ);
		}
	}

	private void EFIEHOPHEBG(Dictionary<GJDLNEPIBDK, MapField<uint, uint>> EOINLFGPKON)
	{
		NNNILBJNMKB = EOINLFGPKON;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		BJDMEAAHIAE();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		JBHOLICHCOC.FFBODONHIOJ();
		FMOKGCEIBLE.FFBODONHIOJ();
	}

	private void JHLAMOBIKJF(uint GIOGBPOAHOL, GJDLNEPIBDK OIALAHJEHLH, uint EFCEBNIHIPF, out bool LDMHEHEFKNL)
	{
		if (!IHCAKAAJGJI.TryGetValue(GIOGBPOAHOL, out var value))
		{
			value = new Dictionary<GJDLNEPIBDK, int>();
			IHCAKAAJGJI.Add(GIOGBPOAHOL, value);
		}
		value.TryGetValue(OIALAHJEHLH, out var value2);
		LDMHEHEFKNL = EFCEBNIHIPF != value2;
		value.set_Item(OIALAHJEHLH, (int)EFCEBNIHIPF);
	}

	private void ILICJACHFJA(BGLCCDPOBON CBJNHMPKKCN)
	{
		EFIEHOPHEBG(CBJNHMPKKCN);
		PGOFOBOPIDA();
	}

	private void LINDKPHPCGM(int JLILOHMHILB, int PEKPNJGJBBL)
	{
		(JBHOLICHCOC.LKJODPPBHEN(JLILOHMHILB).DMLAAAJAFLL as KMLOADLNMGB)?.GHFBIPNAGJM(IMBDBDFDNLH: true);
		(JBHOLICHCOC.LKJODPPBHEN(PEKPNJGJBBL).DMLAAAJAFLL as KMLOADLNMGB)?.GHFBIPNAGJM(IMBDBDFDNLH: false);
	}

	private void LNCODJKIEBH(POKHIPBEIFI CBJNHMPKKCN)
	{
		uint num = CBJNHMPKKCN.OINLJGAIAHL;
		GJDLNEPIBDK oIALAHJEHLH = CBJNHMPKKCN.NLCEOGLCJCH;
		BPHOHFFAMAH bPHOHFFAMAH = CBJNHMPKKCN.CBCONHANHBF;
		RepeatedField<BPHOHFFAMAH> repeatedField = CBJNHMPKKCN.LBPOADKAFHA;
		uint num2 = CBJNHMPKKCN.KPGNGBOPEAB;
		if (bPHOHFFAMAH != null)
		{
			LIEPIMJDAKH(num, oIALAHJEHLH, bPHOHFFAMAH);
			PGOFOBOPIDA();
		}
		bool LDMHEHEFKNL = false;
		if (repeatedField.Count > 0)
		{
			AELIFALBBJA(num, oIALAHJEHLH, num2, repeatedField.ToArray());
			ulong num3 = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM;
			BPHOHFFAMAH bPHOHFFAMAH2 = null;
			foreach (BPHOHFFAMAH item in repeatedField)
			{
				if (item.ELNACDAMPEL.EEKPIJAHOFK == num3)
				{
					bPHOHFFAMAH2 = item;
					break;
				}
			}
			if (bPHOHFFAMAH2 != null)
			{
				LIEPIMJDAKH(num, oIALAHJEHLH, bPHOHFFAMAH2);
				PGOFOBOPIDA();
			}
		}
		if (CBJNHMPKKCN.MGOOPEMIPCH != 0)
		{
			JHLAMOBIKJF(num, oIALAHJEHLH, CBJNHMPKKCN.MGOOPEMIPCH, out LDMHEHEFKNL);
		}
		if (num == HHEDFFCLHCK)
		{
			PAGBIOFMGNJ((int)CBJNHMPKKCN.MGOOPEMIPCH, LDMHEHEFKNL);
			OJCLIFPNAKI((int)(num2 - 1), repeatedField.Count);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		JBHOLICHCOC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mGridCtrl_WeaknessRoot");
		FJAPOGFHKIP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaknessIcon");
		FGDPAFIIIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaknessName");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		FMOKGCEIBLE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mGridCtrl_RankRoot");
		LHMPKPGDBCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RankSelf");
		AELBBLEEDKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotEmpty");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		BLDEOIBJPAG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Type");
		NCDFEKJBIBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPsContainer_Detail");
		ELIGCDGAJHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPsContainer_Formation");
	}

	private void PKBKGFGNFBL(List<ANJGPPHLCLF> JOLDLIMEEJI, int HEOBKHELGFA, GJDLNEPIBDK OIALAHJEHLH)
	{
		JBMEBNKDADL = OIALAHJEHLH;
		this.JOLDLIMEEJI = JOLDLIMEEJI;
		if (JOLDLIMEEJI == null || JOLDLIMEEJI.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("数据初始化失败!!!!!!");
		}
		ICMBPMPAKOF(HEOBKHELGFA);
	}

	private void KCKHOBOCKLO(Action<LoopGridViewItem> FNDPOPNPFMI, Action<int, LoopGridViewItem> PLPAJEHLGFB)
	{
		JBHOLICHCOC.FNDPOPNPFMI = FNDPOPNPFMI;
		JBHOLICHCOC.PLPAJEHLGFB = PLPAJEHLGFB;
	}

	private uint BFGIIICFNLK(uint GIOGBPOAHOL, GJDLNEPIBDK OIALAHJEHLH)
	{
		if (!NNNILBJNMKB.TryGetValue(OIALAHJEHLH, out var value))
		{
			return 0u;
		}
		value.TryGetValue(GIOGBPOAHOL, out var value2);
		return value2;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		LoopGridViewItem loopGridViewItem = JBHOLICHCOC.LKJODPPBHEN(HMOBKKEIPKA);
		EBPOFLJGDIC.JDDIIOKDCEM(JBHOLICHCOC.transform as RectTransform, loopGridViewItem.transform);
	}

	private void BJDMEAAHIAE()
	{
		GCOGKFLDMOE -= Time.unscaledDeltaTime;
		if (GCOGKFLDMOE < 0f && LKAKDFDGGGN.Count > 0 && !OMOGFNILMLP)
		{
			int index = LKAKDFDGGGN.Count - 1;
			PJPNPDICAMG pJPNPDICAMG = LKAKDFDGGGN.get_Item(index);
			MIAAKIBLPDG(pJPNPDICAMG.LPMNBACOMDP, pJPNPDICAMG.OCDHCBCPJLK, pJPNPDICAMG.GKAJGGPDEPI, pJPNPDICAMG.CIHOBLAFLGL, pJPNPDICAMG.NJFJFGNKMOL);
			LKAKDFDGGGN.RemoveAt(index);
			GCOGKFLDMOE = 1.1f;
		}
	}

	private void GBMGNKJEICH()
	{
	}

	private void PFEMBMAOLCI(NFKDDJOHFNJ DGENDJHBAOM)
	{
		JIALKFDIBKI CS_0024_003C_003E8__locals23 = new JIALKFDIBKI();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		if (!DGENDJHBAOM.JOECGJJLBAB)
		{
			PDOCNHDPILG.LMNJKPJOPIG(390526);
			return;
		}
		CS_0024_003C_003E8__locals23.whoId = DGENDJHBAOM.JKOMPEJJNBC;
		HACMPHIEALO.HGIINDANFJH(DGENDJHBAOM.NNLNCDFHMCM, null, out CS_0024_003C_003E8__locals23.missingInfos, out CS_0024_003C_003E8__locals23.copyGunInfos, out CS_0024_003C_003E8__locals23.gunIds);
		HACMPHIEALO.HDHHKGONGBC(CS_0024_003C_003E8__locals23.whoId, CS_0024_003C_003E8__locals23.gunIds, IPJEBGDPLAL.StakeScoreStage);
		FNCDBEGICKL.GJFLKEGDGGO lCHDHKPOFMB = FNCDBEGICKL.GJFLKEGDGGO.KHFLNGLLOPF((int copyIndex, List<uint> formationIds) =>
		{
			AONLKDFPCDL CS_0024_003C_003E8__locals21 = new AONLKDFPCDL();
			CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals23;
			CS_0024_003C_003E8__locals21.formationIds = formationIds;
			if (CS_0024_003C_003E8__locals23.missingInfos != null)
			{
				BOIEDEKHAPJ.JHKEPIJKCDB lCHDHKPOFMB2 = BOIEDEKHAPJ.JHKEPIJKCDB.OACDILKFKNL(CS_0024_003C_003E8__locals23.missingInfos, () =>
				{
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.whoId, CS_0024_003C_003E8__locals21.formationIds, CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.copyGunInfos);
				}, () =>
				{
					HACMPHIEALO.HCGHKOGNJPI(CS_0024_003C_003E8__locals23.whoId, CS_0024_003C_003E8__locals23.gunIds, IPJEBGDPLAL.StakeScoreStage);
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationCopyHintDialog, lCHDHKPOFMB2);
			}
			else
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals23.whoId, CS_0024_003C_003E8__locals21.formationIds, CS_0024_003C_003E8__locals23.copyGunInfos);
			}
		}, 390515);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationDetailsDialog, lCHDHKPOFMB);
	}

	private void ICMBPMPAKOF(int EOLDEDOJMHK)
	{
		if (EOLDEDOJMHK >= JOLDLIMEEJI.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC("索引越界, weaknessIndex:{0}", EOLDEDOJMHK);
			EOLDEDOJMHK = 0;
		}
		ANJGPPHLCLF aNJGPPHLCLF = JOLDLIMEEJI.get_Item(EOLDEDOJMHK);
		if (HMOBKKEIPKA == EOLDEDOJMHK)
		{
			ICGIBJMKKJL.HCACLDKOOCC("重复选择当前弱点, id:{0}", aNJGPPHLCLF.IHCHOJFOAAJ);
			return;
		}
		HMOBKKEIPKA = EOLDEDOJMHK;
		JOIECMJNKIB = LKPKEOCIFAI.LDJCMOIHKFN.GetDataById(aNJGPPHLCLF.FGFDEEDIBAO[0]);
		HHEDFFCLHCK = aNJGPPHLCLF.IHCHOJFOAAJ;
	}

	private void EPGCFBOLHDO(string LOFOELMBDBM)
	{
		AGAKLCLLJEN.MEGBENKDIPG(FGDPAFIIIPG, LOFOELMBDBM);
	}

	private void BMDJEJDMPMD(string OLPCICIDGCH)
	{
		Sprite iFECOKPIPNB = APCFNMEIDEM.CBCCOEEJCOB(OLPCICIDGCH);
		AGAKLCLLJEN.JCDBOJLIDBB(FJAPOGFHKIP, iFECOKPIPNB);
	}

	private void KCADCMFCLFJ(int CHIHCKBGDBK)
	{
		int num = JMIDJCAMNPO();
		int num2 = OGPBJNNBKJD();
		if (CHIHCKBGDBK >= num2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("渲染长度不应该大于排行榜总长度, renderIndex:{0}, rankCount:{1}", CHIHCKBGDBK, num2);
			return;
		}
		int num3 = CHIHCKBGDBK / 12 * 12 + 1;
		if (num3 > num && num3 <= num2)
		{
			MIELMNDMNKP(OJAPHCCAHGE: false, num3);
		}
		if (num3 < num)
		{
			if (num < num2 && CHIHCKBGDBK > num - 4)
			{
				MIELMNDMNKP(OJAPHCCAHGE: false, num);
			}
			if (FCPAIJIANMF(CHIHCKBGDBK) == null)
			{
				MIELMNDMNKP(OJAPHCCAHGE: false, num3, 12, KOIOGLNOFPH: true);
			}
		}
	}

	private void PCLNMNKMMAF()
	{
	}

	private void JNEOFFNONEJ()
	{
		FMOKGCEIBLE.ACJOBJIEFBO();
	}

	private BPHOHFFAMAH FCPAIJIANMF(int JFDBEBMJNEE)
	{
		if (!NFCIIAIPHAI(out var MDCAICEEGNN))
		{
			return null;
		}
		int num = JMIDJCAMNPO();
		if (JFDBEBMJNEE >= num)
		{
			return null;
		}
		return MDCAICEEGNN[JFDBEBMJNEE];
	}

	private ushort IHFNOEHLMPP(ulong OOKNCEDFDAB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		INGPIOABLNI iNGPIOABLNI = new INGPIOABLNI();
		iNGPIOABLNI.NLCEOGLCJCH = JBMEBNKDADL;
		iNGPIOABLNI.OINLJGAIAHL = HHEDFFCLHCK;
		iNGPIOABLNI.JKOMPEJJNBC = OOKNCEDFDAB;
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iNGPIOABLNI, JJKNCOLEFOO);
	}

	private void NFDPKOJAKIC(out int BIGKMNMFNLC)
	{
		string key = IJNGNNBCAON.PIJJJKMCLNF("LastTargetPracticeRankWeaknessSelect");
		BIGKMNMFNLC = PlayerPrefs.GetInt(key, 0);
	}

	private void IFEIJADIPFO(bool JCKLKPMBLED)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(ABDALNLHEPI, JCKLKPMBLED);
		AGAKLCLLJEN.FPNPPHIPMGF(AELBBLEEDKE, !JCKLKPMBLED);
	}

	private void MIELMNDMNKP(bool OJAPHCCAHGE, int CONEILLICCH, int JKGKBGCPPDN = 12, bool KOIOGLNOFPH = false)
	{
		int num = Mathf.Clamp(CONEILLICCH, 1, 100);
		int num2 = Mathf.Clamp(JKGKBGCPPDN, 0, 30);
		int num3 = Mathf.Clamp(num + num2 - 1, num, 100);
		bool flag = true;
		for (int i = 0; i < num2; i++)
		{
			int jFDBEBMJNEE = i + num - 1;
			if (FCPAIJIANMF(jFDBEBMJNEE) == null)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			if (OJAPHCCAHGE)
			{
				BFEKGIHCDGM();
			}
		}
		else if (num3 >= num && num <= 100 && (num3 >= JMIDJCAMNPO() || KOIOGLNOFPH))
		{
			uint hHEDFFCLHCK = HHEDFFCLHCK;
			uint num4 = (uint)num;
			uint num5 = (uint)num3;
			GJDLNEPIBDK jBMEBNKDADL = JBMEBNKDADL;
			if (!LELNMHNINPL(hHEDFFCLHCK, OJAPHCCAHGE, num4, num5, jBMEBNKDADL))
			{
				PJPNPDICAMG item = new PJPNPDICAMG
				{
					LPMNBACOMDP = hHEDFFCLHCK,
					GKAJGGPDEPI = num4,
					CIHOBLAFLGL = num5,
					OCDHCBCPJLK = OJAPHCCAHGE,
					NJFJFGNKMOL = jBMEBNKDADL
				};
				LKAKDFDGGGN.Add(item);
			}
		}
	}

	private void EBOAEGEBIAB()
	{
		ANJGPPHLCLF aNJGPPHLCLF = AGHFGLIDIAK(HMOBKKEIPKA);
		EPGCFBOLHDO(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(397014), aNJGPPHLCLF.LOFOELMBDBM.EFBNCCHMFCE));
		BMDJEJDMPMD(aNJGPPHLCLF.HJANMMINPGN);
	}

	private ANJGPPHLCLF AGHFGLIDIAK(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= JOLDLIMEEJI.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC("索引越界, weaknessIndex:{0}", JFDBEBMJNEE);
			return null;
		}
		return JOLDLIMEEJI.get_Item(JFDBEBMJNEE);
	}

	public BDJCNPDMCME(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void JEJPBGGCGDA(int MKMECBCAONH)
	{
		OMOGFNILMLP = false;
	}

	private bool LELNMHNINPL(uint GIOGBPOAHOL, bool OJAPHCCAHGE, uint CONEILLICCH, uint JCECOLIPJCB, GJDLNEPIBDK NJFJFGNKMOL)
	{
		bool flag = false;
		int num = -1;
		foreach (PJPNPDICAMG item2 in LKAKDFDGGGN)
		{
			num++;
			if (item2.LPMNBACOMDP == GIOGBPOAHOL && item2.OCDHCBCPJLK == OJAPHCCAHGE && item2.GKAJGGPDEPI == CONEILLICCH && item2.CIHOBLAFLGL == JCECOLIPJCB && item2.NJFJFGNKMOL == NJFJFGNKMOL)
			{
				flag = true;
				break;
			}
		}
		if (flag && num != LKAKDFDGGGN.Count - 1)
		{
			PJPNPDICAMG item = LKAKDFDGGGN.get_Item(num);
			LKAKDFDGGGN.RemoveAt(num);
			LKAKDFDGGGN.Add(item);
		}
		return flag;
	}

	private int HPAGFEFLCEJ()
	{
		if (JOLDLIMEEJI == null)
		{
			return 0;
		}
		return JOLDLIMEEJI.Count;
	}

	private void GNPMEPJBKBM()
	{
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, NCDFEKJBIBL.transform, PCLNMNKMMAF);
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, ELIGCDGAJHH.transform, GBMGNKJEICH);
		AGAKLCLLJEN.IBMAIAPBOFM(OMBLGEKENFA, LGAPNPIOIEO);
		CPABNECANMF(KeyCode.Escape, OMBLGEKENFA);
		LPODCIIGHID.LAJFHCIHOJL<POKHIPBEIFI>(AFKDMDMGOAJ.MsgScTargetBossGetRank, LNCODJKIEBH);
		LPODCIIGHID.LAJFHCIHOJL<KJIJDJJBKMD>(AFKDMDMGOAJ.MsgScTargetBossGunDetail, CDJOPJIEFOJ);
		LPODCIIGHID.LAJFHCIHOJL<BGLCCDPOBON>(AFKDMDMGOAJ.MsgScTargetBossGetInfo, ILICJACHFJA);
		LPODCIIGHID.LAJFHCIHOJL<NFKDDJOHFNJ>(AFKDMDMGOAJ.MsgScTargetBossGunDetailList, PFEMBMAOLCI);
	}

	private void KIEFGIJJDDC(bool IDJOLHPECMD)
	{
		BLDEOIBJPAG.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public ushort DGAACDLMFAC(uint JONOLPJOCKG, List<HACMPHIEALO.JCKFOPOPHJN> AGPKHECDENL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0003: Unknown opcode: 0xF0*/;
	}

	private void OHDDBFBPDCJ(LoopGridViewItem HPPBJHDCLJE)
	{
		MEDHHEEDJBP item = (MEDHHEEDJBP)(HPPBJHDCLJE.DMLAAAJAFLL = new MEDHHEEDJBP(HPPBJHDCLJE.transform));
		CFDEIGOPNNN.Add(item);
	}

	private void LGAPNPIOIEO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void MPCNKJNKGOL()
	{
		Dictionary<GJDLNEPIBDK, MapField<uint, uint>> eOINLFGPKON = (Dictionary<GJDLNEPIBDK, MapField<uint, uint>>)MMCIMBBDCPD.CEGOMBCLFEM;
		EFIEHOPHEBG(eOINLFGPKON);
		List<ANJGPPHLCLF> jOLDLIMEEJI = PFJFKJLKEDP.LNEMPFNFIBC();
		int BIGKMNMFNLC = 0;
		NFDPKOJAKIC(out BIGKMNMFNLC);
		PKBKGFGNFBL(jOLDLIMEEJI, BIGKMNMFNLC, GJDLNEPIBDK.TargetBossPureTeam);
	}

	private void HHMDIMBMMCE(uint GIOGBPOAHOL, GJDLNEPIBDK OIALAHJEHLH, int CCFNJIAIHMB)
	{
		if (!FCMKEJAMJLK.TryGetValue(GIOGBPOAHOL, out var value))
		{
			value = new Dictionary<GJDLNEPIBDK, int>();
			FCMKEJAMJLK.Add(GIOGBPOAHOL, value);
		}
		value.set_Item(OIALAHJEHLH, CCFNJIAIHMB);
	}

	private void EFIEHOPHEBG(BGLCCDPOBON CBJNHMPKKCN)
	{
		NNNILBJNMKB.set_Item(GJDLNEPIBDK.TargetBoss, CBJNHMPKKCN.NNNILBJNMKB);
		NNNILBJNMKB.set_Item(GJDLNEPIBDK.TargetBossPureTeam, CBJNHMPKKCN.PAJOGBPAADF);
	}

	private void AELIFALBBJA(uint GIOGBPOAHOL, GJDLNEPIBDK OIALAHJEHLH, uint CONEILLICCH, BPHOHFFAMAH[] FAGMGGJEEDO)
	{
		if (!DEJMFKLDFLE.TryGetValue(GIOGBPOAHOL, out var value))
		{
			value = new Dictionary<GJDLNEPIBDK, BPHOHFFAMAH[]>();
			DEJMFKLDFLE.Add(GIOGBPOAHOL, value);
		}
		if (!value.TryGetValue(OIALAHJEHLH, out var value2))
		{
			value2 = new BPHOHFFAMAH[100];
			value.Add(OIALAHJEHLH, value2);
		}
		HHMDIMBMMCE(GIOGBPOAHOL, OIALAHJEHLH, (int)(CONEILLICCH - 1 + FAGMGGJEEDO.Length));
		Array.Copy(FAGMGGJEEDO, 0L, value2, CONEILLICCH - 1, FAGMGGJEEDO.Length);
	}

	private void NPGLOBLBMMK()
	{
		KCKHOBOCKLO(HJMDLKHGMIC, KJLDMIPIEKC);
		MGJOIGBDDPF(OHDDBFBPDCJ, EJKCAFNNNMK);
		LDFGMCCAAPO = new MEDHHEEDJBP(LHMPKPGDBCJ);
		for (int i = 0; i < 2; i++)
		{
			MMNJLICKGNF pKLEOMAJGNO = new MMNJLICKGNF(BLDEOIBJPAG.JBJILGPFMHJ().GetComponent<RectTransform>());
			MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO);
		}
		MJPGHMECBDF.LFGFNNMLBCC(CEIHLGJMMKH);
	}

	public void JEPJMFBDAPM(ulong OOKNCEDFDAB, uint JONOLPJOCKG, List<HACMPHIEALO.JCKFOPOPHJN> AGPKHECDENL)
	{
		FGNDDKKGKFG CS_0024_003C_003E8__locals16 = new FGNDDKKGKFG();
		CS_0024_003C_003E8__locals16.copyGunInfos = AGPKHECDENL;
		CS_0024_003C_003E8__locals16.whoId = OOKNCEDFDAB;
		CS_0024_003C_003E8__locals16.formationId = JONOLPJOCKG;
		if (CS_0024_003C_003E8__locals16.formationId == 0)
		{
			if (CS_0024_003C_003E8__locals16.copyGunInfos.Count == 0)
			{
				return;
			}
			List<HACMPHIEALO.JCKFOPOPHJN> aGPKHECDENL = HACMPHIEALO.DKMIILDIOJI(CS_0024_003C_003E8__locals16.copyGunInfos);
			DGAACDLMFAC(CS_0024_003C_003E8__locals16.formationId, aGPKHECDENL, (int errorcodeno) =>
			{
				if (errorcodeno == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390519)));
					List<uint> eGEPAPIPAOE = HACMPHIEALO.JCKFOPOPHJN.ECFMKHIMGBC(CS_0024_003C_003E8__locals16.copyGunInfos);
					HACMPHIEALO.MHGKGEDFLHH(CS_0024_003C_003E8__locals16.whoId, eGEPAPIPAOE, CS_0024_003C_003E8__locals16.formationId, IPJEBGDPLAL.StakeScoreStage);
				}
			});
			return;
		}
		if (!DMAIBPDOCDD.PLFEPCEOJHB.IPPDHFNJJHL((int)(CS_0024_003C_003E8__locals16.formationId - 1), out var GBBGJIHLGHK))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"没有找到对应编队, formationId:{CS_0024_003C_003E8__locals16.formationId}");
			return;
		}
		List<HACMPHIEALO.JCKFOPOPHJN> gBHGCBDFLID = HACMPHIEALO.LHEDGHELNEO(CS_0024_003C_003E8__locals16.copyGunInfos);
		GBBGJIHLGHK.FEPIFGODLBC(gBHGCBDFLID);
		DMAIBPDOCDD.PLFEPCEOJHB.ILNFMPMFFIK(GBBGJIHLGHK, (int errorcodeno) =>
		{
			if (errorcodeno == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390519)));
				List<uint> eGEPAPIPAOE = HACMPHIEALO.JCKFOPOPHJN.ECFMKHIMGBC(CS_0024_003C_003E8__locals16.copyGunInfos);
				HACMPHIEALO.MHGKGEDFLHH(CS_0024_003C_003E8__locals16.whoId, eGEPAPIPAOE, CS_0024_003C_003E8__locals16.formationId, IPJEBGDPLAL.StakeScoreStage);
			}
		});
	}

	private void GDGBJPBNPLC(int INBEPFFJIJG, bool LDMHEHEFKNL = true)
	{
		JBHOLICHCOC.FHFAPLPACHG(INBEPFFJIJG);
		if (LDMHEHEFKNL)
		{
			JBHOLICHCOC.HCGEOCMKBIB();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
