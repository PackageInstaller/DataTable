using System.Collections.Generic;
using LogEngine;
using UGUIBezierLine;
using UnityEngine;

public class FADHPHOJAKK
{
	private readonly Dictionary<JLHAODNNICJ, Queue<OIHIEBNKGOL>> DIGCPNGHIIL = new Dictionary<JLHAODNNICJ, Queue<OIHIEBNKGOL>>();

	private readonly Dictionary<JLHAODNNICJ, BezierLineMesh> OILHIIJDOIC = new Dictionary<JLHAODNNICJ, BezierLineMesh>();

	private UIGuildWarLineConfig BNDBHBJPCPL;

	public void LPGHBBNLIFA(UIGuildWarLineConfig OHOBGIGFMNL)
	{
		BNDBHBJPCPL = OHOBGIGFMNL;
	}

	public OIHIEBNKGOL GMBACJEEACH(JLHAODNNICJ GGADMAHAOFC)
	{
		if (!OILHIIJDOIC.ContainsKey(GGADMAHAOFC))
		{
			LoggerHelper.Error($"[GuildWar]线段类型{GGADMAHAOFC}未注册，不支持创建");
			return null;
		}
		if (DIGCPNGHIIL.TryGetValue(GGADMAHAOFC, out var value) && value.Count > 0)
		{
			OIHIEBNKGOL oIHIEBNKGOL = value.Dequeue();
			oIHIEBNKGOL.EFNODPDPDBH(0f);
			oIHIEBNKGOL.AGHHMENBCAK(IDJOLHPECMD: true);
			return oIHIEBNKGOL;
		}
		OIHIEBNKGOL oIHIEBNKGOL2 = CPHAJOBJLKL(GGADMAHAOFC);
		oIHIEBNKGOL2?.EFNODPDPDBH(0f);
		return oIHIEBNKGOL2;
	}

	public void MGBABOEPEIH(OIHIEBNKGOL MEMLFIGDLIO)
	{
		if (MEMLFIGDLIO != null)
		{
			JLHAODNNICJ gGADMAHAOFC = MEMLFIGDLIO.GGADMAHAOFC;
			if (!DIGCPNGHIIL.TryGetValue(gGADMAHAOFC, out var value))
			{
				value = new Queue<OIHIEBNKGOL>();
				DIGCPNGHIIL.set_Item(gGADMAHAOFC, value);
			}
			value.Enqueue(MEMLFIGDLIO);
			MEMLFIGDLIO.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void HBADCEFODGB(JLHAODNNICJ GGADMAHAOFC, BezierLineMesh IHCMBFPDHNB)
	{
		if (IHCMBFPDHNB == null)
		{
			LoggerHelper.Error($"[GuildWar]注册线段类型{GGADMAHAOFC}失败，BezierLineMesh模板为空");
		}
		else
		{
			OILHIIJDOIC.set_Item(GGADMAHAOFC, IHCMBFPDHNB);
		}
	}

	private OIHIEBNKGOL CPHAJOBJLKL(JLHAODNNICJ GGADMAHAOFC)
	{
		if (!OILHIIJDOIC.TryGetValue(GGADMAHAOFC, out var value))
		{
			LoggerHelper.Error($"[GuildWar]线段类型{GGADMAHAOFC}未注册，不支持创建");
			return null;
		}
		OIHIEBNKGOL oIHIEBNKGOL = new OIHIEBNKGOL();
		GameObject pJIBLJBPEAO = Object.Instantiate(value.gameObject, value.transform.parent);
		oIHIEBNKGOL.KMJHNLJJNCI(GGADMAHAOFC, pJIBLJBPEAO);
		oIHIEBNKGOL.LEFEMHFPPKA(BNDBHBJPCPL);
		oIHIEBNKGOL.AGHHMENBCAK(IDJOLHPECMD: true);
		return oIHIEBNKGOL;
	}
}
