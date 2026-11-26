using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using AzurEngine.AssetsManager.Utils.Logging;
using AzurEngine.Profiler.Perf.Config;
using Unity.Mathematics;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Sinks;

public sealed class UnityLogSink : IExternalScopeSink
{
	private struct Agg
	{
		public long Count;

		public double Total;

		public double P95;
	}

	private sealed class Stat
	{
		private long _count;

		private double _totalMs;

		private double _maxMs;

		private readonly object _lock = new object();

		private readonly List<double> _reservoir;

		private int _seen;

		[ThreadStatic]
		private static System.Random _rng;

		public Stat(int reservoirSize)
		{
			_reservoir = new List<double>(Math.Max(16, reservoirSize));
		}

		public void Add(double ms)
		{
			Interlocked.Increment(ref _count);
			lock (_lock)
			{
				_totalMs += ms;
				if (ms > _maxMs)
				{
					_maxMs = ms;
				}
				_seen++;
				if (_reservoir.Count < _reservoir.Capacity)
				{
					_reservoir.Add(ms);
					return;
				}
				if (_rng == null)
				{
					_rng = new System.Random(Environment.TickCount * 397 + Thread.CurrentThread.ManagedThreadId);
				}
				int num = _rng.Next(0, _seen);
				if (num < _reservoir.Count)
				{
					_reservoir.set_Item(num, ms);
				}
			}
		}

		public Snapshot Snapshot(string name)
		{
			long num = Interlocked.Read(ref _count);
			double p = 0.0;
			double totalMs;
			double maxMs;
			lock (_lock)
			{
				totalMs = _totalMs;
				maxMs = _maxMs;
				if (_reservoir.Count > 0)
				{
					double[] array = _reservoir.ToArray();
					Array.Sort(array);
					int num2 = (int)Math.Ceiling(0.95 * (double)array.Length) - 1;
					if (num2 < 0)
					{
						num2 = 0;
					}
					p = array[num2];
				}
			}
			double avg = ((num > 0) ? (totalMs / (double)num) : 0.0);
			return new Snapshot(name, num, totalMs, avg, maxMs, p);
		}
	}

	private sealed class CNode
	{
		public readonly string Key;

		public readonly long Count;

		public readonly double TotalMs;

		public double ExclusiveMs;

		public readonly double AvgMs;

		public readonly double P95Ms;

		public readonly List<CNode> Children = new List<CNode>();

		public CNode(string key, long count, double total, double avg, double p95)
		{
			Key = key;
			Count = count;
			TotalMs = total;
			AvgMs = avg;
			P95Ms = p95;
		}
	}

	private sealed class TNode
	{
		public TNode Parent;

		public string Name;

		public double SpanMs;

		public double InclusiveMs;

		public double ExclusiveMs;

		public long ID;

		public readonly Dictionary<string, TNode> Children = new Dictionary<string, TNode>();
	}

	private sealed class TChannel
	{
		public TNode Root;

		public readonly Dictionary<long, TNode> TNodes = new Dictionary<long, TNode>();

		private readonly Stack<TNode> _callStacks = new Stack<TNode>(32);

		public bool IsStackEmpty => _callStacks.Count == 0;

		private TNode GetLastNode()
		{
			if (_callStacks.Count > 0)
			{
				return _callStacks.Peek();
			}
			return null;
		}

		private void PushCallStack(TNode node)
		{
			_callStacks.Push(node);
		}

		private void PopCallStack()
		{
			if (_callStacks.Count > 0)
			{
				_callStacks.Pop();
			}
		}

