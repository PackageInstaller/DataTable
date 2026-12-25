using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class TearlessGateStatInfo
{
	public static Dictionary<int, int> EmptyDict = new Dictionary<int, int>();

	public Dictionary<TearlessGateStatType, int> SingleData = new Dictionary<TearlessGateStatType, int>();

	public Dictionary<TearlessGateStatType, Dictionary<int, int>> KeyValueData = new Dictionary<TearlessGateStatType, Dictionary<int, int>>();

	public void _0024unb(TearlessGateStatType p1, int p2 = 1)
	{
		if (!SingleData.ContainsKey(p1))
		{
			SingleData.Add(p1, p2);
		}
		else
		{
			SingleData.get_Item(p1) += p2;
		}
	}

	public void _0024Unb(TearlessGateStatType p1, int p2, int p3 = 1)
	{
		if (!KeyValueData.TryGetValue(p1, out var value))
		{
			value = new Dictionary<int, int>();
			KeyValueData.Add(p1, value);
		}
		if (!value.ContainsKey(p2))
		{
			value.Add(p2, p3);
		}
		else
		{
			value.get_Item(p2) += p3;
		}
	}

	public void _0024vnb(TearlessGateStatType p1, int p2)
	{
		if (!SingleData.ContainsKey(p1))
		{
			SingleData.Add(p1, p2);
		}
		else
		{
			SingleData.set_Item(p1, p2);
		}
	}

	public void _0024Vnb(TearlessGateStatType p1, int p2, int p3)
	{
		if (!KeyValueData.TryGetValue(p1, out var value))
		{
			value = new Dictionary<int, int>();
			KeyValueData.Add(p1, value);
		}
		if (!value.ContainsKey(p2))
		{
			value.Add(p2, p3);
		}
		else
		{
			value.set_Item(p2, p3);
		}
	}

	public int _0024wnb(TearlessGateStatType p1)
	{
		if (SingleData.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public int _0024Wnb(TearlessGateStatType p1, int p2)
	{
		if (KeyValueData.TryGetValue(p1, out var value) && value.TryGetValue(p2, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public Dictionary<int, int> _0024xnb(TearlessGateStatType p1)
	{
		if (KeyValueData.TryGetValue(p1, out var value))
		{
			return value;
		}
		return EmptyDict;
	}

	public void _0024Xnb(TearlessGateStatType p1)
	{
		KeyValueData.Remove(p1);
	}

	public void _0024ynb()
	{
		SingleData.Clear();
		KeyValueData.Clear();
	}
}
