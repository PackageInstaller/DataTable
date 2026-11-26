using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
public class TrailFix : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem trailParticle;

	[Tooltip("是否自动清空防止拖尾过长")]
	[SerializeField]
	private bool autoClear = true;

	private Bounds particalBounds;

	private void OnBecameVisible()
	{
		if ((bool)trailParticle)
		{
			if (autoClear)
			{
				trailParticle.Clear();
			}
			ParticleSystem.MainModule main = trailParticle.main;
			ParticleSystemCullingMode cullingMode = main.cullingMode;
			if (cullingMode != ParticleSystemCullingMode.AlwaysSimulate)
			{
				main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
				main.cullingMode = cullingMode;
			}
		}
	}
}
