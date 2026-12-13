using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class TearlessGateStatInfo
{
	public static Dictionary<int, int> EmptyDict = new Dictionary<int, int>();

	public Dictionary<TearlessGateStatType, int> SingleData = new Dictionary<TearlessGateStatType, int>();

	public Dictionary<TearlessGateStatType, Dictionary<int, int>> KeyValueData = new Dictionary<TearlessGateStatType, Dictionary<int, int>>();

	public void _0024oMb(TearlessGateStatType _1, int _1 = 1)
	{
		if (!SingleData.ContainsKey(_1))
		{
			SingleData.Add(_1, _1);
		}
		else
		{
			SingleData.get_Item(_1) += _1;
		}
	}

	public void _0024OMb(TearlessGateStatType _1, int _1, int _1 = 1)
	{
		if (!KeyValueData.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			KeyValueData.Add(_1, value);
		}
		if (!value.ContainsKey(_1))
		{
			value.Add(_1, _1);
		}
		else
		{
			value.get_Item(_1) += _1;
		}
	}

	public void _0024pMb(TearlessGateStatType _1, int _1)
	{
		if (!SingleData.ContainsKey(_1))
		{
			SingleData.Add(_1, _1);
		}
		else
		{
			SingleData.set_Item(_1, _1);
		}
	}

	public void _0024PMb(TearlessGateStatType _1, int _1, int _1)
	{
		if (!KeyValueData.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			KeyValueData.Add(_1, value);
		}
		if (!value.ContainsKey(_1))
		{
			value.Add(_1, _1);
		}
		else
		{
			value.set_Item(_1, _1);
		}
	}

	public int _0024qMb(TearlessGateStatType _1)
	{
		if (SingleData.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public int _0024QMb(TearlessGateStatType _1, int _1)
	{
		if (KeyValueData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public Dictionary<int, int> _0024rMb(TearlessGateStatType _1)
	{
		if (KeyValueData.TryGetValue(_1, out var value))
		{
			return value;
		}
		return EmptyDict;
	}

	public void _0024RMb(TearlessGateStatType _1)
	{
		KeyValueData.Remove(_1);
	}

	public void _0024sMb()
	{
		SingleData.Clear();
		KeyValueData.Clear();
	}
}
