using System;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class InstanceDefinitionSnapshot
{
	internal readonly InstanceDefinitionData[] Definitions;

	internal readonly InstanceRenderPartData[] RenderParts;

	internal readonly InstanceObbColliderData[] Obbs;

	internal readonly InstanceSphereColliderData[] Spheres;

	internal readonly InstanceCutoutDefinitionData[] Cutouts;

	internal InstanceDefinitionSnapshot(InstanceDefinitionData[] definitions, InstanceRenderPartData[] renderParts, InstanceObbColliderData[] obbs, InstanceSphereColliderData[] spheres, InstanceCutoutDefinitionData[] cutouts)
	{
		Definitions = CloneOrEmpty(definitions);
		RenderParts = CloneOrEmpty(renderParts);
		Obbs = CloneOrEmpty(obbs);
		Spheres = CloneOrEmpty(spheres);
		Cutouts = CloneOrEmpty(cutouts);
		InstanceDefinitionValidator.ValidateRuntimeData(Definitions, RenderParts, Obbs, Spheres);
	}

	private static T[] CloneOrEmpty<T>(T[] values)
	{
		if (values != null && values.Length != 0)
		{
			return (T[])values.Clone();
		}
		return Array.Empty<T>();
	}
}
