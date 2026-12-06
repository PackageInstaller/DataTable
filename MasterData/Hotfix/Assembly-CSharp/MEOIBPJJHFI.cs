using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEOIBPJJHFI
{
	[CompilerGenerated]
	private sealed class COHAKPFIDCP
	{
		public Action onClick;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick();
		}

		public COHAKPFIDCP()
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
	private sealed class BCHINNAJGBE
	{
		public MEOIBPJJHFI _003C_003E4__this;

		public bool isLocked;

		internal void IFDDGDOLBOG(object o)
		{
			_003C_003E4__this.EOGJENKEHBF = null;
			if (_003C_003E4__this.BDOHHLOOFPP != null)
			{
				_003C_003E4__this.BDOHHLOOFPP.SetBool("Switch", isLocked);
			}
		}

		public BCHINNAJGBE()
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

	private AJKNCHEJGEA EOGJENKEHBF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private GFButton GNKCLEGAMKL;

	private RectTransform CFCEFBJPPAE;

	private Image MFKJAPBBBAB;

	private Text HFNPHAELKID;

	private Animator BDOHHLOOFPP;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GNKCLEGAMKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		CFCEFBJPPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Exclusive");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public void MHEEICBDOEE()
	{
		OIKKNBBHFOH();
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA, bool JMMGMPFNAPJ, Action FAPMMFAGJFE = null)
	{
		COHAKPFIDCP CS_0024_003C_003E8__locals4 = new COHAKPFIDCP();
		CS_0024_003C_003E8__locals4.onClick = FAPMMFAGJFE;
		CFCEFBJPPAE.KJKHOEOBEPE(JMMGMPFNAPJ);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		if (dataById == null || KOKKEMABOMA == 0)
		{
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			MFKJAPBBBAB.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (HFNPHAELKID != null)
			{
				HFNPHAELKID.text = string.Empty;
			}
		}
		else
		{
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
			MFKJAPBBBAB.KJKHOEOBEPE(JLDANEKNAAH: true);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.IHCHOJFOAAJ);
			MFKJAPBBBAB.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById.LLHOLOLDGHL);
			if (HFNPHAELKID != null)
			{
				HFNPHAELKID.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}
		if (GNKCLEGAMKL != null)
		{
			GNKCLEGAMKL.interactable = CS_0024_003C_003E8__locals4.onClick != null;
			if (CS_0024_003C_003E8__locals4.onClick != null)
			{
				MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
				{
					CS_0024_003C_003E8__locals4.onClick();
				};
			}
		}
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetBool("Bool", JMMGMPFNAPJ);
		}
	}

	public MEOIBPJJHFI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void ILNKJDLPCLL(bool MDGMOALONOI)
	{
		BCHINNAJGBE CS_0024_003C_003E8__locals6 = new BCHINNAJGBE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.isLocked = MDGMOALONOI;
		OIKKNBBHFOH();
		EOGJENKEHBF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.EOGJENKEHBF = null;
			if (CS_0024_003C_003E8__locals6._003C_003E4__this.BDOHHLOOFPP != null)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.BDOHHLOOFPP.SetBool("Switch", CS_0024_003C_003E8__locals6.isLocked);
			}
		});
	}

	private void OIKKNBBHFOH()
	{
		if (EOGJENKEHBF != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(EOGJENKEHBF);
			EOGJENKEHBF = null;
		}
	}
}
