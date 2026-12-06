using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BIGONOHMBCD : HNKNNPGHGEH
{
	[CompilerGenerated]
	private sealed class GDKIDPLOFKE
	{
		public BIGONOHMBCD _003C_003E4__this;

		public Action<HNKNNPGHGEH> ButtonClickedEvent;

		public GDKIDPLOFKE()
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

		internal void PDBCHIGAAGO(GameObject go)
		{
			if (_003C_003E4__this.AACOAIMFPIK)
			{
				ButtonClickedEvent(_003C_003E4__this);
			}
		}
	}

	private const int DMBNJDPGAMO = 5;

	private int JFDBEBMJNEE;

	private ELFHGMIKNKC CEOPMFMPOFL;

	private ELFHGMIKNKC KEMGAOCAMJI;

	public bool AACOAIMFPIK = true;

	private bool JGOFOKFGDKI;

	public Animator JODIKCJCEIP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IMBFNNABHPD;

	private RectTransform LLOEMEFLMHG;

	private RectTransform JKMGDONGBIE;

	private RectTransform EEGCJGNHCGF;

	private Text CNOPOEJOCCI;

	private Animator FGPOMJMPHFO;

	private void LHDHBHOFHDD()
	{
		if (JFDBEBMJNEE == 5)
		{
			FGPOMJMPHFO.SetBool("Special", value: true);
		}
		else
		{
			FGPOMJMPHFO.SetBool("Special", value: false);
		}
	}

	public void LPGHBBNLIFA(GLFIPHIGALL DMLAAAJAFLL, Action<HNKNNPGHGEH> NHDKOLJELPL)
	{
		GDKIDPLOFKE CS_0024_003C_003E8__locals5 = new GDKIDPLOFKE();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.ButtonClickedEvent = NHDKOLJELPL;
		AACOAIMFPIK = true;
		base.DMLAAAJAFLL = DMLAAAJAFLL;
		JFDBEBMJNEE = DMLAAAJAFLL.JEGNINLBILA;
		CNOPOEJOCCI.text = DMLAAAJAFLL.ODABMLGKIBL;
		MHCKECCEIAH.DCCGIKDBLPO(IMBFNNABHPD).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals5._003C_003E4__this.AACOAIMFPIK)
			{
				CS_0024_003C_003E8__locals5.ButtonClickedEvent(CS_0024_003C_003E8__locals5._003C_003E4__this);
			}
		};
		JODIKCJCEIP = FGPOMJMPHFO;
		FMLOJIJGJJI();
	}

	public void FMLOJIJGJJI()
	{
		if (JGOFOKFGDKI)
		{
			FGPOMJMPHFO.SetBool("Selected", value: true);
		}
		else
		{
			FGPOMJMPHFO.SetBool("Selected", value: false);
		}
		LHDHBHOFHDD();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IMBFNNABHPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AVG3DCafeTalkItem");
		LLOEMEFLMHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCheck");
		JKMGDONGBIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIconSpecial");
		EEGCJGNHCGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIconNormal");
		CNOPOEJOCCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextMeshProUGUI_Text_Talk");
		FGPOMJMPHFO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_AVG3DCafeTalkItem");
	}

	public void AKPGFBCHOBE()
	{
		if (FGPOMJMPHFO != null)
		{
			FGPOMJMPHFO.SetTrigger("FadeOut");
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE()
	{
		JGOFOKFGDKI = true;
	}

	public void MHEEICBDOEE()
	{
		JGOFOKFGDKI = false;
		if (CEOPMFMPOFL != null)
		{
			CEOPMFMPOFL.OFCHJEBIIKP();
			CEOPMFMPOFL = null;
		}
		if (KEMGAOCAMJI != null)
		{
			KEMGAOCAMJI.OFCHJEBIIKP();
			KEMGAOCAMJI = null;
		}
	}

	public BIGONOHMBCD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
