using IWanna;

public static class EMFLNJIBMAO
{
	private static bool EEPMKIKJDEJ(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		LocomotionBlackboard locomotionBlackboard = HNMCADAFHDF(HLENOEFFOKD);
		if (!locomotionBlackboard.jumpReleased && !(locomotionBlackboard.JumpTimer > locomotionBlackboard.canJumpTime))
		{
			if (locomotionBlackboard.jumpTimes == 2)
			{
				return locomotionBlackboard.JumpTimer > locomotionBlackboard.canJumpTime - 0.1f;
			}
			return false;
		}
		return true;
	}

	private unsafe static bool NLJIDAMONBG(LLANCDDAKGA JDNMKPCKAOB)
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		//IL_0009: Expected F4, but got Obj
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(ushort*)(nint)/*Error near IL_0003: Stack underflow*/ != (int)/*Error near IL_0003: ldarg 53 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		((float[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (float)null;
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0011: Stack underflow*/* /*Error near IL_0011: Stack underflow*/;
		/*Error near IL_0011: Unknown opcode: 0xFA*/;
	}

	public unsafe static JEDLKIMBIJL LCDPGLOIAGK()
	{
		return global::IMKFCIPFNKN<LBCOBJDJOMA>.CPHAJOBJLKL().BFNMHCFDELN(LBCOBJDJOMA.Grounded).IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => NLJIDAMONBG(ctx))
			.BIOGIMPNNFH(LBCOBJDJOMA.Jumping)
			.BFNMHCFDELN(LBCOBJDJOMA.Jumping)
			.GDFIIIIBNKO((BEJJBEKIGDI enter) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF1*/;
			})
			.LKOLLIOIEBI((BEJJBEKIGDI up) =>
			{
				up.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 64;
					/*Error near IL_0004: Unknown opcode: 0xEA*/;
				}).CGOLMBEAJIA<IPOBFJOKKEE>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(long*)(nint)/*Error near IL_000f: Stack underflow*/;
				/*Error near IL_000f: Unknown opcode: 0xCD*/;
			})
			.BIOGIMPNNFH(LBCOBJDJOMA.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => !HNMCADAFHDF(a).IGHDMILPJAK)
			.BIOGIMPNNFH(LBCOBJDJOMA.InFlight)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA > 0.3f && HNMCADAFHDF(a).JKDDCNJCOEN != null)
			.BIOGIMPNNFH(LBCOBJDJOMA.Landed)
			.BFNMHCFDELN(LBCOBJDJOMA.InFlight)
			.LKOLLIOIEBI((BEJJBEKIGDI up) =>
			{
				up.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 64;
					/*Error near IL_0004: Unknown opcode: 0xEA*/;
				}).CGOLMBEAJIA<IPOBFJOKKEE>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => NLJIDAMONBG(ctx) && HNMCADAFHDF(a).jumpTimes <= HNMCADAFHDF(a).jumpMaxTimes - 1)
			.BIOGIMPNNFH(LBCOBJDJOMA.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(long*)(nint)/*Error near IL_000f: Stack underflow*/;
				/*Error near IL_000f: Unknown opcode: 0xCD*/;
			})
			.BIOGIMPNNFH(LBCOBJDJOMA.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => HNMCADAFHDF(a).IGHDMILPJAK)
			.BIOGIMPNNFH(LBCOBJDJOMA.Landed)
			.BFNMHCFDELN(LBCOBJDJOMA.Landed)
			.GDFIIIIBNKO((BEJJBEKIGDI enter) =>
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0008: Stack underflow*/ <= checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.BNKGMPEKJJI >= 1)
			.BIOGIMPNNFH(LBCOBJDJOMA.Grounded)
			.LCDPGLOIAGK();
	}

	private static LocomotionBlackboard HNMCADAFHDF(Actor HLENOEFFOKD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: ldloca 26 (out-of-bounds)*/;
		/*Error: End of method reached without returning.*/;
	}
}
