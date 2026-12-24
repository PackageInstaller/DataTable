namespace VGame.BlendShapeOpt
{
	[Flags]
	public enum BlendShapeFormatFlags : ushort
	{
		None = 0,
		HalfPrecision = 1,
		Sparse = 2,
		HasNormals = 4,
		HasTangents = 8,
		Index32 = 0x10
	}
}
