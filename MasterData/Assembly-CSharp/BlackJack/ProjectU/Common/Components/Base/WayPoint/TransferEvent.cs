using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class TransferEvent : PointEventBase
{
	public TransferEvent(int p1, IEventDataContainer p2, IEventOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		if (m_config.FuncType != WayPointEventFuncType.WayPointEventFuncType_Transfer)
		{
			return true;
		}
		int funcTypeParam = m_config.FuncTypeParam;
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(funcTypeParam);
		if (configDataWorldMapInfo == null)
		{
			return true;
		}
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(configDataWorldMapInfo.GroupId);
		if (configDataWorldGroupInfo == null)
		{
			return true;
		}
		if (configDataWorldGroupInfo.Progress.Count == 0)
		{
			return true;
		}
		foreach (IntPair item in configDataWorldGroupInfo.Progress)
		{
			if (!m_dc._0024fmE(item.Key, p2))
			{
				return true;
			}
		}
		p1 = 3114;
		return false;
	}

	public override bool _0024boE()
	{
		return true;
	}

	public override bool _0024BoE(byte p1 = 0)
	{
		return true;
	}
}
