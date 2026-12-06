using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PILPKCJKOIJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NBGBLNJCFAK
	{
		public int LJIKGLFJAPD;

		public int LCHJEDDDPLP;

		public Action JJKNCOLEFOO;

		public NBGBLNJCFAK(int HJIHGBLLBPD, int ECOGGIEJBFB, Action LCFOKDFLPPJ)
		{
			LJIKGLFJAPD = HJIHGBLLBPD;
			LCHJEDDDPLP = ECOGGIEJBFB;
			JJKNCOLEFOO = LCFOKDFLPPJ;
		}
	}

	[CompilerGenerated]
	private sealed class CDOBMBJOIED
	{
		public PILPKCJKOIJ _003C_003E4__this;

		public NBGBLNJCFAK data;

		internal void LOLAHEANDMD(GameObject go)
		{
			_003C_003E4__this.OBBAHOMKLNP();
		}

		public CDOBMBJOIED()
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

		internal void LCKOOIGPJKJ(GameObject go)
		{
			_003C_003E4__this.OBBAHOMKLNP();
		}

		internal void KOHEGLBKOPG(GameObject go)
		{
			data.JJKNCOLEFOO();
		}

		internal void CGAPBANLOCM(GameObject go)
		{
			_003C_003E4__this.OBBAHOMKLNP();
		}
	}

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Button DFKHKPJCBEP;

	private Button HLBCLDBCECP;

	private Button GDAFPBPJKPG;

	private Button EKLHLCICAGO;

	private Text EGGFMCMCMOK;

	private Text POPIFNGOECP;

	private Text GOHJPBOLDLE;

	private Text ACPPMGFLBLN;

	private Text FCGDPIJJKOP;

	private RectTransform AAGOIKDABAJ;

	private RectTransform JIJNNEPIJFA;

	protected override void FALCDMCOLAO()
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0009: Stack underflow*/ == ((object[])/*Error near IL_0004: Stack underflow*/)[(short)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Unknown opcode: 0x77*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		POPIFNGOECP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeFreeNum");
		GOHJPBOLDLE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AfterFreeNum");
		ACPPMGFLBLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforePaidNum");
		FCGDPIJJKOP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AfterPaidNum");
		AAGOIKDABAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Free");
		JIJNNEPIJFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Paid");
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		CDOBMBJOIED CS_0024_003C_003E8__locals18 = new CDOBMBJOIED();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if ((CS_0024_003C_003E8__locals18.data = MMCIMBBDCPD.CEGOMBCLFEM as NBGBLNJCFAK) == null)
		{
			Debug.LogError("UIJapanCreditConsumeDialogParam is null");
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals18.data.LCHJEDDDPLP);
		int num = BNGMAKOMKFF.DLJHOOHKDDC;
		int num2 = BNGMAKOMKFF.NGDOPHJFNLO;
		EGGFMCMCMOK.text = HOMJKCMHFCE.CEKDGPMKOLP(106052, CS_0024_003C_003E8__locals18.data.LJIKGLFJAPD + JPKBLHJDOAI.MEKONCAOKFG(oIJFLKHENML.LOFOELMBDBM));
		if (CS_0024_003C_003E8__locals18.data.LCHJEDDDPLP == IBFNELNNCPO.CreditFree.GetHashCode())
		{
			POPIFNGOECP.text = num.ToString();
			GOHJPBOLDLE.text = ((CS_0024_003C_003E8__locals18.data.LJIKGLFJAPD <= num) ? (num - CS_0024_003C_003E8__locals18.data.LJIKGLFJAPD) : 0).ToString();
			ACPPMGFLBLN.text = num2.ToString();
			FCGDPIJJKOP.text = ((CS_0024_003C_003E8__locals18.data.LJIKGLFJAPD > num) ? (num + num2 - CS_0024_003C_003E8__locals18.data.LJIKGLFJAPD) : num2).ToString();
		}
		else if (CS_0024_003C_003E8__locals18.data.LCHJEDDDPLP == IBFNELNNCPO.CreditPay.GetHashCode())
		{
			POPIFNGOECP.text = num.ToString();
			GOHJPBOLDLE.text = num.ToString();
			ACPPMGFLBLN.text = num2.ToString();
			FCGDPIJJKOP.text = (num2 - CS_0024_003C_003E8__locals18.data.LJIKGLFJAPD).ToString();
		}
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.OBBAHOMKLNP();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.OBBAHOMKLNP();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals18.data.JJKNCOLEFOO();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.OBBAHOMKLNP();
		};
		AAGOIKDABAJ.KJKHOEOBEPE(CS_0024_003C_003E8__locals18.data.LCHJEDDDPLP == IBFNELNNCPO.CreditFree.GetHashCode() && num != 0);
		JIJNNEPIJFA.KJKHOEOBEPE(CS_0024_003C_003E8__locals18.data.LCHJEDDDPLP == IBFNELNNCPO.CreditPay.GetHashCode() || CS_0024_003C_003E8__locals18.data.LJIKGLFJAPD > num);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
	}

	public PILPKCJKOIJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
