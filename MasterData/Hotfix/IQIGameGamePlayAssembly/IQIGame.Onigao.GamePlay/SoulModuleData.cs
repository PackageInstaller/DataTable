using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SoulModuleData
{
	private readonly Dictionary<int, SoulData> _souls = new Dictionary<int, SoulData>();

	public SoulModuleData(List<SoulPOD> souls)
	{
		_souls = new Dictionary<int, SoulData>();
		if (souls == null)
		{
			return;
		}
		foreach (SoulPOD soul in souls)
		{
			AddSoul(soul);
		}
	}

	private SoulData AddSoul(SoulPOD pod)
	{
		SoulData soulData = ClassPool<SoulData>.Get();
		soulData.Update(pod);
		_souls.Add(pod.cid, soulData);
		return soulData;
	}

	public SoulData UpdateSoul(SoulPOD pod)
	{
		if (_souls.TryGetValue(pod.cid, out var value))
		{
			value.Update(pod);
		}
		else
		{
			value = AddSoul(pod);
			MsgDispatcher.Broadcast(MsgEventType.SoulAdd, value);
		}
		return value;
	}

	public SoulData UpdateSoulFavor(int soulCid, int favor, int favorLevel, int favorMaxLv)
	{
		if (_souls.TryGetValue(soulCid, out var value))
		{
			value.UpdateFavor(favor, favorLevel, favorMaxLv);
		}
		return value;
	}

	public SoulData RewardSoulFavor(int plotId)
	{
		CfgSoulPlotChapter cfgSoulPlotChapter = TableCenter.soulPlotChapter.Get(plotId);
		CfgSoulPlotGroup cfgSoulPlotGroup = TableCenter.soulPlotGroup.Get(cfgSoulPlotChapter.SoulPlotGroupId);
		if (GameDataCenter.PlayerData.soul.TryGetSoul(cfgSoulPlotGroup.SoulId, out var soulData))
		{
			soulData.AddSoulPlot(plotId);
			return soulData;
		}
		return null;
	}

	public SoulData UpdateSkin(int soulCid, int skinCid)
	{
		if (_souls.TryGetValue(soulCid, out var value))
		{
			value.UpdateSkin(skinCid);
			return value;
		}
		return null;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, SoulData> soul in _souls)
		{
			ClassPool<SoulData>.Put(soul.Value);
		}
		_souls.Clear();
	}

	public bool TryGetSoul(int soulCid, out SoulData soulData)
	{
		return _souls.TryGetValue(soulCid, out soulData);
	}

	public Dictionary<int, SoulData> GetSouls()
	{
		return _souls;
	}
}
