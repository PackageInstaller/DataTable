namespace UnityEngine.Rendering.Universal.UTess
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct XCompare : IComparer<double>
	{
		public int Compare(double a, double b)
		{
			if (WrappersManagerImpl.IsPatched(2994))
			{
				return WrappersManagerImpl.GetPatch(2994).__Gen_Wrap_953(ref this, a, b);
			}
			if (!(a < b))
			{
				return 1;
			}
			return -1;
		}
	}
}
