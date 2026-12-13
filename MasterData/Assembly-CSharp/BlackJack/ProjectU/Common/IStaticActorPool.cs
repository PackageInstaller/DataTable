using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorPool
{
	IEnumerable<IStaticActor> _0024OPd();

	bool _0024QPd(int _1);

	IStaticActor _0024rPd(int _1);

	IStaticActor _0024PPd(int _1);

	bool _0024qPd(out EquipSeparatorType _1);

	bool _0024pPd(StaticActorPoolType _1);
}
