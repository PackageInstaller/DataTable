namespace Spine.Unity
{
	public interface ISkeletonRendererEvents
	{
		event SkeletonRendererDelegate UpdateLocal;

		event SkeletonRendererDelegate UpdateWorld;

		event SkeletonRendererDelegate UpdateComplete;

		event SkeletonRendererDelegate OnRebuild;

		event SkeletonRendererDelegate OnMeshAndMaterialsUpdated;
	}
}
