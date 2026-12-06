using System.Runtime.CompilerServices;

public class BPDDNAGDHJB : EAOCHMOBKFI
{
	[CompilerGenerated]
	private sealed class LKFDPHIMFEI
	{
		public FBEBMCGNPJG participant;

		public IFFKOMPCMJO coordinator;

		internal bool BLEOGDALHLO()
		{
			if (!participant.EMDFNCPPNFH)
			{
				return participant.NBBCEBBBOCP;
			}
			return true;
		}

		internal bool KIHNEAJCLFM()
		{
			if (!coordinator.PDAIIINOLGL)
			{
				return participant.NBBCEBBBOCP;
			}
			return true;
		}

		public LKFDPHIMFEI()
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

		internal void LNDFJAILMIL()
		{
			coordinator.EAIMAHBBBMI(OPCIJGIEMLN.PrePerform);
		}

		internal void JMELOFBHCDL()
		{
			coordinator.EAIMAHBBBMI(OPCIJGIEMLN.CorePerform);
		}
	}

	[CompilerGenerated]
	private sealed class NJOKAEGAPLE
	{
		public IFFKOMPCMJO coordinator;

		public FBEBMCGNPJG participant;

		public NJOKAEGAPLE()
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

		internal void JKGOECOHMIE()
		{
			coordinator.EAIMAHBBBMI(OPCIJGIEMLN.CommandFinish);
		}

		internal bool POKPLJMFGIL()
		{
			if (!coordinator.AKGMCHBBNFF(participant))
			{
				return participant.NBBCEBBBOCP;
			}
			return true;
		}
	}

	protected GLIINMBDFHA IIPHKLPEIKF;

	protected int JINNFMAFJFD;

	protected JHLKBKFLKDM CDAKJLLMDKK;

	protected virtual DPMFELHOMDC LJILNHINKGN
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected virtual bool BMMOJOJLMKE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void JHDBGIIONHL()
	{
		AFFGGPJLIDJ lBAGFFMFJLC = OPKFGHJLMPA();
		CDAKJLLMDKK = PBJHKBMPFPM.EFOFNHDAKPN(lBAGFFMFJLC);
		IIPHKLPEIKF = CDAKJLLMDKK.DCHAKGCHNMO;
		DOFLPEKGPAH = CDAKJLLMDKK.BCAIJOKJOAN;
		AJEKLODNOCB = CDAKJLLMDKK.OKIDADFAMAK;
		JINNFMAFJFD = CDAKJLLMDKK.MEJHKFJMBKK;
	}

	protected override void FCJFOHFNHKJ()
	{
		AFFGGPJLIDJ lBAGFFMFJLC = OPKFGHJLMPA();
		if (IIPHKLPEIKF != null && KKNCJOINMJC.BCMPMEJIKCC == KKNCJOINMJC.KOLJIPGDAKL - 1 && !KKNCJOINMJC.JPFOPGDBIHK && !KKNCJOINMJC.NEALCEOIFAL && KKNCJOINMJC.CHOJAILHNIJ.NJMJLBIKAMD())
		{
			LHEFLJGNIKL();
		}
		else
		{
			PBJHKBMPFPM.DHOJLCGLMPK(lBAGFFMFJLC, CDAKJLLMDKK);
		}
		OBFODLECAFO();
	}

	protected override void LLIIFEFLALF(GLIINMBDFHA ONNELPALJIH, bool OCKICCFJCAK)
	{
		LKFDPHIMFEI CS_0024_003C_003E8__locals15 = new LKFDPHIMFEI();
		CS_0024_003C_003E8__locals15.participant = KKNCJOINMJC.LDFLGEGOBLD;
		CS_0024_003C_003E8__locals15.coordinator = CS_0024_003C_003E8__locals15.participant?.BJHCINKIEBB;
		if (CS_0024_003C_003E8__locals15.participant != null && !CS_0024_003C_003E8__locals15.coordinator.LBHJEBLOOKP)
		{
			KKNCJOINMJC.BAKFHMJIJCA(new AOFABMIFBMC(KKNCJOINMJC.CHOJAILHNIJ, CS_0024_003C_003E8__locals15.participant.PHEDOGCMFHH));
			KKNCJOINMJC.BAKFHMJIJCA(new CDOHDLHOLBL(KKNCJOINMJC.CHOJAILHNIJ, () => CS_0024_003C_003E8__locals15.participant.EMDFNCPPNFH || CS_0024_003C_003E8__locals15.participant.NBBCEBBBOCP, 300, () =>
			{
				CS_0024_003C_003E8__locals15.coordinator.EAIMAHBBBMI(OPCIJGIEMLN.PrePerform);
			}));
		}
		base.LLIIFEFLALF(IIPHKLPEIKF ?? ONNELPALJIH, OCKICCFJCAK: true);
		if (CS_0024_003C_003E8__locals15.coordinator != null && !CS_0024_003C_003E8__locals15.coordinator.LBHJEBLOOKP)
		{
			KKNCJOINMJC.BAKFHMJIJCA(new CDOHDLHOLBL(KKNCJOINMJC.CHOJAILHNIJ, () => CS_0024_003C_003E8__locals15.coordinator.PDAIIINOLGL || CS_0024_003C_003E8__locals15.participant.NBBCEBBBOCP, 300, () =>
			{
				CS_0024_003C_003E8__locals15.coordinator.EAIMAHBBBMI(OPCIJGIEMLN.CorePerform);
			}));
			KKNCJOINMJC.BAKFHMJIJCA(new AOFABMIFBMC(KKNCJOINMJC.CHOJAILHNIJ, CS_0024_003C_003E8__locals15.coordinator.NOPOJFJGEJO));
		}
	}

