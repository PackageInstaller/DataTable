using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public sealed class ListenerNode<T>
{
	public readonly UIEntity Owner;

	public readonly Action<T, T> Callback;

	public readonly int Priority;

	public bool IsAlive
	{
		get
		{
			if (Owner == null)
			{
				return true;
			}
			if (Owner is Page)
			{
				EUIStatus status = ((Page)Owner).status;
				if (status != EUIStatus.None)
				{
					return status != EUIStatus.Closed;
				}
				return false;
			}
			if (Owner is UIModule)
			{
				return ((UIModule)Owner).gameObject != null;
			}
			return false;
		}
	}

	public ListenerNode(Action<T, T> callback, UIEntity owner, int priority)
	{
		Callback = callback;
		Priority = priority;
		Owner = owner;
	}
}
