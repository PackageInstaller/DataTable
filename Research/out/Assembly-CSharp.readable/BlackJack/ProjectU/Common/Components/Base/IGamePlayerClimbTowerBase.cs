using System.Collections.Generic;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerClimbTowerBase
{
	IEnumerable<int> _0024FpD();

	bool _0024gpD(int p1);

	IClimbTowerGame _0024GpD(int p1);

	IEnumerable<IClimbTowerGame> _0024hpD();

	bool _0024HpD(int p1);

	bool _0024ipD(int p1, List<int> p2, int p3, List<int> p4, out int p5);

	void _0024IpD(ClimbTowerSingleGameInfo p1);

	bool _0024jpD(int p1, out int p2);

	void _0024JpD(int p1);

	bool _0024kpD(int p1, int p2, out int p3);

	void _0024KpD(int p1, int p2, ClimbTowerEventInfo p3);

	bool _0024lpD(int p1, int p2, out int p3);

	void _0024LpD(int p1, int p2);

	bool _0024mpD(int p1, int p2, int p3, out int p4);

	void _0024MpD(int p1, int p2, int p3);

	bool _0024npD(int p1, int p2, out int p3);

	bool _0024NpD(int p1, int p2, ClimbTowerCompletedWayPointEventParam p3, out int p4);

	void _0024QVd(int p1, int p2, ClimbTowerCompletedWayPointEventResult p3);

	bool _0024opD(int p1, int p2);

	bool _0024OpD(int p1, out int p2);

	void _0024ppD(int p1, int p2);

	int _0024PpD(int p1);

	int _0024qpD(int p1);

	bool _0024QpD(int p1, out int p2);

	void _0024rpD(int p1);
}
