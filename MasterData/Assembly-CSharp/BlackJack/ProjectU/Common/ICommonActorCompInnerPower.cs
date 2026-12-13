using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompInnerPower : ICommonActorInnerPower, ICommonActorComp
{
	void _0024UJC(InnerPowerBranch _1, int _1);

	IEnumerable<int> _0024vJC(bool _1, bool _1 = false);

	void _0024VJC(Dictionary<PropertiesId, int> _1);

	void _0024wJC(Action _1);

	void _0024WJC(Action _1);

	IEnumerable<int> _0024xJC(bool _1);

	Dictionary<InnerPowerBranch, int> _0024XJC();

	int _0024yJC();
}
