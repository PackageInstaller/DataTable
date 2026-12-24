namespace UnityEngine.Rendering.Universal
{
	internal struct BuddyAllocation(int level, int index)
	{
		public int level = level;

		public int index = index;

		public uint2 index2D
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1810))
				{
					return WrappersManagerImpl.GetPatch(1810).__Gen_Wrap_579(ref this);
				}
				return SpaceFillingCurves.DecodeMorton2D((uint)index);
			}
		}
	}
}
