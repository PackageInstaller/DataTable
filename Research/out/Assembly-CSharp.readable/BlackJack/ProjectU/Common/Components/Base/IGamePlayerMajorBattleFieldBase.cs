using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerMajorBattleFieldBase
{
	bool _0024fDe(int p1, int p2, out int p3);

	bool _0024FDe(int p1, int p2, List<int> p3, out int p4);

	bool _0024gDe(int p1, out int p2);

	bool _0024GDe(int p1, int p2, List<int> p3, out int p4);

	bool _0024hDe(int p1, int p2, out int p3);

	bool _0024HDe(int p1, int p2, out int p3);

	bool _0024iDe(int p1, out int p2);

	bool _0024IDe(int p1, int p2, List<int> p3, out int p4, out int p5);

	long _0024jDe(int p1);

	bool _0024JDe(int p1, List<int> p2, List<int> p3, out int p4);

	bool _0024kDe(int p1, out MajorBattleFieldMap p2, out int p3);

	bool _0024KDe(int p1, int p2, out int p3, out int p4);

	bool _0024lDe(int p1, int p2, out int p3, out int p4);

	IEnumerable<MajorBattleFieldEntryInfo> _0024LDe();

	bool _0024mDe(int p1, int p2, out int p3, out int p4);

	bool _0024MDe(int p1, int p2, out List<int> p3, out int p4);

	bool _0024nDe(int p1, int p2, out List<MajorBattleFieldReachableGridInfo> p3, out int p4);

	bool _0024NDe(int p1, int p2, int p3, out List<MajorBattleFieldReachableGridInfo> p4, out bool p5, out int p6);

	MajorBattleFieldEntryInfo _0024ODe(int p1);

	MajorBattleFieldRunInfo _0024pDe(int p1);

	MajorBattleFieldTeamInfo _0024PDe(int p1, int p2);

	MajorBattleFieldGridInfo _0024qDe(int p1, int p2);

	bool _0024QDe(int p1, int p2, out int p3, out int p4);

	bool _0024rDe(int p1, int p2, out List<BattleNpcInitInfo> p3, out int p4);
}
