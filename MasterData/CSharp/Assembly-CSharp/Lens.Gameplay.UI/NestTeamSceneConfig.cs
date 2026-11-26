using UnityEngine;

namespace Lens.Gameplay.UI;

public class NestTeamSceneConfig : MonoBehaviour
{
	[SerializeField]
	private Vector3 _fakeLightLocalEulerAngles = new Vector3(76.66f, 104.4f, 0f);

	public Vector3 FakeLightLocalEulerAngles => _fakeLightLocalEulerAngles;
}
