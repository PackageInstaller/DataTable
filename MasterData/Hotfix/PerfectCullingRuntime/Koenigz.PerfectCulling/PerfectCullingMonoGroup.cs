using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling;

public abstract class PerfectCullingMonoGroup : MonoBehaviour
{
	[Header("Allows to exclude this from other PerfectCullingBakingBehaviours")]
	[SerializeField]
	public PerfectCullingBakingBehaviour[] restrictToBehaviours = Array.Empty<PerfectCullingBakingBehaviour>();

	public virtual List<Renderer> Renderers
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual List<Behaviour> UnityBehaviours
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public abstract void PreSceneSave(PerfectCullingBakingBehaviour bakingBehaviour);

	public abstract void PreBake(PerfectCullingBakingBehaviour bakingBehaviour);

	public abstract void PostBake(PerfectCullingBakingBehaviour bakingBehaviour);
}
