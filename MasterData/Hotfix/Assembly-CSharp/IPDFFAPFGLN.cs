using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IPDFFAPFGLN
{
	[CompilerGenerated]
	private sealed class HNKKCFFLJIP
	{
		public Action<GameObject> buttonAction;

		public HNKKCFFLJIP()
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

		internal void JGMENLLIEPM(GameObject go)
		{
			buttonAction?.Invoke(go);
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton LMPKOKEOFHB;

	private Animator COHNPMOFCIE;

	public GFButton KGMKBBCKJJO => LMPKOKEOFHB;

	public Animator FGDIJHACOLO => COHNPMOFCIE;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LMPKOKEOFHB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SettlementStatisticsTabItem");
		COHNPMOFCIE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_SettlementStatisticsTabItem");
	}

	public void LNOLELKHBPE(Action<GameObject> MKDIJGDAPFM)
	{
		HNKKCFFLJIP CS_0024_003C_003E8__locals2 = new HNKKCFFLJIP();
		CS_0024_003C_003E8__locals2.buttonAction = MKDIJGDAPFM;
		MHCKECCEIAH.DCCGIKDBLPO(LMPKOKEOFHB).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.buttonAction?.Invoke(go);
		};
	}

	public IPDFFAPFGLN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LIFGEAPPCNK(bool NGADOECMJMP)
	{
		KGMKBBCKJJO.interactable = !NGADOECMJMP;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
