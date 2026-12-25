using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompProgressRewardBase : IGamePlayerComp, IGamePlayerProgressRewardBase
{
	void _0024LLe(ProgressRewardType p1, Func<int, int> p2);

	void _0024mLe(ProgressRewardType p1);
}
