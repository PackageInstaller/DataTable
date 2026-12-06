using UnityEngine;

namespace RootMotion.Demos;

public class MechSpiderParticles : MonoBehaviour
{
	public MechSpiderController mechSpiderController;

	private ParticleSystem JHCBBHFNIHJ;

	private void Start()
	{
		JHCBBHFNIHJ = (ParticleSystem)GetComponent(typeof(ParticleSystem));
	}

	private void Update()
	{
		float magnitude = mechSpiderController.BOENILHBBLD.magnitude;
		float constant = Mathf.Clamp(magnitude * 50f, 30f, 50f);
		ParticleSystem.EmissionModule emission = JHCBBHFNIHJ.emission;
		emission.rateOverTime = new ParticleSystem.MinMaxCurve(constant);
		ParticleSystem.MainModule main = JHCBBHFNIHJ.main;
		main.startColor = new Color(JHCBBHFNIHJ.main.startColor.color.r, JHCBBHFNIHJ.main.startColor.color.g, JHCBBHFNIHJ.main.startColor.color.b, Mathf.Clamp(magnitude, 0.4f, 1f));
	}
}
