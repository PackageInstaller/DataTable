using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LogicBaseDS : ILogicBaseDS
{
	[CompilerGenerated]
	private Action _0024qtb;

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024qtb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qtb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024qtb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qtb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public virtual bool _0024lmE(object _1)
	{
		return true;
	}

	public void _0024AVc(Action _1)
	{
		_0024a += _1;
	}

	protected void _0024bVc()
	{
		if (_0024qtb != null)
		{
			_0024qtb();
		}
	}
}
