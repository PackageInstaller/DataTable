namespace FrameSync.SEvent
{
	public class Signal : SignalBase
	{
		public static Signal operator +(Signal p1, Action p2)
		{
			p1.AddListener(p2);
			return p1;
		}

		public static Signal operator -(Signal p1, Action p2)
		{
			p1.RemoveListener(p2);
			return p1;
		}

		public void AddListener(Action a, bool bInsertAtFirst = false)
		{
			AddListener((Delegate)a, bInsertAtFirst);
		}

		public void RemoveListener(Action a)
		{
			RemoveListener((Delegate)a);
		}

		public void Invoke()
		{
			int methodCount = _methodCount;
			Delegate[] methods = _methods;
			for (int i = 0; i < methodCount; i++)
			{
				Delegate obj = methods[i];
				if ((object)obj != null)
				{
					Action action = obj as Action;
					action();
				}
			}
			TryClean();
		}

		public void InvokeSafe()
		{
			int methodCount = _methodCount;
			Delegate[] methods = _methods;
			for (int i = 0; i < methodCount; i++)
			{
				Delegate obj = methods[i];
				if ((object)obj != null)
				{
					Action action = obj as Action;
					try
					{
						action();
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
