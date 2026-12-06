using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BIOOKMLKION
{
	[CompilerGenerated]
	private sealed class LLMBFGKJJGB
	{
		public Action callback;

		public LLMBFGKJJGB()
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
			callback?.Invoke();
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton OILDCHDPIDF;

	public void PKBKGFGNFBL(string LOFOELMBDBM, Action JJKNCOLEFOO)
	{
		LLMBFGKJJGB CS_0024_003C_003E8__locals2 = new LLMBFGKJJGB();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		DCLHIBHKHKB.text = LOFOELMBDBM;
		ButtonEventTriggerListener.GMBACJEEACH(OILDCHDPIDF).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public BIOOKMLKION(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OILDCHDPIDF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WorldBossAvgItem");
	}
}
