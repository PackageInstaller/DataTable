using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public sealed class WaitUITask : CustomYieldInstruction
{
	private string _0024KBb;

	[CompilerGenerated]
	private Action<string> _0024lBb;

	private static readonly Dictionary<Task, WaitUITask>[] _0024LBb = new Dictionary<Task, WaitUITask>[3];

	private static Action<Task> _0024mBb = (Task p1) =>
	{
		_0024nTb((UITaskBase)p1, "Stop", "");
	};

	private static Action<UITaskBase, string, string> _0024MBb = (UITaskBase p1, string p2, string p3) =>
	{
		_0024nTb(p1, p2, p3);
	};

	private static Action<UITaskBase, string, string> _0024nBb = (UITaskBase p1, string p2, string p3) =>
	{
		_0024nTb(p1, p2, p3);
	};

	public string Result
	{
		get
		{
			return _0024KBb;
		}
		set
		{
			_0024KBb = value;
			if (_0024lBb != null)
			{
				_0024lBb(value);
			}
		}
	}

	public override bool keepWaiting => _0024KBb == null;

	public event Action<string> CustomAction
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = _0024lBb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lBb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = _0024lBb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lBb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static WaitUITask _0024mTb(UITaskBase p1, WaitUITaskNtfType p2, Action<string> p3 = null)
	{
		if (p1 == null || (p2 == WaitUITaskNtfType.LoadComplete && !p1.IsAnyPipeLineRuning()) || (p2 == WaitUITaskNtfType.Stop && p1.State == Task.TaskState.Stopped))
		{
			return null;
		}
		Dictionary<Task, WaitUITask> dictionary = _0024NTb(p2);
		if (!dictionary.TryGetValue(p1, out var value))
		{
			value = new WaitUITask();
			switch (p2)
			{
			case WaitUITaskNtfType.Stop:
				p1.EventOnStop += _0024mBb;
				break;
			case WaitUITaskNtfType.LoadComplete:
				if (dictionary.Count == 0)
				{
					UIManager.Instance.EventOnUITaskNotify += _0024nBb;
				}
				break;
			case WaitUITaskNtfType.Ready:
				if (dictionary.Count == 0)
				{
					UIManager.Instance.EventOnUITaskNotify += _0024MBb;
				}
				break;
			}
			dictionary.Add(p1, value);
		}
		if (value != null && p3 != null)
		{
			value.CustomAction += p3;
		}
		return value;
	}

	public static WaitUITask _0024MTb(string p1, WaitUITaskNtfType p2, Action<string> p3 = null)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(p1);
		if (uITaskBase == null && p2 == WaitUITaskNtfType.Stop)
		{
			return null;
		}
		uITaskBase = UIManager.Instance.StartUITask(new UIIntent(p1));
		return _0024mTb(uITaskBase, p2, p3);
	}

	private static void _0024nTb(UITaskBase p1, string p2, string p3)
	{
		WaitUITaskNtfType waitUITaskNtfType = ((!(p2 == "Stop")) ? ((p2 == UIManager.UITaskNotifyType.UpdateViewComplete.ToString()) ? WaitUITaskNtfType.LoadComplete : ((p3 == "Ready") ? WaitUITaskNtfType.Ready : WaitUITaskNtfType.Count)) : WaitUITaskNtfType.Stop);
		if (waitUITaskNtfType == WaitUITaskNtfType.Count)
		{
			return;
		}
		Dictionary<Task, WaitUITask> dictionary = _0024NTb(waitUITaskNtfType);
		if (dictionary.TryGetValue(p1, out var value) && value != null)
		{
			dictionary.Remove(p1);
			string text = "";
			if (waitUITaskNtfType == WaitUITaskNtfType.Stop)
			{
				if (p1 is IStopWithResult stopWithResult)
				{
					text = stopWithResult._0024aTd();
				}
				if (text == null)
				{
					text = "";
				}
			}
			value.Result = text;
		}
		switch (waitUITaskNtfType)
		{
		case WaitUITaskNtfType.Stop:
			p1.EventOnStop -= _0024mBb;
			break;
		case WaitUITaskNtfType.LoadComplete:
			if (dictionary.Count == 0)
			{
				UIManager.Instance.EventOnUITaskNotify -= _0024nBb;
			}
			break;
		case WaitUITaskNtfType.Ready:
			if (dictionary.Count == 0)
			{
				UIManager.Instance.EventOnUITaskNotify -= _0024MBb;
			}
			break;
		}
	}

	private static Dictionary<Task, WaitUITask> _0024NTb(WaitUITaskNtfType p1)
	{
		if (_0024LBb[(int)p1] == null)
		{
			_0024LBb[(int)p1] = new Dictionary<Task, WaitUITask>();
		}
		return _0024LBb[(int)p1];
	}
}
