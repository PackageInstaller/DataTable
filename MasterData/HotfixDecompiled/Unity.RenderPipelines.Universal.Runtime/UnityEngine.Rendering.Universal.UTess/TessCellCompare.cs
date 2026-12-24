namespace UnityEngine.Rendering.Universal.UTess
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct TessCellCompare : IComparer<int3>
	{
		public int Compare(int3 a, int3 b)
		{
			if (WrappersManagerImpl.IsPatched(2993))
			{
				return WrappersManagerImpl.GetPatch(2993).__Gen_Wrap_951(ref this, a, b);
			}
			int num = a.x - b.x;
			if (num != 0)
			{
				return num;
			}
			num = a.y - b.y;
			if (num != 0)
			{
				return num;
			}
			return a.z - b.z;
		}
	}
}
