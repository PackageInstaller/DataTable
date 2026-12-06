using IWanna;

public class HHPLMBDANKI : HACCLGLOGIK
{
	public void DGFCIHCNDKP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		LocomotionBlackboard locomotionBlackboard = HLENOEFFOKD.LIDAOPJEMCN<LocomotionBlackboard>();
		if (locomotionBlackboard == null)
		{
			return;
		}
		bool flag = JDNMKPCKAOB.OBIONJMJNDH.CCIBNBOMEIE == "Grounded";
		bool flag2 = flag || (JDNMKPCKAOB.OBIONJMJNDH.CCIBNBOMEIE == "InFlight" && locomotionBlackboard.jumpTimes <= locomotionBlackboard.jumpMaxTimes - 1);
		bool inWater = locomotionBlackboard.inWater;
		locomotionBlackboard.jumpReleased = false;
		locomotionBlackboard.JumpTimer = 0f;
		locomotionBlackboard.stopJump = false;
		locomotionBlackboard.isVineJump = inWater;
		if (flag2)
		{
			locomotionBlackboard.jumpTimes++;
		}
		locomotionBlackboard.velocity.y = (inWater ? ((locomotionBlackboard.jumpTakeOffSpeed + 5f) * locomotionBlackboard.jumpModifier) : (locomotionBlackboard.jumpTakeOffSpeed * locomotionBlackboard.jumpModifier));
		if (HLENOEFFOKD.AFGJDJJPBKG() & flag2)
		{
			IWannaGameSave.Instance.GameSave.HPCFHHDIJEM();
			if (flag)
			{
				EPOBHNEKDIE.ECGJKJOBAIK(DLBCNOODDBL.Jump, HLENOEFFOKD.gameObject);
			}
			LLFGBDBOFJL.IMEHFOJFKKB.KPOBJBNKLJP("ON_PLAYER_INPUT", BBIJOFNPKHE.Jump);
		}
	}

	public HHPLMBDANKI()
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
