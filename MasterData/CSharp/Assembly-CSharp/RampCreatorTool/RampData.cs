using UnityEngine;

namespace RampCreatorTool;

[CreateAssetMenu(menuName = "CreateCustomAsset/Ramp/RampData")]
public class RampData : ScriptableObject
{
	public int rampCount;

	public Gradient[] gradients;
}