		public void OnBegin(ScopeRuntime.Frame frame)
		{
			if (frame.Depth == 0)
			{
				_ = 1;
			}
			else
				_ = frame.ParentId < 0;
			TNode lastNode = GetLastNode();
			string name = frame.Name;
			TNode value;
			if (lastNode != null)
			{
				lastNode.Children.TryGetValue(name, out value);
				if (value == null)
				{
					value = new TNode
					{
						Parent = lastNode,
						Name = name,
						ID = frame.Id
					};
					TNodes.set_Item(frame.Id, value);
					lastNode.Children.Add(name, value);
				}
			}
			else
			{
				if (Root == null)
				{
					Root = new TNode
					{
						Parent = null,
						Name = name,
						ID = frame.Id
					};
					TNodes.set_Item(frame.Id, Root);
				}
				value = Root;
			}
			PushCallStack(value);
		}

		public void OnEnd(in ExternalScopeEvent e)
		{
			TNode lastNode = GetLastNode();
			if (lastNode != null)
			{
				lastNode.SpanMs += e.DurationMs;
			}
			else
			{
				Debug.LogError("[UnityLogSink] something went wrong");
			}
			PopCallStack();
		}
	}

	private sealed class TSnapNode
	{
		public string Name;

		public double InclusiveMs;

		public double ExclusiveMs;

		public readonly Dictionary<string, TSnapNode> Children = new Dictionary<string, TSnapNode>();
	}

	private readonly struct Snapshot(string name, long count, double total, double avg, double max, double p95)
	{
		public readonly string Name = name;

		public readonly long Count = count;

		public readonly double TotalMs = total;

		public readonly double AvgMs = avg;

		public readonly double MaxMs = max;

		public readonly double P95Ms = p95;
	}

	private readonly object _fileLock = new object();

	private StreamWriter _writer;

	private string _writerPath;

	private readonly ConcurrentDictionary<string, Stat> _stats = new ConcurrentDictionary<string, Stat>();

	private readonly Dictionary<string, TChannel> _channels = new Dictionary<string, TChannel>();

	private List<TSnapNode> _lastTemporalSnapshot;

	private const int NameColWidth = 160;

	private const int IndentSpacesPerLevel = 2;

	private const string FormatStr = "{0}  {1,8}  {2,14}  {3,14}  {4,14}  {5,14}";

	private const string ShortFormatStr = "{0}  {1,8}  {2,14}";

	public double ThresholdMs { get; set; }

	public bool IndentByDepth { get; set; } = true;

	public bool PrintPerEvent { get; set; } = true;

	public bool PrintSummaryOnRootEnd { get; set; } = true;

	public double SummaryFilterMinMs { get; set; }

	public int ReservoirSize { get; set; } = 256;

	public string SummaryRoot { get; set; } = string.Empty;

	public int SummaryMaxDepth { get; set; } = int.MaxValue;

	public int SummaryMaxChildrenPerNode { get; set; } = int.MaxValue;

	public double SummaryPruneMinTotalMs { get; set; }

	public bool MirrorToFileEnabled { get; set; }

	public Func<string> MirrorPathProvider { get; set; }

	public bool KeepLastTemporalSnapshot { get; set; } = true;

	private TChannel GetOrCreateChannel(string key)
	{
		if (!_channels.TryGetValue(key, out var value))
		{
			value = new TChannel();
			_channels.set_Item(key, value);
		}
		return value;
	}

	private TChannel GetCurrentChannel(ScopeRuntime.Frame frame)
	{
		return GetOrCreateChannel(frame.ChannelName);
	}

	private TChannel GetCurrentChannel(ExternalScopeEvent e)
	{
		return GetOrCreateChannel(e.ChannelName);
	}

	private void LogMessage(string line, bool unityLog = true)
	{
		MirrorWrite(line);
	}

	public void OnBegin(ScopeRuntime.Frame frame)
	{
		string name = frame.Name;
		int depth = frame.Depth;
		long startTicks = frame.StartTicks;
		bool disablePrint = frame.DisablePrint;
		bool num = PrintPerEvent && !disablePrint;
		double num2 = math.max(ThresholdMs, frame.ThresholdMs);
		bool flag = depth == 0;
		if (num)
		{
			bool unityLog = flag || num2 <= 0.0;
			string text = (IndentByDepth ? new string(' ', depth * 2) : string.Empty);
			string line = $"{text}> [{frame.Depth}]Begin {name} id:{frame.Id} at  [{StopwatchTime.ToLocal(startTicks):HH:mm:ss.fff}]";
			LogMessage(line, unityLog);
		}
		GetCurrentChannel(frame).OnBegin(frame);
	}

