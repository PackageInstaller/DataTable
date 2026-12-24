namespace UnityEngine.Rendering.Universal.UTess
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct DelaEdgeCompare : IComparer<int4>
	{
		public int Compare(int4 a, int4 b)
		{
			if (WrappersManagerImpl.IsPatched(2998))
			{
				return WrappersManagerImpl.GetPatch(2998).__Gen_Wrap_957(ref this, a, b);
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
			num = a.z - b.z;
			if (num != 0)
			{
				return num;
			}
			return a.w - b.w;
		}
	}
}
