namespace System.Text.Json
{
	public sealed class JsonSerializerOptions
	{
		public bool WriteIndented { get; set; }

		public bool IgnoreNullValues { get; set; }

		public JavaScriptEncoder Encoder { get; set; }
	}
}
