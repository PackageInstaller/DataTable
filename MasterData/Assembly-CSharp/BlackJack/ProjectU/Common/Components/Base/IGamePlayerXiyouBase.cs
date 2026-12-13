using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerXiyouBase
{
	bool _0024PUD(int _1, int _1, int _1, int _1, out int _1);

	bool _0024qUD(out int _1);

	bool _0024QUD(int _1, out int _1);

	bool _0024rUD(int _1, List<int> _1, out int _1);

	bool _0024RUD(List<XiyouGetRewardReqParam> _1, out int _1);

	bool _0024JZD(int _1, out int _1);

	bool _0024kZD(BattleRecord _1, out int _1);

	bool _0024sUD(int _1, List<int> _1, out int _1);

	bool _0024SUD(int _1, out int _1);

	bool _0024tUD(List<int> _1, out int _1);

	XiyouGameInfo _0024TUD();

	XiyouGlobalInfo _0024uUD(int _1);

	IEnumerable<int> _0024UUD(int _1);

	IEnumerable<int> _0024vUD(int _1);

	IEnumerable<int> _0024VUD(int _1);

	bool _0024KZD(int _1, out int _1);

	bool _0024lZD(int _1, out int _1);

	IEnumerable<XiyouGameRecordInfo> _0024LZD();

	XiyouGameRecordInfo _0024mZD(int _1);

	bool _0024MZD();

	bool _0024nZD(int _1);

	IEnumerable<XiyouBossBattleInfo> _0024NZD();

	bool _0024oZD(int _1, int _1, out int _1);

	bool _0024OZD(BattleRecord _1, out int _1);

	int _0024pZD(int _1);

	bool _0024PZD(int _1, out int _1);

	void _0024qZD(int _1);

	bool _0024QZD(int _1, out int _1);

	int _0024rZD();
}
