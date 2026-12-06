using System.Runtime.CompilerServices;
using DG.Tweening;

namespace IWanna;

public class IWannaEnvBehaviour : IWannaCommonBehaviour
{
	protected IWannaEnvBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaEnvBlackboard>();

	[CompilerGenerated]
	private void JKPNELELINN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: starg 49 (out-of-bounds)*/;
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private void NJHDKOHPADP()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: starg 49 (out-of-bounds)*/;
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void OJNLJMOFNAK()
	{
		base.OJNLJMOFNAK();
		if (ICIFKLCECDC.FadeSeq != null)
		{
			ICIFKLCECDC.FadeSeq.Kill();
			ICIFKLCECDC.FadeSeq = null;
		}
	}

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		if (ICIFKLCECDC.NeedFadeEnv && EMLIFKNOFMP.FECPDCGHPEG("STAGE_PLAYER_FAKE_MAPTILE_ID"))
		{
			bool flag = EMLIFKNOFMP.PJJMNKGBKFB<int>("STAGE_PLAYER_FAKE_MAPTILE_ID") == (int)ICIFKLCECDC.FadeTag;
			if (flag != ICIFKLCECDC.wasInRange)
			{
				OIEGKCNALMB(flag, ICIFKLCECDC.fadeTime);
				ICIFKLCECDC.wasInRange = flag;
			}
		}
	}

	protected void OIEGKCNALMB(bool FIGGPHFBGGE, float CCKHCDELPPB)
	{
		checked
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
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: starg 49 (out-of-bounds)*/;
					if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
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
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: starg 49 (out-of-bounds)*/;
					if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 2;
					/*Error: End of method reached without returning.*/;
				});
			}
		}
	}

	public IWannaEnvBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 120;
		/*Error near IL_0004: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
