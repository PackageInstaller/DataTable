using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKDHPLIKIFL
{
	[CompilerGenerated]
	private sealed class EILMABLDNIL
	{
		public Action<uint> callback;

		public OLHHEFFNOKP missionConfig;

		internal void IONALCKIEOG(GameObject o)
		{
			callback?.Invoke(missionConfig?.INBEPFFJIJG ?? 0);
		}

		public EILMABLDNIL()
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

		internal void AHJGIHDPLNG(GameObject o)
		{
			callback?.Invoke(0u);
		}
	}

	private OLHHEFFNOKP BLFOEJILJML;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text KOBADADHFOC;

	private GFButton PPPEAFBKMEO;

	private GFButton IJFALGHGGGP;

	private RectTransform MNDCCHCDIHG;

	private RectTransform AEHEPLGDFKJ;

	public void PKBKGFGNFBL(OLHHEFFNOKP DBIGHIHFLLL, Action<uint> JJKNCOLEFOO)
	{
		EILMABLDNIL CS_0024_003C_003E8__locals7 = new EILMABLDNIL();
		CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals7.missionConfig = DBIGHIHFLLL;
		BLFOEJILJML = CS_0024_003C_003E8__locals7.missionConfig;
		bool flag = BLFOEJILJML == null;
		if (CS_0024_003C_003E8__locals7.missionConfig != null)
		{
			DCLHIBHKHKB.IADCEMBKBHK(BLFOEJILJML.INBEPFFJIJG.ToString());
			KOBADADHFOC.IADCEMBKBHK(BLFOEJILJML.INBEPFFJIJG.ToString());
		}
		else
		{
			DCLHIBHKHKB.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597152));
			KOBADADHFOC.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597152));
		}
		MNDCCHCDIHG.KJKHOEOBEPE(!flag);
		AEHEPLGDFKJ.KJKHOEOBEPE(flag);
		ButtonEventTriggerListener.GMBACJEEACH(PPPEAFBKMEO).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals7.callback?.Invoke(CS_0024_003C_003E8__locals7.missionConfig?.INBEPFFJIJG ?? 0);
		};
		ButtonEventTriggerListener.GMBACJEEACH(IJFALGHGGGP).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals7.callback?.Invoke(0u);
		};
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		PPPEAFBKMEO.interactable = !JGOFOKFGDKI;
		IJFALGHGGGP.interactable = !JGOFOKFGDKI;
	}

	public uint LNACOANGAAM()
	{
		return BLFOEJILJML?.INBEPFFJIJG ?? 0;
	}

	public EKDHPLIKIFL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KOBADADHFOC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumRight");
		PPPEAFBKMEO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnNormal");
		IJFALGHGGGP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnMore");
		MNDCCHCDIHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnNormal");
		AEHEPLGDFKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnMore");
	}
}
