using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class RealTimeParticle : MonoBehaviour
{
	private double _0024Gbb;

	private ParticleSystem _0024hbb;

	private void Awake()
	{
		_0024hbb = GetComponent<ParticleSystem>();
	}

	private void OnEnable()
	{
		_0024Gbb = Time.realtimeSinceStartup;
	}

	private void Update()
	{
		float t = Time.realtimeSinceStartup - (float)_0024Gbb;
		_0024hbb.Simulate(t, withChildren: true, restart: false);
		_0024Gbb = Time.realtimeSinceStartup;
	}
}
