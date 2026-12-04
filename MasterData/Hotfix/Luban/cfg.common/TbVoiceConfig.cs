using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbVoiceConfig : BaseTable
{
	private readonly Dictionary<int, VoiceConfig> _dataMap;

	private readonly List<VoiceConfig> _dataList;

	public Dictionary<int, VoiceConfig> DataMap => _dataMap;

	public List<VoiceConfig> DataList => _dataList;

	public VoiceConfig this[int key] => _dataMap[key];

	public TbVoiceConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, VoiceConfig>();
		_dataList = new List<VoiceConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			VoiceConfig voiceConfig = VoiceConfig.DeserializeVoiceConfig(_buf);
			_dataList.Add(voiceConfig);
			_dataMap.Add(voiceConfig.Id, voiceConfig);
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

	public VoiceConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public VoiceConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (VoiceConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
