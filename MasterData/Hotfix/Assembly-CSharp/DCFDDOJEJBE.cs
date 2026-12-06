using System;
using System.Runtime.CompilerServices;

internal sealed class DCFDDOJEJBE : ELGJDFCJHKF
{
	[CompilerGenerated]
	private sealed class JBKJIOLNELH
	{
		public DCFDDOJEJBE _003C_003E4__this;

		public Action<LIJGIKEGEAI> onCompleted;

		public Action<LIJGIKEGEAI> completion;

		public JBKJIOLNELH()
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

		internal void POHHKIDBKEG(LIJGIKEGEAI result)
		{
			if (_003C_003E4__this.IDFFLHOHCEG)
			{
				if (!result.EEMCNDPHLCJ)
				{
					_003C_003E4__this.JCHMDFLIJAF.IBEHAMAGNMP(LIMFKCHNNFL.JIGEFNHJBBE(result.IGECGDACECE, result.GGJJMCMGOBO));
				}
				onCompleted?.Invoke(result);
			}
		}

		internal void NGCHOINDIFM(AJJHPCKPHJO confirmedInput)
		{
			_003C_003E4__this.LHJDDNLJJGM(confirmedInput, completion);
		}
	}

	[CompilerGenerated]
	private sealed class MPNBIAJNLGM
	{
		public MOEPLBFLHLF effectContext;

		public DCFDDOJEJBE _003C_003E4__this;

		public EFCOCGGDIFI proxy;

		public KMFPCHDNGGL pendingAction;

		public bool pendingStarted;

		public bool logDrag;

		public bool terminalObserved;

		public AJJHPCKPHJO input;

		public Action<LIJGIKEGEAI> completion;

		internal void HNOFECJMAPI(PJDONNPMDHF outcome)
		{
			if (logDrag)
			{
				BBPAEBCFJHG.CDJBPCBDBGM(outcome.MKFKIGOPDGB.ToString(), $"sessionId={outcome.FELIKKDCHBJ} " + $"物品uid={outcome.BHHGAOODPKH.BPALELNKPLE.FJLPDJOIEAI} 结果码={outcome.KFBBKDNAHNC}");
			}
			if (outcome.KOLKCOJPDDG)
			{
				terminalObserved = true;
				_003C_003E4__this.OMOKLNJGOPM(input, outcome, effectContext, completion);
			}
		}

		internal bool DGFJANHAIMD(KMFPCHDNGGL action)
		{
			effectContext = _003C_003E4__this.JEOGPIGMEGB.FMGMCEJGNEJ(proxy, action);
			_003C_003E4__this.JCHMDFLIJAF.IGCGMLMBNDN(action);
			pendingAction = action;
			pendingStarted = true;
			return true;
		}

		public MPNBIAJNLGM()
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

	private bool IDFFLHOHCEG = true;

	private readonly BPOJACEDBJE JCHMDFLIJAF;

	private readonly GIDCEAHDPLF GHFKIMHEMCP;

	private readonly DICBDCDHPAF JEOGPIGMEGB;

	private readonly OCNJFIFLBDE LOEEENJFGEI;

	public bool MJLFCAFBIFN(AJJHPCKPHJO NJLELAOLJLP)
	{
		return MJLFCAFBIFN(NJLELAOLJLP, null);
	}

	internal void KLHCJCNOCMH()
	{
		IDFFLHOHCEG = false;
		LOEEENJFGEI.KLHCJCNOCMH();
	}

