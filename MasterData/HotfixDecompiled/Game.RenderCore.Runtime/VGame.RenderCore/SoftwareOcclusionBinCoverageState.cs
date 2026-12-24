namespace VGame.RenderCore
{
	internal struct SoftwareOcclusionBinCoverageState
	{
		public int LowerFullRowCount;

		public int UpperFullRowCount;

		public bool IsLowerTileFullyCovered => LowerFullRowCount >= 128;

		public bool IsUpperTileFullyCovered => UpperFullRowCount >= 128;

		public bool IsFullyCovered
		{
			get
			{
				if (IsLowerTileFullyCovered)
				{
					return IsUpperTileFullyCovered;
				}
				return false;
			}
		}

		public void AddFullRow(int y)
		{
			if (y < 128)
			{
				LowerFullRowCount++;
			}
			else
			{
				UpperFullRowCount++;
			}
		}
	}
}
