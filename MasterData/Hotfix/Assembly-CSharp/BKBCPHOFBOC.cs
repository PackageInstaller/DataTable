using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BKBCPHOFBOC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class HDJAONAMJGJ : FCIOAMHJMGM
	{
		private class GOMCGEJEEBP : global::IEHFMHJIOKH<BAKDEEOMEOF>
		{
			private Text DCLHIBHKHKB;

			private Text BALPIFAECBK;

			private GFButton BGDIFAOPHGI;

			private Image CKGMOEGALKN;

			private RectTransform MHJBILDBJLP;

			private Text IDELPIJMEEI;

			public override void OOBMAFNFHCM()
			{
				if (JPCDKDEOKMG != null)
				{
					DCLHIBHKHKB.text = JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
					BALPIFAECBK.text = JPCDKDEOKMG.CKDEHPPKOEB.EFBNCCHMFCE;
					CKGMOEGALKN.sprite = APCFNMEIDEM.LGJEJJEGPKH(JPCDKDEOKMG.HJANMMINPGN);
				}
			}

			public GOMCGEJEEBP(RectTransform IIHMKDNGOAA)
				: base(IIHMKDNGOAA)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
				BALPIFAECBK = componentInChildren.GMBACJEEACH<Text>("mText_Des");
				CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
				BGDIFAOPHGI = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Jump");
				MHCKECCEIAH.DCCGIKDBLPO(BGDIFAOPHGI).onClick = MNOHMIDNMOJ;
			}

			private void MNOHMIDNMOJ(GameObject PJIBLJBPEAO)
			{
				BJGFBMAOEJM.HIHJLMOGMIK lCHDHKPOFMB = new BJGFBMAOEJM.HIHJLMOGMIK(JPCDKDEOKMG.BJHIGAPDGBP);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueArchivesInfoDialog, lCHDHKPOFMB);
			}

			protected override void IBFLLHDMMKE()
			{
				MHCKECCEIAH.DCCGIKDBLPO(BGDIFAOPHGI).onClick = null;
				base.IBFLLHDMMKE();
			}
		}

		private ScrollListChild FAALMOIFKAC;

		private SuperGridScrollerController CMKMNMPAKDE;

		private List<BAKDEEOMEOF> JAMONBHCMLP = new List<BAKDEEOMEOF>();

		protected override UniTask ABFGFMNBKDO()
		{
			JAMONBHCMLP.Clear();
			foreach (BAKDEEOMEOF item in PBHNNFLPLEH.GMBACJEEACH().DBFHGBHNGME())
			{
				LNKFEICAGBN dataById = LKPKEOCIFAI.OKNGNKDDJCM.GetDataById(item.IHCHOJFOAAJ);
				if (dataById != null && dataById.BJHIGAPDGBP != null)
				{
					JAMONBHCMLP.Add(item);
				}
			}
			CMKMNMPAKDE.FHFAPLPACHG(JAMONBHCMLP.Count);
			return base.ABFGFMNBKDO();
		}

		public HDJAONAMJGJ(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
			CMKMNMPAKDE = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
			CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
			CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		}

		public override void OOBMAFNFHCM()
		{
			CMKMNMPAKDE.OOBMAFNFHCM();
			base.OOBMAFNFHCM();
		}

		private void FNDPOPNPFMI(LoopGridViewItem HPPBJHDCLJE)
		{
			HPPBJHDCLJE.DMLAAAJAFLL = new GOMCGEJEEBP(HPPBJHDCLJE.HEBBAPGFALO);
		}

		private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
		{
			if (HPPBJHDCLJE.DMLAAAJAFLL is GOMCGEJEEBP gOMCGEJEEBP && JFDBEBMJNEE < JAMONBHCMLP.Count)
			{
				BAKDEEOMEOF dMLAAAJAFLL = JAMONBHCMLP.get_Item(JFDBEBMJNEE);
				gOMCGEJEEBP.PKBKGFGNFBL(dMLAAAJAFLL);
				gOMCGEJEEBP.OOBMAFNFHCM();
			}
		}

		public override void GCOIBHGFMOC()
		{
			CMKMNMPAKDE.FNDPOPNPFMI = null;
			CMKMNMPAKDE.PLPAJEHLGFB = null;
			JAMONBHCMLP.Clear();
			base.GCOIBHGFMOC();
		}
	}

	private class PEGAHCANIGE : FKIKCJGMGMC
	{
		private class PFHCOAHACLF : NMLFELCLBME
		{
			private Image CKGMOEGALKN;

			private RectTransform HDNOCBKKKCH;

			private RectTransform MKLLFHOCHEB;

			[CompilerGenerated]
			private BAKDEEOMEOF IGFACIHNPMN__BackingField;

			public BAKDEEOMEOF MDOEPDEILIN
			{
				[CompilerGenerated]
				get
				{
					return IGFACIHNPMN__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					IGFACIHNPMN__BackingField = value;
				}
			}

			public override void OOBMAFNFHCM()
			{
				bool jMIBAFKJDJF = ((JGHOMMNALCB == 0) ? PBHNNFLPLEH.GMBACJEEACH().IOPKGCEPNOI() : PBHNNFLPLEH.GMBACJEEACH().OLNMIKMPFPA(MDOEPDEILIN.BJHIGAPDGBP));
				HDNOCBKKKCH.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
			}

			public PFHCOAHACLF(RectTransform IIHMKDNGOAA)
				: base(IIHMKDNGOAA)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
				CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
				MKLLFHOCHEB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Line");
			}

			public void PKBKGFGNFBL(BAKDEEOMEOF DMLAAAJAFLL)
			{
				MDOEPDEILIN = DMLAAAJAFLL;
				CKGMOEGALKN.sprite = APCFNMEIDEM.LGJEJJEGPKH(MDOEPDEILIN.DBCFOPGIJNN);
			}

			public void FIELCDGHMGD()
			{
				CKGMOEGALKN.sprite = APCFNMEIDEM.LGJEJJEGPKH("Icon_RogueStore_Type0");
				MKLLFHOCHEB.gameObject.SetActive(value: false);
			}
		}

		private class HGACEAHNLAL : FCIOAMHJMGM
		{
			private class OIPPHJADLDG : global::IEHFMHJIOKH<BJCCDKFBOBG>
			{
				private GFButton LGIJLGKEHGO;

				private Image CKGMOEGALKN;

				private Image GIIMGEDNKEP;

				private Animator EOBHELMIIEL;

				private RectTransform NDKDJMEBOGA;

				private RectTransform DLKGNKNFGEA;

				private Action<int> IFIJOEHOPPL;

				private bool IDJJIEEHNJA;

				private bool ODONCIPLDJA;

				[CompilerGenerated]
				private int KIDODLABFEO__BackingField;

				private string NKNEFHJFHCB = "Img_RogueStore_Qulity{0}_S";

				public int JGHOMMNALCB
				{
					[CompilerGenerated]
					get
					{
						return KIDODLABFEO__BackingField;
					}
					[CompilerGenerated]
					set
					{
						KIDODLABFEO__BackingField = value;
					}
				}

				public void PFCMEJCNCJO(int JFDBEBMJNEE)
				{
					JGHOMMNALCB = JFDBEBMJNEE;
				}

				private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
				{
					if (ODONCIPLDJA)
					{
						ODONCIPLDJA = false;
						NDKDJMEBOGA.gameObject.KLCJCELOAKB(ODONCIPLDJA);
						PBHNNFLPLEH.GMBACJEEACH().ENJFKHFHEBD(JPCDKDEOKMG.IHCHOJFOAAJ);
					}
					IFIJOEHOPPL?.Invoke(JGHOMMNALCB);
				}

				public void NKKEJDKGIKJ(bool GFDABLKFBKG)
				{
					if (IDJJIEEHNJA != GFDABLKFBKG)
					{
						IDJJIEEHNJA = GFDABLKFBKG;
						EOBHELMIIEL.SetBool("FadeIn", GFDABLKFBKG);
						LGIJLGKEHGO.interactable = !GFDABLKFBKG;
					}
				}

				public OIPPHJADLDG(RectTransform IIHMKDNGOAA)
					: base(IIHMKDNGOAA)
				{
					LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
					LGIJLGKEHGO = componentInChildren.GMBACJEEACH<GFButton>("mBtn");
					EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
					CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
					GIIMGEDNKEP = componentInChildren.GMBACJEEACH<Image>("mImg_Quality");
					NDKDJMEBOGA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_New");
					DLKGNKNFGEA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Lock");
					MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = PHKMMPGAKNC;
				}

				public override void OOBMAFNFHCM()
				{
					BJCCDKFBOBG jPCDKDEOKMG = JPCDKDEOKMG;
					if (jPCDKDEOKMG != null)
					{
						DLKGNKNFGEA.gameObject.KLCJCELOAKB(!PBHNNFLPLEH.GMBACJEEACH().PCMHNFOCFKP(jPCDKDEOKMG.IHCHOJFOAAJ));
						CKGMOEGALKN.sprite = APCFNMEIDEM.NKNPPPJIJLH(jPCDKDEOKMG.CICBJAGANKJ);
						GIIMGEDNKEP.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(string.Format(NKNEFHJFHCB, 5 - jPCDKDEOKMG.LLHOLOLDGHL)));
						ODONCIPLDJA = PBHNNFLPLEH.GMBACJEEACH().FJFFODBFJEG(jPCDKDEOKMG.IHCHOJFOAAJ);
						if (ODONCIPLDJA && JGHOMMNALCB == 0)
						{
							ODONCIPLDJA = false;
							PBHNNFLPLEH.GMBACJEEACH().ENJFKHFHEBD(JPCDKDEOKMG.IHCHOJFOAAJ);
						}
						NDKDJMEBOGA.gameObject.KLCJCELOAKB(ODONCIPLDJA);
					}
				}

				public void KFEHMMKEJLO(Action<int> JJKNCOLEFOO)
				{
					IFIJOEHOPPL = JJKNCOLEFOO;
				}
			}

			private ScrollListChild FAALMOIFKAC;

			private ScrollListChild EIOLKJPFNDD;

			private SuperGridScrollerController CMKMNMPAKDE;

			private Action<uint> DALNIJFAHFB;

			private List<BJCCDKFBOBG> GDGBEOGFHIG = new List<BJCCDKFBOBG>();

			private uint KDOJMDIBIHE;

			private int NKNKCKNBOAA;

			private ComScreenItemV2RogueChip JKIOEAEGBAP;

			public HGACEAHNLAL(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
				: base(IIHMKDNGOAA, NMMILDIJDLE)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
				EIOLKJPFNDD = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
				CMKMNMPAKDE = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
				CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
				CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
				GDGBEOGFHIG.CANAJMOAMLK(PBHNNFLPLEH.GMBACJEEACH().CIFGGMOGAIF());
				JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.GDPDNOJEPKE(EIOLKJPFNDD.gameObject, GDGBEOGFHIG, AKFNGFHCDMK);
				JKIOEAEGBAP.JGOOHIABBHB(1);
			}

			private void FNDPOPNPFMI(LoopGridViewItem HPPBJHDCLJE)
			{
				OIPPHJADLDG oIPPHJADLDG = new OIPPHJADLDG(HPPBJHDCLJE.HEBBAPGFALO);
				oIPPHJADLDG.KFEHMMKEJLO(LFPKAMKDNLC);
				HPPBJHDCLJE.DMLAAAJAFLL = oIPPHJADLDG;
			}

			private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
			{
				if (HPPBJHDCLJE.DMLAAAJAFLL is OIPPHJADLDG oIPPHJADLDG)
				{
					BJCCDKFBOBG bJCCDKFBOBG = GDGBEOGFHIG.PIDHLKAKPIE(JFDBEBMJNEE);
					if (bJCCDKFBOBG != null)
					{
						oIPPHJADLDG.PKBKGFGNFBL(bJCCDKFBOBG);
						oIPPHJADLDG.PFCMEJCNCJO(JFDBEBMJNEE);
						oIPPHJADLDG.NKKEJDKGIKJ(JFDBEBMJNEE == NKNKCKNBOAA);
						oIPPHJADLDG.OOBMAFNFHCM();
					}
				}
			}

			public void PKBKGFGNFBL(uint MIDHPOMKBOM)
			{
				KDOJMDIBIHE = MIDHPOMKBOM;
				JKIOEAEGBAP.ELJBEGGFCNM(PBHNNFLPLEH.GMBACJEEACH().CNDMHHDKBFG(KDOJMDIBIHE));
				JKIOEAEGBAP.HJGEEPHJFBJ();
				AKFNGFHCDMK();
			}

			public override void GCOIBHGFMOC()
			{
				CMKMNMPAKDE.FNDPOPNPFMI = null;
				CMKMNMPAKDE.PLPAJEHLGFB = null;
				if (JKIOEAEGBAP != null)
				{
					JKIOEAEGBAP.MHEEICBDOEE();
				}
				JKIOEAEGBAP = null;
				base.GCOIBHGFMOC();
			}

			private void LFPKAMKDNLC(int JFDBEBMJNEE)
			{
				int nKNKCKNBOAA = NKNKCKNBOAA;
				NKNKCKNBOAA = JFDBEBMJNEE;
				CMKMNMPAKDE.OOBMAFNFHCM(nKNKCKNBOAA);
				CMKMNMPAKDE.OOBMAFNFHCM(NKNKCKNBOAA);
				BJCCDKFBOBG bJCCDKFBOBG = GDGBEOGFHIG.PIDHLKAKPIE(JFDBEBMJNEE);
				DALNIJFAHFB?.Invoke(bJCCDKFBOBG?.IHCHOJFOAAJ ?? 0);
			}

			protected override UniTask ABFGFMNBKDO()
			{
				AKFNGFHCDMK();
				return base.ABFGFMNBKDO();
			}

			public override void OOBMAFNFHCM()
			{
				CMKMNMPAKDE.OOBMAFNFHCM();
			}

			public void KFEHMMKEJLO(Action<uint> JJKNCOLEFOO)
			{
				DALNIJFAHFB = JJKNCOLEFOO;
			}

			private void AKFNGFHCDMK()
			{
				GDGBEOGFHIG.Clear();
				if (JKIOEAEGBAP.FNOOFEDENDP() is List<BJCCDKFBOBG> collection)
				{
					GDGBEOGFHIG.AddRange(collection);
				}
				CMKMNMPAKDE.FHFAPLPACHG(GDGBEOGFHIG.Count);
				CMKMNMPAKDE.FFBODONHIOJ();
				if (GDGBEOGFHIG.Count > 0)
				{
					LFPKAMKDNLC(0);
				}
				else
				{
					DALNIJFAHFB?.Invoke(0u);
				}
			}
		}

		private Text MDPHBEDHNFI;

		private Text DCLHIBHKHKB;

		private Text DFOLEKILEPC;

		private Text MGLFKEDAMFA;

		private RectTransform KPONALPDKBB;

		private Image BFKPOBBLOMC;

		private Text KGMMMCNIDNE;

		private RectTransform BPECAGIDHFI;

		private Image IIPCGNNALFM;

		private Text CDPGIPFGCHG;

		private Button NLHEFBAELJH;

		private Button MKFMPMFFOLA;

		private Button HKOJPDINBFE;

		private ScrollListChild HELHNKHPJAG;

		private RectTransform AKPJHPJKEDI;

		private ScrollListChild EMDFAECEFCL;

		private RectTransform FNOGFBHAIHP;

		private RectTransform HNFMHBBIDAK;

		private Image ABJBPKEAFPK;

		private RectTransform FPGDFEOJKMG;

		private RectTransform ALDMINJHDNO;

		private RectTransform PCFHFDOOHBM;

		private RectTransform KHHICBDFKJD;

		private RectTransform OPLCGJHKKOF;

		private string LKNJGIPHFKL(uint MIDHPOMKBOM)
		{
			BAKDEEOMEOF dataById = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(MIDHPOMKBOM);
			if (dataById == null)
			{
				return string.Empty;
			}
			return dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}

		public override void OOBMAFNFHCM()
		{
			MJPGHMECBDF.OOBMAFNFHCM();
		}

		protected override FCIOAMHJMGM FDGAJNOBIGP(int JFDBEBMJNEE)
		{
			if (EMFOPHCGEEF.MBIMCDNKBDI == null)
			{
				HGACEAHNLAL hGACEAHNLAL = new HGACEAHNLAL(AKPJHPJKEDI);
				hGACEAHNLAL.KFEHMMKEJLO(LFPKAMKDNLC);
				hGACEAHNLAL.PKBKGFGNFBL(0u);
				return hGACEAHNLAL;
			}
			return EMFOPHCGEEF.MBIMCDNKBDI;
		}

		private void LFPKAMKDNLC(uint IMLAGEILNJN)
		{
			MJPGHMECBDF.OOBMAFNFHCM();
			CIKOMNEDFOD.OOBMAFNFHCM();
			if (IMLAGEILNJN == 0)
			{
				ALDMINJHDNO.KJKHOEOBEPE(JLDANEKNAAH: false);
				PCFHFDOOHBM.KJKHOEOBEPE(JLDANEKNAAH: false);
				KHHICBDFKJD.KJKHOEOBEPE(JLDANEKNAAH: true);
				OPLCGJHKKOF.KJKHOEOBEPE(JLDANEKNAAH: true);
				ABJBPKEAFPK.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			ABJBPKEAFPK.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALDMINJHDNO.KJKHOEOBEPE(JLDANEKNAAH: true);
			PCFHFDOOHBM.KJKHOEOBEPE(JLDANEKNAAH: true);
			KHHICBDFKJD.KJKHOEOBEPE(JLDANEKNAAH: false);
			OPLCGJHKKOF.KJKHOEOBEPE(JLDANEKNAAH: false);
			FPGDFEOJKMG.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(IMLAGEILNJN);
			if (dataById != null)
			{
				DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				DCLHIBHKHKB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.LLHOLOLDGHL);
				BAKDEEOMEOF dataById2 = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(dataById.NLCEOGLCJCH);
				if (dataById2 != null)
				{
					KGMMMCNIDNE.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
					BFKPOBBLOMC.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById2.DBCFOPGIJNN);
				}
				PJAOPECDDME dataById3 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById.LCHEENAAGGA);
				if (dataById3 != null)
				{
					CDPGIPFGCHG.text = dataById3.HFPBKKEMBMI.EFBNCCHMFCE;
					IIPCGNNALFM.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById3.HJANMMINPGN);
				}
				DFOLEKILEPC.text = dataById.HPIFBBHAPHL.EFBNCCHMFCE;
				MGLFKEDAMFA.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
				ABJBPKEAFPK.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.CICBJAGANKJ);
				bool flag = PBHNNFLPLEH.GMBACJEEACH().PCMHNFOCFKP(dataById.IHCHOJFOAAJ);
				ABJBPKEAFPK.color = (flag ? Color.white : Color.gray);
			}
		}

		protected override UniTask ABFGFMNBKDO()
		{
			MJPGHMECBDF.MLOGMAKDOEA(0);
			return base.ABFGFMNBKDO();
		}

		private string NHGHGALAJKO()
		{
			return (MJPGHMECBDF.HNFHNEMOLBF as PFHCOAHACLF)?.MDOEPDEILIN?.LOFOELMBDBM.EFBNCCHMFCE ?? HOMJKCMHFCE.OEFJKLGKDEC(381063);
		}

		protected override void ENIFNICPOIM(int NLAPLMOGJLC, int MBJFDNPFFDM)
		{
			MDPHBEDHNFI.text = NHGHGALAJKO();
			uint mIDHPOMKBOM = MJPGHMECBDF.CLFKLDPMKCE<PFHCOAHACLF>(MBJFDNPFFDM).MDOEPDEILIN?.BJHIGAPDGBP ?? 0;
			if (EMFOPHCGEEF.MBIMCDNKBDI is HGACEAHNLAL hGACEAHNLAL)
			{
				hGACEAHNLAL.PKBKGFGNFBL(mIDHPOMKBOM);
			}
			base.ENIFNICPOIM(NLAPLMOGJLC, MBJFDNPFFDM);
			if (MBJFDNPFFDM > 0)
			{
				PBHNNFLPLEH.GMBACJEEACH().IDLHEIBIFDF(mIDHPOMKBOM);
				MJPGHMECBDF.OOBMAFNFHCM();
			}
		}

		public PEGAHCANIGE(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			MGLFKEDAMFA = componentInChildren.GMBACJEEACH<Text>("mText_SkillDes");
			DFOLEKILEPC = componentInChildren.GMBACJEEACH<Text>("mText_ChipDes");
			KPONALPDKBB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Type1");
			BFKPOBBLOMC = componentInChildren.GMBACJEEACH<Image>("mImg_Type1");
			KGMMMCNIDNE = componentInChildren.GMBACJEEACH<Text>("mText_Type1");
			BPECAGIDHFI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Type2");
			IIPCGNNALFM = componentInChildren.GMBACJEEACH<Image>("mImg_Type2");
			CDPGIPFGCHG = componentInChildren.GMBACJEEACH<Text>("mText_Type2");
			HELHNKHPJAG = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList");
			AKPJHPJKEDI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpItemScreenRoot");
			ABJBPKEAFPK = componentInChildren.GMBACJEEACH<Image>("mImage_RightIcon");
			FPGDFEOJKMG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ChipInfo");
			ALDMINJHDNO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ChipTitle");
			PCFHFDOOHBM = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ChipText");
			KHHICBDFKJD = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_LeftEmpty");
			OPLCGJHKKOF = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RightEmpty");
			PFHCOAHACLF pFHCOAHACLF = new PFHCOAHACLF(HELHNKHPJAG.AGKMMNILDEP());
			pFHCOAHACLF.OOBMAFNFHCM();
			pFHCOAHACLF.FIELCDGHMGD();
			MJPGHMECBDF.EFODBKIKGHK(pFHCOAHACLF);
			foreach (BAKDEEOMEOF item in PBHNNFLPLEH.GMBACJEEACH().DBFHGBHNGME())
			{
				PFHCOAHACLF pFHCOAHACLF2 = new PFHCOAHACLF(HELHNKHPJAG.AGKMMNILDEP());
				pFHCOAHACLF2.PKBKGFGNFBL(item);
				pFHCOAHACLF2.OOBMAFNFHCM();
				MJPGHMECBDF.EFODBKIKGHK(pFHCOAHACLF2);
			}
		}
	}

	public sealed class LCOCEHEJAMD
	{
		[CompilerGenerated]
		private bool EKDIHNJLAGA__BackingField;

		public uint NEHAAJCANMG => PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE;

		public bool IPFMNDDLPLF
		{
			[CompilerGenerated]
			get
			{
				return EKDIHNJLAGA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EKDIHNJLAGA__BackingField = value;
			}
		}

		public LCOCEHEJAMD(bool LBFCBPMIJCH = true)
		{
			IPFMNDDLPLF = LBFCBPMIJCH;
		}
	}

	private class BKGOBGIAEPG : NMLFELCLBME
	{
		private Text DCLHIBHKHKB;

		private RectTransform HDNOCBKKKCH;

		public BKGOBGIAEPG(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		}

		public override void OOBMAFNFHCM()
		{
			PBFLDLDGNBJ cOKPPDJGIEL = (PBFLDLDGNBJ)JGHOMMNALCB;
			bool jMIBAFKJDJF = PBHNNFLPLEH.GMBACJEEACH().KECHLGNDKDB(cOKPPDJGIEL);
			HDNOCBKKKCH.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
		}

		public override void PFCMEJCNCJO(int JFDBEBMJNEE)
		{
			base.PFCMEJCNCJO(JFDBEBMJNEE);
			switch ((PBFLDLDGNBJ)JGHOMMNALCB)
			{
			case PBFLDLDGNBJ.ChipItem:
			{
				string text2 = HOMJKCMHFCE.OEFJKLGKDEC(381060);
				DCLHIBHKHKB.text = text2;
				break;
			}
			case PBFLDLDGNBJ.BuildSkill:
			{
				string text = HOMJKCMHFCE.OEFJKLGKDEC(381061);
				DCLHIBHKHKB.text = text;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild JMLCGOMPPPE;

	private RectTransform FNOGFBHAIHP;

	private RectTransform HNFMHBBIDAK;

	private LCOCEHEJAMD ADDKIFNONCJ;

	private readonly BNECDMNDHBF MJPGHMECBDF = new BNECDMNDHBF();

	private readonly KJPNJHFFAFB HDPBEEACCOB = new KJPNJHFFAFB();

	protected override void MHEEICBDOEE()
	{
		MJPGHMECBDF.GCOIBHGFMOC();
		base.MHEEICBDOEE();
	}

	protected override void FAGHHFMMNLH()
	{
		ADDKIFNONCJ = (LCOCEHEJAMD)MMCIMBBDCPD.CEGOMBCLFEM;
		MKFMPMFFOLA.gameObject.KLCJCELOAKB(ADDKIFNONCJ.IPFMNDDLPLF);
		base.FAGHHFMMNLH();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	protected override void CGECMKLPJAO()
	{
		MJPGHMECBDF.OOBMAFNFHCM();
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

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnHome");
		JMLCGOMPPPE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList_1");
		FNOGFBHAIHP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ChipItem");
		HNFMHBBIDAK = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ChipBuild");
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = AEEILKBIADE;
		HDPBEEACCOB.LPJIKLHNGFA(FDGAJNOBIGP);
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		OEJHMDJKJDP();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
		MJPGHMECBDF.MLOGMAKDOEA(0);
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void OEJHMDJKJDP()
	{
		int length = Enum.GetValues(typeof(PBFLDLDGNBJ)).Length;
		for (int i = 0; i < length; i++)
		{
			BKGOBGIAEPG pKLEOMAJGNO = new BKGOBGIAEPG(JMLCGOMPPPE.AGKMMNILDEP());
			MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO);
		}
	}

	public BKBCPHOFBOC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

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

	private void BMFCNNGCNIO(int JLILOHMHILB, int MAAAEGGLGON)
	{
		HDPBEEACCOB.CNDBBOIPNFJ(JLILOHMHILB, MAAAEGGLGON);
	}

	private FCIOAMHJMGM FDGAJNOBIGP(int JFDBEBMJNEE)
	{
		return ((PBFLDLDGNBJ)JFDBEBMJNEE) switch
		{
			PBFLDLDGNBJ.ChipItem => (FCIOAMHJMGM)new PEGAHCANIGE(FNOGFBHAIHP, this), 
			PBFLDLDGNBJ.BuildSkill => new HDJAONAMJGJ(HNFMHBBIDAK), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
