using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorPool
{
	IEnumerable<IStaticActor> _0024QQd();

	bool _0024SQd(int p1);

	IStaticActor _0024tQd(int p1);

	IStaticActor _0024RQd(int p1);

	bool _0024sQd(out EquipSeparatorType p1);

	bool _0024rQd(StaticActorPoolType p1);
}
