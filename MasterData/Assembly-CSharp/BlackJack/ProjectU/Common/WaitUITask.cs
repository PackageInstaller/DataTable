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
	private string _0024nbb;

	[CompilerGenerated]
	private Action<string> _0024Nbb;

	private static readonly Dictionary<Task, WaitUITask>[] _0024obb = new Dictionary<Task, WaitUITask>[3];

	private static Action<Task> _0024Obb = (Task task) =>
	{
		_0024Ftb((UITaskBase)task, "Stop", "");
	};

	private static Action<UITaskBase, string, string> _0024pbb = (UITaskBase uITaskBase, string text, string text2) =>
	{
		_0024Ftb(uITaskBase, text, text2);
	};

	private static Action<UITaskBase, string, string> _0024Pbb = (UITaskBase uITaskBase, string text, string text2) =>
	{
		_0024Ftb(uITaskBase, text, text2);
	};

	public string Result
	{
		get
		{
			return _0024nbb;
		}
		set
		{
			_0024nbb = value;
			if (_0024Nbb != null)
			{
				_0024Nbb(value);
			}
		}
	}

	public override bool keepWaiting => _0024nbb == null;

	public event Action<string> CustomAction
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = _0024Nbb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nbb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = _0024Nbb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nbb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static WaitUITask _0024Etb(UITaskBase _1, WaitUITaskNtfType _1, Action<string> _1 = null)
	{
		if (_1 == null || (_1 == WaitUITaskNtfType.LoadComplete && !_1.IsAnyPipeLineRuning()) || (_1 == WaitUITaskNtfType.Stop && _1.State == Task.TaskState.Stopped))
		{
			return null;
		}
		Dictionary<Task, WaitUITask> dictionary = _0024gtb(_1);
		if (!dictionary.TryGetValue(_1, out var value))
		{
			value = new WaitUITask();
			switch (_1)
			{
			case WaitUITaskNtfType.Stop:
				_1.EventOnStop += _0024Obb;
				break;
			case WaitUITaskNtfType.LoadComplete:
				if (dictionary.Count == 0)
				{
					UIManager.Instance.EventOnUITaskNotify += _0024Pbb;
				}
				break;
			case WaitUITaskNtfType.Ready:
				if (dictionary.Count == 0)
				{
					UIManager.Instance.EventOnUITaskNotify += _0024pbb;
				}
				break;
			}
			dictionary.Add(_1, value);
		}
		if (value != null && _1 != null)
		{
			value.CustomAction += _1;
		}
		return value;
	}

	public static WaitUITask _0024ftb(string _1, WaitUITaskNtfType _1, Action<string> _1 = null)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(_1);
		if (uITaskBase == null && _1 == WaitUITaskNtfType.Stop)
		{
			return null;
		}
		uITaskBase = UIManager.Instance.StartUITask(new UIIntent(_1));
		return _0024Etb(uITaskBase, _1, _1);
	}

	private static void _0024Ftb(UITaskBase _1, string _1, string _1)
	{
		WaitUITaskNtfType waitUITaskNtfType = ((!(_1 == "Stop")) ? ((_1 == UIManager.UITaskNotifyType.UpdateViewComplete.ToString()) ? WaitUITaskNtfType.LoadComplete : ((_1 == "Ready") ? WaitUITaskNtfType.Ready : WaitUITaskNtfType.Count)) : WaitUITaskNtfType.Stop);
		if (waitUITaskNtfType == WaitUITaskNtfType.Count)
		{
			return;
		}
		Dictionary<Task, WaitUITask> dictionary = _0024gtb(waitUITaskNtfType);
		if (dictionary.TryGetValue(_1, out var value) && value != null)
		{
			dictionary.Remove(_1);
			string text = "";
			if (waitUITaskNtfType == WaitUITaskNtfType.Stop)
			{
				if (_1 is IStopWithResult stopWithResult)
				{
					text = stopWithResult._0024ysd();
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
			_1.EventOnStop -= _0024Obb;
			break;
		case WaitUITaskNtfType.LoadComplete:
			if (dictionary.Count == 0)
			{
				UIManager.Instance.EventOnUITaskNotify -= _0024Pbb;
			}
			break;
		case WaitUITaskNtfType.Ready:
			if (dictionary.Count == 0)
			{
				UIManager.Instance.EventOnUITaskNotify -= _0024pbb;
			}
			break;
		}
	}

	private static Dictionary<Task, WaitUITask> _0024gtb(WaitUITaskNtfType _1)
	{
		if (_0024obb[(int)_1] == null)
		{
			_0024obb[(int)_1] = new Dictionary<Task, WaitUITask>();
		}
		return _0024obb[(int)_1];
	}
}
