namespace VGame.Mono.MagCloth
{
	public static class MagClothCategoryExtensions
	{
		public static EClothCategoryMask ToMask(this EClothCategory category)
		{
			return (EClothCategoryMask)((1) << (int)((uint)category & (uint)(31)));
		}
	}
}
