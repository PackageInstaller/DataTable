using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIHBHBPGJAC
{
	[CompilerGenerated]
	private sealed class GGLJGICNNGG
	{
		public FIHBHBPGJAC _003C_003E4__this;

		public int levelTo;

		public GGLJGICNNGG()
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

		internal void FHENGDOPGDF()
		{
			ColorUtility.TryParseHtmlString("#df9e00", out var color);
			Text gAPBBEOBNKF = _003C_003E4__this.GAPBBEOBNKF;
			if (LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP == levelTo)
			{
				gAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160012);
				gAPBBEOBNKF.color = color;
			}
		}

		internal void BDOKENGPHFB()
		{
			BKOCEAKNIHO.BBFMIHHBNBB lCHDHKPOFMB = new BKOCEAKNIHO.BBFMIHHBNBB
			{
				NCKJEFLCKJB = BKOCEAKNIHO.HJNNBCGFBMN.Settlement
			};
			if (!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComCommanderLvUpPanelV2, lCHDHKPOFMB);
			}
			_003C_003E4__this.EEANFOEBBDI.gameObject.SetActive(value: true);
			Text gAPBBEOBNKF = _003C_003E4__this.GAPBBEOBNKF;
			if (LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP != levelTo)
			{
				gAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160022) + " " + levelTo;
			}
		}
	}

	private Transform KMJIHGABOMM;

	private LuaBindingNew CHGDHFKLIFB;

	public ParticleSystem DFMBAMGPMHP;

	public Transform GKEPIELPLFC;

	public Transform DLABECIBKKA;

	public Transform EEANFOEBBDI;

	public Text MMPFNMCAKLE;

	public Image MOADEILKMGP;

	public Image AKMOFPMJPGL;

	public Text GAPBBEOBNKF;

	public Text ALECGJNLLNK;

	public Transform OCLDPIBPKMO;

	public Transform JABPMAICNBA;

	public Transform FPMBDKJCKHP;

	public Animator IIELBLPBLKC;

	private GameObject ADEEMNGBBNB;

	public Transform EOKFLGONIHG;

	private bool IEJHBFEKIHD;

	public bool HBJHPBOFKNB = true;

	public FIHBHBPGJAC(Transform NMMILDIJDLE)
	{
		ADEEMNGBBNB = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/ComWinShowExpItem.prefab");
		KMJIHGABOMM = ADEEMNGBBNB.transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		FPMBDKJCKHP = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_GrpChrList").transform;
		EEANFOEBBDI = CHGDHFKLIFB.JOKJKBCBJAG("mObj_TextUpFx").transform;
		MOADEILKMGP = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Add") as Image;
		AKMOFPMJPGL = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Now") as Image;
		GAPBBEOBNKF = CHGDHFKLIFB.JOKJKBCBJAG("mText_Lv") as Text;
		ALECGJNLLNK = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num") as Text;
		MMPFNMCAKLE = CHGDHFKLIFB.JOKJKBCBJAG("mText_ExpAllNum") as Text;
		OCLDPIBPKMO = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_AddExp").transform;
		JABPMAICNBA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_AddLevel").transform;
		IIELBLPBLKC = CHGDHFKLIFB.JOKJKBCBJAG("mAni_Root") as Animator;
		EOKFLGONIHG = CHGDHFKLIFB.JOKJKBCBJAG("mGFPSHintContainer_BtnNext_PS")?.transform;
	}

	public void PKBKGFGNFBL()
	{
		GGLJGICNNGG CS_0024_003C_003E8__locals16 = new GGLJGICNNGG();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		int num = (int)Singleton<AccountNetCmdHandler>.Instance.OLMKDHDLKJO();
		CS_0024_003C_003E8__locals16.levelTo = (int)Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		float num2 = Singleton<AccountNetCmdHandler>.Instance.FFOJLEHFFIM();
		float num3 = Singleton<AccountNetCmdHandler>.Instance.DPAOBPBONMP();
		MMPFNMCAKLE.text = Singleton<AccountNetCmdHandler>.Instance.DDJPHFIBOCN() + "/" + Singleton<AccountNetCmdHandler>.Instance.CDLNHBMDPCC();
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160022) + " " + num;
		AKMOFPMJPGL.fillAmount = num2;
		IEJHBFEKIHD = CS_0024_003C_003E8__locals16.levelTo - num > 0;
		if (LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP != (int)Singleton<AccountNetCmdHandler>.Instance.GetLevel())
		{
			MOADEILKMGP.fillAmount = ((!IEJHBFEKIHD) ? num3 : 1f);
			FLDPHCBCHLC.HPLKAKHPFFE(AKMOFPMJPGL, MOADEILKMGP, IEJHBFEKIHD, num2, num3, () =>
			{
				ColorUtility.TryParseHtmlString("#df9e00", out var color2);
				Text gAPBBEOBNKF = CS_0024_003C_003E8__locals16._003C_003E4__this.GAPBBEOBNKF;
				if (LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP == CS_0024_003C_003E8__locals16.levelTo)
				{
					gAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160012);
					gAPBBEOBNKF.color = color2;
				}
			}, () =>
			{
				BKOCEAKNIHO.BBFMIHHBNBB lCHDHKPOFMB = new BKOCEAKNIHO.BBFMIHHBNBB
				{
					NCKJEFLCKJB = BKOCEAKNIHO.HJNNBCGFBMN.Settlement
				};
				if (!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComCommanderLvUpPanelV2, lCHDHKPOFMB);
				}
				CS_0024_003C_003E8__locals16._003C_003E4__this.EEANFOEBBDI.gameObject.SetActive(value: true);
				Text gAPBBEOBNKF = CS_0024_003C_003E8__locals16._003C_003E4__this.GAPBBEOBNKF;
				if (LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP != CS_0024_003C_003E8__locals16.levelTo)
				{
					gAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160022) + " " + CS_0024_003C_003E8__locals16.levelTo;
				}
			}).Play();
		}
		else
		{
			if (IEJHBFEKIHD)
			{
				num3 = 1f;
				MOADEILKMGP.fillAmount = num3;
				FLDPHCBCHLC.HPLKAKHPFFE(AKMOFPMJPGL, MOADEILKMGP, IEJHBFEKIHD, num2, num3, () =>
				{
					ColorUtility.TryParseHtmlString("#df9e00", out var color2);
					Text gAPBBEOBNKF = CS_0024_003C_003E8__locals16._003C_003E4__this.GAPBBEOBNKF;
					if (LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP == CS_0024_003C_003E8__locals16.levelTo)
					{
						gAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160012);
						gAPBBEOBNKF.color = color2;
					}
				}, () =>
				{
					BKOCEAKNIHO.BBFMIHHBNBB lCHDHKPOFMB = new BKOCEAKNIHO.BBFMIHHBNBB
					{
						NCKJEFLCKJB = BKOCEAKNIHO.HJNNBCGFBMN.Settlement
					};
					if (!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComCommanderLvUpPanelV2, lCHDHKPOFMB);
					}
					CS_0024_003C_003E8__locals16._003C_003E4__this.EEANFOEBBDI.gameObject.SetActive(value: true);
					Text gAPBBEOBNKF = CS_0024_003C_003E8__locals16._003C_003E4__this.GAPBBEOBNKF;
					if (LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP != CS_0024_003C_003E8__locals16.levelTo)
					{
						gAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160022) + " " + CS_0024_003C_003E8__locals16.levelTo;
					}
				})?.Play();
			}
			else
			{
				GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(160012);
				ColorUtility.TryParseHtmlString("#F0AF14", out var color);
				GAPBBEOBNKF.color = color;
				AKMOFPMJPGL.fillAmount = 1f;
				AKMOFPMJPGL.color = color;
				MMPFNMCAKLE.gameObject.SetActive(value: false);
			}
			MMPFNMCAKLE.text = Singleton<AccountNetCmdHandler>.Instance.CDLNHBMDPCC() + "/" + Singleton<AccountNetCmdHandler>.Instance.CDLNHBMDPCC();
		}
		uint num4 = Singleton<AccountNetCmdHandler>.Instance.JCLDHKLLOGP((uint)num) + Singleton<AccountNetCmdHandler>.Instance.KNPHHFFGIBK;
		uint num5 = Singleton<AccountNetCmdHandler>.Instance.JCLDHKLLOGP((uint)CS_0024_003C_003E8__locals16.levelTo) + Singleton<AccountNetCmdHandler>.Instance.DDJPHFIBOCN();
		bool active = num5 - num4 != 0;
		OCLDPIBPKMO.gameObject.SetActive(active);
		JABPMAICNBA.gameObject.SetActive(IEJHBFEKIHD);
		ALECGJNLLNK.text = $"+{num5 - num4}";
	}

	public void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}
}
