using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public abstract class BaseMoveSetter : IClass
{
	protected bool m_LogicPosInitialized;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Vector3 LogicPosition { get; protected set; }

	public Quaternion LogicRotation { get; protected set; }

	public bool IsLogicPosInitialized => m_LogicPosInitialized;

	public WorldUnit Owner { get; private set; }

	public SceneComponent SceneComponent { get; set; }

	public virtual void OnReset()
	{
		Owner = null;
		SceneComponent = null;
		m_LogicPosInitialized = false;
	}

	public void ResetLogicTransform(Vector3 pos, Quaternion rot)
	{
		LogicPosition = pos;
		LogicRotation = rot;
		m_LogicPosInitialized = true;
	}

	public void Bind(WorldUnit worldUnit)
	{
		Owner = worldUnit;
		SceneComponent = worldUnit.GetComponent<SceneComponent>();
	}

	public abstract void RecordMoveParam(LogicMoveDataManager logicMoveData, UnitMoveState moveState, float deltaTime);

	public abstract void EvaluateLastIdleState(LogicMoveDataManager logicMoveData);

	public abstract void EvaluateMoveParam(LogicMoveDataManager logicMoveData, UnitMoveState moveState, float deltaTime, bool force = false);

	public abstract void ApplyMoveParam(UnitMoveState moveState, float deltaTime);
}
