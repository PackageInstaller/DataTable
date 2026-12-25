using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompInnerPower : ICommonActorInnerPower, ICommonActorComp
{
	void _0024PpC(InnerPowerBranch p1, int p2);

	IEnumerable<int> _0024qpC(bool p1, bool p2 = false);

	void _0024QpC(Dictionary<PropertiesId, int> p1);

	void _0024rpC(Action p1);

	void _0024RpC(Action p1);

	IEnumerable<int> GetInnerForceArcaneSkills(bool p1);

	Dictionary<InnerPowerBranch, int> GetBranch2Level();

	int _0024tpC();
}
