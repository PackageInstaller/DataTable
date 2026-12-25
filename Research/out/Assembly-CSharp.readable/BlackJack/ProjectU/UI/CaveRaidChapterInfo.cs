using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CaveRaidChapterInfo
{
	public ConfigDataMountainChapterInfo config;

	public List<CaveRaidNodeInfo> nodeInfoList = new List<CaveRaidNodeInfo>();

	public int index;

	public bool isLast;

	public int id => config.ID;

	public void Init(ConfigDataMountainChapterInfo p1, int p2)
	{
		config = p1;
		index = p2;
		foreach (ConfigMountainNodeInfo node in p1.Nodes)
		{
			CaveRaidNodeInfo caveRaidNodeInfo = null;
			switch (node.NodeType)
			{
			case MountainNodeType.MountainNodeType_Battle:
				caveRaidNodeInfo = new CaveRaidBattleNodeInfo();
				break;
			case MountainNodeType.MountainNodeType_Event:
				caveRaidNodeInfo = new CaveRaidEventNodeInfo();
				break;
			}
			if (caveRaidNodeInfo != null)
			{
				caveRaidNodeInfo.Init(node.Id);
				nodeInfoList.Add(caveRaidNodeInfo);
			}
		}
	}
}
