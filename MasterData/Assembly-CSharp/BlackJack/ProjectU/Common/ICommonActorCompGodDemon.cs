using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompGodDemon : ICommonActorComp, ICommonActorGodDemon
{
	CharInstanceGodDemonRefInfo _0024GoC();

	Dictionary<ActorSign, int> _0024hoC(bool _1, List<int> _1);

	bool _0024HoC(bool _1, List<int> _1, out int _1);
}
