namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class BoardEditorRegionIconContext
	{
		public string OriginPanel { get; }

		public IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)> Icons { get; }

		public BoardEditorRegionIconContext(string originPanel, IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)> icons)
		{
			OriginPanel = originPanel;
			Icons = icons;
		}
	}
}
