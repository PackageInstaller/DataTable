namespace Spine
{
	public class RGB2Timeline : SlotCurveTimeline
	{
		public const int ENTRIES = 7;

		protected const int R = 1;

		protected const int G = 2;

		protected const int B = 3;

		protected const int R2 = 4;

		protected const int G2 = 5;

		protected const int B2 = 6;

		public override int FrameEntries => 7;

		public RGB2Timeline(int frameCount, int bezierCount, int slotIndex)
			: base(frameCount, bezierCount, slotIndex, 0x100000000000000uL | (ulong)(uint)slotIndex, 0x140000000000000uL | (ulong)(uint)slotIndex)
		{
		}

		public void SetFrame(int frame, float time, float r, float g, float b, float r2, float g2, float b2)
		{
			frame *= 7;
			frames[frame] = time;
			frames[frame + 1] = r;
			frames[frame + 2] = g;
			frames[frame + 3] = b;
			frames[frame + 4] = r2;
			frames[frame + 5] = g2;
			frames[frame + 6] = b2;
		}

		protected override void Apply(Slot slot, SlotPose pose, float time, float alpha, MixFrom from, bool add)
		{
			Color color = pose.GetColor();
			Color value = pose.GetDarkColor().Value;
			float[] array = frames;
			if (time < array[0])
			{
				SlotPose setupPose = slot.data.setupPose;
				Color color2 = setupPose.GetColor();
				Color value2 = setupPose.GetDarkColor().Value;
				switch (from)
				{
				case MixFrom.Setup:
					color.r = color2.r;
					color.g = color2.g;
					color.b = color2.b;
					value.r = value2.r;
					value.g = value2.g;
					value.b = value2.b;
					pose.SetColor(color);
					pose.SetDarkColor(value);
					break;
				case MixFrom.First:
					color.r += (color2.r - color.r) * alpha;
					color.g += (color2.g - color.g) * alpha;
					color.b += (color2.b - color.b) * alpha;
					value.r += (value2.r - value.r) * alpha;
					value.g += (value2.g - value.g) * alpha;
					value.b += (value2.b - value.b) * alpha;
					pose.SetColor(color);
					pose.SetDarkColor(value);
					break;
				}
				return;
			}
			int num = Timeline.Search(array, time, 7);
			int num2 = (int)curves[num / 7];
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			float num8;
			switch (num2)
			{
			case 0:
			{
				float num9 = array[num];
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				num6 = array[num + 4];
				num7 = array[num + 5];
				num8 = array[num + 6];
				float num10 = (time - num9) / (array[num + 7] - num9);
				num3 += (array[num + 7 + 1] - num3) * num10;
				num4 += (array[num + 7 + 2] - num4) * num10;
				num5 += (array[num + 7 + 3] - num5) * num10;
				num6 += (array[num + 7 + 4] - num6) * num10;
				num7 += (array[num + 7 + 5] - num7) * num10;
				num8 += (array[num + 7 + 6] - num8) * num10;
				break;
			}
			case 1:
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				num6 = array[num + 4];
				num7 = array[num + 5];
				num8 = array[num + 6];
				break;
			default:
				num3 = GetBezierValue(time, num, 1, num2 - 2);
				num4 = GetBezierValue(time, num, 2, num2 + 18 - 2);
				num5 = GetBezierValue(time, num, 3, num2 + 36 - 2);
				num6 = GetBezierValue(time, num, 4, num2 + 54 - 2);
				num7 = GetBezierValue(time, num, 5, num2 + 72 - 2);
				num8 = GetBezierValue(time, num, 6, num2 + 90 - 2);
				break;
			}
			if (alpha != 1f)
			{
				if (from == MixFrom.Setup)
				{
					SlotPose setupPose2 = slot.data.setupPose;
					Color color3 = setupPose2.GetColor();
					num3 = color3.r + (num3 - color3.r) * alpha;
					num4 = color3.g + (num4 - color3.g) * alpha;
					num5 = color3.b + (num5 - color3.b) * alpha;
					color3 = setupPose2.GetDarkColor().Value;
					num6 = color3.r + (num6 - color3.r) * alpha;
					num7 = color3.g + (num7 - color3.g) * alpha;
					num8 = color3.b + (num8 - color3.b) * alpha;
				}
				else
				{
					num3 = color.r + (num3 - color.r) * alpha;
					num4 = color.g + (num4 - color.g) * alpha;
					num5 = color.b + (num5 - color.b) * alpha;
					num6 = value.r + (num6 - value.r) * alpha;
					num7 = value.g + (num7 - value.g) * alpha;
					num8 = value.b + (num8 - value.b) * alpha;
				}
			}
			color.r = num3;
			color.g = num4;
			color.b = num5;
			color = color.ClampRGB();
			Color color4 = new Color(num6, num7, num8);
			color4 = color4.ClampRGB();
			pose.SetColor(color);
			pose.SetDarkColor(color4);
		}
	}
}
