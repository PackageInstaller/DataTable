using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerXiyou : IGamePlayerXiyouBase
{
	void _0024zDD(XiyouGameInfo _1);

	void _0024ZDD();

	void _0024aeD(XiyouWayPointInfo _1);

	void _0024AeD(int _1, List<int> _1);

	void _0024beD(int _1, List<int> _1, XiyouEventInfo _1);

	void _0024BeD(List<XiyouGetRewardReqParam> _1);

	void _0024ceD(XiyouOpenedCardPackInfo _1, int _1, int _1);

	void _0024CeD(List<int> _1);

	void _0024deD(int _1, int _1);

	void _0024DeD(BattleRecord _1, XiyouWayPointBattleResultInfo _1);

	void _0024eeD(int _1, XiyouGameRecordInfo _1);

	void _0024EeD(int _1);

	int _0024feD();

	int _0024FeD();

	int _0024geD();

	XiyouGameRecordInfo _0024GeD();

	DateTime _0024heD(int _1);

	void _0024HeD(int _1, int _1, int _1);

	void _0024ieD(BattleRecord _1, XiyouBossBattleResultInfo _1);

	void _0024IeD(int _1, int _1);

	bool _0024jeD(int _1, int _1, out int _1);
}
