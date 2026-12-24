namespace YIUIFramework
{
	public static class YIUISafeAreaSetting
	{
		public static BindableProperty<Vector2> CanvasSize = new BindableProperty<Vector2>();

		public static BindableProperty<Rect> DesignSafeArea = new BindableProperty<Rect>();

		public static BindableProperty<int> SafeArea = new BindableProperty<int>(100);

		public static int MinAspectRatioNum;

		public static int MinAspectRatioDen;

		public static int MaxAspectRatioNum;

		public static int MaxAspectRatioDen;
	}
}
