namespace FrameSync.SEvent
{
	public class Signal<T> : SignalBase
	{
		public static Signal<T> operator +(Signal<T> p1, Action<T> p2)
		{
			p1.AddListener(p2);
			return p1;
		}

		public static Signal<T> operator -(Signal<T> p1, Action<T> p2)
		{
			p1.RemoveListener(p2);
			return p1;
		}

		public void AddListener(Action<T> a, bool bInsertAtFirst = false)
		{
			AddListener((Delegate)a, bInsertAtFirst);
		}

		public void RemoveListener(Action<T> a)
		{
			RemoveListener((Delegate)a);
		}

		public void Invoke(T t1)
		{
			int methodCount = _methodCount;
			Delegate[] methods = _methods;
			for (int i = 0; i < methodCount; i++)
			{
				Delegate obj = methods[i];
				if ((object)obj != null)
				{
					Action<T> action = obj as Action<T>;
					action(t1);
				}
			}
			TryClean();
		}

		public void InvokeSafe(T t)
		{
			int methodCount = _methodCount;
			Delegate[] methods = _methods;
			for (int i = 0; i < methodCount; i++)
			{
				Delegate obj = methods[i];
				if ((object)obj != null)
				{
					Action<T> action = obj as Action<T>;
					try
					{
						action(t);
					}
					catch (Exception message)
					{
						Debuger.LogError(message);
					}
				}
			}
			TryClean();
		}

		public Signal(int capacity)
			: base(capacity)
		{
		}

		public Signal()
		{
		}
	}
}
