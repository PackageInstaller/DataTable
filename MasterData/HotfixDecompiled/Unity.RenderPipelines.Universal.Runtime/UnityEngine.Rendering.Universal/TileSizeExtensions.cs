namespace UnityEngine.Rendering.Universal
{
	internal static class TileSizeExtensions
	{
		public static bool IsValid(this TileSize tileSize)
		{
			if (WrappersManagerImpl.IsPatched(2320))
			{
				return WrappersManagerImpl.GetPatch(2320).__Gen_Wrap_772(tileSize);
			}
			if (tileSize != TileSize._8 && tileSize != TileSize._16 && tileSize != TileSize._32)
			{
				return tileSize == TileSize._64;
			}
			return true;
		}
	}
}
