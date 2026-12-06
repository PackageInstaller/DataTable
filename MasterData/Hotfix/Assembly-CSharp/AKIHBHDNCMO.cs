using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKIHBHDNCMO : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private bool PHGIIFJJFJM;

	private List<FCGBDLCMLLA> BMJDBLLOBBH = new List<FCGBDLCMLLA>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ODEIELMOHKJ;

	private Text GFDGICNIDEC;

	private RectTransform JEEEKEMGOOE;

	private RectTransform MBMCIEDOFJP;

	private RectTransform ABDALNLHEPI;

	private Text OKCOMMPMFPO;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Text GELHFCNDIFB;

	private Text EJFCPAKPBOJ;

	private CanvasRenderer KMMBHAOEPPG;

	private Text EKPJLHLODDC;

	private Image JFMLFPMPHJA;

	private Text GKPDFPNGGBO;

	private SmoothMask FDFENBKFLKN;

	private Text IMKIHMAHPHJ;

	private Text OCPFKPEGGAB;

	private RectTransform IFHHHKHJCJJ;

	private GFButton PJFAAMDLFDF;

	private Animator JIMFNPGLHAG;

	private Button EJKDLIMANHO;

	private ScrollListChild KAJIADBBMCL;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	private void JGGIOIKJCMA(GameObject PJIBLJBPEAO)
	{
		PHGIIFJJFJM = !PHGIIFJJFJM;
		PIMIFLKFIKJ();
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		foreach (FCGBDLCMLLA item in BMJDBLLOBBH)
		{
			item?.MHEEICBDOEE();
		}
		BMJDBLLOBBH.Clear();
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		PHGIIFJJFJM = false;
		IFHHHKHJCJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		FFOIIHJFIBC();
		OKCIDFPCPOB();
		PPIGEIMENNN();
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				uint num = Singleton<ELCLECKEIGP>.Instance.DEPJCCGLNBD();
				uint fCPGFIFHLFO = 0u;
				AGAHMDALJKE dataById2 = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(num);
				if (dataById2 != null)
				{
					foreach (uint item in dataById2.HGDCIDANMCL)
					{
						if (LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item).JIIPDDKNOML == 2)
						{
							fCPGFIFHLFO = item;
							break;
						}
					}
				}
				OIIOOCMHDAO.AMFGFCBLEDG(8u, FNGJOOCFPDL);
				if (LobbyHelper.PGNKHAHKBGE)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityDialog);
				}
				Singleton<FBMILMFLJFI>.Instance.ICBOHJPBEPC(num, fCPGFIFHLFO, KLDJMLMACHB.IsoPlantingFlower);
			}
		};
		EJKDLIMANHO.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(PJFAAMDLFDF).onClick = JGGIOIKJCMA;
		MHCKECCEIAH.DCCGIKDBLPO(EJKDLIMANHO).onClick = JGGIOIKJCMA;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PIMIFLKFIKJ()
	{
		EJKDLIMANHO.KJKHOEOBEPE(PHGIIFJJFJM);
		JIMFNPGLHAG.ResetTrigger("FadeIn");
		JIMFNPGLHAG.ResetTrigger("FadeOut");
		if (PHGIIFJJFJM)
		{
			foreach (FCGBDLCMLLA item in BMJDBLLOBBH)
			{
				item?.MHEEICBDOEE();
			}
			BMJDBLLOBBH.Clear();
			IFHHHKHJCJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			BJDIAEPAPMC bJDIAEPAPMC = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK;
			List<HHLEDEFBCLL> list = LKPKEOCIFAI.MMJDJILAKCO.GetList();
			for (int i = 0; i < list.Count; i++)
			{
				FCGBDLCMLLA fCGBDLCMLLA = new FCGBDLCMLLA(KAJIADBBMCL.GHHMGPGKEBD());
				BMJDBLLOBBH.Add(fCGBDLCMLLA);
				fCGBDLCMLLA.PKBKGFGNFBL(list.get_Item(i), bJDIAEPAPMC.JENMMJFKBCO);
			}
		}
		JIMFNPGLHAG.SetTrigger(PHGIIFJJFJM ? "FadeIn" : "FadeOut");
	}

	public AKIHBHDNCMO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ODEIELMOHKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartyInfo");
		GFDGICNIDEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Speed");
		JEEEKEMGOOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Des");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		OKCOMMPMFPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num0");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		GELHFCNDIFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num3");
		EJFCPAKPBOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num4");
		KMMBHAOEPPG = EBPOFLJGDIC.GMBACJEEACH<CanvasRenderer>("mCanvasRenderer_Num5");
		EKPJLHLODDC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FlowerName");
		JFMLFPMPHJA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Emoji");
		GKPDFPNGGBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num5");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Bar");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
		OCPFKPEGGAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num6");
		IFHHHKHJCJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPopupSpeed");
		PJFAAMDLFDF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Speed");
		JIMFNPGLHAG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpPopupSpeed");
		EJKDLIMANHO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ClosePopup");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
	}

	private void PPIGEIMENNN()
	{
		OAPCJLJDEDA oAPCJLJDEDA = Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF();
		MBMCIEDOFJP.EJIOKCJNFOL(oAPCJLJDEDA != OAPCJLJDEDA.None);
		ABDALNLHEPI.EJIOKCJNFOL(oAPCJLJDEDA == OAPCJLJDEDA.None);
		IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(803151);
		if (oAPCJLJDEDA == OAPCJLJDEDA.None)
		{
			return;
		}
		BJDIAEPAPMC bJDIAEPAPMC = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK;
		if (bJDIAEPAPMC == null)
		{
			return;
		}
		HKJDEHHCHOI dataById = LKPKEOCIFAI.CHGHFLBEGFC.GetDataById(bJDIAEPAPMC.KDLGOFFHGDH);
		if (dataById == null)
		{
			return;
		}
		_ = string.Empty;
		switch (oAPCJLJDEDA)
		{
		case OAPCJLJDEDA.Growing:
		case OAPCJLJDEDA.Withered:
		{
			GMABEGALFID gMABEGALFID = Singleton<ELCLECKEIGP>.Instance.CKOBNMAMLOK();
			EKPJLHLODDC.text = HOMJKCMHFCE.OEFJKLGKDEC(803149, dataById.EMEPLOFBHAB.EFBNCCHMFCE, gMABEGALFID.MOLMKCBPIAH.EFBNCCHMFCE);
			break;
		}
		case OAPCJLJDEDA.Mature:
			EKPJLHLODDC.text = HOMJKCMHFCE.OEFJKLGKDEC(803149, dataById.EMEPLOFBHAB.EFBNCCHMFCE, HOMJKCMHFCE.OEFJKLGKDEC(803150));
			break;
		case OAPCJLJDEDA.Dead:
			EKPJLHLODDC.text = HOMJKCMHFCE.OEFJKLGKDEC(803149, dataById.EMEPLOFBHAB.EFBNCCHMFCE, HOMJKCMHFCE.OEFJKLGKDEC(803142));
			break;
		}
		List<uint> list = new List<uint>();
		foreach (GMABEGALFID item in LKPKEOCIFAI.CJIHFKBNOPN.GetList())
		{
			list.Add(item.LPPGMCFOACF[1]);
		}
		OKCOMMPMFPO.text = "0";
		PGNJGOFEKHH.text = list.get_Item(0).ToString();
		CACFOENHGOB.text = list.get_Item(1).ToString();
		GELHFCNDIFB.text = list.get_Item(2).ToString();
		EJFCPAKPBOJ.text = list.get_Item(3).ToString();
		GKPDFPNGGBO.text = list.get_Item(4).ToString();
		OCPFKPEGGAB.text = list.get_Item(5).ToString();
		float num = 0.039f;
		float num2 = 0.036f;
		if (bJDIAEPAPMC.LDGIGHCJCIM >= LKPKEOCIFAI.AJNEACNDGFF.HOMMKGDJJHJ)
		{
			FDFENBKFLKN.FillAmount = 1f;
		}
		else
		{
			FDFENBKFLKN.FillAmount = 0.039f + (float)bJDIAEPAPMC.LDGIGHCJCIM / (float)LKPKEOCIFAI.AJNEACNDGFF.HOMMKGDJJHJ * (1f - num - num2);
		}
		switch (oAPCJLJDEDA)
		{
		case OAPCJLJDEDA.Growing:
		case OAPCJLJDEDA.Withered:
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(803152);
			string text = string.Empty;
			foreach (HHLEDEFBCLL item2 in LKPKEOCIFAI.MMJDJILAKCO.GetList())
			{
				if (item2.JIFBANCPDBM.Contains(bJDIAEPAPMC.JENMMJFKBCO))
				{
					text = HOMJKCMHFCE.OEFJKLGKDEC((int)item2.CIFMIIHBPHG);
				}
				if (bJDIAEPAPMC.JENMMJFKBCO != 0)
				{
					text = string.Format(text, bJDIAEPAPMC.JENMMJFKBCO);
				}
			}
			GFDGICNIDEC.text = string.Format(format, bJDIAEPAPMC.LDGIGHCJCIM, text);
			break;
		}
		case OAPCJLJDEDA.Mature:
			GFDGICNIDEC.text = HOMJKCMHFCE.OEFJKLGKDEC(803153, bJDIAEPAPMC.LDGIGHCJCIM);
			break;
		case OAPCJLJDEDA.Dead:
			GFDGICNIDEC.text = HOMJKCMHFCE.OEFJKLGKDEC(803157);
			break;
		}
		JFMLFPMPHJA.sprite = BNBIEELLEML.LDKCPAPPAEM(bJDIAEPAPMC.JENMMJFKBCO);
	}

	public void MHEEICBDOEE()
	{
	}

	private void OKCIDFPCPOB()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(array[i]);
				mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ);
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
		}
	}

	[CompilerGenerated]
	private void PEHPPDIJBPE(GameObject BPHHALPPCME)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		uint num = Singleton<ELCLECKEIGP>.Instance.DEPJCCGLNBD();
		uint fCPGFIFHLFO = 0u;
		AGAHMDALJKE dataById = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(num);
		if (dataById != null)
		{
			foreach (uint item in dataById.HGDCIDANMCL)
			{
				if (LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item).JIIPDDKNOML == 2)
				{
					fCPGFIFHLFO = item;
					break;
				}
			}
		}
		OIIOOCMHDAO.AMFGFCBLEDG(8u, FNGJOOCFPDL);
		if (LobbyHelper.PGNKHAHKBGE)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityDialog);
		}
		Singleton<FBMILMFLJFI>.Instance.ICBOHJPBEPC(num, fCPGFIFHLFO, KLDJMLMACHB.IsoPlantingFlower);
	}
}
