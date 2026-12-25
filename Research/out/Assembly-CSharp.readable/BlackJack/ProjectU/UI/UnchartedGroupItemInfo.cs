using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public abstract class UnchartedGroupItemInfo
{
	public bool isUnlocked;

	public bool isOpened;

	public bool isCompleted;

	public UnchartedGroupInfo groupInfo;

	public SecretsCopyType secretsType => UnchartedUIUtility.AdaptSecretsCopyType(funcType);

	public abstract GameFunctionType funcType { get; }

	public abstract int id { get; }

	public abstract string name { get; }

	public abstract int level { get; }

	public abstract int energyCost { get; }

	public virtual void UpdateState(List<int> p1)
	{
		isOpened = p1?.Contains(id) ?? false;
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		isUnlocked = projectUPlayerContext.GamePlayer._0024YYD(secretsType, id);
		isCompleted = projectUPlayerContext.GamePlayer._0024AzD(secretsType, id);
	}

	public static int SortByLevel(UnchartedGroupItemInfo p1, UnchartedGroupItemInfo p2)
	{
		int num = p1.level.CompareTo(p2.level);
		if (num == 0)
		{
			num = p1.id.CompareTo(p2.id);
		}
		return num;
	}
}
