using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFengShenBase
{
	ConfigDataFengShenEntryInfo _0024KuD();

	bool _0024luD(int p1, int p2, out int p3);

	bool _0024LuD(out int p1);

	bool _0024muD(int p1, out int p2);

	bool _0024MuD(int p1, int p2, bool p3, out int p4);

	bool _0024nuD(int p1, int p2, bool p3, out int p4);

	bool _0024NuD(int p1, out int p2);

	bool _0024ouD(out int p1);

	bool _0024OuD(List<int> p1, out int p2);

	bool _0024puD(out int p1);

	bool _0024HUD(int p1, out int p2);

	void _0024iUD(int p1);

	bool _0024IUD(List<int> p1, int p2, out int p3);

	IStaticActor _0024QuD(int p1);

	IEnumerable<IStaticActor> _0024ruD();

	int _0024RuD();

	IEnumerable<FengShenTrainingPropertyType> _0024PuD(int p1);

	IEnumerable<int> _0024quD(int p1);

	bool _0024GUD(int p1, int p2, int p3, out int p4);

	void _0024hUD(int p1, int p2, int p3);
}
