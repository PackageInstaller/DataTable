using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[CreateAssetMenu(menuName = "CreateCustomAsset/RideStateCameraConfig")]
public class RideStateCameraConfig : ScriptableObject
{
	public float dissolveTime = 3f;

	public float displayTime = 1f;

	public float delayDissolveTime;

	public List<RideStateCamera> rideStateCameraList;
}
