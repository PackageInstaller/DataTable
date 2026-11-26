using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class LookdevReflectionUpdate : MonoBehaviour
{
	public ReflectionProbe probe;

	private void Update()
	{
		if (!Application.isPlaying)
		{
			probe = GetComponent<ReflectionProbe>();
			probe.mode = ReflectionProbeMode.Realtime;
			probe.refreshMode = ReflectionProbeRefreshMode.EveryFrame;
			probe.importance = 100;
			probe.intensity = 1f;
			probe.RenderProbe();
		}
	}
}
