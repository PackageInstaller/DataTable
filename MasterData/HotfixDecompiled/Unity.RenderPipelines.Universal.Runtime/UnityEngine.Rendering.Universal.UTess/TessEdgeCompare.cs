namespace UnityEngine.Rendering.Universal.UTess
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct TessEdgeCompare : IComparer<int2>
	{
		public int Compare(int2 a, int2 b)
		{
			if (WrappersManagerImpl.IsPatched(504))
			{
				return WrappersManagerImpl.GetPatch(504).__Gen_Wrap_206(ref this, a, b);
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
