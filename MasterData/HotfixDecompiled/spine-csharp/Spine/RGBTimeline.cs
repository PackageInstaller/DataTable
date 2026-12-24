namespace Spine
{
	public class RGBTimeline : SlotCurveTimeline
	{
		public const int ENTRIES = 4;

		private const int R = 1;

		private const int G = 2;

		private const int B = 3;

		public override int FrameEntries => 4;

		public RGBTimeline(int frameCount, int bezierCount, int slotIndex)
			: base(frameCount, bezierCount, slotIndex, 0x100000000000000uL | (ulong)(uint)slotIndex)
		{
		}

		public void SetFrame(int frame, float time, float r, float g, float b)
		{
			frame <<= 2;
			frames[frame] = time;
			frames[frame + 1] = r;
			frames[frame + 2] = g;
			frames[frame + 3] = b;
		}

		protected override void Apply(Slot slot, SlotPose pose, float time, float alpha, MixFrom from, bool add)
		{
			Color color = pose.GetColor();
			float[] array = frames;
			if (time < array[0])
			{
				Color color2 = slot.data.setupPose.GetColor();
				switch (from)
				{
				case MixFrom.Setup:
					color.r = color2.r;
					color.g = color2.g;
					color.b = color2.b;
					pose.SetColor(color);
					break;
				case MixFrom.First:
					color.r += (color2.r - color.r) * alpha;
					color.g += (color2.g - color.g) * alpha;
					color.b += (color2.b - color.b) * alpha;
					pose.SetColor(color);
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
			if (alpha != 1f)
			{
				if (from == MixFrom.Setup)
				{
					Color color3 = slot.data.setupPose.GetColor();
					num3 = color3.r + (num3 - color3.r) * alpha;
					num4 = color3.g + (num4 - color3.g) * alpha;
					num5 = color3.b + (num5 - color3.b) * alpha;
				}
				else
				{
					num3 = color.r + (num3 - color.r) * alpha;
					num4 = color.g + (num4 - color.g) * alpha;
					num5 = color.b + (num5 - color.b) * alpha;
				}
			}
			color.r = num3;
			color.g = num4;
			color.b = num5;
			color = color.ClampRGB();
			pose.SetColor(color);
		}
	}
}
