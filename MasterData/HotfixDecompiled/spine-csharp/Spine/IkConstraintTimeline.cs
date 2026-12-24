namespace Spine
{
	public class IkConstraintTimeline : CurveTimeline, IConstraintTimeline
	{
		public const int ENTRIES = 6;

		private const int MIX = 1;

		private const int SOFTNESS = 2;

		private const int BEND_DIRECTION = 3;

		private const int COMPRESS = 4;

		private const int STRETCH = 5;

		private readonly int constraintIndex;

		public override int FrameEntries => 6;

		public int ConstraintIndex => constraintIndex;

		public IkConstraintTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, 0x200000000000000uL | (ulong)(uint)constraintIndex)
		{
			this.constraintIndex = constraintIndex;
		}

		public void SetFrame(int frame, float time, float mix, float softness, int bendDirection, bool compress, bool stretch)
		{
			frame *= 6;
			frames[frame] = time;
			frames[frame + 1] = mix;
			frames[frame + 2] = softness;
			frames[frame + 3] = bendDirection;
			frames[frame + 4] = (compress ? 1 : 0);
			frames[frame + 5] = (stretch ? 1 : 0);
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			IkConstraint ikConstraint = (IkConstraint)skeleton.constraints.Items[constraintIndex];
			if (!ikConstraint.active)
			{
				return;
			}
			IkConstraintPose ikConstraintPose = (appliedPose ? ikConstraint.appliedPose : ikConstraint.pose);
			float[] array = frames;
			if (time < array[0])
			{
				IkConstraintPose setupPose = ikConstraint.data.setupPose;
				switch (from)
				{
				case MixFrom.Setup:
					ikConstraintPose.mix = setupPose.mix;
					ikConstraintPose.softness = setupPose.softness;
					ikConstraintPose.bendDirection = setupPose.bendDirection;
					ikConstraintPose.compress = setupPose.compress;
					ikConstraintPose.stretch = setupPose.stretch;
					break;
				case MixFrom.First:
					ikConstraintPose.mix += (setupPose.mix - ikConstraintPose.mix) * alpha;
					ikConstraintPose.softness += (setupPose.softness - ikConstraintPose.softness) * alpha;
					ikConstraintPose.bendDirection = setupPose.bendDirection;
					ikConstraintPose.compress = setupPose.compress;
					ikConstraintPose.stretch = setupPose.stretch;
					break;
				}
				return;
			}
			int num = Timeline.Search(array, time, 6);
			int num2 = (int)curves[num / 6];
			float num3;
			float num4;
			switch (num2)
			{
			case 0:
			{
				float num5 = array[num];
				num3 = array[num + 1];
				num4 = array[num + 2];
				float num6 = (time - num5) / (array[num + 6] - num5);
				num3 += (array[num + 6 + 1] - num3) * num6;
				num4 += (array[num + 6 + 2] - num4) * num6;
				break;
			}
			case 1:
				num3 = array[num + 1];
				num4 = array[num + 2];
				break;
			default:
				num3 = GetBezierValue(time, num, 1, num2 - 2);
				num4 = GetBezierValue(time, num, 2, num2 + 18 - 2);
				break;
			}
			IkConstraintPose ikConstraintPose2 = ((from == MixFrom.Setup) ? ikConstraint.data.setupPose : ikConstraintPose);
			ikConstraintPose.mix = ikConstraintPose2.mix + (num3 - ikConstraintPose2.mix) * alpha;
			ikConstraintPose.softness = ikConstraintPose2.softness + (num4 - ikConstraintPose2.softness) * alpha;
			if (mixOut)
			{
				if (from == MixFrom.Setup)
				{
					ikConstraintPose.bendDirection = ikConstraintPose2.bendDirection;
					ikConstraintPose.compress = ikConstraintPose2.compress;
					ikConstraintPose.stretch = ikConstraintPose2.stretch;
				}
			}
			else
			{
				ikConstraintPose.bendDirection = (int)array[num + 3];
				ikConstraintPose.compress = array[num + 4] != 0f;
				ikConstraintPose.stretch = array[num + 5] != 0f;
			}
		}
	}
}
