using System;
using CommonFrameWork;
using LogEngine;

public class MCMAIMLKOCP
{
	private long ADHFPEMLOOH;

	private bool KKJJGIDIOMJ;

	private object AJPEPFHABLL;

	private Action<object> NEFPLGLCGNJ;

	public bool CHBHOPHEGHL => KKJJGIDIOMJ;

	public void Update()
	{
		if (KKJJGIDIOMJ)
		{
			return;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.IsLogin() || Singleton<AccountNetCmdHandler>.Instance.PJKOKGNGKFF != AccountNetCmdHandler.BKPJNFMKPHD.eLogin)
		{
			LoggerHelper.Info("当前不处于登录状态，TimeStampTimer被Stop");
			OFCHJEBIIKP();
			return;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num != 0 && num >= ADHFPEMLOOH)
		{
			KKJJGIDIOMJ = true;
			NEFPLGLCGNJ?.Invoke(AJPEPFHABLL);
		}
	}

	public MCMAIMLKOCP()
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
		KKJJGIDIOMJ = true;
	}

	public void OEIAOOGFNBJ(long ONBMNFLPJHG, Action<object> EKKHGACDHMG, object BLBAOLKJKLI)
	{
		ADHFPEMLOOH = ONBMNFLPJHG;
		NEFPLGLCGNJ = EKKHGACDHMG;
		AJPEPFHABLL = BLBAOLKJKLI;
		KKJJGIDIOMJ = false;
	}
}
