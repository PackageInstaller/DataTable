namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#SkeletonRootMotion")]
	public class SkeletonRootMotion : SkeletonRootMotionBase
	{
		private const int DefaultAnimationTrackFlags = -1;

		public int animationTrackFlags = -1;

		private AnimationState animationState;

		private SkeletonGraphic skeletonGraphic;

		protected override float AdditionalScale
		{
			get
			{
				if (!skeletonGraphic)
				{
					return 1f;
				}
				return skeletonGraphic.MeshScale;
			}
		}

		public override Vector2 GetRemainingRootMotion(int trackIndex)
		{
			TrackEntry track = animationState.GetTrack(trackIndex);
			if (track == null)
			{
				return Vector2.zero;
			}
			Animation animation = track.Animation;
			float animationTime = track.AnimationTime;
			float duration = animation.Duration;
			return GetAnimationRootMotion(animationTime, duration, animation);
		}

		public override RootMotionInfo GetRootMotionInfo(int trackIndex)
		{
			TrackEntry track = animationState.GetTrack(trackIndex);
			if (track == null)
			{
				return default;
			}
			_ = track.Animation;
			float animationTime = track.AnimationTime;
			return GetAnimationRootMotionInfo(track.Animation, animationTime);
		}

		protected override void Reset()
		{
			base.Reset();
			animationTrackFlags = -1;
		}

		public override void Initialize()
		{
			base.Initialize();
			animationState = (animationComponent as IAnimationStateComponent)?.AnimationState;
			skeletonGraphic = GetComponent<SkeletonGraphic>();
		}

		protected override Vector2 CalculateAnimationsMovementDelta()
		{
			Vector2 zero = Vector2.zero;
			int count = animationState.Tracks.Count;
			for (int i = 0; i < count; i++)
			{
				if (animationTrackFlags != -1 && (animationTrackFlags & (1 << i)) == 0)
				{
					continue;
				}
				TrackEntry trackEntry = animationState.GetTrack(i);
				TrackEntry next = null;
				while (trackEntry != null)
				{
					Animation animation = trackEntry.Animation;
					float animationLast = trackEntry.AnimationLast;
					float animationTime = trackEntry.AnimationTime;
					Vector2 currentDelta = GetAnimationRootMotion(animationLast, animationTime, animation);
					if (currentDelta != Vector2.zero)
					{
						ApplyMixAlphaToDelta(ref currentDelta, next, trackEntry);
						zero += currentDelta;
					}
					next = trackEntry;
					trackEntry = trackEntry.MixingFrom;
				}
			}
			return zero;
		}

		protected override float CalculateAnimationsRotationDelta()
		{
			float num = 0f;
			int count = animationState.Tracks.Count;
			for (int i = 0; i < count; i++)
			{
				if (animationTrackFlags != -1 && (animationTrackFlags & (1 << i)) == 0)
				{
					continue;
				}
				TrackEntry trackEntry = animationState.GetTrack(i);
				TrackEntry next = null;
				while (trackEntry != null)
				{
					Animation animation = trackEntry.Animation;
					float animationLast = trackEntry.AnimationLast;
					float animationTime = trackEntry.AnimationTime;
					float currentDelta = GetAnimationRootMotionRotation(animationLast, animationTime, animation);
					if (currentDelta != 0f)
					{
						ApplyMixAlphaToDelta(ref currentDelta, next, trackEntry);
						num += currentDelta;
					}
					next = trackEntry;
					trackEntry = trackEntry.MixingFrom;
				}
			}
			return num;
		}

		private void ApplyMixAlphaToDelta(ref Vector2 currentDelta, TrackEntry next, TrackEntry entry)
		{
			float cumulatedMixAlpha = 1f;
			GetMixAlpha(ref cumulatedMixAlpha, next, entry);
			currentDelta *= cumulatedMixAlpha;
		}

		private void ApplyMixAlphaToDelta(ref float currentDelta, TrackEntry next, TrackEntry entry)
		{
			float cumulatedMixAlpha = 1f;
			GetMixAlpha(ref cumulatedMixAlpha, next, entry);
			currentDelta *= cumulatedMixAlpha;
		}

		private void GetMixAlpha(ref float cumulatedMixAlpha, TrackEntry next, TrackEntry entry)
		{
			if (next != null)
			{
				float num = ((next.MixDuration == 0f) ? 1f : Mathf.Min(1f, next.MixTime / next.MixDuration));
				float num2 = ((entry.MixingFrom == null || entry.MixDuration == 0f) ? 1f : Mathf.Min(1f, entry.MixTime / entry.MixDuration));
				float num3 = entry.Alpha * num2 * (1f - num);
				cumulatedMixAlpha *= num3;
			}
			else
			{
				float num4 = ((entry.MixDuration == 0f) ? 1f : Mathf.Min(1f, entry.Alpha * (entry.MixTime / entry.MixDuration)));
				cumulatedMixAlpha *= num4;
			}
		}
	}
}
