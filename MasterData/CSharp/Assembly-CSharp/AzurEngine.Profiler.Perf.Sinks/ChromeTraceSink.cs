using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using AzurEngine.Profiler.Perf.Config;
using Newtonsoft.Json;

namespace AzurEngine.Profiler.Perf.Sinks;

public sealed class ChromeTraceSink : IExternalScopeSink
{
	private readonly object _lock = new object();

	private readonly List<string> _events = new List<string>(16384);

	private int _openRootCount;

	private static readonly double TicksToMicros = 1000000.0 / (double)Stopwatch.Frequency;

	private readonly Dictionary<string, int> _trackTid = new Dictionary<string, int>(StringComparer.Ordinal);

	private int _nextVirtualTid = 10000;

	private readonly HashSet<int> _threadMetaWritten = new HashSet<int>();

	private bool _processMetaWritten;

	private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
	{
		NullValueHandling = NullValueHandling.Ignore,
		StringEscapeHandling = StringEscapeHandling.Default
	};

	public string ProcessName { get; set; } = "Unity";

	public Func<ExternalScopeEvent, string> CategoryResolver { get; set; } = ResolveCategoryDefault;

	public Func<int, string> ThreadNameResolver { get; set; } = (int tid) => (tid != 1) ? $"Thread-{tid}" : "MainThread";

	public bool EmitBeginInstant { get; set; } = true;

	public bool AutoSaveOnRootEnd { get; set; }

	public void OnBegin(ScopeRuntime.Frame frame)
	{
		if (!EmitBeginInstant)
		{
			return;
		}
		string name = frame.Name;
		int depth = frame.Depth;
		long ts = (long)((double)frame.StartTicks * TicksToMicros);
		int managedThreadId = Thread.CurrentThread.ManagedThreadId;
		bool flag = depth == 0;
		var (tid, threadNameOverride) = ResolveTidWithTrack(managedThreadId, frame.Extra, flag);
		lock (_lock)
		{
			EnsureMetadataLocked(tid, threadNameOverride);
			if (flag)
			{
				_openRootCount++;
			}
			var value = new
			{
				name = name,
				cat = CatByName(name),
				ph = "i",
				s = "t",
				ts = ts,
				pid = 1,
				tid = tid
			};
			_events.Add(JsonConvert.SerializeObject(value, JsonSettings));
		}
	}

	public void OnEnd(in ExternalScopeEvent e)
	{
		long ts = (long)((double)e.StartTicks * TicksToMicros);
		long dur = (long)((double)(e.EndTicks - e.StartTicks) * TicksToMicros);
		bool flag = e.Depth == 0;
		(int tid, string threadNameOverride) tuple = ResolveTidWithTrack(e.ThreadId, e.Extra, flag);
		int item = tuple.tid;
		string item2 = tuple.threadNameOverride;
		bool flag2 = false;
		lock (_lock)
		{
			EnsureMetadataLocked(item, item2);
			if (flag)
			{
				_openRootCount = Math.Max(0, _openRootCount - 1);
			}
			IDictionary<string, object> args = (IDictionary<string, object>)(e.Extra ?? new Dictionary<string, object>());
			string cat = CategoryResolver?.Invoke(e) ?? CatByName(e.Name);
			var value = new
			{
				name = e.Name,
				cat = cat,
				ph = "X",
				ts = ts,
				dur = dur,
				pid = 1,
				tid = item,
				args = args
			};
			_events.Add(JsonConvert.SerializeObject(value, JsonSettings));
			flag2 = AutoSaveOnRootEnd && _openRootCount == 0;
		}
		if (flag2)
		{
			string path = PerfGlobals.ResolveTracePathOrDefault();
			SaveAndClear(path);
		}
	}

	private static string ResolveCategoryDefault(ExternalScopeEvent e)
	{
		return CatByName(e.Name);
	}

