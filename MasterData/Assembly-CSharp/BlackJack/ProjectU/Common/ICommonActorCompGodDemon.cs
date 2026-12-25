using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompGodDemon : ICommonActorComp, ICommonActorGodDemon
{
	CharInstanceGodDemonRefInfo _0024fpC();

	Dictionary<ActorSign, int> _0024FpC(bool p1, List<int> p2);

	bool _0024gpC(bool p1, List<int> p2, out int p3);
}
