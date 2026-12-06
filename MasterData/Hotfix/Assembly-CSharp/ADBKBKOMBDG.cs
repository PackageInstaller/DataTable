using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADBKBKOMBDG
{
	[CompilerGenerated]
	private sealed class MCCJNIAEELE
	{
		public Action<int, ADBKBKOMBDG> onClickDropDownItem;

		public ADBKBKOMBDG _003C_003E4__this;

		internal void IONALCKIEOG()
		{
			onClickDropDownItem?.Invoke(_003C_003E4__this.JFDBEBMJNEE, _003C_003E4__this);
		}

		public MCCJNIAEELE()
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

	private int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton MOFGNPAJNCF;

	public void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
		MOFGNPAJNCF.interactable = LIGNLLAANKI;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MOFGNPAJNCF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ControlRoomLvIncomeDropdownItem");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int LMOJOLOLOCJ, Action<int, ADBKBKOMBDG> GFCKGDCLMME)
	{
		MCCJNIAEELE CS_0024_003C_003E8__locals5 = new MCCJNIAEELE();
		CS_0024_003C_003E8__locals5.onClickDropDownItem = GFCKGDCLMME;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		JFDBEBMJNEE = LMOJOLOLOCJ;
		MOFGNPAJNCF.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals5.onClickDropDownItem?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this.JFDBEBMJNEE, CS_0024_003C_003E8__locals5._003C_003E4__this);
		});
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC((LMOJOLOLOCJ + 1 == Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE) ? 400076 : 400055, LMOJOLOLOCJ + 1);
	}

	public ADBKBKOMBDG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}
}
