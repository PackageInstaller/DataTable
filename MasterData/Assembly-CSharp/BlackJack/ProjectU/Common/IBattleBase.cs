using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleBase : IBattleBasicCtx, IBattleFormationSetupBase, IBattleFightBase, IBattleActorContainer, IBattleController, IBattleAssist, IBattleTeamVote, IBattleBanPick, IBattleStat, IBattleSouShenCardGroup, IBattlePlayerEnv, IBattleFaBao, IBattleStore, IBattleMoralPoint, IBattleExploreLevel, IBattleSelectBuf
{
	bool _0024YXC(BattleInitInfo _1);

	void _0024cyC();

	void _0024DyC(uint _1);

	BattleResultStatInfo _0024eyC();

	BattleTrace _0024EyC();

	void _0024fyC();

	string _0024FyC();

	bool _0024gyC();

	bool _0024GyC();

	Dictionary<int, int> _0024sZC();

	Dictionary<int, int> _0024SZC();

	int _0024TZC();
}
