using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Logging;

public sealed class JsonConsoleLogger : IStructuredLogger
{
	public string RunId { get; } = Guid.NewGuid().ToString("N");

	public void Log(LogLvl lvl, string evt, string msg = null, string batchId = null, string key = null, long? elapsedMs = null, Dictionary<string, object> extras = null, Exception ex = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["ts"] = DateTime.UtcNow.ToString("o"),
			["lvl"] = lvl.ToString().ToUpperInvariant(),
			["evt"] = evt,
			["run_id"] = RunId
		};
		if (!string.IsNullOrEmpty(batchId))
		{
			dictionary.set_Item("batch_id", (object)batchId);
		}
		if (!string.IsNullOrEmpty(key))
		{
			dictionary.set_Item("key", (object)key);
		}
		if (!string.IsNullOrEmpty(msg))
		{
			dictionary.set_Item("msg", (object)msg);
		}
		if (elapsedMs.HasValue)
		{
			dictionary.set_Item("elapsed_ms", (object)elapsedMs.Value);
		}
		if (ex != null)
		{
			dictionary.set_Item("err", (object)(ex.GetType().Name + ": " + ex.Message));
		}
		if (extras != null && extras.Count > 0)
		{
			dictionary.set_Item("extras", (object)extras);
		}
		if (dictionary != null)
		{
			Console.WriteLine(JsonConvert.SerializeObject(dictionary));
		}
	}
}