	public void OnEnd(in ExternalScopeEvent e)
	{
		double num = math.max(ThresholdMs, e.ThresholdMs);
		bool flag = e.ParentId < 0 || e.Depth == 0;
		if (PrintPerEvent && !e.DisablePrint)
		{
			bool flag2 = flag || num <= 0.0;
			string text = (IndentByDepth ? new string(' ', e.Depth * 2) : string.Empty);
			string text2 = $"{text}< [{e.Depth}]End  id:{e.Id}  {e.Name} took {FmtMs(e.DurationMs)}";
			if (e.DurationMs >= num && !flag2)
			{
				_ = $"{text}> Begin {e.Name} id:{e.Id} at  [{StopwatchTime.ToLocal(e.StartTicks):HH:mm:ss.fff}]";
			}
			string text3 = PerfSinkUtils.FormatBrief(e.Extra);
			if (!string.IsNullOrEmpty(text3))
			{
				MirrorWrite(text2 + "  tags: " + text3 + " ");
			}
			else
			{
				MirrorWrite(text2);
			}
		}
		if (e.DurationMs >= SummaryFilterMinMs)
		{
			_stats.GetOrAdd(e.Name, (string _) => new Stat(ReservoirSize)).Add(e.DurationMs);
		}
		GetCurrentChannel(e).OnEnd(in e);
		if (e.Depth != 0 || !_channels.Values.All((TChannel ch) => ch.IsStackEmpty))
		{
			return;
		}
		ComputeTemporalInclusiveExclusive();
		if (KeepLastTemporalSnapshot)
		{
			_lastTemporalSnapshot = CaptureTemporalSnapshot();
		}
		if (PrintSummaryOnRootEnd)
		{
			using (FilteredLogGuard.Ignore(LogType.Log))
			{
				PrintTemporalTree();
				PrintSummaryTree(clearAfter: false, new ExternalScopeEvent?(e));
			}
		}
		FlushMirror();
		lock (_fileLock)
		{
			if (_writer != null)
			{
				_writer.Dispose();
				_writer = null;
			}
		}
	}

	private static string FitNameColumn(string name, int depth, int width)
	{
		int num = Math.Max(0, (depth - 1) * 2);
		if (num >= width)
		{
			return new string(' ', Math.Max(0, width - 1)) + "…";
		}
		int num2 = width - num;
		string text = Trunc(name, num2);
		return new string(' ', num) + text.PadRight(num2);
	}

	public void PrintSummary()
	{
		PrintSummaryTree(clearAfter: false, (ExternalScopeEvent?)null);
	}

	public void PrintSummaryAndClear()
	{
		PrintSummaryTree(clearAfter: true, (ExternalScopeEvent?)null);
	}

	public void PrintTemporalSummary()
	{
		if (_channels.Count > 0)
		{
			ComputeTemporalInclusiveExclusive();
			PrintTemporalTree();
		}
		else if (_lastTemporalSnapshot != null && _lastTemporalSnapshot.Count > 0)
		{
			PrintTemporalTreeFromSnapshot(_lastTemporalSnapshot);
		}
		else
		{
			string line = "[Perf Temporal] (empty)";
			LogMessage(line);
		}
	}

