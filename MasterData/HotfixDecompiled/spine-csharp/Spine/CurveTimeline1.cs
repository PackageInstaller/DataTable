namespace Spine
{
	public abstract class CurveTimeline1 : CurveTimeline
	{
		public const int ENTRIES = 2;

		internal const int VALUE = 1;

		public override int FrameEntries => 2;

		public CurveTimeline1(int frameCount, int bezierCount, ulong propertyId)
			: base(frameCount, bezierCount, propertyId)
		{
		}

		public void SetFrame(int frame, float time, float value)
		{
			frame <<= 1;
			frames[frame] = time;
			frames[frame + 1] = value;
		}

		public float GetCurveValue(float time)
		{
			float[] array = frames;
			int num = array.Length - 2;
			for (int i = 2; i <= num; i += 2)
			{
				if (array[i] > time)
				{
					num = i - 2;
					break;
				}
			}
			int num2 = (int)curves[num >> 1];
			switch (num2)
			{
			case 0:
			{
				float num3 = array[num];
				float num4 = array[num + 1];
				return num4 + (time - num3) / (array[num + 2] - num3) * (array[num + 2 + 1] - num4);
			}
			case 1:
				return array[num + 1];
			default:
				return GetBezierValue(time, num, 1, num2 - 2);
			}
		}

		public float GetRelativeValue(float time, float alpha, MixFrom from, bool add, float current, float setup)
		{
			if (time < frames[0])
			{
				return BeforeFirstKey(from, alpha, current, setup);
			}
			float curveValue = GetCurveValue(time);
			if (from != MixFrom.Setup)
			{
				return current + (add ? curveValue : (curveValue + setup - current)) * alpha;
			}
			return setup + curveValue * alpha;
		}

		public float GetAbsoluteValue(float time, float alpha, MixFrom from, bool add, float current, float setup)
		{
			if (time < frames[0])
			{
				return BeforeFirstKey(from, alpha, current, setup);
			}
			float curveValue = GetCurveValue(time);
			if (from != MixFrom.Setup)
			{
				return current + (add ? curveValue : (curveValue - current)) * alpha;
			}
			return setup + (add ? curveValue : (curveValue - setup)) * alpha;
		}

		public float GetAbsoluteValue(float time, float alpha, MixFrom from, bool add, float current, float setup, float value)
		{
			if (time < frames[0])
			{
				return BeforeFirstKey(from, alpha, current, setup);
			}
			if (from != MixFrom.Setup)
			{
				return current + (add ? value : (value - current)) * alpha;
			}
			return setup + (add ? value : (value - setup)) * alpha;
		}

		public float GetScaleValue(float time, float alpha, MixFrom from, bool add, bool mixOut, float current, float setup)
		{
			if (time < frames[0])
			{
				return BeforeFirstKey(from, alpha, current, setup);
			}
			float num = GetCurveValue(time) * setup;
			if (alpha == 1f && !add)
			{
				return num;
			}
			float num2 = ((from == MixFrom.Setup) ? setup : current);
			if (add)
			{
				return num2 + (num - setup) * alpha;
			}
			if (mixOut)
			{
				return num2 + (Math.Abs(num) * (float)Math.Sign(num2) - num2) * alpha;
			}
			num2 = Math.Abs(num2) * (float)Math.Sign(num);
			return num2 + (num - num2) * alpha;
		}

		private static float BeforeFirstKey(MixFrom from, float alpha, float current, float setup)
		{
			return from switch
			{
				MixFrom.First => current + (setup - current) * alpha, 
				MixFrom.Current => current, 
				_ => setup, 
			};
		}
	}
}
