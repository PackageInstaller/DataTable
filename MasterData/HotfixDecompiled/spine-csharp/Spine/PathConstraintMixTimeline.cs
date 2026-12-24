namespace Spine
{
	public class PathConstraintMixTimeline : CurveTimeline, IConstraintTimeline
	{
		public const int ENTRIES = 4;

		private const int ROTATE = 1;

		private const int X = 2;

		private const int Y = 3;

		private readonly int constraintIndex;

		public override int FrameEntries => 4;

		public int ConstraintIndex => constraintIndex;

		public PathConstraintMixTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, 0x280000000000000uL | (ulong)(uint)constraintIndex)
		{
			this.constraintIndex = constraintIndex;
		}

		public void SetFrame(int frame, float time, float mixRotate, float mixX, float mixY)
		{
			frame <<= 2;
			frames[frame] = time;
			frames[frame + 1] = mixRotate;
			frames[frame + 2] = mixX;
			frames[frame + 3] = mixY;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			PathConstraint pathConstraint = (PathConstraint)skeleton.constraints.Items[constraintIndex];
			if (!pathConstraint.active)
			{
				return;
			}
			PathConstraintPose pathConstraintPose = (appliedPose ? pathConstraint.appliedPose : pathConstraint.pose);
			float[] array = frames;
			if (time < array[0])
			{
				PathConstraintPose setupPose = pathConstraint.data.setupPose;
				switch (from)
				{
				case MixFrom.Setup:
					pathConstraintPose.mixRotate = setupPose.mixRotate;
					pathConstraintPose.mixX = setupPose.mixX;
					pathConstraintPose.mixY = setupPose.mixY;
					break;
				case MixFrom.First:
					pathConstraintPose.mixRotate += (setupPose.mixRotate - pathConstraintPose.mixRotate) * alpha;
					pathConstraintPose.mixX += (setupPose.mixX - pathConstraintPose.mixX) * alpha;
					pathConstraintPose.mixY += (setupPose.mixY - pathConstraintPose.mixY) * alpha;
					break;
				}
				return;
			}
			int num = Timeline.Search(array, time, 4);
			int num2 = (int)curves[num >> 2];
			float num3;
			float num4;
			float num5;
			switch (num2)
			{
			case 0:
			{
				float num6 = array[num];
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				float num7 = (time - num6) / (array[num + 4] - num6);
				num3 += (array[num + 4 + 1] - num3) * num7;
				num4 += (array[num + 4 + 2] - num4) * num7;
				num5 += (array[num + 4 + 3] - num5) * num7;
				break;
			}
			case 1:
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				break;
			default:
				num3 = GetBezierValue(time, num, 1, num2 - 2);
				num4 = GetBezierValue(time, num, 2, num2 + 18 - 2);
				num5 = GetBezierValue(time, num, 3, num2 + 36 - 2);
				break;
			}
			PathConstraintPose pathConstraintPose2 = ((from == MixFrom.Setup) ? pathConstraint.data.setupPose : pathConstraintPose);
			if (add)
			{
				pathConstraintPose.mixRotate = pathConstraintPose2.mixRotate + num3 * alpha;
				pathConstraintPose.mixX = pathConstraintPose2.mixX + num4 * alpha;
				pathConstraintPose.mixY = pathConstraintPose2.mixY + num5 * alpha;
			}
			else
			{
				pathConstraintPose.mixRotate = pathConstraintPose2.mixRotate + (num3 - pathConstraintPose2.mixRotate) * alpha;
				pathConstraintPose.mixX = pathConstraintPose2.mixX + (num4 - pathConstraintPose2.mixX) * alpha;
				pathConstraintPose.mixY = pathConstraintPose2.mixY + (num5 - pathConstraintPose2.mixY) * alpha;
			}
		}
	}
}
