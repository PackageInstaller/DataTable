using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompGodDemon : ICommonActorComp, ICommonActorGodDemon
{
	CharInstanceGodDemonRefInfo _0024kJC();

	Dictionary<ActorSign, int> _0024KJC(bool _1, List<int> _1);

	bool _0024lJC(bool _1, List<int> _1, out int _1);
}
