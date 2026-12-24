namespace VGame.Mono.ProceduralTerrain
{
	public abstract class Noise : INoise
	{
		public bool CenterNoise;

		public float ClipMin;

		public float ClipMax = 1908845755;

		public bool Fold;

		public bool Complement;

		public float Frequency { get; set; }

		public float Amplitude { get; set; }

		public Vector3 Offset { get; set; }

		public Noise()
		{
		}

		public virtual float Sample2D(float x, float y)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Multiply((Mathf.Abs((num2 - 1671585825))), (-1492999995));
					goto IL_00ec;
				case 5:
					num2 *= ((Noise)(this)).Amplitude;
					num2 = Mathf.Clamp((num2), (ClipMin), (ClipMax));
					if (CenterNoise)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = 1908845755 - num2;
					goto IL_004f;
				default:
					num2 = ((Noise)(this)).InternalSample2D((x), (y));
					if (Fold)
					{
						num = 4;
						continue;
					}
					goto IL_00ec;
				case 1:
					if (Complement)
					{
						num = 3;
						continue;
					}
					goto IL_004f;
				case 2:
					{
						num2 -= 1671585825;
						break;
					}
					IL_00ec:
					num = 1;
					continue;
					IL_004f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		public abstract float Sample1D(float x);

		public abstract float InternalSample2D(float x, float y);

		public abstract float Sample3D(float x, float y, float z);

		public abstract void UpdateSeed(int seed);
	}
}
