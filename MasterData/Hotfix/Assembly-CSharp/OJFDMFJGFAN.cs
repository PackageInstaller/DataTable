using System.Collections.Generic;
using LogEngine;

public class OJFDMFJGFAN
{
	private IAAJDNAAMCI HLIPHBIPNJE;

	private Dictionary<uint, PCEPNDJDGOD> LKBKJBOPILJ = new Dictionary<uint, PCEPNDJDGOD>();

	private List<PCEPNDJDGOD> MFAHMKDICAL = new List<PCEPNDJDGOD>();

	private bool OOBNABKLKCH;

	public void GGOEFEDMPDH()
	{
		if (OOBNABKLKCH)
		{
			return;
		}
		OOBNABKLKCH = true;
		LoggerHelper.Info($"[LobbyTutorial][Monitor] 开启监控 触发器数={LKBKJBOPILJ.Count}");
		foreach (PCEPNDJDGOD value in LKBKJBOPILJ.Values)
		{
			value.GGOEFEDMPDH();
		}
	}

	public void FIBKGNGKCPC()
	{
		MFAHMKDICAL.Clear();
		MFAHMKDICAL.AddRange(LKBKJBOPILJ.Values);
		for (int i = 0; i < MFAHMKDICAL.Count; i++)
		{
			PCEPNDJDGOD pCEPNDJDGOD = MFAHMKDICAL.get_Item(i);
			if (pCEPNDJDGOD.NDPNBENBNIG())
			{
				LoggerHelper.Info($"[LobbyTutorial][Trigger] 立即命中 condition={pCEPNDJDGOD.ODFNNDKHJOC}, trigger={pCEPNDJDGOD.GetType().Name}");
				HLIPHBIPNJE.PCLKPBIJAPE(pCEPNDJDGOD.ODFNNDKHJOC);
				if (HLIPHBIPNJE.LMJOHLCNKHD)
				{
					break;
				}
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (PCEPNDJDGOD value in LKBKJBOPILJ.Values)
		{
			value.GCOIBHGFMOC();
		}
		LKBKJBOPILJ.Clear();
		OOBNABKLKCH = false;
	}

	public void EFPJKJCANDF()
	{
		if (!OOBNABKLKCH)
		{
			return;
		}
		foreach (PCEPNDJDGOD value in LKBKJBOPILJ.Values)
		{
			value.EFPJKJCANDF();
		}
		OOBNABKLKCH = false;
		LoggerHelper.Info("[LobbyTutorial][Monitor] 停止监控");
	}

	public void LPGHBBNLIFA(IAAJDNAAMCI HLIPHBIPNJE)
	{
		this.HLIPHBIPNJE = HLIPHBIPNJE;
	}

	private void KGMMCOPECNL(uint FLAGOKDGNPL)
	{
		HLIPHBIPNJE.PCLKPBIJAPE(FLAGOKDGNPL);
	}

	public void HBNAIMODKPK(uint FLAGOKDGNPL)
	{
		if (LKBKJBOPILJ.TryGetValue(FLAGOKDGNPL, out var value))
		{
			return;
		}
		value = BODAKJJOPLD.KNBPIGBPJNC(FLAGOKDGNPL);
		if (value == null)
		{
			LoggerHelper.Error($"[LobbyTutorial][Monitor] 注册失败(配置无效) condition={FLAGOKDGNPL}");
			return;
		}
		value.IKPFCPJJHAA(KGMMCOPECNL);
		LKBKJBOPILJ.Add(FLAGOKDGNPL, value);
		LoggerHelper.Info($"[LobbyTutorial][Monitor] 注册条件 condition={FLAGOKDGNPL}, trigger={value.GetType().Name}");
		if (OOBNABKLKCH)
		{
			value.GGOEFEDMPDH();
		}
	}

	public void LKOJFDABECN(uint FLAGOKDGNPL)
	{
		if (LKBKJBOPILJ.TryGetValue(FLAGOKDGNPL, out var value))
		{
			LoggerHelper.Info($"[LobbyTutorial][Monitor] 移除条件 condition={FLAGOKDGNPL}, trigger={value.GetType().Name}");
			value.GCOIBHGFMOC();
			LKBKJBOPILJ.Remove(FLAGOKDGNPL);
		}
	}
}
