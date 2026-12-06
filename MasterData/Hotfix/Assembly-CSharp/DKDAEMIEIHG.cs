using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class DKDAEMIEIHG : JCHOHHNPDKG
{
	[CompilerGenerated]
	private sealed class BFNBOPJHAGG
	{
		public BDMBBEEBBJP mainPlayer;

		public BFNBOPJHAGG()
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

		internal void OHEMIDHOJCJ(bool secceed, Vector3 pos, Vector3 forward)
		{
			float num = BADMHDJFNBB.EAPLGEOICCM(forward);
			mainPlayer?.ILGJJCCMJOB.JANPNHLNOEB((int)num, GDPBKBOIBCL.LocalControl);
		}
	}

	[CompilerGenerated]
	private sealed class KAFFNJCKIMK
	{
		public BDMBBEEBBJP mainPlayer;

		internal void OJPFBBAHHNH(bool succeed, Vector3 pos, Vector3 forward)
		{
			float num = BADMHDJFNBB.EAPLGEOICCM(forward);
			mainPlayer?.ILGJJCCMJOB.JANPNHLNOEB((int)num, GDPBKBOIBCL.LocalControl);
		}

		public KAFFNJCKIMK()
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

	public override void GDFIIIIBNKO(PMHLCLKODFC FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		NEHPBPOGDGK(FFFGAJGEOLP?.GIHKAGKCKEL);
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	public override void DNGDPHAKNPH(PMHLCLKODFC FFFGAJGEOLP)
	{
		if (FFFGAJGEOLP.GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover))
		{
			FFFGAJGEOLP.OBOONDNMPED<IALOGILIPNE>();
		}
		else
		{
			FFFGAJGEOLP.OBOONDNMPED<MHLKCJALKKJ>();
		}
	}

	public override void FAHBAIGEDHJ(PMHLCLKODFC FFFGAJGEOLP, JCHOHHNPDKG PPDCFMMNJGJ)
	{
		BAOIFBMKMOM(FFFGAJGEOLP?.GIHKAGKCKEL);
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}

	public DKDAEMIEIHG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xCC*/;
	}

	private void BAOIFBMKMOM(BDMBBEEBBJP NKCLJOICOKM)
	{
		KAFFNJCKIMK CS_0024_003C_003E8__locals11 = new KAFFNJCKIMK();
		CS_0024_003C_003E8__locals11.mainPlayer = NKCLJOICOKM;
		if (CS_0024_003C_003E8__locals11.mainPlayer == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("OnUnDoAiming mainPlayer is null");
			return;
		}
		JMJLMEHAFKL jMJLMEHAFKL = CS_0024_003C_003E8__locals11.mainPlayer.GCKMBLNNGPO.HFDJAMHIMAA<JMJLMEHAFKL>();
		if (jMJLMEHAFKL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("OnUnDoAiming Error coverComp is null");
			return;
		}
		if (!CS_0024_003C_003E8__locals11.mainPlayer.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Battling))
		{
			jMJLMEHAFKL.EPHGADOKOGH(out var FGKOBABLIJG);
			MIBJFPMKNPP fJIJPJEHALB = new MIBJFPMKNPP(CS_0024_003C_003E8__locals11.mainPlayer, FGKOBABLIJG, (bool succeed, Vector3 pos, Vector3 forward) =>
			{
				float num = BADMHDJFNBB.EAPLGEOICCM(forward);
				CS_0024_003C_003E8__locals11.mainPlayer?.ILGJJCCMJOB.JANPNHLNOEB((int)num, GDPBKBOIBCL.LocalControl);
			});
			if (CS_0024_003C_003E8__locals11.mainPlayer.KFBECIBMOEF.LBLJLJPFHBO is IGPKMIFFAOA iGPKMIFFAOA)
			{
				iGPKMIFFAOA.DBGKHNGINKA(fJIJPJEHALB);
			}
			CS_0024_003C_003E8__locals11.mainPlayer.GCKMBLNNGPO.HFDJAMHIMAA<EELJDNIHLGG>().GGGKNEBEEKN();
		}
		PAOLEHADBPO kGEIICEKNJL = CS_0024_003C_003E8__locals11.mainPlayer.KGEIICEKNJL;
		if (kGEIICEKNJL != null && kGEIICEKNJL.NLAFLBNELEO())
		{
			CS_0024_003C_003E8__locals11.mainPlayer.KGEIICEKNJL.FIEFAFDEMOK();
			CS_0024_003C_003E8__locals11.mainPlayer.KGEIICEKNJL.PIDHEGPFBLJ();
		}
	}

	private void NEHPBPOGDGK(BDMBBEEBBJP NKCLJOICOKM)
	{
		BFNBOPJHAGG CS_0024_003C_003E8__locals8 = new BFNBOPJHAGG();
		CS_0024_003C_003E8__locals8.mainPlayer = NKCLJOICOKM;
		if (CS_0024_003C_003E8__locals8.mainPlayer == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("OnDoAiming mainPlayer is null");
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(110085u, FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
		CS_0024_003C_003E8__locals8.mainPlayer.KGEIICEKNJL.PPHHBCPODOK();
		CS_0024_003C_003E8__locals8.mainPlayer.KGEIICEKNJL.LGMOLDJKBNA();
		BDMBBEEBBJP iEELGIJIDAL = CS_0024_003C_003E8__locals8.mainPlayer.DIMLPEDMIBI.EGKEKKJBGJJ.OEPCPNGIPAF;
		BHCMPIHIJEC fJIJPJEHALB = new BHCMPIHIJEC(CS_0024_003C_003E8__locals8.mainPlayer, iEELGIJIDAL, (bool secceed, Vector3 pos, Vector3 forward) =>
		{
			float num = BADMHDJFNBB.EAPLGEOICCM(forward);
			CS_0024_003C_003E8__locals8.mainPlayer?.ILGJJCCMJOB.JANPNHLNOEB((int)num, GDPBKBOIBCL.LocalControl);
		});
		if (CS_0024_003C_003E8__locals8.mainPlayer.KFBECIBMOEF.LBLJLJPFHBO is IGPKMIFFAOA iGPKMIFFAOA)
		{
			iGPKMIFFAOA.DBGKHNGINKA(fJIJPJEHALB);
		}
	}
}
