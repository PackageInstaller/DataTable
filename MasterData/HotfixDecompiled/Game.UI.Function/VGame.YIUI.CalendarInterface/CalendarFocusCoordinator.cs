namespace VGame.YIUI.CalendarInterface
{
	public sealed class CalendarFocusCoordinator
	{
		private CalendarItem _lastRootExpandedItem;

		private CalendarItem _pendingExpandItem;

		public void Register(CalendarItem item)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				((CalendarItem)(item)).RootWidthCollapseComplete -= (Action<CalendarItem>)(new Action<CalendarItem>(OnItemRootWidthCollapseComplete));
				((CalendarItem)(item)).RootWidthCollapseComplete += (Action<CalendarItem>)(new Action<CalendarItem>(OnItemRootWidthCollapseComplete));
				((CalendarItem)(item)).RootWidthExpandComplete -= (Action<CalendarItem>)(new Action<CalendarItem>(OnItemRootWidthExpandComplete));
				((CalendarItem)(item)).RootWidthExpandComplete += (Action<CalendarItem>)(new Action<CalendarItem>(OnItemRootWidthExpandComplete));
			}
		}

		public void Unregister(CalendarItem item)
		{
			if (item == null)
			{
				return;
			}
						goto __obf_state_878_default;
			__obf_state_878_0:
				if (_pendingExpandItem == item)
				{
					goto __obf_state_878_2;
				}
				return;
			__obf_state_878_default:
				((CalendarItem)(item)).RootWidthCollapseComplete -= (Action<CalendarItem>)(new Action<CalendarItem>(OnItemRootWidthCollapseComplete));
				((CalendarItem)(item)).RootWidthExpandComplete -= (Action<CalendarItem>)(new Action<CalendarItem>(OnItemRootWidthExpandComplete));
				if (_lastRootExpandedItem == item)
				{
					goto __obf_state_878_3;
				}
				goto IL_0083;
			__obf_state_878_3:
				_lastRootExpandedItem = null;
				goto IL_0083;
			__obf_state_878_2:
				{
					_pendingExpandItem = null;
					return;
				}
			IL_0083:
				goto __obf_state_878_0;


		}

		public void Reset()
		{
			_lastRootExpandedItem = null;
			_pendingExpandItem = null;
		}

		public bool TryBeginExpand(CalendarItem item)
		{
			int num = ((item == null) ? 3 : 7);
						goto __obf_state_879_1;
			__obf_state_879_6:
				if (((CalendarItem)(_lastRootExpandedItem)).IsRootExpanded)
				{
					goto __obf_state_879_1;
				}
				goto IL_00c4;
			__obf_state_879_9:
				if (((CalendarItem)(_lastRootExpandedItem)).IsRootExpanded)
				{
					goto __obf_state_879_0;
				}
				goto IL_011d;
			__obf_state_879_5:
				if (_lastRootExpandedItem != item)
				{
					goto __obf_state_879_9;
				}
				goto IL_011d;
			__obf_state_879_0:
				((CalendarItem)(_lastRootExpandedItem)).SnapCollapseRootImmediate();
				goto IL_011d;
			__obf_state_879_default:
				return (byte)(0) != 0;
			__obf_state_879_2:
				if (_lastRootExpandedItem != item)
				{
					goto __obf_state_879_6;
				}
				goto IL_00c4;
			__obf_state_879_1:
				_pendingExpandItem = item;
				((CalendarItem)(item)).SetExpandDeferred((((byte)(1))) != 0);
				return (byte)(0) != 0;
			__obf_state_879_7:
				if (_lastRootExpandedItem != null)
				{
					goto __obf_state_879_5;
				}
				goto IL_011d;
			__obf_state_879_8:
				if (_lastRootExpandedItem != null)
				{
					goto __obf_state_879_2;
				}
				goto IL_00c4;
			__obf_state_879_4:
				{
					_pendingExpandItem = null;
					((CalendarItem)(item)).SetExpandDeferred((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_00c4:
				goto __obf_state_879_4;
			IL_011d:
				goto __obf_state_879_8;


		}

		public void OnItemLostCenter(CalendarItem item)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_pendingExpandItem = null;
					((CalendarItem)(item)).SetExpandDeferred((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				if (_pendingExpandItem == item)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void OnItemGainedCenter(CalendarItem item)
		{
						goto __obf_state_880_default;
			__obf_state_880_default:
				if (_pendingExpandItem != null)
				{
					goto __obf_state_880_2;
				}
				return;
			__obf_state_880_0:
				((CalendarItem)(_pendingExpandItem)).SetExpandDeferred((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				_pendingExpandItem = null;
				return;
			__obf_state_880_2:
				if (_pendingExpandItem != item)
				{
					goto __obf_state_880_0;
				}
				return;


		}

		private void OnItemRootWidthCollapseComplete(CalendarItem item)
		{
						goto __obf_state_881_default;
			__obf_state_881_1:
				_lastRootExpandedItem = null;
				goto IL_001a;
			__obf_state_881_default:
				if (_lastRootExpandedItem == item)
				{
					goto __obf_state_881_1;
				}
				goto IL_001a;
			__obf_state_881_0:
				{
					((CalendarFocusCoordinator)(this)).FlushPendingExpand();
					return;
				}
			IL_001a:
				goto __obf_state_881_0;


		}

		private void OnItemRootWidthExpandComplete(CalendarItem item)
		{
			_lastRootExpandedItem = item;
		}

		private void FlushPendingExpand()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_lastRootExpandedItem != null)
					{
						num = 4;
						break;
					}
					goto IL_0099;
				case 2:
					((CalendarItem)(_pendingExpandItem)).SetExpandDeferred((((byte)(0))) != 0);
					_pendingExpandItem = null;
					return;
				default:
					if (_pendingExpandItem == null)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					if (((CalendarItem)(_lastRootExpandedItem)).IsRootExpanded)
					{
						return;
					}
					goto IL_0099;
				case 5:
					num = (((CalendarItem)(_pendingExpandItem)).IsCenterFocused ? 3 : 2);
					break;
				case 1:
					{
						CalendarItem pendingExpandItem = _pendingExpandItem;
						_pendingExpandItem = null;
						((CalendarItem)(pendingExpandItem)).SetExpandDeferred((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((CalendarItem)(pendingExpandItem)).RequestExpand();
						return;
					}
					IL_0099:
					num = 1;
					break;
				}
			}
		}
	}
}
