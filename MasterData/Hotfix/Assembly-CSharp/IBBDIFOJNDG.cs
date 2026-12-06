using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBBDIFOJNDG
{
	[CompilerGenerated]
	private sealed class NEFNFLEAGGG
	{
		public Action<IBBDIFOJNDG> callback;

		public IBBDIFOJNDG _003C_003E4__this;

		internal void MFMAMDFPHOP()
		{
			callback?.Invoke(_003C_003E4__this);
		}

		public NEFNFLEAGGG()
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

	private EOICOPLMKAL EPKCNLCKBAA;

	internal CCLIEPEBJPB GCJKPDLBMCJ;

	private Color KCJLABDOOFG = new Color(0f, 0f, 0f, 1f);

	private bool GFDABLKFBKG;

	private bool GIPKNPHAONB;

	private IMAPLBEMNJN JHLPAPKEKJK;

	private bool ELMDOAJLKMH;

	private bool HJEMLJEODFO = true;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MLMOLALDHOL;

	private GFButton MPDJMDIHPFE;

	private Image PIHHNALLFAB;

	private Image IEINAIADHGD;

	private RectTransform CMOKFAMFDIG;

	private RectTransform HCCCMKBBEIF;

	private RectTransform OBEMFJMKBLG;

	private Image PMIFHILLFCF;

	private Image HJJFKAAPBBD;

	private RectTransform PPBFNLJGKAF;

	private Image JOHIBGPDAMP;

	private RectTransform POFHMEEPLIK;

	private RectTransform DOGJCEFFCHE;

	private RectTransform LKCDKLIHMMK;

	private RectTransform CIKEGCKNNMO;

	private RectTransform GPODBHLHPDP;

	private RectTransform NGAHDLCHJLE;

	private RectTransform PLLCAAIMJPJ;

	private RectTransform LPAOCGMMMPE;

	private RectTransform JHKIKNJKKJP;

	private Text KLDJONFHKHM;

	public CCLIEPEBJPB CCLIEPEBJPB => GCJKPDLBMCJ;

	public bool IGCFMDGKKEH => GFDABLKFBKG;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MLMOLALDHOL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelNum");
		MPDJMDIHPFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrWeaponItemV3");
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		IEINAIADHGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponQualityLine");
		CMOKFAMFDIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartsEquipe");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		OBEMFJMKBLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BreakNum");
		PMIFHILLFCF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BreakNum");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		PPBFNLJGKAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrEquiped");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		POFHMEEPLIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChooseIcon");
		DOGJCEFFCHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelNow");
		LKCDKLIHMMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChoosenLine");
		CIKEGCKNNMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkinIcon");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		PLLCAAIMJPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Occupy");
		LPAOCGMMMPE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLevel");
		JHKIKNJKKJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeaponName");
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
	}

	public void LJAEABJONNK(bool HAGLNLAFGNA)
	{
		CMOKFAMFDIG.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void ADJNHKNABFA(IMAPLBEMNJN OCJGCICHDJA)
	{
		JHLPAPKEKJK = OCJGCICHDJA;
		ScrollRectDragHelper scrollRectDragHelper = ScrollRectDragHelper.GMBACJEEACH(IIOABMACGMK.gameObject);
		scrollRectDragHelper.onBeginDrag = BONEDDNPILJ;
		scrollRectDragHelper.onDrag = OnDrag;
		scrollRectDragHelper.onEndDrag = DIHJNMIPNJM;
		scrollRectDragHelper.onClick = LFOBCGNGCPB;
		scrollRectDragHelper.onCancelDrag = CJFFHFJDNJJ;
	}

	public void GCKAPMEAFCG(bool HAGLNLAFGNA)
	{
		PPBFNLJGKAF.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void LPNGMIDHEED()
	{
		RectTransform cMOKFAMFDIG = CMOKFAMFDIG;
		RepeatedField<uint> repeatedField = GCJKPDLBMCJ.HONDMKDLIFG;
		for (int i = 0; i < cMOKFAMFDIG.childCount; i++)
		{
			cMOKFAMFDIG.GetChild(i).gameObject.SetActive(i < repeatedField.Count);
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			Image component = cMOKFAMFDIG.GetChild(j).Find("Img_QualityColor").GetComponent<Image>();
			PACDLCIAFCK pACDLCIAFCK = GCJKPDLBMCJ.JLMDPNLJOCM(j);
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

	public void LLODGMLHPIE(bool HAGLNLAFGNA)
	{
		PLLCAAIMJPJ.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (ELMDOAJLKMH)
		{
			JHLPAPKEKJK.HJLOFIINCIN(GPAMMKPMLML);
		}
	}

	public void ILNKJDLPCLL(bool HAGLNLAFGNA)
	{
		NGAHDLCHJLE.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public IBBDIFOJNDG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void LFOBCGNGCPB(GameObject BPNAMLNEDMJ)
	{
		if (HJEMLJEODFO && GCJKPDLBMCJ != null)
		{
			JHLPAPKEKJK.ACKHELIEMDB();
		}
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (DMLAAAJAFLL.pointerId >= -1 && !ELMDOAJLKMH)
		{
			ELMDOAJLKMH = false;
			if (HJEMLJEODFO && GCJKPDLBMCJ != null)
			{
				ELMDOAJLKMH = JHLPAPKEKJK.LPKLMNDLCLL(GPAMMKPMLML, GCJKPDLBMCJ.IHCHOJFOAAJ);
			}
		}
	}

	public IBBDIFOJNDG(Transform NMMILDIJDLE, Transform BPNAMLNEDMJ)
	{
		CABFAEFNFJI((!(null == BPNAMLNEDMJ)) ? BPNAMLNEDMJ : NMMILDIJDLE.gameObject.GetComponent<ScrollListChild>().GHHMGPGKEBD());
	}

	private void CJFFHFJDNJJ()
	{
		JHLPAPKEKJK.AIJNCAPLLCJ();
	}

	public void AKCEPPFHPDC(bool HAGLNLAFGNA)
	{
		JHKIKNJKKJP.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void NBICJHNMCEH(bool HAGLNLAFGNA)
	{
		LKCDKLIHMMK.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void MOCACBMMNKC(bool HAGLNLAFGNA)
	{
		POFHMEEPLIK.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKMMEHHCFEG(bool HAGLNLAFGNA)
	{
		POFHMEEPLIK.KJKHOEOBEPE(HAGLNLAFGNA);
		LKCDKLIHMMK.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void DINIBOOBFFP(bool HAGLNLAFGNA)
	{
		LPAOCGMMMPE.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void LIFGEAPPCNK(bool HAGLNLAFGNA)
	{
		MPDJMDIHPFE.interactable = HAGLNLAFGNA;
	}

	public void CBIPHMHCHHI(bool HAGLNLAFGNA)
	{
		DOGJCEFFCHE.KJKHOEOBEPE(HAGLNLAFGNA);
		GFDABLKFBKG = HAGLNLAFGNA;
	}

	public void HGPHAOJIIHC(EOICOPLMKAL HFFBNOLPGEK, CCLIEPEBJPB GCJKPDLBMCJ, Action<IBBDIFOJNDG> JJKNCOLEFOO, bool GIPKNPHAONB = false, bool AECNFHNBKEM = true)
	{
		NEFNFLEAGGG CS_0024_003C_003E8__locals4 = new NEFNFLEAGGG();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		EPKCNLCKBAA = HFFBNOLPGEK;
		this.GCJKPDLBMCJ = GCJKPDLBMCJ;
		this.GIPKNPHAONB = GIPKNPHAONB;
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpart);
		CMOKFAMFDIG.gameObject.SetActive((GCJKPDLBMCJ.HONDMKDLIFG.Count > 0) & flag);
		PIHHNALLFAB.sprite = APCFNMEIDEM.LHBOAKNAHIG(GCJKPDLBMCJ.JKBFIAPPDKF.NOAHFPNCGBI);
		IEINAIADHGD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)GCJKPDLBMCJ.IILPPJKCLIO, IEINAIADHGD.color.a);
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)GCJKPDLBMCJ.IILPPJKCLIO, HJJFKAAPBBD.color.a);
		CIKEGCKNNMO.gameObject.SetActive(GCJKPDLBMCJ.OLEDCHBCNBE);
		GPODBHLHPDP.gameObject.SetActive(GCJKPDLBMCJ.IMCIKEHDNIM);
		uint num = GCJKPDLBMCJ.ABNCCEFKMDP;
		uint eCPEOJKNEBC = GCJKPDLBMCJ.IJFOLBMLCGD;
		bool flag2 = GCJKPDLBMCJ.KOPEKKOAHAD > 0;
		PPBFNLJGKAF.gameObject.SetActive(AECNFHNBKEM);
		if (flag2 & AECNFHNBKEM)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GCJKPDLBMCJ.KOPEKKOAHAD);
			if (dataById != null)
			{
				JOHIBGPDAMP.sprite = APCFNMEIDEM.OKMCHAGLNJF("Avatar", dataById.IHCHOJFOAAJ);
			}
		}
		OBEMFJMKBLG.gameObject.SetActive(num != 0);
		if (num != 0)
		{
			KOHOOBALENF.FJNDJDPCFMI(PMIFHILLFCF, num, eCPEOJKNEBC, true);
		}
		else
		{
			KOHOOBALENF.FJNDJDPCFMI(PMIFHILLFCF, 1u, eCPEOJKNEBC, true);
		}
		MLMOLALDHOL.text = KOMCKEPGAAF.MJIJPLDACEL(GCJKPDLBMCJ.CBLHHMLLKCE);
		CPCHHGOFGPK.HIJJGEMFMMD(KLDJONFHKHM, GCJKPDLBMCJ.MOLMKCBPIAH, "...");
		MPDJMDIHPFE.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
		LPNGMIDHEED();
		MAIFJPCNBGP();
	}

	public void MAIFJPCNBGP()
	{
		if (!GIPKNPHAONB)
		{
			HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (EPKCNLCKBAA != null)
		{
			int num = 0;
			if (GCJKPDLBMCJ.IILPPJKCLIO > EPKCNLCKBAA.GOOJKACKHMK.IILPPJKCLIO && !GCJKPDLBMCJ.KNNMIFGJDHH && GCJKPDLBMCJ.GJFLGIJOGHH())
			{
				num = 1;
			}
			HCCCMKBBEIF.gameObject.SetActive(GIPKNPHAONB && num > 0);
			HCCCMKBBEIF.transform.parent.gameObject.SetActive(GIPKNPHAONB && num > 0);
		}
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (ELMDOAJLKMH && GCJKPDLBMCJ != null)
		{
			JHLPAPKEKJK.EOGHFFGOFGL(GPAMMKPMLML, GCJKPDLBMCJ.IHCHOJFOAAJ);
			ELMDOAJLKMH = false;
		}
	}

	public void DPIGKLLNHHC(bool HAGLNLAFGNA)
	{
		DOGJCEFFCHE.KJKHOEOBEPE(HAGLNLAFGNA);
		GFDABLKFBKG = HAGLNLAFGNA;
		LIFGEAPPCNK(!HAGLNLAFGNA);
	}
}
