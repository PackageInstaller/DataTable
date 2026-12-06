using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class GIGAECNALGP : EHHFGOOMNOP, OLBBJDNKFEE
{
	[CompilerGenerated]
	private sealed class NANGOPJKPLH
	{
		public GIGAECNALGP _003C_003E4__this;

		public Action callBack;

		public NANGOPJKPLH()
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

		internal void NCEKAFMDNJC()
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
			DEPBDILMHEC.HMDOEMFCAOP lCHDHKPOFMB = new DEPBDILMHEC.HMDOEMFCAOP(_003C_003E4__this.NNOFDHGAFAH, _003C_003E4__this.CDGBJPIFIIN);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueSupplyDialog, lCHDHKPOFMB);
			callBack?.Invoke();
		}
	}

	public Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> CDGBJPIFIIN;

	private uint NNOFDHGAFAH;

	private IHJOEAPLMMI MIPIIJKHNGE;

	public string MCKNADGBMFK()
	{
		return MIPIIJKHNGE?.LGLDJOFFFJP.EFBNCCHMFCE;
	}

	public bool OKNHGMDIDIJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void DPPLMCHMJPC(Action LBMGENDDBAI)
	{
		NANGOPJKPLH CS_0024_003C_003E8__locals5 = new NANGOPJKPLH();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callBack = LBMGENDDBAI;
		PBHNNFLPLEH.DJGDMDGKJEC(GOPPCOKMIDN(), () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
			DEPBDILMHEC.HMDOEMFCAOP lCHDHKPOFMB = new DEPBDILMHEC.HMDOEMFCAOP(CS_0024_003C_003E8__locals5._003C_003E4__this.NNOFDHGAFAH, CS_0024_003C_003E8__locals5._003C_003E4__this.CDGBJPIFIIN);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueSupplyDialog, lCHDHKPOFMB);
			CS_0024_003C_003E8__locals5.callBack?.Invoke();
		});
	}

	public void PKBKGFGNFBL(uint LCOENBNFJBE, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
	{
		NNOFDHGAFAH = LCOENBNFJBE;
		CDGBJPIFIIN = MLMFBAEMDBM;
		FOJOOBLJPJM fOJOOBLJPJM = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(NNOFDHGAFAH);
		MIPIIJKHNGE = LKPKEOCIFAI.JNHKLDHNAKB.GetDataById(fOJOOBLJPJM.BLDJLHNKEBF);
	}

	public string EMBLPBIDCMJ()
	{
		return MIPIIJKHNGE?.FBOFDBNDMGM.EFBNCCHMFCE;
	}

	public bool GHDOACPKKLL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool ICMHBKMAGJK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint KNEHOELGBIH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public Sprite PECCFNKAMBA()
	{
		return APCFNMEIDEM.LGJEJJEGPKH(MIPIIJKHNGE?.PKINGNJCLPE);
	}

	public GIGAECNALGP()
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

	public uint GOPPCOKMIDN()
	{
		return NNOFDHGAFAH;
	}
}
