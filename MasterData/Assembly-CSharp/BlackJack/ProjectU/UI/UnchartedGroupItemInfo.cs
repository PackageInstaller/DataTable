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

	public virtual void UpdateState(List<int> _1)
	{
		isOpened = _1?.Contains(id) ?? false;
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		isUnlocked = projectUPlayerContext.GamePlayer._0024fSD(secretsType, id);
		isCompleted = projectUPlayerContext.GamePlayer._0024hSD(secretsType, id);
	}

	public static int SortByLevel(UnchartedGroupItemInfo _1, UnchartedGroupItemInfo _1)
	{
		int num = _1.level.CompareTo(_1.level);
		if (num == 0)
		{
			num = _1.id.CompareTo(_1.id);
		}
		return num;
	}
}
