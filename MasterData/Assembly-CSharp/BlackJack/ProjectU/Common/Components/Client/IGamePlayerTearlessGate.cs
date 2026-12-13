using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTearlessGate : IGamePlayerTearlessGateBase
{
	void _0024kCD(List<TearlessGateResultInfo> _1);

	void _0024KCD();

	void _0024lCD(List<TearlessGateResultInfo> _1);

	void _0024LCD(List<TearlessGateResultInfo> _1);

	void _0024mCD(Grid2D _1, List<int> _1, int _1);

	void _0024MCD(Grid2D _1, BattleRecord _1, TearlessGateBattleFinishResult _1);

	void _0024nCD(List<BagItem> _1);

	void _0024NCD(List<TearlessGateResultInfo> _1);

	void _0024oCD();

	void _0024OCD(TearlessGateGameInfo _1);

	TearlessGateGameInfo _0024pCD();

	TearlessGateLevelInfo _0024PCD();

	TearlessGateGridInfo[,] _0024qCD();

	HashSet<int> _0024QCD();

	int _0024rCD();

	bool _0024RCD(Grid2D _1, int _1, int _1, List<TearlessGateResultInfo> _1, out int _1);

	IEnumerable<TearlessGateStoreItem> _0024sCD(Grid2D _1);

	TearlessGateStoreItem _0024SCD(Grid2D _1, int _1);

	bool _0024tCD(int _1, int _1, List<TearlessGateResultInfo> _1, out int _1);

	IEnumerable<TearlessGateStoreItem> _0024TCD();

	bool _0024uCD(List<TearlessGateStoreItem> _1);

	void _0024UCD(int _1, Grid2D _1, List<TearlessGateResultInfo> _1);

	bool _0024vCD(int _1, Grid2D _1, out int _1);

	bool _0024VCD();

	bool _0024wCD();

	bool _0024jdD(int _1, out int _1);

	void _0024JdD(int _1);

	ConfigDataTearlessGateFacultyLevelInfo _0024kdD(int _1);

	ConfigDataTearlessGateFacultyLevelInfo _0024KdD(int _1, out int _1);

	int _0024ldD(int _1);

	int _0024LdD(ConfigDataTearlessGateFacultyInfo _1);

	bool _0024mdD(ConfigDataTearlessGateFacultyLevelInfo _1);

	void _0024zCD(int _1);

	void _0024ZCD(int _1);

	void _0024adD(int _1, int _1);

	bool _0024AdD(int _1);

	bool _0024bdD(int _1);

	bool _0024BdD(int _1);

	int _0024cdD(int _1);

	bool _0024CdD(int _1, int _1);

	IEnumerable<int> _0024WCD();

	int _0024xCD(int _1, int _1 = 0);

	int _0024XCD(int _1);

	int _0024yCD(int _1, int _1 = 0);

	int _0024YCD(int _1);

	ITearlessGateBuf _0024ddD(int _1);

	void _0024DdD(int _1, Grid2D _1, int _1, List<TearlessGateResultInfo> _1);

	int _0024edD(int _1);

	int _0024EdD();

	bool _0024fdD();

	IEnumerable<Grid2D> _0024FdD(SkillFormType _1, Grid2D _1);
}
