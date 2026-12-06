using System;
using System.Collections.Generic;

public static class HIIGJCANFIE
{
	public static bool JEKKLONAJKK;

	public static bool FKJALPEMAHL = false;

	public static int OIONPMGFGGK = 1000;

	private static readonly HashSet<string> DBHNGFBALDP = new HashSet<string>();

	private static readonly HashSet<uint> LKHINAHMCAK = new HashSet<uint>();

	public static int PLOJGEPEHHL
	{
		get
		{
			if (LKHINAHMCAK.Count != 1)
			{
				return 0;
			}
			foreach (uint item in LKHINAHMCAK)
			{
				if (COOLCLKCIHO.IMEHFOJFKKB.DKFBCMMBHFB(item, out var JJHIEGJDPCP))
				{
					return COOLCLKCIHO.IMEHFOJFKKB.AOKHNOKFMIC(JJHIEGJDPCP).Count;
				}
			}
			return 0;
		}
	}

	public static void KDEHLENJADL(IEnumerable<uint> CJNGNFKPNBF)
	{
		LKHINAHMCAK.Clear();
		if (CJNGNFKPNBF == null)
		{
			return;
		}
		foreach (uint item in CJNGNFKPNBF)
		{
			if (item != 0)
			{
				LKHINAHMCAK.Add(item);
			}
		}
	}

	private static void KIPLBJAPPDH(bool BOJIDDLBECD, uint IHCHOJFOAAJ, string NNMMEPDOHAB)
	{
		COOLCLKCIHO.IMEHFOJFKKB.CFAGEAGKLIM(BOJIDDLBECD ? IHCHOJFOAAJ : 0u, BHOCEFCGHKB.Execution, CIMGEFIEKLF.ActionNode, "ACTION_NODE", NNMMEPDOHAB, CGAGGOOPBHF.Info, FKJALPEMAHL);
	}

	public static bool GGIBHGKOILK(Type FGJJLGHOHLK)
	{
		if (DBHNGFBALDP.Count != 0)
		{
			if (FGJJLGHOHLK != null)
			{
				return DBHNGFBALDP.Contains(FGJJLGHOHLK.Name);
			}
			return false;
		}
		return true;
	}

	public static void CFAGEAGKLIM(string NNMMEPDOHAB)
	{
		KIPLBJAPPDH(BOJIDDLBECD: false, 0u, NNMMEPDOHAB);
	}

	public static void NIJCKENBIHJ()
	{
		COOLCLKCIHO.IMEHFOJFKKB.AELNCDPLDII();
	}

	public static void CFAGEAGKLIM(uint IHCHOJFOAAJ, string NNMMEPDOHAB)
	{
		KIPLBJAPPDH(IHCHOJFOAAJ != 0, IHCHOJFOAAJ, NNMMEPDOHAB);
	}

	public static bool GGIBHGKOILK(Type FGJJLGHOHLK, uint BELEJMIPJMO)
	{
		if (!COOLCLKCIHO.IMEHFOJFKKB.GBMPEDPAMIP(BELEJMIPJMO))
		{
			return GGIBHGKOILK(FGJJLGHOHLK);
		}
		return true;
	}

	public static string ENBHNMMMHKA(int CHFMIEDODMG)
	{
		if (LKHINAHMCAK.Count != 1)
		{
			return "日志已迁移为单怪物页签，请先选择一个 InstanceId 查看；不支持跨怪物合并。";
		}
		using (HashSet<uint>.Enumerator enumerator = LKHINAHMCAK.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				if (!COOLCLKCIHO.IMEHFOJFKKB.DKFBCMMBHFB(current, out var JJHIEGJDPCP) || !COOLCLKCIHO.IMEHFOJFKKB.ACLLHBGNOFA(JJHIEGJDPCP, out var CBJNHMPKKCN))
				{
					return string.Empty;
				}
				List<NEBHGIIIPAJ> list = COOLCLKCIHO.IMEHFOJFKKB.AOKHNOKFMIC(JJHIEGJDPCP);
				int num = ((CHFMIEDODMG < 1) ? 1 : CHFMIEDODMG);
				if (list.Count > num)
				{
					list.RemoveRange(0, list.Count - num);
				}
				return MMIEBNJJKLJ.IMEHFOJFKKB.KMNGABNNAEK(CBJNHMPKKCN, list, LNMPNOJOAPK: true);
			}
		}
		return string.Empty;
	}

	public static List<uint> MNENNEHEGAA()
	{
		return COOLCLKCIHO.IMEHFOJFKKB.AJBOGIDINEI();
	}

	public static void CENOPHIDDNH(IEnumerable<string> EBDBKIFKMMH)
	{
		DBHNGFBALDP.Clear();
		if (EBDBKIFKMMH == null)
		{
			return;
		}
		foreach (string item in EBDBKIFKMMH)
		{
			if (!string.IsNullOrEmpty(item))
			{
				DBHNGFBALDP.Add(item);
			}
		}
	}
}
