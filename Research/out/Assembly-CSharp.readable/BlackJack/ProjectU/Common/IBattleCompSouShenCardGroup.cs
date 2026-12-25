using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSouShenCardGroup : IBattleCompBase, ISouShenBattleEventListener, IBattlePlayerCardGroupEnv, IBattleSouShenCardEnv, IBattleSouShenCardGroup
{
	void _0024lWC(ControllerId p1, SouShenCardGroupInfo p2);

	void _0024LWC();

	void _0024mWC(ControllerId p1, List<BattleSouShenCard> p2, SouShenCardSrcType p3);

	void _0024MWC(ControllerId p1, List<BattleSouShenCard> p2);

	void _0024nWC(ControllerId p1, BattleSouShenCard p2);

	void _0024NWC(ControllerId p1, BattleSouShenCard p2);

	void _0024oWC(ControllerId p1, BattleSouShenCard p2);

	void _0024OWC(ControllerId p1, List<int> p2);

	bool _0024pWC(ControllerId p1, List<int> p2, out int p3);

	void _0024PWC(ControllerId p1, int p2);

	void _0024qWC(ControllerId p1);

	ControllerId _0024QWC(ControllerId p1);

	void _0024rWC(ControllerId p1, IEnumerable<int> p2);

	List<int> _0024RWC(ControllerId p1, int p2, ConfigDataSouShenEffectInfo p3);

	void _0024sWC(ControllerId p1, int p2, out int p3);

	void _0024SWC(ControllerId p1, BattleSouShenCard p2);

	void _0024tWC(ControllerId p1, FightCmd p2, BattleSouShenCard p3);

	void _0024TWC(ControllerId p1, FightCmd p2, BattleSouShenCard p3);

	void _0024uWC(IEnumerable<int> p1, ControllerId p2, FightCmd p3, BattleSouShenCard p4, BattleActorSouShenMonsterRefiner p5 = null);

	void _0024UWC(ControllerId p1, BattleSouShenCard p2);

	void _0024vWC(ControllerId p1, int p2, ISouShenBufOwner p3 = null);

	void _0024VWC(ControllerId p1, IEnumerable<int> p2, ISouShenBufOwner p3 = null);

	void _0024wWC(ControllerId p1, IEnumerable<int> p2, bool p3);

	void _0024WWC(ControllerId p1, BattleActorBase p2);

	void _0024xWC(ControllerId p1, int p2);

	int _0024XWC(ControllerId p1);

	void _0024yWC(ControllerId p1);

	void _0024YWC();

	BattleSouShenCard _0024zWC(ControllerId p1, int p2);

	BattleSouShenCard _0024ZWC(ControllerId p1, int p2);

	void _0024axC(ControllerId p1, BattleSouShenCard p2, BattleSouShenCard p3);

	void _0024AxC(ControllerId p1, int p2);

	FightCmd _0024bxC(ControllerId p1, BattleActorChar p2);
}
