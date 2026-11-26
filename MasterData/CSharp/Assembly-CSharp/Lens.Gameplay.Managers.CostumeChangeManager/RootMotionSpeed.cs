using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class RootMotionSpeed : StateMachineBehaviour
{
	public float rootMotionSpeed;

	public List<RootMotionAverageSpeed> overrideRotationMotionSpeeds = new List<RootMotionAverageSpeed>();
}
