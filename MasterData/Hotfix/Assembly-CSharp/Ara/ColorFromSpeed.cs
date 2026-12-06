using UnityEngine;

namespace Ara;

[RequireComponent(typeof(AraTrail))]
public class ColorFromSpeed : MonoBehaviour
{
	private AraTrail CAMPELKPAMJ;

	[Tooltip("Maps trail speed to color. Control how much speed is transferred to the trail by setting inertia > 0. The trail will be colorized even if physics are disabled. ")]
	public Gradient colorFromSpeed = new Gradient();

	[Tooltip("Min speed used to map speed to color.")]
	public float minSpeed;

	[Tooltip("Max speed used to map speed to color.")]
	public float maxSpeed = 5f;

	private void OnEnable()
	{
		CAMPELKPAMJ = GetComponent<AraTrail>();
		CAMPELKPAMJ.CICGJCBICOL += NKAAJECCOIL;
	}

	private void OnDisable()
	{
		CAMPELKPAMJ.CICGJCBICOL -= NKAAJECCOIL;
	}

	private void NKAAJECCOIL()
	{
		float num = Mathf.Max(1E-05f, maxSpeed - minSpeed);
		for (int i = 0; i < CAMPELKPAMJ.points.PLOJGEPEHHL; i++)
		{
			AraTrail.EIJLHFDGNEF iMBDBDFDNLH = CAMPELKPAMJ.points.get_Item(i);
			iMBDBDFDNLH.DEMILDDLMBN = colorFromSpeed.Evaluate((iMBDBDFDNLH.BIMLBBMNGDF.magnitude - minSpeed) / num);
			CAMPELKPAMJ.points.set_Item(i, iMBDBDFDNLH);
		}
	}
}
