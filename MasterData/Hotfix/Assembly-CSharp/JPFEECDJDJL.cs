using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JPFEECDJDJL
{
	[CompilerGenerated]
	private sealed class EOMCICODMKC
	{
		public Action callback;

		public EOMCICODMKC()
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

		internal void OJNOIAKLBJE(GameObject go)
		{
			callback?.Invoke();
		}
	}

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public GFButton PPGIDOPHEHB;

	public Text IICAKEOGOCF;

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void MEAOEOJLCGL(bool JGOFOKFGDKI)
	{
		PPGIDOPHEHB.interactable = !JGOFOKFGDKI;
	}

	public void CENEDPOFGON(bool IDJOLHPECMD)
	{
		PPGIDOPHEHB.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void BGNJBNKOFKF(string MLIFPOFBLAD)
	{
		IICAKEOGOCF.text = MLIFPOFBLAD;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PPGIDOPHEHB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComChrUAVSkillInfoItem");
		IICAKEOGOCF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UAVSkillItemName");
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		EOMCICODMKC CS_0024_003C_003E8__locals2 = new EOMCICODMKC();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		ButtonEventTriggerListener.GMBACJEEACH(PPGIDOPHEHB).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public JPFEECDJDJL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
