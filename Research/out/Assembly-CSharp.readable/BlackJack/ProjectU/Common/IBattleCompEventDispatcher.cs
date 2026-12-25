using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompEventDispatcher : IBattleCompBase
{
	void _0024VCd(IBattleEventListener p1);

	void _0024wCd(IBattleEventListener p1);

	void _0024Ccd(Action<Battle4CutScene> p1);

	void _0024dcd(Action<Battle4CutScene> p1);

	void _0024Dcd(Action p1);

	void _0024ecd(Action p1);

	void _0024Ecd(Action<Battle4CutScene> p1);

	void _0024fcd(Action<Battle4CutScene> p1);

	void _0024Fcd(Action p1);

	void _0024gcd(Action p1);

	void _0024Gcd(Action<BattleRecord> p1);

	void _0024hcd(Action<BattleRecord> p1);

	void _0024Hcd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> p1);

	void _0024icd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> p1);

	void _0024Icd(Action<BattleTeamPlayer> p1);

	void _0024jcd(Action<BattleTeamPlayer> p1);

	void _0024Jcd(Action p1);

	void _0024kcd(Action p1);

	void _0024FCd(Action<BattleTeamPlayer> p1);

	void _0024gCd(Action<BattleTeamPlayer> p1);

	void _0024GCd(Action<BattleTeamPlayer> p1);

	void _0024hCd(Action<BattleTeamPlayer> p1);

	void _0024HCd(Action<ControllerId> p1);

	void _0024iCd(Action<ControllerId> p1);

	void _0024ICd(Action<ControllerId> p1);

	void _0024jCd(Action<ControllerId> p1);

	void _0024JCd(Action<BattleTeamBase> p1);

	void _0024kCd(Action<BattleTeamBase> p1);

	void _0024KCd(Action<BattleTeamPlayer> p1);

	void _0024lCd(Action<BattleTeamPlayer> p1);

	void _0024LCd(Action p1);

	void _0024mCd(Action p1);

	void _0024MCd(Action<bool> p1);

	void _0024nCd(Action<bool> p1);

	void _0024NCd(Action<bool> p1);

	void _0024oCd(Action<bool> p1);

	void _0024OCd(Action<bool> p1);

	void _0024pCd(Action<bool> p1);

	void _0024PCd(Action<BattleTeamBase, BattleTeamType, bool> p1);

	void _0024qCd(Action<BattleTeamBase, BattleTeamType, bool> p1);

	void _0024QCd(Action<BattleTeamBase, bool> p1);

	void _0024rCd(Action<BattleTeamBase, bool> p1);

	void _0024RCd(Action<BattleRecord, bool> p1);

	void _0024sCd(Action<BattleRecord, bool> p1);

	void _0024SCd(Action<BattleRecord> p1);

	void _0024tCd(Action<BattleRecord> p1);

	void _0024TCd(Action<BattleActorBase, List<ActionProcess>> p1);

	void _0024uCd(Action<BattleActorBase, List<ActionProcess>> p1);

	void _0024UCd(Action<BattleActorChar> p1);

	void _0024vCd(Action<BattleActorChar> p1);

	void _0024Kcd(Action<BattleActorBase, Grid2D> p1);

	void _0024lcd(Action<BattleActorBase, Grid2D> p1);

	void _0024Lcd(Action<BattleActorFaBao> p1);

	void _0024mcd(Action<BattleActorFaBao> p1);

	void _0024Mcd(Action<BattleActorFaBao> p1);

	void _0024ncd(Action<BattleActorFaBao> p1);

	void _0024Ncd(Action<ControllerId, bool> p1);

	void _0024ocd(Action<ControllerId, bool> p1);

	void _0024Ocd(Action<ControllerId> p1);

	void _0024pcd(Action<ControllerId> p1);

	void _0024Pcd(Action<ControllerId, TeamVoteStatus> p1);

	void _0024qcd(Action<ControllerId, TeamVoteStatus> p1);

	void _0024Qcd(Action<bool, TeamQuitVoteInfo> p1);

	void _0024rcd(Action<bool, TeamQuitVoteInfo> p1);

	void _0024Rcd(Action<TeamQuitVoteInfo> p1);

	void _0024scd(Action<TeamQuitVoteInfo> p1);

	void _0024Scd(Action<ControllerId, GiveUpType> p1);

	void _0024tcd(Action<ControllerId, GiveUpType> p1);

	void _0024Tcd(Action p1);

	void _0024ucd(Action p1);

	void _0024Ucd(Action<ControllerId> p1);

	void _0024vcd(Action<ControllerId> p1);

	void _0024Vcd(Action p1);

	void _0024wcd(Action p1);

	void _0024Wcd(Action<ControllerId, bool> p1);

	void _0024xcd(Action<ControllerId, bool> p1);

	void _0024Xcd(Action<ControllerId> p1);

	void _0024ycd(Action<ControllerId> p1);

	void _0024Ycd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> p1);

	void _0024zcd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> p1);

	void _0024Zcd(Action<long, uint> p1);

	void _0024aCd(Action<long, uint> p1);

	void _0024ACd(Action<ControllerId, long> p1);

	void _0024bCd(Action<ControllerId, long> p1);

	void _0024BCd(Action<ControllerId> p1);

	void _0024cCd(Action<ControllerId> p1);

	void _0024CCd(Action p1);

	void _0024dCd(Action p1);

	void _0024DCd(Action<ControllerId, List<int>, List<CharInstanceInfo>> p1);

	void _0024eCd(Action<ControllerId, List<int>, List<CharInstanceInfo>> p1);

	void _0024ECd(Func<ControllerId, BattleSouShenCard, bool> p1);

	void _0024fCd(Func<ControllerId, BattleSouShenCard, bool> p1);
}
