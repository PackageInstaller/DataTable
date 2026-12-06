using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class IAAJDNAAMCI
{
	[CompilerGenerated]
	private static IAAJDNAAMCI KFKIOLNFPPE__BackingField;

	private OJFDMFJGFAN ADOPILIGIIC;

	private PNHACJICOPF NOENLAHJBPE;

	private AMGFCOJKBLK EHGNJOCCKFL;

	private IAAPFJDJJHG OJICIEHIJKA;

	private bool JAFMCNHGIJG;

	[CompilerGenerated]
	private bool GACKIGILFOK__BackingField;

	public static IAAJDNAAMCI CLMHKIKNFKA
	{
		[CompilerGenerated]
		get
		{
			return KFKIOLNFPPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFKIOLNFPPE__BackingField = value;
		}
	}

	public bool MDJHNFDFDJD
	{
		[CompilerGenerated]
		get
		{
			return GACKIGILFOK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GACKIGILFOK__BackingField = value;
		}
	}

	public bool LMJOHLCNKHD
	{
		get
		{
			if (EHGNJOCCKFL != null)
			{
				return EHGNJOCCKFL.PKDGPAJBEAC;
			}
			return false;
		}
	}

	public void GCOIBHGFMOC()
	{
		ADOPILIGIIC.EFPJKJCANDF();
		EHGNJOCCKFL.GCOIBHGFMOC();
		NOENLAHJBPE.GCOIBHGFMOC();
		ADOPILIGIIC.GCOIBHGFMOC();
		OJICIEHIJKA = null;
		MDJHNFDFDJD = false;
		JAFMCNHGIJG = false;
		CLMHKIKNFKA = null;
	}

	private void PAGNLCLGBNG()
	{
		LoggerHelper.Info($"[LobbyTutorial][Complete] 组执行完成 group={OJICIEHIJKA?.IHCHOJFOAAJ}");
		NOENLAHJBPE.BPHECINOEEH(OJICIEHIJKA);
		OJICIEHIJKA = null;
		OAHCGGNKJJF();
	}

	public void LPGHBBNLIFA()
	{
		CLMHKIKNFKA = this;
		ADOPILIGIIC = new OJFDMFJGFAN();
		NOENLAHJBPE = new PNHACJICOPF();
		EHGNJOCCKFL = new AMGFCOJKBLK();
		ADOPILIGIIC.LPGHBBNLIFA(this);
		NOENLAHJBPE.OHLMCBELPHL += (uint FLAGOKDGNPL) =>
		{
			ADOPILIGIIC.HBNAIMODKPK(FLAGOKDGNPL);
		};
		NOENLAHJBPE.FFFLGHJFKOA += (uint FLAGOKDGNPL) =>
		{
			ADOPILIGIIC.LKOJFDABECN(FLAGOKDGNPL);
		};
	}

	[CompilerGenerated]
	private void FJPKICNKCBN(uint FLAGOKDGNPL)
	{
		ADOPILIGIIC.LKOJFDABECN(FLAGOKDGNPL);
	}

	private void ADJECFJPLGD(uint DONIJOKCEHD)
	{
		IAAPFJDJJHG dataById = LKPKEOCIFAI.OGIHCOGFMIK.GetDataById(DONIJOKCEHD);
		if (dataById != null)
		{
			List<uint> list = new List<uint> { DONIJOKCEHD };
			if (dataById.FALLDMFEAMH != null && dataById.FALLDMFEAMH.Count > 0)
			{
				list.AddRange(dataById.FALLDMFEAMH);
			}
			LoggerHelper.Info("[LobbyTutorial][Complete] 通知服务器完成 groups=[" + string.Join(",", list) + "]");
			Singleton<BMBOLPLPHGK>.Instance.BPHNMCHFPIF(list);
		}
		else
		{
			LoggerHelper.Info($"[LobbyTutorial][Complete] 通知服务器完成(无配置) group={DONIJOKCEHD}");
			Singleton<BMBOLPLPHGK>.Instance.MNGDGJKNOMC(DONIJOKCEHD);
		}
	}

	public void PCLKPBIJAPE(uint FLAGOKDGNPL)
	{
		if (!MDJHNFDFDJD)
		{
			LoggerHelper.Info($"[LobbyTutorial][Trigger] 忽略(监控未激活) condition={FLAGOKDGNPL}");
			return;
		}
		if (LMJOHLCNKHD)
		{
			LoggerHelper.Info($"[LobbyTutorial][Trigger] 忽略(引导进行中) condition={FLAGOKDGNPL}");
			return;
		}
		if (Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
		{
			LoggerHelper.Info($"[LobbyTutorial][Trigger] 忽略(场景切换中) condition={FLAGOKDGNPL}");
			return;
		}
		OJICIEHIJKA = NOENLAHJBPE.EJFKOLNJNDA(FLAGOKDGNPL);
		if (OJICIEHIJKA == null)
		{
			LoggerHelper.Info($"[LobbyTutorial][Trigger] 无可执行组 condition={FLAGOKDGNPL}");
			return;
		}
		LoggerHelper.Info($"[LobbyTutorial][Trigger] 匹配到组 condition={FLAGOKDGNPL}, group={OJICIEHIJKA.IHCHOJFOAAJ}");
		if (ODGLGGLKHCL.FICBIBNBPBF(OJICIEHIJKA.IHCHOJFOAAJ))
		{
			LoggerHelper.Info($"[LobbyTutorial][Complete] 跳过(保护目标已达成) group={OJICIEHIJKA.IHCHOJFOAAJ}");
			ADJECFJPLGD(OJICIEHIJKA.IHCHOJFOAAJ);
			PAGNLCLGBNG();
		}
		else
		{
			ADOPILIGIIC.EFPJKJCANDF();
			EHGNJOCCKFL.GDAJBAKHCLG(OJICIEHIJKA, PAGNLCLGBNG, ADJECFJPLGD);
		}
	}

	private void OAHCGGNKJJF()
	{
		LoggerHelper.Info($"[LobbyTutorial][Monitor] 尝试启动监控 IsEnabled={MDJHNFDFDJD}, IsInTutorial={LMJOHLCNKHD}");
		if (MDJHNFDFDJD && !LMJOHLCNKHD)
		{
			ADOPILIGIIC.FIBKGNGKCPC();
			if (!LMJOHLCNKHD)
			{
				ADOPILIGIIC.GGOEFEDMPDH();
			}
		}
	}

	public void ILLIIPANEOH()
	{
		if (MDJHNFDFDJD)
		{
			MDJHNFDFDJD = false;
			LoggerHelper.Info("[LobbyTutorial][Lifecycle] Disable: 监控关闭");
			ADOPILIGIIC.EFPJKJCANDF();
			if (EHGNJOCCKFL.PKDGPAJBEAC)
			{
				EHGNJOCCKFL.GCOIBHGFMOC();
			}
		}
	}

	[CompilerGenerated]
	private void AIHEKLFDJBA(uint FLAGOKDGNPL)
	{
		ADOPILIGIIC.HBNAIMODKPK(FLAGOKDGNPL);
	}

	public IAAJDNAAMCI()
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

	public void JHPBPHNNDNB()
	{
		if (!MDJHNFDFDJD)
		{
			MDJHNFDFDJD = true;
			LoggerHelper.Info("[LobbyTutorial][Lifecycle] Enable: 监控激活");
			if (!JAFMCNHGIJG)
			{
				NOENLAHJBPE.LCDPGLOIAGK();
				JAFMCNHGIJG = true;
			}
			OAHCGGNKJJF();
		}
	}
}
