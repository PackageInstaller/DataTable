using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ISouShenBufEnv
{
	ControllerId _0024iWC();

	SouShenBufBase _0024gWC(int _1, ISouShenBufOwner _1 = null);

	void _0024IWC(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024jWC(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024eWC(int _1);

	void _0024JWC(int _1, BattleSouShenCard _1);

	void _0024kWC(IEnumerable<int> _1, BattleSouShenCard _1);

	PlayCardLock _0024KWC();

	IEnumerable<BattleSouShenCard> _0024lWC(DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true);

	List<BattleSouShenCard> _0024LWC(int _1, Predicate<ConfigDataSouShenCardInfo> _1);

	void _0024mWC(BattleSouShenCard _1, SouShenCardSrcType _1, bool _1 = true);

	bool _0024GWC(int _1);

	int _0024hWC(int _1);

	BattleType _0024HWC();

	List<BattleSouShenCard> _0024DWC();

	List<SouShenBufBase> _0024EWC();

	IBattleCompProcessQueue _0024fWC();

	bool _0024AxC();
}
