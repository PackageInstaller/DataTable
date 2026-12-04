using System.Collections.Generic;

namespace CustomGamePlay;

public class OriginalSceneConfigRecord_DriftPlatform : OriginalSceneConfigBase
{
	private List<SingleDriftPlatformConfig> mStaticSingleConfigList = new List<SingleDriftPlatformConfig>();

	private List<SingleDriftPlatformConfig> mSingleConfigList = new List<SingleDriftPlatformConfig>();

	private Dictionary<string, List<SingleDriftPlatformConfig>> mEventToSingleListDic = new Dictionary<string, List<SingleDriftPlatformConfig>>();

	public List<SingleDriftPlatformConfig> DriftPlatformConfig => mSingleConfigList;

	public List<SingleDriftPlatformConfig> StaticSingleConfigList => mStaticSingleConfigList;

	public Dictionary<string, List<SingleDriftPlatformConfig>> EventToSpawnEditorCfgDic => mEventToSingleListDic;

	public void Init(DriftPlatformConfigCollector _cfgCollector)
	{
		Clear();
		if (_cfgCollector == null)
		{
			return;
		}
		mSingleConfigList = _cfgCollector.Configs;
		foreach (SingleDriftPlatformConfig mSingleConfig in mSingleConfigList)
		{
			if (mSingleConfig != null)
			{
				string eventName = mSingleConfig.EventName;
				if (!mEventToSingleListDic.ContainsKey(eventName))
				{
					mEventToSingleListDic.Add(eventName, new List<SingleDriftPlatformConfig>());
				}
				mEventToSingleListDic[eventName].Add(mSingleConfig);
				if (!mSingleConfig.IsDynamic)
				{
					mStaticSingleConfigList.Add(mSingleConfig);
				}
			}
		}
	}

	public void Clear()
	{
		mStaticSingleConfigList.Clear();
		mSingleConfigList.Clear();
		mEventToSingleListDic.Clear();
	}

	public List<SingleDriftPlatformConfig> GetOriginalConfigListByEventName(string _eventName)
	{
		EventToSpawnEditorCfgDic.TryGetValue(_eventName, out List<SingleDriftPlatformConfig> value);
		return value;
	}
}
