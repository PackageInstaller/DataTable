using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFIPPPDGMPG
{
	[CompilerGenerated]
	private sealed class FAMLEKFMPHB
	{
		public Action callback;

		internal void IONALCKIEOG(GameObject go)
		{
			callback?.Invoke();
		}

		public FAMLEKFMPHB()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HOCBFALEKIO;

	private Button MKFMPMFFOLA;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public KFIPPPDGMPG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int KFHKDLHKMLC, Action JJKNCOLEFOO)
	{
		FAMLEKFMPHB CS_0024_003C_003E8__locals2 = new FAMLEKFMPHB();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		MKFMPMFFOLA.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
	}
}
