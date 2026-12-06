using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DHBOCANFCEC
{
	[CompilerGenerated]
	private sealed class FDNBKLANGPP
	{
		public DHBOCANFCEC _003C_003E4__this;

		public Transform tmpTabParent;

		public ScrollListChild tmpScrollListChild;

		internal void ADJJIOLDJGA(int index, string hint, GameObject contentTrans)
		{
			DHOJJGGKFCL CS_0024_003C_003E8__locals7 = new DHOJJGGKFCL();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals7.index = index;
			OKNHLENMHEN item;
			if (tmpTabParent.childCount > CS_0024_003C_003E8__locals7.index)
			{
				item = _003C_003E4__this.HBGEGDEBLMF.get_Item(CS_0024_003C_003E8__locals7.index);
			}
			else
			{
				item = new OKNHLENMHEN(CS_0024_003C_003E8__locals7.index, hint, contentTrans.gameObject, new JPFEECDJDJL(tmpScrollListChild.GHHMGPGKEBD()));
				_003C_003E4__this.HBGEGDEBLMF.Add(item);
			}
			item.BGNJBNKOFKF();
			MHCKECCEIAH.DCCGIKDBLPO(item.ODHFNJNOPGK.PPGIDOPHEHB.gameObject).onClick = (GameObject x) =>
			{
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.PCJECPOBEEI(CS_0024_003C_003E8__locals7.index);
			};
		}

		internal void PCJECPOBEEI(int index)
		{
			foreach (OKNHLENMHEN item in _003C_003E4__this.HBGEGDEBLMF)
			{
				bool flag = item.JFDBEBMJNEE == index;
				item.ODHFNJNOPGK.PPGIDOPHEHB.interactable = !flag;
				item.PJIBLJBPEAO.SetActive(flag);
			}
		}

		public FDNBKLANGPP()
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
	private sealed class DHOJJGGKFCL
	{
		public int index;

		public FDNBKLANGPP CS_0024_003C_003E8__locals1;

		public DHOJJGGKFCL()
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

		internal void OFMEHPJGDHF(GameObject x)
		{
			CS_0024_003C_003E8__locals1.PCJECPOBEEI(index);
		}
	}

	private CCLIEPEBJPB GCJKPDLBMCJ;

	private List<OKNHLENMHEN> HBGEGDEBLMF = new List<OKNHLENMHEN>();

	private List<NFBKAGIMGFN> CHKNNIDBDNA = new List<NFBKAGIMGFN>();

	private bool NEKLDPPKGEA;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	private Text KLDJONFHKHM;

	private Text CJCHBGKAHCO;

	private Text GNIEEBMCFJJ;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private Text PGNJGOFEKHH;

	private Text MOEDAPCIJMG;

	private Text DAHMOOJFHIJ;

	private Text BNNDBLPMKPB;

	private Component CACFOENHGOB;

	private Text BBCOIGJDEBN;

	private Text GEAMLDDKMNK;

	private Text LEFLHILHEOH;

	private TextFit AKHHNPEEKOE;

	private TextFit IFNDPLPJBDJ;

	private ScrollListChild BPLCOCHHECA;

	private Image MFKJAPBBBAB;

	private Image PIHHNALLFAB;

	private Image KNGEOLAIADA;

	private RectTransform CMOKFAMFDIG;

	private RectTransform HFIFOOHKIBM;

	private RectTransform PGBNCNMOOAG;

	private RectTransform OKECPCAHFLI;

	private RectTransform BDJJHOEHKGM;

	private RectTransform CPOJOKLNOHO;

	private RectTransform EMJIHJFHFKI;

	private Image NKJJAEKHBPJ;

	private RectTransform KNKHDLDDBGH;

	private RectTransform FCMCMKMKDPE;

	private Text OCEDPDEHNLO;

	private RectTransform MIIBGMNJONP;

	private RectTransform PNFOGFANJHP;

	private RectTransform ENLPNNPLEDJ;

	private ScrollListChild DGODEMFGHPB;

	private RectTransform JHMAABNFFJK;

	private Text HDCOKFGHGOE;

	private RectTransform GBODCHLKFDK;

	private RectTransform LEKMNOBFMBJ;

	private RectTransform KMAEKHHIGJL;

	private RectTransform EMJCEIGHEIC;

	private RectTransform EJMEFCCOIKD;

	private LuaBindingNew FHBDCOCNJMN;

	private HIDInputBindMainPage KFDALHDINPP;

	private RectTransform EPGPLKDAOML;

	public Transform NECOLIPNKOA()
	{
		return DGODEMFGHPB.transform;
	}

	public int JFMJBOAIAMP()
	{
		KNKHDLDDBGH.KJKHOEOBEPE(JLDANEKNAAH: false);
		return 0;
	}

	public void KLJLBKAJOCI()
	{
		RectTransform cMOKFAMFDIG = CMOKFAMFDIG;
		for (int i = 0; i < cMOKFAMFDIG.childCount; i++)
		{
			cMOKFAMFDIG.GetChild(i).gameObject.SetActive(i < GCJKPDLBMCJ.HONDMKDLIFG.Count);
		}
		for (int j = 0; j < GCJKPDLBMCJ.HONDMKDLIFG.Count; j++)
		{
			Transform transform = cMOKFAMFDIG.GetChild(j).Find("Img_QualityColor");
			Image component = transform.GetComponent<Image>();
			PACDLCIAFCK pACDLCIAFCK = GCJKPDLBMCJ.JLMDPNLJOCM(j);
			if (pACDLCIAFCK != null)
			{
				transform.gameObject.SetActive(value: true);
				component.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL, component.color.a);
			}
			else
			{
				transform.gameObject.SetActive(value: false);
				component.color = new Color(122f / 255f, 124f / 255f, 127f / 255f, component.color.a);
			}
		}
	}

	public void LFGOHOKJLFA()
	{
		FDNBKLANGPP fDNBKLANGPP = new FDNBKLANGPP();
		fDNBKLANGPP._003C_003E4__this = this;
		fDNBKLANGPP.tmpTabParent = BPLCOCHHECA.transform;
		fDNBKLANGPP.tmpScrollListChild = BPLCOCHHECA;
		fDNBKLANGPP.ADJJIOLDJGA(1, HOMJKCMHFCE.OEFJKLGKDEC(220004), HFIFOOHKIBM.parent.gameObject);
		fDNBKLANGPP.ADJJIOLDJGA(2, HOMJKCMHFCE.OEFJKLGKDEC(220002), PGBNCNMOOAG.gameObject);
		fDNBKLANGPP.PCJECPOBEEI(1);
	}

	public void JFNMKCPHLOI()
	{
		Transform hFIFOOHKIBM = HFIFOOHKIBM;
		hFIFOOHKIBM.GetChild(0);
		List<DOJMNCEFIOO> list = HOMJKCMHFCE.PJINIDGHPHA();
		List<MFIOGNJJLCB> list2 = new List<MFIOGNJJLCB>();
		for (int i = 0; i < list.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = list.get_Item(i);
			float num = GCJKPDLBMCJ.POJOJPCBLOE(dOJMNCEFIOO.MGAHHAMNLIM, (int)GCJKPDLBMCJ.CBLHHMLLKCE, (int)GCJKPDLBMCJ.ABNCCEFKMDP);
			if (num > 0f)
			{
				MFIOGNJJLCB item = new MFIOGNJJLCB(num, dOJMNCEFIOO);
				list2.Add(item);
			}
		}
		list2.Sort((MFIOGNJJLCB a, MFIOGNJJLCB b) => a.BMCAEFMBOKO.CJNEODFGAGP.CompareTo(b.BMCAEFMBOKO.CJNEODFGAGP));
		hFIFOOHKIBM.gameObject.SetActive(value: false);
		hFIFOOHKIBM.gameObject.SetActive(value: true);
		for (int num2 = 0; num2 < hFIFOOHKIBM.childCount; num2++)
		{
			hFIFOOHKIBM.GetChild(num2).gameObject.SetActive(value: false);
		}
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			NFBKAGIMGFN nFBKAGIMGFN;
			if (num3 < CHKNNIDBDNA.Count)
			{
				nFBKAGIMGFN = CHKNNIDBDNA.get_Item(num3);
			}
			else
			{
				nFBKAGIMGFN = new NFBKAGIMGFN(hFIFOOHKIBM.GetChild(0));
				CHKNNIDBDNA.Add(nFBKAGIMGFN);
			}
			LKHPONICIDM(nFBKAGIMGFN, list2.get_Item(num3).BMCAEFMBOKO, list2.get_Item(num3).IJCDICKIPBJ, num3 % 2 == 0);
		}
	}

	public void MHEEICBDOEE()
	{
		for (int num = HBGEGDEBLMF.Count - 1; num >= 0; num--)
		{
			HBGEGDEBLMF.get_Item(num).ODHFNJNOPGK.MHEEICBDOEE();
		}
		HBGEGDEBLMF.Clear();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HIDInputBindMainPage OHLBALJPMEP()
	{
		return KFDALHDINPP;
	}

	public void PKBKGFGNFBL(CCLIEPEBJPB GCJKPDLBMCJ, OIJFLKHENML JPCDKDEOKMG, bool NEKLDPPKGEA)
	{
		this.GCJKPDLBMCJ = GCJKPDLBMCJ;
		this.NEKLDPPKGEA = NEKLDPPKGEA;
		KLDJONFHKHM.text = JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
		IFNDPLPJBDJ.text = GCJKPDLBMCJ.HLBEMDFFEFE.HPIFBBHAPHL.EFBNCCHMFCE;
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)GCJKPDLBMCJ.IILPPJKCLIO, MFKJAPBBBAB.color.a);
		PIHHNALLFAB.sprite = APCFNMEIDEM.LHBOAKNAHIG(GCJKPDLBMCJ.JKBFIAPPDKF.NOAHFPNCGBI);
		CJCHBGKAHCO.text = GCJKPDLBMCJ.EHMICKMMKBJ.LOFOELMBDBM.EFBNCCHMFCE;
		HDCOKFGHGOE.text = GCJKPDLBMCJ.MDBLJLPALOK.LOFOELMBDBM.EFBNCCHMFCE;
		OCEDPDEHNLO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GCJKPDLBMCJ.CBLHHMLLKCE);
		GNIEEBMCFJJ.text = "/" + GCJKPDLBMCJ.BFDIEKBOAAL;
		KOHOOBALENF.FJNDJDPCFMI(KNGEOLAIADA, GCJKPDLBMCJ.ABNCCEFKMDP, GCJKPDLBMCJ.IJFOLBMLCGD, true);
		ENLPNNPLEDJ.gameObject.SetActive(value: false);
	}

	public void AGBLPJLIKLM()
	{
		EMJCEIGHEIC.gameObject.SetActive(!NEKLDPPKGEA);
		EJMEFCCOIKD.gameObject.SetActive(!NEKLDPPKGEA);
	}

	public void IKKLAJMJNFA()
	{
		HOOKCBGHHLC hOOKCBGHHLC = GCJKPDLBMCJ.AMOOGBFOCCJ;
		MOEDAPCIJMG.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE;
		string text = GCJKPDLBMCJ.AGIJELEGHFM(hOOKCBGHHLC.IHCHOJFOAAJ);
		BBCOIGJDEBN.text = text;
	}

	public bool OEEJAAFBBLD()
	{
		bool result = false;
		List<PACDLCIAFCK> list = GCJKPDLBMCJ.GDKHHJGGEKA();
		if (list == null || list.Count == 0)
		{
			MIIBGMNJONP.gameObject.SetActive(value: false);
		}
		else
		{
			result = true;
			PACDLCIAFCK pACDLCIAFCK = list.get_Item(0);
			MNBCNOONEKO mNBCNOONEKO = pACDLCIAFCK.CDLJAPOLIKM;
			MIIBGMNJONP.gameObject.SetActive(value: true);
			CCLIEPEBJPB.DKGCGHDLDOM(BNNDBLPMKPB, mNBCNOONEKO, GCJKPDLBMCJ);
			NKJJAEKHBPJ.sprite = APCFNMEIDEM.FBMOGCADFJD(mNBCNOONEKO.HOLIGFLIEDK, LEMLBJJJKHP: false);
			string text = pACDLCIAFCK.LNABHCKBNJK();
			LEFLHILHEOH.text = text;
		}
		return result;
	}

	public LuaBindingNew PKHJLCKKGKB()
	{
		return FHBDCOCNJMN;
	}

	public void CEKIJBMBCPL()
	{
		List<HOOKCBGHHLC> list = GCJKPDLBMCJ.CEPNDKMJNJP;
		if (list == null || list.Count == 0)
		{
			GBODCHLKFDK.gameObject.SetActive(value: false);
			return;
		}
		GBODCHLKFDK.gameObject.SetActive(value: true);
		RectTransform lEKMNOBFMBJ = LEKMNOBFMBJ;
		RectTransform kMAEKHHIGJL = KMAEKHHIGJL;
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = ((lEKMNOBFMBJ.childCount >= i + 1) ? lEKMNOBFMBJ.GetChild(i).gameObject : UnityEngine.Object.Instantiate(kMAEKHHIGJL.gameObject, lEKMNOBFMBJ));
			LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mTextFit_Describe1");
			RectTransform rectTransform = component.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
			string text2 = GCJKPDLBMCJ.AGIJELEGHFM(list.get_Item(i).IHCHOJFOAAJ);
			text.text = text2;
			rectTransform.gameObject.SetActive(i != list.Count - 1);
		}
	}

	[CompilerGenerated]
	internal static void LKHPONICIDM(NFBKAGIMGFN OIAPNLFMIFI, DOJMNCEFIOO BMCAEFMBOKO, float IMBDBDFDNLH, bool MDLLIFHPIKN)
	{
		OIAPNLFMIFI.DCLHIBHKHKB.text = BMCAEFMBOKO.JNBNDPLPCHO.EFBNCCHMFCE;
		OIAPNLFMIFI.OAJGGADPEJC.gameObject.SetActive(MDLLIFHPIKN);
		string text = ((BMCAEFMBOKO.PEHPKKFOKGN != 2) ? IMBDBDFDNLH.ToString() : string.Concat(Math.Floor(IMBDBDFDNLH * 10f) / 10.0));
		OIAPNLFMIFI.ALECGJNLLNK.text = text;
	}

	public void CFODCDNFINB()
	{
		bool flag = OEEJAAFBBLD();
		bool flag2 = JFMJBOAIAMP() > 0;
		EMJIHJFHFKI.gameObject.SetActive(flag | flag2);
	}

	public DHBOCANFCEC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void CEGHADGLAIN()
	{
		if (GCJKPDLBMCJ.ABEEGMLFIFM == null)
		{
			PNFOGFANJHP.gameObject.SetActive(value: false);
			return;
		}
		PNFOGFANJHP.gameObject.SetActive(value: true);
		DAHMOOJFHIJ.text = GCJKPDLBMCJ.ABEEGMLFIFM.LOFOELMBDBM.EFBNCCHMFCE;
		string text = GCJKPDLBMCJ.AGIJELEGHFM(GCJKPDLBMCJ.ABEEGMLFIFM.IHCHOJFOAAJ);
		GEAMLDDKMNK.text = text;
		bool flag = GCJKPDLBMCJ.AEHJFOBNOHA();
		BDJJHOEHKGM.gameObject.SetActive(flag && !NEKLDPPKGEA);
		CPOJOKLNOHO.gameObject.SetActive(!flag && !NEKLDPPKGEA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
		CJCHBGKAHCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponType");
		GNIEEBMCFJJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvMax");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		DAHMOOJFHIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name1");
		BNNDBLPMKPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Skill");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num2");
		BBCOIGJDEBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Describe");
		GEAMLDDKMNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Describe1");
		LEFLHILHEOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_GroupDescribe");
		AKHHNPEEKOE = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_ProficiencyDescribe");
		IFNDPLPJBDJ = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Introduction");
		BPLCOCHHECA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBar");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		CMOKFAMFDIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartsEquipe");
		HFIFOOHKIBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute");
		PGBNCNMOOAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Effect");
		OKECPCAHFLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkill");
		BDJJHOEHKGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Activated");
		CPOJOKLNOHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotActivated");
		EMJIHJFHFKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartsSkill");
		NKJJAEKHBPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SuitIcon");
		KNKHDLDDBGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherPartsSkillDescribe1");
		FCMCMKMKDPE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponIntroduce");
		OCEDPDEHNLO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvNow");
		MIIBGMNJONP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GroupSkill");
		PNFOGFANJHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExclusiveEffect");
		ENLPNNPLEDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartsVolume");
		DGODEMFGHPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AccessList");
		JHMAABNFFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text");
		HDCOKFGHGOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponType2");
		GBODCHLKFDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSpecific");
		LEKMNOBFMBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Specific");
		KMAEKHHIGJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Specific1");
		EMJCEIGHEIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BreakLv");
		EJMEFCCOIKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Level");
		FHBDCOCNJMN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_GrpAccessList");
		KFDALHDINPP = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_GrpAccessList");
		EPGPLKDAOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSAccessHint");
	}

	public RectTransform OBLHLGNDMDI()
	{
		return EPGPLKDAOML;
	}

	public Transform OGMPMCJIEJK()
	{
		return JHMAABNFFJK.transform;
	}
}
