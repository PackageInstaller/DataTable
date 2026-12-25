using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFormationSetupBase : IBattleCompBase, IBattleFormationSetupBase
{
	bool _0024IYC();

	void _0024syC();

	int _0024SyC(BattleTeamType p1);

	Dictionary<string, List<int>> _0024VyC();

	bool _0024wyC(ControllerId p1, long p2, out int p3);

	bool _0024WyC();

	long _0024AYC();

	DateTime _0024bYC();

	List<ControllerId> _0024xyC();

	int _0024XyC(ControllerId p1);

	bool _0024yyC(ControllerId p1, List<int> p2, out int p3);

	bool _0024YyC(ControllerId p1, List<int> p2, out int p3);

	void _0024zyC(ControllerId p1, int p2, List<int> p3, List<int> p4, List<CharInstanceInfo> p5);

	void _0024ZyC(ControllerId p1, int p2, List<int> p3, List<int> p4, List<CharInstanceInfo> p5);

	void _0024aYC(ControllerId p1, List<int> p2);

	void _0024DYC(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3);

	bool _0024eYC(ControllerId p1, List<int> p2, long p3, out int p4);
}
