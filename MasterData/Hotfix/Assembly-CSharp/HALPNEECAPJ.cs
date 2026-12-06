using IWanna;
using UnityEngine;

public static class HALPNEECAPJ
{
	private static IWannaPlayerBlackboard NLNGJIPEMHJ(Actor HLENOEFFOKD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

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

	private static bool NMHJILIGEHG(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		return HNMCADAFHDF(HLENOEFFOKD).springOwnTimer > 0f;
	}

	private static float FENBKEBDGHM(Actor HLENOEFFOKD)
	{
		IWannaPlayerBlackboard wannaPlayerBlackboard = NLNGJIPEMHJ(HLENOEFFOKD);
		if (wannaPlayerBlackboard?.Ability == null)
		{
			return 0.2f;
		}
		return wannaPlayerBlackboard.Ability.Attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.RecoveryDuration, 0.2f);
	}

	private static bool JLIGOLLMOBD(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		if (NLJIDAMONBG(JDNMKPCKAOB))
		{
			return !NMHJILIGEHG(JDNMKPCKAOB, HLENOEFFOKD);
		}
		return false;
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

	private static bool BAIGGDMCKCC(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		IWannaPlayerBlackboard wannaPlayerBlackboard = NLNGJIPEMHJ(HLENOEFFOKD);
		if (wannaPlayerBlackboard == null || wannaPlayerBlackboard.SpineRoot == null)
		{
			return false;
		}
		float f = ((wannaPlayerBlackboard.SpineRoot.localScale.x < 0f) ? (-1f) : 1f);
		float x = HNMCADAFHDF(HLENOEFFOKD).move.x;
		if (Mathf.Abs(x) > 0.01f)
		{
			return Mathf.Sign(x) != Mathf.Sign(f);
		}
		return false;
	}

	private static float FBBJFKLAHMD(Actor HLENOEFFOKD)
	{
		IWannaPlayerBlackboard wannaPlayerBlackboard = NLNGJIPEMHJ(HLENOEFFOKD);
		if (wannaPlayerBlackboard?.Ability == null)
		{
			return 0.2f;
		}
		return wannaPlayerBlackboard.Ability.Attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.ActiveDuration, 0.2f);
	}

