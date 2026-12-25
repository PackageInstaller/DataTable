using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleBase : IBattleBasicCtx, IBattleFormationSetupBase, IBattleFightBase, IBattleActorContainer, IBattleController, IBattleAssist, IBattleTeamVote, IBattleBanPick, IBattleStat, IBattleSouShenCardGroup, IBattlePlayerEnv, IBattleFaBao, IBattleStore, IBattleMoralPoint, IBattleExploreLevel, IBattleSelectBuf
{
	bool _0024CDd(BattleInitInfo p1);

	void _0024gDd();

	void _0024HDd(uint p1);

	BattleResultStatInfo _0024iDd();

	BattleTrace _0024IDd();

	void _0024jDd();

	string _0024JDd();

	bool _0024kDd();

	bool _0024KDd();

	Dictionary<int, int> _0024wfd();

	Dictionary<int, int> _0024Wfd();

	int _0024Xfd();
}
