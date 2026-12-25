using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattlePlayerCardGroupEnv
{
	BattleSouShenCard _0024DxC(int p1);

	IBattleActorEnv _0024exC();

	int _0024lxC(int p1);

	void _0024ExC(int p1);

	int _0024fxC();

	BattleType _0024FxC();

	void _0024CxC(ControllerId p1, int p2, SouShenCardSrcType p3);

	SouShenCardStat _0024NxC(int p1);

	void _0024oxC(SouShenCardStat p1);

	void _0024nxC(ControllerId p1, int p2, FightCmd p3, BattleSouShenCard p4, BattleActorSouShenMonsterRefiner p5 = null);

	void _0024gxC(Func<ControllerId, BattleSouShenCard, bool> p1);

	void _0024GxC(Func<ControllerId, BattleSouShenCard, bool> p1);

	IBattleCompProcessQueue _0024hxC();

	PlayCardLock _0024HxC();

	IEnumerable<BattleSouShenCard> _0024cxC(ControllerId p1, DrawCardLocation p2, int p3, bool p4 = true, Predicate<BattleSouShenCard> p5 = null, bool p6 = true);

	List<BattleSouShenCard> _0024KxC(int p1, Predicate<ConfigDataSouShenCardInfo> p2);

	void _0024dxC(ControllerId p1, BattleSouShenCard p2, SouShenCardSrcType p3, int p4 = -1, bool p5 = true);

	BattleActorSouShenMonsterRefiner _0024ixC(ControllerId p1);

	void _0024LxC(ControllerId p1, int p2);

	void _0024mxC(IEnumerable<int> p1, ControllerId p2, FightCmd p3, BattleSouShenCard p4);

	void _0024MxC(ControllerId p1, int p2);

	int _0024IxC(ControllerId p1);

	int _0024jxC(ControllerId p1);

	bool _0024DXC();
}