	private void PrintSummaryTree(bool clearAfter, in ExternalScopeEvent? e = null)
	{
		if (_stats.IsEmpty)
		{
			string line = "[Perf Summary] (empty)";
			LogMessage(line);
			return;
		}
		foreach (string item in PerfSinkUtils.SummaryLines(e?.Extra))
		{
			LogMessage(item);
		}
		Dictionary<string, Snapshot> dictionary = _stats.ToDictionary((KeyValuePair<string, Stat> kv) => kv.Key, (KeyValuePair<string, Stat> kv) => kv.Value.Snapshot(kv.Key));
		Dictionary<string, Agg> dictionary2 = new Dictionary<string, Agg>(StringComparer.Ordinal);
		foreach (Snapshot value6 in dictionary.Values)
		{
			if (!dictionary2.ContainsKey(value6.Name))
			{
				dictionary2.set_Item(value6.Name, new Agg
				{
					Count = value6.Count,
					Total = value6.TotalMs,
					P95 = value6.P95Ms
				});
			}
			else
			{
				Agg value = dictionary2.get_Item(value6.Name);
				value.P95 = Math.Max(value.P95, value6.P95Ms);
				dictionary2.set_Item(value6.Name, value);
			}
			foreach (string item2 in EnumeratePrefixes(value6.Name))
			{
				if (!dictionary.ContainsKey(item2))
				{
					if (!dictionary2.TryGetValue(item2, out var value2))
					{
						value2 = default;
					}
					value2.Count = 1L;
					value2.Total += value6.TotalMs;
					if (value6.P95Ms > value2.P95)
					{
						value2.P95 = value6.P95Ms;
					}
					dictionary2.set_Item(item2, value2);
				}
			}
		}
		Dictionary<string, CNode> dictionary3 = new Dictionary<string, CNode>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, Agg> item3 in dictionary2)
		{
			string key = item3.Key;
			Agg value3 = item3.Value;
			double avg = ((value3.Count > 0) ? (value3.Total / (double)value3.Count) : 0.0);
			dictionary3.set_Item(key, new CNode(key, value3.Count, value3.Total, avg, value3.P95));
		}
		foreach (CNode value7 in dictionary3.Values)
		{
			string text = ParentOf(value7.Key);
			if (text != null && dictionary3.TryGetValue(text, out var value4))
			{
				value4.Children.Add(value7);
			}
		}
		foreach (CNode item4 in dictionary3.Values.Where((CNode n) => ParentOf(n.Key) == null))
		{
			ComputeExclusiveRecursive(item4);
		}
		List<CNode> list = ((string.IsNullOrEmpty(SummaryRoot) || !dictionary3.TryGetValue(SummaryRoot, out var value5)) ? (from n in dictionary3.Values
			where ParentOf(n.Key) == null
			orderby n.TotalMs descending
			select n).ToList() : new List<CNode> { value5 });
		string line2 = "[Perf Summary] Category (root=" + (string.IsNullOrEmpty(SummaryRoot) ? "ALL" : SummaryRoot) + ", " + $"maxDepth={SummaryMaxDepth}, minTotal={FmtMs(SummaryPruneMinTotalMs)})";
		LogMessage(line2);
		string line3 = CategoryHeader();
		LogMessage(line3);
		foreach (CNode item5 in list)
		{
			PrintCNodeRecursive(item5, 1);
		}
		if (clearAfter)
		{
			_stats.Clear();
		}
		static double ComputeExclusiveRecursive(CNode n)
		{
			if (n.Children.Count == 0)
			{
				n.ExclusiveMs = n.TotalMs;
				return n.TotalMs;
			}
			double num = 0.0;
			foreach (CNode child in n.Children)
			{
				num += ComputeExclusiveRecursive(child);
			}
			n.ExclusiveMs = Math.Max(0.0, n.TotalMs - num);
			return n.TotalMs;
		}
	}

	private static double ComputeExclusiveRecursive(CNode n)
	{
		if (n.Children.Count == 0)
		{
			n.ExclusiveMs = n.TotalMs;
			return n.TotalMs;
		}
		double num = 0.0;
		foreach (CNode child in n.Children)
		{
			num += ComputeExclusiveRecursive(child);
		}
		n.ExclusiveMs = Math.Max(0.0, n.TotalMs - num);
		return n.TotalMs;
	}

	private void PrintCNodeRecursive(CNode n, int depth)
	{
		if (depth > SummaryMaxDepth || n.TotalMs < SummaryPruneMinTotalMs)
		{
			return;
		}
		new string(' ', Math.Max(0, (depth - 1) * 2));
		string text = FitNameColumn(n.Key, depth, 160);
		string line = $"{text}  {n.Count,8}  {FmtMs(n.TotalMs),14}  {FmtMs(n.ExclusiveMs),14}  {FmtMs(n.AvgMs),14}  {FmtMs(n.P95Ms),14}";
		LogMessage(line);
		if (n.Children.Count == 0)
		{
			return;
		}
		foreach (CNode item in (from c in n.Children
			orderby c.TotalMs descending
			where c.TotalMs >= SummaryPruneMinTotalMs
			select c).Take(SummaryMaxChildrenPerNode).ToList())
		{
			PrintCNodeRecursive(item, depth + 1);
		}
	}

	private static string CategoryHeader()
	{
		string text = new string('-', 234);
		return string.Format("  {0,-160}  {1,8}  {2,12}  {3,12}  {4,12}  {5,12}\n  {6}", "Name(Path)", "Count", "总耗时", "独占耗时", "平均耗时", "P95", text);
	}

	private static IEnumerable<CNode> GetCRoots(Dictionary<string, CNode> nodes)
	{
		foreach (CNode value in nodes.Values)
		{
			if (ParentOf(value.Key) == null)
			{
				yield return value;
			}
		}
	}

	private void ComputeTemporalInclusiveExclusive()
	{
		foreach (TChannel value in _channels.Values)
		{
			PostOrder(value.Root);
		}
		static double PostOrder(TNode n)
		{
			double num = 0.0;
			foreach (TNode value2 in n.Children.Values)
			{
				num += PostOrder(value2);
			}
			n.InclusiveMs = n.SpanMs;
			n.ExclusiveMs = Math.Max(0.0, n.SpanMs - num);
			return n.InclusiveMs;
		}
	}

	private void PrintTemporalTree()
	{
		if (_channels.Count == 0)
		{
			string line = "[Perf Temporal] (empty)";
			LogMessage(line);
			return;
		}
		string text = "[Perf Temporal] Hierarchical (inclusive/exclusive by runtime nesting)";
		LogMessage("\n" + text);
		string text2 = new string('-', 192);
		string line2 = string.Format("  {0,-151}  {1,14}  {2,14}\n  {3}", "Name(Path)", "总耗时", "独占耗时", text2);
		LogMessage(line2);
		foreach (TChannel value in _channels.Values)
		{
			PrintTNode(value.Root, 1);
		}
		LogMessage("\n");
	}

	private void PrintTNode(TNode n, int depth)
	{
		string arg = FitNameColumn(n.Name, depth, 160);
		string line = $"{arg}  {FmtMs(n.InclusiveMs),8}  {FmtMs(n.ExclusiveMs),14}";
		LogMessage(line);
		foreach (TNode item in n.Children.Values.OrderByDescending((TNode x) => x.InclusiveMs))
		{
			PrintTNode(item, depth + 1);
		}
	}

	private List<TSnapNode> CaptureTemporalSnapshot()
	{
		List<TSnapNode> list = new List<TSnapNode>(_channels.Count);
		foreach (TChannel item in _channels.Values.OrderByDescending((TChannel x) => x.Root.InclusiveMs))
		{
			list.Add(Clone(item.Root));
		}
		return list;
		static TSnapNode Clone(TNode n)
		{
			TSnapNode tSnapNode = new TSnapNode
			{
				Name = n.Name,
				InclusiveMs = n.InclusiveMs,
				ExclusiveMs = n.ExclusiveMs
			};
			foreach (TNode item2 in n.Children.Values.OrderByDescending((TNode x) => x.InclusiveMs))
			{
				tSnapNode.Children.Add(item2.Name, Clone(item2));
			}
			return tSnapNode;
		}
	}

	private void PrintTemporalTreeFromSnapshot(List<TSnapNode> roots)
	{
		if (roots == null || roots.Count == 0)
		{
			string line = "[Perf Temporal] (empty)";
			LogMessage(line);
			return;
		}
		string line2 = "[Perf Temporal] (snapshot) Hierarchical";
		LogMessage(line2);
		string text = new string('-', 192);
		string line3 = string.Format("  {0,-160}  {1,14}  {2,14}\n  {3}", "Name(Path)", "Inclusive", "Exclusive", text);
		LogMessage(line3);
		foreach (TSnapNode root in roots)
		{
			PrintTSnap(root, 1);
		}
		void PrintTSnap(TSnapNode n, int depth)
		{
			string arg = FitNameColumn(n.Name, depth, 160);
			string line4 = $"{arg}  {FmtMs(n.InclusiveMs),8}  {FmtMs(n.ExclusiveMs),14}";
			LogMessage(line4);
			foreach (KeyValuePair<string, TSnapNode> child in n.Children)
			{
				PrintTSnap(child.Value, depth + 1);
			}
		}
	}

	private static IEnumerable<string> EnumeratePrefixes(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			yield break;
		}
		string[] parts = raw.Replace('\\', '/').Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length != 0)
		{
			string acc = parts[0];
			yield return acc;
			for (int i = 1; i < parts.Length; i++)
			{
				acc = acc + "/" + parts[i];
				yield return acc;
			}
		}
	}

	private static string ParentOf(string key)
	{
		int num = key.LastIndexOf('/');
		if (num > 0)
		{
			return key.Substring(0, num);
		}
		return null;
	}

	private static string Trunc(string s, int w)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		if (s.Length > w)
		{
			return s.Substring(0, w - 1) + "…";
		}
		return s;
	}

	private static string FmtMs(double ms)
	{
		long num = (long)ms;
		if (num <= 0)
		{
			return "0秒";
		}
		long num2 = num / 3600000;
		long num3 = num % 3600000 / 60000;
		long num4 = num % 60000 / 1000;
		long num5 = num % 1000;
		if (num2 > 0)
		{
			if (num3 <= 0)
			{
				return $"{num2}小时";
			}
			return $"{num2}小时{num3}分";
		}
		if (num3 > 0)
		{
			if (num4 <= 0)
			{
				return $"{num3}分";
			}
			return $"{num3}分{num4}秒";
		}
		if (num4 > 0)
		{
			if (num5 <= 0)
			{
				return $"{num4}秒";
			}
			return $"{num4}秒{num5}毫秒";
		}
		return $"{num5}毫秒";
	}

	private void MirrorWrite(string line)
	{
		if (!MirrorToFileEnabled)
		{
			return;
		}
		try
		{
			lock (_fileLock)
			{
				EnsureWriter();
				if (_writer != null)
				{
					_writer.WriteLine(line);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void FlushMirror()
	{
		if (!MirrorToFileEnabled)
		{
			return;
		}
		lock (_fileLock)
		{
			_writer?.Flush();
		}
	}

	private void EnsureWriter()
	{
		if (_writer != null)
		{
			return;
		}
		string text = PerfGlobals.ResolveTextLogPathOrDefault();
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text) ?? ".");
			_writer = new StreamWriter(text, append: false, Encoding.UTF8)
			{
				AutoFlush = true
			};
			_writerPath = text;
			_writer.WriteLine($"[#] Perf session start: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
			_writer.WriteLine("[#] File: " + text);
			_writer.WriteLine();
		}
		catch (Exception)
		{
			_writer = null;
		}
	}

	void IExternalScopeSink.OnEnd(in ExternalScopeEvent e)
	{
		OnEnd(in e);
	}
}
