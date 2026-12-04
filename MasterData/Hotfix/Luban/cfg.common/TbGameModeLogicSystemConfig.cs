using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameModeLogicSystemConfig : BaseTable
{
	private readonly Dictionary<int, TbGameModeLogicSystemCfg> _dataMap;

	private readonly List<TbGameModeLogicSystemCfg> _dataList;

	public Dictionary<int, TbGameModeLogicSystemCfg> DataMap => _dataMap;

	public List<TbGameModeLogicSystemCfg> DataList => _dataList;

	public TbGameModeLogicSystemCfg this[int key] => _dataMap[key];

	public TbGameModeLogicSystemConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TbGameModeLogicSystemCfg>();
		_dataList = new List<TbGameModeLogicSystemCfg>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TbGameModeLogicSystemCfg tbGameModeLogicSystemCfg = TbGameModeLogicSystemCfg.DeserializeTbGameModeLogicSystemCfg(_buf);
			_dataList.Add(tbGameModeLogicSystemCfg);
			_dataMap.Add(tbGameModeLogicSystemCfg.Id, tbGameModeLogicSystemCfg);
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

	public TbGameModeLogicSystemCfg GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TbGameModeLogicSystemCfg Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TbGameModeLogicSystemCfg data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