	public bool MJLFCAFBIFN(AJJHPCKPHJO NJLELAOLJLP, Action<LIJGIKEGEAI> AGMGNMDIKNC)
	{
		JBKJIOLNELH CS_0024_003C_003E8__locals16 = new JBKJIOLNELH();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.completion = AGMGNMDIKNC;
		if (!IDFFLHOHCEG)
		{
			return false;
		}
		if (CKEEIJFAEIM.GPINJKGCFKN(NJLELAOLJLP.DLNKEJMMKKI, NJLELAOLJLP.BHJJHABHLIL))
		{
			CS_0024_003C_003E8__locals16.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, default, -1));
			return false;
		}
		CS_0024_003C_003E8__locals16.onCompleted = CS_0024_003C_003E8__locals16.completion;
		CS_0024_003C_003E8__locals16.completion = (LIJGIKEGEAI result) =>
		{
			if (CS_0024_003C_003E8__locals16._003C_003E4__this.IDFFLHOHCEG)
			{
				if (!result.EEMCNDPHLCJ)
				{
					CS_0024_003C_003E8__locals16._003C_003E4__this.JCHMDFLIJAF.IBEHAMAGNMP(LIMFKCHNNFL.JIGEFNHJBBE(result.IGECGDACECE, result.GGJJMCMGOBO));
				}
				CS_0024_003C_003E8__locals16.onCompleted?.Invoke(result);
			}
		};
		NJLELAOLJLP.GIHBJHKCDEC = JCHMDFLIJAF.GIHBJHKCDEC;
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null)
		{
			CS_0024_003C_003E8__locals16.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, default, -1));
			return false;
		}
		if (!eFCOCGGDIFI.COMDICOKIAL(NJLELAOLJLP, out var OBEPKIONOOC))
		{
			GHFKIMHEMCP.MJHKGIMFLEP(NJLELAOLJLP, OBEPKIONOOC, MIBMKBNCDLF: true);
			CS_0024_003C_003E8__locals16.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, OBEPKIONOOC, -1));
			return false;
		}
		if (OBEPKIONOOC.HPJHGCMDJAB == MBIMBJGPBPH.EquipAttachment && OBEPKIONOOC.IHNDKMICNLL != ELDAAGKAHNP.None)
		{
			bool flag = LOEEENJFGEI.DNGEPHKMIFF(NJLELAOLJLP, eFCOCGGDIFI, OBEPKIONOOC, (AJJHPCKPHJO confirmedInput) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.LHJDDNLJJGM(confirmedInput, CS_0024_003C_003E8__locals16.completion);
			}, CS_0024_003C_003E8__locals16.completion);
			if (!flag)
			{
				Action<LIJGIKEGEAI> action = CS_0024_003C_003E8__locals16.completion;
				if (action == null)
				{
					return flag;
				}
				action(new LIJGIKEGEAI(GGDEDHHKGPD: false, OBEPKIONOOC, -1));
			}
			return flag;
		}
		return LHJDDNLJJGM(NJLELAOLJLP, CS_0024_003C_003E8__locals16.completion);
	}

	internal static bool PIGKKGKMGLP(MBIMBJGPBPH GCBOGPLLFPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid calli metadata token*/;
	}

	public bool IBFNLPOKECA(AJJHPCKPHJO NJLELAOLJLP)
	{
		return MJLFCAFBIFN(NJLELAOLJLP);
	}

	private void OMOKLNJGOPM(AJJHPCKPHJO NJLELAOLJLP, PJDONNPMDHF MOBLHFOFOGI, MOEPLBFLHLF PEMGAABPFMM, Action<LIJGIKEGEAI> AGMGNMDIKNC)
	{
		if (IDFFLHOHCEG)
		{
			KMFPCHDNGGL kMFPCHDNGGL = MOBLHFOFOGI.BHHGAOODPKH;
			if (MOBLHFOFOGI.MKFKIGOPDGB == NDMOAIAPAIC.ContextInvalidated)
			{
				AGMGNMDIKNC?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, kMFPCHDNGGL, MOBLHFOFOGI.KFBBKDNAHNC, MJJPIDPDNFG: true));
				return;
			}
			bool flag = GHFKIMHEMCP.IJHHPLEDIPB(NJLELAOLJLP, MOBLHFOFOGI);
			JCHMDFLIJAF.AOHMEANEKKM(kMFPCHDNGGL, flag);
			JEOGPIGMEGB.MLMOKDEEFJO(PEMGAABPFMM, kMFPCHDNGGL, flag);
			AGMGNMDIKNC?.Invoke(new LIJGIKEGEAI(flag, kMFPCHDNGGL, MOBLHFOFOGI.KFBBKDNAHNC));
		}
	}

	public DCFDDOJEJBE(BPOJACEDBJE EIPIMJNNHOG)
	{
		JCHMDFLIJAF = EIPIMJNNHOG;
		GHFKIMHEMCP = new GIDCEAHDPLF(EIPIMJNNHOG);
		JEOGPIGMEGB = new DICBDCDHPAF(EIPIMJNNHOG);
		LOEEENJFGEI = new OCNJFIFLBDE(EIPIMJNNHOG, GHFKIMHEMCP);
	}

	private bool LHJDDNLJJGM(AJJHPCKPHJO NJLELAOLJLP, Action<LIJGIKEGEAI> AGMGNMDIKNC = null)
	{
		MPNBIAJNLGM CS_0024_003C_003E8__locals39 = new MPNBIAJNLGM();
		CS_0024_003C_003E8__locals39._003C_003E4__this = this;
		CS_0024_003C_003E8__locals39.input = NJLELAOLJLP;
		CS_0024_003C_003E8__locals39.completion = AGMGNMDIKNC;
		if (!IDFFLHOHCEG)
		{
			return false;
		}
		CS_0024_003C_003E8__locals39.proxy = JCFBEKBMEJI.AFHDFIAFOOI;
		if (CS_0024_003C_003E8__locals39.proxy == null)
		{
			CS_0024_003C_003E8__locals39.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, default, -1));
			return false;
		}
		CS_0024_003C_003E8__locals39.effectContext = default;
		CS_0024_003C_003E8__locals39.pendingStarted = false;
		CS_0024_003C_003E8__locals39.pendingAction = KMFPCHDNGGL.GBAGCEGMLIF;
		CS_0024_003C_003E8__locals39.terminalObserved = false;
		CS_0024_003C_003E8__locals39.logDrag = BBPAEBCFJHG.FBPJDDNOMMK && CS_0024_003C_003E8__locals39.input.BHJJHABHLIL == PALJNICKNKO.DragDrop;
		if (CS_0024_003C_003E8__locals39.logDrag)
		{
			BBPAEBCFJHG.CDJBPCBDBGM("RequestSubmit", BBPAEBCFJHG.FMHNAKOMHMN(CS_0024_003C_003E8__locals39.input.FOGGPDJOKBP.FOGGPDJOKBP, CS_0024_003C_003E8__locals39.input.FOGGPDJOKBP.ALDJLCIHILA) + " → " + BBPAEBCFJHG.FMHNAKOMHMN(CS_0024_003C_003E8__locals39.input.KKGEHCPMFDC.ENADOCEEBKN, CS_0024_003C_003E8__locals39.input.KKGEHCPMFDC.DMPHBCMIKDG));
		}
		bool flag = CS_0024_003C_003E8__locals39.proxy.GBCABABCIKG(CS_0024_003C_003E8__locals39.input, (KMFPCHDNGGL action) =>
		{
			CS_0024_003C_003E8__locals39.effectContext = CS_0024_003C_003E8__locals39._003C_003E4__this.JEOGPIGMEGB.FMGMCEJGNEJ(CS_0024_003C_003E8__locals39.proxy, action);
			CS_0024_003C_003E8__locals39._003C_003E4__this.JCHMDFLIJAF.IGCGMLMBNDN(action);
			CS_0024_003C_003E8__locals39.pendingAction = action;
			CS_0024_003C_003E8__locals39.pendingStarted = true;
			return true;
		}, (PJDONNPMDHF outcome) =>
		{
			if (CS_0024_003C_003E8__locals39.logDrag)
			{
				BBPAEBCFJHG.CDJBPCBDBGM(outcome.MKFKIGOPDGB.ToString(), $"sessionId={outcome.FELIKKDCHBJ} " + $"物品uid={outcome.BHHGAOODPKH.BPALELNKPLE.FJLPDJOIEAI} 结果码={outcome.KFBBKDNAHNC}");
			}
			if (outcome.KOLKCOJPDDG)
			{
				CS_0024_003C_003E8__locals39.terminalObserved = true;
				CS_0024_003C_003E8__locals39._003C_003E4__this.OMOKLNJGOPM(CS_0024_003C_003E8__locals39.input, outcome, CS_0024_003C_003E8__locals39.effectContext, CS_0024_003C_003E8__locals39.completion);
			}
		}, out var EKKHGACDHMG);
		if (CS_0024_003C_003E8__locals39.logDrag)
		{
			BBPAEBCFJHG.CDJBPCBDBGM("DispatchReturn", string.Format("{0} 物品uid={1}", flag ? "提交成功" : "提交失败", EKKHGACDHMG.BPALELNKPLE.FJLPDJOIEAI));
		}
		if (!flag && !CS_0024_003C_003E8__locals39.terminalObserved)
		{
			if (CS_0024_003C_003E8__locals39.pendingStarted)
			{
				JCHMDFLIJAF.AOHMEANEKKM(CS_0024_003C_003E8__locals39.pendingAction, GGDEDHHKGPD: false);
			}
			if (EKKHGACDHMG.HPJHGCMDJAB == MBIMBJGPBPH.None)
			{
				GHFKIMHEMCP.MJHKGIMFLEP(CS_0024_003C_003E8__locals39.input, EKKHGACDHMG, MIBMKBNCDLF: true);
			}
			else
			{
				GHFKIMHEMCP.GELGOACNLAE(CS_0024_003C_003E8__locals39.input, EKKHGACDHMG, MIBMKBNCDLF: true);
				JEOGPIGMEGB.JPOKCGDGCPN(CS_0024_003C_003E8__locals39.effectContext, EKKHGACDHMG);
			}
			CS_0024_003C_003E8__locals39.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, EKKHGACDHMG, -1));
		}
		return flag;
	}
}
