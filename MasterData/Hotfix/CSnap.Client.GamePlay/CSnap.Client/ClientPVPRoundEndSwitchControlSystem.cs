using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientPVPRoundEndSwitchControlSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, IExecuteSystem
{
	private float nextDispatchSignalTime;

	private bool alreadyShow;

	public void EnterState()
	{
		World world = GetWorld();
		nextDispatchSignalTime = world.CommandFrameTime + PbConfigManager.GetTables().TbGameConst.Get(61004).FloatData;
		alreadyShow = false;
	}

	public void Execute()
	{
		if (alreadyShow)
		{
			return;
		}
		World world = GetWorld();
		if (world == null || !(world.CommandFrameTime >= nextDispatchSignalTime))
		{
			return;
		}
		alreadyShow = true;
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		if (singletonComponent.NumTotalRounds <= 1 || singletonComponent == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			uint? num = entity?.GetComponent<RoleAvatarInfoComponent, Game>()?.GroupId;
			if (singletonComponent.CurrentRoundWinGroupID == 999)
			{
				Signals.Get<RoundResultSignals>().Dispatch(EGameResultPendState.Draw);
			}
			else if (singletonComponent.CurrentRoundWinGroupID == num)
			{
				Signals.Get<RoundResultSignals>().Dispatch(EGameResultPendState.Win);
			}
			else
			{
				Signals.Get<RoundResultSignals>().Dispatch(EGameResultPendState.Failed);
			}
		}
	}
}
