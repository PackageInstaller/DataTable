using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class FCIBGFHCFAH : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private unsafe void AGMNHEJENEO(DNJBEJGCEKM DKMPBDOFJNA)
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

	public override bool LCNHONFJENJ(NKLPIPAEHCL LHKIBIICEFP)
	{
		List<BADCBGPKNCM> list = Singleton<MGPGAIFINMN>.Instance.GGNKEKKJFPH();
		if (list == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("每日任务没有可领取的道具");
			return false;
		}
		foreach (BADCBGPKNCM item in list)
		{
			if (item.PNPKGJGDIMB && !item.CEBFNMDHFAA)
			{
				return true;
			}
		}
		Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("每日任务没有可领取的道具");
		return false;
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301082u, AGMNHEJENEO);
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301082u, AGMNHEJENEO);
	}
}
