using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKJHPECHKGE
{
	private class AAKGBFPACOF
	{
		public DOJMNCEFIOO BMCAEFMBOKO;

		public int IMBDBDFDNLH;

		public AAKGBFPACOF()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IONCBGHACCM;

	private Text IBMCDPLCBCK;

	private Text OLPDEDJAEGN;

	private Image EGHJDKKPFKN;

	private Image GEKBKEPGGNE;

	private Image GGPKEKDNCAC;

	private Text PMMCAJKFADB;

	private Image ICONEDLJMMO;

	private ScrollListChild ANCPOHBFBDM;

	private RectTransform LMBODMOCEDC;

	private RectTransform JACCJIALJHO;

	private Text IKGNLPPEGIH;

	private UIRichText OEFMBOLMBJE;

	private Text AOPPDCMFEND;

	private Text LDIPINHFHJD;

	private Text LDGNEFCFDJA;

	private Text LHMJLIPKBEO;

	private RectTransform JINKPLLAPPI;

	private Text HMMMFNNICAM;

	private Image MCMNHPFGOGE;

	private RectTransform EJHMHMBCEAO;

	private RectTransform HAJMMCNIHAI;

	private RectTransform MGHLGKOKJHM;

	private RectTransform JOEFHKAMNBN;

	private Button GJAGFNEDGNK;

	private UIGray AHEPOBCLFOB;

	private Image MJKBJGEFNAM;

	private uint JMPOEJPNKDI;

	private CCLIEPEBJPB FCEOCBGDFOB;

	private CCLIEPEBJPB DOLMKMCNCNH;

	private Color KCJLABDOOFG = new Color(0f, 0f, 0f, 1f);

	private Action<CCLIEPEBJPB> LGOAPCPGEON;

	private KOOODOBOGBA.OFPKOLFGBEM DDEBMOENKHH;

	private static readonly int ELIOHCMPBOF = Animator.StringToHash("Activated");

	private void AIANDPKOEDJ()
	{
		JOEFHKAMNBN.KJKHOEOBEPE(JLDANEKNAAH: true);
		JINKPLLAPPI.KJKHOEOBEPE(JLDANEKNAAH: true);
		GJAGFNEDGNK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void EBEKANKLNIF()
	{
		HOOKCBGHHLC hOOKCBGHHLC = FCEOCBGDFOB.AMOOGBFOCCJ;
		if (hOOKCBGHHLC != null)
		{
			AOPPDCMFEND.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE + KOMCKEPGAAF.MJIJPLDACEL(hOOKCBGHHLC.CBLHHMLLKCE);
			string text = FCEOCBGDFOB.AGIJELEGHFM(hOOKCBGHHLC.IHCHOJFOAAJ);
			LDIPINHFHJD.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, DDEBMOENKHH);
			LDIPINHFHJD.text = text;
		}
		LHMJLIPKBEO.text = FCEOCBGDFOB.JKBFIAPPDKF.CBKAMNBKFLA.EFBNCCHMFCE;
	}

	private void JCOGEKICAIO()
	{
		bool flag = FCEOCBGDFOB.NOLGKKHIFOJ.OCGNCPMIPCM != 0 && FCEOCBGDFOB.FFHKAFDGNAD != null;
		JACCJIALJHO.KJKHOEOBEPE(flag);
		AHEPOBCLFOB.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (flag)
		{
			bool flag2 = FCEOCBGDFOB.MAGOEIHHBBM(JMPOEJPNKDI);
			MGHLGKOKJHM.KJKHOEOBEPE(!flag2);
			HAJMMCNIHAI.KJKHOEOBEPE(flag2);
			AHEPOBCLFOB.GetComponent<Animator>()?.SetBool(ELIOHCMPBOF, flag2);
			GEKBKEPGGNE.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", FCEOCBGDFOB.FFHKAFDGNAD.EIKDDGKKAMG);
			IKGNLPPEGIH.text = FCEOCBGDFOB.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE;
			GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(FCEOCBGDFOB.NOLGKKHIFOJ.OCGNCPMIPCM);
			OEFMBOLMBJE.text = FCEOCBGDFOB.AGIJELEGHFM(dataById.IHCHOJFOAAJ);
			OEFMBOLMBJE.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, DDEBMOENKHH);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IONCBGHACCM = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponName");
		IBMCDPLCBCK = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponType");
		OLPDEDJAEGN = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_BulletType");
		EGHJDKKPFKN = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_Rank");
		GEKBKEPGGNE = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_ImprintIcon");
		GGPKEKDNCAC = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_WeaponIcon");
		MJKBJGEFNAM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Break");
		PMMCAJKFADB = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponLevel");
		ICONEDLJMMO = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_WeaponBreakNum");
		ANCPOHBFBDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("Trans_WeaponAttribute");
		LMBODMOCEDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_WeaponSpecial");
		JACCJIALJHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_ImprintInfo");
		IKGNLPPEGIH = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_ImprintGunName");
		OEFMBOLMBJE = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("Text_ImprintGunDes");
		AOPPDCMFEND = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponSkillNameAndLevel");
		LDIPINHFHJD = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponSkillDes");
		LDGNEFCFDJA = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponSpecialDes");
		LHMJLIPKBEO = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponInfoDes");
		JINKPLLAPPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_GunEquiped");
		HMMMFNNICAM = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_GunEquiped");
		MCMNHPFGOGE = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_GunEquiped");
		EJHMHMBCEAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_WeaponPartActive");
		HAJMMCNIHAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_ImprintActive");
		MGHLGKOKJHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_ImprintDisActive");
		JOEFHKAMNBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_GunEquiping");
		GJAGFNEDGNK = EBPOFLJGDIC.GMBACJEEACH<Button>("Btn_Replace");
		AHEPOBCLFOB = EBPOFLJGDIC.GMBACJEEACH<UIGray>("UIGray_ImprintIcon");
	}

	public GKJHPECHKGE(Transform IIHMKDNGOAA, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DDEBMOENKHH = EPCAPMFKLCA;
		GJAGFNEDGNK.ABKMCKCGHPF(LFKGJCDLCJH);
	}

	private void EBCLGPIMHBE()
	{
		List<HOOKCBGHHLC> list = FCEOCBGDFOB.CEPNDKMJNJP;
		if (list == null || list.Count == 0)
		{
			LMBODMOCEDC.gameObject.SetActive(value: false);
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			string text = FCEOCBGDFOB.AGIJELEGHFM(list.get_Item(i).IHCHOJFOAAJ);
			LDGNEFCFDJA.text = text;
			LDGNEFCFDJA.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, DDEBMOENKHH);
		}
	}

	private void LPNGMIDHEED()
	{
		RectTransform eJHMHMBCEAO = EJHMHMBCEAO;
		RepeatedField<uint> repeatedField = FCEOCBGDFOB.HONDMKDLIFG;
		for (int i = 0; i < eJHMHMBCEAO.childCount; i++)
		{
			eJHMHMBCEAO.GetChild(i).gameObject.SetActive(i < repeatedField.Count);
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			Image component = eJHMHMBCEAO.GetChild(j).Find("Img_QualityColor").GetComponent<Image>();
			PACDLCIAFCK pACDLCIAFCK = FCEOCBGDFOB.JLMDPNLJOCM(j);
			if (pACDLCIAFCK != null)
			{
				component.gameObject.SetActive(value: true);
				component.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL, component.color.a);
			}
			else
			{
				component.gameObject.SetActive(value: false);
				component.color = KCJLABDOOFG;
			}
		}
	}

	private void LODICAPCLAN()
	{
		IONCBGHACCM.text = FCEOCBGDFOB.MOLMKCBPIAH;
		EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(FCEOCBGDFOB.NLCEOGLCJCH);
		IBMCDPLCBCK.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		OLPDEDJAEGN.text = FCEOCBGDFOB.MDBLJLPALOK.LOFOELMBDBM.EFBNCCHMFCE;
		GGPKEKDNCAC.sprite = APCFNMEIDEM.LHBOAKNAHIG(FCEOCBGDFOB.JKBFIAPPDKF.NOAHFPNCGBI);
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(JMPOEJPNKDI, ignoreEmpty: true) != null)
		{
			APCFNMEIDEM.PLDEMHHKIGI(GEKBKEPGGNE, "Avatar", JMPOEJPNKDI);
		}
		EGHJDKKPFKN.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)FCEOCBGDFOB.IILPPJKCLIO, EGHJDKKPFKN.color.a);
		PMMCAJKFADB.text = KOMCKEPGAAF.MJIJPLDACEL(FCEOCBGDFOB.CBLHHMLLKCE);
		uint num = FCEOCBGDFOB.ABNCCEFKMDP;
		uint eCPEOJKNEBC = FCEOCBGDFOB.IJFOLBMLCGD;
		ICONEDLJMMO.gameObject.SetActive(num != 0);
		KOHOOBALENF.ANHHACKHMLD(MJKBJGEFNAM, num, eCPEOJKNEBC, true);
		KOHOOBALENF.FJNDJDPCFMI(ICONEDLJMMO, (num == 0) ? 1u : num, eCPEOJKNEBC, true);
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void GFEJGLNDHPH(object BPNAMLNEDMJ)
	{
		LGOAPCPGEON?.Invoke(FCEOCBGDFOB);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(620021));
		AIANDPKOEDJ();
	}

	private void OLDDPPFABDO()
	{
		List<AAKGBFPACOF> list = new List<AAKGBFPACOF>();
		List<DOJMNCEFIOO> list2 = HOMJKCMHFCE.PJINIDGHPHA();
		for (int i = 0; i < list2.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = list2.get_Item(i);
			int num = FCEOCBGDFOB.MNFGFOGAECP(dOJMNCEFIOO.MGAHHAMNLIM, GFFCHNPBJLJ: false);
			if (num > 0)
			{
				AAKGBFPACOF aAKGBFPACOF = new AAKGBFPACOF();
				aAKGBFPACOF.BMCAEFMBOKO = dOJMNCEFIOO;
				aAKGBFPACOF.IMBDBDFDNLH = num;
				list.Add(aAKGBFPACOF);
			}
		}
		list.Sort((AAKGBFPACOF a, AAKGBFPACOF b) => a.BMCAEFMBOKO.CJNEODFGAGP.CompareTo(b.BMCAEFMBOKO.CJNEODFGAGP));
		Transform transform = ANCPOHBFBDM.transform;
		transform.gameObject.SetActive(value: false);
		transform.gameObject.SetActive(value: true);
		ANCPOHBFBDM.PNIJEOPHBEE();
		for (int num2 = 1; num2 <= 5; num2++)
		{
			Transform transform2 = ANCPOHBFBDM.JBJILGPFMHJ();
			HDPPIIOOJIA hDPPIIOOJIA = new HDPPIIOOJIA(transform2);
			transform2.localScale = Vector3.one;
			int num3 = num2 - 1;
			if (num3 < list.Count)
			{
				hDPPIIOOJIA.PKBKGFGNFBL(list.get_Item(num3).BMCAEFMBOKO, list.get_Item(num3).IMBDBDFDNLH);
			}
			else
			{
				hDPPIIOOJIA.ACICCCDGLIF(HAGLNLAFGNA: true);
			}
		}
	}

	private void LFKGJCDLCJH()
	{
		if (JMPOEJPNKDI == 0)
		{
			LGOAPCPGEON?.Invoke(FCEOCBGDFOB);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(620021));
			AIANDPKOEDJ();
			return;
		}
		uint jMPOEJPNKDI = JMPOEJPNKDI;
		string jEDEDILFJAK = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(jMPOEJPNKDI).NKJEENJHGMG.EFBNCCHMFCE;
		string fCMKJABEDAA = HOMJKCMHFCE.CEKDGPMKOLP(40015, jEDEDILFJAK);
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, (object BPNAMLNEDMJ) =>
		{
			LGOAPCPGEON?.Invoke(FCEOCBGDFOB);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(620021));
			AIANDPKOEDJ();
		}, null, null, null, null, null, null, DDEBMOENKHH);
	}

	public void CJABAOAJLLK(CCLIEPEBJPB LIPAIIHOMFB, CCLIEPEBJPB ADKMDKHKCKD, uint IFNFACICGEF, Action<CCLIEPEBJPB> GEIAHPFAECO)
	{
		FCEOCBGDFOB = ADKMDKHKCKD;
		DOLMKMCNCNH = LIPAIIHOMFB;
		LGOAPCPGEON = GEIAHPFAECO;
		JMPOEJPNKDI = IFNFACICGEF;
		LODICAPCLAN();
		LPNGMIDHEED();
		OLDDPPFABDO();
		EBEKANKLNIF();
		EBCLGPIMHBE();
		JCOGEKICAIO();
		LAPJKEEMGFK();
	}

	private void LAPJKEEMGFK()
	{
		bool flag = DOLMKMCNCNH.KOPEKKOAHAD != 0L && JMPOEJPNKDI.Equals((uint)DOLMKMCNCNH.KOPEKKOAHAD);
		bool flag2 = JMPOEJPNKDI != 0;
		JOEFHKAMNBN.KJKHOEOBEPE(flag);
		JINKPLLAPPI.KJKHOEOBEPE(flag2);
		GJAGFNEDGNK.KJKHOEOBEPE(!flag);
		if (flag2 && JMPOEJPNKDI != 0)
		{
			string text = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(JMPOEJPNKDI).LOFOELMBDBM.EFBNCCHMFCE;
			HMMMFNNICAM.text = text + LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620018L).NHIJNFCHPLL.EFBNCCHMFCE;
			APCFNMEIDEM.PLDEMHHKIGI(MCMNHPFGOGE, "Avatar", JMPOEJPNKDI);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
