using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTearlessGate : IGamePlayerTearlessGateBase
{
	void _0024ayd(List<TearlessGateResultInfo> _1);

	void _0024Ayd();

	void _0024byd(List<TearlessGateResultInfo> _1);

	void _0024Byd(List<TearlessGateResultInfo> _1);

	void _0024cyd(Grid2D _1, List<int> _1, int _1);

	void _0024Cyd(Grid2D _1, BattleRecord _1, TearlessGateBattleFinishResult _1);

	void _0024dyd(List<BagItem> _1);

	void _0024Dyd(List<TearlessGateResultInfo> _1);

	void _0024eyd();

	void _0024Eyd(TearlessGateGameInfo _1);

	TearlessGateGameInfo _0024fyd();

	TearlessGateLevelInfo _0024Fyd();

	TearlessGateGridInfo[,] _0024gyd();

	HashSet<int> _0024Gyd();

	int _0024hyd();

	bool _0024Hyd(Grid2D _1, int _1, int _1, List<TearlessGateResultInfo> _1, out int _1);

	IEnumerable<TearlessGateStoreItem> _0024iyd(Grid2D _1);

	TearlessGateStoreItem _0024Iyd(Grid2D _1, int _1);

	bool _0024jyd(int _1, int _1, List<TearlessGateResultInfo> _1, out int _1);

	IEnumerable<TearlessGateStoreItem> _0024Jyd();

	bool _0024kyd(List<TearlessGateStoreItem> _1);

	void _0024Kyd(int _1, Grid2D _1, List<TearlessGateResultInfo> _1);

	bool _0024lyd(int _1, Grid2D _1, out int _1);

	bool _0024Lyd();

	bool _0024myd();

	bool _0024zyd(int _1, out int _1);

	void _0024Zyd(int _1);

	ConfigDataTearlessGateFacultyLevelInfo _0024aYd(int _1);

	ConfigDataTearlessGateFacultyLevelInfo _0024AYd(int _1, out int _1);

	int _0024bYd(int _1);

	int _0024BYd(ConfigDataTearlessGateFacultyInfo _1);

	bool _0024cYd(ConfigDataTearlessGateFacultyLevelInfo _1);

	void _0024pyd(int _1);

	void _0024Pyd(int _1);

	void _0024qyd(int _1, int _1);

	bool _0024Qyd(int _1);

	bool _0024ryd(int _1);

	bool _0024Ryd(int _1);

	int _0024syd(int _1);

	bool _0024Syd(int _1, int _1);

	IEnumerable<int> _0024Myd();

	int _0024nyd(int _1, int _1 = 0);

	int _0024Nyd(int _1);

	int _0024oyd(int _1, int _1 = 0);

	int _0024Oyd(int _1);

	ITearlessGateBuf _0024tyd(int _1);

	void _0024Tyd(int _1, Grid2D _1, int _1, List<TearlessGateResultInfo> _1);

	int _0024uyd(int _1);

	int _0024Uyd();

	bool _0024vyd();

	IEnumerable<Grid2D> _0024Vyd(SkillFormType _1, Grid2D _1);
}
