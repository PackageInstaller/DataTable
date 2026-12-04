#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;

namespace CSnap.Client;

internal class ClientPVEMatchEndSwitchControlSystem : MatchPhaseSystemBase, ILeaveStateSystem, ISystem, IEnterStateSystem
{
	public void EnterState()
	{
		World world = GetWorld();
		EGameResultPendState gameResult = LevelUtils.GetGameResult(world);
		switch (gameResult)
		{
		case EGameResultPendState.Win:
		{
			Signals.Get<GameResultSignals>().Dispatch(gameResult);
			Signals.Get<DialogueCloseUI>().Dispatch();
			Entity entity2 = PawnUtil.LocalRoleEntity(world);
			if (entity2 != null)
			{
				uint iD2 = entity2.ID;
				world.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(world, iD2, VoiceType.Win);
			}
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(40031u);
			break;
		}
		case EGameResultPendState.Failed:
		{
			Signals.Get<GameResultSignals>().Dispatch(gameResult);
			Signals.Get<DialogueCloseUI>().Dispatch();
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				uint iD = entity.ID;
				world.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(world, iD, VoiceType.Fail);
			}
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(40032u);
			break;
		}
		default:
			Log.Error("[MatchPhaseSystem]:ClientPVEMatchEndSwitchControlSystem Enter None");
			break;
		}
	}

	public void LeaveState()
	{
	}
}
