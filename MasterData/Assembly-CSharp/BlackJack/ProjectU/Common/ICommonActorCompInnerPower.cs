using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompInnerPower : ICommonActorInnerPower, ICommonActorComp
{
	void _0024roC(InnerPowerBranch _1, int _1);

	IEnumerable<int> _0024RoC(bool _1, bool _1 = false);

	void _0024soC(Dictionary<PropertiesId, int> _1);

	void _0024SoC(Action _1);

	void _0024toC(Action _1);

	IEnumerable<int> _0024ToC(bool _1);

	Dictionary<InnerPowerBranch, int> _0024uoC();

	int _0024UoC();
}
