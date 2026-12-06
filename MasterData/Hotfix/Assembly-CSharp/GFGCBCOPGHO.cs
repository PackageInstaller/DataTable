using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf;
using LogEngine;

public class GFGCBCOPGHO
{
	private ELJIHHFCKIE DCNCKLOKFJM;

	public HashSet<uint> GOJJAJKPHGB = new HashSet<uint> { 10001u, 10000u, 10008u };

	public bool GOHHGDPDIOO<T>(T DKMPBDOFJNA) where T : IMessage<T>, DJNHOCIIBMF
	{
		if (!HMFAGAIFKNI(ELJIHHFCKIE.Normal))
		{
			if (DKMPBDOFJNA == null)
			{
				return false;
			}
			uint num = DKMPBDOFJNA.KGGCAEPMFHB();
			if (GOJJAJKPHGB.Contains(num))
			{
				return true;
			}
			LoggerHelper.Error($"当前 游戏未完成登入  消息 = {(AFKDMDMGOAJ)num} 清除 或 进入缓存队列 QA 无视");
			return false;
		}
		return true;
	}

	public void ICHOMFEANJH(ELJIHHFCKIE AGJGCDIDOIH)
	{
		if (DCNCKLOKFJM != AGJGCDIDOIH)
		{
			DCNCKLOKFJM = AGJGCDIDOIH;
		}
	}

	public GFGCBCOPGHO()
	{
		ICHOMFEANJH(ELJIHHFCKIE.OffLine);
	}

	public bool HMFAGAIFKNI(ELJIHHFCKIE AGJGCDIDOIH)
	{
		return DCNCKLOKFJM == AGJGCDIDOIH;
	}

	public bool EJFJKHMPOOM()
	{
		if (!Singleton<FBMILMFLJFI>.Instance.GJFPFPPEKKF() && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB != null)
		{
			return FPLMBELHJJP();
		}
		return false;
	}

	public bool FPLMBELHJJP()
	{
		return HMFAGAIFKNI(ELJIHHFCKIE.InConnect);
	}
}
