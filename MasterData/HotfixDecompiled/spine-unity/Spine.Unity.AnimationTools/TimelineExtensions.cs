namespace Spine.Unity.AnimationTools
{
	public static class TimelineExtensions
	{
		public static Vector2 Evaluate(this TranslateTimeline timeline, float time, SkeletonData skeletonData = null)
		{
			if (time < timeline.Frames[0])
			{
				return Vector2.zero;
			}
			timeline.GetCurveValue(out var x, out var y, time);
			if (skeletonData == null)
			{
				return new Vector2(x, y);
			}
			BonePose setupPose = skeletonData.Bones.Items[timeline.BoneIndex].GetSetupPose();
			return new Vector2(setupPose.X + x, setupPose.Y + y);
		}

		public static Vector2 Evaluate(TranslateXTimeline xTimeline, TranslateYTimeline yTimeline, float time, SkeletonData skeletonData = null)
		{
			float num = 0f;
			float num2 = 0f;
			if (xTimeline != null && time > xTimeline.Frames[0])
			{
				num = xTimeline.GetCurveValue(time);
			}
			if (yTimeline != null && time > yTimeline.Frames[0])
			{
				num2 = yTimeline.GetCurveValue(time);
			}
			if (skeletonData == null)
			{
				return new Vector2(num, num2);
			}
			BoneData[] items = skeletonData.Bones.Items;
			BoneData boneData = items[xTimeline.BoneIndex];
			BoneData boneData2 = items[yTimeline.BoneIndex];
			return new Vector2(boneData.GetSetupPose().X + num, boneData2.GetSetupPose().Y + num2);
		}

		public static float Evaluate(this RotateTimeline timeline, float time, SkeletonData skeletonData = null)
		{
			if (time < timeline.Frames[0])
			{
				return 0f;
			}
			float curveValue = timeline.GetCurveValue(time);
			if (skeletonData == null)
			{
				return curveValue;
			}
			return skeletonData.Bones.Items[timeline.BoneIndex].GetSetupPose().Rotation + curveValue;
		}

		public static Vector2 EvaluateTranslateXYMix(this TransformConstraintTimeline timeline, float time)
		{
			if (time < timeline.Frames[0])
			{
				return Vector2.zero;
			}
			timeline.GetCurveValue(out var _, out var x, out var y, out var _, out var _, out var _, time);
			return new Vector2(x, y);
		}

		public static float EvaluateRotateMix(this TransformConstraintTimeline timeline, float time)
		{
			if (time < timeline.Frames[0])
			{
				return 0f;
			}
			timeline.GetCurveValue(out var rotate, out var _, out var _, out var _, out var _, out var _, time);
			return rotate;
		}

		public static TranslateTimeline FindTranslateTimelineForBone(this Animation a, int boneIndex)
		{
			foreach (Timeline timeline in a.Timelines)
			{
				if (!timeline.GetType().IsSubclassOf(typeof(TranslateTimeline)) && timeline is TranslateTimeline translateTimeline && translateTimeline.BoneIndex == boneIndex)
				{
					return translateTimeline;
				}
			}
			return null;
		}

		public static T FindTimelineForBone<T>(this Animation a, int boneIndex) where T : class, IBoneTimeline
		{
			foreach (Timeline timeline in a.Timelines)
			{
				if (timeline is T val && val.BoneIndex == boneIndex)
				{
					return val;
				}
			}
			return null;
		}

		public static TransformConstraintTimeline FindTransformConstraintTimeline(this Animation a, int transformConstraintIndex)
		{
			foreach (Timeline timeline in a.Timelines)
			{
				if (!timeline.GetType().IsSubclassOf(typeof(TransformConstraintTimeline)) && timeline is TransformConstraintTimeline transformConstraintTimeline && transformConstraintTimeline.ConstraintIndex == transformConstraintIndex)
				{
					return transformConstraintTimeline;
				}
			}
			return null;
		}
	}
}
