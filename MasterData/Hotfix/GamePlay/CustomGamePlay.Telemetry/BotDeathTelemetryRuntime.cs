using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay.Telemetry;

public static class BotDeathTelemetryRuntime
{
	private static readonly Dictionary<World, List<BotDeathRecord>> Records = new Dictionary<World, List<BotDeathRecord>>();

	private static bool s_enabled = true;

	private static int s_maxRecords = 500;

	private static List<BotDeathRecord> GetOrCreateList(World world)
	{
		return null;
	}

	public static void Configure(bool enabled, int maxRecords)
	{
	}

	public static void Record(World world, in BotDeathRecord record)
	{
	}

	public static List<BotDeathRecord> Consume(World world)
	{
		return new List<BotDeathRecord>();
	}
}
