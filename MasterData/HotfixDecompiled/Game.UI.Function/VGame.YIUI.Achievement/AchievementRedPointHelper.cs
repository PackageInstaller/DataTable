namespace VGame.YIUI.Achievement
{
	public static class AchievementRedPointHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshFromServer>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int serial;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask<NetworkResult<ZoneAchievementInfoResp>> eTTask = default;
					NetworkResult<ZoneAchievementInfoResp> networkResult = default;
					NetworkComponent networkComponent = default;
					object obj2 = default;
					Scene scene = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							networkResult = ((ETTask<NetworkResult<ZoneAchievementInfoResp>>)(eTTask)).GetResult();
							if (serial == _refreshSerial && YIUIComponent.ClientScene != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneAchievementInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0136;
						case 7:
							if (((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 2;
								continue;
							}
							goto IL_015e;
						case 2:
							if (((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_015e;
						case 6:
							eTTask = ((ETTask<NetworkResult<ZoneAchievementInfoResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneAchievementInfoResp>(((uint)51412993), (IMsg)(new ZoneAchievementInfoReq()), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAchievementInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0136;
						case 8:
							networkComponent = (NetworkComponent)obj2;
							if (networkComponent != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 4:
							obj = null;
							goto IL_0224;
						case 0:
							Log.Info((string)("[成就红点] 拉取成就数据失败，收集和成就入口红点保持原值"));
							break;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 4;
							}
							else
							{
								scene = clientScene;
								num2 = 11;
							}
							continue;
						}
						case 11:
							obj = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_0224;
						case 9:
							{
								AchievementRedPointHelper.ApplyServerList((IList<ZoneAchievementInfo>)(((ZoneAchievementInfoResp)(((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->Data)).AchieveList), (((ZoneAchievementInfoResp)(((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->Data)).ProgressAwardMaxId));
								RedDotHelper.SyncAchievementRedDotSuppress();
								break;
							}
							IL_015e:
							num2 = 0;
							continue;
							IL_0224:
							obj2 = obj;
							num2 = 8;
							continue;
							IL_0136:
							num2 = 10;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static int _refreshSerial;

		public static int GetRedDotKeyByShowType(EShowType showType)
		{
			return AchievementCategoryProvider.GetRedDotKey((EShowType)((int)showType));
		}

		public static void RefreshRedPoint(int intRedDotKeyType, List<AchievementItemData> achievementItemDatas)
		{
			int num = 4;
			int num3 = default;
			AchievementItemData achievementItemData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_004b;
				case 0:
					achievementItemData = achievementItemDatas[num3];
					if (achievementItemData.Status == (AchievementItemStatus)(1))
					{
						num = 1;
						break;
					}
					goto IL_00e9;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e9;
				case 1:
					if (AchievementItemData.HasClaimableReward((achievementItemData.AchievementID)))
					{
						num = 3;
						break;
					}
					goto IL_00e9;
				default:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004b;
				case 5:
					num = ((num3 < achievementItemDatas.Count) ? 0 : 2);
					break;
				case 2:
					{
						RedDotHelper.SetCount((intRedDotKeyType), (num2));
						return;
					}
					IL_004b:
					num = 5;
					break;
					IL_00e9:
					num = 6;
					break;
				}
			}
		}

		public static void RequestRefresh()
		{
			((ETTask)(AchievementRedPointHelper.RefreshFromServer((_refreshSerial += 1)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshFromServer>d__4))]
		private unsafe static ETTask RefreshFromServer(int serial)
		{
			<RefreshFromServer>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.serial = serial;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ApplyServerList(IList<ZoneAchievementInfo> achieveList, int progressAwardMaxId)
		{
			int num = 3;
			int num4 = default;
			Dictionary<int, int> dictionary = default;
			int num3 = default;
			int num2 = default;
			CAchievement cAchievement = default;
			ZoneAchievementInfo zoneAchievementInfo = default;
			List<CAchievementCategory> list = default;
			int num5 = default;
			EnumAchievementProgressStateType enumAchievementProgressStateType = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num4 = 0;
					goto IL_028c;
				case 5:
					if (dictionary.ContainsKey(num3))
					{
						num = 10;
						break;
					}
					goto IL_0330;
				case 10:
				{
					Dictionary<int, int> dictionary2 = dictionary;
					int key = num3;
					int num6 = dictionary2[key];
					dictionary2[key] = ExprUtility.Add((num6), (1));
					goto IL_0330;
				}
				case 2:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_028c;
				case 8:
					num2 = 0;
					if (achieveList != null)
					{
						num = 6;
						break;
					}
					goto IL_0280;
				case 4:
					num3 = AchievementCategoryProvider.GetRedDotKey((EShowType)((int)((CAchievement)(cAchievement)).ShowType));
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_0330;
				case 0:
					if (AchievementItemData.HasClaimableReward((((ZoneAchievementInfo)(zoneAchievementInfo)).AchieveId)))
					{
						num = 4;
						break;
					}
					goto IL_0330;
				case 9:
					dictionary[(int)((CAchievementCategory)(list[num5])).RedDotKey] = 0;
					num5 += 1;
					goto IL_0324;
				case 1:
					if (enumAchievementProgressStateType == (EnumAchievementProgressStateType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0330;
				case 13:
					cAchievement = ((TbAchievement)(((Tables)(CfgManager.tables)).TbAchievement)).GetOrDefault((((ZoneAchievementInfo)(zoneAchievementInfo)).AchieveId));
					if (cAchievement != null)
					{
						num = 0;
						break;
					}
					goto IL_0330;
				case 16:
					zoneAchievementInfo = achieveList[num4];
					if (zoneAchievementInfo != null)
					{
						num = 7;
						break;
					}
					goto IL_0330;
				case 15:
					num = ((num5 < list.Count) ? 9 : 8);
					break;
				default:
					list = ((TbAchievementCategory)(((Tables)(CfgManager.tables)).TbAchievementCategory)).DataList;
					dictionary = new Dictionary<int, int>();
					num5 = 0;
					goto IL_0324;
				case 7:
					enumAchievementProgressStateType = (EnumAchievementProgressStateType)((ZoneAchievementInfo)(zoneAchievementInfo)).State;
					if (enumAchievementProgressStateType != (EnumAchievementProgressStateType)(1))
					{
						num = 12;
						break;
					}
					goto IL_0107;
				case 12:
					if (enumAchievementProgressStateType == (EnumAchievementProgressStateType)2)
					{
						goto IL_0107;
					}
					goto IL_023d;
				case 17:
					if (num4 < achieveList.Count)
					{
						num = 16;
						break;
					}
					goto IL_0280;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_023d;
				case 11:
					{
						Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03b3:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0369;
										}
										num = 0;
										continue;
									}
									KeyValuePair<int, int> current = enumerator.Current;
									RedDotHelper.SetCount((current.Key), (current.Value));
									goto IL_03b3;
									continue;
									end_IL_0369:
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
						}
						AchievementRedPointHelper.RefreshOverviewRedPoint((num2), (progressAwardMaxId));
						return;
					}
					IL_0330:
					num = 2;
					break;
					IL_023d:
					num = 1;
					break;
					IL_0107:
					num = 14;
					break;
					IL_0280:
					num = 11;
					break;
					IL_0324:
					num = 15;
					break;
					IL_028c:
					num = 17;
					break;
				}
			}
		}

		public static void RefreshOverviewRedPoint(int obtainedCount, int progressAwardMaxId)
		{
			int num = 3;
			CAchievementProgress cAchievementProgress = default;
			int num5 = default;
			int num6 = default;
			int num8 = default;
			TbAchievementProgress tbAchievementProgress = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				int num4;
				int num7;
				int num9;
				switch (num)
				{
				case 11:
					obj2 = null;
					goto IL_019c;
				case 0:
					num4 = 0;
					goto IL_01a9;
				case 5:
					cAchievementProgress = ((TbAchievementProgress)(((Tables)(CfgManager.tables)).TbAchievementProgress)).GetOrDefault((num5));
					num = ((cAchievementProgress != null) ? 2 : 0);
					break;
				case 4:
				{
					bool flag = (byte)num6 != 0;
					int num10 = 3;
					if (!flag)
					{
						num8 = num10;
						num = 6;
					}
					else
					{
						num8 = num10;
						num = 1;
					}
					break;
				}
				case 1:
					num7 = num8;
					num9 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01d0;
				default:
				{
					TbAchievementProgress tbAchievementProgress2 = ((Tables)(CfgManager.tables)).TbAchievementProgress;
					if (tbAchievementProgress2 == null)
					{
						tbAchievementProgress = tbAchievementProgress2;
						num = 11;
					}
					else
					{
						tbAchievementProgress = tbAchievementProgress2;
						num = 9;
					}
					break;
				}
				case 9:
					obj2 = ((TbAchievementProgress)(tbAchievementProgress)).DataList;
					goto IL_019c;
				case 6:
					num7 = num8;
					num9 = 0;
					goto IL_01d0;
				case 8:
					RedDotHelper.SetCount((ERedDot)(3), (0));
					return;
				case 10:
					num5 = AchievementRedPointHelper.NextUnclaimedProgress((List<CAchievementProgress>)(obj), (progressAwardMaxId));
					num = ((num5 < 0) ? 8 : 5);
					break;
				case 2:
					num4 = ((((obtainedCount < ((CAchievementProgress)(cAchievementProgress)).Progress) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01a9;
				case 7:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_01a9:
					num6 = num4;
					num = 4;
					break;
					IL_019c:
					obj = obj2;
					num = 10;
					break;
					IL_01d0:
					num3 = num9;
					num2 = num7;
					num = 7;
					break;
				}
			}
		}

		private static int NextUnclaimedProgress(List<CAchievementProgress> numbers, int claimedProgress)
		{
			if (numbers != null)
			{
				int num = 4;
				int num3 = default;
				bool flag = default;
				int num2 = default;
				int num4 = default;
				int num5 = default;
				int num6 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						num3 = 2147483647;
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						num2 = 0;
						goto IL_0179;
					case 2:
						if (((CAchievementProgress)(numbers[num4])).Progress < num5)
						{
							num = 5;
							continue;
						}
						goto IL_0094;
					case 3:
						num2 += 1;
						goto IL_0179;
					case 9:
						num4 = ExprUtility.Add((num4), (1));
						goto IL_022c;
					case 1:
						num = ((num4 >= numbers.Count) ? 6 : 2);
						continue;
					case 0:
						num5 = 2147483647;
						num4 = 0;
						goto IL_022c;
					case 10:
						num3 = num6;
						flag = (byte)(1) != 0;
						goto IL_00dc;
					case 5:
						num5 = ((CAchievementProgress)(numbers[num4])).Progress;
						goto IL_0094;
					case 8:
						if (num6 < num3)
						{
							num = 10;
							continue;
						}
						goto IL_00dc;
					case 11:
						num6 = ((CAchievementProgress)(numbers[num2])).Progress;
						if (num6 > claimedProgress)
						{
							num = 8;
							continue;
						}
						goto IL_00dc;
					case 6:
						if (num5 == 2147483647)
						{
							return -1;
						}
						return num5;
					case 12:
						{
							if (num2 < numbers.Count)
							{
								num = 11;
								continue;
							}
							if (!flag)
							{
								return -1;
							}
							return num3;
						}
						IL_0094:
						num = 9;
						continue;
						IL_022c:
						num = 1;
						continue;
						IL_0179:
						num = 12;
						continue;
						IL_00dc:
						num = 3;
						continue;
					}
					if (numbers.Count == 0)
					{
						break;
					}
					num = ((claimedProgress == 0) ? 0 : 7);
				}
			}
			return -1;
		}
	}
}
