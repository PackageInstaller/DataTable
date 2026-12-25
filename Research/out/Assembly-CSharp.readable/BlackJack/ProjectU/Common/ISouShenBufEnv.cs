using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ISouShenBufEnv
{
	ControllerId _0024IXC();

	SouShenBufBase _0024GXC(int p1, ISouShenBufOwner p2 = null);

	void _0024jXC(Func<ControllerId, BattleSouShenCard, bool> p1);

	void _0024JXC(Func<ControllerId, BattleSouShenCard, bool> p1);

	void _0024EXC(int p1);

	void _0024kXC(int p1, BattleSouShenCard p2);

	void _0024KXC(IEnumerable<int> p1, BattleSouShenCard p2);

	PlayCardLock _0024lXC();

	IEnumerable<BattleSouShenCard> _0024LXC(DrawCardLocation p1, int p2, bool p3 = true, Predicate<BattleSouShenCard> p4 = null, bool p5 = true);

	List<BattleSouShenCard> _0024mXC(int p1, Predicate<ConfigDataSouShenCardInfo> p2);

	void _0024MXC(BattleSouShenCard p1, SouShenCardSrcType p2, bool p3 = true);

	bool _0024hXC(int p1);

	int _0024HXC(int p1);

	BattleType _0024iXC();

	List<BattleSouShenCard> _0024eXC();

	List<SouShenBufBase> _0024fXC();

	IBattleCompProcessQueue _0024FXC();

	bool _0024byC();
}
