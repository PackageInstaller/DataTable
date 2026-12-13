using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleBase : IBattleBasicCtx, IBattleFormationSetupBase, IBattleFightBase, IBattleActorContainer, IBattleController, IBattleAssist, IBattleTeamVote, IBattleBanPick, IBattleStat, IBattleSouShenCardGroup, IBattlePlayerEnv, IBattleFaBao, IBattleStore, IBattleMoralPoint, IBattleExploreLevel, IBattleSelectBuf
{
	bool _0024ACd(BattleInitInfo _1);

	void _0024eCd();

	void _0024FCd(uint _1);

	BattleResultStatInfo _0024gCd();

	BattleTrace _0024GCd();

	void _0024hCd();

	string _0024HCd();

	bool _0024iCd();

	bool _0024ICd();

	Dictionary<int, int> _0024ued();

	Dictionary<int, int> _0024Ued();

	int _0024Ved();
}
