using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class RealTimeParticle : MonoBehaviour
{
	private double _0024lzA;

	private ParticleSystem _0024LzA;

	private void Awake()
	{
		_0024LzA = GetComponent<ParticleSystem>();
	}

	private void OnEnable()
	{
		_0024lzA = Time.realtimeSinceStartup;
	}

	private void Update()
	{
		float t = Time.realtimeSinceStartup - (float)_0024lzA;
		_0024LzA.Simulate(t, withChildren: true, restart: false);
		_0024lzA = Time.realtimeSinceStartup;
	}
}
