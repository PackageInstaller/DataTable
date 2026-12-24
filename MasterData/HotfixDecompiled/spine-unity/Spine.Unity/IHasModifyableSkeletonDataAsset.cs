namespace Spine.Unity
{
	public interface IHasModifyableSkeletonDataAsset : IHasSkeletonDataAsset, ISpineComponent
	{
		new SkeletonDataAsset SkeletonDataAsset { get; set; }
	}
}
