namespace VGame.Function
{
	[FriendOf(typeof(FunctionUnlockComponent))]
	public static class FunctionUnlockComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_FunctionUnlockComponent_ResetSystem : ResetSystem<FunctionUnlockComponent>
		{
			protected override void Reset(FunctionUnlockComponent self)
			{
				FunctionUnlockComponentSystem.Reset((FunctionUnlockComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshFromServerAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FunctionUnlockComponent self;

			private Scene <scene>5__2;

			private NetworkComponent <network>5__3;

			private List<int> <gatedSysIds>5__4;

			private int <begin>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_015a;
					}
					int num2 = 1;
					ref <RefreshFromServerAsync>d__5 reference3 = default;
					Scene scene = default;
					ref <RefreshFromServerAsync>d__5 reference = default;
					object obj = default;
					while (true)
					{
						ref <RefreshFromServerAsync>d__5 reference2;
						object obj2;
						switch (num2)
						{
						case 3:
							_refreshingFromServer = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 2:
							reference2 = ref reference3;
							obj2 = null;
							goto IL_0149;
						default:
							if (self == null)
							{
								goto end_IL_002d;
							}
							num2 = 6;
							continue;
						case 5:
							reference2 = ref reference3;
							obj2 = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_0149;
						case 0:
						{
							<scene>5__2 = SceneUtil.FirstClientScene();
							Scene scene2 = <scene>5__2;
							if (scene2 == null)
							{
								scene = scene2;
								reference3 = ref this;
								num2 = 2;
							}
							else
							{
								scene = scene2;
								reference3 = ref this;
								num2 = 5;
							}
							continue;
						}
						case 6:
							if (((Entity)(self)).IsDisposed || _refreshingFromServer)
							{
								goto end_IL_002d;
							}
							num2 = 0;
							continue;
						case 4:
							{
								reference.<network>5__3 = (NetworkComponent)obj;
								if (<network>5__3 != null)
								{
									num2 = 3;
									continue;
								}
								goto end_IL_002d;
							}
							IL_0149:
							obj = obj2;
							reference = ref reference2;
							num2 = 4;
							continue;
						}
						goto IL_015a;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_015a:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							<gatedSysIds>5__4 = new List<int>();
							List<CSystemUnlockConf>.Enumerator enumerator = ((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).DataList.GetEnumerator();
							try
							{
								CSystemUnlockConf current = default;
								while (true)
								{
									IL_01d9:
									num2 = 4;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (!((FunctionUnlockComponent)(self)).IsSystemUnlocked((ESystemType)((int)((CSystemUnlockConf)(current)).Type)))
											{
												num2 = 3;
												continue;
											}
											break;
										case 2:
											if (((CSystemUnlockConf)(current)).TaskList.Count != 0)
											{
												num2 = 1;
												continue;
											}
											break;
										case 4:
											if (!enumerator.MoveNext())
											{
												goto end_IL_01b9;
											}
											num2 = 0;
											continue;
										case 3:
											<gatedSysIds>5__4.Add((int)((CSystemUnlockConf)(current)).Type);
											break;
										default:
											current = enumerator.Current;
											if (((CSystemUnlockConf)(current)).TaskList != null)
											{
												num2 = 2;
												continue;
											}
											break;
										}
										goto IL_01d9;
										continue;
										end_IL_01b9:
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
									default:
										if (num < 0)
										{
											goto IL_02c3;
										}
										break;
									case 1:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_02c3:
									num2 = 1;
								}
							}
							num2 = 1;
						}
						else
						{
							num2 = 12;
						}
						int num3 = default;
						ETTask<NetworkResult<ZoneGetSystemInfoResp>> eTTask = default;
						ZoneGetSystemInfoReq zoneGetSystemInfoReq = default;
						int num4 = default;
						NetworkResult<ZoneGetSystemInfoResp> networkResult = default;
						EventDispatcherComponent eventDispatcherComponent2 = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								num3 = <gatedSysIds>5__4.Count;
								goto IL_03c6;
							case 16:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGetSystemInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 7:
								((RepeatedField<int>)(((ZoneGetSystemInfoReq)(zoneGetSystemInfoReq)).SysId)).Add((<gatedSysIds>5__4[num4]));
								num4 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_04a5;
							case 10:
								networkResult = ((ETTask<NetworkResult<ZoneGetSystemInfoResp>>)(eTTask)).GetResult();
								if (((NetworkResult<ZoneGetSystemInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
								{
									num2 = 11;
									continue;
								}
								goto IL_0617;
							case 14:
								num3 = ExprUtility.Add((<begin>5__5), (16));
								if (num3 > <gatedSysIds>5__4.Count)
								{
									num2 = 8;
									continue;
								}
								goto IL_03c6;
							case 3:
								num2 = ((<begin>5__5 < <gatedSysIds>5__4.Count) ? 14 : 15);
								continue;
							case 4:
								Log.Error((string)("[FunctionUnlock] 拉取系统解锁状态失败"));
								break;
							case 5:
								((FunctionUnlockComponent)(self)).SyncAndEnqueuePending((IList<PlayerSystemStatusInfoMsg>)(((ZoneGetSystemInfoResp)(((NetworkResult<ZoneGetSystemInfoResp>*)((nint)(&networkResult)))->Data)).SystemInfoList));
								<begin>5__5 = ExprUtility.Add((<begin>5__5), (16));
								goto IL_03d2;
							case 0:
								zoneGetSystemInfoReq = new ZoneGetSystemInfoReq();
								num4 = <begin>5__5;
								goto IL_04a5;
							case 2:
								num2 = ((num4 < num3) ? 7 : 9);
								continue;
							case 18:
								((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((default));
								goto case 6;
							case 6:
								num2 = 17;
								continue;
							case 12:
								eTTask = (ETTask<NetworkResult<ZoneGetSystemInfoResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_041a;
							case 9:
								eTTask = ((ETTask<NetworkResult<ZoneGetSystemInfoResp>>)(((NetworkComponent)(<network>5__3)).SendAsync<ZoneGetSystemInfoResp>(((uint)(51384340)), (IMsg)(zoneGetSystemInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneGetSystemInfoResp>>)(eTTask)).IsCompleted)
								{
									num2 = 16;
									continue;
								}
								goto IL_041a;
							default:
								if (<gatedSysIds>5__4.Count == 0)
								{
									break;
								}
								num2 = 13;
								continue;
							case 11:
								if (((NetworkResult<ZoneGetSystemInfoResp>*)((nint)(&networkResult)))->Data != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0617;
							case 13:
								<begin>5__5 = 0;
								goto IL_03d2;
							case 15:
							{
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(<scene>5__2)).GetComponent<EventDispatcherComponent>();
								if (eventDispatcherComponent == null)
								{
									eventDispatcherComponent2 = eventDispatcherComponent;
									num2 = 6;
								}
								else
								{
									eventDispatcherComponent2 = eventDispatcherComponent;
									num2 = 18;
								}
								continue;
							}
							case 17:
								{
									<gatedSysIds>5__4 = null;
									break;
								}
								IL_03c6:
								num2 = 0;
								continue;
								IL_041a:
								num2 = 10;
								continue;
								IL_0617:
								num2 = 4;
								continue;
								IL_03d2:
								num2 = 3;
								continue;
								IL_04a5:
								num2 = 2;
								continue;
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
								_refreshingFromServer = (byte)(0) != 0;
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<scene>5__2 = null;
					<network>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				<network>5__3 = null;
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

		private static bool _refreshingFromServer;

		[EntitySystem]
		private static void Reset(this FunctionUnlockComponent self)
		{
			int num = 2;
			Dictionary<int, FunctionUnlockRecord> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					dictionary.Clear();
					return;
				}
				Dictionary<int, FunctionUnlockRecord> records = self.Records;
				if (records == null)
				{
					dictionary = records;
					num = 0;
				}
				else
				{
					dictionary = records;
					num = 1;
				}
			}
		}

		public static void SyncAndEnqueuePending(this FunctionUnlockComponent self, IList<PlayerSystemStatusInfoMsg> list)
		{
			if (list == null)
			{
				return;
			}
			int num = 0;
			FunctionUnlockRecord value = default;
			PlayerSystemStatusInfoMsg current = default;
			ESystemType eSystemType = default;
			int num4 = default;
			List<ESystemType> list4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (list.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					List<ESystemType> list2 = null;
					using (IEnumerator<PlayerSystemStatusInfoMsg> enumerator = list.GetEnumerator())
					{
						while (true)
						{
							IL_0159:
							num = 7;
							while (true)
							{
								List<ESystemType> list3;
								int num2;
								switch (num)
								{
								case 5:
									list3 = (list2 = new List<ESystemType>());
									goto IL_01f8;
								case 8:
									num2 = (value.IsUnlock ? 1 : 0);
									goto IL_01dc;
								default:
									current = enumerator.Current;
									eSystemType = (ESystemType)((PlayerSystemStatusInfoMsg)(current)).SysId;
									num = (self.Records.TryGetValue(((PlayerSystemStatusInfoMsg)(current)).SysId, out value) ? 8 : 6);
									continue;
								case 7:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0051;
									}
									num = 4;
									continue;
								case 1:
								{
									int num3 = num4;
									FunctionUnlockRecord functionUnlockRecord = FunctionUnlockComponentSystem.GetOrCreateRecord((FunctionUnlockComponent)(self), (ESystemType)((int)eSystemType));
									functionUnlockRecord.IsOpen = (uint)((PlayerSystemStatusInfoMsg)(current)).IsOpen > (uint)(0);
									functionUnlockRecord.IsUnlock = (uint)((PlayerSystemStatusInfoMsg)(current)).IsUnlock > (uint)ExprUtility.Multiply((-1691519837), (0));
									if (num3 == 0)
									{
										num = 2;
										continue;
									}
									break;
								}
								case 6:
									num2 = 0;
									goto IL_01dc;
								case 3:
									list4.Add(eSystemType);
									Log.LogInfo((string)("[FunctionUnlock] 新解锁登记待展示: system={0}"), (ESystemType)((int)eSystemType));
									break;
								case 9:
									list3 = list2;
									if (list3 == null)
									{
										list4 = list3;
										num = 5;
										continue;
									}
									goto IL_01f8;
								case 2:
									if (((PlayerSystemStatusInfoMsg)(current)).IsUnlock != 0)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									{
										if (((PlayerSystemStatusInfoMsg)(current)).IsOpen != 0)
										{
											num = 9;
											continue;
										}
										break;
									}
									IL_01f8:
									list4 = list3;
									num = 3;
									continue;
									IL_01dc:
									num4 = num2;
									num = 1;
									continue;
								}
								goto IL_0159;
								continue;
								end_IL_0051:
								break;
							}
							break;
						}
					}
					if (list2 != null)
					{
						switch (0)
						{
						}
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = SceneUtil.FirstClientScene();
						Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
						{
							Type = (EGuideTriggerType)6,
							Args = GuideTriggerArgs.ForFunctionUnlock((List<ESystemType>)(list2))
						};
						TraceRt.ViewEnter((344000325));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
						TraceRt.ViewExit();
					}
					return;
				}
				}
				num = 1;
			}
		}

		public static void SyncFromLogin(this FunctionUnlockComponent self, RoleLoginSystemInfoMsg info)
		{
			int num;
			if (info != null)
			{
				num = 2;
				goto IL_0009;
			}
			object obj = null;
			goto IL_004c;
			IL_0009:
			object obj2 = default;
			ESystemType eSystemType = default;
			List<ESystemType> list3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (obj2 != null)
					{
						goto IL_0027;
					}
					return;
				case 1:
				{
					List<ESystemType> list = null;
					using (IEnumerator<PlayerSystemStatusInfoMsg> enumerator = ((RoleLoginSystemInfoMsg)(info)).SystemInfoList.GetEnumerator())
					{
						while (true)
						{
							IL_011d:
							num = 2;
							while (true)
							{
								List<ESystemType> list2;
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0076;
									}
									num = 4;
									continue;
								default:
								{
									PlayerSystemStatusInfoMsg current = enumerator.Current;
									eSystemType = (ESystemType)((PlayerSystemStatusInfoMsg)(current)).SysId;
									((PlayerSystemStatusInfoMsg)(current)).Status;
									FunctionUnlockRecord functionUnlockRecord = FunctionUnlockComponentSystem.GetOrCreateRecord((FunctionUnlockComponent)(self), (ESystemType)((int)eSystemType));
									functionUnlockRecord.IsOpen = (uint)((PlayerSystemStatusInfoMsg)(current)).IsOpen > (uint)(0);
									functionUnlockRecord.IsUnlock = (uint)((PlayerSystemStatusInfoMsg)(current)).IsUnlock > (uint)(0);
									if (functionUnlockRecord.IsUnlock)
									{
										num = 3;
										continue;
									}
									break;
								}
								case 0:
									list3.Add(eSystemType);
									break;
								case 3:
									((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)((int)eSystemType));
									list2 = list;
									if (list2 == null)
									{
										list3 = list2;
										num = 1;
										continue;
									}
									goto IL_0183;
								case 1:
									{
										list2 = (list = new List<ESystemType>());
										goto IL_0183;
									}
									IL_0183:
									list3 = list2;
									num = 0;
									continue;
								}
								goto IL_011d;
								continue;
								end_IL_0076:
								break;
							}
							break;
						}
					}
					if (list != null)
					{
						switch (0)
						{
						}
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = SceneUtil.FirstClientScene();
						Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
						{
							Type = (EGuideTriggerType)6,
							Args = GuideTriggerArgs.ForFunctionUnlock((List<ESystemType>)(list))
						};
						TraceRt.ViewEnter((ExprUtility.Add((-1702532170), (1785529783))));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
						TraceRt.ViewExit();
					}
					return;
				}
				}
				break;
				IL_0027:
				num = 1;
			}
			obj = ((RoleLoginSystemInfoMsg)(info)).SystemInfoList;
			goto IL_004c;
			IL_004c:
			obj2 = obj;
			num = 0;
			goto IL_0009;
		}

