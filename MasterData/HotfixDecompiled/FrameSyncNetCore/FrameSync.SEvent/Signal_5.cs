namespace FrameSync.SEvent
{
	public class Signal<T1, T2, T3, T4> : SignalBase
	{
		public static Signal<T1, T2, T3, T4> operator +(Signal<T1, T2, T3, T4> p1, Action<T1, T2, T3, T4> p2)
		{
			p1.AddListener(p2);
			return p1;
		}

		public static Signal<T1, T2, T3, T4> operator -(Signal<T1, T2, T3, T4> p1, Action<T1, T2, T3, T4> p2)
		{
			p1.RemoveListener(p2);
			return p1;
		}

		public void AddListener(Action<T1, T2, T3, T4> a, bool bInsertAtFirst = false)
		{
			AddListener((Delegate)a, bInsertAtFirst);
		}

		public void RemoveListener(Action<T1, T2, T3, T4> a)
		{
			RemoveListener((Delegate)a);
		}

		public void Invoke(T1 t1, T2 t2, T3 t3, T4 t4)
		{
			int methodCount = _methodCount;
			Delegate[] methods = _methods;
			for (int i = 0; i < methodCount; i++)
			{
				Delegate obj = methods[i];
				if ((object)obj != null)
				{
					Action<T1, T2, T3, T4> action = obj as Action<T1, T2, T3, T4>;
					action(t1, t2, t3, t4);
				}
			}
			TryClean();
		}

		public void InvokeSafe(T1 t1, T2 t2, T3 t3, T4 t4)
		{
			int methodCount = _methodCount;
			Delegate[] methods = _methods;
			for (int i = 0; i < methodCount; i++)
			{
				Delegate obj = methods[i];
				if ((object)obj != null)
				{
					Action<T1, T2, T3, T4> action = obj as Action<T1, T2, T3, T4>;
					try
					{
						action(t1, t2, t3, t4);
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
