using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerXiyou : IGamePlayerXiyouBase
{
	void _0024bfD(XiyouGameInfo p1);

	void _0024BfD();

	void _0024cfD(XiyouWayPointInfo p1);

	void _0024CfD(int p1, List<int> p2);

	void _0024dfD(int p1, List<int> p2, XiyouEventInfo p3);

	void _0024DfD(List<XiyouGetRewardReqParam> p1);

	void _0024efD(XiyouOpenedCardPackInfo p1, int p2, int p3);

	void _0024EfD(List<int> p1);

	void _0024ffD(int p1, int p2);

	void _0024FfD(BattleRecord p1, XiyouWayPointBattleResultInfo p2);

	void _0024gfD(int p1, XiyouGameRecordInfo p2);

	void _0024GfD(int p1);

	int _0024hfD();

	int _0024HfD();

	int _0024ifD();

	XiyouGameRecordInfo _0024IfD();

	DateTime _0024jfD(int p1);

	void _0024JfD(int p1, int p2, int p3);

	void _0024kfD(BattleRecord p1, XiyouBossBattleResultInfo p2);

	void _0024KfD(int p1, int p2);

	bool _0024lfD(int p1, int p2, out int p3);
}
