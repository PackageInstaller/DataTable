using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.UI;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAAGLMJHEPO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class AKHBFBFMEOB
	{
		[CompilerGenerated]
		private KBIMMDNIDIF MICNAJJAALF__BackingField;

		public bool OBIFKEOGCFF;

		public KBIMMDNIDIF GKAOBEIONNK
		{
			[CompilerGenerated]
			get
			{
				return MICNAJJAALF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MICNAJJAALF__BackingField = value;
			}
		}

		public AKHBFBFMEOB(KBIMMDNIDIF AABOOPELKBB, bool CHBOGBJFMKI = true)
		{
			GKAOBEIONNK = AABOOPELKBB;
			OBIFKEOGCFF = CHBOGBJFMKI;
		}
	}

	private class OFJOGIOOMIN : global::ILIPKMFINDP<KBIMMDNIDIF>
	{
		private Text ADDOEFIDCLO;

		private Button LNJFLMIBCBO;

		private Transform MDGMFNHPDKE;

		public OFJOGIOOMIN(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			ADDOEFIDCLO = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			LNJFLMIBCBO = componentInChildren.GMBACJEEACH<Button>("mBtn_ComTab1ItemV2");
			MDGMFNHPDKE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		}

		public override void OOBMAFNFHCM()
		{
			switch (CFAFBBKOGLP)
			{
			case KBIMMDNIDIF.GainChip:
				ADDOEFIDCLO.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381025L).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			case KBIMMDNIDIF.GainSuit:
				ADDOEFIDCLO.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381024L).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			}
		}

		protected override void FGHJMIMGFCH(bool GFDABLKFBKG)
		{
			base.FGHJMIMGFCH(GFDABLKFBKG);
		}

		public void PKBKGFGNFBL()
		{
		}
	}

	public enum KBIMMDNIDIF
	{
		GainChip,
		GainSuit
	}

	public class ILIICOLHEOL : FCIOAMHJMGM
	{
		private class OCDDMPKHHAC : global::IEHFMHJIOKH<uint>
		{
			private Text DCLHIBHKHKB;

			private Text JLANDIPLNBF;

			private Image CKGMOEGALKN;

			private Image FDICMEEPPGO;

			private Transform MHJBILDBJLP;

			private Image BFKPOBBLOMC;

			private Text KGMMMCNIDNE;

			private Image IIPCGNNALFM;

			private Text CDPGIPFGCHG;

			private Transform NPMIAKICFEF;

			private GFButton LGIJLGKEHGO;

			private ScrollListChild DKNPBPGEHMI;

			private Image IBLGKKBNOFJ;

			private bool DAICPCLAKHB;

			private string NKNEFHJFHCB = "Img_RogueStore_Qulity{0}_S";

			public OCDDMPKHHAC(RectTransform IIHMKDNGOAA, bool CHBOGBJFMKI)
				: base(IIHMKDNGOAA)
			{
				DAICPCLAKHB = CHBOGBJFMKI;
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
				JLANDIPLNBF = componentInChildren.GMBACJEEACH<Text>("mText_Info");
				MHJBILDBJLP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Tag");
				if (MHJBILDBJLP != null)
				{
					MHJBILDBJLP.gameObject.SetActive(value: true);
				}
				BFKPOBBLOMC = componentInChildren.GMBACJEEACH<Image>("mImg_Type1");
				KGMMMCNIDNE = componentInChildren.GMBACJEEACH<Text>("mText_Type1");
				IIPCGNNALFM = componentInChildren.GMBACJEEACH<Image>("mImg_Type2");
				CDPGIPFGCHG = componentInChildren.GMBACJEEACH<Text>("mText_Type2");
				if (CHBOGBJFMKI)
				{
					componentInChildren.GMBACJEEACH<Transform>("mGrpItem").KJKHOEOBEPE(JLDANEKNAAH: true);
					CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImageItem");
					FDICMEEPPGO = componentInChildren.GMBACJEEACH<Image>("mImageItemQuality");
					FDICMEEPPGO.KJKHOEOBEPE(JLDANEKNAAH: true);
					DKNPBPGEHMI = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Child");
					if (DKNPBPGEHMI != null)
					{
						LuaBindingNew componentInChildren2 = DKNPBPGEHMI.GHHMGPGKEBD(DKNPBPGEHMI.transform.parent).GetComponentInChildren<LuaBindingNew>(includeInactive: true);
						CDPGIPFGCHG = componentInChildren2.GMBACJEEACH<Text>("mText_Type");
						LuaBindingNew componentInChildren3 = DKNPBPGEHMI.GHHMGPGKEBD(DKNPBPGEHMI.transform.parent).GetComponentInChildren<LuaBindingNew>(includeInactive: true);
						KGMMMCNIDNE = componentInChildren3.GMBACJEEACH<Text>("mText_Type");
					}
					IBLGKKBNOFJ = componentInChildren.GMBACJEEACH<Image>("mImageItemLine");
					IBLGKKBNOFJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				else
				{
					NPMIAKICFEF = componentInChildren.GMBACJEEACH<Transform>("mBtn_Chip");
					NPMIAKICFEF.GetComponent<UIContainer>()?.BAELAHFIHKD();
					LuaBindingNew componentInChildren4 = NPMIAKICFEF.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
					LGIJLGKEHGO = componentInChildren4.GMBACJEEACH<GFButton>("mBtn");
					CKGMOEGALKN = componentInChildren4.GMBACJEEACH<Image>("mImage_Icon");
					FDICMEEPPGO = componentInChildren4.GMBACJEEACH<Image>("mImg_Quality");
					LGIJLGKEHGO.enabled = false;
				}
				NPMIAKICFEF.KJKHOEOBEPE(JLDANEKNAAH: true);
				JLANDIPLNBF.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, (!CHBOGBJFMKI) ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}

			public override void OOBMAFNFHCM()
			{
				uint jPCDKDEOKMG = JPCDKDEOKMG;
				BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(jPCDKDEOKMG);
				if (dataById == null)
				{
					return;
				}
				DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				JLANDIPLNBF.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
				CKGMOEGALKN.DMDCAAIMKDO(IAGMCJFLOIF.DFCKHGADHHJ(dataById));
				if (DAICPCLAKHB)
				{
					IBLGKKBNOFJ.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.IILPPJKCLIO);
					FDICMEEPPGO.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.IILPPJKCLIO);
				}
				else
				{
					FDICMEEPPGO.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(string.Format(NKNEFHJFHCB, 5 - dataById.LLHOLOLDGHL)));
				}
				BAKDEEOMEOF dataById2 = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(dataById.NLCEOGLCJCH);
				if (dataById2 != null)
				{
					if (KGMMMCNIDNE != null)
					{
						KGMMMCNIDNE.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
					}
					if (BFKPOBBLOMC != null)
					{
						BFKPOBBLOMC.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById2.DBCFOPGIJNN);
					}
				}
				PJAOPECDDME dataById3 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById.LCHEENAAGGA);
				if (dataById3 != null)
				{
					if (CDPGIPFGCHG != null)
					{
						CDPGIPFGCHG.text = dataById3.HFPBKKEMBMI.EFBNCCHMFCE;
					}
					if (IIPCGNNALFM != null)
					{
						IIPCGNNALFM.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById3.HJANMMINPGN);
					}
				}
			}
		}

		private SuperChatScrollerController CMKMNMPAKDE;

		private RectTransform OOMFNDCEKIO;

		private RectTransform EPMPLPGCNAN;

		private readonly List<uint> OOALHOIFHHD = new List<uint>();

		private bool HGCHLDCLKJH;

		public override void OOBMAFNFHCM()
		{
			if (OOALHOIFHHD.Count == 0)
			{
				RectTransform oOMFNDCEKIO = OOMFNDCEKIO;
				if ((object)oOMFNDCEKIO != null)
				{
					oOMFNDCEKIO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				}
				RectTransform ePMPLPGCNAN = EPMPLPGCNAN;
				if ((object)ePMPLPGCNAN != null)
				{
					ePMPLPGCNAN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
			}
			else
			{
				RectTransform oOMFNDCEKIO2 = OOMFNDCEKIO;
				if ((object)oOMFNDCEKIO2 != null)
				{
					oOMFNDCEKIO2.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
				RectTransform ePMPLPGCNAN2 = EPMPLPGCNAN;
				if ((object)ePMPLPGCNAN2 != null)
				{
					ePMPLPGCNAN2.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				}
				CMKMNMPAKDE.FHFAPLPACHG(OOALHOIFHHD.Count);
			}
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				CMKMNMPAKDE.OOBMAFNFHCM();
				CMKMNMPAKDE.CHMBEHKCGJE(0, 0f);
				CMKMNMPAKDE.HCGEOCMKBIB();
			});
		}

		public ILIICOLHEOL(RectTransform IIHMKDNGOAA, bool CHBOGBJFMKI, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null, RectTransform BMFLPMEDNBG = null, RectTransform AGJMLNJBCDG = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			HGCHLDCLKJH = CHBOGBJFMKI;
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			CMKMNMPAKDE = componentInChildren.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
			OOMFNDCEKIO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpList");
			EPMPLPGCNAN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
			if (HGCHLDCLKJH)
			{
				OOMFNDCEKIO = AGJMLNJBCDG;
				EPMPLPGCNAN = BMFLPMEDNBG;
			}
		}

		private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopListViewItem2ForChat HPPBJHDCLJE)
		{
			if (HPPBJHDCLJE.DMLAAAJAFLL is OCDDMPKHHAC oCDDMPKHHAC)
			{
				uint dMLAAAJAFLL = OOALHOIFHHD.PIDHLKAKPIE(JFDBEBMJNEE, 0u);
				oCDDMPKHHAC.PKBKGFGNFBL(dMLAAAJAFLL);
				oCDDMPKHHAC.OOBMAFNFHCM();
			}
		}

		protected override UniTask HAPIHHEIADM()
		{
			OOALHOIFHHD.Clear();
			CMKMNMPAKDE.FNDPOPNPFMI = null;
			CMKMNMPAKDE.PLPAJEHLGFB = null;
			return base.HAPIHHEIADM();
		}

		[CompilerGenerated]
		private void MPCEAJGKJOK(object BPHHALPPCME)
		{
			CMKMNMPAKDE.OOBMAFNFHCM();
			CMKMNMPAKDE.CHMBEHKCGJE(0, 0f);
			CMKMNMPAKDE.HCGEOCMKBIB();
		}

		private void KFPHNKPNIPP(LoopListViewItem2ForChat HPPBJHDCLJE)
		{
			HPPBJHDCLJE.DMLAAAJAFLL = new OCDDMPKHHAC(HPPBJHDCLJE.HEBBAPGFALO, HGCHLDCLKJH);
		}

		protected override UniTask ABFGFMNBKDO()
		{
			CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
			CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
			OOALHOIFHHD.Clear();
			OOALHOIFHHD.AddRange(PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GDFCALCMAJD());
			OOALHOIFHHD.Sort((uint x, uint y) =>
			{
				BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(x);
				return LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(y).LLHOLOLDGHL.CompareTo(dataById.LLHOLOLDGHL);
			});
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}
	}

	public class DAMMGMNEDJI : FCIOAMHJMGM
	{
		private class JBPDAMLNGKK : global::IEHFMHJIOKH<BAKDEEOMEOF>
		{
			private class CEAIBFFEJKP : global::IEHFMHJIOKH<LMAKDPECGDF>
			{
				private Transform JKGCGJEILDL;

				private Text DCLHIBHKHKB;

				private Text JLANDIPLNBF;

				private Image CKGMOEGALKN;

				private Text MDJJJFOPKKN;

				private Transform KNLOEPNJDIK;

				private Transform GKEAPMCANKJ;

				private GFButton NPMIAKICFEF;

				private bool HGCHLDCLKJH;

				private Transform MHJBILDBJLP;

				public override void OOBMAFNFHCM()
				{
					LMAKDPECGDF jPCDKDEOKMG = JPCDKDEOKMG;
					if (jPCDKDEOKMG == null)
					{
						return;
					}
					HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(jPCDKDEOKMG.PAICNDDONKG);
					if (dataById == null)
					{
						return;
					}
					uint num = jPCDKDEOKMG.INBEPFFJIJG;
					uint num2 = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(jPCDKDEOKMG.MFCEICGKLFP);
					num2 = ((num2 > num) ? num : num2);
					CKGMOEGALKN.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(jPCDKDEOKMG.GPCAEFFCAME));
					if (num2 < num)
					{
						DCLHIBHKHKB.text = $"<color=#808080>{dataById.LOFOELMBDBM.EFBNCCHMFCE}【{num2}/{num}】</color>";
					}
					else
					{
						string format = $"<color=#384B52>{dataById.LOFOELMBDBM.EFBNCCHMFCE}</color><color=#F26C1C>【{num2}/{num}】</color>";
						if (!HGCHLDCLKJH)
						{
							format = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381111L).NHIJNFCHPLL.EFBNCCHMFCE;
						}
						DCLHIBHKHKB.text = string.Format(format, dataById.LOFOELMBDBM.EFBNCCHMFCE, num2, num);
					}
					JLANDIPLNBF.text = FKMFKJHEBJL.GCFGFDPMHFF(jPCDKDEOKMG.PAICNDDONKG);
					if (MDJJJFOPKKN != null)
					{
						MDJJJFOPKKN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}

				public void APHONHMEMJG(bool ECACABAAFDJ)
				{
					if (HGCHLDCLKJH)
					{
						JKGCGJEILDL.KJKHOEOBEPE(ECACABAAFDJ);
					}
					if (KNLOEPNJDIK != null)
					{
						KNLOEPNJDIK.GGIKAPJFCNL<CanvasGroup>().alpha = (ECACABAAFDJ ? 1f : 0.5f);
					}
				}

				public CEAIBFFEJKP(RectTransform IIHMKDNGOAA, bool CHBOGBJFMKI)
					: base(IIHMKDNGOAA)
				{
					HGCHLDCLKJH = CHBOGBJFMKI;
					JKGCGJEILDL = IIHMKDNGOAA;
					LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
					DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
					JLANDIPLNBF = componentInChildren.GMBACJEEACH<Text>("mText_Info");
					KNLOEPNJDIK = componentInChildren.GMBACJEEACH<Transform>("mAnimator_Root");
					CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
					MDJJJFOPKKN = componentInChildren.GMBACJEEACH<Text>("mText_BuildName");
					GKEAPMCANKJ = componentInChildren.GMBACJEEACH<Transform>("mTrans_Suit");
					NPMIAKICFEF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Chip");
					MHJBILDBJLP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Tag");
					if (CHBOGBJFMKI)
					{
						CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImgSkinIcon");
						componentInChildren.GMBACJEEACH<Transform>("mGrpSkin").KJKHOEOBEPE(JLDANEKNAAH: true);
					}
					else
					{
						CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
					}
					if (MHJBILDBJLP != null)
					{
						MHJBILDBJLP.gameObject.SetActive(value: false);
					}
					NPMIAKICFEF.KJKHOEOBEPE(JLDANEKNAAH: false);
					GKEAPMCANKJ.KJKHOEOBEPE(JLDANEKNAAH: true);
					JLANDIPLNBF.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, (!CHBOGBJFMKI) ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
			}

			private Text DCLHIBHKHKB;

			private Text ALECGJNLLNK;

			private List<Transform> MNIKDEOKAAL = new List<Transform>();

			private GFButton EIKEJBEIJJP;

			private ScrollListChild PFEICLKLIMB;

			private Animator EOBHELMIIEL;

			private Transform BNFECNMJNFE;

			private readonly List<CEAIBFFEJKP> NPDICGNCIEG = new List<CEAIBFFEJKP>();

			[CompilerGenerated]
			private bool IBOJMKKMBPL__BackingField;

			private static readonly int AEGBDPPNNHC = Animator.StringToHash("Selected");

			private readonly bool HGCHLDCLKJH;

			private bool OEEANKAJDLH
			{
				[CompilerGenerated]
				get
				{
					return IBOJMKKMBPL__BackingField;
				}
				[CompilerGenerated]
				set
				{
					IBOJMKKMBPL__BackingField = value;
				}
			}

			public override void OOBMAFNFHCM()
			{
			}

			private void APHONHMEMJG()
			{
				List<(uint, uint, uint, bool)> list = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GHAMKBHFLFO();
				foreach (CEAIBFFEJKP item in NPDICGNCIEG)
				{
					item.FCHGPGONDMM(HGCHLDCLKJH || OEEANKAJDLH);
					bool eCACABAAFDJ = false;
					foreach (var item2 in list)
					{
						if (item2.Item1 == JPCDKDEOKMG.IHCHOJFOAAJ)
						{
							eCACABAAFDJ = item2.Item2 >= item.MDOEPDEILIN.DLNMMODBIIJ;
							break;
						}
					}
					item.APHONHMEMJG(eCACABAAFDJ);
				}
			}

			private void KDGJDBLGEOG(GameObject PJIBLJBPEAO)
			{
				OEEANKAJDLH = !OEEANKAJDLH;
				foreach (CEAIBFFEJKP item in NPDICGNCIEG)
				{
					item.FCHGPGONDMM(OEEANKAJDLH);
				}
				if (EOBHELMIIEL != null)
				{
					EOBHELMIIEL.SetBool(AEGBDPPNNHC, OEEANKAJDLH);
				}
			}

			protected override void IBFLLHDMMKE()
			{
				NPDICGNCIEG.HIBOLFFMMNI();
			}

			protected override void JCIJBBHKLCP()
			{
				OEEANKAJDLH = false;
				NPDICGNCIEG.HIBOLFFMMNI();
				BAKDEEOMEOF jPCDKDEOKMG = JPCDKDEOKMG;
				if (jPCDKDEOKMG == null)
				{
					return;
				}
				List<LMAKDPECGDF> list = IAGMCJFLOIF.GKDNDMPNCFO(jPCDKDEOKMG.IHCHOJFOAAJ);
				DCLHIBHKHKB.text = jPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
				PFEICLKLIMB.PNIJEOPHBEE();
				if (list != null)
				{
					foreach (LMAKDPECGDF item in list)
					{
						CEAIBFFEJKP cEAIBFFEJKP = new CEAIBFFEJKP(PFEICLKLIMB.JBJILGPFMHJ() as RectTransform, HGCHLDCLKJH);
						cEAIBFFEJKP.PKBKGFGNFBL(item);
						cEAIBFFEJKP.OOBMAFNFHCM();
						cEAIBFFEJKP.FCHGPGONDMM(KGLHBNLBMMA: true);
						NPDICGNCIEG.Add(cEAIBFFEJKP);
					}
				}
				APHONHMEMJG();
				IJKPAOBMGIF();
			}

			public void ACIOMHMDJNP()
			{
				OEEANKAJDLH = false;
				KDGJDBLGEOG(null);
			}

			public JBPDAMLNGKK(RectTransform IIHMKDNGOAA, bool CHBOGBJFMKI = false)
				: base(IIHMKDNGOAA)
			{
				HGCHLDCLKJH = CHBOGBJFMKI;
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
				PFEICLKLIMB = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollChild_ContentRoot");
				if (CHBOGBJFMKI)
				{
					return;
				}
				EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
				EIKEJBEIJJP = componentInChildren.GMBACJEEACH<GFButton>("mBtn_TopTitle");
				ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
				MNIKDEOKAAL.Add(componentInChildren.GMBACJEEACH<Transform>("Trans_Dot1"));
				MNIKDEOKAAL.Add(componentInChildren.GMBACJEEACH<Transform>("Trans_Dot2"));
				MNIKDEOKAAL.Add(componentInChildren.GMBACJEEACH<Transform>("Trans_Dot3"));
				BNFECNMJNFE = componentInChildren.GMBACJEEACH<Transform>("ImgArrow");
				foreach (Transform item in MNIKDEOKAAL)
				{
					item.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}

			private void IJKPAOBMGIF()
			{
				if (HGCHLDCLKJH)
				{
					return;
				}
				int num = 0;
				BAKDEEOMEOF jPCDKDEOKMG = JPCDKDEOKMG;
				List<(uint, uint, uint, bool)> list = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GHAMKBHFLFO();
				List<LMAKDPECGDF> list2 = IAGMCJFLOIF.GKDNDMPNCFO(jPCDKDEOKMG.IHCHOJFOAAJ);
				foreach (LMAKDPECGDF item in list2)
				{
					MNIKDEOKAAL.get_Item(num).KJKHOEOBEPE(JLDANEKNAAH: true);
					bool flag = false;
					foreach (var item2 in list)
					{
						if (item2.Item1 == JPCDKDEOKMG.IHCHOJFOAAJ && item2.Item2 >= item.DLNMMODBIIJ)
						{
							MNIKDEOKAAL.get_Item(num).GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
							MNIKDEOKAAL.get_Item(num).GetChild(1).KJKHOEOBEPE(JLDANEKNAAH: true);
							flag = true;
						}
					}
					if (!flag)
					{
						MNIKDEOKAAL.get_Item(num).GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: true);
						MNIKDEOKAAL.get_Item(num).GetChild(1).KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					num++;
				}
				bool flag2 = list2.Count > 0;
				if (flag2)
				{
					MHCKECCEIAH.DCCGIKDBLPO(EIKEJBEIJJP).onClick = KDGJDBLGEOG;
				}
				BNFECNMJNFE.KJKHOEOBEPE(flag2);
				EOBHELMIIEL.SetBool(AEGBDPPNNHC, OEEANKAJDLH);
				uint num2 = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(jPCDKDEOKMG.IHCHOJFOAAJ);
				ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381099), num2);
			}
		}

		[CompilerGenerated]
		private sealed class FNCMAAONGAP
		{
			public ScrollRect scrollRect;

			public DAMMGMNEDJI _003C_003E4__this;

			internal void PNEJKPGFCEC(object o)
			{
				scrollRect.verticalNormalizedPosition = 1f;
				if (_003C_003E4__this.HGCHLDCLKJH)
				{
					return;
				}
				bool flag = false;
				foreach (JBPDAMLNGKK item in _003C_003E4__this.NPDICGNCIEG)
				{
					item.OOBMAFNFHCM();
					if (!flag)
					{
						item.ACIOMHMDJNP();
						flag = true;
					}
				}
			}

			public FNCMAAONGAP()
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

		private ScrollListChild FAALMOIFKAC;

		private RectTransform OOMFNDCEKIO;

		private RectTransform EPMPLPGCNAN;

		private RectTransform NPCODMFMJCI;

		private readonly List<JBPDAMLNGKK> NPDICGNCIEG = new List<JBPDAMLNGKK>();

		private bool HGCHLDCLKJH;

		private readonly List<uint> FBHONOOKMFB = new List<uint>();

		protected override UniTask ABFGFMNBKDO()
		{
			NPDICGNCIEG.Clear();
			List<(uint, uint, uint, bool)> list = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GHAMKBHFLFO();
			List<BAKDEEOMEOF> list2 = PBHNNFLPLEH.GMBACJEEACH().DBFHGBHNGME();
			FAALMOIFKAC.PNIJEOPHBEE();
			FBHONOOKMFB.Clear();
			if (HGCHLDCLKJH)
			{
				foreach (var item in list)
				{
					foreach (LMAKDPECGDF item2 in LKPKEOCIFAI.EJPIJJLLGAF.GetList())
					{
						if (item2.MFCEICGKLFP == item.Item1 && item.Item2 >= item2.INBEPFFJIJG)
						{
							FBHONOOKMFB.Add(item.Item1);
							break;
						}
					}
				}
			}
			else
			{
				foreach (BAKDEEOMEOF item3 in list2)
				{
					FBHONOOKMFB.Add(item3.IHCHOJFOAAJ);
				}
			}
			FBHONOOKMFB.Sort((uint x, uint y) => PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(y).CompareTo(PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(x)));
			foreach (uint item4 in FBHONOOKMFB)
			{
				BAKDEEOMEOF dataById = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(item4);
				JBPDAMLNGKK jBPDAMLNGKK = new JBPDAMLNGKK(FAALMOIFKAC.JBJILGPFMHJ() as RectTransform, HGCHLDCLKJH);
				jBPDAMLNGKK.PKBKGFGNFBL(dataById);
				jBPDAMLNGKK.OOBMAFNFHCM();
				NPDICGNCIEG.Add(jBPDAMLNGKK);
			}
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		public override void OOBMAFNFHCM()
		{
			FNCMAAONGAP CS_0024_003C_003E8__locals5 = new FNCMAAONGAP();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			if (NPDICGNCIEG.Count == 0)
			{
				RectTransform oOMFNDCEKIO = OOMFNDCEKIO;
				if ((object)oOMFNDCEKIO != null)
				{
					oOMFNDCEKIO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				}
				RectTransform ePMPLPGCNAN = EPMPLPGCNAN;
				if ((object)ePMPLPGCNAN != null)
				{
					ePMPLPGCNAN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
				if (HGCHLDCLKJH)
				{
					NPCODMFMJCI.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			else
			{
				RectTransform oOMFNDCEKIO2 = OOMFNDCEKIO;
				if ((object)oOMFNDCEKIO2 != null)
				{
					oOMFNDCEKIO2.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
				RectTransform ePMPLPGCNAN2 = EPMPLPGCNAN;
				if ((object)ePMPLPGCNAN2 != null)
				{
					ePMPLPGCNAN2.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				}
				if (HGCHLDCLKJH)
				{
					NPCODMFMJCI.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(OOMFNDCEKIO);
			CS_0024_003C_003E8__locals5.scrollRect = OOMFNDCEKIO.GetComponent<ScrollRect>();
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
			{
				CS_0024_003C_003E8__locals5.scrollRect.verticalNormalizedPosition = 1f;
				if (CS_0024_003C_003E8__locals5._003C_003E4__this.HGCHLDCLKJH)
				{
					return;
				}
				bool flag = false;
				foreach (JBPDAMLNGKK item in CS_0024_003C_003E8__locals5._003C_003E4__this.NPDICGNCIEG)
				{
					item.OOBMAFNFHCM();
					if (!flag)
					{
						item.ACIOMHMDJNP();
						flag = true;
					}
				}
			});
		}

		protected override UniTask HAPIHHEIADM()
		{
			NPDICGNCIEG.HIBOLFFMMNI();
			return base.HAPIHHEIADM();
		}

		public DAMMGMNEDJI(RectTransform IIHMKDNGOAA, bool CHBOGBJFMKI, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null, RectTransform BMFLPMEDNBG = null, RectTransform PGGBMCNNHIB = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			HGCHLDCLKJH = CHBOGBJFMKI;
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
			OOMFNDCEKIO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpList");
			EPMPLPGCNAN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
			if (HGCHLDCLKJH)
			{
				NPCODMFMJCI = PGGBMCNNHIB;
				EPMPLPGCNAN = BMFLPMEDNBG;
			}
		}
	}

	private Button GDAFPBPJKPG;

	private Button LEDMAFIMOLA;

	private RectTransform EIIEINHLLJA;

	private RectTransform CMAMELAILIK;

	private ScrollListChild EHAMIKAPJOL;

	private readonly global::KHAAHMLILNE<global::ILIPKMFINDP<KBIMMDNIDIF>, KBIMMDNIDIF> MJPGHMECBDF = new global::KHAAHMLILNE<global::ILIPKMFINDP<KBIMMDNIDIF>, KBIMMDNIDIF>();

	private readonly global::KHALMBNHAMD<FCIOAMHJMGM, KBIMMDNIDIF> EMFOPHCGEEF = new global::KHALMBNHAMD<FCIOAMHJMGM, KBIMMDNIDIF>();

	private AKHBFBFMEOB ADDKIFNONCJ;

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void CGECMKLPJAO()
	{
	}

	public PAAGLMJHEPO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private FCIOAMHJMGM HLMOECMBABF(KBIMMDNIDIF AABOOPELKBB)
	{
		return AABOOPELKBB switch
		{
			KBIMMDNIDIF.GainChip => (FCIOAMHJMGM)new ILIICOLHEOL(EIIEINHLLJA, ADDKIFNONCJ.OBIFKEOGCFF), 
			KBIMMDNIDIF.GainSuit => new DAMMGMNEDJI(CMAMELAILIK, ADDKIFNONCJ.OBIFKEOGCFF), 
			_ => null, 
		};
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		base.FALCDMCOLAO();
	}

	private void BMFCNNGCNIO(KBIMMDNIDIF NLAPLMOGJLC, KBIMMDNIDIF MBJFDNPFFDM)
	{
		EMFOPHCGEEF.CNDBBOIPNFJ(NLAPLMOGJLC, MBJFDNPFFDM);
	}

	protected override void FAGHHFMMNLH()
	{
		ADDKIFNONCJ = (AKHBFBFMEOB)MMCIMBBDCPD.CEGOMBCLFEM;
		MJPGHMECBDF.MLOGMAKDOEA(ADDKIFNONCJ.GKAOBEIONNK);
		EIIEINHLLJA.KJKHOEOBEPE(ADDKIFNONCJ.GKAOBEIONNK == KBIMMDNIDIF.GainChip);
		CMAMELAILIK.KJKHOEOBEPE(ADDKIFNONCJ.GKAOBEIONNK == KBIMMDNIDIF.GainSuit);
		if (ADDKIFNONCJ.OBIFKEOGCFF)
		{
			KCDICALHIMI();
		}
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		LEDMAFIMOLA = componentInChildren.GMBACJEEACH<Button>("mBtn_Bg");
		EIIEINHLLJA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ChipRoot");
		CMAMELAILIK = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_SuitRoot");
		EHAMIKAPJOL = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Top");
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = OONPCFFJLGJ;
		if (LEDMAFIMOLA != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(LEDMAFIMOLA).onClick = OONPCFFJLGJ;
		}
		for (int i = 0; i < Enum.GetNames(typeof(KBIMMDNIDIF)).Length; i++)
		{
			OFJOGIOOMIN oFJOGIOOMIN = new OFJOGIOOMIN(EHAMIKAPJOL.AGKMMNILDEP());
			oFJOGIOOMIN.PKBKGFGNFBL();
			MJPGHMECBDF.EFODBKIKGHK(oFJOGIOOMIN, (KBIMMDNIDIF)i);
		}
		MJPGHMECBDF.CPJBEGADIPP();
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		EMFOPHCGEEF.LPJIKLHNGFA(HLMOECMBABF);
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected void KCDICALHIMI()
	{
		Button button = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true).GMBACJEEACH<Button>("mTopClose");
		button.onClick.RemoveAllListeners();
		MHCKECCEIAH.DCCGIKDBLPO(button).onClick = OONPCFFJLGJ;
	}

	protected override void MHEEICBDOEE()
	{
		MJPGHMECBDF.GCOIBHGFMOC();
		EMFOPHCGEEF.GCOIBHGFMOC();
		base.MHEEICBDOEE();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}
}
