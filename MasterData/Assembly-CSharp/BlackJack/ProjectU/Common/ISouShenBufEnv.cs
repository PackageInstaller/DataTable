using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ISouShenBufEnv
{
	ControllerId _0024FsC();

	SouShenBufBase _0024DsC(int _1, ISouShenBufOwner _1 = null);

	void _0024gsC(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024GsC(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024BsC(int _1);

	void _0024hsC(int _1, BattleSouShenCard _1);

	void _0024HsC(IEnumerable<int> _1, BattleSouShenCard _1);

	PlayCardLock _0024isC();

	IEnumerable<BattleSouShenCard> _0024IsC(DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true);

	List<BattleSouShenCard> _0024jsC(int _1, Predicate<ConfigDataSouShenCardInfo> _1);

	void _0024JsC(BattleSouShenCard _1, SouShenCardSrcType _1, bool _1 = true);

	bool _0024esC(int _1);

	int _0024EsC(int _1);

	BattleType _0024fsC();

	List<BattleSouShenCard> _0024bsC();

	List<SouShenBufBase> _0024csC();

	IBattleCompProcessQueue _0024CsC();

	bool _0024ysC();
}
