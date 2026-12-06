using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

public static class DNLLEOJCEGD
{
	private static readonly List<BBGFFOMGPPD> PEEEPMHFDJC = new List<BBGFFOMGPPD>();

	private static readonly ReadOnlyCollection<BBGFFOMGPPD> DICKDOPGNGB = new ReadOnlyCollection<BBGFFOMGPPD>(PEEEPMHFDJC);

	private static bool CPCOFGKEFGA;

	public static IReadOnlyList<BBGFFOMGPPD> NAOOIJHOLAF
	{
		get
		{
			MNGLFLPGINJ();
			return DICKDOPGNGB;
		}
	}

	private static void MNGLFLPGINJ()
	{
		if (!CPCOFGKEFGA)
		{
			CPCOFGKEFGA = true;
			AFJOLKMKHKG();
		}
	}

	public static void HBADCEFODGB(string JJHIEGJDPCP, string FGEANDDHBBM, string IDCDGIOHPGO, string IPHKEPIABKB, Func<NHAGLADGJAC> BKBECJGLENL)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP) || BKBECJGLENL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGm] register page failed: empty key or null factory");
			return;
		}
		if (string.IsNullOrEmpty(IDCDGIOHPGO) && string.IsNullOrEmpty(IPHKEPIABKB))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGm] register page failed: key=" + JJHIEGJDPCP + " needs nodeName or prefabPath");
			return;
		}
		for (int i = 0; i < PEEEPMHFDJC.Count; i++)
		{
			if (string.Equals(PEEEPMHFDJC.get_Item(i).OMLJOLDNBOE, JJHIEGJDPCP, StringComparison.OrdinalIgnoreCase))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[DarKovGm] duplicated page key=" + JJHIEGJDPCP + ", register ignored");
				return;
			}
		}
		PEEEPMHFDJC.Add(new BBGFFOMGPPD(JJHIEGJDPCP, FGEANDDHBBM, IDCDGIOHPGO, IPHKEPIABKB, BKBECJGLENL));
	}

	private static void AFJOLKMKHKG()
	{
		HBADCEFODGB("commands", "指令", "Tab_Commands", null, () => new HFHIMJHOMIA());
		HBADCEFODGB("items", "道具", "Tab_Items", null, () => new OLLEPJKHGOI());
		HBADCEFODGB("quests", "任务", "Tab_Quests", null, () => new NJBLGHNIBNF());
		HBADCEFODGB("attributes", "属性", "Tab_Attributes", null, () => new MOKMCFEKDIG());
		HBADCEFODGB("logs", "日志", "Tab_Logs", null, () => new MIHKNHPALMB());
	}
}
