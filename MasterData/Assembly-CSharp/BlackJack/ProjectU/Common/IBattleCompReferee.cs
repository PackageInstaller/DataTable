using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompReferee : IBattleCompBase, IBattleEventProcessor
{
	bool _0024jVC();

	BattleTeamType? _0024JVC();

	void _0024kVC(BattleTeamType _1);

	void _0024KVC(bool _1);

	void _0024lVC(ControllerId _1, GiveUpType _1, bool _1);

	bool _0024LVC(ControllerId _1);

	bool _0024mVC();

	bool _0024MVC(BattleCamp _1);

	bool _0024nVC();

	string _0024NVC();

	List<ConfigDataBattleWinConditionInfo> _0024oVC();

	string _0024OVC();

	List<ConfigDataBattleWinConditionInfo> _0024pVC();

	void _0024PVC(BattleCamp _1, ConfigDataWinCondAndDesc _1);

	int _0024HVC();
}
