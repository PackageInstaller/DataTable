namespace UnityEngine.UI.ProceduralImage
{
	public struct ProceduralImageInfo(float width, float height, float fallOffDistance, float pixelSize, Vector4 radius, float borderWidth)
	{
		public float width = Mathf.Abs(width);

		public float height = Mathf.Abs(height);

		public float fallOffDistance = Mathf.Max(0f, fallOffDistance);

		public Vector4 radius = radius;

		public float borderWidth = Mathf.Max(borderWidth, 0f);

		public float pixelSize = Mathf.Max(0f, pixelSize);
	}
}
