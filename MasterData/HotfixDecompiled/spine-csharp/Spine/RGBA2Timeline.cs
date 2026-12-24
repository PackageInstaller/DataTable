namespace Spine
{
	public class RGBA2Timeline : SlotCurveTimeline
	{
		public const int ENTRIES = 8;

		protected const int R = 1;

		protected const int G = 2;

		protected const int B = 3;

		protected const int A = 4;

		protected const int R2 = 5;

		protected const int G2 = 6;

		protected const int B2 = 7;

		public override int FrameEntries => 8;

		public RGBA2Timeline(int frameCount, int bezierCount, int slotIndex)
			: base(frameCount, bezierCount, slotIndex, 0x100000000000000uL | (ulong)(uint)slotIndex, 0x120000000000000uL | (ulong)(uint)slotIndex, 0x140000000000000uL | (ulong)(uint)slotIndex)
		{
		}

		public void SetFrame(int frame, float time, float r, float g, float b, float a, float r2, float g2, float b2)
		{
			frame <<= 3;
			frames[frame] = time;
			frames[frame + 1] = r;
			frames[frame + 2] = g;
			frames[frame + 3] = b;
			frames[frame + 4] = a;
			frames[frame + 5] = r2;
			frames[frame + 6] = g2;
			frames[frame + 7] = b2;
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
				Color? darkColor = setupPose.GetDarkColor();
				switch (from)
				{
				case MixFrom.Setup:
					pose.SetColor(color2);
					pose.SetDarkColor(darkColor);
					break;
				case MixFrom.First:
				{
					Color value2 = darkColor.Value;
					color += new Color((color2.r - color.r) * alpha, (color2.g - color.g) * alpha, (color2.b - color.b) * alpha, (color2.a - color.a) * alpha);
					value.r += (value2.r - value.r) * alpha;
					value.g += (value2.g - value.g) * alpha;
					value.b += (value2.b - value.b) * alpha;
					pose.SetColor(color);
					pose.SetDarkColor(value);
					break;
				}
				}
				return;
			}
			int num = Timeline.Search(array, time, 8);
			int num2 = (int)curves[num >> 3];
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			float num8;
			float num9;
			switch (num2)
			{
			case 0:
			{
				float num10 = array[num];
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				num6 = array[num + 4];
				num7 = array[num + 5];
				num8 = array[num + 6];
				num9 = array[num + 7];
				float num11 = (time - num10) / (array[num + 8] - num10);
				num3 += (array[num + 8 + 1] - num3) * num11;
				num4 += (array[num + 8 + 2] - num4) * num11;
				num5 += (array[num + 8 + 3] - num5) * num11;
				num6 += (array[num + 8 + 4] - num6) * num11;
				num7 += (array[num + 8 + 5] - num7) * num11;
				num8 += (array[num + 8 + 6] - num8) * num11;
				num9 += (array[num + 8 + 7] - num9) * num11;
				break;
			}
			case 1:
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				num6 = array[num + 4];
				num7 = array[num + 5];
				num8 = array[num + 6];
				num9 = array[num + 7];
				break;
			default:
				num3 = GetBezierValue(time, num, 1, num2 - 2);
				num4 = GetBezierValue(time, num, 2, num2 + 18 - 2);
				num5 = GetBezierValue(time, num, 3, num2 + 36 - 2);
				num6 = GetBezierValue(time, num, 4, num2 + 54 - 2);
				num7 = GetBezierValue(time, num, 5, num2 + 72 - 2);
				num8 = GetBezierValue(time, num, 6, num2 + 90 - 2);
				num9 = GetBezierValue(time, num, 7, num2 + 108 - 2);
				break;
			}
			if (alpha == 1f)
			{
				color = new Color(num3, num4, num5, num6);
				color = color.Clamp();
				pose.SetColor(color);
			}
			else if (from == MixFrom.Setup)
			{
				SlotPose setupPose2 = slot.data.setupPose;
				Color color3 = setupPose2.GetColor();
				color = new Color(color3.r + (num3 - color3.r) * alpha, color3.g + (num4 - color3.g) * alpha, color3.b + (num5 - color3.b) * alpha, color3.a + (num6 - color3.a) * alpha);
				color = color.Clamp();
				pose.SetColor(color);
				color3 = setupPose2.GetDarkColor().Value;
				num7 = color3.r + (num7 - color3.r) * alpha;
				num8 = color3.g + (num8 - color3.g) * alpha;
				num9 = color3.b + (num9 - color3.b) * alpha;
			}
			else
			{
				color += new Color((num3 - color.r) * alpha, (num4 - color.g) * alpha, (num5 - color.b) * alpha, (num6 - color.a) * alpha);
				color = color.Clamp();
				pose.SetColor(color);
				num7 = value.r + (num7 - value.r) * alpha;
				num8 = value.g + (num8 - value.g) * alpha;
				num9 = value.b + (num9 - value.b) * alpha;
			}
			Color color4 = new Color(num7, num8, num9);
			color4 = color4.ClampRGB();
			pose.SetDarkColor(color4);
		}
	}
}
