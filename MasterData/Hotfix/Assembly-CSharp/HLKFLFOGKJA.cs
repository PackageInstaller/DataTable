using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLKFLFOGKJA
{
	[CompilerGenerated]
	private sealed class MHOJGDCNOMA
	{
		public Action callback;

		internal void IONALCKIEOG(GameObject go)
		{
			callback?.Invoke();
		}

		public MHOJGDCNOMA()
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
	private sealed class OGEKDLENLAK
	{
		public Action<PJOKPBJCEIJ.NEKNMNMDMGF> callback;

		public HLKFLFOGKJA _003C_003E4__this;

		internal void LGDMDGOEGFB(GameObject go)
		{
			callback?.Invoke(_003C_003E4__this.BAHMLNBGDEE);
		}

		public OGEKDLENLAK()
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

	public PJOKPBJCEIJ.NEKNMNMDMGF BAHMLNBGDEE;

	public uint BIHGBDDFFIH;

	public GlobalTab GDLKJFPIGPK;

	public bool OLNJLCGMCGL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton JLJLPHODLMM;

	private Animator ONHPFNJHMBJ;

	private RectTransform HCCCMKBBEIF;

	public void BIPHEMFGAFD(PJOKPBJCEIJ.NEKNMNMDMGF BAHMLNBGDEE, Action<PJOKPBJCEIJ.NEKNMNMDMGF> JJKNCOLEFOO)
	{
		OGEKDLENLAK CS_0024_003C_003E8__locals4 = new OGEKDLENLAK();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.BAHMLNBGDEE = BAHMLNBGDEE;
		OFANEEEBAND dataById = LKPKEOCIFAI.PPCDBNFINAM.GetDataById((uint)this.BAHMLNBGDEE);
		BIHGBDDFFIH = dataById.AKJFLNJEBCF;
		GDLKJFPIGPK = IIOABMACGMK.gameObject.GGIKAPJFCNL<GlobalTab>();
		GDLKJFPIGPK.LMHPHFOAOAJ(dataById.CCPAKCDCOGK, dataById.AKJFLNJEBCF);
		MHCKECCEIAH.DCCGIKDBLPO(JLJLPHODLMM).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this.BAHMLNBGDEE);
		};
		string text = "";
		if (this.BAHMLNBGDEE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
		{
			text = HOMJKCMHFCE.OEFJKLGKDEC(160001);
		}
		else if (this.BAHMLNBGDEE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel)
		{
			text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		else if (this.BAHMLNBGDEE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel)
		{
			text = HOMJKCMHFCE.OEFJKLGKDEC(160002);
		}
		DCLHIBHKHKB.text = text;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLJLPHODLMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrBarrackTopBarItemV3");
		ONHPFNJHMBJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrBarrackTopBarItemV3");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public void PKBKGFGNFBL(string OBGCHNBPGJP, Action JJKNCOLEFOO)
	{
		MHOJGDCNOMA CS_0024_003C_003E8__locals2 = new MHOJGDCNOMA();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		DCLHIBHKHKB.text = OBGCHNBPGJP;
		MHCKECCEIAH.DCCGIKDBLPO(JLJLPHODLMM).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public HLKFLFOGKJA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		ONHPFNJHMBJ.SetBool("Unlock", !OLNJLCGMCGL);
	}

	public void MAIFJPCNBGP(bool DOPNDNCHIAB)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(DOPNDNCHIAB);
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(DOPNDNCHIAB);
	}

	public void NKKEJDKGIKJ(bool DOPNDNCHIAB)
	{
		JLJLPHODLMM.interactable = !DOPNDNCHIAB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MKODDEKHALE()
	{
		if (BIHGBDDFFIH == 0)
		{
			OLNJLCGMCGL = false;
		}
		else
		{
			OLNJLCGMCGL = !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(BIHGBDDFFIH);
		}
		NEKENOLFAJM(OLNJLCGMCGL);
	}

	public GlobalTab BNMGLCDJFAD()
	{
		return GDLKJFPIGPK;
	}

	public void CPAPOBALMFM(bool OKOFJJMGFKA)
	{
		ONHPFNJHMBJ.SetBool("SwitchMask", OKOFJJMGFKA);
	}
}
