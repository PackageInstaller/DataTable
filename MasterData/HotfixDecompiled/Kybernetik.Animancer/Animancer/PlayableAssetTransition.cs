namespace Animancer
{
	[Serializable]
	public class PlayableAssetTransition : Transition<PlayableAssetState>, IAnimationClipCollection, ICopyable<PlayableAssetTransition>
	{
		[SerializeField]
		[Tooltip("The asset to play")]
		private PlayableAsset _Asset;

		public const string AssetField = "_Asset";

		[SerializeField]
		[Tooltip("• Enabled = use FadeMode.FromStart and restart at this time.\n• Disabled = use FadeMode.FixedSpeed and continue from the current time if already playing.\n• x = Normalized, s = Seconds, f = Frames")]
		private float _NormalizedStartTime = float.NaN;

		[SerializeField]
		[Tooltip("The objects controlled by each of the tracks in the Asset")]
		[NonReorderable]
		private UnityEngine.Object[] _Bindings;

		public const string BindingsField = "_Bindings";

		public ref PlayableAsset Asset => ref _Asset;

		public override UnityEngine.Object MainObject => _Asset;

		public override float NormalizedStartTime
		{
			get
			{
				return _NormalizedStartTime;
			}
			set
			{
				_NormalizedStartTime = value;
			}
		}

		public ref UnityEngine.Object[] Bindings => ref _Bindings;

		public override float MaximumDuration
		{
			get
			{
				if (!(_Asset != null))
				{
					return 0f;
				}
				return (float)_Asset.duration;
			}
		}

		public override bool IsValid => _Asset != null;

		public override PlayableAssetState CreateState()
		{
			State = new PlayableAssetState(_Asset);
			State.SetBindings(_Bindings);
			return State;
		}

		public override void Apply(AnimancerState state)
		{
			Transition<PlayableAssetState>.ApplyNormalizedStartTime(state, _NormalizedStartTime);
			base.Apply(state);
		}

		void IAnimationClipCollection.GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			clips.GatherFromAsset(_Asset);
		}

		public override Transition<PlayableAssetState> Clone(CloneContext context)
		{
			return new PlayableAssetTransition();
		}

		public sealed override void CopyFrom(Transition<PlayableAssetState> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(PlayableAssetTransition copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			if (copyFrom == null)
			{
				_Asset = null;
				_NormalizedStartTime = float.NaN;
				_Bindings = null;
			}
			else
			{
				_Asset = copyFrom._Asset;
				_NormalizedStartTime = copyFrom._NormalizedStartTime;
				AnimancerUtilities.CopyExactArray(copyFrom._Bindings, ref _Bindings);
			}
		}

		[TryCreateTransition]
		public static ITransitionDetailed TryCreateTransition(UnityEngine.Object target)
		{
			if (target is PlayableAsset playableAsset)
			{
				PlayableAssetTransition playableAssetTransition = new PlayableAssetTransition();
				playableAssetTransition.Asset = playableAsset;
				return playableAssetTransition;
			}
			return null;
		}
	}
}
