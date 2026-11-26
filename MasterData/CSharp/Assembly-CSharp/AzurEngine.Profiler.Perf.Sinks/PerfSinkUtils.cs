using System.Collections;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace AzurEngine.Profiler.Perf.Sinks;

public static class PerfSinkUtils
{
	public static string GetTrackOr(IReadOnlyDictionary<string, object> exp, string fallback = "root")
	{
		if (exp == null || !exp.TryGetValue("track", out var value) || !(value is string text) || string.IsNullOrEmpty(text))
		{
			return fallback;
		}
		return text;
	}

	public static string ToJson(IReadOnlyDictionary<string, object> exp)
	{
		return JsonConvert.SerializeObject(exp ?? new Dictionary<string, object>(), new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			StringEscapeHandling = StringEscapeHandling.EscapeNonAscii
		});
	}

	public static string FormatBrief(IReadOnlyDictionary<string, object> extra)
	{
		if (extra == null || extra.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder sb = new StringBuilder();
		add("reason");
		add("path");
		add("perfName");
		add("sizeBytes");
		add("importer");
		add("importBatch_count");
		add("importBatch_bytes");
		return sb.ToString();
		void add(string k)
		{
			if (extra.TryGetValue(k, out var value) && value != null)
			{
				if (sb.Length > 0)
				{
					sb.Append(", ");
				}
				sb.Append(k).Append('=').Append(value);
			}
		}
	}

	public static IEnumerable<string> SummaryLines(IReadOnlyDictionary<string, object> extra)
	{
		if (extra == null || extra.Count == 0)
		{
			yield break;
		}
		if (extra.TryGetValue("perfName", out var value) && value != null)
		{
			yield return $"[Summary] {value}";
		}
		if (extra.TryGetValue("importBatch_count", out var value2) && extra.TryGetValue("importBatch_bytes", out var value3))
		{
			yield return $"[Summary] batch: count={value2}, bytes={value3}";
		}
		if (extra.TryGetValue("importBatch_types", out var value4) && value4 is IEnumerable arr)
		{
			yield return "[Summary] types: " + JoinArray(arr);
		}
		if (extra.TryGetValue("importBatch_top", out var value5) && extra.TryGetValue("importBatch_topMs", out var value6) && value5 is IEnumerable enumerable && value6 is IEnumerable enumerable2)
		{
			IEnumerator e1 = enumerable.GetEnumerator();
			IEnumerator e2 = enumerable2.GetEnumerator();
			int rank = 1;
			while (e1.MoveNext() && e2.MoveNext())
			{
				yield return $"[Summary] Top{rank++}: {e1.Current}  {e2.Current} ms";
			}
		}
	}

	private static string JoinArray(IEnumerable arr)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (object item in arr)
		{
			if (!flag)
			{
				stringBuilder.Append(", ");
			}
			flag = false;
			stringBuilder.Append(item);
		}
		return stringBuilder.ToString();
	}
}
