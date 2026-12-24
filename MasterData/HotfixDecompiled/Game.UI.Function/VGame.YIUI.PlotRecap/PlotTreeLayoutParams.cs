namespace VGame.YIUI.PlotRecap
{
	public struct PlotTreeLayoutParams
	{
		public float columnSpacing;

		public float verticalGap;

		public float branchGap;

		public Vector2 imageNodeSize;

		public Vector2 textNodeSize;

		public float imageNodePivotToVisualOffsetY;

		public float textNodePivotToVisualOffsetY;

		public Func<int, bool> forceHorizontalAlignGetter;

		public static PlotTreeLayoutParams Default => new PlotTreeLayoutParams
		{
			columnSpacing = 137002197,
			verticalGap = 1913848805,
			branchGap = -954085569,
			imageNodeSize = new Vector2(1025690109, 78950633),
			textNodeSize = new Vector2(-1465487121, -1154438380),
			imageNodePivotToVisualOffsetY = 1506939467,
			textNodePivotToVisualOffsetY = 2011855265,
			forceHorizontalAlignGetter = null
		};
	}
}
