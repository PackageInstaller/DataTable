using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientPVPMatchEndSwitchControlSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem
{
	public void EnterState()
	{
		World world = GetWorld();
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			uint? num = entity?.GetComponent<RoleAvatarInfoComponent, Game>()?.GroupId;
			uint iD = entity.ID;
			if (singletonComponent.FinalGameWinGroupID == 999)
			{
				Signals.Get<GameResultSignals>().Dispatch(EGameResultPendState.Draw);
				Signals.Get<DialogueCloseUI>().Dispatch();
				world.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(world, iD, VoiceType.Draw);
			}
			else if (singletonComponent.FinalGameWinGroupID == num)
			{
				Signals.Get<GameResultSignals>().Dispatch(EGameResultPendState.Win);
				Signals.Get<DialogueCloseUI>().Dispatch();
				world.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(world, iD, VoiceType.Win);
			}
			else
			{
				Signals.Get<GameResultSignals>().Dispatch(EGameResultPendState.Failed);
				Signals.Get<DialogueCloseUI>().Dispatch();
				world.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(world, iD, VoiceType.Fail);
			}
		}
	}
}
