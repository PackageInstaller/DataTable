using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

internal abstract class GamePlotSubEntryShenMoDetailItemBase : UIControllerBase
{
	public abstract int ItemInfoId { get; }

	public abstract Action<int, int> ActionOnItemClick { get; set; }

	public abstract void UpdateView(ConfigDataStorySumItemInfo _1, int _1, int _1);

	public abstract void UpdateProgress(float _1);
}
