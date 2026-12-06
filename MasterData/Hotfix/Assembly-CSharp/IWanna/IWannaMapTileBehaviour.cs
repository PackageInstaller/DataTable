using System.Runtime.CompilerServices;
using DG.Tweening;

namespace IWanna;

public class IWannaMapTileBehaviour : IWannaCommonBehaviour
{
	protected override PlatformMover CADGPEGMOAN => ICIFKLCECDC?.platformMover;

	protected IWannaMapTileBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaMapTileBlackboard>();

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 120;
		/*Error near IL_0004: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected override void EKPKCNFAEFF(GGCJKBNEGDI FJIJPJEHALB)
	{
		base.EKPKCNFAEFF(FJIJPJEHALB);
		if (ICIFKLCECDC.FadeSeq != null)
		{
			ICIFKLCECDC.FadeSeq.Kill();
			ICIFKLCECDC.FadeSeq = null;
		}
		if (FJIJPJEHALB.EPLGPPIICMC)
		{
			if (ICIFKLCECDC.FadeStatus == BOPGCPBIKLA.Hide)
			{
				return;
			}
			ICIFKLCECDC.FadeSeq = DOTween.Sequence();
			ICIFKLCECDC.FadeSeq.Append(ICIFKLCECDC.renderer.DOFade(0f, ICIFKLCECDC.NFDIABMJDEI * ICIFKLCECDC.fadeTime));
			ICIFKLCECDC.FadeSeq.OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			});
		}
		else
		{
			if (ICIFKLCECDC.FadeStatus == BOPGCPBIKLA.Show)
			{
				return;
			}
			ICIFKLCECDC.FadeSeq = DOTween.Sequence();
			ICIFKLCECDC.FadeSeq.Append(ICIFKLCECDC.renderer.DOFade(1f, (1f - ICIFKLCECDC.NFDIABMJDEI) * ICIFKLCECDC.fadeTime));
			ICIFKLCECDC.FadeSeq.OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			});
		}
	}

	public override void OJNLJMOFNAK()
	{
		base.OJNLJMOFNAK();
	}

	public IWannaMapTileBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	[CompilerGenerated]
	private void KDHBEBGPIEA()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void PBCECOFAIPA()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}
}
