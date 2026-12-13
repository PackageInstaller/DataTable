using System.Collections.Generic;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerClimbTowerBase
{
	IEnumerable<int> _0024NID();

	bool _0024oID(int _1);

	IClimbTowerGame _0024OID(int _1);

	IEnumerable<IClimbTowerGame> _0024pID();

	bool _0024PID(int _1);

	bool _0024qID(int _1, List<int> _1, int _1, List<int> _1, out int _1);

	void _0024QID(ClimbTowerSingleGameInfo _1);

	bool _0024rID(int _1, out int _1);

	void _0024RID(int _1);

	bool _0024sID(int _1, int _1, out int _1);

	void _0024SID(int _1, int _1, ClimbTowerEventInfo _1);

	bool _0024tID(int _1, int _1, out int _1);

	void _0024TID(int _1, int _1);

	bool _0024uID(int _1, int _1, int _1, out int _1);

	void _0024UID(int _1, int _1, int _1);

	bool _0024vID(int _1, int _1, out int _1);

	bool _0024VID(int _1, int _1, ClimbTowerCompletedWayPointEventParam _1, out int _1);

	void _0024Kqd(int _1, int _1, ClimbTowerCompletedWayPointEventResult _1);

	bool _0024wID(int _1, int _1);

	bool _0024WID(int _1, out int _1);

	void _0024xID(int _1, int _1);

	int _0024XID(int _1);

	int _0024yID(int _1);

	bool _0024YID(int _1, out int _1);

	void _0024zID(int _1);
}
