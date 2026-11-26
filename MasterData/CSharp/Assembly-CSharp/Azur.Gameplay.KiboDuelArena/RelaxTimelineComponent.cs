using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.KiboDuelArena;

public class RelaxTimelineComponent : BaseComponent
{
	private RelaxTimelinePlayer m_Player;

	protected override void OnCreate()
	{
		IsPreLoadEnd = true;
		m_Player = new RelaxTimelinePlayer(() => m_Data.currentStage == EKiboDuelStageType.Battle, () =>
		{
			KiboDuelAPI.EnterKiboArenaAudioState(EKiboArenaAudioState.Idle, this);
		}, () =>
		{
			KiboDuelAPI.ExitKiboArenaAudioState(EKiboArenaAudioState.Idle, this);
		});
	}

	public override void OnStart()
	{
		m_Player.Start();
	}

	public override void OnEnd()
	{
		m_Player?.Stop();
		KiboDuelAPI.ExitKiboArenaAudioState(EKiboArenaAudioState.Idle, this);
	}

	protected override void OnDispose()
	{
		m_Player?.Dispose();
		m_Player = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_Player?.Update(deltaTime);
	}
}
