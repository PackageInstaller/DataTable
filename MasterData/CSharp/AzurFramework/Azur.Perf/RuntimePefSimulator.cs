using UnityEngine;

namespace Azur.Perf;

public class RuntimePefSimulator : MonoBehaviour
{
	public MemoryLevel memoryLevel;

	public bool simulateMemory;

	private void Reset()
	{
		memoryLevel = RuntimePerf.memoryLevel;
		simulateMemory = false;
	}

	private void OnValidate()
	{
		if (simulateMemory)
		{
			RuntimePerf.instance.SimulateMemoryLevel(memoryLevel, notifyEventForce: true);
		}
		else
		{
			RuntimePerf.instance.StopSimulateMemoryLevel(notifyEventForce: true);
		}
	}
}
