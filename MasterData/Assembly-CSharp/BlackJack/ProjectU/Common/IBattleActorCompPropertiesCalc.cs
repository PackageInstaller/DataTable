using System;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompPropertiesCalc : IBattleActorComp, ICommonActorComp, IActorCompPropertiesCalc, IPropertiesGet, IPropertiesCalculater, IPropertiesProvider, IBattleActorPropertiesCalc
{
	void _0024FqC(int p1 = 0);

	void _0024gqC(Action<int> p1);
}
