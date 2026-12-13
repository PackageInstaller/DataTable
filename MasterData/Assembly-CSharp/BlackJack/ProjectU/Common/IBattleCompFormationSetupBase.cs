using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFormationSetupBase : IBattleCompBase, IBattleFormationSetupBase
{
	bool _0024FtC();

	void _0024pSC();

	int _0024PSC(BattleTeamType _1);

	Dictionary<string, List<int>> _0024SSC();

	bool _0024tSC(ControllerId _1, long _1, out int _1);

	bool _0024TSC();

	long _0024XSC();

	DateTime _0024ySC();

	List<ControllerId> _0024uSC();

	int _0024USC(ControllerId _1);

	bool _0024vSC(ControllerId _1, List<int> _1, out int _1);

	bool _0024VSC(ControllerId _1, List<int> _1, out int _1);

	void _0024wSC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1);

	void _0024WSC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1);

	void _0024xSC(ControllerId _1, List<int> _1);

	void _0024AtC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1);

	bool _0024btC(ControllerId _1, List<int> _1, long _1, out int _1);
}
