namespace Animancer
{
	[Serializable]
	public class DirectionalClipTransition : ClipTransition, ICopyable<DirectionalClipTransition>
	{
		[SerializeField]
		[Tooltip("The animations which used to determine the Clip")]
		private DirectionalAnimationSet _AnimationSet;

		public const string AnimationSetField = "_AnimationSet";

		public ref DirectionalAnimationSet AnimationSet => ref _AnimationSet;

		public override UnityEngine.Object MainObject => _AnimationSet;

		public void SetDirection(Vector2 direction)
		{
			Clip = _AnimationSet.GetClip(direction);
		}

		public void SetDirection(int direction)
		{
			Clip = _AnimationSet.GetClip(direction);
		}

		public void SetDirection(DirectionalAnimationSet.Direction direction)
		{
			Clip = _AnimationSet.GetClip(direction);
		}

		public void SetDirection(DirectionalAnimationSet8.Direction direction)
		{
			Clip = _AnimationSet.GetClip((int)direction);
		}

		public override void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			base.GatherAnimationClips(clips);
			clips.GatherFromSource(_AnimationSet);
		}

		public virtual void CopyFrom(DirectionalClipTransition copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			if (copyFrom == null)
			{
				_AnimationSet = null;
			}
			else
			{
				_AnimationSet = copyFrom._AnimationSet;
			}
		}
	}
}
