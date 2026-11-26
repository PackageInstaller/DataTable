using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class LogicMoveData
{
	public ELogicMoveType type;

	public float time;

	public int frame;

	public int chaseFrameIdx;

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 velocity;

	public float deltaTime;
}
