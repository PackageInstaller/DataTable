namespace AzurEngine.Streamix;

public static class StreamixTracer
{
	public const int Capacity = 4096;

	public const int MaxInstanceFilters = 32;

	public const int MaxArchetypeFilters = 32;

	public static bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static bool HasInstanceFilter => false;

	public static bool HasArchetypeFilter => false;

	public static int InstanceFilterCount => 0;

	public static int ArchetypeFilterCount => 0;

	public static void SetInstanceFilters(StreamixInstanceFilter[] filters, int count)
	{
	}

	public static void ClearInstanceFilters()
	{
	}

	public static void SetArchetypeFilters(int[] archetypeIds, int count)
	{
	}

	public static void ClearArchetypeFilters()
	{
	}

	public static void ClearRecordFilters()
	{
	}

	public static int CopyInstanceFilters(StreamixInstanceFilter[] dest)
	{
		return 0;
	}

	public static bool MatchesInstanceFilter(int instanceIndex, int instanceGeneration)
	{
		return true;
	}

	public static bool MatchesArchetypeFilter(int archetypeId)
	{
		return true;
	}

	public static void Record(StreamixEventType type, int instanceIndex = -1, int archetypeId = -1, int payload0 = 0, int payload1 = 0, int instanceGeneration = -1)
	{
	}

	public static int Fill(StreamixEvent[] buffer)
	{
		return 0;
	}

	public static void Reset()
	{
	}
}
