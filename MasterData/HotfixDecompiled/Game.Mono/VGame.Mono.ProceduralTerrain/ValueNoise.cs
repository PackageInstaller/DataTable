namespace VGame.Mono.ProceduralTerrain
{
	public class ValueNoise : Noise
	{
		private PermutationTable Perm { get; set; }

		public ValueNoise(int seed, float frequency, float amplitude = 1f)
		{
			((Noise)(this)).Frequency = (frequency);
			((Noise)(this)).Amplitude = (amplitude);
			((Noise)(this)).Offset = (Vector3.zero);
			((ValueNoise)(this)).Perm = (PermutationTable)(new PermutationTable(1024, ExprUtility.Xor((-1274468328), (-1274468121)), seed));
		}

		public override void UpdateSeed(int seed)
		{
			((PermutationTable)(((ValueNoise)(this)).Perm)).Build((seed));
		}

		public override float Sample1D(float x)
		{
			x = (x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency;
			int num = (int)Mathf.Floor((x));
			float num2 = x - (float)num;
			float num3 = ((ValueNoise)(this)).FADE((num2));
			float num4 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num)];
			float num5 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num + ExprUtility.Xor((-2097817526), (-2097817525)))];
			return ExprUtility.Multiply((((ValueNoise)(this)).LERP((num3), (num4), (num5)) * ((PermutationTable)(((ValueNoise)(this)).Perm)).Inverse * -1492999995 - 1908845755), (((Noise)(this)).Amplitude));
		}

		public override float InternalSample2D(float x, float y)
		{
			x = ExprUtility.Multiply((x + ((Noise)(this)).Offset.x), (((Noise)(this)).Frequency));
			y = (y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency;
			int num = (int)Mathf.Floor((x));
			int num2 = (int)Mathf.Floor((y));
			float num3 = x - (float)num;
			float num4 = y - (float)num2;
			float num5 = ((ValueNoise)(this)).FADE((num4));
			float num6 = ((ValueNoise)(this)).FADE((num3));
			float num7 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num), (num2)];
			float num8 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num), (num2 + ExprUtility.Xor((-2097817526), (-2097817525)))];
			float num9 = ((ValueNoise)(this)).LERP((num5), (num7), (num8));
			num7 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num + ExprUtility.Xor((-2097817526), (-2097817525))), (num2)];
			num8 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num + (1)), (num2 + ExprUtility.Xor((-2097817526), (-2097817525)))];
			float num10 = ((ValueNoise)(this)).LERP((num5), (num7), (num8));
			return ((ValueNoise)(this)).LERP((num6), (num9), (num10)) * ((PermutationTable)(((ValueNoise)(this)).Perm)).Inverse * ((Noise)(this)).Amplitude;
		}

		public override float Sample3D(float x, float y, float z)
		{
			x = ExprUtility.Multiply((x + ((Noise)(this)).Offset.x), (((Noise)(this)).Frequency));
			y = (y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency;
			z = ExprUtility.Multiply((z + ((Noise)(this)).Offset.z), (((Noise)(this)).Frequency));
			int num = (int)Mathf.Floor((x));
			int num2 = (int)Mathf.Floor((y));
			int num3 = (int)Mathf.Floor((z));
			float num4 = x - (float)num;
			float num5 = ExprUtility.Subtract((y), (num2));
			float num6 = ExprUtility.Subtract((z), (num3));
			float num7 = ((ValueNoise)(this)).FADE((num6));
			float num8 = ((ValueNoise)(this)).FADE((num5));
			float num9 = ((ValueNoise)(this)).FADE((num4));
			float num10 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num), (num2), (num3)];
			float num11 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num), (num2), (num3 + (1))];
			float num12 = ((ValueNoise)(this)).LERP((num7), (num10), (num11));
			num10 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))), (num3)];
			num11 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))), (num3 + (1))];
			float num13 = ((ValueNoise)(this)).LERP((num7), (num10), (num11));
			float num14 = ((ValueNoise)(this)).LERP((num8), (num12), (num13));
			num10 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num + ExprUtility.Xor((-2097817526), (-2097817525))), (num2), (num3)];
			num11 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num + ExprUtility.Xor((-2097817526), (-2097817525))), (num2), (num3 + (1))];
			num12 = ((ValueNoise)(this)).LERP((num7), (num10), (num11));
			num10 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num + (1)), (num2 + (1)), (num3)];
			num11 = ((PermutationTable)(((ValueNoise)(this)).Perm))[(num + ExprUtility.Xor((-2097817526), (-2097817525))), (num2 + (1)), (num3 + (1))];
			num13 = ((ValueNoise)(this)).LERP((num7), (num10), (num11));
			float num15 = ((ValueNoise)(this)).LERP((num8), (num12), (num13));
			return (((ValueNoise)(this)).LERP((num9), (num14), (num15)) * ((PermutationTable)(((ValueNoise)(this)).Perm)).Inverse * -1492999995 - 1908845755) * ((Noise)(this)).Amplitude;
		}

		private float FADE(float t)
		{
			return ExprUtility.Multiply((ExprUtility.Multiply((t * t), (t))), (ExprUtility.Add((ExprUtility.Multiply((t), (ExprUtility.Subtract((ExprUtility.Multiply((t), (492596041))), (1625819369))))), (-649406715))));
		}

		private float LERP(float t, float a, float b)
		{
			return a + t * ExprUtility.Subtract((b), (a));
		}
	}
}
