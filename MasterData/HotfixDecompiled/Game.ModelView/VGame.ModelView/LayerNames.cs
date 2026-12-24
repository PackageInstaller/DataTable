namespace VGame.ModelView
{
	public static class LayerNames
	{
		public const string UI = "UI";

		public const string UNIT = "Unit";

		public const string MAP = "Map";

		public const string DEFAULT = "Default";

		public const string HIDDEN = "Hidden";

		public static int GetLayerInt(string name)
		{
			return LayerMask.NameToLayer((string)(name));
		}

		public static string GetLayerStr(int name)
		{
			return LayerMask.LayerToName((name));
		}
	}
}
