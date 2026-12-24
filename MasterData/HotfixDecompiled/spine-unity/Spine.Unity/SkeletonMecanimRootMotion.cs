namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#SkeletonMecanimRootMotion")]
	public class SkeletonMecanimRootMotion : SkeletonRootMotionBase
	{
		private const int DefaultMecanimLayerFlags = -1;

		public int mecanimLayerFlags = -1;

		protected Vector2 movementDelta;

		protected float rotationDelta;

		private SkeletonMecanim skeletonMecanim;

		public SkeletonMecanim SkeletonMecanim
		{
			get
			{
				if (!skeletonMecanim)
				{
					return skeletonMecanim = GetComponent<SkeletonMecanim>();
				}
				return skeletonMecanim;
			}
		}

		public override Vector2 GetRemainingRootMotion(int layerIndex)
		{
			KeyValuePair<Animation, float> activeAnimationAndTime = skeletonMecanim.Translator.GetActiveAnimationAndTime(layerIndex);
			Animation key = activeAnimationAndTime.Key;
			float value = activeAnimationAndTime.Value;
			if (key == null)
			{
				return Vector2.zero;
			}
			float startTime = value;
			float duration = key.Duration;
			return GetAnimationRootMotion(startTime, duration, key);
		}

		public override RootMotionInfo GetRootMotionInfo(int layerIndex)
		{
			KeyValuePair<Animation, float> activeAnimationAndTime = skeletonMecanim.Translator.GetActiveAnimationAndTime(layerIndex);
			Animation key = activeAnimationAndTime.Key;
			float value = activeAnimationAndTime.Value;
			if (key == null)
			{
				return default;
			}
			return GetAnimationRootMotionInfo(key, value);
		}

		protected override void Reset()
		{
			base.Reset();
			mecanimLayerFlags = -1;
		}

		public override void Initialize()
		{
			base.Initialize();
			skeletonMecanim = GetComponent<SkeletonMecanim>();
			if ((bool)skeletonMecanim)
			{
				skeletonMecanim.Translator.OnClipApplied -= OnClipApplied;
				skeletonMecanim.Translator.OnClipApplied += OnClipApplied;
			}
		}

		private void OnClipApplied(Animation animation, int layerIndex, float weight, float time, float lastTime, bool playsBackward)
		{
			if ((mecanimLayerFlags & (1 << layerIndex)) == 0 || weight == 0f)
			{
				return;
			}
			if (!playsBackward)
			{
				movementDelta += weight * GetAnimationRootMotion(lastTime, time, animation);
			}
			else
			{
				movementDelta -= weight * GetAnimationRootMotion(time, lastTime, animation);
			}
			if (transformRotation)
			{
				if (!playsBackward)
				{
					rotationDelta += weight * GetAnimationRootMotionRotation(lastTime, time, animation);
				}
				else
				{
					rotationDelta -= weight * GetAnimationRootMotionRotation(time, lastTime, animation);
				}
			}
		}

		protected override Vector2 CalculateAnimationsMovementDelta()
		{
			Vector2 result = movementDelta;
			movementDelta = Vector2.zero;
			return result;
		}

		protected override float CalculateAnimationsRotationDelta()
		{
			float result = rotationDelta;
			rotationDelta = 0f;
			return result;
		}
	}
}
