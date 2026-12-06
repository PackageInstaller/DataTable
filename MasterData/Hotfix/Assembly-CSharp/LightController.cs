using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;

public class LightController : MonoBehaviour
{
	public Light2D explosionLight;

	public float explosionLightIntensity;

	[CompilerGenerated]
	private void ODKDADHJCMP()
	{
		DOVirtual.Float(explosionLightIntensity, 0f, 0.1f, JOHMDEFMAFI);
	}

	public LightController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnEnable()
	{
		explosionLight = GameObject.Find("Global Light 2D").GetComponent<Light2D>();
		DOVirtual.Float(0f, explosionLightIntensity, 0.05f, JOHMDEFMAFI).OnComplete(() =>
		{
			DOVirtual.Float(explosionLightIntensity, 0f, 0.1f, JOHMDEFMAFI);
		});
	}

	private void JOHMDEFMAFI(float MDLJCPCEJCM)
	{
		explosionLight.intensity = MDLJCPCEJCM;
	}
}
