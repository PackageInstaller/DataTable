using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompEventDispatcher : IBattleCompBase
{
	void _0024UBd(IBattleEventListener _1);

	void _0024vBd(IBattleEventListener _1);

	void _0024Bbd(Action<Battle4CutScene> _1);

	void _0024cbd(Action<Battle4CutScene> _1);

	void _0024Cbd(Action _1);

	void _0024dbd(Action _1);

	void _0024Dbd(Action<Battle4CutScene> _1);

	void _0024ebd(Action<Battle4CutScene> _1);

	void _0024Ebd(Action _1);

	void _0024fbd(Action _1);

	void _0024Fbd(Action<BattleRecord> _1);

	void _0024gbd(Action<BattleRecord> _1);

	void _0024Gbd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1);

	void _0024hbd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1);

	void _0024Hbd(Action<BattleTeamPlayer> _1);

	void _0024ibd(Action<BattleTeamPlayer> _1);

	void _0024Ibd(Action _1);

	void _0024jbd(Action _1);

	void _0024EBd(Action<BattleTeamPlayer> _1);

	void _0024fBd(Action<BattleTeamPlayer> _1);

	void _0024FBd(Action<BattleTeamPlayer> _1);

	void _0024gBd(Action<BattleTeamPlayer> _1);

	void _0024GBd(Action<ControllerId> _1);

	void _0024hBd(Action<ControllerId> _1);

	void _0024HBd(Action<ControllerId> _1);

	void _0024iBd(Action<ControllerId> _1);

	void _0024IBd(Action<BattleTeamBase> _1);

	void _0024jBd(Action<BattleTeamBase> _1);

	void _0024JBd(Action<BattleTeamPlayer> _1);

	void _0024kBd(Action<BattleTeamPlayer> _1);

	void _0024KBd(Action _1);

	void _0024lBd(Action _1);

	void _0024LBd(Action<bool> _1);

	void _0024mBd(Action<bool> _1);

	void _0024MBd(Action<bool> _1);

	void _0024nBd(Action<bool> _1);

	void _0024NBd(Action<bool> _1);

	void _0024oBd(Action<bool> _1);

	void _0024OBd(Action<BattleTeamBase, BattleTeamType, bool> _1);

	void _0024pBd(Action<BattleTeamBase, BattleTeamType, bool> _1);

	void _0024PBd(Action<BattleTeamBase, bool> _1);

	void _0024qBd(Action<BattleTeamBase, bool> _1);

	void _0024QBd(Action<BattleRecord, bool> _1);

	void _0024rBd(Action<BattleRecord, bool> _1);

	void _0024RBd(Action<BattleRecord> _1);

	void _0024sBd(Action<BattleRecord> _1);

	void _0024SBd(Action<BattleActorBase, List<ActionProcess>> _1);

	void _0024tBd(Action<BattleActorBase, List<ActionProcess>> _1);

	void _0024TBd(Action<BattleActorChar> _1);

	void _0024uBd(Action<BattleActorChar> _1);

	void _0024Jbd(Action<BattleActorBase, Grid2D> _1);

	void _0024kbd(Action<BattleActorBase, Grid2D> _1);

	void _0024Kbd(Action<BattleActorFaBao> _1);

	void _0024lbd(Action<BattleActorFaBao> _1);

	void _0024Lbd(Action<BattleActorFaBao> _1);

	void _0024mbd(Action<BattleActorFaBao> _1);

	void _0024Mbd(Action<ControllerId, bool> _1);

	void _0024nbd(Action<ControllerId, bool> _1);

	void _0024Nbd(Action<ControllerId> _1);

	void _0024obd(Action<ControllerId> _1);

	void _0024Obd(Action<ControllerId, TeamVoteStatus> _1);

	void _0024pbd(Action<ControllerId, TeamVoteStatus> _1);

	void _0024Pbd(Action<bool, TeamQuitVoteInfo> _1);

	void _0024qbd(Action<bool, TeamQuitVoteInfo> _1);

	void _0024Qbd(Action<TeamQuitVoteInfo> _1);

	void _0024rbd(Action<TeamQuitVoteInfo> _1);

	void _0024Rbd(Action<ControllerId, GiveUpType> _1);

	void _0024sbd(Action<ControllerId, GiveUpType> _1);

	void _0024Sbd(Action _1);

	void _0024tbd(Action _1);

	void _0024Tbd(Action<ControllerId> _1);

	void _0024ubd(Action<ControllerId> _1);

	void _0024Ubd(Action _1);

	void _0024vbd(Action _1);

	void _0024Vbd(Action<ControllerId, bool> _1);

	void _0024wbd(Action<ControllerId, bool> _1);

	void _0024Wbd(Action<ControllerId> _1);

	void _0024xbd(Action<ControllerId> _1);

	void _0024Xbd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1);

	void _0024ybd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1);

	void _0024Ybd(Action<long, uint> _1);

	void _0024zbd(Action<long, uint> _1);

	void _0024Zbd(Action<ControllerId, long> _1);

	void _0024aBd(Action<ControllerId, long> _1);

	void _0024ABd(Action<ControllerId> _1);

	void _0024bBd(Action<ControllerId> _1);

	void _0024BBd(Action _1);

	void _0024cBd(Action _1);

	void _0024CBd(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1);

	void _0024dBd(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1);

	void _0024DBd(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024eBd(Func<ControllerId, BattleSouShenCard, bool> _1);
}
