using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishGroupTable : TDBaseTable<TDFishGroupTable, TDFishGroup, int>
{
	private Dictionary<int, List<TDFishGroup>> _groupData = new Dictionary<int, List<TDFishGroup>>();

	private bool _isGroupDataInitialized;

	protected override string tableName => "fish_group";

	protected override string fingerprint => "f9e07e37a2e819216dccdfb968c8e2b2";

	protected override void ClearExtend()
	{
		_groupData.Clear();
		_isGroupDataInitialized = false;
	}

	private void InitGroupData()
	{
		if (_isGroupDataInitialized)
		{
			return;
		}
		_groupData.Clear();
		TDFishGroupTable instance = TDBaseTable<TDFishGroupTable, TDFishGroup, int>.GetInstance();
		if (instance != null)
		{
			foreach (KeyValuePair<int, TDFishGroup> item in instance)
			{
				TDFishGroup value = item.Value;
				int fishGroup = value.fishGroup;
				if (!_groupData.ContainsKey(fishGroup))
				{
					_groupData.set_Item(fishGroup, new List<TDFishGroup>());
				}
				_groupData.get_Item(fishGroup).Add(value);
			}
		}
		_isGroupDataInitialized = true;
	}

	public List<TDFishGroup> GetGroupData(int groupId)
	{
		InitGroupData();
		if (_groupData.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return null;
	}

	public List<int> GetGroupFish(int groupId)
	{
		InitGroupData();
		List<int> list = new List<int>();
		if (_groupData.TryGetValue(groupId, out var value))
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (TDFishGroup item in value)
			{
				if (item.fishId != 0)
				{
					hashSet.Add(item.fishId);
				}
			}
			list.AddRange(hashSet);
		}
		return list;
	}

	public Dictionary<int, int> GetGroupFishWithWeight(int groupId)
	{
		InitGroupData();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_groupData.TryGetValue(groupId, out var value))
		{
			foreach (TDFishGroup item in value)
			{
				if (item.fishId != 0)
				{
					if (dictionary.ContainsKey(item.fishId))
					{
						dictionary.get_Item(item.fishId) += item.weight;
					}
					else
					{
						dictionary.set_Item(item.fishId, item.weight);
					}
				}
			}
		}
		return dictionary;
	}

	protected override TDFishGroup OnGenData(TDFishGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "fishGroup", 1 },
			{ "fishId", 2 },
			{ "weight", 3 }
		};
	}
}
