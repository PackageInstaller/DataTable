using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompBanPick : IBattleCompBase, IBattleBanPick
{
	void _0024FSC();

	bool _0024gSC();

	bool _0024GSC(ControllerId _1, int _1);

	long _0024hSC();

	void _0024HSC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1);
}
