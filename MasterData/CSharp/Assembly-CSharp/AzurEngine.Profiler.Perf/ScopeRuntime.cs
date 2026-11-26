using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AzurEngine.Profiler.Perf.Sinks;

namespace AzurEngine.Profiler.Perf;

public static class ScopeRuntime
{
	public struct Frame(long id, string name, int depth, long parentId, long startTicks, long parentStartTicks, int threadId, double thresholdMs, bool disablePrint, bool detachRoot, string channelName, Dictionary<string, object> extra)
	{
		public readonly long Id = id;

		public readonly string Name = name;

		public readonly int Depth = depth;

		public readonly long ParentId = parentId;

		public readonly long StartTicks = startTicks;

		public readonly long ParentStartTicks = parentStartTicks;

		public readonly int ThreadId = threadId;

		public readonly double ThresholdMs = thresholdMs;

		public readonly bool DisablePrint = disablePrint;

		public Dictionary<string, object> Extra = extra;

		public readonly bool DetachRoot = detachRoot;

		public readonly string ChannelName = channelName;

		public void MergeExtra(Dictionary<string, object> otherExtra)
		{
			if (otherExtra != null)
			{
				Extra = ((Extra == null) ? otherExtra : Extra.MergeWith(otherExtra));
			}
		}
	}

	private static readonly AsyncLocal<Stack<Frame>> _stackLocal = new AsyncLocal<Stack<Frame>>();

	private static long _idSeed;

	private static readonly AsyncLocal<bool> _forceRootNext = new AsyncLocal<bool>();

	private static Stack<Frame> Stack
	{
		get
		{
			AsyncLocal<Stack<Frame>> stackLocal = _stackLocal;
			return stackLocal.Value ?? (stackLocal.Value = new Stack<Frame>(32));
		}
	}

	public static void ForceDetachedRootForNextPush()
	{
		_forceRootNext.Value = true;
	}

	public static void Reset()
	{
		_idSeed = 0L;
		_forceRootNext.Value = false;
		Stack.Clear();
	}

	public static Frame Push(string name, double thresholdMs, bool disablePrint, Dictionary<string, object> extra, IExternalScopeSink sink, long nowTicks, out long parentId, out long id)
	{
		Stack<Frame> stack = Stack;
		bool value = _forceRootNext.Value;
		if (value)
		{
			_forceRootNext.Value = false;
		}
		long num;
		if (value)
		{
			num = -1L;
		}
		else
		{
			num = ((stack.Count > 0) ? stack.Peek().Id : (-1));
		}
		parentId = num;
		long parentStartTicks;
		if (value)
		{
			parentStartTicks = 0L;
		}
		else
		{
			parentStartTicks = ((stack.Count > 0) ? stack.Peek().StartTicks : 0);
		}
		id = Interlocked.Increment(ref _idSeed);
		string channelName = ((!value && stack.Count > 0) ? ((IEnumerable<Frame>)stack).Last().Name : name);
		Frame frame = new Frame(id, value ? ("DetachRoot_" + name) : name, (!value) ? stack.Count : 0, parentId, nowTicks, parentStartTicks, Thread.CurrentThread.ManagedThreadId, thresholdMs, disablePrint, value, channelName, extra);
		if (!value)
		{
			stack.Push(frame);
		}
		return frame;
	}

	public static Frame Pop()
	{
		Stack<Frame> stack = Stack;
		if (stack.Count <= 0)
		{
			return default;
		}
		return stack.Pop();
	}
}
