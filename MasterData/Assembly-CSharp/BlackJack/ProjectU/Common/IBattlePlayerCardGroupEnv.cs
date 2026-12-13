using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattlePlayerCardGroupEnv
{
	BattleSouShenCard _0024dwC(int _1);

	IBattleActorEnv _0024DwC();

	int _0024KwC(int _1);

	void _0024ewC(int _1);

	int _0024EwC();

	BattleType _0024fwC();

	void _0024cwC(ControllerId _1, int _1, SouShenCardSrcType _1);

	SouShenCardStat _0024nwC(int _1);

	void _0024NwC(SouShenCardStat _1);

	void _0024MwC(ControllerId _1, int _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null);

	void _0024FwC(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024gwC(Func<ControllerId, BattleSouShenCard, bool> _1);

	IBattleCompProcessQueue _0024GwC();

	PlayCardLock _0024hwC();

	IEnumerable<BattleSouShenCard> _0024BwC(ControllerId _1, DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true);

	List<BattleSouShenCard> _0024kwC(int _1, Predicate<ConfigDataSouShenCardInfo> _1);

	void _0024CwC(ControllerId _1, BattleSouShenCard _1, SouShenCardSrcType _1, int _1 = -1, bool _1 = true);

	BattleActorSouShenMonsterRefiner _0024HwC(ControllerId _1);

	void _0024lwC(ControllerId _1, int _1);

	void _0024LwC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1);

	void _0024mwC(ControllerId _1, int _1);

	int _0024iwC(ControllerId _1);

	int _0024IwC(ControllerId _1);

	bool _0024dWC();
}
