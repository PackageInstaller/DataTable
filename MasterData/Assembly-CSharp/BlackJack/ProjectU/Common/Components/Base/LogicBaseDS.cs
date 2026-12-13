using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LogicBaseDS : ILogicBaseDS
{
	[CompilerGenerated]
	private Action _0024Tqb;

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Tqb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Tqb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Tqb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Tqb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public virtual bool _0024UEE(object _1)
	{
		return true;
	}

	public void _0024Frc(Action _1)
	{
		_0024a += _1;
	}

	protected void _0024grc()
	{
		if (_0024Tqb != null)
		{
			_0024Tqb();
		}
	}
}
