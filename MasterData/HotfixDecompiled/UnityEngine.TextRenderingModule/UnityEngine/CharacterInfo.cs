namespace UnityEngine
{
	[UsedByNativeCode]
	public struct CharacterInfo
	{
		public int index;

		[Obsolete("CharacterInfo.uv is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead.")]
		public Rect uv;

		[Obsolete("CharacterInfo.vert is deprecated. Use minX, maxX, minY, maxY instead.")]
		public Rect vert;

		[NativeName("advance")]
		[Obsolete("CharacterInfo.width is deprecated. Use advance instead.")]
		public float width;

		public int size;

		public FontStyle style;

		[Obsolete("CharacterInfo.flipped is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead, which will be correct regardless of orientation.")]
		public bool flipped;
	}
}
