using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFBLPHNKEGB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int PLNDEKDFFBJ = -1;

	private List<ADFEIBNANCI> MBPJKKEPNPM = new List<ADFEIBNANCI>();

	private List<GKIDFDOPNIL> DFBNPEPCMMP = new List<GKIDFDOPNIL>();

	private int GCCANKMNDME;

	private int DMPCDNEFJNK;

	private bool ENGNDAMDIIO;

	private float CEJPBOIPKFO;

	private float IAEPDALDNAG;

	private int LBANCKAKHHC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private Text ALECGJNLLNK;

	private GFButton CIPIODIKLLF;

	private GFButton BGPFGMGDCIC;

	private GFButton OIMPCBNCKEJ;

	private GFButton GHDMDAPFCCB;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform CFIKHBDMCDP;

	private RectTransform ALODMFEDOBN;

	private RectTransform DDMHMDBDMNP;

	private RectTransform OMEAOFOHOIG;

	private ScrollListChild FAALMOIFKAC;

	private Component ACMHOLFIKCH;

	private RectTransform GIIFKJBLMOG;

	private RectTransform NIEIKMGILCG;

	private RectTransform BIADDINIJDP;

	private Image GOOPBGDABOI;

	private Image FOBCCEGPHCE;

	private Image PIEJKINCHIB;

	private Image AGOKBDPADPF;

	private RectTransform OHKAIAMIHAE;

	private RectTransform KOHKHIFGGOE;

	private Animator KNLOEPNJDIK;

	private Button DDEOABANBJP;

	private GFButton GGMOOAPGDEF;

	private Animator KBHCFONAGAM;

	private RectTransform HDNOCBKKKCH;

	private RectTransform FJHBGEKFMPH;

	private RectTransform HCLKAEMHKOC;

	private Image FDDLDACIDGD;

	private Text JHFBINHKACH;

	[CompilerGenerated]
	private void EGJAMPOFOPF()
	{
		EMOOBOGFKKO();
	}

	private void GEGAOBODHOE(ADFEIBNANCI PBMFKDIEAPF)
	{
		bool jLDANEKNAAH = Singleton<COGHNFFEMCF>.Instance.EHDHLJFCMGO(PBMFKDIEAPF.NFNNCOGKONI);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
		bool flag = Singleton<COGHNFFEMCF>.Instance.CNBGIMDLMLG(PBMFKDIEAPF.NFNNCOGKONI);
		FJHBGEKFMPH.KJKHOEOBEPE(flag);
		HCLKAEMHKOC.KJKHOEOBEPE(!flag);
		bool flag2 = Singleton<COGHNFFEMCF>.Instance.LAALKEDPJOP(PBMFKDIEAPF.NFNNCOGKONI);
		JHFBINHKACH.text = (flag2 ? HOMJKCMHFCE.OEFJKLGKDEC(801722) : HOMJKCMHFCE.OEFJKLGKDEC(801721));
		ADFEIBNANCI dataById = LKPKEOCIFAI.FJEMBNGAPPC.GetDataById(PBMFKDIEAPF.NFNNCOGKONI);
		FDDLDACIDGD.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.AFFOJMAEIAG);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DNBBEIKFFEO();
		MPCNKJNKGOL();
		KEKFIFLPMGN();
		DHBHJDMFHJP();
	}

	private void HANFMEFLAJP(ADFEIBNANCI PBMFKDIEAPF)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(PBMFKDIEAPF.NFNNCOGKONI);
		LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.AHIMLLJCLLP);
		bool flag = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.AHIMLLJCLLP) != null;
		if (!Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(PBMFKDIEAPF.NFNNCOGKONI))
		{
			GIIFKJBLMOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			NIEIKMGILCG.KJKHOEOBEPE(JLDANEKNAAH: true);
			BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (!flag)
		{
			GIIFKJBLMOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			NIEIKMGILCG.KJKHOEOBEPE(JLDANEKNAAH: false);
			BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			GIIFKJBLMOG.KJKHOEOBEPE(JLDANEKNAAH: true);
			NIEIKMGILCG.KJKHOEOBEPE(JLDANEKNAAH: false);
			BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		GOOPBGDABOI.sprite = APCFNMEIDEM.MGGJNHNKJGO(dataById.AHIMLLJCLLP, "Img_LobbySkinWeddingDress_Title");
		PIEJKINCHIB.sprite = APCFNMEIDEM.MGGJNHNKJGO(dataById.AHIMLLJCLLP, "Img_LobbySkinWeddingDress_Name");
		FOBCCEGPHCE.sprite = APCFNMEIDEM.MGGJNHNKJGO(dataById.AHIMLLJCLLP, "Img_LobbySkinWeddingDress_Chr");
		OCIGIIKNIEB(PBMFKDIEAPF);
		GEGAOBODHOE(PBMFKDIEAPF);
	}

	public static void MAEHHBNLPMP(Action MLKMDFKFHGE = null)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbySkinWeddingDressPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, MLKMDFKFHGE);
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		GKIDFDOPNIL iMBDBDFDNLH = new GKIDFDOPNIL(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EMOOBOGFKKO()
	{
		int num = 0;
		foreach (ADFEIBNANCI item in MBPJKKEPNPM)
		{
			if (Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(item.NFNNCOGKONI))
			{
				num++;
			}
		}
		if (num != GCCANKMNDME)
		{
			DMPCDNEFJNK = num;
			ENGNDAMDIIO = true;
			CEJPBOIPKFO = 0f;
			KNLOEPNJDIK.SetTrigger("Progress_Up");
			Singleton<ELCLECKEIGP>.Instance.KJPIHMMJCPC();
		}
		else
		{
			ENGNDAMDIIO = false;
		}
	}

	public KFBLPHNKEGB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void DHBHJDMFHJP()
	{
		int num = 0;
		foreach (ADFEIBNANCI item in MBPJKKEPNPM)
		{
			if (Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(item.NFNNCOGKONI))
			{
				num++;
			}
		}
		GCCANKMNDME = num - Singleton<ELCLECKEIGP>.Instance.NLJBKCICMDN.Count;
		KOHKHIFGGOE.KJKHOEOBEPE(GCCANKMNDME >= MBPJKKEPNPM.Count);
		ALECGJNLLNK.text = $"{GCCANKMNDME}/{MBPJKKEPNPM.Count}";
		float num2 = (float)GCCANKMNDME / (float)MBPJKKEPNPM.Count;
		AGOKBDPADPF.fillAmount = num2;
		float y = Mathf.Lerp(-62f, 10f, num2);
		OHKAIAMIHAE.anchoredPosition = new Vector2(OHKAIAMIHAE.anchoredPosition.x, y);
	}

	private void BAKJLBOOAIM(GameObject PJIBLJBPEAO)
	{
		GCCANKMNDME = 0;
		foreach (ADFEIBNANCI item in MBPJKKEPNPM)
		{
			if (Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(item.NFNNCOGKONI))
			{
				GCCANKMNDME++;
			}
		}
		KJNPAFPFNPA.KOAHOBGKCPK kOAHOBGKCPK = new KJNPAFPFNPA.KOAHOBGKCPK
		{
			LCGJGHODNLB = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ).NFNNCOGKONI,
			NGLFBDAEJCB = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ).BBHADLCJJBB
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyBuyDialog, kOAHOBGKCPK);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OCIGIIKNIEB(ADFEIBNANCI OKOHJMONMDH)
	{
		IAEPDALDNAG = 0f;
		if (OKOHJMONMDH.ADALPGJPHEM.Count <= 1)
		{
			LBANCKAKHHC = (int)OKOHJMONMDH.ADALPGJPHEM[0];
		}
		else if (LBANCKAKHHC == 0)
		{
			int index = UnityEngine.Random.Range(0, OKOHJMONMDH.ADALPGJPHEM.Count);
			LBANCKAKHHC = (int)OKOHJMONMDH.ADALPGJPHEM[index];
		}
		else
		{
			int index2;
			do
			{
				index2 = UnityEngine.Random.Range(0, OKOHJMONMDH.ADALPGJPHEM.Count);
			}
			while (LBANCKAKHHC == OKOHJMONMDH.ADALPGJPHEM[index2]);
			LBANCKAKHHC = (int)OKOHJMONMDH.ADALPGJPHEM[index2];
		}
		BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(LBANCKAKHHC);
		KNLOEPNJDIK.SetTrigger("Text_FadeIn");
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		GKIDFDOPNIL obj = OIAPNLFMIFI.DMLAAAJAFLL as GKIDFDOPNIL;
		obj.PKBKGFGNFBL(MBPJKKEPNPM.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, EHBFICGNFFB);
		obj.NKKEJDKGIKJ(PLNDEKDFFBJ == JFDBEBMJNEE);
	}

	private void GGDIOGELLHC()
	{
		DFBNPEPCMMP.Clear();
		FAALMOIFKAC.PNIJEOPHBEE();
		for (int i = 0; i < MBPJKKEPNPM.Count; i++)
		{
			GKIDFDOPNIL gKIDFDOPNIL = new GKIDFDOPNIL(FAALMOIFKAC.JBJILGPFMHJ());
			gKIDFDOPNIL.PKBKGFGNFBL(MBPJKKEPNPM.get_Item(i), i, EHBFICGNFFB);
			gKIDFDOPNIL.NKKEJDKGIKJ(PLNDEKDFFBJ == i);
			DFBNPEPCMMP.Add(gKIDFDOPNIL);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CIPIODIKLLF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArrowL");
		BGPFGMGDCIC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArrowR");
		OIMPCBNCKEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Play");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CFIKHBDMCDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_TipL");
		ALODMFEDOBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_TipR");
		DDMHMDBDMNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPointTipL");
		OMEAOFOHOIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPointTipR");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<Component>("mSuperGridScrollerController_GrpChrList");
		GIIFKJBLMOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Play");
		NIEIKMGILCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		GOOPBGDABOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Name");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		PIEJKINCHIB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Name_1");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		OHKAIAMIHAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLine");
		KOHKHIFGGOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Full");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DDEOABANBJP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Change");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		KBHCFONAGAM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Reward");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FJHBGEKFMPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReceived");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		JHFBINHKACH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardName");
	}

	[CompilerGenerated]
	private void MCDHALDAILC(object BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		JKLJLBPPMHH();
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(OIMPCBNCKEJ).onClick = HEDAHDLFMHD;
		MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = BAKJLBOOAIM;
		MHCKECCEIAH.DCCGIKDBLPO(DDEOABANBJP).onClick = BCDJGAOPHJP;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = FKKHFNPNKLA;
	}

	private void CPBOPKLDCHF(uint JACONMNICNN)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		bool flag = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.AHIMLLJCLLP) != null;
		bool flag2 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(JACONMNICNN);
		if (flag & flag2)
		{
			Singleton<ELCLECKEIGP>.Instance.JGIOGHBNKBO(JACONMNICNN);
			Singleton<ELCLECKEIGP>.Instance.OKKBGNFIDFH(JACONMNICNN);
		}
		else
		{
			Singleton<ELCLECKEIGP>.Instance.JGIOGHBNKBO(JACONMNICNN);
		}
	}

	private void JKLJLBPPMHH()
	{
		if (Singleton<ELCLECKEIGP>.Instance.NLJBKCICMDN.Count > 0)
		{
			AGLOLOBBKMN.JGHAJABOKBB lCHDHKPOFMB = new AGLOLOBBKMN.JGHAJABOKBB
			{
				CHEMDMICIOP = new List<uint>(Singleton<ELCLECKEIGP>.Instance.NLJBKCICMDN),
				JFPNLPHGMGC = () =>
				{
					EMOOBOGFKKO();
				}
			};
			Singleton<ELCLECKEIGP>.Instance.KJPIHMMJCPC();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbySkinWeddingUnlockDialog, lCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private void LOOFPEANHOP()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		ADFEIBNANCI aDFEIBNANCI = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ);
		CPBOPKLDCHF(aDFEIBNANCI.NFNNCOGKONI);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AKHEBMGDLLL(aDFEIBNANCI.IOEOPLEFHBJ, aDFEIBNANCI.NFNNCOGKONI);
		Singleton<COGHNFFEMCF>.Instance.KKBBENLHFEP(aDFEIBNANCI.NFNNCOGKONI);
	}

	protected override void FALCDMCOLAO()
	{
		uint jACONMNICNN = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ).NFNNCOGKONI;
		CPBOPKLDCHF(jACONMNICNN);
		base.FALCDMCOLAO();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: false);
	}

	private void HEDAHDLFMHD(GameObject PJIBLJBPEAO)
	{
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.ALMDFNGMAJH, KLDJMLMACHB.IsoWedding);
		OBBAHOMKLNP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.AGHPPJKMKIN(HAMJCPFIONN: false);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.333f, () =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			ADFEIBNANCI aDFEIBNANCI = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ);
			CPBOPKLDCHF(aDFEIBNANCI.NFNNCOGKONI);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AKHEBMGDLLL(aDFEIBNANCI.IOEOPLEFHBJ, aDFEIBNANCI.NFNNCOGKONI);
			Singleton<COGHNFFEMCF>.Instance.KKBBENLHFEP(aDFEIBNANCI.NFNNCOGKONI);
		}, Ease.Linear, EECHJBEKAJE: false);
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
		Singleton<MessageSystemEx>.Instance.SendMessage(41321u, 0);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (BFNMHCFDELN != APPKLJPNHMB.Show)
		{
			return;
		}
		MAGKGCLABNP();
		if (ENGNDAMDIIO && CEJPBOIPKFO <= 1f)
		{
			CEJPBOIPKFO += Time.deltaTime;
			float hNCOOLDLPDC = Mathf.Clamp01(CEJPBOIPKFO / 1f);
			JONMCMPPKML(GCCANKMNDME, DMPCDNEFJNK, hNCOOLDLPDC);
			if (CEJPBOIPKFO >= 1f)
			{
				ENGNDAMDIIO = false;
				GCCANKMNDME = DMPCDNEFJNK;
			}
		}
	}

	private void EHBFICGNFFB(GKIDFDOPNIL OIAPNLFMIFI)
	{
		uint jACONMNICNN = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ).NFNNCOGKONI;
		CPBOPKLDCHF(jACONMNICNN);
		PLNDEKDFFBJ = OIAPNLFMIFI.JGHOMMNALCB;
		foreach (GKIDFDOPNIL item in DFBNPEPCMMP)
		{
			item?.NKKEJDKGIKJ(item.JGHOMMNALCB == PLNDEKDFFBJ);
		}
		HANFMEFLAJP(OIAPNLFMIFI.HLBEMDFFEFE);
	}

	private void JONMCMPPKML(int ABLMEECPNBD, int JDDJFLGAFHK, float HNCOOLDLPDC)
	{
		float num = Mathf.Lerp(ABLMEECPNBD, JDDJFLGAFHK, HNCOOLDLPDC);
		AGOKBDPADPF.fillAmount = num / (float)MBPJKKEPNPM.Count;
		ALECGJNLLNK.text = $"{JDDJFLGAFHK}/{MBPJKKEPNPM.Count}";
		KOHKHIFGGOE.KJKHOEOBEPE(JDDJFLGAFHK >= MBPJKKEPNPM.Count);
		float y = Mathf.Lerp(-62f, 10f, num / (float)MBPJKKEPNPM.Count);
		OHKAIAMIHAE.anchoredPosition = new Vector2(OHKAIAMIHAE.anchoredPosition.x, y);
	}

	private void MAGKGCLABNP()
	{
		IAEPDALDNAG += Time.deltaTime;
		ADFEIBNANCI aDFEIBNANCI = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ);
		if (IAEPDALDNAG >= (float)aDFEIBNANCI.FIKGBNBAOAI)
		{
			OCIGIIKNIEB(aDFEIBNANCI);
		}
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		ADFEIBNANCI aDFEIBNANCI = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ);
		if (Singleton<COGHNFFEMCF>.Instance.LAALKEDPJOP(aDFEIBNANCI.NFNNCOGKONI))
		{
			Singleton<COGHNFFEMCF>.Instance.GGPCGFIGDGM(aDFEIBNANCI.NFNNCOGKONI, (int code) =>
			{
				if (code == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG();
				}
			});
		}
		else
		{
			ADFEIBNANCI dataById = LKPKEOCIFAI.FJEMBNGAPPC.GetDataById(aDFEIBNANCI.NFNNCOGKONI);
			NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.OLHOLPKHIEI), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		uint jACONMNICNN = MBPJKKEPNPM.get_Item(PLNDEKDFFBJ).NFNNCOGKONI;
		CPBOPKLDCHF(jACONMNICNN);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void KEKFIFLPMGN()
	{
		CIPIODIKLLF.KJKHOEOBEPE(JLDANEKNAAH: false);
		BGPFGMGDCIC.KJKHOEOBEPE(JLDANEKNAAH: false);
		CFIKHBDMCDP.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALODMFEDOBN.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		DDMHMDBDMNP.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		OMEAOFOHOIG.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void BCDJGAOPHJP(GameObject PJIBLJBPEAO)
	{
		OCIGIIKNIEB(MBPJKKEPNPM.get_Item(PLNDEKDFFBJ));
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		GGDIOGELLHC();
		HANFMEFLAJP(MBPJKKEPNPM.get_Item(PLNDEKDFFBJ));
		if (Singleton<ELCLECKEIGP>.Instance.NLJBKCICMDN.Count > 0)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
			{
				DLODMMBEMDK(NGADOECMJMP: true);
				JKLJLBPPMHH();
			});
		}
	}

	private void MPCNKJNKGOL()
	{
		if (PLNDEKDFFBJ < 0)
		{
			PLNDEKDFFBJ = 0;
		}
		MBPJKKEPNPM = Singleton<ELCLECKEIGP>.Instance.ECFABLCFKOP();
	}
}
