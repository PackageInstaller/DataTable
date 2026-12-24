namespace Spine.Unity
{
	public class AnimationReferenceAssetContainer : ScriptableObject
	{
		[SerializeField]
		protected SkeletonDataAsset skeletonDataAsset;

		public SkeletonDataAsset SkeletonDataAsset
		{
			get
			{
				return skeletonDataAsset;
			}
			set
			{
				skeletonDataAsset = value;
			}
		}
	}
}
