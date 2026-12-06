using System.Runtime.CompilerServices;

public class PFFJFHBBDBB : GFPKAOMCCAD
{
	[CompilerGenerated]
	private sealed class JACHCCFNHLE
	{
		public NOIBENINIII player;

		internal void NHNENDMNADO()
		{
			IFDFPIGHBAG.AOENIADPBDK(player.EJNJEKKMDMC, player.COAJIAIFHLN.NNIKPDKALCI, player.COAJIAIFHLN.GKNDENADGJN, JKALMNLNOGN.MoveStateWalk);
		}

		public JACHCCFNHLE()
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

	private CPBDOLJNLND BLBAOLKJKLI;

	private const uint KMOFCCFKGBA = 0u;

	private const float AINCBEMDCOC = 3f;

	public void CJINIBIHACP(CPBDOLJNLND BLBAOLKJKLI)
	{
		this.BLBAOLKJKLI = BLBAOLKJKLI;
	}

	public sealed override void CGOLMBEAJIA(NOIBENINIII DKCCIKDMMLJ)
	{
		JACHCCFNHLE CS_0024_003C_003E8__locals8 = new JACHCCFNHLE();
		CS_0024_003C_003E8__locals8.player = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (CS_0024_003C_003E8__locals8.player == null || CS_0024_003C_003E8__locals8.player.FEFHBDAHJNK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[ElevatorTrans] 无法获取前台人形或其 PerformComp, 传送电梯表演中止");
			return;
		}
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH
		{
			HLPEHODEAKL = true
		};
		pJOIKHJECGH.JEKAPBCHDAD(new DAFLCHIBHIM(BLBAOLKJKLI));
		pJOIKHJECGH.KNGEEAGMJOE = () =>
		{
			IFDFPIGHBAG.AOENIADPBDK(CS_0024_003C_003E8__locals8.player.EJNJEKKMDMC, CS_0024_003C_003E8__locals8.player.COAJIAIFHLN.NNIKPDKALCI, CS_0024_003C_003E8__locals8.player.COAJIAIFHLN.GKNDENADGJN, JKALMNLNOGN.MoveStateWalk);
		};
		CS_0024_003C_003E8__locals8.player.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
		if (pJOIKHJECGH.BFNMHCFDELN == JOJHJILBGOG.Running)
		{
			PHAMBNPEHFF.BDDLNEHFMKC(CS_0024_003C_003E8__locals8.player);
		}
	}
}
