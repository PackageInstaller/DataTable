using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class YiJianLuLevelNodeGroupVO
{
	public int Group { get; private set; }

	public YiJianLuLevelNodeVO[] NodeVOs { get; private set; }

	public YiJianLuLevelNodeGroupVO(int p1)
	{
		Group = p1;
		NodeVOs = new YiJianLuLevelNodeVO[3];
	}

	public bool AddNode(ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1.GetNodeGroup() != Group)
		{
			return false;
		}
		int num = ConvertLocationToIndex(p1.GetNodeLocation());
		if (NodeVOs.IsIndexValid(num))
		{
			NodeVOs[num] = new YiJianLuLevelNodeVO(p1, num);
			return true;
		}
		return false;
	}

	public YiJianLuLevelNodeVO GetNodeByLevelId(int p1)
	{
		YiJianLuLevelNodeVO[] nodeVOs = NodeVOs;
		foreach (YiJianLuLevelNodeVO yiJianLuLevelNodeVO in nodeVOs)
		{
			if (yiJianLuLevelNodeVO != null && yiJianLuLevelNodeVO.LevelInfo.ID == p1)
			{
				return yiJianLuLevelNodeVO;
			}
		}
		return null;
	}

	public YiJianLuLevelNodeVO GetNodeByIndex(int p1)
	{
		if (NodeVOs.IsIndexValid(p1))
		{
			return NodeVOs[p1];
		}
		return null;
	}

	public YiJianLuLevelNodeVO GetNodeByViewType(YiJianLuLevelNodeViewType p1)
	{
		YiJianLuLevelNodeVO[] nodeVOs = NodeVOs;
		foreach (YiJianLuLevelNodeVO yiJianLuLevelNodeVO in nodeVOs)
		{
			if (yiJianLuLevelNodeVO != null && yiJianLuLevelNodeVO.LevelInfo.GetNodeViewType() == p1)
			{
				return yiJianLuLevelNodeVO;
			}
		}
		return null;
	}

	public static int ConvertLocationToIndex(int p1)
	{
		return p1 switch
		{
			1 => 0, 
			0 => 1, 
			2 => 2, 
			_ => -1, 
		};
	}
}
