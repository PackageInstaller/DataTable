using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public abstract class UnchartedGroupInfo
{
	public List<UnchartedGroupItemInfo> itemInfoList = new List<UnchartedGroupItemInfo>();

	public bool isOpened;

	public SecretsCopyType secretsType => UnchartedUIUtility.AdaptSecretsCopyType(funcType);

	public abstract GameFunctionType funcType { get; }

	public abstract int id { get; }

	public abstract string name { get; }

	public virtual bool canTeamWork => false;

	public void AddItem(UnchartedGroupItemInfo _1)
	{
		_1.groupInfo = this;
		itemInfoList.Add(_1);
	}

	public virtual void UpdateState(List<int> _1)
	{
		isOpened = false;
		foreach (UnchartedGroupItemInfo itemInfo in itemInfoList)
		{
			itemInfo.UpdateState(_1);
			if (!isOpened && itemInfo.isOpened)
			{
				isOpened = true;
			}
		}
	}

	public void UpdateState()
	{
		List<int> list = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024ESD(secretsType);
		UpdateState(list);
	}
}
