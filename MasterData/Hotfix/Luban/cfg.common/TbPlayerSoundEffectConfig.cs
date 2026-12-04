using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPlayerSoundEffectConfig : BaseTable
{
	private readonly Dictionary<int, PlayerSoundEffectConfig> _dataMap;

	private readonly List<PlayerSoundEffectConfig> _dataList;

	public Dictionary<int, PlayerSoundEffectConfig> DataMap => _dataMap;

	public List<PlayerSoundEffectConfig> DataList => _dataList;

	public PlayerSoundEffectConfig this[int key] => _dataMap[key];

	public TbPlayerSoundEffectConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PlayerSoundEffectConfig>();
		_dataList = new List<PlayerSoundEffectConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PlayerSoundEffectConfig playerSoundEffectConfig = PlayerSoundEffectConfig.DeserializePlayerSoundEffectConfig(_buf);
			_dataList.Add(playerSoundEffectConfig);
			_dataMap.Add(playerSoundEffectConfig.ID, playerSoundEffectConfig);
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

	public PlayerSoundEffectConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PlayerSoundEffectConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PlayerSoundEffectConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
