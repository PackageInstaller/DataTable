using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OEPIBGIAAEA
{
	[CompilerGenerated]
	private sealed class MOMBBPNPNAI
	{
		public OEPIBGIAAEA _003C_003E4__this;

		public int passCount;

		public int index;

		internal void IONALCKIEOG(object o)
		{
			_003C_003E4__this.FKJKFBPPJIG.SetBool("Bool", passCount > index);
		}

		public MOMBBPNPNAI()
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

	private ELFHGMIKNKC LHOHBODNCDL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform CDCHLLMNFCA;

	private RectTransform FCFKIEDLDIB;

	private RectTransform PMMCDBDMJBB;

	private Text ALECGJNLLNK;

	private RectTransform OAJGGADPEJC;

	private Image PFDGNLCEPMH;

	private Animator FKJKFBPPJIG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CDCHLLMNFCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn");
		FCFKIEDLDIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn1");
		PMMCDBDMJBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		OAJGGADPEJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg");
		PFDGNLCEPMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Complete");
		FKJKFBPPJIG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ActivityTourSettlementItem");
	}

	public OEPIBGIAAEA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
		}
	}

	public void PKBKGFGNFBL(uint CFPDINLKEEA, int GHJAHODGNNL, int JFDBEBMJNEE, int EJJEPHEEBAG = 0)
	{
		MOMBBPNPNAI CS_0024_003C_003E8__locals11 = new MOMBBPNPNAI();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.passCount = GHJAHODGNNL;
		CS_0024_003C_003E8__locals11.index = JFDBEBMJNEE;
		ALECGJNLLNK.text = CFPDINLKEEA.ToString();
		if (EJJEPHEEBAG > 0)
		{
			LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(EJJEPHEEBAG, (object o) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.FKJKFBPPJIG.SetBool("Bool", CS_0024_003C_003E8__locals11.passCount > CS_0024_003C_003E8__locals11.index);
			});
		}
		else
		{
			FKJKFBPPJIG.SetBool("Bool", CS_0024_003C_003E8__locals11.passCount > CS_0024_003C_003E8__locals11.index);
		}
		CDCHLLMNFCA.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals11.index >= 0);
		FCFKIEDLDIB.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals11.index >= 1);
		PMMCDBDMJBB.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals11.index >= 2);
	}
}
