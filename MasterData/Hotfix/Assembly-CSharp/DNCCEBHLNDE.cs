using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using ProtoCsmsg;
using UnityEngine;

public class DNCCEBHLNDE : EHHFGOOMNOP, OLBBJDNKFEE
{
	[CompilerGenerated]
	private sealed class DNDGOALFOGC
	{
		public DNCCEBHLNDE _003C_003E4__this;

		public Action callBack;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void NCEKAFMDNJC()
		{
			if (_003C_003E4__this.ICMHBKMAGJK())
			{
				PBHNNFLPLEH.EMKKHHABPON(_003C_003E4__this.GOPPCOKMIDN(), 0u, 0u, (int code) =>
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
					callBack?.Invoke();
				});
				return;
			}
			uint num = _003C_003E4__this.KNEHOELGBIH();
			StageOther fAGMGGJEEDO = new StageOther
			{
				Rouge = new JGLLMKIEDFI
				{
					FJBHLDKGPEO = _003C_003E4__this.OMLLHNECHED,
					PFINJNBFBFG = IHNMOEOLPGL.BBMMCEIGDCP
				}
			};
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
			Singleton<FBMILMFLJFI>.Instance.APNKHONCMLM(dataById, fAGMGGJEEDO);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
			callBack?.Invoke();
		}

		internal void JKGKIHEGNIE(int code)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
			callBack?.Invoke();
		}

		public DNDGOALFOGC()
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
	private uint NHBGEHGGCPB__BackingField;

	public uint OMLLHNECHED
	{
		[CompilerGenerated]
		get
		{
			return NHBGEHGGCPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHBGEHGGCPB__BackingField = value;
		}
	}

	public bool BFGJBPLOIDP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(uint LCOENBNFJBE, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
	{
		OMLLHNECHED = LCOENBNFJBE;
	}

	public string FDEKOEECKGB()
	{
		return string.Empty;
	}

	public bool BENOKBDINNH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool ICMHBKMAGJK()
	{
		int num = PBHNNFLPLEH.GMBACJEEACH().LAIHDHEFKDE(HJMIAMGAJAI.SkipBattle);
		FONLMAPHPMB fONLMAPHPMB = (FONLMAPHPMB)PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(GOPPCOKMIDN()).IHAAMANEKNM;
		if (num > 0)
		{
			return fONLMAPHPMB == FONLMAPHPMB.NormalBattle;
		}
		return false;
	}

	public uint KNEHOELGBIH()
	{
		return PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.AAOBJIJKHDH(OMLLHNECHED).IHCHOJFOAAJ;
	}

	public bool IGEOKNILOCF()
	{
		return true;
	}

	public Sprite PECCFNKAMBA()
	{
		return APCFNMEIDEM.JHNAGPKCIKA(LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(KNEHOELGBIH()).HNKMHNBCDNL);
	}

	public string EMBLPBIDCMJ()
	{
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(KNEHOELGBIH()).LOFOELMBDBM.EFBNCCHMFCE;
	}

	public bool GHDOACPKKLL()
	{
		return true;
	}

	public void BBHGCOOAMNI()
	{
	}

	public string MCKNADGBMFK()
	{
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(KNEHOELGBIH()).NBJGJHLOPNJ.EFBNCCHMFCE;
	}

	public DNCCEBHLNDE()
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
		return OMLLHNECHED;
	}

	public bool OKNHGMDIDIJ()
	{
		return true;
	}

	public void DPPLMCHMJPC(Action LBMGENDDBAI)
	{
		DNDGOALFOGC CS_0024_003C_003E8__locals8 = new DNDGOALFOGC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callBack = LBMGENDDBAI;
		PBHNNFLPLEH.DJGDMDGKJEC(GOPPCOKMIDN(), () =>
		{
			if (CS_0024_003C_003E8__locals8._003C_003E4__this.ICMHBKMAGJK())
			{
				PBHNNFLPLEH.EMKKHHABPON(CS_0024_003C_003E8__locals8._003C_003E4__this.GOPPCOKMIDN(), 0u, 0u, (int code) =>
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
					CS_0024_003C_003E8__locals8.callBack?.Invoke();
				});
			}
			else
			{
				uint num = CS_0024_003C_003E8__locals8._003C_003E4__this.KNEHOELGBIH();
				StageOther fAGMGGJEEDO = new StageOther
				{
					Rouge = new JGLLMKIEDFI
					{
						FJBHLDKGPEO = CS_0024_003C_003E8__locals8._003C_003E4__this.OMLLHNECHED,
						PFINJNBFBFG = IHNMOEOLPGL.BBMMCEIGDCP
					}
				};
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
				Singleton<FBMILMFLJFI>.Instance.APNKHONCMLM(dataById, fAGMGGJEEDO);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
				CS_0024_003C_003E8__locals8.callBack?.Invoke();
			}
		});
	}
}
