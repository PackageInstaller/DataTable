namespace AzurEngine.Streamix;

internal static class StreamixLogBuffer
{
	internal struct Entry
	{
		public int Frame;

		public StreamixLogLevel Level;

		public int ModuleHash;

		public int SequenceId;

		public string Message;
	}

	internal const int Capacity = 1024;

	internal static bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal static void Record(StreamixLogLevel level, string moduleName, string message)
	{
	}

	internal static int Fill(Entry[] destination)
	{
		return 0;
	}

	internal static void Clear()
	{
	}

	internal static void Reset()
	{
	}
}
