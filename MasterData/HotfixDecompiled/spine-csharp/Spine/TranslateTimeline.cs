namespace Spine
{
	public class TranslateTimeline : BoneTimeline2
	{
		public TranslateTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 1uL, 2uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			float[] array = frames;
			if (time < array[0])
			{
				switch (from)
				{
				case MixFrom.Setup:
					pose.x = setup.x;
					pose.y = setup.y;
					break;
				case MixFrom.First:
					pose.x += (setup.x - pose.x) * alpha;
					pose.y += (setup.y - pose.y) * alpha;
					break;
				}
			}
			else
			{
				GetCurveValue(out var x, out var y, time);
				if (from == MixFrom.Setup)
				{
					pose.x = setup.x + x * alpha;
					pose.y = setup.y + y * alpha;
				}
				else if (add)
				{
					pose.x += x * alpha;
					pose.y += y * alpha;
				}
				else
				{
					pose.x += (setup.x + x - pose.x) * alpha;
					pose.y += (setup.y + y - pose.y) * alpha;
				}
			}
		}

		public void GetCurveValue(out float x, out float y, float time)
		{
			int num = Timeline.Search(frames, time, 3);
			int num2 = (int)curves[num / 3];
			switch (num2)
			{
			case 0:
			{
				float num3 = frames[num];
				x = frames[num + 1];
				y = frames[num + 2];
				float num4 = (time - num3) / (frames[num + 3] - num3);
				x += (frames[num + 3 + 1] - x) * num4;
				y += (frames[num + 3 + 2] - y) * num4;
				break;
			}
			case 1:
				x = frames[num + 1];
				y = frames[num + 2];
				break;
			default:
				x = GetBezierValue(time, num, 1, num2 - 2);
				y = GetBezierValue(time, num, 2, num2 + 18 - 2);
				break;
			}
		}
	}
}
