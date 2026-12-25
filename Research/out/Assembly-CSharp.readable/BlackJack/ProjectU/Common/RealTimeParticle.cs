using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class RealTimeParticle : MonoBehaviour
{
	private double _0024eBb;

	private ParticleSystem _0024EBb;

	private void Awake()
	{
		_0024EBb = GetComponent<ParticleSystem>();
	}

	private void OnEnable()
	{
		_0024eBb = Time.realtimeSinceStartup;
	}

	private void Update()
	{
		float t = Time.realtimeSinceStartup - (float)_0024eBb;
		_0024EBb.Simulate(t, withChildren: true, restart: false);
		_0024eBb = Time.realtimeSinceStartup;
	}
}