	private static string CatByName(string nameRaw)
	{
		string text = (nameRaw ?? string.Empty).Replace('\\', '/').Replace('.', '/');
		if (text.Length == 0)
		{
			return "Misc";
		}
		string[] array = text.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return "Misc";
		}
		string s;
		if (array[0].Equals("Bake", StringComparison.OrdinalIgnoreCase))
		{
			s = ((array.Length >= 2) ? array[1] : "Bake");
		}
		else
		{
			s = array[0];
		}
		return NormalizeCategory(s);
	}

	private static string NormalizeCategory(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "Misc";
		}
		switch (s.Trim().ToLowerInvariant())
		{
		case "material":
		case "mat":
		case "材质":
			return "Material";
		case "brg":
		case "batchrenderergroup":
			return "BRG";
		case "light":
		case "lighting":
		case "光照":
			return "Lighting";
		case "mesh":
		case "geometry":
		case "几何":
			return "Mesh";
		case "texture":
		case "tex":
		case "贴图":
			return "Texture";
		case "scene":
		case "level":
		case "场景":
			return "Scene";
		case "import":
		case "导入":
			return "Import";
		case "build":
		case "打包":
			return "Build";
		case "shader":
		case "sv":
		case "svc":
			return "Shader";
		default:
			return char.ToUpperInvariant(s.get_Chars(0)) + s.Substring(1);
		}
	}

	private void EnsureMetadataLocked(int tid, string threadNameOverride = null)
	{
		if (!_processMetaWritten)
		{
			_events.Add(JsonConvert.SerializeObject(new
			{
				name = "process_name",
				ph = "M",
				pid = 1,
				args = new
				{
					name = ProcessName
				}
			}));
			_processMetaWritten = true;
		}
		if (_threadMetaWritten.Add(tid))
		{
			string name = threadNameOverride ?? ThreadNameResolver(tid);
			_events.Add(JsonConvert.SerializeObject(new
			{
				name = "thread_name",
				ph = "M",
				pid = 1,
				tid = tid,
				args = new { name }
			}));
		}
	}

	public void Save(string path)
	{
		lock (_lock)
		{
			WriteLocked(path, clearAfter: false);
		}
	}

	public void SaveAndClear(string path)
	{
		lock (_lock)
		{
			WriteLocked(path, clearAfter: true);
		}
	}

	private void WriteLocked(string path, bool clearAfter)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
		List<object> list = new List<object>(_events.Count);
		foreach (string @event in _events)
		{
			list.Add(JsonConvert.DeserializeObject(@event));
		}
		string contents = JsonConvert.SerializeObject(new
		{
			traceEvents = list
		}, Formatting.Indented, JsonSettings);
		File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		if (clearAfter)
		{
			_events.Clear();
			_threadMetaWritten.Clear();
			_processMetaWritten = false;
		}
	}

	private (int tid, string threadNameOverride) ResolveTidWithTrack(int defaultTid, IReadOnlyDictionary<string, object> extra, bool isRoot)
	{
		if (extra == null)
		{
			return (tid: defaultTid, threadNameOverride: null);
		}
		if (!extra.TryGetValue("track", out var value) || !(value is string text) || string.IsNullOrEmpty(text))
		{
			return (tid: defaultTid, threadNameOverride: null);
		}
		if ((!extra.TryGetValue("trackScope", out var value2) || !string.Equals(value2 as string, "all", StringComparison.OrdinalIgnoreCase)) && !isRoot)
		{
			return (tid: defaultTid, threadNameOverride: null);
		}
		if (!_trackTid.TryGetValue(text, out var value3))
		{
			value3 = _nextVirtualTid++;
			_trackTid.set_Item(text, value3);
			return (tid: value3, threadNameOverride: "track:" + text);
		}
		return (tid: value3, threadNameOverride: null);
	}

	void IExternalScopeSink.OnEnd(in ExternalScopeEvent e)
	{
		OnEnd(in e);
	}
}
