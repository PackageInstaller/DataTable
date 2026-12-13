using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CaveRaidEventNodeInfo : CaveRaidNodeInfo
{
	public ConfigDataMountainEventNodeInfo config;

	public MountainEventNodeInfo info;

	public List<MountainEventInfo> eventList => info.EventInfos;

	public override MountainNodeType nodeType => MountainNodeType.MountainNodeType_Event;

	public override void Init(int _1)
	{
		config = ConfigDataLoader.Instance.GetConfigDataMountainEventNodeInfo(_1);
	}

	public override void SetInfo(MountainNodeInfo _1)
	{
		info = _1 as MountainEventNodeInfo;
	}
}
