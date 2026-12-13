using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompReferee : IBattleCompBase, IBattleEventProcessor
{
	bool _0024lad();

	BattleTeamType? _0024Lad();

	void _0024mad(BattleTeamType _1);

	void _0024Mad(bool _1);

	void _0024nad(ControllerId _1, GiveUpType _1, bool _1);

	bool _0024Nad(ControllerId _1);

	bool _0024oad();

	bool _0024Oad(BattleCamp _1);

	bool _0024pad();

	string _0024Pad();

	List<ConfigDataBattleWinConditionInfo> _0024qad();

	string _0024Qad();

	List<ConfigDataBattleWinConditionInfo> _0024rad();

	void _0024Rad(BattleCamp _1, ConfigDataWinCondAndDesc _1);

	int _0024Jad();
}
