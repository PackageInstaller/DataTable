namespace TrueSync
{
	public class TSRandom
	{
		private const int N = 624;

		private const int M = 397;

		private const uint MATRIX_A = 2567483615u;

		private const uint UPPER_MASK = 2147483648u;

		private const uint LOWER_MASK = 2147483647u;

		private const int MAX_RAND_INT = int.MaxValue;

		private uint[] mag01 = new uint[2] { 0u, 2567483615u };

		private uint[] mt = new uint[624];

		private int mti = 625;

		public int CallTime;

		public static int MaxRandomInt => int.MaxValue;

		public FP value => NextFP();

		public TSVector insideUnitSphere => new TSVector(value, value, value);

		public static TSRandom New(int seed)
		{
			return new TSRandom(seed)
			{
				CallTime = 0
			};
		}

		private TSRandom()
		{
		}

		private TSRandom(int seed)
		{
			init_genrand((uint)seed);
		}

		private TSRandom(int[] init)
		{
			uint[] array = new uint[init.Length];
			for (int i = 0; i < init.Length; i++)
			{
				array[i] = (uint)init[i];
			}
			init_by_array(array, (uint)array.Length);
		}

		public int Next()
		{
			CallTime++;
			return genrand_int31();
		}

		public int CallNext()
		{
			return Next();
		}

		public int Next(int minValue, int maxValue)
		{
			if (minValue > maxValue)
			{
				int num = maxValue;
				maxValue = minValue;
				minValue = num;
			}
			int num2 = maxValue - minValue;
			if (num2 == 0)
			{
				return minValue;
			}
			return minValue + Next() % num2;
		}

		public int Range(int minValue, int maxValue)
		{
			return Next(minValue, maxValue);
		}

		public int Range(FP minValue, FP maxValue)
		{
			return (NextFP() * (maxValue - minValue) + minValue).AsInt();
		}

		public FP NextFP()
		{
			return (FP)Next() / (FP)MaxRandomInt;
		}

		public void Initialize()
		{
			init_genrand((uint)DateTime.Now.Millisecond);
		}

		public void Initialize(int seed)
		{
			init_genrand((uint)seed);
		}

		public void Initialize(int[] init)
		{
			uint[] array = new uint[init.Length];
			for (int i = 0; i < init.Length; i++)
			{
				array[i] = (uint)init[i];
			}
			init_by_array(array, (uint)array.Length);
		}

		private void init_genrand(uint s)
		{
			mt[0] = s & 0xFFFFFFFFu;
			for (mti = 1; mti < 624; mti++)
			{
				mt[mti] = (uint)(1812433253 * (mt[mti - 1] ^ (mt[mti - 1] >> 30)) + mti);
				mt[mti] &= uint.MaxValue;
			}
		}

		private void init_by_array(uint[] init_key, uint key_length)
		{
			init_genrand(19650218u);
			int num = 1;
			int num2 = 0;
			for (int num3 = (int)((624 > key_length) ? 624 : key_length); num3 > 0; num3--)
			{
				mt[num] = (uint)((mt[num] ^ ((mt[num - 1] ^ (mt[num - 1] >> 30)) * 1664525)) + init_key[num2] + num2);
				mt[num] &= uint.MaxValue;
				num++;
				num2++;
				if (num >= 624)
				{
					mt[0] = mt[623];
					num = 1;
				}
				if (num2 >= key_length)
				{
					num2 = 0;
				}
			}
			for (int num3 = 623; num3 > 0; num3--)
			{
				mt[num] = (uint)((mt[num] ^ ((mt[num - 1] ^ (mt[num - 1] >> 30)) * 1566083941)) - num);
				mt[num] &= uint.MaxValue;
				num++;
				if (num >= 624)
				{
					mt[0] = mt[623];
					num = 1;
				}
			}
			mt[0] = 2147483648u;
		}

		private uint genrand_int32()
		{
			uint num;
			if (mti >= 624)
			{
				if (mti == 625)
				{
					init_genrand(5489u);
				}
				int i;
				for (i = 0; i < 227; i++)
				{
					num = (mt[i] & 0x80000000u) | (mt[i + 1] & 0x7FFFFFFF);
					mt[i] = mt[i + 397] ^ (num >> 1) ^ mag01[num & 1];
				}
				for (; i < 623; i++)
				{
					num = (mt[i] & 0x80000000u) | (mt[i + 1] & 0x7FFFFFFF);
					mt[i] = mt[i + -227] ^ (num >> 1) ^ mag01[num & 1];
				}
				num = (mt[623] & 0x80000000u) | (mt[0] & 0x7FFFFFFF);
				mt[623] = mt[396] ^ (num >> 1) ^ mag01[num & 1];
				mti = 0;
			}
			num = mt[mti++];
			num ^= num >> 11;
			num ^= (num << 7) & 0x9D2C5680u;
			num ^= (num << 15) & 0xEFC60000u;
			return num ^ (num >> 18);
		}

		private int genrand_int31()
		{
			return (int)(genrand_int32() >> 1);
		}

		private FP genrand_FP()
		{
			return genrand_int32() * (FP.One / 4294967295L);
		}

		public int Choose(int max)
		{
			return Next(0, max);
		}

		public int ChooseInclusive(int min, int max)
		{
			return min + Choose(max + 1 - min);
		}

		public FP RandBetween(FP min, FP max)
		{
			return min + NextFP() * (max - min);
		}

		public int WeightedChoose(IList<FP> weights)
		{
			FP zero = FP.Zero;
			foreach (FP weight in weights)
			{
				zero += weight;
			}
			FP fP = zero;
			FP fP2 = NextFP() * fP;
			FP fP3 = 0;
			for (int i = 0; i < weights.Count; i++)
			{
				fP3 += weights[i];
				if (fP2 < fP3)
				{
					return i;
				}
			}
			return weights.Count - 1;
		}

		public int WeightedChoose(IList<int> weights)
		{
			FP zero = FP.Zero;
			foreach (int weight in weights)
			{
				zero += (FP)weight;
			}
			FP fP = zero;
			FP fP2 = NextFP() * fP;
			FP fP3 = 0;
			for (int i = 0; i < weights.Count; i++)
			{
				fP3 += (FP)weights[i];
				if (fP2 < fP3)
				{
					return i;
				}
			}
			return weights.Count - 1;
		}

		public void WeightedChooseN(IList<FP> weights, int n, List<int> selected)
		{
			selected.Clear();
			if (n == 0)
			{
				return;
			}
			if (n >= weights.Count)
			{
				for (int i = 0; i < weights.Count; i++)
				{
					selected.Add(i);
				}
				return;
			}
			FP zero = FP.Zero;
			foreach (FP weight in weights)
			{
				zero += weight;
			}
			FP fP = zero;
			for (int j = 0; j < n; j++)
			{
				FP fP2 = NextFP() * fP;
				FP fP3 = 0;
				for (int k = 0; k < weights.Count; k++)
				{
					if (!selected.Contains(k))
					{
						fP3 += weights[k];
						if (fP2 < fP3)
						{
							fP -= weights[k];
							selected.Add(k);
							break;
						}
					}
				}
			}
		}

		public int WeightedChoiceOf<T>(IList<T> options, IList<FP> weights, out T res)
		{
			res = default;
			int num = Math.Min(options.Count, weights.Count);
			switch (num)
			{
			case 0:
				return -1;
			case 1:
				res = options[0];
				return 0;
			default:
			{
				FP fP = 0;
				for (int i = 0; i < num; i++)
				{
					fP += weights[i];
				}
				FP fP2 = NextFP() * fP;
				FP fP3 = 0;
				for (int j = 0; j < num; j++)
				{
					fP3 += weights[j];
					if (fP2 < fP3)
					{
						res = options[j];
						return j;
					}
				}
				res = options[num - 1];
				return num - 1;
			}
			}
		}

		public int WeightedChoiceOf<T>(IList<T> options, IList<int> weights, out T res)
		{
			res = default;
			int num = Math.Min(options.Count, weights.Count);
			switch (num)
			{
			case 0:
				return -1;
			case 1:
				res = options[0];
				return 0;
			default:
			{
				FP fP = 0;
				for (int i = 0; i < num; i++)
				{
					fP += (FP)weights[i];
				}
				FP fP2 = NextFP() * fP;
				FP fP3 = 0;
				for (int j = 0; j < num; j++)
				{
					fP3 += (FP)weights[j];
					if (fP2 < fP3)
					{
						res = options[j];
						return j;
					}
				}
				res = options[num - 1];
				return num - 1;
			}
			}
		}

		public TSource WeightedChooseBy<TSource>(IList<TSource> source, Func<TSource, FP> weightSelector) where TSource : class
		{
			int count = source.Count;
			switch (count)
			{
			case 0:
				return null;
			case 1:
				return source[0];
			default:
			{
				FP[] array = ArrayPool<FP>.Shared.Rent(count);
				for (int i = 0; i < count; i++)
				{
					array[i] = weightSelector(source[i]);
				}
				FP zero = FP.Zero;
				FP[] array2 = array;
				foreach (FP fP in array2)
				{
					zero += fP;
				}
				FP fP2 = zero;
				FP fP3 = NextFP() * fP2;
				FP fP4 = 0;
				int num = -1;
				for (int k = 0; k < count; k++)
				{
					fP4 += array[k];
					if (fP3 < fP4)
					{
						num = k;
						break;
					}
				}
				if (num < 0)
				{
					num = count - 1;
				}
				ArrayPool<FP>.Shared.Return(array);
				return source[num];
			}
			}
		}

		public int UniformChoice<T>(IList<T> list, out T res)
		{
			if (list == null)
			{
				res = default;
				return -1;
			}
			int count = list.Count;
			switch (count)
			{
			case 0:
				res = default;
				return -1;
			case 1:
				res = list[0];
				return 0;
			default:
			{
				int num = (int)(long)(NextFP() * count);
				res = list[num];
				return num;
			}
			}
		}

		public T UniformChoice<T>(params T[] list)
		{
			int num = list.Length;
			switch (num)
			{
			case 0:
				return default;
			case 1:
				return list[0];
			default:
			{
				int num2 = (int)(long)(NextFP() * num);
				return list[num2];
			}
			}
		}
	}
}
