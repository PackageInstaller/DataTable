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

	public void AddItem(UnchartedGroupItemInfo p1)
	{
		p1.groupInfo = this;
		itemInfoList.Add(p1);
	}

	public virtual void UpdateState(List<int> p1)
	{
		isOpened = false;
		foreach (UnchartedGroupItemInfo itemInfo in itemInfoList)
		{
			itemInfo.UpdateState(p1);
			if (!isOpened && itemInfo.isOpened)
			{
				isOpened = true;
			}
		}
	}

	public void UpdateState()
	{
		List<int> p = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024yYD(secretsType);
		UpdateState(p);
	}
}
