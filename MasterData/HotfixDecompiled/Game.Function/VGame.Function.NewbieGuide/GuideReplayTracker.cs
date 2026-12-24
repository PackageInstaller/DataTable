namespace VGame.Function.NewbieGuide
{
	public static class GuideReplayTracker
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public HashSet<int> set;

			internal bool <RemoveTriggered>b__0(GuideIndexEntry e)
			{
				return ((e != null) ? 1 : 0) switch
				{
					0 => (byte)(0) != 0, 
					_ => ((HashSet<int>)(set)).Contains((e.GuideId)), 
				};
			}
		}

		private static readonly Dictionary<string, HashSet<int>> _triggered = new Dictionary<string, HashSet<int>>();

		private static readonly Dictionary<string, int> _inflight = new Dictionary<string, int>();

		public static void Add(string panelName, int guideId)
		{
			HashSet<int> value = default;
						goto __obf_state_189_default;
			__obf_state_189_default:
				if (string.IsNullOrEmpty(panelName))
				{
					return;
				}
				goto __obf_state_189_0;
			__obf_state_189_1:
				value = new HashSet<int>();
				_triggered[panelName] = value;
				goto IL_0066;
			__obf_state_189_0:
				if (!_triggered.TryGetValue(panelName, out value))
				{
					goto __obf_state_189_1;
				}
				goto IL_0066;
			__obf_state_189_2:
				{
					((HashSet<int>)(value)).Add((guideId));
					return;
				}
			IL_0066:
				goto __obf_state_189_2;


		}

		public static void RemoveTriggered(string panelName, List<GuideIndexEntry> candidates)
		{
			int num = 0;
			<>c__DisplayClass2_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!_triggered.TryGetValue(panelName, out obj.set))
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					if (string.IsNullOrEmpty(panelName))
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					candidates.RemoveAll(obj.<RemoveTriggered>b__0);
					return;
				}
				obj = new <>c__DisplayClass2_0();
				if (candidates == null)
				{
					return;
				}
				num = 1;
			}
		}

		public static void Clear(string panelName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_triggered.Remove(panelName);
					return;
				}
				if (!string.IsNullOrEmpty(panelName))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void ClearAll()
		{
			_triggered.Clear();
		}

		public static void BeginInflight(string panelName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(panelName))
					{
						return;
					}
					break;
				case 1:
				{
					_inflight.TryGetValue(panelName, out var value);
					_inflight[panelName] = value + (1);
					return;
				}
				}
				num = 1;
			}
		}

		public static void EndInflight(string panelName)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_inflight.Remove(panelName);
					return;
				default:
					if (string.IsNullOrEmpty(panelName))
					{
						return;
					}
					num = 0;
					break;
				case 3:
					num = ((value > ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 2);
					break;
				case 0:
					if (!_inflight.TryGetValue(panelName, out value))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					_inflight[panelName] = value - (1);
					return;
				}
			}
		}

		public static bool IsInflight(string panelName)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return _inflight.ContainsKey(panelName);
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!string.IsNullOrEmpty(panelName)) ? 1 : 0);
			}
		}
	}
}
