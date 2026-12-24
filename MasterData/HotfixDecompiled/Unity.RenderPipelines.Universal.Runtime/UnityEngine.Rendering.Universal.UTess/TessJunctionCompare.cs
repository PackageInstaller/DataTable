namespace UnityEngine.Rendering.Universal.UTess
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct TessJunctionCompare : IComparer<int2>
	{
		public int Compare(int2 a, int2 b)
		{
			if (WrappersManagerImpl.IsPatched(2997))
			{
				return WrappersManagerImpl.GetPatch(2997).__Gen_Wrap_956(ref this, a, b);
			}
			int num = a.x - b.x;
			if (num != 0)
			{
				return num;
			}
			return a.y - b.y;
		}
	}
}
