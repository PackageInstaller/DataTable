using CommonFrameWork;
using LogEngine;

public static class ADHEDLKKMED
{
	public static long PMHGMADFFBC(this EDMDMPHADHM DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return -1L;
		}
		switch (DMLAAAJAFLL.PAPJDGEPNMB)
		{
		case 0u:
			return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DMLAAAJAFLL.IMBDBDFDNLH)?.EFEEKGFGNAF() ?? (-1);
		case 1u:
			return LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(DMLAAAJAFLL.IMBDBDFDNLH)?.PJGLDKEOBNI ?? (-1);
		case 4u:
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(DMLAAAJAFLL.IMBDBDFDNLH);
			if (lDLDDKKCPLH == null)
			{
				LoggerHelper.Error($"[AnniversaryConfig]海外大休息室Banner展示配置了无效的商品Id：{DMLAAAJAFLL.IMBDBDFDNLH}");
				return -1L;
			}
			return lDLDDKKCPLH.MNHAHNPNCGH;
		}
		default:
			LoggerHelper.Error($"[AnniversaryConfig]没有定义的关联类型: {DMLAAAJAFLL.PAPJDGEPNMB}");
			return -1L;
		}
	}

	public static long NHJICLHMCBO(this EDMDMPHADHM DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return -1L;
		}
		switch (DMLAAAJAFLL.PAPJDGEPNMB)
		{
		case 0u:
			return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DMLAAAJAFLL.IMBDBDFDNLH)?.COCEFBFAFOA() ?? (-1);
		case 1u:
			return LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(DMLAAAJAFLL.IMBDBDFDNLH)?.DPNEGCDHJHI ?? (-1);
		case 4u:
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(DMLAAAJAFLL.IMBDBDFDNLH);
			if (lDLDDKKCPLH == null)
			{
				LoggerHelper.Error($"[AnniversaryConfig]海外大休息室Banner展示配置了无效的商品Id：{DMLAAAJAFLL.IMBDBDFDNLH}");
				return -1L;
			}
			return lDLDDKKCPLH.DPNEGCDHJHI;
		}
		default:
			LoggerHelper.Error($"[AnniversaryConfig]没有定义的关联类型: {DMLAAAJAFLL.PAPJDGEPNMB}");
			return -1L;
		}
	}
}
