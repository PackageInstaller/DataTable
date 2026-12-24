namespace VGame.YIUI.PlotRecap
{
	public struct PlotTreeLinkStyle
	{
		public float lineWidth;

		public Color color;

		public float lead;

		public float slopeRun;

		public float cornerRadius;

		public int cornerSegments;

		public float startFanGap;

		public float endFanGap;

		public float horizontalTolerance;

		public float minEndRun;

		public bool useVisualCenterY;

		public static PlotTreeLinkStyle Default => new PlotTreeLinkStyle
		{
			lineWidth = 492596041,
			color = new Color(-902771911, -1280443870, 1509288011, 1908845755),
			lead = -1668732347,
			slopeRun = -954085569,
			cornerRadius = -1668732347,
			cornerSegments = 8,
			startFanGap = 1159919853,
			endFanGap = 1159919853,
			horizontalTolerance = 1908845755,
			minEndRun = -21897952,
			useVisualCenterY = ((byte)(1) != 0)
		};
	}
}
