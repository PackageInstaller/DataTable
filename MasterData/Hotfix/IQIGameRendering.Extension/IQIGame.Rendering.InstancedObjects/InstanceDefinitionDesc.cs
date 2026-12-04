using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

internal struct InstanceDefinitionDesc(Bounds localBounds, InstanceRenderPartData[] renderParts, InstanceObbColliderData[] obbs = null, InstanceSphereColliderData[] spheres = null, InstanceCutoutDefinitionData? cutout = null)
{
	public Bounds LocalBounds = localBounds;

	public InstanceRenderPartData[] RenderParts = renderParts;

	public InstanceObbColliderData[] Obbs = obbs;

	public InstanceSphereColliderData[] Spheres = spheres;

	public InstanceCutoutDefinitionData? Cutout = cutout;
}
