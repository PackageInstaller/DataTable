using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAugmentedRealityViewDescribeLevelMission : BaseTable
{
	private readonly Dictionary<long, AugmentedRealityViewDescribeLevelMission> _dataMap;

	private readonly List<AugmentedRealityViewDescribeLevelMission> _dataList;

	public Dictionary<long, AugmentedRealityViewDescribeLevelMission> DataMap => _dataMap;

	public List<AugmentedRealityViewDescribeLevelMission> DataList => _dataList;

	public AugmentedRealityViewDescribeLevelMission this[long key] => _dataMap[key];

	public TbAugmentedRealityViewDescribeLevelMission(ByteBuf _buf)
	{
		_dataMap = new Dictionary<long, AugmentedRealityViewDescribeLevelMission>();
		_dataList = new List<AugmentedRealityViewDescribeLevelMission>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AugmentedRealityViewDescribeLevelMission augmentedRealityViewDescribeLevelMission = AugmentedRealityViewDescribeLevelMission.DeserializeAugmentedRealityViewDescribeLevelMission(_buf);
			_dataList.Add(augmentedRealityViewDescribeLevelMission);
			_dataMap.Add(augmentedRealityViewDescribeLevelMission.LevelGroupId, augmentedRealityViewDescribeLevelMission);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public AugmentedRealityViewDescribeLevelMission GetOrDefault(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AugmentedRealityViewDescribeLevelMission Get(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AugmentedRealityViewDescribeLevelMission data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
