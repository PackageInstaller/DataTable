using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerXiyouBase
{
	bool _0024hae(int _1, int _1, int _1, int _1, out int _1);

	bool _0024Hae(out int _1);

	bool _0024iae(int _1, out int _1);

	bool _0024Iae(int _1, List<int> _1, out int _1);

	bool _0024jae(List<XiyouGetRewardReqParam> _1, out int _1);

	bool _0024GFe(int _1, out int _1);

	bool _0024hFe(BattleRecord _1, out int _1);

	bool _0024Jae(int _1, List<int> _1, out int _1);

	bool _0024kae(int _1, out int _1);

	bool _0024Kae(List<int> _1, out int _1);

	XiyouGameInfo _0024lae();

	XiyouGlobalInfo _0024Lae(int _1);

	IEnumerable<int> _0024mae(int _1);

	IEnumerable<int> _0024Mae(int _1);

	IEnumerable<int> _0024nae(int _1);

	bool _0024HFe(int _1, out int _1);

	bool _0024iFe(int _1, out int _1);

	IEnumerable<XiyouGameRecordInfo> _0024IFe();

	XiyouGameRecordInfo _0024jFe(int _1);

	bool _0024JFe();

	bool _0024kFe(int _1);

	IEnumerable<XiyouBossBattleInfo> _0024KFe();

	bool _0024lFe(int _1, int _1, out int _1);

	bool _0024LFe(BattleRecord _1, out int _1);

	int _0024mFe(int _1);

	bool _0024MFe(int _1, out int _1);

	void _0024nFe(int _1);

	bool _0024NFe(int _1, out int _1);

	int _0024oFe();
}
