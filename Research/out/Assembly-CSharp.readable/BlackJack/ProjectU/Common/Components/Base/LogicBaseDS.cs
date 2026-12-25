using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LogicBaseDS : ILogicBaseDS
{
	[CompilerGenerated]
	private Action _0024MTb;

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024MTb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024MTb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024MTb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024MTb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public virtual bool _0024CNE(object p1)
	{
		return true;
	}

	public void _0024Vwc(Action p1)
	{
		_0024a += p1;
	}

	protected void _0024wwc()
	{
		if (_0024MTb != null)
		{
			_0024MTb();
		}
	}
}
