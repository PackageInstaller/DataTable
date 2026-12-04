#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class OriginalSceneConfigRecord_Interact : OriginalSceneConfigBase
{
	private List<InteractSingalConfig> _InteractsConfig = new List<InteractSingalConfig>();

	private Dictionary<string, List<InteractSingalConfig>> _EventToSpawnEditorCfgDic = new Dictionary<string, List<InteractSingalConfig>>();

	private Dictionary<int, List<InteractSingalConfig>> mAreaToSpawnEditorCfgDic = new Dictionary<int, List<InteractSingalConfig>>();

	private Dictionary<string, float> _publicCDEditorCfgDic = new Dictionary<string, float>();

	public List<InteractSingalConfig> InteractsConfig => _InteractsConfig;

	public Dictionary<string, List<InteractSingalConfig>> EventToSpawnEditorCfgDic => _EventToSpawnEditorCfgDic;

	public Dictionary<int, List<InteractSingalConfig>> AreaToSpawnEditorCfgDic => mAreaToSpawnEditorCfgDic;

	public Dictionary<string, float> PublicCDEditorCfgDic => _publicCDEditorCfgDic;

	public void Init(InteractsConfig _configCollector)
	{
		Clear();
		if (_configCollector == null)
		{
			return;
		}
		_InteractsConfig = _configCollector.m_InteractsConfig;
		foreach (InteractSingalConfig item in _configCollector.m_InteractsConfig)
		{
			if (item == null)
			{
				continue;
			}
			string eventName = item.EventName;
			if (!_EventToSpawnEditorCfgDic.ContainsKey(eventName))
			{
				_EventToSpawnEditorCfgDic.Add(eventName, new List<InteractSingalConfig>());
			}
			_EventToSpawnEditorCfgDic[eventName].Add(item);
			int belongExportAreaId = item._BelongExportAreaId;
			if (!mAreaToSpawnEditorCfgDic.TryGetValue(belongExportAreaId, out List<InteractSingalConfig> value))
			{
				value = CollectionPool<List<InteractSingalConfig>, InteractSingalConfig>.Get();
				mAreaToSpawnEditorCfgDic.Add(belongExportAreaId, value);
			}
			value.Add(item);
			if (item.PublicCD > 0f)
			{
				if (!_publicCDEditorCfgDic.TryGetValue(eventName, out var value2))
				{
					_publicCDEditorCfgDic.Add(eventName, item.PublicCD);
				}
				else
				{
					Log.Error($"[OriginalSceneConfigRecord_Interact] 注意，本图有事件{eventName}下交互物cd重复配置问题，已按照第一个共用cd[{value2}]进行设置");
				}
			}
		}
		foreach (List<InteractSingalConfig> value3 in mAreaToSpawnEditorCfgDic.Values)
		{
			LevelUtils.ShuffleList(value3);
		}
	}

	public void Clear()
	{
		_InteractsConfig.Clear();
		_EventToSpawnEditorCfgDic.Clear();
		mAreaToSpawnEditorCfgDic.Clear();
	}

	public List<InteractSingalConfig> GetOriginalConfigListByEventName(string _eventName)
	{
		EventToSpawnEditorCfgDic.TryGetValue(_eventName, out List<InteractSingalConfig> value);
		return value;
	}

	public List<InteractSingalConfig> GetOriginalConfigListByAreaId(int _areaId)
	{
		AreaToSpawnEditorCfgDic.TryGetValue(_areaId, out List<InteractSingalConfig> value);
		return value;
	}
}