	protected virtual AFFGGPJLIDJ OPKFGHJLMPA()
	{
		return new AFFGGPJLIDJ
		{
			FGHIOHCPJCF = KKNCJOINMJC.CHOJAILHNIJ,
			LLECENAFMBE = KKNCJOINMJC.ICPENDHLJIM.LLECENAFMBE,
			JJPDIFGCGDP = KKNCJOINMJC.ICPENDHLJIM,
			HBHKMDAIGDL = KKNCJOINMJC.HBHKMDAIGDL,
			KOKFKPDAKID = KKNCJOINMJC.KOKFKPDAKID,
			BCMPMEJIKCC = KKNCJOINMJC.BCMPMEJIKCC,
			KOLJIPGDAKL = KKNCJOINMJC.KOLJIPGDAKL,
			ICIFKLCECDC = ICIFKLCECDC,
			KPOBJBNKLJP = KKNCJOINMJC.BAKFHMJIJCA,
			OBPIAGNABHH = LJILNHINKGN,
			FMCEBPEEMEE = AIKHEHHMHOO,
			NEALCEOIFAL = KKNCJOINMJC.NEALCEOIFAL,
			GNNCHBACMKF = KKNCJOINMJC.GNNCHBACMKF,
			JPFOPGDBIHK = KKNCJOINMJC.JPFOPGDBIHK,
			OCEEANPPEMG = BMMOJOJLMKE
		};
	}

	private void OBFODLECAFO()
	{
		NJOKAEGAPLE CS_0024_003C_003E8__locals10 = new NJOKAEGAPLE();
		CS_0024_003C_003E8__locals10.participant = KKNCJOINMJC.LDFLGEGOBLD;
		if (CS_0024_003C_003E8__locals10.participant != null && CS_0024_003C_003E8__locals10.participant.BJHCINKIEBB.ILKFHIFMGAJ(CS_0024_003C_003E8__locals10.participant))
		{
			CS_0024_003C_003E8__locals10.coordinator = CS_0024_003C_003E8__locals10.participant.BJHCINKIEBB;
			KKNCJOINMJC.BAKFHMJIJCA(new CDOHDLHOLBL(KKNCJOINMJC.CHOJAILHNIJ, () => CS_0024_003C_003E8__locals10.coordinator.AKGMCHBBNFF(CS_0024_003C_003E8__locals10.participant) || CS_0024_003C_003E8__locals10.participant.NBBCEBBBOCP, 300, () =>
			{
				CS_0024_003C_003E8__locals10.coordinator.EAIMAHBBBMI(OPCIJGIEMLN.CommandFinish);
			}));
		}
	}

	protected virtual void LHEFLJGNIKL()
	{
		KKNCJOINMJC.BAKFHMJIJCA(new EEABLGFJIFP(KKNCJOINMJC.CHOJAILHNIJ, KKNCJOINMJC.KOKFKPDAKID, IIPHKLPEIKF.PGBPKIDOLAC, IIPHKLPEIKF.EMIPJPODKKC));
	}

	protected override void CINCEPAENNM()
	{
		if (KKNCJOINMJC.LDFLGEGOBLD == null)
		{
			KMENKBKHJDE.HLCMLHODOEA(KKNCJOINMJC);
		}
		if (KKNCJOINMJC.LDFLGEGOBLD == null || !KKNCJOINMJC.LDFLGEGOBLD.NBBCEBBBOCP)
		{
			base.CINCEPAENNM();
			if (!KKNCJOINMJC.ICPENDHLJIM.AJFMCPGENHO)
			{
				OBFODLECAFO();
			}
		}
	}

	public BPDDNAGDHJB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE6*/;
	}
}
