using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompBotGameBase : IGamePlayerComp, IGamePlayerBotGameBase
{
	IEnumerable<IStaticActor> _0024CLD(int p1);

	IStaticActor _0024dLD(int p1, int p2);
}