	private static float PALOIGONNBJ(Actor HLENOEFFOKD)
	{
		IWannaPlayerBlackboard wannaPlayerBlackboard = NLNGJIPEMHJ(HLENOEFFOKD);
		if (wannaPlayerBlackboard?.Ability == null)
		{
			return 0.3f;
		}
		return wannaPlayerBlackboard.Ability.Attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.WindupDuration, 0.3f);
	}

	public unsafe static JEDLKIMBIJL LCDPGLOIAGK()
	{
		return global::IMKFCIPFNKN<BOBEPGPKALI>.CPHAJOBJLKL().BFNMHCFDELN(BOBEPGPKALI.Grounded).LKOLLIOIEBI((BEJJBEKIGDI up) =>
		{
			up.CGOLMBEAJIA<EJKFMDAEFIA>().IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => !MOBMJAJCDLI(a) && IHIGNFCGGFC(ctx) && !NLJIDAMONBG(ctx) && HNMCADAFHDF(a).IGHDMILPJAK).CGOLMBEAJIA<POMIINGOHPC>();
		})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => MOBMJAJCDLI(a) && IHIGNFCGGFC(ctx) && !NLJIDAMONBG(ctx) && HNMCADAFHDF(a).IGHDMILPJAK)
			.BIOGIMPNNFH(BOBEPGPKALI.AttackWindup)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Read out of bounds.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.BFNMHCFDELN(BOBEPGPKALI.AttackWindup)
			.GDFIIIIBNKO((BEJJBEKIGDI enter) =>
			{
				enter.CGOLMBEAJIA<LMMAEJEAJKB>();
			})
			.LKOLLIOIEBI((BEJJBEKIGDI up) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
			})
			.FBDBFEKKMLF((BEJJBEKIGDI exit) =>
			{
				exit.CGOLMBEAJIA<PACIHHLJBAO>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Read out of bounds.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (float)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.InFlight)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => IHIGNFCGGFC(ctx))
			.BIOGIMPNNFH(BOBEPGPKALI.AttackWindup)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA >= PALOIGONNBJ(a))
			.BIOGIMPNNFH(BOBEPGPKALI.AttackActive)
			.BFNMHCFDELN(BOBEPGPKALI.AttackActive)
			.GDFIIIIBNKO((BEJJBEKIGDI enter) =>
			{
				enter.CGOLMBEAJIA<LADFANGBAMJ>();
			})
			.LKOLLIOIEBI((BEJJBEKIGDI up) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
			})
			.FBDBFEKKMLF((BEJJBEKIGDI exit) =>
			{
				exit.CGOLMBEAJIA<PACIHHLJBAO>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Read out of bounds.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (float)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.InFlight)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA >= FBBJFKLAHMD(a))
			.BIOGIMPNNFH(BOBEPGPKALI.AttackRecovery)
			.BFNMHCFDELN(BOBEPGPKALI.AttackRecovery)
			.GDFIIIIBNKO((BEJJBEKIGDI enter) =>
			{
				enter.CGOLMBEAJIA<LMHGFHGNDBE>();
			})
			.FBDBFEKKMLF((BEJJBEKIGDI exit) =>
			{
				exit.CGOLMBEAJIA<PACIHHLJBAO>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Read out of bounds.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (float)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.InFlight)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => BAIGGDMCKCC(ctx, a))
			.BIOGIMPNNFH(BOBEPGPKALI.Grounded)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA >= FENBKEBDGHM(a))
			.BIOGIMPNNFH(BOBEPGPKALI.Grounded)
			.BFNMHCFDELN(BOBEPGPKALI.Jumping)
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
				up.CGOLMBEAJIA<EJKFMDAEFIA>().CGOLMBEAJIA<PACIHHLJBAO>().IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0004: Read out of bounds.*/;
				})
					.CGOLMBEAJIA<IPOBFJOKKEE>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Not a type handle*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (float)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.InFlight)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA > 0.3f && HNMCADAFHDF(a).JKDDCNJCOEN != null)
			.BIOGIMPNNFH(BOBEPGPKALI.Landed)
			.BFNMHCFDELN(BOBEPGPKALI.InFlight)
			.LKOLLIOIEBI((BEJJBEKIGDI up) =>
			{
				up.CGOLMBEAJIA<EJKFMDAEFIA>().CGOLMBEAJIA<PACIHHLJBAO>().IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0004: Read out of bounds.*/;
				})
					.CGOLMBEAJIA<IPOBFJOKKEE>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => JLIGOLLMOBD(ctx, a) && HNMCADAFHDF(a).jumpTimes <= HNMCADAFHDF(a).jumpMaxTimes - 1)
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Not a type handle*/;
			})
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => HNMCADAFHDF(a).IGHDMILPJAK)
			.BIOGIMPNNFH(BOBEPGPKALI.Landed)
			.BFNMHCFDELN(BOBEPGPKALI.Landed)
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
			.LKOLLIOIEBI((BEJJBEKIGDI up) =>
			{
				up.CGOLMBEAJIA<EJKFMDAEFIA>().CGOLMBEAJIA<PACIHHLJBAO>();
			})
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA >= 0.35f)
			.BIOGIMPNNFH(BOBEPGPKALI.Grounded)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA >= 0.1f && JLIGOLLMOBD(ctx, a))
			.BIOGIMPNNFH(BOBEPGPKALI.Jumping)
			.IPJMNBGDEAL((LLANCDDAKGA ctx, Actor a) => ctx.OBIONJMJNDH.IHKNPBCDDJA >= 0.1f && BAIGGDMCKCC(ctx, a))
			.BIOGIMPNNFH(BOBEPGPKALI.Grounded)
			.LCDPGLOIAGK();
	}

	private static bool MOBMJAJCDLI(Actor HLENOEFFOKD)
	{
		IWannaPlayerBlackboard wannaPlayerBlackboard = NLNGJIPEMHJ(HLENOEFFOKD);
		if (wannaPlayerBlackboard != null)
		{
			return wannaPlayerBlackboard.PlayerType == AEINJNKJDLI.SwordAvatar;
		}
		return false;
	}

	private static bool IHIGNFCGGFC(LLANCDDAKGA JDNMKPCKAOB)
	{
		return JDNMKPCKAOB.OBIONJMJNDH.GONFFBPLNAK.PJJMNKGBKFB<bool>("shot");
	}
}
