using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPAKPOIACIF
{
	private AJKNCHEJGEA LNIJDKHNFML;

	private uint NAJLGICBCHE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button KFAEDOGGEPL;

	private Button FCMMDMGJCJB;

	private Text KLDJONFHKHM;

	private Image OLLHFPJANGP;

	private Text JGPFGPLDFNE;

	private Text PIEBMALNKGH;

	private RectTransform KAEDCFJNAGN;

	private Animator DAFIKCHHCLD;

	private RectTransform PJDDKBPFDHA;

	private Text LPONPKMENBO;

	private Image BMPJHBLOIOK;

	private Text BAMCAADHFCO;

	private Image HBIICEPNCLH;

	private Image LAPLMAKOKHJ;

	private SmoothMask PIFBBHACOKM;

	private Animator KNLOEPNJDIK;

	private GFButton AJCBJFKGGOI;

	private GFButton OCDMOIFCADE;

	private Image NINALHGNACI;

	private Image KFBLEENHPBG;

	public EPAKPOIACIF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (KFAEDOGGEPL != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(KFAEDOGGEPL).onClick = DOGIMGPAMGA;
		}
		if (FCMMDMGJCJB != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(FCMMDMGJCJB).onClick = FMCLMDEAEJG;
		}
		if (AJCBJFKGGOI != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(AJCBJFKGGOI).onClick = NBAEKIKLGHL;
		}
		if (OCDMOIFCADE != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(OCDMOIFCADE).onClick = ECMMOMENFAB;
		}
		KFAEDOGGEPL.transform.parent.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponTask));
	}

	public void PKBKGFGNFBL(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0)
		{
			return;
		}
		NAJLGICBCHE = EICKOKPLAJM;
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById != null && KLDJONFHKHM != null)
		{
			KLDJONFHKHM.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		Sprite iFECOKPIPNB = APCFNMEIDEM.LHBOAKNAHIG(MHJIIPMGNOD.POGBFONKPDI(EICKOKPLAJM));
		if (LAPLMAKOKHJ != null)
		{
			LAPLMAKOKHJ.NOKAKOLECDM(iFECOKPIPNB);
		}
		if (NINALHGNACI != null)
		{
			NINALHGNACI.NOKAKOLECDM(iFECOKPIPNB);
		}
		if (KFBLEENHPBG != null)
		{
			KFBLEENHPBG.NOKAKOLECDM(iFECOKPIPNB);
		}
		uint num = 0u;
		CKDBDGAELKE dataById2 = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById2 != null)
		{
			num = dataById2.OMPKIALFHKL;
		}
		else
		{
			EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA(EICKOKPLAJM);
			if (eJNIMGOPKGL != null)
			{
				num = eJNIMGOPKGL.CIABAKDFDMN;
			}
		}
		if (num != 0 && OLLHFPJANGP != null)
		{
			OLLHFPJANGP.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(num));
		}
		if (num != 0 && BMPJHBLOIOK != null)
		{
			BMPJHBLOIOK.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(num));
		}
		string text = string.Empty;
		if (num != 0)
		{
			PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			if (dataById3 != null)
			{
				text = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}
		if (LPONPKMENBO != null)
		{
			LPONPKMENBO.text = HOMJKCMHFCE.OEFJKLGKDEC(2021043, text);
		}
		FPPHNIMMIEG(EICKOKPLAJM, dataById2);
		LFKPDPOFIEO();
	}

	private uint GJJMPJGKDHN()
	{
		if (NAJLGICBCHE == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.LJMPJECCEHB.GetDataById(NAJLGICBCHE, ignoreEmpty: true)?.OMPKIALFHKL ?? MHJIIPMGNOD.IJPDNGCJAKA(NAJLGICBCHE)?.CIABAKDFDMN ?? 0;
	}

	private void LCIKFDBGNBJ()
	{
		if (LNIJDKHNFML != null)
		{
			LNIJDKHNFML.OFCHJEBIIKP();
			LNIJDKHNFML = null;
		}
	}

	public void LFKPDPOFIEO()
	{
		if (NAJLGICBCHE == 0)
		{
			return;
		}
		uint num = 0u;
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(NAJLGICBCHE, ignoreEmpty: true);
		if (dataById != null)
		{
			num = dataById.OMPKIALFHKL;
		}
		else
		{
			EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA(NAJLGICBCHE);
			if (eJNIMGOPKGL != null)
			{
				num = eJNIMGOPKGL.CIABAKDFDMN;
			}
		}
		string kEPFOCNKMLC = string.Empty;
		if (num != 0)
		{
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			if (dataById2 != null)
			{
				kEPFOCNKMLC = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}
		bool oOOECOANDGG = num != 0;
		LFKPDPOFIEO(oOOECOANDGG, kEPFOCNKMLC);
	}

	private void DOGIMGPAMGA(GameObject PJIBLJBPEAO)
	{
		MFFMJGLGHIJ.IBHLKHJJCAC iBHLKHJJCAC = new MFFMJGLGHIJ.IBHLKHJJCAC();
		iBHLKHJJCAC.FEEJEHECLHL = OOCBCCJJJHD.Gun;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSeasonQuestPanel, iBHLKHJJCAC);
	}

	private void FPPHNIMMIEG(uint EICKOKPLAJM, CKDBDGAELKE NPMDMIIBOCJ)
	{
		if (NPMDMIIBOCJ == null)
		{
			NPMDMIIBOCJ = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		}
		int num = ((Singleton<MHJIIPMGNOD>.Instance.IFNJPNDEELF != null) ? Singleton<MHJIIPMGNOD>.Instance.IFNJPNDEELF.Count : 0);
		int num2 = ((NPMDMIIBOCJ?.EFFEMOKMGEH != null) ? NPMDMIIBOCJ.EFFEMOKMGEH.Count : 0);
		if (PIEBMALNKGH != null)
		{
			PIEBMALNKGH.text = $"{num}/{num2}";
		}
		if (HBIICEPNCLH != null)
		{
			HBIICEPNCLH.fillAmount = ((num2 > 0) ? ((float)num / (float)num2) : 0f);
		}
		if (PIFBBHACOKM != null)
		{
			PIFBBHACOKM.FillAmount = ((num2 > 0) ? ((float)num / (float)num2) : 0f);
		}
	}

	public void OABCLMNGAPE(bool KGLHBNLBMMA)
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("FadeIn");
			KNLOEPNJDIK.ResetTrigger("FadeOut");
			KNLOEPNJDIK.SetTrigger(KGLHBNLBMMA ? "FadeIn" : "FadeOut");
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KFAEDOGGEPL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Task");
		FCMMDMGJCJB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Handbook");
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
		JGPFGPLDFNE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DesUnFinish");
		PIEBMALNKGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GetNum");
		KAEDCFJNAGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAcquire");
		DAFIKCHHCLD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpAcquire");
		PJDDKBPFDHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinish");
		LPONPKMENBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DesFinished");
		BMPJHBLOIOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head2");
		BAMCAADHFCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DesLock");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
		PIFBBHACOKM = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpMask");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		AJCBJFKGGOI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeaponDetails");
		OCDMOIFCADE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkinRewardDetails");
		NINALHGNACI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponWhite");
		KFBLEENHPBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponGray");
	}

	private void ECMMOMENFAB(GameObject PJIBLJBPEAO)
	{
		if (NAJLGICBCHE != 0)
		{
			CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(NAJLGICBCHE, ignoreEmpty: true);
			if (dataById != null)
			{
				GLOLBHGDAFF.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(2028044), dataById.APHOFLOMCHN.EFBNCCHMFCE, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
			}
		}
	}

	[CompilerGenerated]
	private unsafe void NIIIGCPAJPB(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		}
		if (/*Error near IL_0026: Stack underflow*/ > /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void MHEEICBDOEE()
	{
		LCIKFDBGNBJ();
	}

	[CompilerGenerated]
	private unsafe void AMDHFEKAJEK(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		}
		if (/*Error near IL_0026: Stack underflow*/ > /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void LFKPDPOFIEO(bool OOOECOANDGG, string KEPFOCNKMLC)
	{
		LCIKFDBGNBJ();
		if (!OOOECOANDGG)
		{
			KAEDCFJNAGN.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJDDKBPFDHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (BAMCAADHFCO != null)
			{
				BAMCAADHFCO.text = HOMJKCMHFCE.OEFJKLGKDEC(2021008, KEPFOCNKMLC);
			}
			LNIJDKHNFML = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				LNIJDKHNFML = null;
				if (DAFIKCHHCLD != null)
				{
					DAFIKCHHCLD.SetBool("Lock", value: true);
				}
			});
			return;
		}
		bool flag = Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(NAJLGICBCHE);
		bool flag2 = Singleton<MHJIIPMGNOD>.Instance.GNPFAHIBKON(NAJLGICBCHE);
		if (!flag && !flag2)
		{
			KAEDCFJNAGN.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJDDKBPFDHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (JGPFGPLDFNE != null)
			{
				JGPFGPLDFNE.text = HOMJKCMHFCE.OEFJKLGKDEC(2021043, KEPFOCNKMLC);
			}
			LNIJDKHNFML = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0026: Stack underflow*/ > /*Error near IL_0026: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
				_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0x77*/;
			});
		}
		else if (!flag & flag2)
		{
			KAEDCFJNAGN.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJDDKBPFDHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (JGPFGPLDFNE != null)
			{
				JGPFGPLDFNE.text = HOMJKCMHFCE.OEFJKLGKDEC(2021044, KEPFOCNKMLC);
			}
			LNIJDKHNFML = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0026: Stack underflow*/ > /*Error near IL_0026: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
				_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0x77*/;
			});
		}
		else
		{
			PJDDKBPFDHA.KJKHOEOBEPE(JLDANEKNAAH: true);
			KAEDCFJNAGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void NBAEKIKLGHL(GameObject PJIBLJBPEAO)
	{
		uint num = GJJMPJGKDHN();
		if (num != 0 && NAJLGICBCHE != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESFormationWeaponPanelV2, new MNDNNNEEHMK.HGBHHONGIBH
			{
				GLMHFKJLMDP = num,
				JJBCLCOGGMF = NAJLGICBCHE
			});
		}
	}

	[CompilerGenerated]
	private void DKGEBDOBMNA(object BPHHALPPCME)
	{
		LNIJDKHNFML = null;
		if (DAFIKCHHCLD != null)
		{
			DAFIKCHHCLD.SetBool("Lock", value: true);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FMCLMDEAEJG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookPanel, new KGEAMPCGOGO.EIPGFBIBOKP
		{
			PAPJDGEPNMB = NBKACKMEIMB.Gun,
			JJBCLCOGGMF = NAJLGICBCHE
		});
	}
}
