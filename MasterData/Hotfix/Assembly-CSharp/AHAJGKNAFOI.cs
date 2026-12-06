using CommonFrameWork;
using GF2.Message;

public class AHAJGKNAFOI : JIIDFEPFEID
{
	public MPCOGOJOMCK OJCCLPHJJGB;

	public AHAJGKNAFOI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEDCNIKFCDC()
	{
		switch (OJCCLPHJJGB)
		{
		case MPCOGOJOMCK.EnterBattleBlur:
			HPEIKBOCHAI.MFNJDMDKFLP.KFBECIBMOEF.GBNOEHEOHOI = true;
			HPEIKBOCHAI.CJFMKBOELMI.KFBECIBMOEF.GBNOEHEOHOI = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(1110009u, null);
			break;
		case MPCOGOJOMCK.ShockScreen:
		case MPCOGOJOMCK.BlackWhiteFlash:
			break;
		}
	}

	protected override void MHEEICBDOEE()
	{
		if (HPEIKBOCHAI.MFNJDMDKFLP.KFBECIBMOEF != null)
		{
			HPEIKBOCHAI.MFNJDMDKFLP.KFBECIBMOEF.GBNOEHEOHOI = false;
		}
		if (HPEIKBOCHAI.CJFMKBOELMI.KFBECIBMOEF != null)
		{
			HPEIKBOCHAI.CJFMKBOELMI.KFBECIBMOEF.GBNOEHEOHOI = false;
		}
	}
}
