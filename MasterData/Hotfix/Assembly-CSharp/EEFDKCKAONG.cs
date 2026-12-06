using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEFDKCKAONG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<MLFOAOFBFFF> LKJAMNAIPJD = new List<MLFOAOFBFFF>();

	private HCNDLKLOBNJ GGNOKBCIMDJ;

	private List<Image> AABKBEAHKLP;

	private KFJCEKBMONE CPEGNNFGFIH;

	private AJKNCHEJGEA GOCJIBMENEG;

	private Transform OECJHEACHOD;

	private Transform AKOMAJEHGJJ;

	private long CBGGMMPKPOF = -1L;

	private AJKNCHEJGEA JICOKKFAFPD;

	private AJKNCHEJGEA MHMKEFCHCOH;

	private long FACEOGLDJHP = -1L;

	private List<MBODMMLLPAP> DCAPJGFNDFA = new List<MBODMMLLPAP>();

	private long OCFJFJNOMGP;

	private float CEKJCNBBCJI;

	private ALKDEBFOGJD GGMMLFNFFLN;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text CDOMPHMGAAG;

	private Text BACEGCPNBBP;

	private Text MEEEMEJNNOP;

	private Text HNHNKMBEGLF;

	private Text JDHONFBEKIM;

	private Text OMMCCOKAGHO;

	private Text KAHJONJAOPM;

	private Text GFJHIMIMFPD;

	private Text NNKBECCMNMI;

	private GFButton IMMJGMBKNAO;

	private GFButton MGFBBOHDJHF;

	private GFButton DGOHFECENBN;

	private GFButton HHDNCDHEEHJ;

	private Button ECBMEDOHPHF;

	private Button MHEFLNCCLNO;

	private Button CKIIOHPFJBF;

	private Button EIEFJNHMGGE;

	private Button KKHBCAECIAG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button LDEDGLHAGAL;

	private Button FCDHGECFIPH;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild IFGNLMCCNPJ;

	private ScrollListChild CAGOOGALKNF;

	private Text FDLBMFOOCPP;

	private Image EGMJHKAAIDG;

	private Image GCLAMIDCKEG;

	private RectTransform CBKEFLENCMN;

	private RectTransform GFFAGCFIIMF;

	private RectTransform BGJNCFGCHPL;

	private RectTransform EHIJGBDCMMI;

	private RectTransform PCOHMLMNHBB;

	private Image OMAINNEEFKF;

	private Image EOAAPDPOPKD;

	private Image NEOJDKLGNDM;

	private ScrollListChild JNPKFBLDHGA;

	private Animator OJKFPJOMLLA;

	private RectTransform MJNBAAAOAFE;

	private RectTransform PIHNNKNMKFH;

	private GFButton EHEHFLOKMCG;

	private GFButton MCMJCFGFILD;

	private RectTransform CLBMHOFMOOF;

	private RectTransform KPMBALDDHNA;

	private UICountdown EPBPJBFPLEE;

	private RectTransform LDPBBHIBPJN;

	private GFButton IPFHIPFEKHM;

	private void MLLHFKJEJIG(object BPNAMLNEDMJ)
	{
		if (FACEOGLDJHP <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			if (JICOKKFAFPD != null)
			{
				JICOKKFAFPD.OFCHJEBIIKP();
				JICOKKFAFPD = null;
			}
			Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN();
			Singleton<BGOLELMCJCK>.Instance.PHAJIFJJHCG(MAIFJPCNBGP);
		}
	}

	[CompilerGenerated]
	private void JNLEJBFFBOK(bool JNFINIOCLBP, long JIOKLLGBMKC)
	{
		KPMBALDDHNA.KJKHOEOBEPE(JNFINIOCLBP);
		if (JNFINIOCLBP && JIOKLLGBMKC > 0)
		{
			EPBPJBFPLEE.ONOAKCNHNOI(399334);
			EPBPJBFPLEE.GMBABDPHHIL(JIOKLLGBMKC);
		}
		else
		{
			EPBPJBFPLEE.FANBMNGPLKC();
			EPBPJBFPLEE.MHCAPAGLPFH();
		}
		EIEFJNHMGGE?.transform.Find("GrpText/Text")?.GetComponent<Text>().IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(JNFINIOCLBP ? 399134 : 390057));
	}

	private void PFNBAKHDCPN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildDetailEditPanel);
	}

	private void BIJLBOCFLOE()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (GGMMLFNFFLN == null)
		{
			ALKDEBFOGJD aLKDEBFOGJD = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC();
			if (aLKDEBFOGJD == null || num < aLKDEBFOGJD.ACFFDNHHDGH || num > aLKDEBFOGJD.GINCOJIAGKC)
			{
				JNLEJBFFBOK(JNFINIOCLBP: false, 0L);
				return;
			}
			GGMMLFNFFLN = aLKDEBFOGJD;
			JNLEJBFFBOK(JNFINIOCLBP: true, aLKDEBFOGJD.GINCOJIAGKC);
		}
		else if (num < GGMMLFNFFLN.ACFFDNHHDGH || num > GGMMLFNFFLN.GINCOJIAGKC)
		{
			GGMMLFNFFLN = null;
			JNLEJBFFBOK(JNFINIOCLBP: false, 0L);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Guild/MemberApply");
		JGBFIGLBBLC();
		MAIFJPCNBGP();
	}

	private void OMIJAMILJEF(GameObject PJIBLJBPEAO)
	{
		uint num = 79u;
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(num);
		PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH = new PMFKKOLKOEO.LEAPIPKKACH();
		lEAPIPKKACH.MICMKHPPDJB = dataById.MEPOINDCEPE;
		lEAPIPKKACH.IALKBGCDBPM = num;
		lEAPIPKKACH.NINHHMJAJCI = dataById.OINKMJNEJLD[0];
		Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(lEAPIPKKACH);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000u, IPCHBOLNHMC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2003u, CEJPONHGMLE);
	}

	private void KOKDOMAKOJG(GameObject PJIBLJBPEAO)
	{
		GUIUtility.systemCopyBuffer = GGNOKBCIMDJ.BJHIGAPDGBP.ToString();
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(7002));
	}

	private void EHDPHFDLKGL(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.KCMCEAAIPKH(DPEHEKJACDO.GuildChangeAnnouncement, HOCFLLMOHIJ: true))
		{
			JKKBMDDFBFH.LOFCBCMDFHI lOFCBCMDFHI = new JKKBMDDFBFH.LOFCBCMDFHI();
			lOFCBCMDFHI.NJJGBKBEEOJ = LBDONGCLNPC;
			lOFCBCMDFHI.OHDCDGHMLOG = HOMJKCMHFCE.OEFJKLGKDEC(390049);
			lOFCBCMDFHI.AEKPKNMDGKC = ((GGNOKBCIMDJ.MGONDDALDKG.Length > 0) ? GGNOKBCIMDJ.MGONDDALDKG : "");
			lOFCBCMDFHI.NDABNHDHFDK = HOMJKCMHFCE.OEFJKLGKDEC(390249);
			lOFCBCMDFHI.AJKFCPJPDHH = (int)LKPKEOCIFAI.LLICJMKAENC.IDDDBDCGOGB;
			lOFCBCMDFHI.AMJAGHKLPGE = false;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSignModifyPanel, lOFCBCMDFHI);
		}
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

	[CompilerGenerated]
	private void EJHLIKALICH(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			MAIFJPCNBGP();
		}
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void LHJLPJKAKAC(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.JBIEGIKHDLH((int rtCode0) =>
		{
			if (rtCode0.PDGJBGCPCDD())
			{
				Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int cLPIBAHMDDP) =>
				{
					if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHistoryPanel);
					}
				});
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CDOMPHMGAAG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UID");
		BACEGCPNBBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurMemNum");
		MEEEMEJNNOP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxMemNum");
		HNHNKMBEGLF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OnlineNum");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		OMMCCOKAGHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurExp");
		KAHJONJAOPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxExp");
		GFJHIMIMFPD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Data");
		NNKBECCMNMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CutDownTime");
		IMMJGMBKNAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Copy");
		MGFBBOHDJHF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sign");
		DGOHFECENBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Btn_Remark");
		HHDNCDHEEHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Battel");
		ECBMEDOHPHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSet");
		MHEFLNCCLNO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInfo");
		CKIIOHPFJBF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnMembers");
		EIEFJNHMGGE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnTrends");
		KKHBCAECIAG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnShop");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		LDEDGLHAGAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Mission");
		FCDHGECFIPH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Welfare");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		IFGNLMCCNPJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLabel");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FDLBMFOOCPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DesInfo");
		EGMJHKAAIDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBg");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		CBKEFLENCMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpArrow1");
		GFFAGCFIIMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpArrow2");
		BGJNCFGCHPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpPart1");
		EHIJGBDCMMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpPart2");
		PCOHMLMNHBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpPart3");
		OMAINNEEFKF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgProbar1");
		EOAAPDPOPKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgProbar2");
		NEOJDKLGNDM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgProbar3");
		JNPKFBLDHGA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CreateNew");
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
		MJNBAAAOAFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImgLine");
		PIHNNKNMKFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rank");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rank");
		MCMJCFGFILD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chat");
		CLBMHOFMOOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointChat");
		KPMBALDDHNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GuildWar");
		EPBPJBFPLEE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_GuildWar");
		LDPBBHIBPJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_GuildWar");
		IPFHIPFEKHM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GuildWar");
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		if (Singleton<BGOLELMCJCK>.Instance.PAPALGDPAPF)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildEditPanel);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildMainPanel);
		}
	}

	private void DPABNGCELDB()
	{
		CEKJCNBBCJI += Time.unscaledDeltaTime;
		if (!(CEKJCNBBCJI < 1f))
		{
			CEKJCNBBCJI = 0f;
			BIJLBOCFLOE();
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN(GNNLEEMAIGC);
	}

	private void MMHGEOALIIO(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.OBJBBGKJJOA((int o) =>
		{
			if (o == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuilSupplyPanel, true);
			}
		});
	}

	private void DNJKHHMBBID(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildLvInfoPanel);
	}

	[CompilerGenerated]
	private void HHJLLHBLJCF(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			EHEHFLOKMCG.gameObject.JMHGAPHAOEO(Singleton<BGOLELMCJCK>.Instance.CADEJJNJJIP.Count > 0);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private int IGOJHMDJLLK(MBODMMLLPAP MDLJCPCEJCM, MBODMMLLPAP JNMGEKPDOCF)
	{
		return MDLJCPCEJCM.BJHIGAPDGBP.CompareTo(JNMGEKPDOCF.BJHIGAPDGBP);
	}

	private void CLJCCKPOCDK()
	{
		AABKBEAHKLP = new List<Image> { OMAINNEEFKF, EOAAPDPOPKD, NEOJDKLGNDM };
		KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(GGNOKBCIMDJ.CBLHHMLLKCE);
		JDHONFBEKIM.text = "Lv." + Singleton<BGOLELMCJCK>.Instance.MKAOAONBIKA(GGNOKBCIMDJ.CBLHHMLLKCE);
		OMMCCOKAGHO.text = string.Concat(GGNOKBCIMDJ.LDGIGHCJCIM - Singleton<BGOLELMCJCK>.Instance.KKNKOBKFANF(GGNOKBCIMDJ.CBLHHMLLKCE));
		KAHJONJAOPM.text = string.Concat(dataById.NFLGDGBNJID);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IABMINFEPCA.GetDataById(dataById.CBLHHMLLKCE)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		CBKEFLENCMN.gameObject.JMHGAPHAOEO(repeatedField.Count >= 2);
		GFFAGCFIIMF.gameObject.JMHGAPHAOEO(repeatedField.Count >= 3);
		BGJNCFGCHPL.gameObject.JMHGAPHAOEO(repeatedField.Count >= 1);
		EHIJGBDCMMI.gameObject.JMHGAPHAOEO(repeatedField.Count >= 2);
		PCOHMLMNHBB.gameObject.JMHGAPHAOEO(repeatedField.Count >= 3);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (GGNOKBCIMDJ.CBLHHMLLKCE > repeatedField[i])
			{
				AABKBEAHKLP.get_Item(i).fillAmount = 1f;
			}
			else if (GGNOKBCIMDJ.CBLHHMLLKCE == repeatedField[i])
			{
				AABKBEAHKLP.get_Item(i).fillAmount = Singleton<BGOLELMCJCK>.Instance.PCHBKJBBABG(GGNOKBCIMDJ.CBLHHMLLKCE, GGNOKBCIMDJ.LDGIGHCJCIM);
			}
			else
			{
				AABKBEAHKLP.get_Item(i).fillAmount = 0f;
			}
		}
	}

	private void LBDONGCLNPC(string GCMCFMGAELC)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSignModifyPanel);
		Singleton<BGOLELMCJCK>.Instance.EKOEKGPIBKG(GCMCFMGAELC, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113039));
				DateTime now = DateTime.Now;
				GGNOKBCIMDJ.NIKINOLDLCJ = new DateTimeOffset(now).ToUnixTimeSeconds();
				LLMMGJLJJMJ();
			}
		});
	}

	private void FKODKCDFAHI(int MKMECBCAONH)
	{
		GNNLEEMAIGC(MKMECBCAONH);
		MAIFJPCNBGP();
		GLMCEJKOLNG();
	}

	private void LFHBIBFFGGK()
	{
		if (FACEOGLDJHP > 0)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (JICOKKFAFPD != null)
			{
				JICOKKFAFPD.OFCHJEBIIKP();
				JICOKKFAFPD = null;
			}
			JICOKKFAFPD = JMNKAHAFJKC(1f, MLLHFKJEJIG, null, (int)(FACEOGLDJHP - num));
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		PKMHIIIMGAP();
		DPABNGCELDB();
	}

	private void HPHABGKAIGI(GameObject PJIBLJBPEAO)
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.OLHCEDOOEKK)
		{
			Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN(HOHEJLIOFPN);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattlePanel);
		}
	}

	private void IMBHMHKAFMD(GameObject PJIBLJBPEAO)
	{
		HNPDKPBBNJF.CDCMOABGELG(() =>
		{
			Singleton<KEOFKJALCNO>.Instance.MOEEIJKEIHH(KHGFIBKKNHK: true);
		});
	}

	private void HOHEJLIOFPN(int MKMECBCAONH)
	{
		if (!(MLLNNPOCEDM == null) && BFNMHCFDELN != APPKLJPNHMB.Close && BFNMHCFDELN != APPKLJPNHMB.None && MKMECBCAONH == -1000001)
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.OLHCEDOOEKK)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390293), NJLJGIPKOMP.DPNHHMCGAOC(CBGGMMPKPOF)));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattlePanel);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		LKPKEOCIFAI.CGELICDEEND.ForcePreLoadAll();
		CABFAEFNFJI();
		HLFLJAKKOFH();
		NMGGHMIEONN();
		GLMCEJKOLNG();
		Singleton<BGOLELMCJCK>.Instance.OBJBBGKJJOA((int BPHHALPPCME) =>
		{
			if (BPHHALPPCME == -1000001)
			{
				MAIFJPCNBGP();
			}
		});
		Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN(GNNLEEMAIGC);
		EHEHFLOKMCG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		Singleton<BGOLELMCJCK>.Instance.IJHGJFGDKKI(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int BPHHALPPCME) =>
		{
			if (BPHHALPPCME == -1000001)
			{
				EHEHFLOKMCG.gameObject.JMHGAPHAOEO(Singleton<BGOLELMCJCK>.Instance.CADEJJNJJIP.Count > 0);
			}
		});
		BIJLBOCFLOE();
	}

	[CompilerGenerated]
	private void GFEJGBOJOBF(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113039));
			DateTime now = DateTime.Now;
			GGNOKBCIMDJ.NIKINOLDLCJ = new DateTimeOffset(now).ToUnixTimeSeconds();
			LLMMGJLJJMJ();
		}
	}

	private void MAIFJPCNBGP(int KNPPGGNPIPD = 0)
	{
		bool jLDANEKNAAH = Singleton<BGOLELMCJCK>.Instance.IPCFBPEPCOJ() > 0;
		OECJHEACHOD.KJKHOEOBEPE(jLDANEKNAAH);
		bool flag = Singleton<BGOLELMCJCK>.Instance.ALNDPMHLJAK() > 0;
		AKOMAJEHGJJ.KJKHOEOBEPE(flag && !Singleton<BGOLELMCJCK>.Instance.GIHEIMLKKDM);
		bool jLDANEKNAAH2 = Singleton<BGOLELMCJCK>.Instance.EMKDEOLPNKE() > 0;
		HCCCMKBBEIF.KJKHOEOBEPE(jLDANEKNAAH2);
	}

	private void IPCHBOLNHMC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN(GNNLEEMAIGC);
	}

	private void HJKAAMBPOEG(object BPNAMLNEDMJ)
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= OCFJFJNOMGP)
		{
			Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN(FKODKCDFAHI);
		}
	}

	public EEFDKCKAONG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void CEJPONHGMLE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0007: Stack underflow*/ >= (/*Error near IL_0002: Stack underflow*/ ^ 5))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ <= checked((int)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public void HLFLJAKKOFH()
	{
		DCAPJGFNDFA.Clear();
		List<MBODMMLLPAP> list = LKPKEOCIFAI.CGELICDEEND.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			DCAPJGFNDFA.Add(list.get_Item(i));
		}
		DCAPJGFNDFA.Sort(IGOJHMDJLLK);
	}

	private void IDPHOCODOCE()
	{
		for (int i = 0; i < LKJAMNAIPJD.Count; i++)
		{
			LKJAMNAIPJD.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		MJNBAAAOAFE.gameObject.JMHGAPHAOEO(GGNOKBCIMDJ.ABFBMMMEEHJ.Count > 0);
		for (int j = 0; j < GGNOKBCIMDJ.ABFBMMMEEHJ.Count; j++)
		{
			MLFOAOFBFFF mLFOAOFBFFF;
			if (LKJAMNAIPJD.Count <= j)
			{
				mLFOAOFBFFF = new MLFOAOFBFFF(IFGNLMCCNPJ.GHHMGPGKEBD());
				LKJAMNAIPJD.Add(mLFOAOFBFFF);
			}
			else
			{
				mLFOAOFBFFF = LKJAMNAIPJD.get_Item(j);
			}
			mLFOAOFBFFF.AGHHMENBCAK(IDJOLHPECMD: true);
			mLFOAOFBFFF.PKBKGFGNFBL(GGNOKBCIMDJ.ABFBMMMEEHJ[j]);
		}
	}

	private void LLMMGJLJJMJ()
	{
		string text = Regex.Replace(GGNOKBCIMDJ.MGONDDALDKG, "<quad[^>]*", " ");
		FDLBMFOOCPP.text = ((text.Length > 0) ? text : HOMJKCMHFCE.OEFJKLGKDEC(390050));
		if (GGNOKBCIMDJ.NIKINOLDLCJ > 0)
		{
			DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(GGNOKBCIMDJ.NIKINOLDLCJ).LocalDateTime;
			if (GGNOKBCIMDJ.MGONDDALDKG.Length > 0)
			{
				GFJHIMIMFPD.text = $"{localDateTime:yyyy.MM.dd}";
			}
			else
			{
				GFJHIMIMFPD.text = "";
			}
		}
		else
		{
			GFJHIMIMFPD.text = "";
		}
	}

	private void PKMHIIIMGAP()
	{
		if (HNPDKPBBNJF.HKAJBNMPFNJ(NNKBECCMNMI))
		{
			return;
		}
		MBODMMLLPAP mBODMMLLPAP = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (mBODMMLLPAP.OLHCEDOOEKK < num)
		{
			List<MBODMMLLPAP> dCAPJGFNDFA = DCAPJGFNDFA;
			if (CBGGMMPKPOF < 0)
			{
				Singleton<BGOLELMCJCK>.Instance.PHAJIFJJHCG(MAIFJPCNBGP);
				for (int i = 0; i < dCAPJGFNDFA.Count - 1; i++)
				{
					if (dCAPJGFNDFA.get_Item(i).OLHCEDOOEKK < num && dCAPJGFNDFA.get_Item(i + 1).OLFFCCHBKAN > num)
					{
						CBGGMMPKPOF = dCAPJGFNDFA.get_Item(i + 1).OLFFCCHBKAN;
						break;
					}
				}
			}
			if (FACEOGLDJHP < 0)
			{
				for (int j = 0; j < dCAPJGFNDFA.Count - 1; j++)
				{
					if (dCAPJGFNDFA.get_Item(j).OLHCEDOOEKK < num && dCAPJGFNDFA.get_Item(j + 1).OLFFCCHBKAN > num && dCAPJGFNDFA.get_Item(j).MHCFGCNKIPD < num)
					{
						FACEOGLDJHP = dCAPJGFNDFA.get_Item(j + 1).OLFFCCHBKAN;
						LFHBIBFFGGK();
						break;
					}
				}
			}
			NNKBECCMNMI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390289), NJLJGIPKOMP.DPNHHMCGAOC(CBGGMMPKPOF));
		}
		else
		{
			NNKBECCMNMI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273001), NJLJGIPKOMP.DPNHHMCGAOC(mBODMMLLPAP.OLHCEDOOEKK));
		}
		PIHNNKNMKFH.gameObject.JMHGAPHAOEO(mBODMMLLPAP.OLHCEDOOEKK < num);
	}

	private void FGKJJPINEMB()
	{
		if (!(MLLNNPOCEDM == null) && BFNMHCFDELN != APPKLJPNHMB.Close && BFNMHCFDELN != APPKLJPNHMB.None)
		{
			HGIADDBBDLJ dataById = LKPKEOCIFAI.OGOFGJOCOOO.GetDataById(GGNOKBCIMDJ.IEPCNPBNCON);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById.AECBKAOPHBA);
			GALFFKMCEGB dataById2 = LKPKEOCIFAI.EFIEACJNFND.GetDataById(GGNOKBCIMDJ.FBNJHONFMOB);
			EGMJHKAAIDG.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById2.AECBKAOPHBA);
			DCLHIBHKHKB.text = GGNOKBCIMDJ.MOLMKCBPIAH;
			CDOMPHMGAAG.text = string.Concat(GGNOKBCIMDJ.BJHIGAPDGBP);
			BACEGCPNBBP.text = string.Concat(GGNOKBCIMDJ.MJFKFDBMJDM);
			MEEEMEJNNOP.text = string.Concat(Singleton<BGOLELMCJCK>.Instance.MBNCCCIJAPH(GGNOKBCIMDJ.CBLHHMLLKCE));
			HNHNKMBEGLF.text = string.Concat(Singleton<BGOLELMCJCK>.Instance.NDJFFLPBKFK());
			bool flag = CPEGNNFGFIH.AHPPPHNPKEJ == LIPACBGJBON.JobLeader || CPEGNNFGFIH.AHPPPHNPKEJ == LIPACBGJBON.JobManager;
			DGOHFECENBN.gameObject.JMHGAPHAOEO(flag);
			ECBMEDOHPHF.gameObject.JMHGAPHAOEO(flag);
			MGFBBOHDJHF.interactable = flag;
		}
	}

	private void GLMCEJKOLNG()
	{
		OCFJFJNOMGP = Singleton<BGOLELMCJCK>.Instance.ACAOLIBILDG();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (MHMKEFCHCOH != null)
		{
			MHMKEFCHCOH.OFCHJEBIIKP();
			MHMKEFCHCOH = null;
		}
		MHMKEFCHCOH = JMNKAHAFJKC(OCFJFJNOMGP - num, HJKAAMBPOEG);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
	}

	private void JGBFIGLBBLC()
	{
		GGNOKBCIMDJ = Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG;
		CPEGNNFGFIH = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(Singleton<AccountNetCmdHandler>.Instance.GetUID());
		if (!(MLLNNPOCEDM == null) && BFNMHCFDELN != APPKLJPNHMB.Close && BFNMHCFDELN != APPKLJPNHMB.None && GGNOKBCIMDJ != null && CPEGNNFGFIH != null)
		{
			FGKJJPINEMB();
			CLJCCKPOCDK();
			IDPHOCODOCE();
			LLMMGJLJJMJ();
		}
	}

	private void MHNJLOENDPI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildQuestDialog);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(IMMJGMBKNAO).onClick = KOKDOMAKOJG;
		MHCKECCEIAH.DCCGIKDBLPO(MGFBBOHDJHF).onClick = EHDPHFDLKGL;
		MHCKECCEIAH.DCCGIKDBLPO(DGOHFECENBN).onClick = EHDPHFDLKGL;
		MHCKECCEIAH.DCCGIKDBLPO(ECBMEDOHPHF).onClick = PFNBAKHDCPN;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = CFDDNGDEHAC;
		MHCKECCEIAH.DCCGIKDBLPO(HHDNCDHEEHJ).onClick = HPHABGKAIGI;
		MHCKECCEIAH.DCCGIKDBLPO(LDEDGLHAGAL).onClick = MHNJLOENDPI;
		MHCKECCEIAH.DCCGIKDBLPO(FCDHGECFIPH).onClick = MMHGEOALIIO;
		MHCKECCEIAH.DCCGIKDBLPO(CKIIOHPFJBF).onClick = HPMHFMJCCEM;
		MHCKECCEIAH.DCCGIKDBLPO(EIEFJNHMGGE).onClick = LHJLPJKAKAC;
		MHCKECCEIAH.DCCGIKDBLPO(KKHBCAECIAG).onClick = OMIJAMILJEF;
		MHCKECCEIAH.DCCGIKDBLPO(MHEFLNCCLNO).onClick = DNJKHHMBBID;
		MHCKECCEIAH.DCCGIKDBLPO(EHEHFLOKMCG).onClick = FIBCKIHGCDC;
		MHCKECCEIAH.DCCGIKDBLPO(MCMJCFGFILD).onClick = IMBHMHKAFMD;
		MHCKECCEIAH.DCCGIKDBLPO(IPFHIPFEKHM).onClick = GJFHDLNCKAC;
		Singleton<MessageSystemEx>.Instance.AddListener(2000u, IPCHBOLNHMC);
		Singleton<MessageSystemEx>.Instance.AddListener(2003u, CEJPONHGMLE);
		UIRedPointWatcher.FNHOIPPPNIL(CKIIOHPFJBF.transform.Find("Trans_RedPoint"), "Main/Guild/MemberApply");
		UIRedPointWatcher.FNHOIPPPNIL(CLBMHOFMOOF, "Main/Guild/ChatEntryInGuild");
		UIRedPointWatcher.FNHOIPPPNIL(LDPBBHIBPJN, "Main/Activity/Activity_GuildWar/Root");
		OECJHEACHOD = FCDHGECFIPH.transform.Find("Trans_RedPoint");
		AKOMAJEHGJJ = LDEDGLHAGAL.transform.Find("Trans_RedPoint");
	}

	private void EGMGMDELJJN(object BPNAMLNEDMJ)
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.MHCFGCNKIPD)
		{
			IPCHBOLNHMC(null);
		}
	}

	private void GNNLEEMAIGC(int MKMECBCAONH)
	{
		if (!(MLLNNPOCEDM == null) && BFNMHCFDELN != APPKLJPNHMB.Close && BFNMHCFDELN != APPKLJPNHMB.None && MKMECBCAONH == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			if (GOCJIBMENEG != null)
			{
				GOCJIBMENEG.OFCHJEBIIKP();
				GOCJIBMENEG = null;
			}
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (Singleton<BGOLELMCJCK>.Instance.PFINJNBFBFG != 0)
			{
				GOCJIBMENEG = JMNKAHAFJKC(1f, EGMGMDELJJN, null, (int)(Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.MHCFGCNKIPD - num));
				JGBFIGLBBLC();
			}
		}
	}

	private void FIBCKIHGCDC(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.IJHGJFGDKKI(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int o) =>
		{
			if (o == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleRankPanel, false);
			}
		});
	}

	private void HPMHFMJCCEM(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.FJFKNDJCGJE();
		Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int code) =>
		{
			if (code == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMemberPanel);
			}
		});
	}

	private void GJFHDLNCKAC(GameObject PJIBLJBPEAO)
	{
		CBLHNAADKHA.ONABOELMJHO();
	}
}
