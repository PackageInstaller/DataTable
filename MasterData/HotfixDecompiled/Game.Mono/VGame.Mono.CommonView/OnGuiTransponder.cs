namespace VGame.Mono.CommonView
{
	public class OnGuiTransponder : UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>
	{
		public delegate void ShowLogToScreenDelegate();

		public delegate void GizmosDelegate();

		[CompilerGenerated]
		private ShowLogToScreenDelegate m_ShowLogToScreenEvent;

		private Dictionary<GizmosDelegate, int> gizmosPool = new Dictionary<GizmosDelegate, int>();

		public event ShowLogToScreenDelegate ShowLogToScreenEvent
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				ShowLogToScreenDelegate showLogToScreenDelegate2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						showLogToScreenDelegate2 = this.m_ShowLogToScreenEvent;
						break;
					case 1:
					{
						ShowLogToScreenDelegate showLogToScreenDelegate = showLogToScreenDelegate2;
						ShowLogToScreenDelegate value2 = (ShowLogToScreenDelegate)Delegate.Combine(showLogToScreenDelegate, value);
						showLogToScreenDelegate2 = Interlocked.CompareExchange(ref this.m_ShowLogToScreenEvent, value2, showLogToScreenDelegate);
						if ((object)showLogToScreenDelegate2 == showLogToScreenDelegate)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				ShowLogToScreenDelegate showLogToScreenDelegate2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						showLogToScreenDelegate2 = this.m_ShowLogToScreenEvent;
						break;
					case 0:
					{
						ShowLogToScreenDelegate showLogToScreenDelegate = showLogToScreenDelegate2;
						ShowLogToScreenDelegate value2 = (ShowLogToScreenDelegate)Delegate.Remove(showLogToScreenDelegate, value);
						showLogToScreenDelegate2 = Interlocked.CompareExchange(ref this.m_ShowLogToScreenEvent, value2, showLogToScreenDelegate);
						if ((object)showLogToScreenDelegate2 == showLogToScreenDelegate)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		private void OnGUI()
		{
			int num = 0;
			ShowLogToScreenDelegate showLogToScreenDelegate = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					showLogToScreenDelegate();
					return;
				}
				ShowLogToScreenDelegate showLogToScreenDelegate2 = this.m_ShowLogToScreenEvent;
				if (showLogToScreenDelegate2 == null)
				{
					showLogToScreenDelegate = showLogToScreenDelegate2;
					num = 1;
				}
				else
				{
					showLogToScreenDelegate = showLogToScreenDelegate2;
					num = 2;
				}
			}
		}

		public void AddGizmos(GizmosDelegate func, int frame = 1)
		{
			gizmosPool.Remove(func);
			gizmosPool.Add(func, frame);
		}

		private void OnDrawGizmos()
		{
			switch (0)
			{
			default:
			{
				List<GizmosDelegate> list = new List<GizmosDelegate>();
				List<GizmosDelegate>.Enumerator enumerator = ((IEnumerable<OnGuiTransponder.GizmosDelegate>)(gizmosPool.Keys)).ToList().GetEnumerator();
				try
				{
					GizmosDelegate current = default;
					while (true)
					{
						IL_00a8:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								num = ((gizmosPool[current] < 0) ? 1 : 3);
								continue;
							case 3:
								current();
								break;
							case 1:
								list.Add(current);
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0047;
							}
							goto IL_00a8;
							continue;
							end_IL_0047:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
					enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							GizmosDelegate current2 = enumerator.Current;
							gizmosPool.Remove(current2);
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
			}
			}
		}
	}
}
