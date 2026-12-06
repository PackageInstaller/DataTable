using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFNHDHGBDFO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum DJPFHICCKCH
	{
		SingleStory,
		NewTipWithStoryList,
		PlainText
	}

	public enum EMAJKONELNB
	{
		Pic = 1,
		Text = 2,
		Buff = 999
	}

	public class GEGHPENBINN
	{
		public DJPFHICCKCH NLCEOGLCJCH;

		public List<uint> ADIKDFEAKNF;

		public string MDOLPBCBPDE;

		public string GOLAOIABNFD;

		public string FKDGELDHGHP;

		public Action FLENMJFHPKK;

		public bool HHDHJNNDNHM;

		public GEGHPENBINN()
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
	private struct HIOKOFEHFDN
	{
		public int picIndex;

		public int textIndex;

		public int nodeIndex;

		public int buffIndex;
	}

	private uint COHEJIEPBFB;

	private bool GFBAGMABFFP;

	private bool DNJKHODJANO;

	private AJKNCHEJGEA LHFIEIMFIJH;

	private AJKNCHEJGEA LFDCLLIFNAN;

	private DJPFHICCKCH DPHKIJKNJMH;

	private List<uint> IKLMPCNJOLB;

	private string EOGMDEECIKJ;

	private string JOIENFAMAJP;

	private string MPLCHNIBABH;

	private Action JHGIJIEJKGJ;

	private Tweener CNPANDPECGB;

	private List<EAPMCHGOPJO> PNOLHACMBDE = new List<EAPMCHGOPJO>();

	private List<HCJCAJMKKGB> FNJCMEKCKII = new List<HCJCAJMKKGB>();

	private List<MPHBPLGGDNG> LFDDCFBFAHN = new List<MPHBPLGGDNG>();

	private List<KIHOHOGJPEA> GCEBILNKABO = new List<KIHOHOGJPEA>();

	private NKGGOFPEMDB IECMPNLAMBA;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BLMPFCPDMNO;

	private RectTransform OOIAHJJJGDH;

	private RectTransform AMLBPPMBDJG;

	private RectTransform KEGKFBDFJML;

	private RectTransform BHMOHCMODJI;

	private RectTransform JPKLFHNLKOB;

	private RectTransform EBDOGLMIIPO;

	private Text HPJNBDHIHNB;

	private Text MIAIMHOFENJ;

	private Text PFGDICMGCGO;

	private Button NLHEFBAELJH;

	private SuperGridScrollerController EBNHMJKLBHO;

	private RectTransform CNJONPCIGPB;

	private Text PCDAIGGMDHP;

	private RectTransform PFBABGBJCEC;

	private RectTransform CJFGBEHPGAK;

	private Animator KNLOEPNJDIK;

	private ScrollRectWithDragFlag CFDBFEIIBGP;

	private RectTransform ODDAPEMABAE;

	private ScrollRect DNMNEGLKDEH;

	private RectTransform KJLIPHBBBIC;

	private RectTransform DCDFFNKNKPH;

	private RectTransform PPMMEFCMFFH;

	private Image EFEGNMHMMLE;

	private Image PEKNKEDCBFN;

	private Image IKJOJPLDHMA;

	private Text DCLHIBHKHKB;

	private Text PKFKHBDEMNG;

	private Text NILJOMJJKHL;

	private Text KCDGAIEEALN;

	private Text ADMILMFEDPH;

	private Text GONFJCLAJBP;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Text EDNCJFLNFKN;

	private void EJOKADHKEKG(int JFDBEBMJNEE, LoopGridViewItem BKHFIGODBBD)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < IKLMPCNJOLB.Count && BKHFIGODBBD.DMLAAAJAFLL is BMGDIAEPDGO bMGDIAEPDGO)
		{
			bMGDIAEPDGO.PKBKGFGNFBL(IKLMPCNJOLB.get_Item(JFDBEBMJNEE), DNFPKJBDDMF);
			bMGDIAEPDGO.LIGEKHLIBHL(COHEJIEPBFB == bMGDIAEPDGO.PGKAABPEEII());
		}
	}

	private void LDDDHAGAIGH(LoopGridViewItem BPNAMLNEDMJ)
	{
		BMGDIAEPDGO iMBDBDFDNLH = new BMGDIAEPDGO(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void LLDDLHAOJDA()
	{
		if (!GFBAGMABFFP)
		{
			return;
		}
		RectTransform content = CFDBFEIIBGP.content;
		RectTransform viewport = CFDBFEIIBGP.viewport;
		float val = Math.Max(0f, content.rect.height - viewport.rect.height);
		float num = 0f;
		for (int i = 0; i < content.childCount; i++)
		{
			Transform child = content.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				if (child == BHMOHCMODJI)
				{
					break;
				}
				num += (child as RectTransform).rect.height;
			}
		}
		num = Math.Min(val, num);
		CNPANDPECGB?.Kill();
		CNPANDPECGB = null;
		CNPANDPECGB = content.DOAnchorPos(new Vector2(content.anchoredPosition.x, num), 0.75f);
		GFBAGMABFFP = false;
	}

	[CompilerGenerated]
	private void KKDIHIKPMOO(object DGFEBFLBECB)
	{
		bool flag = Singleton<DJPFBGFCPHG>.Instance.HICIGNEDFME();
		EDNCJFLNFKN.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(flag ? 399141 : 399142));
		BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!flag)
		{
			Singleton<DJPFBGFCPHG>.Instance.DJODDPAOIDM();
			LFDCLLIFNAN?.OFCHJEBIIKP();
			LFDCLLIFNAN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object FFDCMPAHAMF) =>
			{
				EDNCJFLNFKN.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(399141));
				BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: false);
				BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: true);
			});
		}
	}

	[CompilerGenerated]
	private bool LKOGJDEKBOK()
	{
		return COHEJIEPBFB != IKLMPCNJOLB.get_Item(0);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (DPHKIJKNJMH != DJPFHICCKCH.NewTipWithStoryList)
		{
			return;
		}
		LHFIEIMFIJH?.OFCHJEBIIKP();
		LHFIEIMFIJH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object DGFEBFLBECB) =>
		{
			bool flag = Singleton<DJPFBGFCPHG>.Instance.HICIGNEDFME();
			EDNCJFLNFKN.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(flag ? 399141 : 399142));
			BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (!flag)
			{
				Singleton<DJPFBGFCPHG>.Instance.DJODDPAOIDM();
				LFDCLLIFNAN?.OFCHJEBIIKP();
				LFDCLLIFNAN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object FFDCMPAHAMF) =>
				{
					EDNCJFLNFKN.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(399141));
					BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: false);
					BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: true);
				});
			}
		});
	}

	[CompilerGenerated]
	private void IDOKHPCLNFD(int ACLKPJIAEPK)
	{
		if (ACLKPJIAEPK.PDGJBGCPCDD())
		{
			HNBGENIMALI();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DNMNEGLKDEH.horizontalNormalizedPosition = 0f;
	}

	[CompilerGenerated]
	private void JNIOCKMCGHB(uint NBLHJDLOIOB, ref HIOKOFEHFDN P_1)
	{
		GBODIIGNLIF dataById = LKPKEOCIFAI.APCLPCFHIMM.GetDataById(NBLHJDLOIOB);
		if (dataById != null)
		{
			EAPMCHGOPJO eAPMCHGOPJO = null;
			if (dataById.PAPJDGEPNMB == 1)
			{
				HCJCAJMKKGB obj = LBEDNFMBJNA(EMAJKONELNB.Pic, P_1.picIndex++) as HCJCAJMKKGB;
				obj?.EGLJGOFGGEE(dataById.AJEDMHAAOKH);
				eAPMCHGOPJO = obj;
			}
			else if (dataById.PAPJDGEPNMB == 2)
			{
				MPHBPLGGDNG obj2 = LBEDNFMBJNA(EMAJKONELNB.Text, P_1.textIndex++) as MPHBPLGGDNG;
				bool flag = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female;
				obj2?.MEGBENKDIPG(flag ? dataById.AJDAIIDPHDE.EFBNCCHMFCE : dataById.NACIJHEKJAI.EFBNCCHMFCE);
				eAPMCHGOPJO = obj2;
			}
			eAPMCHGOPJO?.NHEEOCIMLBN(P_1.nodeIndex++);
			eAPMCHGOPJO?.AGHHMENBCAK(IDJOLHPECMD: true);
			if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.MFDGJNDEAPN.EFBNCCHMFCE))
			{
				KIHOHOGJPEA obj3 = LBEDNFMBJNA(EMAJKONELNB.Buff, P_1.buffIndex++) as KIHOHOGJPEA;
				obj3?.MEGBENKDIPG(dataById.MFDGJNDEAPN.EFBNCCHMFCE);
				obj3?.NHEEOCIMLBN(P_1.nodeIndex++);
				obj3?.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
	}

	private void DFKLIGBKHEJ()
	{
		LJKBBEJFMPI lJKBBEJFMPI = null;
		if (COHEJIEPBFB != 0)
		{
			lJKBBEJFMPI = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(COHEJIEPBFB);
		}
		if (!MFOJJCADFLK.FNGCCMMKDEK(MPLCHNIBABH))
		{
			PFGDICMGCGO.text = MPLCHNIBABH;
		}
		else if (COHEJIEPBFB != 0 && lJKBBEJFMPI != null)
		{
			int num = Singleton<DJPFBGFCPHG>.Instance.PPJGBEINDKE(COHEJIEPBFB);
			int num2 = Singleton<DJPFBGFCPHG>.Instance.BMBMOFINJCL(COHEJIEPBFB);
			int iPHIGCPAMGO = ((lJKBBEJFMPI.PAPJDGEPNMB == 3) ? 399407 : 399408);
			PFGDICMGCGO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), $"{num}-{num2:D2}");
		}
		else
		{
			PFGDICMGCGO.text = "";
		}
		if (!MFOJJCADFLK.FNGCCMMKDEK(JOIENFAMAJP))
		{
			MIAIMHOFENJ.text = JOIENFAMAJP;
		}
		else if (lJKBBEJFMPI != null)
		{
			MIAIMHOFENJ.text = lJKBBEJFMPI.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			MIAIMHOFENJ.text = "";
		}
		if (COHEJIEPBFB != 0)
		{
			var (num3, num4, num5) = Singleton<DJPFBGFCPHG>.Instance.CPKAHKFBOGP(COHEJIEPBFB);
			HPJNBDHIHNB.text = $"{num3:D4}-{num4:D2}-{num5:D2}";
		}
		else
		{
			HPJNBDHIHNB.text = "";
		}
	}

	[CompilerGenerated]
	private bool JJDENEABGEF()
	{
		return COHEJIEPBFB != IKLMPCNJOLB.get_Item(IKLMPCNJOLB.Count - 1);
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		HNBGENIMALI();
		DFKLIGBKHEJ();
		GJMBAKBNCOK();
	}

	private void BOONHJEEFLI()
	{
		uint num = Singleton<DJPFBGFCPHG>.Instance.HKEIGCDHIGB(COHEJIEPBFB);
		if (num == 0)
		{
			LoggerHelper.Info($"没有找到对应 phase, story id:{COHEJIEPBFB}");
			return;
		}
		GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(num);
		if ((dataById != null && dataById.BJIPADJCAAE == 3) || (dataById != null && dataById.BJIPADJCAAE == 5))
		{
			num--;
		}
		List<uint> list = Singleton<DJPFBGFCPHG>.Instance.CBPBEEFDCLM(num).Where((uint n) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
		KCLHJMIBIGJ dataById2 = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(list.get_Item(0));
		KCLHJMIBIGJ dataById3 = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(list.get_Item(1));
		KCLHJMIBIGJ dataById4 = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(list.get_Item(2));
		EFEGNMHMMLE.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP(dataById2.HJANMMINPGN));
		PEKNKEDCBFN.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP(dataById3.HJANMMINPGN));
		IKJOJPLDHMA.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP(dataById4.HJANMMINPGN));
		DCLHIBHKHKB.IADCEMBKBHK(dataById2.LOFOELMBDBM.EFBNCCHMFCE);
		PKFKHBDEMNG.IADCEMBKBHK(dataById3.LOFOELMBDBM.EFBNCCHMFCE);
		NILJOMJJKHL.IADCEMBKBHK(dataById4.LOFOELMBDBM.EFBNCCHMFCE);
		CEIFHFJPLJE cEIFHFJPLJE = Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(list.get_Item(0), num);
		CEIFHFJPLJE cEIFHFJPLJE2 = Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(list.get_Item(1), num);
		CEIFHFJPLJE cEIFHFJPLJE3 = Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(list.get_Item(2), num);
		if (cEIFHFJPLJE.IJKEAFKNBND == 0 && cEIFHFJPLJE2.IJKEAFKNBND == 0 && cEIFHFJPLJE3.IJKEAFKNBND == 0)
		{
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(399335, "-");
			KCDGAIEEALN.IADCEMBKBHK(fCMKJABEDAA);
			ADMILMFEDPH.IADCEMBKBHK(fCMKJABEDAA);
			GONFJCLAJBP.IADCEMBKBHK(fCMKJABEDAA);
		}
		else
		{
			KCDGAIEEALN.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(399335, 1));
			ADMILMFEDPH.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(399335, 2));
			GONFJCLAJBP.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(399335, 3));
		}
		ALECGJNLLNK.IADCEMBKBHK(Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(list.get_Item(0), num));
		MIFDJNKHAEC.IADCEMBKBHK(Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(list.get_Item(1), num));
		PHFCKFEONJG.IADCEMBKBHK(Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(list.get_Item(2), num));
	}

	private void GEIBLOHADIF()
	{
		if (DPHKIJKNJMH != DJPFHICCKCH.NewTipWithStoryList)
		{
			AMLBPPMBDJG.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		AMLBPPMBDJG.KJKHOEOBEPE((IKLMPCNJOLB?.Count ?? 0) > 1);
		EBNHMJKLBHO.FNDPOPNPFMI = LDDDHAGAIGH;
		EBNHMJKLBHO.PLPAJEHLGFB = EJOKADHKEKG;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BLMPFCPDMNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewTips");
		OOIAHJJJGDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentRoot");
		AMLBPPMBDJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTab");
		KEGKFBDFJML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PicNode");
		BHMOHCMODJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewTipNode");
		JPKLFHNLKOB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ToBeContinueNode");
		EBDOGLMIIPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_InfluenceNode");
		HPJNBDHIHNB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DateTime");
		MIAIMHOFENJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventName");
		PFGDICMGCGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventCode");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		EBNHMJKLBHO = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTab");
		CNJONPCIGPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNode");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		PFBABGBJCEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpArrow");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CFDBFEIIBGP = EBPOFLJGDIC.GMBACJEEACH<ScrollRectWithDragFlag>("mScrollRectWithDragFlag_GrpDescribe");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		DNMNEGLKDEH = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpTab");
		KJLIPHBBBIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLockText2");
		DCDFFNKNKPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDecoNewStory");
		PPMMEFCMFFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWorldJudge");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		PEKNKEDCBFN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo_1");
		IKJOJPLDHMA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo_2");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		NILJOMJJKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_2");
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		ADMILMFEDPH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank_1");
		GONFJCLAJBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank_2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		EDNCJFLNFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTips");
	}

	private void DNFPKJBDDMF(uint IPOPMAMCKGL)
	{
		if (COHEJIEPBFB != IPOPMAMCKGL)
		{
			COHEJIEPBFB = IPOPMAMCKGL;
			CFDBFEIIBGP.verticalNormalizedPosition = 1f;
			CPCHHGOFGPK.HLOBHDPCLOL();
			KNLOEPNJDIK.SetTrigger("Switch");
			OOBMAFNFHCM();
			IECMPNLAMBA.MNEMIAPDEKD();
			JCFNDFCHEDJ();
			JMNKAHAFJKC(0.5f, (object BPHHALPPCME) =>
			{
				LLDDLHAOJDA();
			});
		}
	}

	[CompilerGenerated]
	private void GLPHACBJLBJ(object FFDCMPAHAMF)
	{
		EDNCJFLNFKN.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(399141));
		BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: false);
		BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void ECGLNLIJCAN()
	{
		MPHBPLGGDNG obj = LBEDNFMBJNA(EMAJKONELNB.Text, 0) as MPHBPLGGDNG;
		obj?.MEGBENKDIPG(EOGMDEECIKJ);
		obj?.AGHHMENBCAK(IDJOLHPECMD: true);
		BHMOHCMODJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		JPKLFHNLKOB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void EGHIGNIGKOH()
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(COHEJIEPBFB);
		if (dataById == null)
		{
			return;
		}
		if (dataById.PAPJDGEPNMB == 6)
		{
			BHMOHCMODJI.KJKHOEOBEPE(JLDANEKNAAH: false);
			JPKLFHNLKOB.KJKHOEOBEPE(JLDANEKNAAH: false);
			KJLIPHBBBIC.KJKHOEOBEPE(JLDANEKNAAH: false);
			for (int i = 0; i < FNJCMEKCKII.Count; i++)
			{
				FNJCMEKCKII.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			for (int j = 0; j < GCEBILNKABO.Count; j++)
			{
				GCEBILNKABO.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			PPMMEFCMFFH.KJKHOEOBEPE(JLDANEKNAAH: true);
			PPMMEFCMFFH.SetSiblingIndex(0);
			BOONHJEEFLI();
			MPHBPLGGDNG obj = LBEDNFMBJNA(EMAJKONELNB.Text, 0) as MPHBPLGGDNG;
			obj?.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(399536));
			obj?.NHEEOCIMLBN(1);
			obj?.AGHHMENBCAK(IDJOLHPECMD: true);
			for (int k = 1; k < LFDDCFBFAHN.Count; k++)
			{
				LFDDCFBFAHN.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			return;
		}
		PPMMEFCMFFH.KJKHOEOBEPE(JLDANEKNAAH: false);
		RepeatedField<uint> repeatedField = dataById.NBLHJDLOIOB;
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		uint num = 0u;
		bool flag = false;
		foreach (uint item in repeatedField)
		{
			if (!Singleton<DJPFBGFCPHG>.Instance.FOFHINNBJCC(item))
			{
				continue;
			}
			if (Singleton<DJPFBGFCPHG>.Instance.IOCNINNDEBH(item))
			{
				if (Singleton<DJPFBGFCPHG>.Instance.KBPCLJEIBPM(item))
				{
					list.Add(item);
				}
				else
				{
					list2.Add(item);
				}
				flag |= Singleton<DJPFBGFCPHG>.Instance.IHBBLDEIPBE(item);
			}
			else if (!Singleton<DJPFBGFCPHG>.Instance.CEFOBMFBKGB(item))
			{
				num = item;
			}
		}
		HIOKOFEHFDN hIOKOFEHFDN = default;
		hIOKOFEHFDN.nodeIndex = 1;
		hIOKOFEHFDN.textIndex = 0;
		hIOKOFEHFDN.picIndex = 0;
		hIOKOFEHFDN.buffIndex = 0;
		foreach (uint item2 in list)
		{
			JNIOCKMCGHB(item2, ref hIOKOFEHFDN);
		}
		bool flag2 = list2.Count > 0;
		MFOJJCADFLK.KJKHOEOBEPE(JLDANEKNAAH: GFBAGMABFFP = (!DNJKHODJANO & flag2) && list.Count > 0, AAKDAINNPBB: BHMOHCMODJI);
		BHMOHCMODJI.SetSiblingIndex(hIOKOFEHFDN.nodeIndex++);
		foreach (uint item3 in list2)
		{
			JNIOCKMCGHB(item3, ref hIOKOFEHFDN);
		}
		for (int l = hIOKOFEHFDN.picIndex; l < FNJCMEKCKII.Count; l++)
		{
			FNJCMEKCKII.get_Item(l).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int m = hIOKOFEHFDN.textIndex; m < LFDDCFBFAHN.Count; m++)
		{
			LFDDCFBFAHN.get_Item(m).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int n = hIOKOFEHFDN.buffIndex; n < GCEBILNKABO.Count; n++)
		{
			GCEBILNKABO.get_Item(n).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		bool flag3 = !flag && num != 0;
		JPKLFHNLKOB.KJKHOEOBEPE(flag3);
		JPKLFHNLKOB.SetSiblingIndex(hIOKOFEHFDN.nodeIndex);
		if (flag3)
		{
			GBODIIGNLIF dataById2 = LKPKEOCIFAI.APCLPCFHIMM.GetDataById(num);
			PCDAIGGMDHP.text = dataById2?.BDJMOJPFCLI?.EFBNCCHMFCE ?? "";
			KJLIPHBBBIC.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(PCDAIGGMDHP.text));
		}
	}

	private EAPMCHGOPJO LBEDNFMBJNA(EMAJKONELNB PAPJDGEPNMB, int JFDBEBMJNEE)
	{
		switch (PAPJDGEPNMB)
		{
		case EMAJKONELNB.Pic:
			if (JFDBEBMJNEE >= FNJCMEKCKII.Count)
			{
				HCJCAJMKKGB item2 = new HCJCAJMKKGB(UnityEngine.Object.Instantiate(KEGKFBDFJML, OOIAHJJJGDH));
				FNJCMEKCKII.Add(item2);
				PNOLHACMBDE.Add(item2);
			}
			return FNJCMEKCKII.get_Item(JFDBEBMJNEE);
		case EMAJKONELNB.Text:
			if (JFDBEBMJNEE >= LFDDCFBFAHN.Count)
			{
				MPHBPLGGDNG item3 = new MPHBPLGGDNG(UnityEngine.Object.Instantiate(CNJONPCIGPB, OOIAHJJJGDH));
				LFDDCFBFAHN.Add(item3);
				PNOLHACMBDE.Add(item3);
			}
			return LFDDCFBFAHN.get_Item(JFDBEBMJNEE);
		case EMAJKONELNB.Buff:
			if (JFDBEBMJNEE >= GCEBILNKABO.Count)
			{
				KIHOHOGJPEA item = new KIHOHOGJPEA(UnityEngine.Object.Instantiate(EBDOGLMIIPO, OOIAHJJJGDH));
				GCEBILNKABO.Add(item);
				PNOLHACMBDE.Add(item);
			}
			return GCEBILNKABO.get_Item(JFDBEBMJNEE);
		default:
			return null;
		}
	}

	private void GFKMPGGIODA()
	{
		KEGKFBDFJML.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHMOHCMODJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		JPKLFHNLKOB.KJKHOEOBEPE(JLDANEKNAAH: false);
		EBDOGLMIIPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		CNJONPCIGPB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void GJMBAKBNCOK()
	{
		DJPFHICCKCH dPHKIJKNJMH = DPHKIJKNJMH;
		if ((uint)dPHKIJKNJMH > 1u)
		{
			_ = 2;
		}
		else
		{
			EGHIGNIGKOH();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (EAPMCHGOPJO item in PNOLHACMBDE)
		{
			item.MHEEICBDOEE();
		}
		PNOLHACMBDE.Clear();
		FNJCMEKCKII.Clear();
		LFDDCFBFAHN.Clear();
		GCEBILNKABO.Clear();
		JHGIJIEJKGJ?.Invoke();
		CNPANDPECGB?.Kill();
		CNPANDPECGB = null;
		LHFIEIMFIJH?.OFCHJEBIIKP();
		LHFIEIMFIJH = null;
		LFDCLLIFNAN?.OFCHJEBIIKP();
		LFDCLLIFNAN = null;
	}

	[CompilerGenerated]
	private void NCKIMHPAJAJ()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		for (int i = 0; i < IKLMPCNJOLB.Count; i++)
		{
			if (IKLMPCNJOLB.get_Item(i) == COHEJIEPBFB)
			{
				if (i > 0)
				{
					DNFPKJBDDMF(IKLMPCNJOLB.get_Item(i - 1));
				}
				break;
			}
		}
	}

	private void HNBGENIMALI()
	{
		if (DPHKIJKNJMH == DJPFHICCKCH.NewTipWithStoryList)
		{
			EBNHMJKLBHO.NDHGHLJMJKB = IKLMPCNJOLB.Count;
			EBNHMJKLBHO.OOBMAFNFHCM();
		}
	}

	private void JCFNDFCHEDJ()
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		if (!Singleton<DJPFBGFCPHG>.Instance.BAKDPAAGHGI(COHEJIEPBFB))
		{
			if (Singleton<DJPFBGFCPHG>.Instance.KDOMFABEJCI(COHEJIEPBFB))
			{
				list.Add(COHEJIEPBFB);
			}
			else
			{
				LoggerHelper.Info($"故事节点未解锁: {COHEJIEPBFB}");
			}
		}
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(COHEJIEPBFB);
		if (dataById != null)
		{
			foreach (uint item in dataById.NBLHJDLOIOB)
			{
				if (Singleton<DJPFBGFCPHG>.Instance.IDMJNGLGMMN(item) && !Singleton<DJPFBGFCPHG>.Instance.KBPCLJEIBPM(item))
				{
					list2.Add(item);
				}
			}
		}
		if ((list.Count > 0 || list2.Count > 0) && !DNJKHODJANO)
		{
			Singleton<DJPFBGFCPHG>.Instance.PMJLFALIJAJ(list, list2, (int ACLKPJIAEPK) =>
			{
				if (ACLKPJIAEPK.PDGJBGCPCDD())
				{
					HNBGENIMALI();
				}
			});
		}
		HIPILFOAMEH.ALCCDFFDAEF(Singleton<DJPFBGFCPHG>.Instance.NPNLLFBIADA(), Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK()?.IHCHOJFOAAJ ?? 0, Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG(), COHEJIEPBFB);
	}

	[CompilerGenerated]
	private void PCJAOHEFHNP(object BPHHALPPCME)
	{
		LLDDLHAOJDA();
	}

	private void OJMJNLKDBKG()
	{
		ODDAPEMABAE.KJKHOEOBEPE(DPHKIJKNJMH != DJPFHICCKCH.NewTipWithStoryList);
		GFKMPGGIODA();
		if (DPHKIJKNJMH == DJPFHICCKCH.PlainText)
		{
			ECGLNLIJCAN();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: false);
		PPMMEFCMFFH.KJKHOEOBEPE(JLDANEKNAAH: false);
		BNIKEJEGCGO();
		GEIBLOHADIF();
		OJMJNLKDBKG();
		DCDFFNKNKPH.KJKHOEOBEPE(DPHKIJKNJMH == DJPFHICCKCH.NewTipWithStoryList);
		if (DPHKIJKNJMH == DJPFHICCKCH.NewTipWithStoryList)
		{
			uint num = IABCHNHJHPO();
			uint num2 = EJDMJLOACCL();
			if (num != 0)
			{
				DNFPKJBDDMF(num);
			}
			else if (num2 != 0)
			{
				DNFPKJBDDMF(num2);
			}
			else if (IKLMPCNJOLB.Count > 0)
			{
				DNFPKJBDDMF(IKLMPCNJOLB.get_Item(0));
			}
			else
			{
				LoggerHelper.Error("[GuildWar] 没有 story 信息");
			}
		}
		else if (DPHKIJKNJMH == DJPFHICCKCH.SingleStory)
		{
			if (IKLMPCNJOLB.Count > 0)
			{
				DNFPKJBDDMF(IKLMPCNJOLB.get_Item(0));
			}
			else
			{
				LoggerHelper.Error("[GuildWar] 没有 story 信息");
			}
		}
		else
		{
			OOBMAFNFHCM();
		}
	}

	private uint IABCHNHJHPO()
	{
		foreach (uint item in IKLMPCNJOLB)
		{
			if (LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item).PAPJDGEPNMB == 6)
			{
				return item;
			}
		}
		return 0u;
	}

	private uint EJDMJLOACCL()
	{
		foreach (uint item in IKLMPCNJOLB)
		{
			foreach (uint item2 in LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item).NBLHJDLOIOB)
			{
				if (Singleton<DJPFBGFCPHG>.Instance.IDMJNGLGMMN(item2) && !Singleton<DJPFBGFCPHG>.Instance.KBPCLJEIBPM(item2))
				{
					return item;
				}
			}
		}
		return 0u;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		BLMPFCPDMNO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void HACFNKOEBAE()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		for (int i = 0; i < IKLMPCNJOLB.Count; i++)
		{
			if (IKLMPCNJOLB.get_Item(i) == COHEJIEPBFB)
			{
				if (i < IKLMPCNJOLB.Count - 1)
				{
					DNFPKJBDDMF(IKLMPCNJOLB.get_Item(i + 1));
				}
				break;
			}
		}
	}

	private void BNIKEJEGCGO()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		IECMPNLAMBA = new NKGGOFPEMDB(PFBABGBJCEC, CJFGBEHPGAK);
		IECMPNLAMBA.FEJIFPHPEGM(() =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				for (int i = 0; i < IKLMPCNJOLB.Count; i++)
				{
					if (IKLMPCNJOLB.get_Item(i) == COHEJIEPBFB)
					{
						if (i > 0)
						{
							DNFPKJBDDMF(IKLMPCNJOLB.get_Item(i - 1));
						}
						break;
					}
				}
			}
		});
		IECMPNLAMBA.COLOPNEGPOD(() =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				for (int i = 0; i < IKLMPCNJOLB.Count; i++)
				{
					if (IKLMPCNJOLB.get_Item(i) == COHEJIEPBFB)
					{
						if (i < IKLMPCNJOLB.Count - 1)
						{
							DNFPKJBDDMF(IKLMPCNJOLB.get_Item(i + 1));
						}
						break;
					}
				}
			}
		});
		IECMPNLAMBA.EINGKOKPMLD(() => COHEJIEPBFB != IKLMPCNJOLB.get_Item(0));
		IECMPNLAMBA.OCLLDACDFED(() => COHEJIEPBFB != IKLMPCNJOLB.get_Item(IKLMPCNJOLB.Count - 1));
		CJFGBEHPGAK.KJKHOEOBEPE((IKLMPCNJOLB?.Count ?? 0) > 1);
	}

	protected override void EHGDEJNJBGA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: starg 157 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void LGGIHPEDMPH(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public AFNHDHGBDFO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (!(BLBAOLKJKLI.CEGOMBCLFEM is GEGHPENBINN gEGHPENBINN))
		{
			LoggerHelper.Info("参数类型错误");
			return;
		}
		DPHKIJKNJMH = gEGHPENBINN.NLCEOGLCJCH;
		IKLMPCNJOLB = gEGHPENBINN.ADIKDFEAKNF;
		EOGMDEECIKJ = gEGHPENBINN.MDOLPBCBPDE;
		JOIENFAMAJP = gEGHPENBINN.GOLAOIABNFD;
		MPLCHNIBABH = gEGHPENBINN.FKDGELDHGHP;
		JHGIJIEJKGJ = gEGHPENBINN.FLENMJFHPKK;
		DNJKHODJANO = gEGHPENBINN.HHDHJNNDNHM;
	}
}
