using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerGDTribulationBase
{
	ConfigDataGDTribulationEntryInfo _0024gVD();

	bool _0024iVD(int p1, int p2, int p3, out int p4);

	bool _0024IVD(int p1, int p2, int p3, out int p4);

	bool _0024jVD(int p1, int p2, int p3, out int p4);

	bool _0024JVD(int p1, int p2, out int p3);

	bool _0024kVD(int p1, int p2, out int p3);

	bool _0024KVD(int p1, int p2, int p3, out int p4);

	IStaticActor _0024lVD(int p1, int p2);

	bool _0024GVD(int p1, int p2, out int p3);

	bool _0024hVD(int p1, int p2);

	bool _0024LVD(int p1, int p2, out int p3);

	bool _0024mVD(int p1, int p2, int p3, bool p4, out int p5);

	bool _0024MVD(int p1, int p2, int p3, bool p4, out List<int> p5, out int p6);

	bool _0024nVD(int p1, int p2, out List<int> p3, out int p4);

	bool _0024NVD(int p1, int p2, out int p3);

	bool _0024HVD(int p1);
}
