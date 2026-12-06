using UnityEngine;

namespace URPExtend;

public class URPExtend_LightAttenuation : MonoBehaviour
{
	[SerializeField]
	[Range(0.1f, 1f)]
	private float lightAttenuationPower = 1f;

	public float LightAttenuationPower => lightAttenuationPower;
}
