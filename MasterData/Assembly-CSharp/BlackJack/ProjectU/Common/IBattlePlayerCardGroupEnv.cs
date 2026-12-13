using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattlePlayerCardGroupEnv
{
	BattleSouShenCard _0024ARC(int _1);

	IBattleActorEnv _0024bRC();

	int _0024iRC(int _1);

	void _0024BRC(int _1);

	int _0024cRC();

	BattleType _0024CRC();

	void _0024ZrC(ControllerId _1, int _1, SouShenCardSrcType _1);

	SouShenCardStat _0024KRC(int _1);

	void _0024lRC(SouShenCardStat _1);

	void _0024kRC(ControllerId _1, int _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null);

	void _0024dRC(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024DRC(Func<ControllerId, BattleSouShenCard, bool> _1);

	IBattleCompProcessQueue _0024eRC();

	PlayCardLock _0024ERC();

	IEnumerable<BattleSouShenCard> _0024zrC(ControllerId _1, DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true);

	List<BattleSouShenCard> _0024HRC(int _1, Predicate<ConfigDataSouShenCardInfo> _1);

	void _0024aRC(ControllerId _1, BattleSouShenCard _1, SouShenCardSrcType _1, int _1 = -1, bool _1 = true);

	BattleActorSouShenMonsterRefiner _0024fRC(ControllerId _1);

	void _0024IRC(ControllerId _1, int _1);

	void _0024jRC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1);

	void _0024JRC(ControllerId _1, int _1);

	int _0024FRC(ControllerId _1);

	int _0024gRC(ControllerId _1);

	bool _0024AsC();
}
