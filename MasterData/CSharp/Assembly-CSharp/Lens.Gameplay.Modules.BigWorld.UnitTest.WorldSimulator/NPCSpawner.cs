using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UnitTest.WorldSimulator;

public class NPCSpawner : MonoBehaviour
{
	public bool Toggle;

	public int unitID;

	public string aiPath;

	public bool DirectionToggle;

	public Vector3 direction;

	public float duration = 3f;

	private NpcEntity entity;

	private void Update()
	{
		if (Toggle)
		{
			Toggle = false;
		}
		if (DirectionToggle)
		{
			entity.ai.SetExposedParameterValue("direction", direction);
			entity.ai.SetExposedParameterValue("duration", duration);
		}
	}
}
