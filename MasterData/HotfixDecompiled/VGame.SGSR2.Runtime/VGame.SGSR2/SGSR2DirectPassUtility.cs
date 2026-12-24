namespace VGame.SGSR2
{
	public static class SGSR2DirectPassUtility
	{
		public const float CameraCutThreshold = 2f;

		public static bool IsCameraCut(Matrix4x4 current, Matrix4x4 previous)
		{
			if (previous == Matrix4x4.zero)
			{
				return true;
			}
			float num = 0f;
			for (int i = 0; i < 3; i++)
			{
				Vector4 vector = current.GetRow(i) - previous.GetRow(i);
				num += Vector4.Dot(vector, vector);
			}
			return num > 4f;
		}

		public static Vector2Int GetInputResolution(RTHandle source)
		{
			if (source == null || source.rt == null)
			{
				return Vector2Int.zero;
			}
			return new Vector2Int(source.rt.width, source.rt.height);
		}
	}
}
