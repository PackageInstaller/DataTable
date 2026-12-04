using System.Collections.Generic;

namespace CustomGamePlay;

public class OriginalSceneConfigRecord_CompositeOrgan : OriginalSceneConfigBase
{
	private List<CompositeOrganSingleConfig> mStaticSingleConfigList = new List<CompositeOrganSingleConfig>();

	private List<CompositeOrganSingleConfig> mSingleConfigList = new List<CompositeOrganSingleConfig>();

	private Dictionary<string, List<CompositeOrganSingleConfig>> mEventToSingleListDic = new Dictionary<string, List<CompositeOrganSingleConfig>>();

	public List<CompositeOrganSingleConfig> StaticSingleConfigList => mStaticSingleConfigList;

	public List<CompositeOrganSingleConfig> SingleConfigList => mSingleConfigList;

	public Dictionary<string, List<CompositeOrganSingleConfig>> EventToSingleListDic => mEventToSingleListDic;

	public void Init(CompositeOrganConfigCollector _cfgCollector)
	{
		Clear();
		if (_cfgCollector == null)
		{
			return;
		}
		mSingleConfigList = _cfgCollector.SingleConfigList;
		foreach (CompositeOrganSingleConfig mSingleConfig in mSingleConfigList)
		{
			if (mSingleConfig != null)
			{
				string eventName = mSingleConfig.EventName;
				if (!mEventToSingleListDic.ContainsKey(eventName))
				{
					mEventToSingleListDic.Add(eventName, new List<CompositeOrganSingleConfig>());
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

	public List<CompositeOrganSingleConfig> GetOriginalConfigListByEventName(string _eventName)
	{
		mEventToSingleListDic.TryGetValue(_eventName, out List<CompositeOrganSingleConfig> value);
		return value;
	}
}
