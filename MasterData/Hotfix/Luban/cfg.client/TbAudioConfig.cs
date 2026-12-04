using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbAudioConfig : BaseTable
{
	private readonly Dictionary<int, AudioConfig> _dataMap;

	private readonly List<AudioConfig> _dataList;

	public Dictionary<int, AudioConfig> DataMap => _dataMap;

	public List<AudioConfig> DataList => _dataList;

	public AudioConfig this[int key] => _dataMap[key];

	public TbAudioConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AudioConfig>();
		_dataList = new List<AudioConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AudioConfig audioConfig = AudioConfig.DeserializeAudioConfig(_buf);
			_dataList.Add(audioConfig);
			_dataMap.Add(audioConfig.Id, audioConfig);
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

	public AudioConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AudioConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AudioConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
