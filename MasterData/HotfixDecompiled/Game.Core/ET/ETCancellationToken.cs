namespace ET
{
	public class ETCancellationToken
	{
		private HashSet<Action> actions = new HashSet<Action>();

		public void Add(Action callback)
		{
			if (WrappersManagerImpl.IsPatched(286))
			{
				WrappersManagerImpl.GetPatch(286).__Gen_Wrap_23(this, callback);
			}
			else
			{
				actions.Add(callback);
			}
		}

		public void Remove(Action callback)
		{
			if (WrappersManagerImpl.IsPatched(293))
			{
				WrappersManagerImpl.GetPatch(293).__Gen_Wrap_23(this, callback);
			}
			else
			{
				actions?.Remove(callback);
			}
		}

		public bool IsDispose()
		{
			if (WrappersManagerImpl.IsPatched(306))
			{
				return WrappersManagerImpl.GetPatch(306).__Gen_Wrap_22(this);
			}
			return actions == null;
		}

		public void Cancel()
		{
			if (WrappersManagerImpl.IsPatched(321))
			{
				WrappersManagerImpl.GetPatch(321).__Gen_Wrap_4(this);
			}
			else if (actions != null)
			{
				Invoke();
			}
		}

		private void Invoke()
		{
			if (WrappersManagerImpl.IsPatched(322))
			{
				WrappersManagerImpl.GetPatch(322).__Gen_Wrap_4(this);
				return;
			}
			HashSet<Action> hashSet = actions;
			actions = null;
			try
			{
				foreach (Action item in hashSet)
				{
					item();
				}
			}
			catch (Exception obj)
			{
				ETTask.ExceptionHandler(obj);
			}
		}
	}
}
