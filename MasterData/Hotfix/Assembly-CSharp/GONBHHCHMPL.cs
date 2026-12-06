using CommonFrameWork;
using GF2.Message;

public class GONBHHCHMPL : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private unsafe void NCFIJENGLEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_003d: Invalid comparison between Unknown and F4
		//IL_004e: Invalid comparison between Unknown and I4
		while (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ >= checked((int)/*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ >= /*Error near IL_0046: Stack underflow*/)
				{
					/*Error near IL_0046: Unknown opcode: 0xED*/;
				}
				continue;
			}
			if ((float)/*Error near IL_0042: Stack underflow*/ != *(float*)6)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0047: Stack underflow*/ <= /*Error near IL_0047: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ < /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ > /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0050: Stack underflow*/ < (int)(*(*(sbyte**)2)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error near IL_0051: Unknown opcode: 0xF5*/;
		}
		if (/*Error near IL_005b: Stack underflow*/ < /*Error near IL_005b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0061: Stack underflow*/ <= 3)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0061: Invalid branch target*/;
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301076u, NCFIJENGLEH);
	}

	public override bool LCNHONFJENJ(NKLPIPAEHCL LHKIBIICEFP)
	{
		int num = Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA()?.Count ?? 0;
		uint num2 = PLNOKHGIEKN.AODEFIIINDE(LGKMAACCKOO.GunWeapon);
		if (num < num2)
		{
			return true;
		}
		Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("新手任务领取时武器背包已满!");
		return false;
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301076u, NCFIJENGLEH);
	}
}
