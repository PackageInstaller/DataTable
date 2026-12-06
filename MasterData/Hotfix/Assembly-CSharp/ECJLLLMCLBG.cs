using System;
using CommonFrameWork;
using LogEngine;

public class ECJLLLMCLBG : KBIKLGAGKAA
{
	public ECJLLLMCLBG()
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

	public void OFCHJEBIIKP()
	{
	}

	public void IBFNLPOKECA(Action<bool> NBMEINEPCOJ)
	{
		CCCLAPKGJFN cCCLAPKGJFN = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<CCCLAPKGJFN>(LODPNJFOIBN.UIGuildWarFleetPanel);
		if (cCCLAPKGJFN == null)
		{
			LoggerHelper.Error("[GuildWar Tutorial]队伍选择界面没有打开，无法协助选择队伍");
			NBMEINEPCOJ?.Invoke(obj: false);
		}
		else
		{
			cCCLAPKGJFN.CPDNINKBJAG();
			NBMEINEPCOJ?.Invoke(obj: true);
		}
	}

	public void GCOIBHGFMOC()
	{
	}
}
