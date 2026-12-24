namespace VGame.Function
{
	public static class AwardNotifyExtensions
	{
		public static bool ContainsItem(this AwardNotify self, int itemID)
		{
						goto __obf_state_8_default;
			__obf_state_8_0:
				if (!AwardNotifyExtensions.ContainsItem((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).MailItem), (itemID)))
				{
					goto __obf_state_8_1;
				}
				goto IL_005a;
			__obf_state_8_default:
				if (!AwardNotifyExtensions.ContainsItem((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).AwardItem), (itemID)))
				{
					goto __obf_state_8_0;
				}
				goto IL_005a;
			__obf_state_8_1:
				return AwardNotifyExtensions.ContainsItem((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).ShowItem), (itemID));
			__obf_state_8_3:
				{
					return (byte)(1) != 0;
				}
			IL_005a:
				goto __obf_state_8_3;


		}

		private static bool ContainsItem(IReadOnlyList<ItemMsg> items, int itemID)
		{
			switch ((items != null) ? 0 : 1)
			{
			default:
				return (byte)(0) != 0;
			case 0:
			{
				using (IEnumerator<ItemMsg> enumerator = items.GetEnumerator())
				{
					while (true)
					{
						IL_009b:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(1) != 0;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0048;
							}
							if (((ItemMsg)(enumerator.Current)).Id == itemID)
							{
								num = 0;
								continue;
							}
							goto IL_009b;
							continue;
							end_IL_0048:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public static long GetItemTotalCount(this AwardNotify self, int itemID)
		{
			return ExprUtility.Add((ExprUtility.Add((ExprUtility.Add((0), (AwardNotifyExtensions.GetItemTotalCount((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).AwardItem), (itemID))))), (AwardNotifyExtensions.GetItemTotalCount((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).MailItem), (itemID))))), (AwardNotifyExtensions.GetItemTotalCount((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).ShowItem), (itemID))));
		}

		private static long GetItemTotalCount(IReadOnlyList<ItemMsg> items, int itemID)
		{
			switch ((items == null) ? 0 : 1)
			{
			default:
				return 0;
			case 1:
			{
				using (IEnumerator<ItemMsg> enumerator = items.GetEnumerator())
				{
					ItemMsg current = default;
					while (true)
					{
						IL_006b:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								return ((ItemMsg)(current)).Count;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0049;
								}
								num = 0;
								continue;
							}
							current = enumerator.Current;
							if (((ItemMsg)(current)).Id == itemID)
							{
								num = 2;
								continue;
							}
							goto IL_006b;
							continue;
							end_IL_0049:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (long)(0), 
				};
			}
			}
		}

		public static long GetItemChangeCount(this AwardNotify self, int itemID)
		{
			return ExprUtility.Multiply((-1691519837), (0)) + AwardNotifyExtensions.GetItemChangeCount((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).AwardItem), (itemID)) + AwardNotifyExtensions.GetItemChangeCount((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).MailItem), (itemID)) + AwardNotifyExtensions.GetItemChangeCount((IReadOnlyList<ItemMsg>)(((AwardNotify)(self)).ShowItem), (itemID));
		}

		private static long GetItemChangeCount(IReadOnlyList<ItemMsg> items, int itemID)
		{
			switch ((items == null) ? 0 : 1)
			{
			default:
				return ExprUtility.Multiply((-1691519837), (0));
			case 1:
			{
				using (IEnumerator<ItemMsg> enumerator = items.GetEnumerator())
				{
					ItemMsg current = default;
					while (true)
					{
						IL_007a:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0052;
							case 1:
								return ((ItemMsg)(current)).ChangeCount;
							}
							current = enumerator.Current;
							if (((ItemMsg)(current)).Id == itemID)
							{
								num = 1;
								continue;
							}
							goto IL_007a;
							continue;
							end_IL_0052:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (long)(0), 
				};
			}
			}
		}

		public static ItemChessCardMsg GetItemChessCard(this AwardNotify self, int reflectionCardInstanceID)
		{
						goto __obf_state_9_default;
			__obf_state_9_default:
				{
					ItemChessCardMsg itemChessCardMsg = AwardNotifyExtensions.GetChessCard((IReadOnlyCollection<ItemMsg>)(((AwardNotify)(self)).AwardItem), (reflectionCardInstanceID));
					if (itemChessCardMsg == null)
					{
						goto __obf_state_9_1;
					}
					return itemChessCardMsg;
				}
			__obf_state_9_1:
				{
					ItemChessCardMsg itemChessCardMsg = AwardNotifyExtensions.GetChessCard((IReadOnlyCollection<ItemMsg>)(((AwardNotify)(self)).MailItem), (reflectionCardInstanceID));
					if (itemChessCardMsg != null)
					{
						return itemChessCardMsg;
					}
					goto __obf_state_9_0;
				}
			__obf_state_9_0:
				return AwardNotifyExtensions.GetChessCard((IReadOnlyCollection<ItemMsg>)(((AwardNotify)(self)).ShowItem), (reflectionCardInstanceID));


		}

		private static ItemChessCardMsg GetChessCard(IReadOnlyCollection<ItemMsg> items, int reflectionCardInstanceID)
		{
			if (items != null)
			{
				switch (0)
				{
				default:
				{
					using (IEnumerator<ItemMsg> enumerator = items.GetEnumerator())
					{
						ItemMsg current = default;
						while (true)
						{
							IL_0054:
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0032;
									}
									num = 2;
									continue;
								case 0:
									return ((ItemMsg)(current)).ChessCard;
								case 1:
									if (((ItemChessCardMsg)(((ItemMsg)(current)).ChessCard)).InstanceId == reflectionCardInstanceID)
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((ItemMsg)(current)).ChessCard != null)
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_0054;
								continue;
								end_IL_0032:
								break;
							}
							break;
						}
					}
					return null;
				}
				}
			}
			return null;
		}
	}
}
