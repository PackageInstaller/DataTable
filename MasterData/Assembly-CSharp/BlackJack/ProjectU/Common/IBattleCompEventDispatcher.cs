using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompEventDispatcher : IBattleCompBase
{
	void _0024SxC(IBattleEventListener _1);

	void _0024txC(IBattleEventListener _1);

	void _0024ZwC(Action<Battle4CutScene> _1);

	void _0024aWC(Action<Battle4CutScene> _1);

	void _0024AWC(Action _1);

	void _0024bWC(Action _1);

	void _0024BWC(Action<Battle4CutScene> _1);

	void _0024cWC(Action<Battle4CutScene> _1);

	void _0024CWC(Action _1);

	void _0024dWC(Action _1);

	void _0024DWC(Action<BattleRecord> _1);

	void _0024eWC(Action<BattleRecord> _1);

	void _0024EWC(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1);

	void _0024fWC(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1);

	void _0024FWC(Action<BattleTeamPlayer> _1);

	void _0024gWC(Action<BattleTeamPlayer> _1);

	void _0024GWC(Action _1);

	void _0024hWC(Action _1);

	void _0024CxC(Action<BattleTeamPlayer> _1);

	void _0024dxC(Action<BattleTeamPlayer> _1);

	void _0024DxC(Action<BattleTeamPlayer> _1);

	void _0024exC(Action<BattleTeamPlayer> _1);

	void _0024ExC(Action<ControllerId> _1);

	void _0024fxC(Action<ControllerId> _1);

	void _0024FxC(Action<ControllerId> _1);

	void _0024gxC(Action<ControllerId> _1);

	void _0024GxC(Action<BattleTeamBase> _1);

	void _0024hxC(Action<BattleTeamBase> _1);

	void _0024HxC(Action<BattleTeamPlayer> _1);

	void _0024ixC(Action<BattleTeamPlayer> _1);

	void _0024IxC(Action _1);

	void _0024jxC(Action _1);

	void _0024JxC(Action<bool> _1);

	void _0024kxC(Action<bool> _1);

	void _0024KxC(Action<bool> _1);

	void _0024lxC(Action<bool> _1);

	void _0024LxC(Action<bool> _1);

	void _0024mxC(Action<bool> _1);

	void _0024MxC(Action<BattleTeamBase, BattleTeamType, bool> _1);

	void _0024nxC(Action<BattleTeamBase, BattleTeamType, bool> _1);

	void _0024NxC(Action<BattleTeamBase, bool> _1);

	void _0024oxC(Action<BattleTeamBase, bool> _1);

	void _0024OxC(Action<BattleRecord, bool> _1);

	void _0024pxC(Action<BattleRecord, bool> _1);

	void _0024PxC(Action<BattleRecord> _1);

	void _0024qxC(Action<BattleRecord> _1);

	void _0024QxC(Action<BattleActorBase, List<ActionProcess>> _1);

	void _0024rxC(Action<BattleActorBase, List<ActionProcess>> _1);

	void _0024RxC(Action<BattleActorChar> _1);

	void _0024sxC(Action<BattleActorChar> _1);

	void _0024HWC(Action<BattleActorBase, Grid2D> _1);

	void _0024iWC(Action<BattleActorBase, Grid2D> _1);

	void _0024IWC(Action<BattleActorFaBao> _1);

	void _0024jWC(Action<BattleActorFaBao> _1);

	void _0024JWC(Action<BattleActorFaBao> _1);

	void _0024kWC(Action<BattleActorFaBao> _1);

	void _0024KWC(Action<ControllerId, bool> _1);

	void _0024lWC(Action<ControllerId, bool> _1);

	void _0024LWC(Action<ControllerId> _1);

	void _0024mWC(Action<ControllerId> _1);

	void _0024MWC(Action<ControllerId, TeamVoteStatus> _1);

	void _0024nWC(Action<ControllerId, TeamVoteStatus> _1);

	void _0024NWC(Action<bool, TeamQuitVoteInfo> _1);

	void _0024oWC(Action<bool, TeamQuitVoteInfo> _1);

	void _0024OWC(Action<TeamQuitVoteInfo> _1);

	void _0024pWC(Action<TeamQuitVoteInfo> _1);

	void _0024PWC(Action<ControllerId, GiveUpType> _1);

	void _0024qWC(Action<ControllerId, GiveUpType> _1);

	void _0024QWC(Action _1);

	void _0024rWC(Action _1);

	void _0024RWC(Action<ControllerId> _1);

	void _0024sWC(Action<ControllerId> _1);

	void _0024SWC(Action _1);

	void _0024tWC(Action _1);

	void _0024TWC(Action<ControllerId, bool> _1);

	void _0024uWC(Action<ControllerId, bool> _1);

	void _0024UWC(Action<ControllerId> _1);

	void _0024vWC(Action<ControllerId> _1);

	void _0024VWC(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1);

	void _0024wWC(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1);

	void _0024WWC(Action<long, uint> _1);

	void _0024xWC(Action<long, uint> _1);

	void _0024XWC(Action<ControllerId, long> _1);

	void _0024yWC(Action<ControllerId, long> _1);

	void _0024YWC(Action<ControllerId> _1);

	void _0024zWC(Action<ControllerId> _1);

	void _0024ZWC(Action _1);

	void _0024axC(Action _1);

	void _0024AxC(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1);

	void _0024bxC(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1);

	void _0024BxC(Func<ControllerId, BattleSouShenCard, bool> _1);

	void _0024cxC(Func<ControllerId, BattleSouShenCard, bool> _1);
}
