using UnityEngine;

namespace Koenigz.PerfectCulling;

[RequireComponent(typeof(Renderer))]
public class PerfectCullingRendererTag : MonoBehaviour
{
	[SerializeField]
	private bool excludeRendererFromBake;

	[SerializeField]
	private bool renderDoubleSided;

	[SerializeField]
	private EBakeRenderMode forcedBakeRenderMode;

	public bool ExcludeRendererFromBake
	{
		get
		{
			return excludeRendererFromBake;
		}
		set
		{
			excludeRendererFromBake = value;
		}
	}

	public bool RenderDoubleSided
	{
		get
		{
			return renderDoubleSided;
		}
		set
		{
			renderDoubleSided = value;
		}
	}

	public EBakeRenderMode ForcedBakeRenderMode
	{
		get
		{
			return forcedBakeRenderMode;
		}
		set
		{
			forcedBakeRenderMode = value;
		}
	}
}
