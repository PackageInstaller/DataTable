namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	[AttributeUsage(AttributeTargets.Field)]
	public class JsonPrintToCSharpAttribute : Attribute
	{
		public string PrintTo;

		public string FolderPath;

		public JsonPrintToCSharpAttribute(string printTo)
		{
			PrintTo = printTo;
			FolderPath = null;
		}

		public JsonPrintToCSharpAttribute(string printTo, string folderPath)
		{
			PrintTo = printTo;
			FolderPath = folderPath;
		}
	}
}
