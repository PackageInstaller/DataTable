using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ICustomizedProviderForEquipSeparator
{
	GameFunctionType _0024OtD();

	bool _0024ptD(int p1, int p2);

	int _0024PtD(int p1);

	int _0024qtD(int p1, int p2);

	void _0024QtD(int p1, int p2, out List<int> p3, out List<int> p4);
}
