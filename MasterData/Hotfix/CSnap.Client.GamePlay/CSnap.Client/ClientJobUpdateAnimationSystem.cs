using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientJobUpdateAnimationSystem : MonoUpdateSystemBase<Game>
{
	public ClientJobUpdateAnimationSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, AnimationDataComponent>.value);
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState == EConnectionState.Connected)
		{
			World world = GetWorld();
			Entity[] entities = m_Context.GetEntities(m_Matcher);
			UpdateEntitiesAnimation(world, entities, deltaTime);
		}
	}

	private void UpdateEntitiesAnimation(World world, Entity[] entities, float deltaTime)
	{
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(world);
		foreach (Entity entity in entities)
		{
			if (!(entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy))
			{
				continue;
			}
			AnimationDataComponent component = entity.GetComponent<AnimationDataComponent, Game>();
			if (!PawnUtil.IsRolePawn(entity) || entity.HasTag(46))
			{
				animatorProxy.GetQualityUpdateFrequency(component.distanceLOD, out var updateFrameGroupCount);
				updateFrameGroupCount = math.clamp(updateFrameGroupCount, 1, 2);
				float num = (float)updateFrameGroupCount * 0.0167f;
				bool flag = entity.ID == cameraOwnerEntityID;
				bool flag2 = entity.HasTag(1026) || entity.HasTag(1027);
				component.timeSinceLastUpdateJob += deltaTime;
				if ((component.timeSinceLastUpdateJob >= num) | flag | flag2)
				{
					animatorProxy.MonoUpdateAnimationJob(component.timeSinceLastUpdateJob);
					component.timeSinceLastUpdateJob = 0f;
				}
			}
		}
	}

	public bool IsOpenRagDoll(Entity entity, int distanceLOD)
	{
		if (!PuppetMasterDataSocket.IsPuppetMasterCfgOpen || !PawnUtil.IsRolePawn(entity))
		{
			return false;
		}
		return distanceLOD <= 0;
	}
}
