namespace StoryFlowSys
{
	public static class StoryFlowParentManager
	{
		private static Func<Transform> _getParentOverwrite;

		private static Func<Transform> _getActorParentOverwrite;

		private static bool _isApplicationQuitting;

		[CompilerGenerated]
		private static Action m_OnParentOverwriteChanged;

		public static Func<Transform> GetParentOverwrite
		{
			get
			{
				if (!_isApplicationQuitting)
				{
					return _getParentOverwrite;
				}
				return null;
			}
			set
			{
				int num = 1;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						action();
						return;
					}
					_getParentOverwrite = value;
					Action onParentOverwriteChanged = StoryFlowParentManager.m_OnParentOverwriteChanged;
					if (onParentOverwriteChanged == null)
					{
						action = onParentOverwriteChanged;
						num = 2;
					}
					else
					{
						action = onParentOverwriteChanged;
						num = 0;
					}
				}
			}
		}

		public static Func<Transform> GetActorParentOverwrite
		{
			get
			{
				if (!_isApplicationQuitting)
				{
					return _getActorParentOverwrite;
				}
				return null;
			}
			set
			{
				_getActorParentOverwrite = value;
			}
		}

		public static event Action OnParentOverwriteChanged
		{
			[CompilerGenerated]
			add
			{
				Action action = StoryFlowParentManager.m_OnParentOverwriteChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref StoryFlowParentManager.m_OnParentOverwriteChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = StoryFlowParentManager.m_OnParentOverwriteChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref StoryFlowParentManager.m_OnParentOverwriteChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		static StoryFlowParentManager()
		{
			Application.quitting += (Action)(new Action(OnApplicationQuitting));
		}

		private static void OnApplicationQuitting()
		{
			_isApplicationQuitting = (byte)(1) != 0;
		}
	}
}
