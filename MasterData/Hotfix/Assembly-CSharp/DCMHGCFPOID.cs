using System;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public abstract class DCMHGCFPOID
{
	public BKIBOJKMDGF.DGHOOFOGILB PCCOADKMDPB;

	public bool ELPCMFNEBAN;

	public void PKBKGFGNFBL(BKIBOJKMDGF.DGHOOFOGILB DMLAAAJAFLL)
	{
		PCCOADKMDPB = DMLAAAJAFLL;
	}

	public void DGFCIHCNDKP(BKIBOJKMDGF.DGHOOFOGILB DMLAAAJAFLL)
	{
		PCCOADKMDPB = DMLAAAJAFLL;
		ELPCMFNEBAN = false;
		try
		{
			if (DGBNJALIEEL())
			{
				HPEMFOAJBLD();
			}
			else
			{
				MHIOJJOMPLN();
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("[PushSystem] Exception：" + ex);
			MHIOJJOMPLN();
		}
	}

	public abstract void NALMLFBHNBK();

	public virtual bool IKPHNMFMKJD()
	{
		return true;
	}

	public abstract void GCOIBHGFMOC();

	public void MHIOJJOMPLN()
	{
		if (!ELPCMFNEBAN)
		{
			try
			{
				ELPCMFNEBAN = true;
				GMCLLBHDDGA();
				NALMLFBHNBK();
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("[PushSystem] 执行OnFinish异常：" + ex);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(GILGKFNCDMO.OnPushCeilShowFinished, null, null);
		}
	}

	protected DCMHGCFPOID()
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

	protected abstract void HPEMFOAJBLD();

	protected virtual void GMCLLBHDDGA()
	{
	}

	public bool DGBNJALIEEL()
	{
		bool flag = false;
		ulong uLong = GameSettingConfig.GetULong($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}PushSystem_PushId_{PCCOADKMDPB.JKBFIAPPDKF.AOMCNIGLHCH}", 0uL);
		switch (PCCOADKMDPB.JKBFIAPPDKF.BGBPIENLECL)
		{
		case 0u:
			flag = uLong == 0;
			break;
		case 1u:
		{
			if (uLong == 0L)
			{
				flag = true;
				break;
			}
			EHIMLDNAFOP eHIMLDNAFOP = new EHIMLDNAFOP();
			DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(eHIMLDNAFOP, uLong);
			EHIMLDNAFOP eHIMLDNAFOP2 = DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG;
			if (eHIMLDNAFOP.KOEPFFMKOGI != eHIMLDNAFOP2.KOEPFFMKOGI || eHIMLDNAFOP.DIABDOHFGNK != eHIMLDNAFOP2.DIABDOHFGNK || eHIMLDNAFOP.HKGOGPJKHJK != eHIMLDNAFOP2.HKGOGPJKHJK)
			{
				flag = true;
			}
			break;
		}
		}
		LoggerHelper.Info($"[PushSystem] Check if need Push, {PCCOADKMDPB.JKBFIAPPDKF.AOEIKJKPOFL}-{flag}");
		return flag;
	}
}
