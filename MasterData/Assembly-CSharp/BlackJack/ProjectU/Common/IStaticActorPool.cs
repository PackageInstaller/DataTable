using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorPool
{
	IEnumerable<IStaticActor> _0024Lld();

	bool _0024Nld(int _1);

	IStaticActor _0024old(int _1);

	IStaticActor _0024Mld(int _1);

	bool _0024nld(out EquipSeparatorType _1);

	bool _0024mld(StaticActorPoolType _1);
}
