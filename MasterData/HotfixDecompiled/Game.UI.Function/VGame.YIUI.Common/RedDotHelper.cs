namespace VGame.YIUI.Common
{
	public static class RedDotHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClearRedDot>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<ERedDot> clearKeys;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					List<ZoneCultivateRedPointClearItem> list = default;
					int num2;
					if (num != 0)
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								goto IL_0073;
							case 3:
								goto IL_0080;
							case 1:
								goto end_IL_002d;
							}
							if (num != (1))
							{
								num2 = 0;
								continue;
							}
							goto IL_01d9;
							IL_0080:
							if (clearKeys.Count > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0214;
							IL_0073:
							if (clearKeys != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0214;
							continue;
							end_IL_002d:
							break;
						}
						list = new List<ZoneCultivateRedPointClearItem>();
						List<ERedDot>.Enumerator enumerator = clearKeys.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012d:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										goto end_IL_00ce;
									}
									ERedDot current = enumerator.Current;
									RedDotHelper.SetCount((ERedDot)((int)current), (0));
									List<ZoneCultivateRedPointClearItem> list2 = list;
									ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
									((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = ((int)current);
									list2.Add(zoneCultivateRedPointClearItem);
									goto IL_012d;
									continue;
									end_IL_00ce:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 3;
					}
					else
					{
						num2 = 6;
					}
					goto IL_0197;
					IL_01d9:
					num2 = 5;
					goto IL_0197;
					IL_0197:
					ETTask eTTask = default;
					ETTask<NetworkResult<ZoneCultivateRedPointClearResp>> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01d0;
						case 6:
							eTTask2 = (ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_035e;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d0;
						default:
						{
							ZoneCultivateRedPointClearReq zoneCultivateRedPointClearReq = new ZoneCultivateRedPointClearReq();
							((RepeatedField<ZoneCultivateRedPointClearItem>)(((ZoneCultivateRedPointClearReq)(zoneCultivateRedPointClearReq)).RedPointClearList)).Add((IEnumerable<ZoneCultivateRedPointClearItem>)(list));
							ZoneCultivateRedPointClearReq zoneCultivateRedPointClearReq2 = zoneCultivateRedPointClearReq;
							eTTask2 = ((ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateRedPointClearResp>(((uint)ExprUtility.Multiply((890099379), (-1560253357))), (IMsg)(zoneCultivateRedPointClearReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_035e;
						}
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
						{
							NetworkResult<ZoneCultivateRedPointClearResp> networkResult = ((ETTask<NetworkResult<ZoneCultivateRedPointClearResp>>)(eTTask2)).GetResult();
							if (!((NetworkResult<ZoneCultivateRedPointClearResp>*)((nint)(&networkResult)))->IsSuccess)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						case 1:
							Log.Error((string)("ZoneCultivateRedPointClearResp failed"));
							break;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0197;
							}
							IL_01d0:
							num2 = 8;
							continue;
							IL_035e:
							num2 = 7;
							continue;
						}
						goto IL_0214;
						continue;
						end_IL_0197:
						break;
					}
					goto end_IL_0024;
					IL_0214:
					num2 = 2;
					goto IL_0197;
					end_IL_0024:;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private static readonly Dictionary<int, ESystemType> RedDotUnlockGate = new Dictionary<int, ESystemType> { 
		{
			28,
			(ESystemType)(26)
		} };

		public static void SetCount(int keyType, int count)
		{
			((UIRedDotComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<UIRedDotComponent>())).SetCount((keyType), (count));
		}

		public static void SetCount(ERedDot keyType, int count)
		{
			RedDotHelper.SetCount(((int)keyType), (count));
		}

		public static int FilterBySystemUnlock(int redPointId, int serverCount)
		{
			int num = 7;
			Scene scene = default;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			ESystemType value = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (serverCount <= 0)
					{
						return serverCount;
					}
					num = 3;
					continue;
				case 5:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_00d6;
				case 1:
					return 0;
				case 6:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					if (functionUnlockComponent != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					if (!((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)((int)value)))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					continue;
				}
				case 3:
					if (!RedDotUnlockGate.TryGetValue(redPointId, out value))
					{
						return serverCount;
					}
					num = 0;
					continue;
				case 2:
					{
						obj = null;
						goto IL_00d6;
					}
					IL_00d6:
					obj2 = obj;
					num = 6;
					continue;
				}
				break;
			}
			return serverCount;
		}

		[AsyncStateMachine(typeof(<ClearRedDot>d__4))]
		public unsafe static ETTask ClearRedDot(List<ERedDot> clearKeys)
		{
			<ClearRedDot>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clearKeys = clearKeys;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static int GetCount(int keyType, bool isReal = false)
		{
			return ((UIRedDotComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<UIRedDotComponent>())).GetCount((keyType), ((isReal ? ((byte)1) : ((byte)0))) != 0);
		}

		public static ERedDot SysTypeToRedDotKeyType(ESystemType eSystemType)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (ERedDot)ExprUtility.Add((1343776737), (-1343776723));
				case 2:
					if (eSystemType != (ESystemType)18)
					{
						goto IL_002a;
					}
					return (ERedDot)9;
				case 4:
					num = ((eSystemType == (ESystemType)(12)) ? 0 : 2);
					break;
				default:
					switch (ExprUtility.Subtract(((int)eSystemType), (2)))
					{
					case 2:
					case 3:
					case 5:
						break;
					case 4:
						num = 3;
						goto end_IL_0007;
					case 0:
						num = 6;
						goto end_IL_0007;
					case 1:
						return (ERedDot)13;
					default:
						num = 4;
						goto end_IL_0007;
					case 6:
						return (ERedDot)2;
					}
					goto IL_002a;
				case 6:
					return (ERedDot)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					return (ERedDot)(0x7FE0CA88 ^ 2145438343);
				case 1:
					{
						return (ERedDot)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_002a:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		public static void RefreshBagRecentRedPoint()
		{
			int num = 2;
			BackpackComponent backpackComponent = default;
			ItemData current = default;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					RedDotHelper.SetCount((ERedDot)(16), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				default:
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					if (backpackComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_0071;
				case 3:
					if (((BackpackComponent)(backpackComponent)).GetBagItems() == null)
					{
						goto IL_0071;
					}
					num = 0;
					break;
				case 0:
					{
						List<ItemData>.Enumerator enumerator = ((BackpackComponent)(backpackComponent)).GetBagItems().GetEnumerator();
						try
						{
							while (true)
							{
								IL_0120:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a9;
										}
										num = 6;
										continue;
									case 4:
										if (((ItemData)(current)).Count > 0)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										if (BitwiseOpHelper.IsBitSet((((ItemData)(current)).State), (1)))
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										RedDotHelper.SetCount((ERedDot)(16), (ExprUtility.Xor((-2097817526), (-2097817525))));
										return;
									case 2:
										cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemData)(current)).ItemID));
										if (cItemConf != null)
										{
											num = 5;
											continue;
										}
										break;
									case 5:
										if (BagPanel.ShouldAddToBag((CItemConf)(cItemConf)))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0120;
									continue;
									end_IL_00a9:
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
						RedDotHelper.SetCount((ERedDot)(16), (ExprUtility.Multiply((-1691519837), (0))));
						return;
					}
					IL_0071:
					num = 1;
					break;
				}
			}
		}

		public static void RefreshAllRedDots()
		{
			AssistCardRedPointHelper.RefreshRedPoint();
			RedDotHelper.RefreshBagRecentRedPoint();
			AnnouncementRedPointHelper.EnsureRegistered();
			AnnouncementRedPointHelper.RefreshRedPoint();
			DormRedPointHelper.RefreshEntrance();
			OneShotRedDotHelper.Restore();
			RedDotHelper.RestoreShopBuyRedDot();
			CommissionGuideUtil.RefreshCommissionUnlockRedDot();
			AchievementRedPointHelper.RequestRefresh();
			RedDotHelper.SyncAchievementRedDotSuppress();
			RedDotHelper.SyncFairPVPRedDotSuppress();
		}

		public static void SyncFairPVPRedDotSuppress()
		{
			int num = 11;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj = default;
			Scene scene2 = default;
			Scene scene = default;
			UIRedDotComponent uIRedDotComponent = default;
			bool flag = default;
			int num2 = default;
			RedDotData redDotData = default;
			while (true)
			{
				int num3;
				object obj2;
				switch (num)
				{
				case 3:
					return;
				case 9:
					functionUnlockComponent = (FunctionUnlockComponent)obj;
					num = ((functionUnlockComponent != null) ? 10 : 6);
					break;
				case 10:
					num3 = (((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(23)) ? 1 : 0);
					goto IL_0126;
				case 12:
					obj2 = ((Entity)(scene2)).FunctionUnlockComp();
					goto IL_0119;
				case 0:
					return;
				case 8:
				{
					UIRedDotComponent uIRedDotComponent2 = ((Entity)(scene)).GetComponent<UIRedDotComponent>();
					if (uIRedDotComponent2 == null)
					{
						uIRedDotComponent = uIRedDotComponent2;
						num = 2;
					}
					else
					{
						uIRedDotComponent = uIRedDotComponent2;
						num = 7;
					}
					break;
				}
				case 2:
					return;
				case 6:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0126;
				default:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene2 = clientScene2;
						num = 4;
					}
					else
					{
						scene2 = clientScene2;
						num = 12;
					}
					break;
				}
				case 4:
					obj2 = null;
					goto IL_0119;
				case 1:
				{
					flag = (byte)num2 != 0;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 8;
					}
					break;
				}
				case 7:
				{
					RedDotData redDotData2 = ((UIRedDotComponent)(uIRedDotComponent)).GetData((41));
					if (redDotData2 == null)
					{
						redDotData = redDotData2;
						num = 0;
					}
					else
					{
						redDotData = redDotData2;
						num = 5;
					}
					break;
				}
				case 5:
					{
						((RedDotData)(redDotData)).SetSuppressed(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0126:
					num2 = num3;
					num = 1;
					break;
					IL_0119:
					obj = obj2;
					num = 9;
					break;
				}
			}
		}

		public static void SyncAchievementRedDotSuppress()
		{
			int num = 8;
			UIRedDotComponent uIRedDotComponent2 = default;
			RedDotData redDotData3 = default;
			bool flag = default;
			int num3 = default;
			SystemEntryComponent systemEntryComponent = default;
			bool flag2 = default;
			int num7 = default;
			RedDotData redDotData4 = default;
			FunctionUnlockComponent functionUnlockComponent = default;
			RedDotData redDotData = default;
			int num2 = default;
			while (true)
			{
				int num4;
				int num6;
				RedDotData redDotData5;
				int num5;
				switch (num)
				{
				case 5:
					return;
				case 4:
					num4 = 1;
					goto IL_0191;
				case 2:
				{
					RedDotData redDotData6 = ((UIRedDotComponent)(uIRedDotComponent2)).GetData((2));
					if (redDotData6 == null)
					{
						redDotData3 = redDotData6;
						num = 5;
					}
					else
					{
						redDotData3 = redDotData6;
						num = 9;
					}
					break;
				}
				case 0:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0183;
				case 11:
					flag = (byte)num3 != 0;
					systemEntryComponent = ((Entity)(YIUIComponent.ClientScene)).SystemEntryComp();
					num = ((systemEntryComponent != null) ? 6 : 4);
					break;
				case 12:
				{
					flag2 = (byte)num7 != 0;
					UIRedDotComponent uIRedDotComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<UIRedDotComponent>();
					if (uIRedDotComponent == null)
					{
						uIRedDotComponent2 = uIRedDotComponent;
						num = 10;
					}
					else
					{
						uIRedDotComponent2 = uIRedDotComponent;
						num = 2;
					}
					break;
				}
				case 13:
					redDotData5 = redDotData4;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01f3;
				case 10:
					return;
				default:
					functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
					num = ((functionUnlockComponent == null) ? 0 : 1);
					break;
				case 1:
					num6 = (((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(8)) ? 1 : 0);
					goto IL_0183;
				case 3:
					redDotData5 = redDotData4;
					num5 = (((flag2 ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01f3;
				case 6:
					num4 = ((((SystemEntryComponent)(systemEntryComponent)).GetSystemEntryStatus((ESystemType)(8)) == (ESystemEntryStatus)(0)) ? 1 : 0);
					goto IL_0191;
				case 9:
				{
					RedDotData redDotData2 = redDotData3;
					if (flag)
					{
						redDotData4 = redDotData2;
						num = 3;
					}
					else
					{
						redDotData4 = redDotData2;
						num = 13;
					}
					break;
				}
				case 7:
					{
						((RedDotData)(redDotData)).SetSuppressed((((byte)num2)) != 0);
						return;
					}
					IL_0191:
					num7 = num4;
					num = 12;
					break;
					IL_01f3:
					num2 = num5;
					redDotData = redDotData5;
					num = 7;
					break;
					IL_0183:
					num3 = num6;
					num = 11;
					break;
				}
			}
		}

		private static void RestoreShopBuyRedDot()
		{
			int num = 3;
			Scene scene = default;
			ShopBuyRedDotComponent shopBuyRedDotComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					continue;
				}
				case 4:
					if (((ShopBuyRedDotComponent)(shopBuyRedDotComponent)).IsShowing())
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					shopBuyRedDotComponent = (ShopBuyRedDotComponent)obj2;
					if (shopBuyRedDotComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					obj = null;
					break;
				case 0:
					obj = ((Entity)(scene)).GetComponent<ShopBuyRedDotComponent>();
					break;
				case 1:
					RedDotHelper.SetCount((ERedDot)(23), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
				obj2 = obj;
				num = 5;
			}
		}
	}
}
