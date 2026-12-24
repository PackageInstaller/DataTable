namespace Spine
{
	public class RGBATimeline : SlotCurveTimeline
	{
		public const int ENTRIES = 5;

		private const int R = 1;

		private const int G = 2;

		private const int B = 3;

		private const int A = 4;

		public override int FrameEntries => 5;

		public RGBATimeline(int frameCount, int bezierCount, int slotIndex)
			: base(frameCount, bezierCount, slotIndex, 0x100000000000000uL | (ulong)(uint)slotIndex, 0x120000000000000uL | (ulong)(uint)slotIndex)
		{
		}

		public void SetFrame(int frame, float time, float r, float g, float b, float a)
		{
			frame *= 5;
			frames[frame] = time;
			frames[frame + 1] = r;
			frames[frame + 2] = g;
			frames[frame + 3] = b;
			frames[frame + 4] = a;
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
					color = color2;
					pose.SetColor(color);
					break;
				case MixFrom.First:
					color += new Color((color2.r - color.r) * alpha, (color2.g - color.g) * alpha, (color2.b - color.b) * alpha, (color2.a - color.a) * alpha);
					pose.SetColor(color);
					break;
				}
				return;
			}
			int num = Timeline.Search(array, time, 5);
			int num2 = (int)curves[num / 5];
			float num3;
			float num4;
			float num5;
			float num6;
			switch (num2)
			{
			case 0:
			{
				float num7 = array[num];
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				num6 = array[num + 4];
				float num8 = (time - num7) / (array[num + 5] - num7);
				num3 += (array[num + 5 + 1] - num3) * num8;
				num4 += (array[num + 5 + 2] - num4) * num8;
				num5 += (array[num + 5 + 3] - num5) * num8;
				num6 += (array[num + 5 + 4] - num6) * num8;
				break;
			}
			case 1:
				num3 = array[num + 1];
				num4 = array[num + 2];
				num5 = array[num + 3];
				num6 = array[num + 4];
				break;
			default:
				num3 = GetBezierValue(time, num, 1, num2 - 2);
				num4 = GetBezierValue(time, num, 2, num2 + 18 - 2);
				num5 = GetBezierValue(time, num, 3, num2 + 36 - 2);
				num6 = GetBezierValue(time, num, 4, num2 + 54 - 2);
				break;
			}
			if (alpha == 1f)
			{
				color = new Color(num3, num4, num5, num6);
			}
			else if (from == MixFrom.Setup)
			{
				Color color3 = slot.data.setupPose.GetColor();
				color = new Color(color3.r + (num3 - color3.r) * alpha, color3.g + (num4 - color3.g) * alpha, color3.b + (num5 - color3.b) * alpha, color3.a + (num6 - color3.a) * alpha);
			}
			else
			{
				color += new Color((num3 - color.r) * alpha, (num4 - color.g) * alpha, (num5 - color.b) * alpha, (num6 - color.a) * alpha);
			}
			color = color.Clamp();
			pose.SetColor(color);
		}
	}
}
