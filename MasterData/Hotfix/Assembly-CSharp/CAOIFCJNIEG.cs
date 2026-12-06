using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CAOIFCJNIEG
{
	[CompilerGenerated]
	private sealed class DFAJAMKMMKG
	{
		public Action<int> callBack;

		public CAOIFCJNIEG _003C_003E4__this;

		internal void OAGCEJPAIEC(GameObject o)
		{
			callBack?.Invoke(_003C_003E4__this.OGDJMLEPNMA);
		}

		public DFAJAMKMMKG()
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

	public const string EFCGHPECCKN = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Buy";

	public const string LCHGGJGKHFH = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Sell";

	public const string OGMIGJIKBAO = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Compose";

	public const string JPJAJBIKPEC = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Decompose";

	public const string FEFDDGLBCPK = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Repair";

	private int OGDJMLEPNMA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LJIEIMLOPEI;

	private Text DCLHIBHKHKB;

	private RectTransform HCCCMKBBEIF;

	private Image GCLAMIDCKEG;

	public void MHCBHMHCEJC(int OGDJMLEPNMA, string LOFOELMBDBM, string PNGCMDKCJHK)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		this.OGDJMLEPNMA = OGDJMLEPNMA;
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(PNGCMDKCJHK));
	}

	public void LIECKMJFODD(bool FMDHHEJLPML)
	{
		HCCCMKBBEIF.parent.EJIOKCJNFOL(FMDHHEJLPML);
	}

	public CAOIFCJNIEG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LJIEIMLOPEI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESPlayerDetailsTabItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IGKHADHCEDD(Action<int> LBMGENDDBAI)
	{
		DFAJAMKMMKG CS_0024_003C_003E8__locals4 = new DFAJAMKMMKG();
		CS_0024_003C_003E8__locals4.callBack = LBMGENDDBAI;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		MHCKECCEIAH.DCCGIKDBLPO(LJIEIMLOPEI).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals4.callBack?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this.OGDJMLEPNMA);
		};
	}

	public void GHFBIPNAGJM(bool FMDHHEJLPML)
	{
		LJIEIMLOPEI.interactable = FMDHHEJLPML;
	}
}
