using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompReferee : IBattleCompBase, IBattleEventProcessor
{
	bool _0024mbd();

	BattleTeamType? _0024Mbd();

	void _0024nbd(BattleTeamType p1);

	void _0024Nbd(bool p1);

	void _0024obd(ControllerId p1, GiveUpType p2, bool p3);

	bool _0024Obd(ControllerId p1);

	bool _0024pbd();

	bool _0024Pbd(BattleCamp p1);

	bool _0024qbd();

	string _0024Qbd();

	List<ConfigDataBattleWinConditionInfo> _0024rbd();

	string _0024Rbd();

	List<ConfigDataBattleWinConditionInfo> _0024sbd();

	void _0024Sbd(BattleCamp p1, ConfigDataWinCondAndDesc p2);

	int _0024Kbd();
}
