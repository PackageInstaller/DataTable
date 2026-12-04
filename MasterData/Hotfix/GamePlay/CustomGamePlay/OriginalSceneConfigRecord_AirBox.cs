using System.Collections.Generic;

namespace CustomGamePlay;

public class OriginalSceneConfigRecord_AirBox : OriginalSceneConfigBase
{
	private bool mInited;

	private List<AirBoxSingleConfig> mFixConfigList = new List<AirBoxSingleConfig>();

	private List<AirBoxSingleConfig> mDynamicConfigList = new List<AirBoxSingleConfig>();

	private Dictionary<int, List<AirBoxSingleConfig>> mGroupConfigDic = new Dictionary<int, List<AirBoxSingleConfig>>();

	public bool Inited => mInited;

	public List<AirBoxSingleConfig> AllFixConficList => mFixConfigList;

	public List<AirBoxSingleConfig> AllDynamicConfigList => mDynamicConfigList;

	public Dictionary<int, List<AirBoxSingleConfig>> GroupConfigDic => mGroupConfigDic;

	public void Init(AirBoxConfigCollector _configCollector)
	{
		Clear();
		if (_configCollector == null || _configCollector.AirBoxList == null)
		{
			return;
		}
		mFixConfigList = _configCollector.AirBoxList.FixAirBoxs;
		mDynamicConfigList = _configCollector.AirBoxList.DynamicAirBoxs;
		foreach (AirBoxSingleConfig mDynamicConfig in mDynamicConfigList)
		{
			if (!mGroupConfigDic.TryGetValue(mDynamicConfig.groupID, out List<AirBoxSingleConfig> value))
			{
				value = new List<AirBoxSingleConfig>();
				mGroupConfigDic.Add(mDynamicConfig.groupID, value);
			}
			value.Add(mDynamicConfig);
		}
		mInited = true;
	}

	public void Clear()
	{
		mFixConfigList.Clear();
		mDynamicConfigList.Clear();
		mGroupConfigDic.Clear();
		mInited = false;
	}

	public List<AirBoxSingleConfig> GetOriginalConfigListByGroupId(int _groupId)
	{
		mGroupConfigDic.TryGetValue(_groupId, out List<AirBoxSingleConfig> value);
		return value;
	}
}
