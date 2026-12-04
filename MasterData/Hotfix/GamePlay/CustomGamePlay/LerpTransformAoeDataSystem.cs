using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class LerpTransformAoeDataSystem : MonoUpdateSystemBase<Game>, IPreExecuteSystem, ISystem
{
	private float _lerpTime;

	public LerpTransformAoeDataSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, AoeTransformLerpComponent>.value))
	{
	}

	public LerpTransformAoeDataSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, AoeTransformLerpComponent>.value);
	}

	public void PreExecute()
	{
		_lerpTime = (GetWorld().CurrentFrameCommandFrameInterval + _lerpTime) / 2f;
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			EntityIdentity entityIdentity = entity.ID;
			if (entityIdentity.Usage == EEntityUsage.ClientOnly)
			{
				AoeDataInfo aoeDataInfoWithEntity = world.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(entity.ID);
				AoeTransformLerpComponent component = entity.GetComponent<AoeTransformLerpComponent, Game>();
				if (aoeDataInfoWithEntity != null && component != null && math.distance(component.CurrentLogicPosition, aoeDataInfoWithEntity.Position) >= 0.01f)
				{
					component.LastLogicPosition = aoeDataInfoWithEntity.LastFramePosition;
					component.CurrentLogicPosition = aoeDataInfoWithEntity.Position;
					component.ExecuteCurrentPosition = component.CurrentPosition;
					component.ElapsedTime = 0f;
				}
			}
			else if (entityIdentity.Usage == EEntityUsage.Replicated)
			{
				AoeNetDataComponent component2 = entity.GetComponent<AoeNetDataComponent, Game>();
				AoeTransformLerpComponent component3 = entity.GetComponent<AoeTransformLerpComponent, Game>();
				if (component2 != null && component3 != null && (component2.FollowEntityId == 0 || !ClientHandleFollowTargetEntity(entity, component2)) && math.distance(component3.CurrentLogicPosition, component2.Position) >= 0.01f)
				{
					component3.LastLogicPosition = component2.LastFramePosition;
					component3.CurrentLogicPosition = component2.Position;
					component3.ExecuteCurrentPosition = component3.CurrentPosition;
					component3.ElapsedTime = 0f;
				}
			}
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		MonoLerpPosition(deltaTime);
	}

	private void MonoLerpPosition(float deltaTime)
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		GetWorld();
		Entity[] array = entities;
		for (int i = 0; i < array.Length; i++)
		{
			AoeTransformLerpComponent component = array[i].GetComponent<AoeTransformLerpComponent, Game>();
			if (!component.FinishInit)
			{
				break;
			}
			component.ElapsedTime += deltaTime;
			float s = component.ElapsedTime / _lerpTime;
			float3 currentPosition = math.lerp(component.LastLogicPosition, component.CurrentLogicPosition, s);
			component.CurrentPosition = currentPosition;
		}
	}

	private bool ClientHandleFollowTargetEntity(Entity aoeEntity, AoeNetDataComponent aoeNetDataComponent)
	{
		World world = GetWorld();
		if (aoeNetDataComponent.FollowEntityId == 0)
		{
			return false;
		}
		Entity entity = world.GetEntity(aoeNetDataComponent.FollowEntityId);
		if (entity == null)
		{
			return false;
		}
		CombatActor baseCombatActor = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
		if (baseCombatActor == null)
		{
			return false;
		}
		AoeTransformLerpComponent component = aoeEntity.GetComponent<AoeTransformLerpComponent, Game>();
		if (!component.FinishInitFollow)
		{
			component.LastLogicPosition = aoeNetDataComponent.LastFramePosition;
			component.CurrentLogicPosition = aoeNetDataComponent.Position;
			component.ExecuteCurrentPosition = component.CurrentPosition;
			component.ElapsedTime = 0f;
			component.FinishInitFollow = true;
		}
		AoeModel aoeModelInfoWithEntity = world.GetSingletonComponent<AllAoeDataComponent>().GetAoeModelInfoWithEntity(aoeEntity.ID);
		float3 followBias = aoeNetDataComponent.FollowBias;
		float3 logicForwardVector = baseCombatActor.GetLogicForwardVector();
		float3 float5 = new float3(0f, 1f, 0f);
		float3 float6 = math.cross(float5, logicForwardVector);
		float3 float7 = followBias.x * float6 + followBias.y * float5 + followBias.z * logicForwardVector;
		component.LastLogicPosition = component.CurrentLogicPosition;
		if (aoeModelInfoWithEntity.bIsNeedCreateOnGround)
		{
			float y = component.CurrentLogicPosition.y;
			component.CurrentLogicPosition = baseCombatActor.GetLogicPos() + float7;
			component.CurrentLogicPosition.y = y;
		}
		else
		{
			component.CurrentLogicPosition = baseCombatActor.GetLogicPos() + float7;
		}
		component.ExecuteCurrentPosition = component.CurrentPosition;
		component.ElapsedTime = 0f;
		return true;
	}
}
