using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerXiyouBase
{
	bool _0024jbe(int p1, int p2, int p3, int p4, out int p5);

	bool _0024Jbe(out int p1);

	bool _0024kbe(int p1, out int p2);

	bool _0024Kbe(int p1, List<int> p2, out int p3);

	bool _0024lbe(List<XiyouGetRewardReqParam> p1, out int p2);

	bool _0024rGe(int p1, out int p2);

	bool _0024RGe(BattleRecord p1, out int p2);

	bool _0024Lbe(int p1, List<int> p2, out int p3);

	bool _0024mbe(int p1, out int p2);

	bool _0024Mbe(List<int> p1, out int p2);

	XiyouGameInfo _0024nbe();

	XiyouGlobalInfo _0024Nbe(int p1);

	IEnumerable<int> _0024obe(int p1);

	IEnumerable<int> _0024Obe(int p1);

	IEnumerable<int> _0024pbe(int p1);

	bool _0024sGe(int p1, out int p2);

	bool _0024SGe(int p1, out int p2);

	IEnumerable<XiyouGameRecordInfo> _0024tGe();

	XiyouGameRecordInfo _0024TGe(int p1);

	bool _0024uGe();

	bool _0024UGe(int p1);

	IEnumerable<XiyouBossBattleInfo> _0024vGe();

	bool _0024VGe(int p1, int p2, out int p3);

	bool _0024wGe(BattleRecord p1, out int p2);

	int _0024WGe(int p1);

	bool _0024xGe(int p1, out int p2);

	void _0024XGe(int p1);

	bool _0024yGe(int p1, out int p2);

	int _0024YGe();
}
