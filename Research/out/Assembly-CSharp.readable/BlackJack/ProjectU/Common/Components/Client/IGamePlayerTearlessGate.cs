using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTearlessGate : IGamePlayerTearlessGateBase
{
	void _0024mDD(List<TearlessGateResultInfo> p1);

	void _0024MDD();

	void _0024nDD(List<TearlessGateResultInfo> p1);

	void _0024NDD(List<TearlessGateResultInfo> p1);

	void _0024oDD(Grid2D p1, List<int> p2, int p3);

	void _0024ODD(Grid2D p1, BattleRecord p2, TearlessGateBattleFinishResult p3);

	void _0024pDD(List<BagItem> p1);

	void _0024PDD(List<TearlessGateResultInfo> p1);

	void _0024qDD();

	void _0024QDD(TearlessGateGameInfo p1);

	TearlessGateGameInfo _0024rDD();

	TearlessGateLevelInfo _0024RDD();

	TearlessGateGridInfo[,] _0024sDD();

	HashSet<int> _0024SDD();

	int _0024tDD();

	bool _0024TDD(Grid2D p1, int p2, int p3, List<TearlessGateResultInfo> p4, out int p5);

	IEnumerable<TearlessGateStoreItem> _0024uDD(Grid2D p1);

	TearlessGateStoreItem _0024UDD(Grid2D p1, int p2);

	bool _0024vDD(int p1, int p2, List<TearlessGateResultInfo> p3, out int p4);

	IEnumerable<TearlessGateStoreItem> _0024VDD();

	bool _0024wDD(List<TearlessGateStoreItem> p1);

	void _0024WDD(int p1, Grid2D p2, List<TearlessGateResultInfo> p3);

	bool _0024xDD(int p1, Grid2D p2, out int p3);

	bool _0024XDD();

	bool _0024yDD();

	bool _0024leD(int p1, out int p2);

	void _0024LeD(int p1);

	ConfigDataTearlessGateFacultyLevelInfo _0024meD(int p1);

	ConfigDataTearlessGateFacultyLevelInfo _0024MeD(int p1, out int p2);

	int _0024neD(int p1);

	int _0024NeD(ConfigDataTearlessGateFacultyInfo p1);

	bool _0024oeD(ConfigDataTearlessGateFacultyLevelInfo p1);

	void _0024beD(int p1);

	void _0024BeD(int p1);

	void _0024ceD(int p1, int p2);

	bool _0024CeD(int p1);

	bool _0024deD(int p1);

	bool _0024DeD(int p1);

	int _0024eeD(int p1);

	bool _0024EeD(int p1, int p2);

	IEnumerable<int> _0024YDD();

	int _0024zDD(int p1, int p2 = 0);

	int _0024ZDD(int p1);

	int _0024aeD(int p1, int p2 = 0);

	int _0024AeD(int p1);

	ITearlessGateBuf _0024feD(int p1);

	void _0024FeD(int p1, Grid2D p2, int p3, List<TearlessGateResultInfo> p4);

	int _0024geD(int p1);

	int _0024GeD();

	bool _0024heD();

	IEnumerable<Grid2D> _0024HeD(SkillFormType p1, Grid2D p2);
}
