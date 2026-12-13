using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompProgressRewardBase : IGamePlayerComp, IGamePlayerProgressRewardBase
{
	void _0024Wke(ProgressRewardType _1, Func<int, int> _1);

	void _0024xke(ProgressRewardType _1);
}
