namespace Spine.Unity
{
	public interface ISkeletonComponent : IHasModifyableSkeletonDataAsset, IHasSkeletonDataAsset, ISpineComponent
	{
		Skeleton Skeleton { get; set; }

		MonoBehaviour Component { get; }
	}
}
