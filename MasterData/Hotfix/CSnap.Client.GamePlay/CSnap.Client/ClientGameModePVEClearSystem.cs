#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientGameModePVEClearSystem : GameModeDestroyAllEntitiesSystem
{
	protected override void ClientRealProcess()
	{
		base.ClientRealProcess();
		Log.Publish("[LevelProcess]ClientGameModePVEClearSystem RealProcess");
		World world = GetWorld();
		GameFaceDataComponent gameFaceDataComponent = world?.GetSingletonComponent<GameFaceDataComponent>();
		if (world == null || gameFaceDataComponent == null)
		{
			Log.Error("ClientGameModePVEClearSystem RealProcess not world or gameFaceComp");
			return;
		}
		DestroySceneBDEntity_Client();
		ResetRoleDatas();
	}

	private void ResetRoleDatas()
	{
		World world = GetWorld();
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		Entity[] entities = GetContext<Game>().GetEntities(Matcher.AllOfTags(1001));
		foreach (Entity entity in entities)
		{
			PawnUtil.InterruptVoice(world, entity, service);
			PawnUtil.ResetRoleEntity(world, entity);
		}
	}

	public override void DestroySceneBDEntity_Client()
	{
		base.DestroySceneBDEntity_Client();
		DestroyBulletEntity();
	}

	private void DestroyBulletEntity()
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, BulletClientOnlyMarkComponent>.value);
		Entity[] entities = m_Context.GetEntities(matcher);
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			entities[num].GetComponent<BulletDataComponent, Game>().bIsNeedToRemove = true;
		}
	}
}
