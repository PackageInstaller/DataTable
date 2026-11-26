using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.Azur;

[CreateAssetMenu(fileName = "RewardSpawnCurveSetting", menuName = "Reward/RewardSpawnCurveSetting")]
public class RewardSpawnCurveSetting : ScriptableObject
{
	public SerializedDictionary<int, AnimationCurve> curveDict = new SerializedDictionary<int, AnimationCurve>();
}
