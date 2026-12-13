using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFormationSetupBase : IBattleCompBase, IBattleFormationSetupBase
{
	bool _0024iXC();

	void _0024RxC();

	int _0024sxC(BattleTeamType _1);

	Dictionary<string, List<int>> _0024vxC();

	bool _0024VxC(ControllerId _1, long _1, out int _1);

	bool _0024wxC();

	long _0024aXC();

	DateTime _0024AXC();

	List<ControllerId> _0024WxC();

	int _0024xxC(ControllerId _1);

	bool _0024XxC(ControllerId _1, List<int> _1, out int _1);

	bool _0024yxC(ControllerId _1, List<int> _1, out int _1);

	void _0024YxC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1);

	void _0024zxC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1);

	void _0024ZxC(ControllerId _1, List<int> _1);

	void _0024dXC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1);

	bool _0024DXC(ControllerId _1, List<int> _1, long _1, out int _1);
}
