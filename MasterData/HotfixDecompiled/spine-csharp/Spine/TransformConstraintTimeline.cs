namespace Spine
{
	public class TransformConstraintTimeline : CurveTimeline, IConstraintTimeline
	{
		public const int ENTRIES = 7;

		private const int ROTATE = 1;

		private const int X = 2;

		private const int Y = 3;

		private const int SCALEX = 4;

		private const int SCALEY = 5;

		private const int SHEARY = 6;

		private readonly int constraintIndex;

		public override int FrameEntries => 7;

		public int ConstraintIndex => constraintIndex;

		public TransformConstraintTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, 0x220000000000000uL | (ulong)(uint)constraintIndex)
		{
			this.constraintIndex = constraintIndex;
			additive = true;
		}

		public void SetFrame(int frame, float time, float mixRotate, float mixX, float mixY, float mixScaleX, float mixScaleY, float mixShearY)
		{
			frame *= 7;
			frames[frame] = time;
			frames[frame + 1] = mixRotate;
			frames[frame + 2] = mixX;
			frames[frame + 3] = mixY;
			frames[frame + 4] = mixScaleX;
			frames[frame + 5] = mixScaleY;
			frames[frame + 6] = mixShearY;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			TransformConstraint transformConstraint = (TransformConstraint)skeleton.constraints.Items[constraintIndex];
			if (!transformConstraint.active)
			{
				return;
			}
			TransformConstraintPose transformConstraintPose = (appliedPose ? transformConstraint.appliedPose : transformConstraint.pose);
			float[] array = frames;
			if (time < array[0])
			{
				TransformConstraintPose setupPose = transformConstraint.data.setupPose;
				switch (from)
				{
				case MixFrom.Setup:
					transformConstraintPose.mixRotate = setupPose.mixRotate;
					transformConstraintPose.mixX = setupPose.mixX;
					transformConstraintPose.mixY = setupPose.mixY;
					transformConstraintPose.mixScaleX = setupPose.mixScaleX;
					transformConstraintPose.mixScaleY = setupPose.mixScaleY;
					transformConstraintPose.mixShearY = setupPose.mixShearY;
					break;
				case MixFrom.First:
					transformConstraintPose.mixRotate += (setupPose.mixRotate - transformConstraintPose.mixRotate) * alpha;
					transformConstraintPose.mixX += (setupPose.mixX - transformConstraintPose.mixX) * alpha;
					transformConstraintPose.mixY += (setupPose.mixY - transformConstraintPose.mixY) * alpha;
					transformConstraintPose.mixScaleX += (setupPose.mixScaleX - transformConstraintPose.mixScaleX) * alpha;
					transformConstraintPose.mixScaleY += (setupPose.mixScaleY - transformConstraintPose.mixScaleY) * alpha;
					transformConstraintPose.mixShearY += (setupPose.mixShearY - transformConstraintPose.mixShearY) * alpha;
					break;
				}
			}
			else
			{
				GetCurveValue(out var rotate, out var x, out var y, out var scaleX, out var scaleY, out var shearY, time);
				TransformConstraintPose transformConstraintPose2 = ((from == MixFrom.Setup) ? transformConstraint.data.setupPose : transformConstraintPose);
				if (add)
				{
					transformConstraintPose.mixRotate = transformConstraintPose2.mixRotate + rotate * alpha;
					transformConstraintPose.mixX = transformConstraintPose2.mixX + x * alpha;
					transformConstraintPose.mixY = transformConstraintPose2.mixY + y * alpha;
					transformConstraintPose.mixScaleX = transformConstraintPose2.mixScaleX + scaleX * alpha;
					transformConstraintPose.mixScaleY = transformConstraintPose2.mixScaleY + scaleY * alpha;
					transformConstraintPose.mixShearY = transformConstraintPose2.mixShearY + shearY * alpha;
				}
				else
				{
					transformConstraintPose.mixRotate = transformConstraintPose2.mixRotate + (rotate - transformConstraintPose2.mixRotate) * alpha;
					transformConstraintPose.mixX = transformConstraintPose2.mixX + (x - transformConstraintPose2.mixX) * alpha;
					transformConstraintPose.mixY = transformConstraintPose2.mixY + (y - transformConstraintPose2.mixY) * alpha;
					transformConstraintPose.mixScaleX = transformConstraintPose2.mixScaleX + (scaleX - transformConstraintPose2.mixScaleX) * alpha;
					transformConstraintPose.mixScaleY = transformConstraintPose2.mixScaleY + (scaleY - transformConstraintPose2.mixScaleY) * alpha;
					transformConstraintPose.mixShearY = transformConstraintPose2.mixShearY + (shearY - transformConstraintPose2.mixShearY) * alpha;
				}
			}
		}

		public void GetCurveValue(out float rotate, out float x, out float y, out float scaleX, out float scaleY, out float shearY, float time)
		{
			float[] array = frames;
			int num = Timeline.Search(array, time, 7);
			int num2 = (int)curves[num / 7];
			switch (num2)
			{
			case 0:
			{
				float num3 = array[num];
				rotate = array[num + 1];
				x = array[num + 2];
				y = array[num + 3];
				scaleX = array[num + 4];
				scaleY = array[num + 5];
				shearY = array[num + 6];
				float num4 = (time - num3) / (array[num + 7] - num3);
				rotate += (array[num + 7 + 1] - rotate) * num4;
				x += (array[num + 7 + 2] - x) * num4;
				y += (array[num + 7 + 3] - y) * num4;
				scaleX += (array[num + 7 + 4] - scaleX) * num4;
				scaleY += (array[num + 7 + 5] - scaleY) * num4;
				shearY += (array[num + 7 + 6] - shearY) * num4;
				break;
			}
			case 1:
				rotate = array[num + 1];
				x = array[num + 2];
				y = array[num + 3];
				scaleX = array[num + 4];
				scaleY = array[num + 5];
				shearY = array[num + 6];
				break;
			default:
				rotate = GetBezierValue(time, num, 1, num2 - 2);
				x = GetBezierValue(time, num, 2, num2 + 18 - 2);
				y = GetBezierValue(time, num, 3, num2 + 36 - 2);
				scaleX = GetBezierValue(time, num, 4, num2 + 54 - 2);
				scaleY = GetBezierValue(time, num, 5, num2 + 72 - 2);
				shearY = GetBezierValue(time, num, 6, num2 + 90 - 2);
				break;
			}
		}
	}
}
