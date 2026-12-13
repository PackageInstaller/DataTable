using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class TrailEffectHelper : MonoBehaviour
{
	public List<TrailRenderer> m_trailRenderers = new List<TrailRenderer>();

	public void _0024TSb()
	{
		foreach (TrailRenderer trailRenderer in m_trailRenderers)
		{
			if (!(trailRenderer == null))
			{
				trailRenderer.enabled = !trailRenderer.enabled;
				trailRenderer.Clear();
				trailRenderer.enabled = !trailRenderer.enabled;
			}
		}
	}
}
