using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerXiyou : IGamePlayerXiyouBase
{
	void _0024Bzd(XiyouGameInfo _1);

	void _0024czd();

	void _0024Czd(XiyouWayPointInfo _1);

	void _0024dzd(int _1, List<int> _1);

	void _0024Dzd(int _1, List<int> _1, XiyouEventInfo _1);

	void _0024ezd(List<XiyouGetRewardReqParam> _1);

	void _0024Ezd(XiyouOpenedCardPackInfo _1, int _1, int _1);

	void _0024fzd(List<int> _1);

	void _0024Fzd(int _1, int _1);

	void _0024gzd(BattleRecord _1, XiyouWayPointBattleResultInfo _1);

	void _0024Gzd(int _1, XiyouGameRecordInfo _1);

	void _0024hzd(int _1);

	int _0024Hzd();

	int _0024izd();

	int _0024Izd();

	XiyouGameRecordInfo _0024jzd();

	DateTime _0024Jzd(int _1);

	void _0024kzd(int _1, int _1, int _1);

	void _0024Kzd(BattleRecord _1, XiyouBossBattleResultInfo _1);

	void _0024lzd(int _1, int _1);

	bool _0024Lzd(int _1, int _1, out int _1);
}
