using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class DriftPlatformInterpolationSystem : MonoUpdateSystemBase<Game>
{
	public DriftPlatformInterpolationSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1013);
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState == EConnectionState.Connected)
		{
			World world = GetWorld();
			ITimeService service = world.GetService<ITimeService>(EServiceType.TimeService);
			FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
			float lastExecuteTime = singletonComponent.LastExecuteTime;
			float num = service.CurrentTime() - lastExecuteTime;
			float num2 = world.CommandFrameTime + num;
			Entity[] entities = m_Context.GetEntities(m_Matcher);
			foreach (Entity entity in entities)
			{
				ClientMoveUtil.UpdateDriftPlatformInterpolation(world, entity, num2, isRenderFrame: true);
				MoveUtil.TryMoveCarriedEntity(world, entity, isRenderFrame: true);
			}
			singletonComponent.LastUpdateTime = num2;
		}
	}
}
