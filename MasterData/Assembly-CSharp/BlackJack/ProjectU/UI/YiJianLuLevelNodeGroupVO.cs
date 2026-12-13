using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class YiJianLuLevelNodeGroupVO
{
	public int Group { get; private set; }

	public YiJianLuLevelNodeVO[] NodeVOs { get; private set; }

	public YiJianLuLevelNodeGroupVO(int _1)
	{
		Group = _1;
		NodeVOs = new YiJianLuLevelNodeVO[3];
	}

	public bool AddNode(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1.GetNodeGroup() != Group)
		{
			return false;
		}
		int num = ConvertLocationToIndex(_1.GetNodeLocation());
		if (NodeVOs.IsIndexValid(num))
		{
			NodeVOs[num] = new YiJianLuLevelNodeVO(_1, num);
			return true;
		}
		return false;
	}

	public YiJianLuLevelNodeVO GetNodeByLevelId(int _1)
	{
		YiJianLuLevelNodeVO[] nodeVOs = NodeVOs;
		foreach (YiJianLuLevelNodeVO yiJianLuLevelNodeVO in nodeVOs)
		{
			if (yiJianLuLevelNodeVO != null && yiJianLuLevelNodeVO.LevelInfo.ID == _1)
			{
				return yiJianLuLevelNodeVO;
			}
		}
		return null;
	}

	public YiJianLuLevelNodeVO GetNodeByIndex(int _1)
	{
		if (NodeVOs.IsIndexValid(_1))
		{
			return NodeVOs[_1];
		}
		return null;
	}

	public YiJianLuLevelNodeVO GetNodeByViewType(YiJianLuLevelNodeViewType _1)
	{
		YiJianLuLevelNodeVO[] nodeVOs = NodeVOs;
		foreach (YiJianLuLevelNodeVO yiJianLuLevelNodeVO in nodeVOs)
		{
			if (yiJianLuLevelNodeVO != null && yiJianLuLevelNodeVO.LevelInfo.GetNodeViewType() == _1)
			{
				return yiJianLuLevelNodeVO;
			}
		}
		return null;
	}

	public static int ConvertLocationToIndex(int _1)
	{
		return _1 switch
		{
			1 => 0, 
			0 => 1, 
			2 => 2, 
			_ => -1, 
		};
	}
}
