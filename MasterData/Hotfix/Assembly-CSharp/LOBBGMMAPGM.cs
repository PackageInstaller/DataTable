using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOBBGMMAPGM : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public class EPDKFGGMPPJ
	{
		private GameObject HKHNLOMKDMN;

		private Image BKOIDJAIBMC;

		private Text KPPJMBJHOID;

		private GFButton GKEKOPNILKH;

		private Animator GHNMCDEKOHP;

		public HCMEGELGGDA MEPGNAHLAMK;

		public EPDKFGGMPPJ(GameObject PJIBLJBPEAO)
		{
			HKHNLOMKDMN = PJIBLJBPEAO;
			LuaBindingNew component = PJIBLJBPEAO.GetComponent<LuaBindingNew>();
			BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImg_Icon");
			KPPJMBJHOID = component.GMBACJEEACH<Text>("mText_Title");
			GKEKOPNILKH = component.GMBACJEEACH<GFButton>("mBtn_Self");
			GHNMCDEKOHP = component.GMBACJEEACH<Animator>("mAnimator_Self");
			GKEKOPNILKH.onClick.AddListener(JEMKPLEDNCO);
		}

		public void JEMKPLEDNCO()
		{
			GHFBIPNAGJM(IMBDBDFDNLH: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(101183u, MEPGNAHLAMK);
		}

		public void GHFBIPNAGJM(bool IMBDBDFDNLH)
		{
			GKEKOPNILKH.interactable = IMBDBDFDNLH;
		}

		public void Update(HCMEGELGGDA IOJPEFJHEJM)
		{
			MEPGNAHLAMK = IOJPEFJHEJM;
			string text = "";
			string text2 = "";
			FDCHPMPNOCK fDCHPMPNOCK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.FGCKOIFMBFB.HNJLGJEHPDF(IOJPEFJHEJM.GPNEDNDNELJ);
			bool hPHEEBFEICL = false;
			if (fDCHPMPNOCK != null && !MFOJJCADFLK.FNGCCMMKDEK(fDCHPMPNOCK.LBBDBMJONEK))
			{
				text = fDCHPMPNOCK.LBBDBMJONEK;
				text2 = fDCHPMPNOCK.AHCHBNNMAJD.EFBNCCHMFCE;
			}
			else if (IOJPEFJHEJM is MJDGGFCLNLM mJDGGFCLNLM)
			{
				text = mJDGGFCLNLM.LCJGEJKPIFD.NBAJHIOHHID;
				text2 = mJDGGFCLNLM.BOJNNPENBGF.HEAKDELLBPK;
				hPHEEBFEICL = mJDGGFCLNLM.LCJGEJKPIFD.OMBMBNHHFID();
			}
			else if (IOJPEFJHEJM is JLHMKBPLDGB jLHMKBPLDGB)
			{
				text = jLHMKBPLDGB.HLHFOFNDINC.NBAJHIOHHID;
				text2 = jLHMKBPLDGB.BOJNNPENBGF.HEAKDELLBPK;
			}
			if (!string.IsNullOrEmpty(text))
			{
				BKOIDJAIBMC.sprite = APCFNMEIDEM.HNDNEMKGFFC(text, hPHEEBFEICL);
				KPPJMBJHOID.text = text2;
			}
		}

		public void MHEEICBDOEE()
		{
			UnityEngine.Object.Destroy(HKHNLOMKDMN);
			HKHNLOMKDMN = null;
			MEPGNAHLAMK = null;
		}

		public void Update(uint ELODLOBGDGE)
		{
			FDCHPMPNOCK dataById = LKPKEOCIFAI.FENDFBJMMPJ.GetDataById(ELODLOBGDGE);
			string text = dataById.LBBDBMJONEK;
			string text2 = dataById.AHCHBNNMAJD.EFBNCCHMFCE;
			if (!string.IsNullOrEmpty(text))
			{
				BKOIDJAIBMC.sprite = APCFNMEIDEM.HNDNEMKGFFC(text);
				KPPJMBJHOID.text = text2;
			}
		}
	}

	public class MDHMBFJPLEJ
	{
		private GameObject HKHNLOMKDMN;

		private Image BKOIDJAIBMC;

		private Text AGJPLNGDACD;

		private Text HEKKHOILICA;

		private Image ELPMFHJEHPC;

		private UIRichText BMIICNENEBG;

		private Transform GKKJHCMHFOG;

		private HOOKCBGHHLC JNFHKNADJIA;

		private HCMEGELGGDA EALCEKIENNJ;

		public void Update(HCMEGELGGDA IOJPEFJHEJM, HOOKCBGHHLC LKALAAJENMF, int JFDBEBMJNEE, bool BBBHHFHPGEK = false, bool HPACDJGFHPC = false)
		{
			if (LKALAAJENMF == null)
			{
				return;
			}
			int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH;
			FPNPPHIPMGF(IMBDBDFDNLH: true);
			EALCEKIENNJ = IOJPEFJHEJM;
			JNFHKNADJIA = LKALAAJENMF;
			if (!BBBHHFHPGEK)
			{
				BKOIDJAIBMC.sprite = APCFNMEIDEM.FJJMIHIFIEA(LKALAAJENMF.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0)));
				AGJPLNGDACD.text = (JFDBEBMJNEE + 1).ToString();
				HEKKHOILICA.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0)));
				int num = FKMFKJHEBJL.LHLJLJLLGLG(LKALAAJENMF.BJHIGAPDGBP, IOJPEFJHEJM);
				ELPMFHJEHPC.gameObject.SetActive(num != 0);
				if (num > 0)
				{
					MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
					ELPMFHJEHPC.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN);
				}
				string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(LKALAAJENMF.BJHIGAPDGBP, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false);
				EEEDIEHKNPC eEEDIEHKNPC = new EEEDIEHKNPC(0u, null, IOJPEFJHEJM.HPMLIOLJFFH, IOJPEFJHEJM.GPNEDNDNELJ);
				eEEDIEHKNPC.HFJKIOJDCEP(LKALAAJENMF.BJHIGAPDGBP);
				BMIICNENEBG.text = EOICOPLMKAL.JGDNDCLHBNO(LKALAAJENMF.BJHIGAPDGBP, aHNGDJFGGCL, eEEDIEHKNPC);
			}
			else
			{
				string dODKGCADFJN = "Assets/_UI/UIRes/Sprites/CombatMain/Icon_CombtSkill_Speed.png";
				BKOIDJAIBMC.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
				AGJPLNGDACD.text = (JFDBEBMJNEE + 1).ToString();
				HEKKHOILICA.text = HOMJKCMHFCE.OEFJKLGKDEC(50001);
				ELPMFHJEHPC.gameObject.SetActive(value: false);
				BMIICNENEBG.text = HOMJKCMHFCE.OEFJKLGKDEC(80225);
			}
			if (GKKJHCMHFOG.gameObject.activeSelf == HPACDJGFHPC)
			{
				GKKJHCMHFOG.gameObject.SetActive(!HPACDJGFHPC);
			}
		}

		public void FPNPPHIPMGF(bool IMBDBDFDNLH)
		{
			HKHNLOMKDMN.SetActive(IMBDBDFDNLH);
		}

		public void Update(HOOKCBGHHLC LKALAAJENMF, int JFDBEBMJNEE, bool BBBHHFHPGEK = false, bool HPACDJGFHPC = false)
		{
			if (LKALAAJENMF == null)
			{
				return;
			}
			int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH;
			FPNPPHIPMGF(IMBDBDFDNLH: true);
			JNFHKNADJIA = LKALAAJENMF;
			if (!BBBHHFHPGEK)
			{
				BKOIDJAIBMC.sprite = APCFNMEIDEM.FJJMIHIFIEA(LKALAAJENMF.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0)));
				AGJPLNGDACD.text = (JFDBEBMJNEE + 1).ToString();
				HEKKHOILICA.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0)));
				int num = FKMFKJHEBJL.LHLJLJLLGLG(LKALAAJENMF.BJHIGAPDGBP);
				ELPMFHJEHPC.gameObject.SetActive(num != 0);
				if (num > 0)
				{
					MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
					ELPMFHJEHPC.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN);
				}
				string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(LKALAAJENMF.BJHIGAPDGBP, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false);
				EEEDIEHKNPC eEEDIEHKNPC = new EEEDIEHKNPC(0u, null, StageSide.Player2, 0L);
				eEEDIEHKNPC.HFJKIOJDCEP(LKALAAJENMF.BJHIGAPDGBP);
				BMIICNENEBG.text = EOICOPLMKAL.JGDNDCLHBNO(LKALAAJENMF.BJHIGAPDGBP, aHNGDJFGGCL, eEEDIEHKNPC);
			}
			else
			{
				string dODKGCADFJN = "Assets/_UI/UIRes/Sprites/CombatMain/Icon_CombtSkill_Speed.png";
				BKOIDJAIBMC.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
				AGJPLNGDACD.text = (JFDBEBMJNEE + 1).ToString();
				HEKKHOILICA.text = HOMJKCMHFCE.OEFJKLGKDEC(50001);
				ELPMFHJEHPC.gameObject.SetActive(value: false);
				BMIICNENEBG.text = HOMJKCMHFCE.OEFJKLGKDEC(80225);
			}
			if (GKKJHCMHFOG.gameObject.activeSelf == HPACDJGFHPC)
			{
				GKKJHCMHFOG.gameObject.SetActive(!HPACDJGFHPC);
			}
		}

		public void MHEEICBDOEE()
		{
			UnityEngine.Object.Destroy(HKHNLOMKDMN);
			HKHNLOMKDMN = null;
			EALCEKIENNJ = null;
			JNFHKNADJIA = null;
		}

		public MDHMBFJPLEJ(GameObject PJIBLJBPEAO)
		{
			HKHNLOMKDMN = PJIBLJBPEAO;
			LuaBindingNew component = PJIBLJBPEAO.GetComponent<LuaBindingNew>();
			BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImgIcon");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
			ELPMFHJEHPC = component.GMBACJEEACH<Image>("mImgElement");
			BMIICNENEBG = component.GMBACJEEACH<UIRichText>("mTextDetail");
			GKKJHCMHFOG = component.GMBACJEEACH<Transform>("mTransLine");
			BMIICNENEBG.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	private Button CBDHKKBKIAF;

	private Transform NLHHIIAEBDJ;

	private Text JFIDDJLMPPM;

	private Transform MKAMBCHFJNH;

	private Transform CEHEPHEKBDD;

	private ScrollListChild OCLCFNBFBIG;

	private Transform KIGOKEBLLOG;

	private ScrollListChild FCIKCHPLNGA;

	private AutoScrollFade MEJGPJBEEIC;

	private AutoScrollFade NBBHHOGJKJH;

	private Animator EOBHELMIIEL;

	private List<HCMEGELGGDA> LHOPBNPDDLF = new List<HCMEGELGGDA>(2);

	private List<HOOKCBGHHLC> FJOOBPFCDKN = new List<HOOKCBGHHLC>();

	private HCMEGELGGDA JLPAMALAMHH;

	private List<EPDKFGGMPPJ> CDIGBMFNEPF = new List<EPDKFGGMPPJ>(2);

	private List<MDHMBFJPLEJ> NKHHFLCHPCD = new List<MDHMBFJPLEJ>(2);

	private FFLOGEICGNF BBKFNEADOHE;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!(MDOEPDEILIN is object[] array))
		{
			return;
		}
		LHOPBNPDDLF.Clear();
		if (Singleton<OGNDAJIEOHA>.Instance.OAECLABODEA() != 0)
		{
			JFIDDJLMPPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80230), Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH, Singleton<OGNDAJIEOHA>.Instance.OAECLABODEA());
		}
		else
		{
			JFIDDJLMPPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80230), Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH, HOMJKCMHFCE.OEFJKLGKDEC(80060));
		}
		List<HCMEGELGGDA> list = (List<HCMEGELGGDA>)array[0];
		foreach (HCMEGELGGDA item in list)
		{
			LHOPBNPDDLF.Add(item);
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		JLPAMALAMHH = (HCMEGELGGDA)array[1];
		KENDHMDEOHB();
		foreach (EPDKFGGMPPJ item2 in CDIGBMFNEPF)
		{
			item2.GHFBIPNAGJM(item2.MEPGNAHLAMK != JLPAMALAMHH);
		}
		DOACLDNAAAH();
	}

	protected override void IAADGMJOODK()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	private void FNBKFAHNIFK(long IHCHOJFOAAJ, MMAGDKMKLKC DFOIKGJPEJL, NPONIEFCCHK ILCIOEJGPBM, uint GOJDGFHEBBB)
	{
		if (DFOIKGJPEJL == null)
		{
			return;
		}
		long num = (GOJDGFHEBBB - 1) % DFOIKGJPEJL.EINICLIIEID.Count;
		FJOOBPFCDKN.Clear();
		if (!DFOIKGJPEJL.EINICLIIEID.TryGetValue((uint)num, out var value))
		{
			return;
		}
		int num2 = 0;
		int num3 = 0;
		int jFDBEBMJNEE = 0;
		foreach (MMAGDKMKLKC.ENINPFPBIKA item in value)
		{
			num3++;
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item.PJOFGPJCPND[0]);
			if (dataById != null)
			{
				FJOOBPFCDKN.Add(dataById);
				if (item.HCPMOEEGGLN == MMAGDKMKLKC.ENINPFPBIKA.KPGOMPEMLKK.Move)
				{
					CKEBAPGLGND(num2).Update(JLPAMALAMHH, dataById, num2, BBBHHFHPGEK: true);
					jFDBEBMJNEE = num2;
					num2++;
				}
				CKEBAPGLGND(num2).Update(JLPAMALAMHH, dataById, num2, BBBHHFHPGEK: false, num3 == value.Count);
				if (!string.IsNullOrEmpty(dataById.HJANMMINPGN))
				{
					num2++;
				}
				else if (item.HCPMOEEGGLN == MMAGDKMKLKC.ENINPFPBIKA.KPGOMPEMLKK.Move && num3 == value.Count && num2 > 0)
				{
					CKEBAPGLGND(jFDBEBMJNEE).Update(JLPAMALAMHH, dataById, jFDBEBMJNEE, BBBHHFHPGEK: true, num3 == value.Count);
				}
			}
		}
		PIPPLLCHPPG(num2);
	}

	private void PIPPLLCHPPG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < NKHHFLCHPCD.Count)
		{
			for (int i = JFDBEBMJNEE; i < NKHHFLCHPCD.Count; i++)
			{
				NKHHFLCHPCD.get_Item(i).FPNPPHIPMGF(IMBDBDFDNLH: false);
			}
		}
	}

	private void GPPHFCCOBHM()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(51, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101183u, MPHMIFFENAD);
	}

	private EPDKFGGMPPJ CLKEPBNNBBK(GameObject GHKCAHCNLMK, HCMEGELGGDA MJCGECFOFLP)
	{
		EPDKFGGMPPJ ePDKFGGMPPJ = new EPDKFGGMPPJ(GHKCAHCNLMK);
		ePDKFGGMPPJ.Update(MJCGECFOFLP);
		return ePDKFGGMPPJ;
	}

	protected override void FAGHHFMMNLH()
	{
		BBKFNEADOHE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<FFLOGEICGNF>();
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		NLHHIIAEBDJ = component.GMBACJEEACH<Transform>("mTransRoot");
		JFIDDJLMPPM = component.GMBACJEEACH<Text>("mTextRound");
		MKAMBCHFJNH = component.GMBACJEEACH<Transform>("mUIContainerClose");
		CEHEPHEKBDD = component.GMBACJEEACH<Transform>("mTransRightCon");
		OCLCFNBFBIG = component.GMBACJEEACH<ScrollListChild>("mScrollListChildRightCon");
		KIGOKEBLLOG = component.GMBACJEEACH<Transform>("mTransLeft");
		FCIKCHPLNGA = component.GMBACJEEACH<ScrollListChild>("mScrollListChildLeft");
		MEJGPJBEEIC = component.GMBACJEEACH<AutoScrollFade>("mAutoScrollFadeRightCon");
		NBBHHOGJKJH = component.GMBACJEEACH<AutoScrollFade>("mAutoScrollFadeLeft");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		CBDHKKBKIAF = MHCKECCEIAH.LAHMENLJLNI(MKAMBCHFJNH);
		CBDHKKBKIAF.onClick.AddListener(GPPHFCCOBHM);
		BKLNOBHICGJ();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, CBDHKKBKIAF);
	}

	private void KENDHMDEOHB()
	{
		if (LHOPBNPDDLF != null && LHOPBNPDDLF.Count > 0)
		{
			CDIGBMFNEPF.Clear();
			GameObject gameObject = FCIKCHPLNGA.childItem.gameObject;
			for (int i = 0; i < LHOPBNPDDLF.Count; i++)
			{
				HCMEGELGGDA mJCGECFOFLP = LHOPBNPDDLF.get_Item(i);
				GameObject gHKCAHCNLMK = UnityEngine.Object.Instantiate(gameObject, KIGOKEBLLOG);
				EPDKFGGMPPJ item = CLKEPBNNBBK(gHKCAHCNLMK, mJCGECFOFLP);
				CDIGBMFNEPF.Add(item);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)(short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/] = (nint)(short)/*Error near IL_0009: Stack underflow*/;
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected override void MHEEICBDOEE()
	{
		MODICEEOPPK();
		if (LHOPBNPDDLF != null)
		{
			LHOPBNPDDLF.Clear();
			LHOPBNPDDLF = null;
		}
		JLPAMALAMHH = null;
		if (CDIGBMFNEPF != null)
		{
			foreach (EPDKFGGMPPJ item in CDIGBMFNEPF)
			{
				item.MHEEICBDOEE();
			}
			CDIGBMFNEPF.Clear();
			CDIGBMFNEPF = null;
		}
		if (NKHHFLCHPCD == null)
		{
			return;
		}
		foreach (MDHMBFJPLEJ item2 in NKHHFLCHPCD)
		{
			item2.MHEEICBDOEE();
		}
		NKHHFLCHPCD.Clear();
		NKHHFLCHPCD = null;
	}

	private MDHMBFJPLEJ CKEBAPGLGND(int JFDBEBMJNEE)
	{
		MDHMBFJPLEJ mDHMBFJPLEJ = null;
		if (NKHHFLCHPCD.Count > JFDBEBMJNEE)
		{
			mDHMBFJPLEJ = NKHHFLCHPCD.get_Item(JFDBEBMJNEE);
		}
		else
		{
			mDHMBFJPLEJ = new MDHMBFJPLEJ(UnityEngine.Object.Instantiate(OCLCFNBFBIG.childItem.gameObject, CEHEPHEKBDD));
			NKHHFLCHPCD.Add(mDHMBFJPLEJ);
		}
		return mDHMBFJPLEJ;
	}

	private void DOACLDNAAAH()
	{
		FDCHPMPNOCK fDCHPMPNOCK = BBKFNEADOHE.HNJLGJEHPDF(JLPAMALAMHH.GPNEDNDNELJ);
		BBKFNEADOHE.PPMKFMPLEDF(JLPAMALAMHH.GPNEDNDNELJ, out var POKJMPINDGN);
		if (POKJMPINDGN == null)
		{
			return;
		}
		List<NPONIEFCCHK> list = global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.BPNNBLKPKGL();
		POKJMPINDGN.LNLHPBEFKOK(list);
		if (list.Count <= 0)
		{
			global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.ReleaseGlobal(list);
			return;
		}
		NPONIEFCCHK iLCIOEJGPBM = default;
		foreach (NPONIEFCCHK item in list)
		{
			bool flag = false;
			HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
			if (hNOIJIAPLAD.GMJKMJDHHDI != null && hNOIJIAPLAD.GMJKMJDHHDI.Length > 0 && hNOIJIAPLAD.GMJKMJDHHDI[0] == 2)
			{
				flag = true;
			}
			if (flag && Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player2)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH > item.KJAMNHNJCMJ)
				{
					iLCIOEJGPBM = item;
				}
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH >= item.KJAMNHNJCMJ)
			{
				iLCIOEJGPBM = item;
			}
		}
		uint num = iLCIOEJGPBM.HDAJEMGBPII;
		MMAGDKMKLKC mMAGDKMKLKC = null;
		if (iLCIOEJGPBM.CGMJBLFMMIP == 0)
		{
			if (fDCHPMPNOCK != null)
			{
				mMAGDKMKLKC = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(fDCHPMPNOCK.CEHDLIFIBBH);
			}
		}
		else
		{
			mMAGDKMKLKC = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(iLCIOEJGPBM.CGMJBLFMMIP, ignoreEmpty: true);
		}
		if (mMAGDKMKLKC != null)
		{
			if (JLPAMALAMHH is MJDGGFCLNLM kGOAIELLKCJ)
			{
				num += Singleton<FOPICDHHOMJ>.Instance.ANHBHNFCFDG(kGOAIELLKCJ, mMAGDKMKLKC);
			}
			FNBKFAHNIFK(JLPAMALAMHH.GPNEDNDNELJ, mMAGDKMKLKC, iLCIOEJGPBM, num);
			EOBHELMIIEL.SetTrigger("Tab_FadeIn");
			global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.ReleaseGlobal(list);
		}
	}

	public LOBBGMMAPGM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	private void MPHMIFFENAD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA) || JLPAMALAMHH == hCMEGELGGDA)
		{
			return;
		}
		JLPAMALAMHH = hCMEGELGGDA;
		foreach (EPDKFGGMPPJ item in CDIGBMFNEPF)
		{
			item.GHFBIPNAGJM(item.MEPGNAHLAMK != JLPAMALAMHH);
		}
		DOACLDNAAAH();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101183u, MPHMIFFENAD);
	}
}
