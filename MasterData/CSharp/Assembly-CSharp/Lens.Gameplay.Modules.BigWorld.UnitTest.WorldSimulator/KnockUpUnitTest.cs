using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UnitTest.WorldSimulator;

public class KnockUpUnitTest : MonoBehaviour
{
	public int entityID;

	public bool Toggle;

	public Vector3 KnockUpVelocity = Vector3.up;

	private void Update()
	{
		if (Toggle)
		{
			Toggle = false;
		}
	}
}
