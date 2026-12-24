namespace GCloud
{
	internal class AndroidResourceType
	{
		public const string ID = "id";

		public const string Layout = "layout";

		public const string Drawable = "drawable";

		public const string Menu = "menu";

		public const string String = "string";

		public const string Style = "style";

		public static bool Valied(string typeName)
		{
			switch (typeName)
			{
			case "id":
			case "layout":
			case "drawable":
			case "menu":
			case "string":
			case "style":
				return true;
			default:
				return false;
			}
		}
	}
}
