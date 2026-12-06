using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NKEGEHHIOEJ
{
	[CompilerGenerated]
	private sealed class BLKIOOOELEP
	{
		public Action<int> onClickCallback;

		public int tabIndex;

		public BLKIOOOELEP()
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

		internal void HLOIMHKOPGC(GameObject go)
		{
			onClickCallback?.Invoke(tabIndex);
		}
	}

	private bool IDJJIEEHNJA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton KAEHJIBBPFH;

	private Animation AJCMDGKEKPN;

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public void NKKEJDKGIKJ(bool AEGBDPPNNHC)
	{
		IDJJIEEHNJA = AEGBDPPNNHC;
		KAEHJIBBPFH.interactable = !AEGBDPPNNHC;
	}

	public NKEGEHHIOEJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void CBNHIAGIGNK()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(AJCMDGKEKPN, JLDANEKNAAH: false);
	}

	public bool LNHBGBEAHIP()
	{
		return IDJJIEEHNJA;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CMPLKKELDNI()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(AJCMDGKEKPN, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(AJCMDGKEKPN, LNHBGBEAHIP());
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KAEHJIBBPFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrRecommendLeftTabItem");
		AJCMDGKEKPN = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_PS_Sel_Tips");
	}

	public void BAHDPAGAJBN(int OFIODIIEEBC, Action<int> DALNIJFAHFB)
	{
		BLKIOOOELEP CS_0024_003C_003E8__locals4 = new BLKIOOOELEP();
		CS_0024_003C_003E8__locals4.onClickCallback = DALNIJFAHFB;
		CS_0024_003C_003E8__locals4.tabIndex = OFIODIIEEBC;
		MHCKECCEIAH.DCCGIKDBLPO(KAEHJIBBPFH).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickCallback?.Invoke(CS_0024_003C_003E8__locals4.tabIndex);
		};
	}
}
