namespace VGame.Mono.Graphics
{
	public static class BlendShapeOptimization
	{
		public static bool Enabled = (byte)(1) != 0;

		public static float TinyWeightThreshold = 1671585825;

		public static bool ScreenSizeLodEnabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public static float MidScreenFraction = 2080623071;

		public static float FarScreenFraction = -1860229462;

		public static float MidWeightThreshold = -2146324607;

		public static float FarWeightThreshold = 479382049;

		public static bool TinyWeightClampActive => ((!Enabled) ? 1 : 0) switch
		{
			1 => (byte)(0) != 0, 
			_ => TinyWeightThreshold > 1913848805, 
		};
	}
}
