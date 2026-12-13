using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSouShenCardGroup : IBattleCompBase, ISouShenBattleEventListener, IBattlePlayerCardGroupEnv, IBattleSouShenCardEnv, IBattleSouShenCardGroup
{
	void _0024irC(ControllerId _1, SouShenCardGroupInfo _1);

	void _0024IrC();

	void _0024jrC(ControllerId _1, List<BattleSouShenCard> _1, SouShenCardSrcType _1);

	void _0024JrC(ControllerId _1, List<BattleSouShenCard> _1);

	void _0024krC(ControllerId _1, BattleSouShenCard _1);

	void _0024KrC(ControllerId _1, BattleSouShenCard _1);

	void _0024lrC(ControllerId _1, BattleSouShenCard _1);

	void _0024LrC(ControllerId _1, List<int> _1);

	bool _0024mrC(ControllerId _1, List<int> _1, out int _1);

	void _0024MrC(ControllerId _1, int _1);

	void _0024nrC(ControllerId _1);

	ControllerId _0024NrC(ControllerId _1);

	void _0024orC(ControllerId _1, IEnumerable<int> _1);

	List<int> _0024OrC(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1);

	void _0024prC(ControllerId _1, int _1, out int _1);

	void _0024PrC(ControllerId _1, BattleSouShenCard _1);

	void _0024qrC(ControllerId _1, FightCmd _1, BattleSouShenCard _1);

	void _0024QrC(ControllerId _1, FightCmd _1, BattleSouShenCard _1);

	void _0024rrC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null);

	void _0024RrC(ControllerId _1, BattleSouShenCard _1);

	void _0024srC(ControllerId _1, int _1, ISouShenBufOwner _1 = null);

	void _0024SrC(ControllerId _1, IEnumerable<int> _1, ISouShenBufOwner _1 = null);

	void _0024trC(ControllerId _1, IEnumerable<int> _1, bool _1);

	void _0024TrC(ControllerId _1, BattleActorBase _1);

	void _0024urC(ControllerId _1, int _1);

	int _0024UrC(ControllerId _1);

	void _0024vrC(ControllerId _1);

	void _0024VrC();

	BattleSouShenCard _0024wrC(ControllerId _1, int _1);

	BattleSouShenCard _0024WrC(ControllerId _1, int _1);

	void _0024xrC(ControllerId _1, BattleSouShenCard _1, BattleSouShenCard _1);

	void _0024XrC(ControllerId _1, int _1);

	FightCmd _0024yrC(ControllerId _1, BattleActorChar _1);
}
