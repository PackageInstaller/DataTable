namespace Spine.Unity
{
	public struct SkeletonComponents<Renderer, Animation>(Renderer skeletonRenderer, Animation skeletonAnimation)
	{
		public Renderer skeletonRenderer = skeletonRenderer;

		public Animation skeletonAnimation = skeletonAnimation;
	}
}
