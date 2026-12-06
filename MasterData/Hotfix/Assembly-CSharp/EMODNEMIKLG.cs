using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class EMODNEMIKLG : EHHFGOOMNOP, OLBBJDNKFEE
{
	[CompilerGenerated]
	private sealed class AADCJEHOEMM
	{
		public EMODNEMIKLG _003C_003E4__this;

		public Action callBack;

		internal void NCEKAFMDNJC()
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
			if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.OCEIDFIFGFO())
			{
				NNPLDPNPILP.PHKBFOHANIE lCHDHKPOFMB = new NNPLDPNPILP.PHKBFOHANIE(_003C_003E4__this.OMLLHNECHED, _003C_003E4__this.CDGBJPIFIIN);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueGainGunDialog, lCHDHKPOFMB);
			}
			callBack?.Invoke();
		}

		public AADCJEHOEMM()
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

	private Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> CDGBJPIFIIN;

	[CompilerGenerated]
	private uint NHBGEHGGCPB__BackingField;

	private FOJOOBLJPJM KAEDFOJDAAA;

	private uint OMLLHNECHED
	{
		[CompilerGenerated]
		get
		{
			return NHBGEHGGCPB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NHBGEHGGCPB__BackingField = value;
		}
	}

	public uint KNEHOELGBIH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public string HMIHOEBELPI()
	{
		return "// TODO 前往";
	}

	private CFOALKFCDOE MNCFDPEFDDL()
	{
		KAEDFOJDAAA = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(OMLLHNECHED);
		return LKPKEOCIFAI.GGMBEKGGCBF.GetDataById(KAEDFOJDAAA.BLDJLHNKEBF);
	}

	public void DPPLMCHMJPC(Action LBMGENDDBAI)
	{
		AADCJEHOEMM CS_0024_003C_003E8__locals5 = new AADCJEHOEMM();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callBack = LBMGENDDBAI;
		PBHNNFLPLEH.DJGDMDGKJEC(GOPPCOKMIDN(), () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
			if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.OCEIDFIFGFO())
			{
				NNPLDPNPILP.PHKBFOHANIE lCHDHKPOFMB = new NNPLDPNPILP.PHKBFOHANIE(CS_0024_003C_003E8__locals5._003C_003E4__this.OMLLHNECHED, CS_0024_003C_003E8__locals5._003C_003E4__this.CDGBJPIFIIN);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueGainGunDialog, lCHDHKPOFMB);
			}
			CS_0024_003C_003E8__locals5.callBack?.Invoke();
		});
	}

	public Sprite PECCFNKAMBA()
	{
		return APCFNMEIDEM.LGJEJJEGPKH(MNCFDPEFDDL().HNKMHNBCDNL);
	}

	public EMODNEMIKLG()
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

	public bool BFGJBPLOIDP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint GOPPCOKMIDN()
	{
		return OMLLHNECHED;
	}

	public bool GHDOACPKKLL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool OKNHGMDIDIJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(uint LCOENBNFJBE, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
	{
		CDGBJPIFIIN = MLMFBAEMDBM;
		OMLLHNECHED = LCOENBNFJBE;
	}

	public string MCKNADGBMFK()
	{
		return MNCFDPEFDDL().GHKKGEDFKME.EFBNCCHMFCE;
	}

	public bool ICMHBKMAGJK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public string EMBLPBIDCMJ()
	{
		return MNCFDPEFDDL().KLFHNMGMEOB.EFBNCCHMFCE;
	}
}
