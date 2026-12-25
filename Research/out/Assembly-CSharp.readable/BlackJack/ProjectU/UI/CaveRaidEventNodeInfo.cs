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

	public override void Init(int p1)
	{
		config = ConfigDataLoader.Instance.GetConfigDataMountainEventNodeInfo(p1);
	}

	public override void SetInfo(MountainNodeInfo p1)
	{
		info = p1 as MountainEventNodeInfo;
	}
}
