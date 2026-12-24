namespace VGame.Mono.MagCloth
{
	[Flags]
	public enum EClothCategoryMask
	{
		None = 0,
		Hair = 1,
		Skirt = 2,
		Clothing = 4,
		Ribbon = 8,
		Special = 0x10,
		Other = 0x20,
		All = Hair | Skirt | Clothing | Ribbon | Special | Other
	}
}
