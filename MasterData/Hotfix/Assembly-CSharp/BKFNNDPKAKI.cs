using System;
using System.Runtime.CompilerServices;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BKFNNDPKAKI
{
	[CompilerGenerated]
	private sealed class KJACOLFNHCN
	{
		public Action<BKFNNDPKAKI> onClickProperty;

		public BKFNNDPKAKI _003C_003E4__this;

		public KJACOLFNHCN()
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

		internal void IONALCKIEOG(GameObject go)
		{
			onClickProperty?.Invoke(_003C_003E4__this);
		}
	}

	public int NJAPFKJDJBP;

	public int EGCOAJNHLFH;

	public bool LNHBGBEAHIP;

	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HBPPJDDEJNN(int NNHPNPALNBI)
	{
		EGCOAJNHLFH = NNHPNPALNBI;
	}

	public void AONJLCPNJDK(int DJNFPLOFLIE, Action<BKFNNDPKAKI> PEGKKIKHJPG)
	{
		NJAPFKJDJBP = DJNFPLOFLIE;
		DevelopProperty developProperty = (DevelopProperty)DJNFPLOFLIE;
		DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.ToString());
		PKBKGFGNFBL(PEGKKIKHJPG, dOJMNCEFIOO.JNBNDPLPCHO.EFBNCCHMFCE);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		LNHBGBEAHIP = AEGBDPPNNHC;
		KNLOEPNJDIK.SetBool(DKLDMOIJKBG, !AEGBDPPNNHC);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public BKFNNDPKAKI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(Action<BKFNNDPKAKI> PEGKKIKHJPG, string EFAOABPGIJN)
	{
		KJACOLFNHCN CS_0024_003C_003E8__locals4 = new KJACOLFNHCN();
		CS_0024_003C_003E8__locals4.onClickProperty = PEGKKIKHJPG;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		JLANDIPLNBF.text = EFAOABPGIJN;
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickProperty?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}
}
