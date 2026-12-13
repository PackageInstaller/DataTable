using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.BJFramework.Runtime.TaskNs;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public sealed class WaitSceneTask : CustomYieldInstruction
{
	private string _0024qbb;

	[CompilerGenerated]
	private Action<string> _0024Qbb;

	private static readonly Dictionary<Task, WaitSceneTask> _0024rbb = new Dictionary<Task, WaitSceneTask>();

	public string Result
	{
		get
		{
			return _0024qbb;
		}
		set
		{
			_0024qbb = value;
			if (_0024Qbb != null)
			{
				_0024Qbb(value);
			}
		}
	}

	public override bool keepWaiting => Result == null;

	public event Action<string> CustomAction
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = _0024Qbb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qbb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = _0024Qbb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qbb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static WaitSceneTask _0024itb(MapSceneTaskBase _1, WaitUITaskNtfType _1, Action<string> _1 = null)
	{
		if (!_0024rbb.TryGetValue(_1, out var value))
		{
			value = new WaitSceneTask();
			if (_1 == WaitUITaskNtfType.LoadComplete)
			{
				_1.EventLoadOnCompleted += (MapSceneTaskBase mapSceneTaskBase) =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					if (_0024rbb.TryGetValue(mapSceneTaskBase, out var value2) && value2 != null)
					{
						_0024rbb.Remove(mapSceneTaskBase);
						value2.Result = "Complete";
					}
					mapSceneTaskBase.EventLoadOnCompleted -= _0024Itb;
				};
			}
			_0024rbb.Add(_1, value);
		}
		if (value != null && _1 != null)
		{
			value.CustomAction += _1;
		}
		return value;
	}

	public static void _0024Itb(MapSceneTaskBase _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (_0024rbb.TryGetValue(_1, out var value) && value != null)
		{
			_0024rbb.Remove(_1);
			value.Result = "Complete";
		}
		_1.EventLoadOnCompleted -= _0024Itb;
	}
}
