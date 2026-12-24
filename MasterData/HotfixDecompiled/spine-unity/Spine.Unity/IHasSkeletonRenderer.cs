namespace Spine.Unity
{
	public interface IHasSkeletonRenderer : ISpineComponent
	{
		ISkeletonRenderer Renderer { get; }
	}
}
