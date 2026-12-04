using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling;

public class PerfectCullingSceneGroup : PerfectCullingMonoGroup
{
	[SerializeField]
	private Renderer[] renderers = Array.Empty<Renderer>();

	[SerializeField]
	private Behaviour[] behaviours = Array.Empty<Behaviour>();

	public override List<Renderer> Renderers
	{
		get
		{
			List<Renderer> list = new List<Renderer>((renderers != null) ? renderers : Array.Empty<Renderer>());
			list.RemoveAll((Renderer r) => r == null);
			return list;
		}
	}

	public override List<Behaviour> UnityBehaviours
	{
		get
		{
			List<Behaviour> list = new List<Behaviour>((behaviours != null) ? behaviours : Array.Empty<Behaviour>());
			list.RemoveAll((Behaviour r) => r == null);
			return list;
		}
	}

	public void SetRenderers(Renderer[] newRenderers)
	{
		renderers = newRenderers;
	}

	public override void PreSceneSave(PerfectCullingBakingBehaviour bakingBehaviour)
	{
	}

	public override void PreBake(PerfectCullingBakingBehaviour bakingBehaviour)
	{
	}

	public override void PostBake(PerfectCullingBakingBehaviour bakingBehaviour)
	{
	}
}
