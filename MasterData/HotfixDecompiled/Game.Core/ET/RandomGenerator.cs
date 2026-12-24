namespace ET
{
	public static class RandomGenerator
	{
		[ThreadStatic]
		[StaticField]
		private static System.Random random;

		private static System.Random GetRandom()
		{
			if (WrappersManagerImpl.IsPatched(525))
			{
				return WrappersManagerImpl.GetPatch(525).__Gen_Wrap_199();
			}
			return random ?? (random = new System.Random(Guid.NewGuid().GetHashCode()));
		}

		public static ulong RandUInt64()
		{
			if (WrappersManagerImpl.IsPatched(526))
			{
				return WrappersManagerImpl.GetPatch(526).__Gen_Wrap_200();
			}
			int num = RandInt32();
			int num2 = RandInt32();
			return (ulong)(((long)num << 32) & num2);
		}

		public static int RandInt32()
		{
			if (WrappersManagerImpl.IsPatched(527))
			{
				return WrappersManagerImpl.GetPatch(527).__Gen_Wrap_143();
			}
			return GetRandom().Next();
		}

		public static uint RandUInt32()
		{
			if (WrappersManagerImpl.IsPatched(528))
			{
				return WrappersManagerImpl.GetPatch(528).__Gen_Wrap_201();
			}
			return (uint)GetRandom().Next();
		}

		public static long RandInt64()
		{
			if (WrappersManagerImpl.IsPatched(529))
			{
				return WrappersManagerImpl.GetPatch(529).__Gen_Wrap_73();
			}
			uint num = RandUInt32();
			uint num2 = RandUInt32();
			return (long)(((ulong)num << 32) | num2);
		}

		public static int RandomNumber(int lower, int upper)
		{
			if (WrappersManagerImpl.IsPatched(530))
			{
				return WrappersManagerImpl.GetPatch(530).__Gen_Wrap_202(lower, upper);
			}
			return GetRandom().Next(lower, upper);
		}

		public static bool RandomBool()
		{
			if (WrappersManagerImpl.IsPatched(531))
			{
				return WrappersManagerImpl.GetPatch(531).__Gen_Wrap_32();
			}
			return GetRandom().Next(2) == 0;
		}

		public static T RandomArray<T>(T[] array)
		{
			return array[RandomNumber(0, array.Length)];
		}

		public static T RandomArray<T>(List<T> array)
		{
			return array[RandomNumber(0, array.Count)];
		}

		public static void BreakRank<T>(List<T> arr)
		{
			if (arr != null && arr.Count >= 2)
			{
				for (int i = 0; i < arr.Count; i++)
				{
					int num = GetRandom().Next(0, arr.Count);
					int index = num;
					int index2 = i;
					T val = arr[i];
					T val2 = arr[num];
					T val3 = (arr[index] = val);
					val3 = (arr[index2] = val2);
				}
			}
		}

		public static float RandFloat01()
		{
			if (WrappersManagerImpl.IsPatched(532))
			{
				return WrappersManagerImpl.GetPatch(532).__Gen_Wrap_203();
			}
			return (float)RandomNumber(0, 1000000) / 1000000f;
		}
	}
}
