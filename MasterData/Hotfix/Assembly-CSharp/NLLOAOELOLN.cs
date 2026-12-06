using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLLOAOELOLN
{
	[CompilerGenerated]
	private sealed class GEPOHDHHGCK
	{
		public NLLOAOELOLN _003C_003E4__this;

		public MFGDPCEMNDN chrItem;

		public GEPOHDHHGCK()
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

		internal void EIGGNCAKAKD()
		{
			_003C_003E4__this.HHPFPPKNONA(chrItem);
		}
	}

	private List<EOICOPLMKAL> JJAJFJDGKCE = new List<EOICOPLMKAL>();

	private int GFIKEPMPAGN;

	private EOICOPLMKAL EPKCNLCKBAA;

	private BDOGKBAMMOJ DGPBLLLJCKJ;

	private MFGDPCEMNDN ICLMEHGKMIM;

	private bool MDFDOPJPJCL;

	private ComScreenItemV2DormGun JKIOEAEGBAP;

	private bool PCBKCFPMFKD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private SuperGridScrollerController ACMHOLFIKCH;

	private GFButton GIADCIMOELD;

	private SuperGridScrollerController CMKMNMPAKDE;

	private GFButton HDFAAAPGIAN;

	private RectTransform HHILHBLPACH;

	private RectTransform PLANLEMDGMC;

	private RectTransform OBOEPKHJEBJ;

	public void JMLBIHFIGJC()
	{
		GHIJHNBBEBK();
		JJAJFJDGKCE = JKIOEAEGBAP.FNOOFEDENDP() as List<EOICOPLMKAL>;
		EPKCNLCKBAA = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		for (int i = 0; i < JJAJFJDGKCE.Count; i++)
		{
			if (JJAJFJDGKCE.get_Item(i).OMPKIALFHKL == EPKCNLCKBAA.OMPKIALFHKL)
			{
				GFIKEPMPAGN = i;
				break;
			}
		}
		ACMHOLFIKCH.FNDPOPNPFMI = KHCMBBJKIMH;
		ACMHOLFIKCH.PLPAJEHLGFB = KJFKIKLPDPP;
		CMKMNMPAKDE.FNDPOPNPFMI = IEJLDLLLBEM;
		CMKMNMPAKDE.PLPAJEHLGFB = MAMMPHOIELH;
		HHILHBLPACH.KJKHOEOBEPE(JLDANEKNAAH: false);
		OBOEPKHJEBJ.KJKHOEOBEPE(JJAJFJDGKCE.Count <= 0);
	}

	private void EHBFICGNFFB(BDOGKBAMMOJ OIAPNLFMIFI)
	{
		if (!PCBKCFPMFKD)
		{
			if (DGPBLLLJCKJ != null)
			{
				DGPBLLLJCKJ.GHFBIPNAGJM(NMBFAHLNFFF: true);
			}
			DGPBLLLJCKJ = OIAPNLFMIFI;
			GFIKEPMPAGN = OIAPNLFMIFI.CMHGEDJMCAC();
			EPKCNLCKBAA = OIAPNLFMIFI.EPKCNLCKBAA;
			DGPBLLLJCKJ.GHFBIPNAGJM(NMBFAHLNFFF: false);
			KONJKIMEIJC();
			Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(EPKCNLCKBAA.OMPKIALFHKL);
		}
	}

	private void HHPFPPKNONA(MFGDPCEMNDN DDIGONODMKN)
	{
		if (!PCBKCFPMFKD)
		{
			if (ICLMEHGKMIM != null)
			{
				ICLMEHGKMIM.NKKEJDKGIKJ(HAGLNLAFGNA: false);
			}
			ICLMEHGKMIM = DDIGONODMKN;
			GFIKEPMPAGN = DDIGONODMKN.CMHGEDJMCAC();
			EPKCNLCKBAA = DDIGONODMKN.BPPJFDEBFFM;
			ICLMEHGKMIM.NKKEJDKGIKJ(HAGLNLAFGNA: true);
			KONJKIMEIJC();
			Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(EPKCNLCKBAA.OMPKIALFHKL);
		}
	}

	private void FOJFOLKKOJA(GameObject PJIBLJBPEAO)
	{
		JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KHCMBBJKIMH(LoopGridViewItem OIAPNLFMIFI)
	{
		BDOGKBAMMOJ iMBDBDFDNLH = new BDOGKBAMMOJ(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void KOMKJKLNJIK(GameObject PJIBLJBPEAO)
	{
		JMKDJIDEIFL(HDLCPDJDIEG: true);
	}

	public void PAKDFLPCMOL()
	{
		JKIOEAEGBAP.OBIBHNGNHKN();
		JKIOEAEGBAP.AIKOOBOIANL();
		JKIOEAEGBAP.AKHPANHMLIF();
		JJAJFJDGKCE = JKIOEAEGBAP.FNOOFEDENDP() as List<EOICOPLMKAL>;
		EPKCNLCKBAA = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		GFIKEPMPAGN = JJAJFJDGKCE.IndexOf(EPKCNLCKBAA);
		if (MDFDOPJPJCL)
		{
			CMKMNMPAKDE.NDHGHLJMJKB = JJAJFJDGKCE.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
			CMKMNMPAKDE.CHMBEHKCGJE(GFIKEPMPAGN, IBNEEGGFFAD: false);
		}
		else
		{
			ACMHOLFIKCH.NDHGHLJMJKB = JJAJFJDGKCE.Count;
			ACMHOLFIKCH.OOBMAFNFHCM();
			ACMHOLFIKCH.CHMBEHKCGJE(GFIKEPMPAGN, IBNEEGGFFAD: false);
		}
	}

	[CompilerGenerated]
	private void MEDGFEKIDLC(object BPHHALPPCME)
	{
		Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(EPKCNLCKBAA.BJHIGAPDGBP, (PAKFDMOIIFN MDLJCPCEJCM) =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.ModelChanged, null, null);
				PCBKCFPMFKD = false;
			});
		});
		LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
	}

	public NLLOAOELOLN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GIADCIMOELD.HNHNMLLJGOI(KOMKJKLNJIK);
		HDFAAAPGIAN.HNHNMLLJGOI(FOJFOLKKOJA);
	}

	public void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
		IIOABMACGMK.GetComponent<CanvasGroup>().blocksRaycasts = LIGNLLAANKI;
	}

	public void JMKDJIDEIFL(bool HDLCPDJDIEG)
	{
		MDFDOPJPJCL = HDLCPDJDIEG;
		KNLOEPNJDIK.SetBool("Open", HDLCPDJDIEG);
		PAKDFLPCMOL();
		Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.ChrSelectListState, MDFDOPJPJCL, null);
	}

	public void MHEEICBDOEE()
	{
	}

	public void KONJKIMEIJC()
	{
		uint num = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
		if (EPKCNLCKBAA.BJHIGAPDGBP == num)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.ModelRemoved, num, null);
		PCBKCFPMFKD = true;
		Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
		Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
		LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
		LoungeHelper.MPLBKIPOCNF();
		LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(EPKCNLCKBAA.BJHIGAPDGBP, (PAKFDMOIIFN MDLJCPCEJCM) =>
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.ModelChanged, null, null);
					PCBKCFPMFKD = false;
				});
			});
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
		});
	}

	[CompilerGenerated]
	private void BBEHDKKEEGA()
	{
		PAKDFLPCMOL();
	}

	public void GHIJHNBBEBK()
	{
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.MHEEICBDOEE();
		}
		List<EOICOPLMKAL> jPFCMHEDDEJ = Singleton<JPNCPBHPNLA>.Instance.LAEOEPCIFMP();
		JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.PMBKJBBBDCI(PLANLEMDGMC.gameObject, jPFCMHEDDEJ, () =>
		{
			PAKDFLPCMOL();
		}, null, MJFOEKIIKNI: true);
	}

	public void MAMMPHOIELH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		GEPOHDHHGCK CS_0024_003C_003E8__locals10 = new GEPOHDHHGCK();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		EOICOPLMKAL hFFBNOLPGEK = JJAJFJDGKCE.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals10.chrItem = OIAPNLFMIFI.DMLAAAJAFLL as MFGDPCEMNDN;
		CS_0024_003C_003E8__locals10.chrItem.GDHLPMNIAOA(JFDBEBMJNEE, hFFBNOLPGEK, () =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.HHPFPPKNONA(CS_0024_003C_003E8__locals10.chrItem);
		});
		CS_0024_003C_003E8__locals10.chrItem.LDCGMJOLDIE(GFDABLKFBKG: false);
		if (EPKCNLCKBAA.OMPKIALFHKL == CS_0024_003C_003E8__locals10.chrItem.MJIOEDAMNJH.BJHIGAPDGBP)
		{
			HHPFPPKNONA(CS_0024_003C_003E8__locals10.chrItem);
			CS_0024_003C_003E8__locals10.chrItem.NKKEJDKGIKJ(HAGLNLAFGNA: true);
		}
		else
		{
			CS_0024_003C_003E8__locals10.chrItem.NKKEJDKGIKJ(HAGLNLAFGNA: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		GIADCIMOELD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Expand");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		HDFAAAPGIAN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Fold");
		HHILHBLPACH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnChrState");
		PLANLEMDGMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreen");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
	}

	[CompilerGenerated]
	private void LPPPJAEHFEP(object ACCGGGPIHAM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.ModelChanged, null, null);
		PCBKCFPMFKD = false;
	}

	public void IEJLDLLLBEM(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void CBPIPBCDLIH(PAKFDMOIIFN MDLJCPCEJCM)
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.ModelChanged, null, null);
			PCBKCFPMFKD = false;
		});
	}

	public void KJFKIKLPDPP(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BDOGKBAMMOJ bDOGKBAMMOJ = OIAPNLFMIFI.DMLAAAJAFLL as BDOGKBAMMOJ;
		bDOGKBAMMOJ.JIOFDMBGJLI(JFDBEBMJNEE, JJAJFJDGKCE.get_Item(JFDBEBMJNEE), EHBFICGNFFB);
		bDOGKBAMMOJ.AELKNIINEAD(IDJOLHPECMD: false);
		bDOGKBAMMOJ.GHFBIPNAGJM(JFDBEBMJNEE != GFIKEPMPAGN);
		if (JFDBEBMJNEE == GFIKEPMPAGN)
		{
			EHBFICGNFFB(bDOGKBAMMOJ);
		}
	}

	public void BBAHFHJFANH(bool ENDKBHEGJFI = false)
	{
		if (MDFDOPJPJCL)
		{
			CMKMNMPAKDE.OOBMAFNFHCM();
			if (ENDKBHEGJFI)
			{
				CMKMNMPAKDE.CHMBEHKCGJE(GFIKEPMPAGN, IBNEEGGFFAD: false);
			}
		}
		else
		{
			ACMHOLFIKCH.OOBMAFNFHCM();
			if (ENDKBHEGJFI)
			{
				ACMHOLFIKCH.CHMBEHKCGJE(GFIKEPMPAGN, IBNEEGGFFAD: false);
			}
		}
	}
}
