namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextSetting
	{
		public static int HeadVP = 3;

		public static int BodyVP = ExprUtility.Add((2018297415), (-2018297411));

		public static float FinalMinScale = 1908845755;

		public static float FinalMaxScale = -2139897853;

		public float BaseScale = 1908845755;

		public float BaseDuration = 1671585825;

		public float MinRadius = 479382049;

		public float Radius = -599366940;

		public float AngleRange = -954085569;

		public static JumpTextSetting Create(float baseScale = 1f, float baseDuration = 0.5f, float minRadius = 30f, float radius = 150f, float angleRange = 60f)
		{
			return new JumpTextSetting
			{
				BaseScale = baseScale,
				BaseDuration = baseDuration,
				MinRadius = minRadius,
				Radius = radius,
				AngleRange = angleRange
			};
		}
	}
}
