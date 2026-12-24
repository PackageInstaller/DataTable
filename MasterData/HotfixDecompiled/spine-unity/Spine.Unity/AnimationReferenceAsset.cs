namespace Spine.Unity
{
	[CreateAssetMenu(menuName = "Spine/Animation Reference Asset", order = 100)]
	public class AnimationReferenceAsset : ScriptableObject, IHasSkeletonDataAsset, ISpineComponent
	{
		private const bool QuietSkeletonData = true;

		[SerializeField]
		protected SkeletonDataAsset skeletonDataAsset;

		[SerializeField]
		[SpineAnimation("", "", true, false, false)]
		protected string animationName;

		private Animation animation;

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

		public string AnimationName
		{
			get
			{
				return animationName;
			}
			set
			{
				if (!(animationName == value))
				{
					animationName = value;
					Initialize();
				}
			}
		}

		public Animation Animation
		{
			get
			{
				if (animation == null)
				{
					Initialize();
				}
				return animation;
			}
		}

		public void Clear()
		{
			animation = null;
		}

		public void Initialize()
		{
			if (!(skeletonDataAsset == null))
			{
				animation = skeletonDataAsset.GetSkeletonData(quiet: true)?.FindAnimation(animationName);
				if (animation == null)
				{
					UnityEngine.Debug.LogWarningFormat("Animation '{0}' not found in SkeletonData : {1}.", animationName, skeletonDataAsset.name);
				}
			}
		}

		public static implicit operator Animation(AnimationReferenceAsset asset)
		{
			return asset.Animation;
		}
	}
}
