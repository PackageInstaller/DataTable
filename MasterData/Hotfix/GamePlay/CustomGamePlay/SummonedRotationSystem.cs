using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class SummonedRotationSystem : ExecuteSystemBase<Game>
{
	public SummonedRotationSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, TransformRotationComponent>.value).AnyOfTags(1004);
	}

	protected override void Execute(Entity _entity)
	{
		ITransformView obj = GetWorld().GetEntityActor<IEntityActor>(_entity) as ITransformView;
		quaternion rotation = obj.GetRotation();
		_entity.GetComponent<TransformRotationComponent>().LogicRotation = math.degrees(rotation.ToEular());
		obj.SetRotation(rotation);
	}

	private quaternion GetNewGroundedRotation(Entity _entity, quaternion _curRotation, float _deltaTime)
	{
		return _entity.GetComponent<SummonedRotationDataComponent>().RotationMode switch
		{
			AIRotationMode.Velocity => AiRotate_Velocity(_entity, _curRotation, _deltaTime), 
			AIRotationMode.LookingDirection => AiRotate_LookingDirection(_entity, _curRotation, _deltaTime), 
			AIRotationMode.Aiming => AiRotate_Aiming(_entity, _curRotation, _deltaTime), 
			AIRotationMode.AlignWithControlRotation => AiRotate_AlignWithControlRotation(_entity, _curRotation, _deltaTime), 
			_ => _curRotation, 
		};
	}

	private quaternion AiRotate_Velocity(Entity _entity, quaternion _curRotation, float _deltaTime)
	{
		CombatActorSummoned combatActorSummoned = _entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorSummoned;
		if (CheckVelocityRotate(combatActorSummoned))
		{
			combatActorSummoned.Agent.SetOrientToMovement(enable: true);
		}
		return _curRotation;
	}

	private quaternion AiRotate_LookingDirection(Entity _entity, quaternion _curRotation, float _deltaTime)
	{
		return _curRotation;
	}

	private quaternion AiRotate_Aiming(Entity _entity, quaternion _curRotation, float _deltaTime)
	{
		CombatActorSummoned combatActorSummoned = _entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorSummoned;
		if (!combatActorSummoned.Controller.HasFocus)
		{
			return _curRotation;
		}
		combatActorSummoned.Agent.SetOrientToMovement(enable: false);
		float rotationSpeed;
		float targetInterpSpeed = (rotationSpeed = _entity.GetComponent<SummonedRotationDataComponent>().RotationSpeed);
		TransformRotationComponent component = _entity.GetComponent<TransformRotationComponent>();
		return SmoothCharacterRotation(quaternion.Euler(math.radians(component.LogicRotation)), combatActorSummoned.Controller.GetControlRotation(), combatActorSummoned.Controller.GetControlRotation(), _deltaTime, targetInterpSpeed, rotationSpeed);
	}

	private quaternion AiRotate_AlignWithControlRotation(Entity _entity, quaternion _curRotation, float _deltaTime)
	{
		quaternion controlRotation = (_entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorSummoned).Controller.GetControlRotation();
		return new quaternion(math.tan(math.radians(math.clamp(2f * math.degrees(math.atan(controlRotation.x / controlRotation.w)), 0f, 0f) * 0.5f)), controlRotation.y / controlRotation.w, controlRotation.z / controlRotation.w, 1f);
	}

	private bool CheckVelocityRotate(CombatActorSummoned _combatActor)
	{
		if (math.lengthsq(_combatActor.Agent.GetMovementDirection()) > 0f)
		{
			return true;
		}
		if (math.lengthsq(_combatActor.Agent.GetVelocity()) > 0.01f)
		{
			return true;
		}
		return false;
	}

	protected virtual quaternion SmoothCharacterRotation(quaternion _curRotation, quaternion _controllerRotation, quaternion _targetRotation, float _deltaTime, float _targetInterpSpeed, float _gameObjectInterpSpeed, bool _updatePitch = false)
	{
		quaternion targetRotation = interpQuaternion(_controllerRotation, _targetRotation, _deltaTime, _targetInterpSpeed);
		float3 xyz = interpQuaternion(_curRotation, targetRotation, _deltaTime, _gameObjectInterpSpeed).ToEular();
		xyz.z = 0f;
		if (!_updatePitch)
		{
			xyz.x = 0f;
		}
		return quaternion.Euler(xyz);
	}

	private quaternion interpQuaternion(quaternion _curRotation, quaternion _targetRotation, float _deltaTime, float _interpSpeed)
	{
		if (Mathf.Approximately(_deltaTime, 0f) || _curRotation == _targetRotation)
		{
			return _curRotation;
		}
		if (_interpSpeed < 0f || Mathf.Approximately(_interpSpeed, 0f))
		{
			return _targetRotation;
		}
		float num = _interpSpeed * _deltaTime;
		float num2 = (float)math.AngleBetween(math.normalize(math.rotate(_curRotation, float3.forward)), math.normalize(math.rotate(_targetRotation, float3.forward)));
		return math.nlerp(_curRotation, _targetRotation, math.min(1f, num / num2));
	}
}
