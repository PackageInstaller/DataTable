using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.BJFramework.Runtime.TaskNs;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public sealed class WaitSceneTask : CustomYieldInstruction
{
	private string _0024NBb;

	[CompilerGenerated]
	private Action<string> _0024oBb;

	private static readonly Dictionary<Task, WaitSceneTask> _0024OBb = new Dictionary<Task, WaitSceneTask>();

	public string Result
	{
		get
		{
			return _0024NBb;
		}
		set
		{
			_0024NBb = value;
			if (_0024oBb != null)
			{
				_0024oBb(value);
			}
		}
	}

	public override bool keepWaiting => Result == null;

	public event Action<string> CustomAction
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = _0024oBb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oBb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = _0024oBb;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oBb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static WaitSceneTask _0024PTb(MapSceneTaskBase p1, WaitUITaskNtfType p2, Action<string> p3 = null)
	{
		if (!_0024OBb.TryGetValue(p1, out var value))
		{
			value = new WaitSceneTask();
			if (p2 == WaitUITaskNtfType.LoadComplete)
			{
				p1.EventLoadOnCompleted += (MapSceneTaskBase mapSceneTaskBase) =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					if (_0024OBb.TryGetValue(mapSceneTaskBase, out var value2) && value2 != null)
					{
						_0024OBb.Remove(mapSceneTaskBase);
						value2.Result = "Complete";
					}
					mapSceneTaskBase.EventLoadOnCompleted -= _0024qTb;
				};
			}
			_0024OBb.Add(p1, value);
		}
		if (value != null && p3 != null)
		{
			value.CustomAction += p3;
		}
		return value;
	}

	public static void _0024qTb(MapSceneTaskBase p1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (_0024OBb.TryGetValue(p1, out var value) && value != null)
		{
			_0024OBb.Remove(p1);
			value.Result = "Complete";
		}
		p1.EventLoadOnCompleted -= _0024qTb;
	}
}
