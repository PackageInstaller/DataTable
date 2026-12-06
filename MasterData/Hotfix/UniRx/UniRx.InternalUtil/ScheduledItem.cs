using System;

namespace UniRx.InternalUtil;

internal class ScheduledItem : IComparable<ScheduledItem>
{
	private readonly BooleanDisposable _disposable = new BooleanDisposable();

	private readonly TimeSpan _dueTime;

	private readonly Action _action;

	public TimeSpan DueTime => _dueTime;

	public IDisposable Cancellation => _disposable;

	public bool IsCanceled => _disposable.IsDisposed;

	public ScheduledItem(Action action, TimeSpan dueTime)
	{
		_dueTime = dueTime;
		_action = action;
	}

	public void Invoke()
	{
		if (!_disposable.IsDisposed)
		{
			_action();
		}
	}

	public int CompareTo(ScheduledItem other)
	{
		if ((object)other == null)
		{
			return 1;
		}
		return DueTime.CompareTo(other.DueTime);
	}

	public static bool operator <(ScheduledItem left, ScheduledItem right)
	{
		return left.CompareTo(right) < 0;
	}

	public static bool operator <=(ScheduledItem left, ScheduledItem right)
	{
		return left.CompareTo(right) <= 0;
	}

	public static bool operator >(ScheduledItem left, ScheduledItem right)
	{
		return left.CompareTo(right) > 0;
	}

	public static bool operator >=(ScheduledItem left, ScheduledItem right)
	{
		return left.CompareTo(right) >= 0;
	}

	public static bool operator ==(ScheduledItem left, ScheduledItem right)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool operator !=(ScheduledItem left, ScheduledItem right)
	{
		return !(left == right);
	}

	public override bool Equals(object obj)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