		public static bool IsSystemUnlocked(this FunctionUnlockComponent self, ESystemType systemType)
		{
			int num = 2;
			FunctionUnlockRecord value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return value.IsUnlock;
				}
				num = ((!self.Records.TryGetValue((int)systemType, out value)) ? 0 : 1);
			}
		}

		[AsyncStateMachine(typeof(<RefreshFromServerAsync>d__5))]
		public unsafe static ETTask RefreshFromServerAsync(this FunctionUnlockComponent self)
		{
			<RefreshFromServerAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FunctionUnlockComponentSystem.<RefreshFromServerAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static FunctionUnlockRecord GetOrCreateRecord(this FunctionUnlockComponent self, ESystemType systemType)
		{
			int key = default;
			FunctionUnlockRecord value = default;
						goto __obf_state_99_default;
			__obf_state_99_default:
				key = (int)systemType;
				if (!self.Records.TryGetValue(key, out value))
				{
					goto __obf_state_99_1;
				}
				goto IL_004b;
			__obf_state_99_1:
				value = (self.Records[key] = new FunctionUnlockRecord());
				goto IL_004b;
			__obf_state_99_2:
				{
					value.SystemType = systemType;
					return value;
				}
			IL_004b:
				goto __obf_state_99_2;


		}

		public static FunctionUnlockComponent FunctionUnlockComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<FunctionUnlockComponent>();
		}
	}
}
