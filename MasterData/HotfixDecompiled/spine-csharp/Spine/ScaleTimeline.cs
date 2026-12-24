namespace Spine
{
	public class ScaleTimeline : BoneTimeline2
	{
		public ScaleTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 3uL, 4uL)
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
					pose.scaleX = setup.scaleX;
					pose.scaleY = setup.scaleY;
					break;
				case MixFrom.First:
					pose.scaleX += (setup.scaleX - pose.scaleX) * alpha;
					pose.scaleY += (setup.scaleY - pose.scaleY) * alpha;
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
			num3 *= setup.scaleX;
			num4 *= setup.scaleY;
			if (alpha == 1f && !add)
			{
				pose.scaleX = num3;
				pose.scaleY = num4;
				return;
			}
			float scaleX;
			float scaleY;
			if (from == MixFrom.Setup)
			{
				scaleX = setup.scaleX;
				scaleY = setup.scaleY;
			}
			else
			{
				scaleX = pose.scaleX;
				scaleY = pose.scaleY;
			}
			if (add)
			{
				pose.scaleX = scaleX + (num3 - setup.scaleX) * alpha;
				pose.scaleY = scaleY + (num4 - setup.scaleY) * alpha;
				return;
			}
			if (mixOut)
			{
				pose.scaleX = scaleX + (Math.Abs(num3) * (float)Math.Sign(scaleX) - scaleX) * alpha;
				pose.scaleY = scaleY + (Math.Abs(num4) * (float)Math.Sign(scaleY) - scaleY) * alpha;
				return;
			}
			scaleX = Math.Abs(scaleX) * (float)Math.Sign(num3);
			scaleY = Math.Abs(scaleY) * (float)Math.Sign(num4);
			pose.scaleX = scaleX + (num3 - scaleX) * alpha;
			pose.scaleY = scaleY + (num4 - scaleY) * alpha;
		}
	}
}
