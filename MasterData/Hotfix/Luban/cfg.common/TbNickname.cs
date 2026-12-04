using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbNickname : BaseTable
{
	private readonly Dictionary<int, NicknameConfig> _dataMap;

	private readonly List<NicknameConfig> _dataList;

	public Dictionary<int, NicknameConfig> DataMap => _dataMap;

	public List<NicknameConfig> DataList => _dataList;

	public NicknameConfig this[int key] => _dataMap[key];

	public TbNickname(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, NicknameConfig>();
		_dataList = new List<NicknameConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			NicknameConfig nicknameConfig = NicknameConfig.DeserializeNicknameConfig(_buf);
			_dataList.Add(nicknameConfig);
			_dataMap.Add(nicknameConfig.Id, nicknameConfig);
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

	public NicknameConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public NicknameConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (NicknameConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
