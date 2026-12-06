using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IJDLBLINOOP
{
	[CompilerGenerated]
	private sealed class IGELOCNNGBG
	{
		public IJDLBLINOOP _003C_003E4__this;

		public int status;

		internal void INAPPDCHKJO(object o)
		{
			switch (status)
			{
			case 1:
				_003C_003E4__this.ECGHONOLNHH.SetInteger(JDPAIHJNFMI, 0);
				break;
			case 0:
				_003C_003E4__this.ECGHONOLNHH.SetInteger(JDPAIHJNFMI, 3);
				break;
			case 2:
				_003C_003E4__this.ECGHONOLNHH.SetInteger(JDPAIHJNFMI, 2);
				break;
			}
		}

		public IGELOCNNGBG()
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

		internal void EDEBPHAEPII(GameObject go)
		{
			uint num = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().FKMHEHCPOFH;
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260169), _003C_003E4__this.EHCCDIACLCB - num));
		}
	}

	private uint EHCCDIACLCB;

	private uint HHIGMHJBDFC;

	private static readonly int JDPAIHJNFMI = Animator.StringToHash("FinishState");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ECBBDDMKFKC;

	private Image HJJFKAAPBBD;

	private RectTransform GMJGMENDLDL;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private GFButton LGIJLGKEHGO;

	private Animator ECGHONOLNHH;

	private Image EGMJHKAAIDG;

	private RectTransform NEOFJDMIIBC;

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, uint CCFNJIAIHMB, uint DFGFMNFNGBF)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		EHCCDIACLCB = DFGFMNFNGBF;
		ECBBDDMKFKC.text = $"D{EHCCDIACLCB}";
		ALECGJNLLNK.text = CCFNJIAIHMB.ToString();
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(HHIGMHJBDFC);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(HHIGMHJBDFC);
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL);
	}

	public void IAAIFCMHKBI()
	{
		ECGHONOLNHH.SetInteger(JDPAIHJNFMI, 1);
	}

	public IJDLBLINOOP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public bool CINGBNDIAGE()
	{
		IGELOCNNGBG CS_0024_003C_003E8__locals9 = new IGELOCNNGBG();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = null;
		CS_0024_003C_003E8__locals9.status = Singleton<MKEEOCNKMMM>.Instance.GDOHMGNMPND(EHCCDIACLCB);
		if (CS_0024_003C_003E8__locals9.status == 0)
		{
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject go) =>
			{
				uint num = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().FKMHEHCPOFH;
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260169), CS_0024_003C_003E8__locals9._003C_003E4__this.EHCCDIACLCB - num));
			};
		}
		else
		{
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(HHIGMHJBDFC);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LGIJLGKEHGO.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			switch (CS_0024_003C_003E8__locals9.status)
			{
			case 1:
				CS_0024_003C_003E8__locals9._003C_003E4__this.ECGHONOLNHH.SetInteger(JDPAIHJNFMI, 0);
				break;
			case 0:
				CS_0024_003C_003E8__locals9._003C_003E4__this.ECGHONOLNHH.SetInteger(JDPAIHJNFMI, 3);
				break;
			case 2:
				CS_0024_003C_003E8__locals9._003C_003E4__this.ECGHONOLNHH.SetInteger(JDPAIHJNFMI, 2);
				break;
			}
		});
		return CS_0024_003C_003E8__locals9.status == 1;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ECBBDDMKFKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Day");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		ECGHONOLNHH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Root");
		EGMJHKAAIDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBg");
		NEOFJDMIIBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinished");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
