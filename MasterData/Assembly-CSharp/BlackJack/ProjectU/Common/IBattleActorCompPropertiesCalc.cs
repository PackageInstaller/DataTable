using System;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompPropertiesCalc : IBattleActorComp, ICommonActorComp, IActorCompPropertiesCalc, IPropertiesGet, IPropertiesCalculater, IPropertiesProvider, IBattleActorPropertiesCalc
{
	void _0024hpC(int _1 = 0);

	void _0024HpC(Action<int> _1);
}
