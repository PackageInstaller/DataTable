namespace VGame.YIUI
{
	public static class ItemRewardHelper
	{
		private static bool ShouldShowAwardNotify(CItemConf itemConf)
		{
			int num = ((itemConf == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
				{
					EItemType eItemType = ((CItemConf)(itemConf)).Type;
					switch (eItemType - (1))
					{
					case EItemType.NONE:
					case EItemType.COLLECTION_NOSHOW:
						num = 1;
						break;
					default:
						num = 3;
						break;
					}
					break;
				}
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static bool ShowAwardNotifyUI(IEnumerable<ItemMsg> itemNotifyList, string title = null)
		{
			switch ((itemNotifyList == null) ? 1 : 0)
			{
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 0:
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				bool flag = (byte)(0) != 0;
				bool flag2 = (byte)(0) != 0;
				int num;
				using (IEnumerator<ItemMsg> enumerator = itemNotifyList.GetEnumerator())
				{
					ItemMsg current = default;
					int num2 = default;
					bool flag3 = default;
					CItemConf cItemConf = default;
					while (true)
					{
						IL_0259:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 7:
								if (((ItemMsg)(current)).BagType != 0)
								{
									goto IL_0152;
								}
								goto IL_021b;
							case 1:
								flag = (byte)(1) != 0;
								num2 = (int)((ItemMsg)(current)).ChangeCount;
								if (!dictionary.TryAdd(((ItemMsg)(current)).Id, num2))
								{
									num = 10;
									continue;
								}
								break;
							case 2:
								flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								if (((ItemMsg)(current)).BagType != (1))
								{
									num = 7;
									continue;
								}
								goto IL_021b;
							case 4:
								flag2 = (byte)(1) != 0;
								break;
							case 5:
								flag3 = (byte)(1) != 0;
								goto IL_0152;
							case 0:
								if (((ItemMsg)(current)).ChangeCount > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 2;
									continue;
								}
								break;
							case 8:
								cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemMsg)(current)).Id));
								if (cItemConf != null)
								{
									num = 9;
									continue;
								}
								goto IL_0152;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 9:
								if (ItemRewardHelper.ShouldShowAwardNotify((CItemConf)(cItemConf)))
								{
									num = 5;
									continue;
								}
								goto IL_0152;
							case 10:
								dictionary[((ItemMsg)(current)).Id] += num2;
								break;
							case 3:
								{
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									goto end_IL_0077;
								}
								IL_021b:
								num = 8;
								continue;
								IL_0152:
								num = (flag3 ? 1 : 4);
								continue;
							}
							goto IL_0259;
							continue;
							end_IL_0077:
							break;
						}
						break;
					}
				}
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 7:
						return (byte)(0) != 0;
					case 5:
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("ReceiveRewardTipsPanel"), (Dictionary<int, int>)(dictionary), (string)(title), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						goto IL_03ae;
					default:
						num = ((!(((flag ? 1 : 0) == 0) | flag2)) ? 6 : 2);
						break;
					case 6:
						num = ((dictionary.Count > 0) ? 1 : 7);
						break;
					case 1:
						num = ((!string.IsNullOrEmpty(title)) ? 5 : 4);
						break;
					case 2:
						return (byte)(0) != 0;
					case 4:
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("ReceiveRewardTipsPanel"), (Dictionary<int, int>)(dictionary), (EWindowOpenOption)(0)))).Coroutine();
						goto IL_03ae;
					case 3:
						{
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						IL_03ae:
						num = 3;
						break;
					}
				}
			}
			}
		}
	}
}
