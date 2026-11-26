using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Logging;

namespace P4;

public sealed class P4StateService : IP4StateProvider
{
	private sealed class Entry
	{
		public string State;

		public DateTime FetchedUtc;

		public bool IsError;

		public static Entry Ok(string s, DateTime t)
		{
			return new Entry
			{
				State = s,
				FetchedUtc = t,
				IsError = false
			};
		}

		public static Entry Error(DateTime t, string _msg)
		{
			return new Entry
			{
				State = null,
				FetchedUtc = t,
				IsError = true
			};
		}
	}

	private readonly Func<List<string>, Dictionary<string, string>> _prefabP4FileInfos;

	private readonly object _lock = new object();

	private readonly Dictionary<string, Entry> _cache = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);

	private readonly IStructuredLogger _log;

	public int BatchSize = 512;

	public TimeSpan DepotTtl = TimeSpan.FromMinutes(5.0);

	public TimeSpan LocalOrNewTtl = TimeSpan.FromSeconds(8.0);

	public TimeSpan ErrorTtl = TimeSpan.FromSeconds(2.0);

	public Func<string, string> PathNorm = NormalizePath;

	public P4StateService(Func<List<string>, Dictionary<string, string>> prefabP4FileInfos, IStructuredLogger logger = null)
	{
		_prefabP4FileInfos = prefabP4FileInfos ?? throw new ArgumentNullException("prefabP4FileInfos");
		_log = logger ?? new JsonConsoleLogger();
	}

	public void WarmUp(IEnumerable<string> localPaths)
	{
		List<string> list = PrepareQueryList(localPaths);
		if (list.Count == 0)
		{
			return;
		}
		foreach (List<string> item in Chunk(list, BatchSize))
		{
			TryFillCache(item);
		}
	}

	public Dictionary<string, string> GetStates(IEnumerable<string> localPaths, TimeSpan timeout)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		DateTime utcNow = DateTime.UtcNow;
		foreach (string item in localPaths ?? Enumerable.Empty<string>())
		{
			string text = PathNorm(item);
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			Entry value;
			lock (_lock)
			{
				_cache.TryGetValue(text, out value);
			}
			if (value != null && !IsExpired(value, utcNow))
			{
				if (!value.IsError)
				{
					dictionary.set_Item(text, value.State);
				}
			}
			else
			{
				list.Add(text);
			}
		}
		foreach (List<string> item2 in Chunk(list.Distinct(StringComparer.OrdinalIgnoreCase).ToList(), BatchSize))
		{
			TryFillCache(item2);
		}
		lock (_lock)
		{
			foreach (string item3 in localPaths ?? Enumerable.Empty<string>())
			{
				string key = PathNorm(item3);
				if (_cache.TryGetValue(key, out var value2) && !value2.IsError && !IsExpired(value2, utcNow))
				{
					dictionary.set_Item(key, value2.State);
				}
			}
			return dictionary;
		}
	}

	public void Invalidate(IEnumerable<string> localPaths)
	{
		lock (_lock)
		{
			foreach (string item in localPaths ?? Enumerable.Empty<string>())
			{
				_cache.Remove(PathNorm(item));
			}
		}
	}

	public void Clear()
	{
		lock (_lock)
		{
			_cache.Clear();
		}
	}

	private bool IsExpired(Entry e, DateTime nowUtc)
	{
		return false;
	}

	private List<string> PrepareQueryList(IEnumerable<string> paths)
	{
		DateTime utcNow = DateTime.UtcNow;
		List<string> list = new List<string>();
		lock (_lock)
		{
			foreach (string item in paths ?? Enumerable.Empty<string>())
			{
				string text = PathNorm(item);
				if (!string.IsNullOrEmpty(text) && (!_cache.TryGetValue(text, out var value) || IsExpired(value, utcNow)))
				{
					list.Add(text);
				}
			}
			return list;
		}
	}

	private void TryFillCache(List<string> batch)
	{
		if (batch == null || batch.Count == 0)
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		Dictionary<string, string> dictionary = null;
		Exception ex = null;
		try
		{
			dictionary = _prefabP4FileInfos(batch);
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		stopwatch.Stop();
		if (ex != null)
		{
			_log.Log(LogLvl.Warn, "P4_WARMUP_ERR", null, null, null, stopwatch.ElapsedMilliseconds, new Dictionary<string, object>
			{
				["size"] = batch.Count,
				["err"] = ex.Message
			});
			DateTime utcNow = DateTime.UtcNow;
			lock (_lock)
			{
				foreach (string item in batch)
				{
					_cache.set_Item(item, Entry.Error(utcNow, ex.Message));
				}
				return;
			}
		}
		_log.Log(LogLvl.Info, "P4_WARMUP_OK", null, null, null, stopwatch.ElapsedMilliseconds, new Dictionary<string, object>
		{
			["size"] = batch.Count,
			["got"] = dictionary?.Count ?? 0
		});
		DateTime utcNow2 = DateTime.UtcNow;
		lock (_lock)
		{
			foreach (string item2 in batch)
			{
				if (dictionary != null && dictionary.TryGetValue(item2, out var value) && !string.IsNullOrEmpty(value))
				{
					_cache.set_Item(item2, Entry.Ok(value, utcNow2));
				}
				else
				{
					_cache.set_Item(item2, Entry.Error(utcNow2, "no-state"));
				}
			}
		}
	}

	private static IEnumerable<List<string>> Chunk(List<string> src, int size)
	{
		for (int i = 0; i < src.Count; i += size)
		{
			yield return src.GetRange(i, Math.Min(size, src.Count - i));
		}
	}

	private static bool IsDepot(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.get_Chars(0) == '#';
		}
		return false;
	}

	private static string NormalizePath(string p)
	{
		if (string.IsNullOrWhiteSpace(p))
		{
			return p;
		}
		try
		{
			return Path.GetFullPath(p).Replace('\\', '/');
		}
		catch
		{
			return p.Replace('\\', '/');
		}
	}
}
