using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFaBaoConditionBase
{
	bool _0024ITD(IFaBaoActor p1, FaBaoCondInfo p2, out int p3);

	bool _0024jTD(IFaBaoActor p1, List<FaBaoCondInfo> p2, out int p3);
}
