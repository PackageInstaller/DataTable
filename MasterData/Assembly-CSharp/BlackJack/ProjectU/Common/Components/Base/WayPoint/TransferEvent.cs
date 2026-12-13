using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class TransferEvent : PointEventBase
{
	public TransferEvent(int _1, IEventDataContainer _1, IEventOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024jME(out int _1, int _1 = 0)
	{
		if (!base._0024jME(out _1, _1))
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
			if (!m_dc._0024NKE(item.Key, _1))
			{
				return true;
			}
		}
		_1 = 3114;
		return false;
	}

	public override bool _0024JME()
	{
		return true;
	}

	public override bool _0024kME(byte _1 = 0)
	{
		return true;
	}
}
