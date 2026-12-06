using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace IWanna;

public class IWannaFakeMapTileBehaviour : IWannaCommonBehaviour
{
	private IWannaFakeMapTileBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaFakeMapTileBlackboard>();

	[CompilerGenerated]
	private void DONDKCBBGOK()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}

	protected override void EKPKCNFAEFF(GGCJKBNEGDI FJIJPJEHALB)
	{
		base.EKPKCNFAEFF(FJIJPJEHALB);
		if (FJIJPJEHALB.FBBPCGMLHKK)
		{
			KEDIDJLGFGO(FJIJPJEHALB.EPLGPPIICMC);
		}
		else
		{
			OIEGKCNALMB(FJIJPJEHALB.EPLGPPIICMC, ICIFKLCECDC.fadeTime);
		}
	}

	public IWannaFakeMapTileBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void OJNLJMOFNAK()
	{
		if (ICIFKLCECDC.FadeSeq != null)
		{
			ICIFKLCECDC.FadeSeq.Kill();
			ICIFKLCECDC.FadeSeq = null;
		}
		base.OJNLJMOFNAK();
	}

	protected void OIEGKCNALMB(bool FIGGPHFBGGE, float CCKHCDELPPB)
	{
		if (FIGGPHFBGGE)
		{
			if (ICIFKLCECDC.FadeStatus == BOPGCPBIKLA.Hide)
			{
				return;
			}
			ICIFKLCECDC.FadeStatus = BOPGCPBIKLA.Hide;
			if (ICIFKLCECDC.FadeSeq != null)
			{
				ICIFKLCECDC.FadeSeq.Kill();
				ICIFKLCECDC.FadeSeq = null;
			}
			ICIFKLCECDC.FadeSeq = DOTween.Sequence();
			ICIFKLCECDC.FadeSeq.Append(ICIFKLCECDC.renderer.DOFade(0f, ICIFKLCECDC.NFDIABMJDEI * CCKHCDELPPB));
			ICIFKLCECDC.FadeSeq.OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE7*/;
			});
		}
		else
		{
			if (ICIFKLCECDC.FadeStatus == BOPGCPBIKLA.Show)
			{
				return;
			}
			ICIFKLCECDC.FadeStatus = BOPGCPBIKLA.Show;
			if (ICIFKLCECDC.FadeSeq != null)
			{
				ICIFKLCECDC.FadeSeq.Kill();
				ICIFKLCECDC.FadeSeq = null;
			}
			ICIFKLCECDC.FadeSeq = DOTween.Sequence();
			ICIFKLCECDC.FadeSeq.Append(ICIFKLCECDC.renderer.DOFade(1f, (1f - ICIFKLCECDC.NFDIABMJDEI) * CCKHCDELPPB));
			ICIFKLCECDC.FadeSeq.OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE7*/;
			});
		}
	}

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		if (EMLIFKNOFMP.FECPDCGHPEG("STAGE_PLAYER_FAKE_MAPTILE_ID"))
		{
			bool flag = EMLIFKNOFMP.PJJMNKGBKFB<int>("STAGE_PLAYER_FAKE_MAPTILE_ID") == (int)ICIFKLCECDC.FadeTag;
			if (flag != ICIFKLCECDC.wasInRange)
			{
				OIEGKCNALMB(flag, ICIFKLCECDC.fadeTime);
				ICIFKLCECDC.wasInRange = flag;
			}
		}
	}

	[CompilerGenerated]
	private void IBPOAIMBBLJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}

	protected void KEDIDJLGFGO(bool FIGGPHFBGGE)
	{
		if (FIGGPHFBGGE)
		{
			ICIFKLCECDC.FadeStatus = BOPGCPBIKLA.Hide;
			if (ICIFKLCECDC.FadeSeq != null)
			{
				ICIFKLCECDC.FadeSeq.Kill();
				ICIFKLCECDC.FadeSeq = null;
			}
			Color color = ICIFKLCECDC.renderer.color;
			color.a = 0f;
			ICIFKLCECDC.renderer.color = color;
		}
		else
		{
			ICIFKLCECDC.FadeStatus = BOPGCPBIKLA.Show;
			if (ICIFKLCECDC.FadeSeq != null)
			{
				ICIFKLCECDC.FadeSeq.Kill();
				ICIFKLCECDC.FadeSeq = null;
			}
			Color color2 = ICIFKLCECDC.renderer.color;
			color2.a = 1f;
			ICIFKLCECDC.renderer.color = color2;
		}
	}
}
