namespace Spine
{
	public class ShearTimeline : BoneTimeline2
	{
		public ShearTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 5uL, 6uL)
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
					pose.shearX = setup.shearX;
					pose.shearY = setup.shearY;
					break;
				case MixFrom.First:
					pose.shearX += (setup.shearX - pose.shearX) * alpha;
					pose.shearY += (setup.shearY - pose.shearY) * alpha;
					break;
				}
				return;
			}
			int num = Timeline.Search(array, time, 3);
			int num2 = (int)curves[num / 3];
			float num3;
			float num4;
			switch (num2)
			{
			case 0:
			{
				float num5 = array[num];
				num3 = array[num + 1];
				num4 = array[num + 2];
				float num6 = (time - num5) / (array[num + 3] - num5);
				num3 += (array[num + 3 + 1] - num3) * num6;
				num4 += (array[num + 3 + 2] - num4) * num6;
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
			if (from == MixFrom.Setup)
			{
				pose.shearX = setup.shearX + num3 * alpha;
				pose.shearY = setup.shearY + num4 * alpha;
			}
			else if (add)
			{
				pose.shearX += num3 * alpha;
				pose.shearY += num4 * alpha;
			}
			else
			{
				pose.shearX += (setup.shearX + num3 - pose.shearX) * alpha;
				pose.shearY += (setup.shearY + num4 - pose.shearY) * alpha;
			}
		}
	}
}
