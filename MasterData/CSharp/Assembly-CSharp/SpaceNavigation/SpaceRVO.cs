using SpaceNavigation.Algorithm.RVO2;
using UnityEngine;

namespace SpaceNavigation;

public class SpaceRVO : MonoBehaviour
{
	private static RVOSimulator _simulator;

	public static RVOSimulator Instance => _simulator ?? (_simulator = new RVOSimulator());

	private void Update()
	{
		Instance.DoStep(Time.deltaTime);
	}
}
