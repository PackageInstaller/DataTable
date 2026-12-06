using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class PNHACJICOPF
{
	private Dictionary<uint, List<IAAPFJDJJHG>> FDHAKJMAHMA = new Dictionary<uint, List<IAAPFJDJJHG>>();

	public int BCOLFNNDGKO => FDHAKJMAHMA.Count;

	public event Action<uint> OHLMCBELPHL;

	public event Action<uint> FFFLGHJFKOA;

	private bool DEJNOOGFIDN(IAAPFJDJJHG OHOBGIGFMNL)
	{
		return true;
	}

	public void BPHECINOEEH(IAAPFJDJJHG AMFKDBCCHIE)
	{
		LoggerHelper.Info($"[LobbyTutorial][Queue] 移除已完成组 group={AMFKDBCCHIE.IHCHOJFOAAJ}, condition={AMFKDBCCHIE.FJPEDDJOIPP}");
		if (!FDHAKJMAHMA.TryGetValue(AMFKDBCCHIE.FJPEDDJOIPP, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).IHCHOJFOAAJ == AMFKDBCCHIE.IHCHOJFOAAJ)
			{
				value.RemoveAt(i);
				break;
			}
		}
		if (value.Count <= 0)
		{
			FDHAKJMAHMA.Remove(AMFKDBCCHIE.FJPEDDJOIPP);
			FFFLGHJFKOA?.Invoke(AMFKDBCCHIE.FJPEDDJOIPP);
		}
	}

	private bool JNLBCBLNPMB(IAAPFJDJJHG OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL.FOMFAONJJPG == 1)
		{
			return GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		}
		if (OHOBGIGFMNL.FOMFAONJJPG == 2)
		{
			return GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
		}
		return true;
	}

	private int KFFFOLPGEBE(IAAPFJDJJHG EPKAPFGDHLC, IAAPFJDJJHG JEOBKKJDPFE)
	{
		int num = EPKAPFGDHLC.OFEAMDIDEMG.CompareTo(JEOBKKJDPFE.OFEAMDIDEMG);
		if (num != 0)
		{
			return num;
		}
		return EPKAPFGDHLC.IHCHOJFOAAJ.CompareTo(JEOBKKJDPFE.IHCHOJFOAAJ);
	}

	public IAAPFJDJJHG EJFKOLNJNDA(uint FLAGOKDGNPL)
	{
		if (!FDHAKJMAHMA.TryGetValue(FLAGOKDGNPL, out var value))
		{
			return null;
		}
		for (int i = 0; i < value.Count; i++)
		{
			IAAPFJDJJHG iAAPFJDJJHG = value.get_Item(i);
			if (Singleton<BMBOLPLPHGK>.Instance.CHBHOPHEGHL(iAAPFJDJJHG.IHCHOJFOAAJ))
			{
				value.RemoveAt(i);
				i--;
			}
			else if ((iAAPFJDJJHG.IPGDKBBHHFL == 0 || Singleton<BMBOLPLPHGK>.Instance.CHBHOPHEGHL(iAAPFJDJJHG.IPGDKBBHHFL)) && JNLBCBLNPMB(iAAPFJDJJHG) && DEJNOOGFIDN(iAAPFJDJJHG))
			{
				LoggerHelper.Info($"[LobbyTutorial][Queue] 取组命中 condition={FLAGOKDGNPL}, group={iAAPFJDJJHG.IHCHOJFOAAJ}");
				return iAAPFJDJJHG;
			}
		}
		if (value.Count <= 0)
		{
			FDHAKJMAHMA.Remove(FLAGOKDGNPL);
			FFFLGHJFKOA?.Invoke(FLAGOKDGNPL);
		}
		LoggerHelper.Info($"[LobbyTutorial][Queue] 取组未命中 condition={FLAGOKDGNPL}");
		return null;
	}

	private bool IFJABGMAMOB(IAAPFJDJJHG AMFKDBCCHIE)
	{
		if (!FDHAKJMAHMA.TryGetValue(AMFKDBCCHIE.FJPEDDJOIPP, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).IHCHOJFOAAJ == AMFKDBCCHIE.IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	public void LCDPGLOIAGK()
	{
		FDHAKJMAHMA.Clear();
		LKPKEOCIFAI.OGIHCOGFMIK.ForcePreLoadAll();
		long count = LKPKEOCIFAI.OGIHCOGFMIK.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			IAAPFJDJJHG dataByIndex = LKPKEOCIFAI.OGIHCOGFMIK.GetDataByIndex(i);
			if (!Singleton<BMBOLPLPHGK>.Instance.CHBHOPHEGHL(dataByIndex.IHCHOJFOAAJ))
			{
				LDLOOKIHCMO(dataByIndex);
				num++;
			}
		}
		LoggerHelper.Info($"[LobbyTutorial][Queue] Build完成 全表组数={count}, 加入待执行={num}, 条件数={BCOLFNNDGKO}");
	}

	public void LDLOOKIHCMO(IAAPFJDJJHG AMFKDBCCHIE)
	{
		bool flag = false;
		if (!FDHAKJMAHMA.TryGetValue(AMFKDBCCHIE.FJPEDDJOIPP, out var value))
		{
			value = new List<IAAPFJDJJHG>();
			FDHAKJMAHMA.Add(AMFKDBCCHIE.FJPEDDJOIPP, value);
			flag = true;
		}
		if (value.Contains(AMFKDBCCHIE))
		{
			LoggerHelper.Error($"[LobbyTutorial][Queue] 重复添加组 group={AMFKDBCCHIE.IHCHOJFOAAJ}");
			return;
		}
		int count = value.Count;
		if (count > 0)
		{
			int num = 0;
			int num2 = count - 1;
			while (num < num2)
			{
				int num3 = (num + num2) / 2;
				IAAPFJDJJHG jEOBKKJDPFE = value.get_Item(num3);
				if (KFFFOLPGEBE(AMFKDBCCHIE, jEOBKKJDPFE) < 0)
				{
					num2 = num3;
				}
				else
				{
					num = num3 + 1;
				}
			}
			if (KFFFOLPGEBE(AMFKDBCCHIE, value.get_Item(num)) < 0)
			{
				value.Insert(num, AMFKDBCCHIE);
			}
			else
			{
				value.Insert(num + 1, AMFKDBCCHIE);
			}
		}
		else
		{
			value.Add(AMFKDBCCHIE);
		}
		if (flag)
		{
			OHLMCBELPHL?.Invoke(AMFKDBCCHIE.FJPEDDJOIPP);
		}
	}

	public void GCOIBHGFMOC()
	{
		FDHAKJMAHMA.Clear();
		OHLMCBELPHL = null;
		FFFLGHJFKOA = null;
	}
}
