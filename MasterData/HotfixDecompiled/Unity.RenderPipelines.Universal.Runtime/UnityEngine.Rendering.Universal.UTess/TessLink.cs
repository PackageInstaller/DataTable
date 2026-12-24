namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct TessLink
	{
		internal NativeArray<int> roots;

		internal NativeArray<int> ranks;

		internal static TessLink CreateLink(int count, Allocator allocator)
		{
			if (WrappersManagerImpl.IsPatched(488))
			{
				return WrappersManagerImpl.GetPatch(488).__Gen_Wrap_193(count, allocator);
			}
			TessLink result = new TessLink
			{
				roots = new NativeArray<int>(count, allocator),
				ranks = new NativeArray<int>(count, allocator)
			};
			for (int i = 0; i < count; i++)
			{
				result.roots[i] = i;
				result.ranks[i] = 0;
			}
			return result;
		}

		internal static void DestroyLink(TessLink link)
		{
			if (WrappersManagerImpl.IsPatched(491))
			{
				WrappersManagerImpl.GetPatch(491).__Gen_Wrap_196(link);
				return;
			}
			link.ranks.Dispose();
			link.roots.Dispose();
		}

		internal int Find(int x)
		{
			if (WrappersManagerImpl.IsPatched(490))
			{
				return WrappersManagerImpl.GetPatch(490).__Gen_Wrap_194(ref this, x);
			}
			int index = x;
			while (roots[x] != x)
			{
				x = roots[x];
			}
			while (roots[index] != x)
			{
				int num = roots[index];
				roots[index] = x;
				index = num;
			}
			return x;
		}

		internal void Link(int x, int y)
		{
			if (WrappersManagerImpl.IsPatched(489))
			{
				WrappersManagerImpl.GetPatch(489).__Gen_Wrap_195(ref this, x, y);
				return;
			}
			int num = Find(x);
			int num2 = Find(y);
			if (num != num2)
			{
				int num3 = ranks[num];
				int num4 = ranks[num2];
				if (num3 < num4)
				{
					roots[num] = num2;
					return;
				}
				if (num4 < num3)
				{
					roots[num2] = num;
					return;
				}
				roots[num2] = num;
				ref NativeArray<int> reference = ref ranks;
				int index = num;
				int value = reference[index] + 1;
				reference[index] = value;
			}
		}
	}
}
