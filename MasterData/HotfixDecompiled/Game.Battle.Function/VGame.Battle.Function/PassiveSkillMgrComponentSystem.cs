namespace VGame.Battle.Function
{
	[FriendOf(typeof(PassiveSkillMgrComponent))]
	[FriendOf(typeof(PassiveSkillInstance))]
	[FriendOf(typeof(PassiveSlot))]
	public static class PassiveSkillMgrComponentSystem
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct PassiveSkillEntityComparer : IComparer<PassiveSkillInstance>
		{
			public int Compare(PassiveSkillInstance a, PassiveSkillInstance b)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (((PassiveSkillInstance)(a)).slotType >= ((PassiveSkillInstance)(b)).slotType)
						{
							num = 3;
							break;
						}
						return -1;
					case 3:
						num = ((((PassiveSkillInstance)(a)).slotType > ((PassiveSkillInstance)(b)).slotType) ? 0 : 4);
						break;
					case 6:
						num = ((((PassiveSkillInstance)(a)).priority < ((PassiveSkillInstance)(b)).priority) ? 5 : 2);
						break;
					case 5:
						return ExprUtility.Xor((-2097817526), (-2097817525));
					case 0:
						return 1;
					default:
						if (((PassiveSkillInstance)(a)).priority <= ((PassiveSkillInstance)(b)).priority)
						{
							num = 6;
							break;
						}
						return -1;
					case 4:
						return 0;
					}
				}
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_PassiveSkillMgrComponent_AwakeSystem : AwakeSystem<PassiveSkillMgrComponent>
		{
			protected override void Awake(PassiveSkillMgrComponent self)
			{
				PassiveSkillMgrComponentSystem.Awake((PassiveSkillMgrComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_PassiveSkillMgrComponent_DestroySystem : DestroySystem<PassiveSkillMgrComponent>
		{
			protected override void Destroy(PassiveSkillMgrComponent self)
			{
				PassiveSkillMgrComponentSystem.Destroy((PassiveSkillMgrComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartLoadTask>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PassiveSkillMgrComponent self;

			public int curLoaderID;

			public List<string> list;

			public List<PrefetchPSkillGraphJob> prefetchJobs;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							ALoader aLoader = default;
							int num2;
							if (num != 0)
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									default:
										if (!((Entity)(self)).IsDisposed)
										{
											goto IL_007b;
										}
										goto end_IL_004d;
									case 1:
									{
										aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)(ZString.Format((string)("PassiveSkillLoader{0}"), (curLoaderID))), (((byte)(1))) != 0, (((byte)(0))) != 0);
										List<string>.Enumerator enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0118:
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													case 1:
														if (!enumerator.MoveNext())
														{
															goto end_IL_00e6;
														}
														num2 = 0;
														continue;
													}
													string current = enumerator.Current;
													((ALoader)(aLoader)).AddLoadTask((string)(current));
													goto IL_0118;
													continue;
													end_IL_00e6:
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
										num2 = 4;
										break;
									}
									}
									goto IL_018b;
									IL_007b:
									num2 = 1;
									continue;
									end_IL_004d:
									break;
								}
								break;
							}
							num2 = 5;
							goto IL_018b;
							IL_018b:
							int num3 = default;
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0265;
								case 5:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02a5;
								case 3:
									num2 = ((num3 < prefetchJobs.Count) ? 2 : 6);
									continue;
								case 7:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(PassiveSkillMgrComponentSystem.<StartLoadTask>d__14*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								default:
									eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_02a5;
								case 1:
									((ETTask)(eTTask)).GetResult();
									if (((Entity)(self)).IsDisposed)
									{
										break;
									}
									num2 = 0;
									continue;
								case 2:
									((DeserializeJobBase)(prefetchJobs[num3])).ScheduleParallel();
									num3 += 1;
									goto IL_0265;
								case 6:
									{
										PassiveSkillMgrComponent passiveSkillMgrComponent = self;
										BattleExternalLogic battleExternalLogic = new BattleExternalLogic
										{
											Kind = (EBattleExternalLogicKind)ExprUtility.Add((-253563510), (253563575)),
											Id = curLoaderID
										};
										BattleExternalLogicSystem.Post((Entity)(passiveSkillMgrComponent), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
										break;
									}
									IL_02a5:
									num2 = 1;
									continue;
									IL_0265:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									ListPool<PrefetchPSkillGraphJob>.Release((List<PrefetchPSkillGraphJob>)(prefetchJobs));
									break;
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Awake(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				IEnumerator enumerator = Enum.GetValues(typeof(EPSkillSlotType)).GetEnumerator();
				try
				{
					EPSkillSlotType ePSkillSlotType = default;
					Dictionary<EPSkillSlotType, List<PassiveSlot>> dictionary2 = default;
					int num3 = default;
					List<PassiveSlot> list2 = default;
					while (true)
					{
						IL_0086:
						num = 5;
						while (true)
						{
							Dictionary<EPSkillSlotType, List<PassiveSlot>> dictionary;
							int num2;
							List<PassiveSlot> list;
							switch (num)
							{
							default:
								ePSkillSlotType = (EPSkillSlotType)enumerator.Current;
								if (ePSkillSlotType != EPSkillSlotType.None)
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								if (ePSkillSlotType != (EPSkillSlotType)(4))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								dictionary = dictionary2;
								num2 = num3;
								list = list2;
								TraceRt.WS((128583407));
								goto IL_0125;
							case 5:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								goto end_IL_0065;
							case 1:
								dictionary2[(EPSkillSlotType)num3] = list2;
								break;
							case 2:
								{
									dictionary = self.SlotDic;
									num2 = (int)ePSkillSlotType;
									list = new List<PassiveSlot>();
									if (TraceRt.On)
									{
										list2 = list;
										num3 = num2;
										dictionary2 = dictionary;
										num = 0;
										continue;
									}
									goto IL_0125;
								}
								IL_0125:
								list2 = list;
								num3 = num2;
								dictionary2 = dictionary;
								num = 1;
								continue;
							}
							goto IL_0086;
							continue;
							end_IL_0065:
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
				num = 36;
				EventDispatcherComponent eventDispatcherComponent15 = default;
				EventDispatcherComponent eventDispatcherComponent45 = default;
				EventDispatcherComponent eventDispatcherComponent30 = default;
				EventDispatcherComponent eventDispatcherComponent29 = default;
				EventDispatcherComponent eventDispatcherComponent16 = default;
				EventDispatcherComponent eventDispatcherComponent42 = default;
				EventDispatcherComponent eventDispatcherComponent33 = default;
				EventDispatcherComponent eventDispatcherComponent32 = default;
				EventDispatcherComponent eventDispatcherComponent19 = default;
				EventDispatcherComponent eventDispatcherComponent5 = default;
				EventDispatcherComponent eventDispatcherComponent4 = default;
				EventDispatcherComponent eventDispatcherComponent37 = default;
				EventDispatcherComponent eventDispatcherComponent22 = default;
				EventDispatcherComponent eventDispatcherComponent21 = default;
				EventDispatcherComponent eventDispatcherComponent11 = default;
				EventDispatcherComponent eventDispatcherComponent17 = default;
				EventDispatcherComponent eventDispatcherComponent9 = default;
				EventDispatcherComponent eventDispatcherComponent10 = default;
				ClientSceneManagerComponent clientSceneManagerComponent = default;
				EventDispatcherComponent eventDispatcherComponent26 = default;
				EventDispatcherComponent eventDispatcherComponent6 = default;
				EventDispatcherComponent eventDispatcherComponent27 = default;
				object obj2 = default;
				Scene scene2 = default;
				EventDispatcherComponent eventDispatcherComponent14 = default;
				EventDispatcherComponent eventDispatcherComponent38 = default;
				EventDispatcherComponent eventDispatcherComponent20 = default;
				EventDispatcherComponent eventDispatcherComponent35 = default;
				EventDispatcherComponent eventDispatcherComponent = default;
				EventDispatcherComponent eventDispatcherComponent13 = default;
				EventDispatcherComponent eventDispatcherComponent3 = default;
				while (true)
				{
					EventDispatcherComponent eventDispatcherComponent39;
					EventDispatcherComponent eventDispatcherComponent18;
					EventDispatcherComponent eventDispatcherComponent40;
					EventDispatcherComponent eventDispatcherComponent23;
					EventDispatcherComponent eventDispatcherComponent7;
					EventDispatcherComponent eventDispatcherComponent25;
					object obj;
					EventDispatcherComponent eventDispatcherComponent28;
					EventDispatcherComponent eventDispatcherComponent31;
					EventDispatcherComponent eventDispatcherComponent24;
					switch (num)
					{
					case 11:
						eventDispatcherComponent39 = eventDispatcherComponent15;
						goto IL_062e;
					case 1:
					{
						EventDispatcherComponent eventDispatcherComponent46 = eventDispatcherComponent45;
						if (eventDispatcherComponent46 == null)
						{
							eventDispatcherComponent30 = eventDispatcherComponent46;
							eventDispatcherComponent29 = eventDispatcherComponent46;
							num = 6;
						}
						else
						{
							eventDispatcherComponent30 = eventDispatcherComponent46;
							eventDispatcherComponent29 = eventDispatcherComponent46;
							num = 13;
						}
						break;
					}
					case 4:
						((EventDispatcherComponent)(eventDispatcherComponent16)).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePoint)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_03af;
					case 0:
					{
						EventDispatcherComponent eventDispatcherComponent44 = eventDispatcherComponent42;
						if (eventDispatcherComponent44 == null)
						{
							eventDispatcherComponent33 = eventDispatcherComponent44;
							eventDispatcherComponent32 = eventDispatcherComponent44;
							num = 15;
						}
						else
						{
							eventDispatcherComponent33 = eventDispatcherComponent44;
							eventDispatcherComponent32 = eventDispatcherComponent44;
							num = 25;
						}
						break;
					}
					case 12:
						eventDispatcherComponent18 = eventDispatcherComponent19;
						goto IL_065c;
					case 35:
						eventDispatcherComponent40 = eventDispatcherComponent5;
						((EventDispatcherComponent)(eventDispatcherComponent4)).RegisterLogicEvent((Action<Evt_RoundScoreChange>)(new Action<Evt_RoundScoreChange>(self.OnPassiveEvent)), (((byte)(0))) != 0);
						goto IL_0742;
					case 34:
					{
						EventDispatcherComponent eventDispatcherComponent36 = eventDispatcherComponent37;
						if (eventDispatcherComponent36 == null)
						{
							eventDispatcherComponent22 = eventDispatcherComponent36;
							eventDispatcherComponent21 = eventDispatcherComponent36;
							num = 9;
						}
						else
						{
							eventDispatcherComponent22 = eventDispatcherComponent36;
							eventDispatcherComponent21 = eventDispatcherComponent36;
							num = 23;
						}
						break;
					}
					case 8:
						return;
					case 30:
						eventDispatcherComponent23 = eventDispatcherComponent11;
						goto IL_0600;
					case 31:
						((EventDispatcherComponent)(eventDispatcherComponent17)).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePoint)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_0402;
					case 33:
					{
						EventDispatcherComponent eventDispatcherComponent8 = eventDispatcherComponent9;
						if (eventDispatcherComponent8 == null)
						{
							eventDispatcherComponent10 = eventDispatcherComponent8;
							eventDispatcherComponent11 = eventDispatcherComponent8;
							num = 30;
						}
						else
						{
							eventDispatcherComponent10 = eventDispatcherComponent8;
							eventDispatcherComponent11 = eventDispatcherComponent8;
							num = 26;
						}
						break;
					}
					case 9:
						eventDispatcherComponent7 = eventDispatcherComponent21;
						goto IL_068a;
					default:
					{
						PSkillChargeDispatcher.EnsureRegistered();
						ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
						if (instance == null)
						{
							clientSceneManagerComponent = instance;
							num = 27;
						}
						else
						{
							clientSceneManagerComponent = instance;
							num = 19;
						}
						break;
					}
					case 14:
						eventDispatcherComponent25 = eventDispatcherComponent26;
						goto IL_06b8;
					case 20:
					{
						EventDispatcherComponent eventDispatcherComponent43 = eventDispatcherComponent6;
						if (eventDispatcherComponent43 == null)
						{
							eventDispatcherComponent27 = eventDispatcherComponent43;
							eventDispatcherComponent26 = eventDispatcherComponent43;
							num = 14;
						}
						else
						{
							eventDispatcherComponent27 = eventDispatcherComponent43;
							eventDispatcherComponent26 = eventDispatcherComponent43;
							num = 16;
						}
						break;
					}
					case 37:
						eventDispatcherComponent16 = (EventDispatcherComponent)obj2;
						eventDispatcherComponent17 = ((Entity)(self)).RootDispatcher();
						if (eventDispatcherComponent16 != null)
						{
							num = 4;
							break;
						}
						goto IL_03af;
					case 24:
						obj = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
						goto IL_05b6;
					case 29:
						if (eventDispatcherComponent17 != eventDispatcherComponent16)
						{
							num = 31;
							break;
						}
						goto IL_0402;
					case 10:
						eventDispatcherComponent39 = eventDispatcherComponent15;
						((EventDispatcherComponent)(eventDispatcherComponent14)).RegisterLogicEvent((Action<Evt_PSkillEvent>)(new Action<Evt_PSkillEvent>(self.OnPassiveEvent)), (((byte)(0))) != 0);
						goto IL_062e;
					case 6:
						eventDispatcherComponent28 = eventDispatcherComponent29;
						goto IL_06e6;
					case 26:
						eventDispatcherComponent23 = eventDispatcherComponent11;
						((EventDispatcherComponent)(eventDispatcherComponent10)).RegisterLogicEvent((Action<Evt_IvokeAllPSkillFinish>)(new Action<Evt_IvokeAllPSkillFinish>(self.OnPassiveEvent)), (((byte)(0))) != 0);
						goto IL_0600;
					case 5:
					{
						EventDispatcherComponent eventDispatcherComponent41 = eventDispatcherComponent38;
						if (eventDispatcherComponent41 == null)
						{
							eventDispatcherComponent20 = eventDispatcherComponent41;
							eventDispatcherComponent19 = eventDispatcherComponent41;
							num = 12;
						}
						else
						{
							eventDispatcherComponent20 = eventDispatcherComponent41;
							eventDispatcherComponent19 = eventDispatcherComponent41;
							num = 32;
						}
						break;
					}
					case 2:
						obj = null;
						goto IL_05b6;
					case 18:
						eventDispatcherComponent40 = eventDispatcherComponent5;
						goto IL_0742;
					case 21:
					{
						EventDispatcherComponent eventDispatcherComponent34 = eventDispatcherComponent35;
						if (eventDispatcherComponent34 == null)
						{
							eventDispatcherComponent = eventDispatcherComponent34;
							num = 8;
						}
						else
						{
							eventDispatcherComponent = eventDispatcherComponent34;
							num = 22;
						}
						break;
					}
					case 27:
						obj = null;
						goto IL_05b6;
					case 25:
						eventDispatcherComponent31 = eventDispatcherComponent32;
						((EventDispatcherComponent)(eventDispatcherComponent33)).RegisterLogicEvent((Action<Evt_TokenActive>)(new Action<Evt_TokenActive>(self.OnPassiveEvent)), (((byte)(0))) != 0);
						goto IL_0714;
					case 15:
						eventDispatcherComponent31 = eventDispatcherComponent32;
						goto IL_0714;
					case 3:
						eventDispatcherComponent24 = eventDispatcherComponent16;
						if (eventDispatcherComponent24 == null)
						{
							eventDispatcherComponent9 = eventDispatcherComponent24;
							num = 7;
							break;
						}
						goto IL_05d2;
					case 13:
						eventDispatcherComponent28 = eventDispatcherComponent29;
						((EventDispatcherComponent)(eventDispatcherComponent30)).RegisterLogicEvent((Action<Evt_OnTokenModify>)(new Action<Evt_OnTokenModify>(self.OnPassiveEvent)), (((byte)(0))) != 0);
						goto IL_06e6;
					case 16:
						eventDispatcherComponent25 = eventDispatcherComponent26;
						((EventDispatcherComponent)(eventDispatcherComponent27)).RegisterLogicEvent((Action<Evt_PreTokenModify>)(new Action<Evt_PreTokenModify>(self.OnPassiveEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_06b8;
					case 7:
						eventDispatcherComponent24 = eventDispatcherComponent17;
						goto IL_05d2;
					case 19:
					{
						Scene scene = ((ClientSceneManagerComponent)(clientSceneManagerComponent)).Get((((Entity)(self)).DomainZone()));
						if (scene == null)
						{
							scene2 = scene;
							num = 2;
						}
						else
						{
							scene2 = scene;
							num = 24;
						}
						break;
					}
					case 23:
						eventDispatcherComponent7 = eventDispatcherComponent21;
						((EventDispatcherComponent)(eventDispatcherComponent22)).RegisterLogicEvent((Action<Evt_ColliderUseToken>)(new Action<Evt_ColliderUseToken>(self.OnPassiveEvent)), (((byte)(0))) != 0);
						goto IL_068a;
					case 32:
						eventDispatcherComponent18 = eventDispatcherComponent19;
						((EventDispatcherComponent)(eventDispatcherComponent20)).RegisterLogicEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnPassiveEvent)), (((byte)(0))) != 0);
						goto IL_065c;
					case 28:
					{
						EventDispatcherComponent eventDispatcherComponent12 = eventDispatcherComponent13;
						if (eventDispatcherComponent12 == null)
						{
							eventDispatcherComponent14 = eventDispatcherComponent12;
							eventDispatcherComponent15 = eventDispatcherComponent12;
							num = 11;
						}
						else
						{
							eventDispatcherComponent14 = eventDispatcherComponent12;
							eventDispatcherComponent15 = eventDispatcherComponent12;
							num = 10;
						}
						break;
					}
					case 17:
					{
						EventDispatcherComponent eventDispatcherComponent2 = eventDispatcherComponent3;
						if (eventDispatcherComponent2 == null)
						{
							eventDispatcherComponent4 = eventDispatcherComponent2;
							eventDispatcherComponent5 = eventDispatcherComponent2;
							num = 18;
						}
						else
						{
							eventDispatcherComponent4 = eventDispatcherComponent2;
							eventDispatcherComponent5 = eventDispatcherComponent2;
							num = 35;
						}
						break;
					}
					case 22:
						{
							((EventDispatcherComponent)(eventDispatcherComponent)).RegisterLogicEvent((Action<Evt_AttackHitPost>)(new Action<Evt_AttackHitPost>(self.OnPassiveEvent)), (((byte)(0))) != 0);
							return;
						}
						IL_068a:
						eventDispatcherComponent6 = eventDispatcherComponent7;
						num = 20;
						break;
						IL_03af:
						if (eventDispatcherComponent17 != null)
						{
							num = 29;
							break;
						}
						goto IL_0402;
						IL_0600:
						eventDispatcherComponent13 = eventDispatcherComponent23;
						num = 28;
						break;
						IL_05d2:
						eventDispatcherComponent9 = eventDispatcherComponent24;
						num = 33;
						break;
						IL_0714:
						eventDispatcherComponent3 = eventDispatcherComponent31;
						num = 17;
						break;
						IL_062e:
						eventDispatcherComponent38 = eventDispatcherComponent39;
						num = 5;
						break;
						IL_0402:
						num = 3;
						break;
						IL_06e6:
						eventDispatcherComponent42 = eventDispatcherComponent28;
						num = 0;
						break;
						IL_0742:
						eventDispatcherComponent35 = eventDispatcherComponent40;
						num = 21;
						break;
						IL_05b6:
						obj2 = obj;
						num = 37;
						break;
						IL_065c:
						eventDispatcherComponent37 = eventDispatcherComponent18;
						num = 34;
						break;
						IL_06b8:
						eventDispatcherComponent45 = eventDispatcherComponent25;
						num = 1;
						break;
					}
				}
			}
			}
			TraceRt.E0((364854876));
			goto IL_001a;
		}

		[EntitySystem]
		private static void Destroy(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 23;
				goto IL_000b;
			}
			goto IL_0222;
			IL_0222:
			num = 41;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent32 = default;
			EventDispatcherComponent eventDispatcherComponent46 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent13 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent35 = default;
			EventDispatcherComponent eventDispatcherComponent43 = default;
			EventDispatcherComponent eventDispatcherComponent30 = default;
			EventDispatcherComponent eventDispatcherComponent41 = default;
			EventDispatcherComponent eventDispatcherComponent37 = default;
			EventDispatcherComponent eventDispatcherComponent38 = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			EventDispatcherComponent eventDispatcherComponent28 = default;
			EventDispatcherComponent eventDispatcherComponent24 = default;
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			EventDispatcherComponent eventDispatcherComponent15 = default;
			EventDispatcherComponent eventDispatcherComponent16 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			object obj2 = default;
			Dictionary<int, Stack<VGame.Battle.Model.BuffGraph>> dictionary = default;
			EventDispatcherComponent eventDispatcherComponent34 = default;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			EventDispatcherComponent eventDispatcherComponent17 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			EventDispatcherComponent eventDispatcherComponent39 = default;
			EventDispatcherComponent eventDispatcherComponent22 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			Scene scene2 = default;
			List<PrefetchPSkillGraphJob> list = default;
			EventDispatcherComponent eventDispatcherComponent26 = default;
			EventDispatcherComponent eventDispatcherComponent21 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent11 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent31;
				EventDispatcherComponent eventDispatcherComponent18;
				EventDispatcherComponent eventDispatcherComponent;
				EventDispatcherComponent eventDispatcherComponent29;
				EventDispatcherComponent eventDispatcherComponent36;
				EventDispatcherComponent eventDispatcherComponent23;
				EventDispatcherComponent eventDispatcherComponent14;
				Dictionary<int, Stack<VGame.Battle.Model.BuffGraph>> dictionary2;
				EventDispatcherComponent eventDispatcherComponent19;
				EventDispatcherComponent eventDispatcherComponent5;
				object obj;
				List<PrefetchPSkillGraphJob> list2;
				switch (num)
				{
				case 14:
					eventDispatcherComponent31 = eventDispatcherComponent32;
					((EventDispatcherComponent)(eventDispatcherComponent46)).UnRegisterLogicEvent((Action<Evt_PreTokenModify>)(new Action<Evt_PreTokenModify>(self.OnPassiveEvent)));
					goto IL_057b;
				case 15:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePoint)));
					goto IL_0410;
				case 4:
					eventDispatcherComponent18 = eventDispatcherComponent13;
					goto IL_05a6;
				case 28:
					eventDispatcherComponent = eventDispatcherComponent2;
					((EventDispatcherComponent)(eventDispatcherComponent35)).UnRegisterLogicEvent((Action<Evt_IvokeAllPSkillFinish>)(new Action<Evt_IvokeAllPSkillFinish>(self.OnPassiveEvent)));
					goto IL_04cf;
				case 11:
				{
					EventDispatcherComponent eventDispatcherComponent45 = eventDispatcherComponent43;
					if (eventDispatcherComponent45 == null)
					{
						eventDispatcherComponent46 = eventDispatcherComponent45;
						eventDispatcherComponent32 = eventDispatcherComponent45;
						num = 9;
					}
					else
					{
						eventDispatcherComponent46 = eventDispatcherComponent45;
						eventDispatcherComponent32 = eventDispatcherComponent45;
						num = 14;
					}
					continue;
				}
				case 2:
					num = 12;
					continue;
				case 6:
					eventDispatcherComponent29 = eventDispatcherComponent30;
					((EventDispatcherComponent)(eventDispatcherComponent41)).UnRegisterLogicEvent((Action<Evt_ColliderUseToken>)(new Action<Evt_ColliderUseToken>(self.OnPassiveEvent)));
					goto IL_0550;
				case 35:
					eventDispatcherComponent36 = eventDispatcherComponent37;
					((EventDispatcherComponent)(eventDispatcherComponent38)).UnRegisterLogicEvent((Action<Evt_TokenActive>)(new Action<Evt_TokenActive>(self.OnPassiveEvent)));
					goto IL_05d1;
				case 18:
				{
					EventDispatcherComponent eventDispatcherComponent27 = eventDispatcherComponent8;
					if (eventDispatcherComponent27 == null)
					{
						eventDispatcherComponent28 = eventDispatcherComponent27;
						eventDispatcherComponent24 = eventDispatcherComponent27;
						num = 5;
					}
					else
					{
						eventDispatcherComponent28 = eventDispatcherComponent27;
						eventDispatcherComponent24 = eventDispatcherComponent27;
						num = 38;
					}
					continue;
				}
				case 5:
					eventDispatcherComponent23 = eventDispatcherComponent24;
					goto IL_04fa;
				case 41:
				{
					ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
					if (instance == null)
					{
						clientSceneManagerComponent = instance;
						num = 43;
					}
					else
					{
						clientSceneManagerComponent = instance;
						num = 26;
					}
					continue;
				}
				case 32:
					eventDispatcherComponent14 = eventDispatcherComponent15;
					((EventDispatcherComponent)(eventDispatcherComponent16)).UnRegisterLogicEvent((Action<Evt_RoundScoreChange>)(new Action<Evt_RoundScoreChange>(self.OnPassiveEvent)));
					goto IL_05fc;
				case 30:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePoint)));
					goto IL_01df;
				case 27:
					eventDispatcherComponent4 = (EventDispatcherComponent)obj2;
					eventDispatcherComponent3 = ((Entity)(self)).RootDispatcher();
					if (eventDispatcherComponent4 != null)
					{
						num = 30;
						continue;
					}
					goto IL_01df;
				case 38:
					eventDispatcherComponent23 = eventDispatcherComponent24;
					((EventDispatcherComponent)(eventDispatcherComponent28)).UnRegisterLogicEvent((Action<Evt_PSkillEvent>)(new Action<Evt_PSkillEvent>(self.OnPassiveEvent)));
					goto IL_04fa;
				case 33:
					dictionary2 = dictionary;
					TraceRt.WS((33305719));
					goto IL_0630;
				case 3:
					eventDispatcherComponent19 = eventDispatcherComponent4;
					if (eventDispatcherComponent19 == null)
					{
						eventDispatcherComponent34 = eventDispatcherComponent19;
						num = 40;
						continue;
					}
					goto IL_04a4;
				case 24:
					eventDispatcherComponent18 = eventDispatcherComponent13;
					((EventDispatcherComponent)(eventDispatcherComponent12)).UnRegisterLogicEvent((Action<Evt_OnTokenModify>)(new Action<Evt_OnTokenModify>(self.OnPassiveEvent)));
					goto IL_05a6;
				case 10:
					eventDispatcherComponent36 = eventDispatcherComponent37;
					goto IL_05d1;
				case 20:
				{
					EventDispatcherComponent eventDispatcherComponent44 = eventDispatcherComponent17;
					if (eventDispatcherComponent44 == null)
					{
						eventDispatcherComponent9 = eventDispatcherComponent44;
						num = 2;
					}
					else
					{
						eventDispatcherComponent9 = eventDispatcherComponent44;
						num = 17;
					}
					continue;
				}
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent42 = eventDispatcherComponent39;
					if (eventDispatcherComponent42 == null)
					{
						eventDispatcherComponent41 = eventDispatcherComponent42;
						eventDispatcherComponent30 = eventDispatcherComponent42;
						num = 39;
					}
					else
					{
						eventDispatcherComponent41 = eventDispatcherComponent42;
						eventDispatcherComponent30 = eventDispatcherComponent42;
						num = 6;
					}
					continue;
				}
				case 36:
				{
					EventDispatcherComponent eventDispatcherComponent40 = eventDispatcherComponent22;
					if (eventDispatcherComponent40 == null)
					{
						eventDispatcherComponent38 = eventDispatcherComponent40;
						eventDispatcherComponent37 = eventDispatcherComponent40;
						num = 10;
					}
					else
					{
						eventDispatcherComponent38 = eventDispatcherComponent40;
						eventDispatcherComponent37 = eventDispatcherComponent40;
						num = 35;
					}
					continue;
				}
				case 19:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					goto IL_0525;
				case 34:
					obj = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					goto IL_048a;
				case 22:
				{
					EventDispatcherComponent eventDispatcherComponent33 = eventDispatcherComponent34;
					if (eventDispatcherComponent33 == null)
					{
						eventDispatcherComponent35 = eventDispatcherComponent33;
						eventDispatcherComponent2 = eventDispatcherComponent33;
						num = 1;
					}
					else
					{
						eventDispatcherComponent35 = eventDispatcherComponent33;
						eventDispatcherComponent2 = eventDispatcherComponent33;
						num = 28;
					}
					continue;
				}
				case 9:
					eventDispatcherComponent31 = eventDispatcherComponent32;
					goto IL_057b;
				case 43:
					obj = null;
					goto IL_048a;
				case 25:
					list2 = list;
					TraceRt.WS((ExprUtility.Xor((-1147977402), (-1255448101))));
					goto IL_064a;
				case 39:
					eventDispatcherComponent29 = eventDispatcherComponent30;
					goto IL_0550;
				case 42:
				{
					EventDispatcherComponent eventDispatcherComponent25 = eventDispatcherComponent26;
					if (eventDispatcherComponent25 == null)
					{
						eventDispatcherComponent16 = eventDispatcherComponent25;
						eventDispatcherComponent15 = eventDispatcherComponent25;
						num = 29;
					}
					else
					{
						eventDispatcherComponent16 = eventDispatcherComponent25;
						eventDispatcherComponent15 = eventDispatcherComponent25;
						num = 32;
					}
					continue;
				}
				case 12:
					dictionary2 = self.PSkillGraphCache;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 33;
						continue;
					}
					goto IL_0630;
				case 8:
				{
					EventDispatcherComponent eventDispatcherComponent20 = eventDispatcherComponent21;
					if (eventDispatcherComponent20 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent20;
						eventDispatcherComponent6 = eventDispatcherComponent20;
						num = 19;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent20;
						eventDispatcherComponent6 = eventDispatcherComponent20;
						num = 13;
					}
					continue;
				}
				case 40:
					eventDispatcherComponent19 = eventDispatcherComponent3;
					goto IL_04a4;
				case 29:
					eventDispatcherComponent14 = eventDispatcherComponent15;
					goto IL_05fc;
				case 26:
				{
					Scene scene = ((ClientSceneManagerComponent)(clientSceneManagerComponent)).Get((((Entity)(self)).DomainZone()));
					if (scene == null)
					{
						scene2 = scene;
						num = 37;
					}
					else
					{
						scene2 = scene;
						num = 34;
					}
					continue;
				}
				case 16:
				{
					EventDispatcherComponent eventDispatcherComponent10 = eventDispatcherComponent11;
					if (eventDispatcherComponent10 == null)
					{
						eventDispatcherComponent12 = eventDispatcherComponent10;
						eventDispatcherComponent13 = eventDispatcherComponent10;
						num = 4;
					}
					else
					{
						eventDispatcherComponent12 = eventDispatcherComponent10;
						eventDispatcherComponent13 = eventDispatcherComponent10;
						num = 24;
					}
					continue;
				}
				case 17:
					((EventDispatcherComponent)(eventDispatcherComponent9)).UnRegisterLogicEvent((Action<Evt_AttackHitPost>)(new Action<Evt_AttackHitPost>(self.OnPassiveEvent)));
					goto case 2;
				case 7:
					dictionary.Clear();
					list2 = self.PendingPrefetchJobs;
					if (TraceRt.On)
					{
						list = list2;
						num = 25;
						continue;
					}
					goto IL_064a;
				case 13:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterLogicEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnPassiveEvent)));
					goto IL_0525;
				case 37:
					obj = null;
					goto IL_048a;
				case 31:
					if (eventDispatcherComponent3 != eventDispatcherComponent4)
					{
						num = 15;
						continue;
					}
					goto IL_0410;
				case 1:
					eventDispatcherComponent = eventDispatcherComponent2;
					goto IL_04cf;
				case 21:
					{
						list.Clear();
						return;
					}
					IL_01df:
					if (eventDispatcherComponent3 != null)
					{
						num = 31;
						continue;
					}
					goto IL_0410;
					IL_04cf:
					eventDispatcherComponent8 = eventDispatcherComponent;
					num = 18;
					continue;
					IL_05fc:
					eventDispatcherComponent17 = eventDispatcherComponent14;
					num = 20;
					continue;
					IL_05a6:
					eventDispatcherComponent22 = eventDispatcherComponent18;
					num = 36;
					continue;
					IL_04fa:
					eventDispatcherComponent21 = eventDispatcherComponent23;
					num = 8;
					continue;
					IL_064a:
					list = list2;
					num = 21;
					continue;
					IL_0410:
					num = 3;
					continue;
					IL_048a:
					obj2 = obj;
					num = 27;
					continue;
					IL_0525:
					eventDispatcherComponent39 = eventDispatcherComponent5;
					num = 0;
					continue;
					IL_05d1:
					eventDispatcherComponent26 = eventDispatcherComponent36;
					num = 42;
					continue;
					IL_0550:
					eventDispatcherComponent43 = eventDispatcherComponent29;
					num = 11;
					continue;
					IL_057b:
					eventDispatcherComponent11 = eventDispatcherComponent31;
					num = 16;
					continue;
					IL_04a4:
					eventDispatcherComponent34 = eventDispatcherComponent19;
					num = 22;
					continue;
					IL_0630:
					dictionary = dictionary2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((221991491));
			goto IL_0222;
		}

		public static void Tick(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0229;
			IL_0229:
			num = 12;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			object obj3 = default;
			object obj9 = default;
			object obj2 = default;
			object obj6 = default;
			object obj8 = default;
			while (true)
			{
				object obj7;
				object obj4;
				object obj5;
				switch (num)
				{
				case 5:
					if (!((BattleScriptComponent)(battleScriptComponent)).BBattleEnd)
					{
						num = 17;
						continue;
					}
					return;
				case 19:
					obj7 = ((ClientSceneManagerComponent)(clientSceneManagerComponent)).Get((((Entity)(self)).DomainZone()));
					goto IL_026c;
				case 14:
					((EventDispatcherComponent)(obj3)).FireLogicLocalEvent((new Evt_PointEvent
					{
						Unit = null,
						Team = null,
						EventID = 0
					}));
					goto case 7;
				case 16:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 6;
						continue;
					}
					goto IL_01ad;
				case 12:
					battleScriptComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 13;
						continue;
					}
					return;
				case 1:
					obj4 = obj9;
					if (obj4 == null)
					{
						obj2 = obj4;
						num = 3;
						continue;
					}
					goto IL_02ad;
				case 17:
					if (((BattleScriptComponent)(battleScriptComponent)).BWaitRoundStart)
					{
						return;
					}
					num = 16;
					continue;
				case 18:
				{
					ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
					if (instance == null)
					{
						clientSceneManagerComponent = instance;
						num = 0;
					}
					else
					{
						clientSceneManagerComponent = instance;
						num = 19;
					}
					continue;
				}
				case 15:
				{
					object obj10 = obj6;
					if (obj10 == null)
					{
						obj8 = obj10;
						num = 10;
					}
					else
					{
						obj8 = obj10;
						num = 2;
					}
					continue;
				}
				case 2:
					obj5 = ((Entity)(obj8)).GetComponent<EventDispatcherComponent>();
					goto IL_0293;
				case 6:
					if (!((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
					{
						return;
					}
					goto IL_01ad;
				case 7:
					num = 11;
					continue;
				case 0:
					obj7 = null;
					goto IL_026c;
				case 13:
					if (!((BattleScriptComponent)(battleScriptComponent)).BattleSetting.bDeveloperMode)
					{
						num = 9;
						continue;
					}
					goto IL_0205;
				case 9:
					if (!((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						return;
					}
					goto IL_0205;
				case 10:
					obj5 = null;
					goto IL_0293;
				case 3:
					obj4 = ((Entity)(self)).RootDispatcher();
					goto IL_02ad;
				case 8:
				{
					object obj = obj2;
					if (obj == null)
					{
						obj3 = obj;
						num = 7;
					}
					else
					{
						obj3 = obj;
						num = 14;
					}
					continue;
				}
				case 11:
					{
						((PassiveSkillMgrComponent)(self)).OnPassiveUpdate();
						return;
					}
					IL_02ad:
					obj2 = obj4;
					num = 8;
					continue;
					IL_026c:
					obj6 = obj7;
					num = 15;
					continue;
					IL_0205:
					num = 5;
					continue;
					IL_0293:
					obj9 = obj5;
					num = 1;
					continue;
					IL_01ad:
					num = 18;
					continue;
				}
				break;
			}
			TraceRt.E0((70110474));
			goto IL_0229;
		}

		public static bool TickInvokePSkill(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0100;
			IL_0100:
			num = 4;
			goto IL_000b;
			IL_000b:
			List<PassiveSkillInstance> list = default;
			int num2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			int num4 = default;
			while (true)
			{
				List<PassiveSkillInstance> list2;
				int num3;
				switch (num)
				{
				case 2:
					list2 = list;
					num3 = num2;
					TraceRt.WS((ExprUtility.Xor((-501301921), (-240075421))));
					goto IL_0130;
				case 5:
					passiveSkillInstance = self.WaitInvokePSkills[ExprUtility.Multiply((-1691519837), (0))];
					list2 = self.WaitInvokePSkills;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_0130;
				case 0:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					_ = DateTime.Now;
					goto IL_020e;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = (self.bInLoading ? 3 : 0);
					continue;
				case 6:
					{
						list.RemoveAt(num2);
						try
						{
							switch (0)
							{
							default:
								((PassiveSkillInstance)(passiveSkillInstance)).RealInvoke();
								((PassiveSkillMgrComponent)(self)).AddWaitInitPSkill((PassiveSkillInstance)(passiveSkillInstance));
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Concat((string)("PSKill Invoke error : {0}"), (string)(ex2.ToString()))));
								break;
							}
							}
						}
						num = 0;
						goto IL_01c6;
					}
					IL_0130:
					num2 = num3;
					list = list2;
					num = 6;
					continue;
					IL_020e:
					num = 3;
					goto IL_01c6;
					IL_01c6:
					while (true)
					{
						switch (num)
						{
						case 3:
							break;
						default:
							goto end_IL_01c6;
						case 2:
							goto IL_0226;
						case 1:
							return (byte)(1) != 0;
						}
						if (self.WaitInvokePSkills.Count > 0)
						{
							num = 2;
							continue;
						}
						goto IL_0216;
						IL_0226:
						if (num4 < self.MaxInvokeSkill)
						{
							goto IL_00f5;
						}
						goto IL_0216;
						IL_0216:
						num = 1;
						continue;
						end_IL_01c6:
						break;
					}
					num4 += 1;
					_ = DateTime.Now;
					goto IL_020e;
					IL_00f5:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((332359139));
			goto IL_0100;
		}

		public static int GetPskillWaitInvokeCnt(this PassiveSkillMgrComponent self)
		{
			return self.WaitInvokePSkills.Count;
		}

		public static bool HasPskillWaitInvoke(this PassiveSkillMgrComponent self)
		{
			return self.WaitInvokePSkills.Count > 0;
		}

		public static void AddWaitInvokePSkill(this PassiveSkillMgrComponent self, PassiveSkillInstance pskill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_008c;
			IL_008c:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<PassiveSkillInstance> list = default;
			PassiveSkillInstance passiveSkillInstance = default;
			while (true)
			{
				List<PassiveSkillInstance> list2;
				PassiveSkillInstance passiveSkillInstance2;
				switch (num)
				{
				case 0:
					list.Add(passiveSkillInstance);
					return;
				case 2:
					list2 = self.WaitInvokePSkills;
					passiveSkillInstance2 = pskill;
					if (TraceRt.On)
					{
						passiveSkillInstance = passiveSkillInstance2;
						list = list2;
						num = 4;
						continue;
					}
					goto IL_00af;
				case 4:
					list2 = list;
					passiveSkillInstance2 = passiveSkillInstance;
					TraceRt.WS((122971506));
					goto IL_00af;
				case 1:
					{
						if (!self.WaitInvokePSkills.Contains(pskill))
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00af:
					passiveSkillInstance = passiveSkillInstance2;
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((311387454));
			goto IL_008c;
		}

		public static void AddWaitInitPSkill(this PassiveSkillMgrComponent self, PassiveSkillInstance pskill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_008a;
			IL_008a:
			num = 4;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance2 = default;
			List<PassiveSkillInstance> list2 = default;
			while (true)
			{
				List<PassiveSkillInstance> list;
				PassiveSkillInstance passiveSkillInstance;
				switch (num)
				{
				case 3:
					list = self.WaitInitPSkills;
					passiveSkillInstance = pskill;
					if (TraceRt.On)
					{
						passiveSkillInstance2 = passiveSkillInstance;
						list2 = list;
						num = 0;
						continue;
					}
					goto IL_00b8;
				case 1:
					list2.Add(passiveSkillInstance2);
					return;
				case 4:
					if (!self.WaitInitPSkills.Contains(pskill))
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					{
						list = list2;
						passiveSkillInstance = passiveSkillInstance2;
						TraceRt.WS((ExprUtility.Xor((-823981092), (-1028670977))));
						goto IL_00b8;
					}
					IL_00b8:
					passiveSkillInstance2 = passiveSkillInstance;
					list2 = list;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((500652224));
			goto IL_008a;
		}

		public static void RemoveWaitPSkill(this PassiveSkillMgrComponent self, PassiveSkillInstance pskill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 6;
			goto IL_0008;
			IL_0008:
			List<PassiveSkillInstance> list4 = default;
			PassiveSkillInstance passiveSkillInstance4 = default;
			List<PassiveSkillInstance> list2 = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			while (true)
			{
				List<PassiveSkillInstance> list;
				PassiveSkillInstance passiveSkillInstance;
				List<PassiveSkillInstance> list3;
				PassiveSkillInstance passiveSkillInstance3;
				switch (num)
				{
				case 3:
					list4.Remove(passiveSkillInstance4);
					return;
				case 6:
					if (self.WaitInvokePSkills.Contains(pskill))
					{
						num = 5;
						continue;
					}
					goto IL_00bc;
				case 7:
					list = list2;
					passiveSkillInstance = passiveSkillInstance2;
					TraceRt.WS((390488418));
					goto IL_0121;
				case 4:
					list3 = self.WaitInitPSkills;
					passiveSkillInstance3 = pskill;
					if (TraceRt.On)
					{
						passiveSkillInstance4 = passiveSkillInstance3;
						list4 = list3;
						num = 8;
						continue;
					}
					goto IL_013c;
				case 1:
					if (self.WaitInitPSkills.Contains(pskill))
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					list2.Remove(passiveSkillInstance2);
					goto IL_00bc;
				case 8:
					list3 = list4;
					passiveSkillInstance3 = passiveSkillInstance4;
					TraceRt.WS((385010926));
					goto IL_013c;
				case 5:
					{
						list = self.WaitInvokePSkills;
						passiveSkillInstance = pskill;
						if (TraceRt.On)
						{
							passiveSkillInstance2 = passiveSkillInstance;
							list2 = list;
							num = 7;
							continue;
						}
						goto IL_0121;
					}
					IL_00bc:
					num = 1;
					continue;
					IL_013c:
					passiveSkillInstance4 = passiveSkillInstance3;
					list4 = list3;
					num = 3;
					continue;
					IL_0121:
					passiveSkillInstance2 = passiveSkillInstance;
					list2 = list;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((533045023));
			goto IL_0037;
		}

		public static void InitPSkills(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<PassiveSkillInstance>.Enumerator enumerator = self.WaitInitPSkills.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0088:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_005d;
							}
							((PassiveSkillInstance)(enumerator.Current)).RealInit();
							goto IL_0088;
							continue;
							end_IL_005d:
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
				num = 1;
				List<PassiveSkillInstance> list = default;
				while (true)
				{
					List<PassiveSkillInstance> list2;
					switch (num)
					{
					default:
						list2 = self.WaitInitPSkills;
						if (TraceRt.On)
						{
							list = list2;
							num = 0;
							break;
						}
						goto IL_0119;
					case 0:
						list2 = list;
						TraceRt.WS((102652790));
						goto IL_0119;
					case 2:
						{
							list.Clear();
							return;
						}
						IL_0119:
						list = list2;
						num = 2;
						break;
					}
				}
			}
			}
			TraceRt.E0((113685937));
			goto IL_0040;
		}

		public static void RegisterPassiveSlot(this PassiveSkillMgrComponent self, PassiveSlot slot)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<PassiveSlot> list2 = default;
			PassiveSlot passiveSlot2 = default;
			while (true)
			{
				List<PassiveSlot> list;
				PassiveSlot passiveSlot;
				switch (num)
				{
				case 4:
					list = list2;
					passiveSlot = passiveSlot2;
					TraceRt.WS((52727338));
					goto IL_00fb;
				case 3:
					list2.Add(passiveSlot2);
					return;
				case 0:
					if (!self.SlotDic[((PassiveSlot)(slot)).Type].Contains(slot))
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					if (self.SlotDic.ContainsKey(((PassiveSlot)(slot)).Type))
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					{
						list = self.SlotDic[((PassiveSlot)(slot)).Type];
						passiveSlot = slot;
						if (TraceRt.On)
						{
							passiveSlot2 = passiveSlot;
							list2 = list;
							num = 4;
							continue;
						}
						goto IL_00fb;
					}
					IL_00fb:
					passiveSlot2 = passiveSlot;
					list2 = list;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((455368339));
			goto IL_004a;
		}

		public static void UnRegisterPassiveSlot(this PassiveSkillMgrComponent self, PassiveSlot slot)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00b4;
			IL_00b4:
			num = 1;
			goto IL_000b;
			IL_000b:
			List<PassiveSlot> list = default;
			PassiveSlot passiveSlot = default;
			while (true)
			{
				List<PassiveSlot> list2;
				PassiveSlot passiveSlot2;
				switch (num)
				{
				case 0:
					list2 = list;
					passiveSlot2 = passiveSlot;
					TraceRt.WS((450485703));
					goto IL_00d6;
				case 1:
					if (self.SlotDic.ContainsKey(((PassiveSlot)(slot)).Type))
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					list2 = self.SlotDic[((PassiveSlot)(slot)).Type];
					passiveSlot2 = slot;
					if (TraceRt.On)
					{
						passiveSlot = passiveSlot2;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_00d6;
				case 2:
					{
						list.Remove(passiveSlot);
						return;
					}
					IL_00d6:
					passiveSlot = passiveSlot2;
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((45448702));
			goto IL_00b4;
		}

		public static void AddRealUsePSkillList(this PassiveSkillMgrComponent self, BattleBuildConf data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleBuildConf)(data)).GetAllPSkillGraphPathInBattleConf((List<int>)(self.WaitLoadPSkillList), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E0((121377249));
			goto IL_003a;
		}

		public unsafe static void StartLoadRealUsePSkillList(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<int> list = default;
				PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
				try
				{
					num = 2;
					List<int> list3 = default;
					List<int> list2 = default;
					HashSet<int> hashSet = default;
					List<int> list4 = default;
					HashSet<int> hashSet2 = default;
					List<int> list30 = default;
					List<string> list5 = default;
					HashSet<int> hashSet3 = default;
					HashSet<string> hashSet4 = default;
					List<int> list6 = default;
					List<string> list7 = default;
					List<string> list15 = default;
					object obj4 = default;
					int num12 = default;
					string text2 = default;
					OneGraphResourceMapping oneGraphResourceMapping2 = default;
					List<int> list29 = default;
					OneGraphResourceMapping oneGraphResourceMapping = default;
					HashSet<int> hashSet10 = default;
					List<int> list17 = default;
					string text = default;
					object obj2 = default;
					List<string> list11 = default;
					OnePSkillResourceMapping onePSkillResourceMapping = default;
					int num7 = default;
					HashSet<int> hashSet7 = default;
					int num8 = default;
					int current2 = default;
					List<int> list13 = default;
					int num10 = default;
					int current = default;
					int num6 = default;
					HashSet<int> hashSet6 = default;
					List<int> list9 = default;
					int num4 = default;
					string text3 = default;
					object obj5 = default;
					List<string> list18 = default;
					int num15 = default;
					PassiveSkillMgrComponent passiveSkillMgrComponent = default;
					PassiveSkillMgrComponent passiveSkillMgrComponent3 = default;
					int num17 = default;
					PrefetchPSkillGraphJob prefetchPSkillGraphJob2 = default;
					int num14 = default;
					PrefetchPSkillGraphJob prefetchPSkillGraphJob5 = default;
					object obj7 = default;
					PrefetchPSkillGraphJob prefetchPSkillGraphJob7 = default;
					List<PrefetchPSkillGraphJob> list20 = default;
					PrefetchPSkillGraphJob prefetchPSkillGraphJob3 = default;
					List<PrefetchPSkillGraphJob> prefetchJobs = default;
					PrefetchPSkillGraphJob prefetchPSkillGraphJob6 = default;
					List<PrefetchPSkillGraphJob> list22 = default;
					int num19 = default;
					int curLoaderID;
					List<string> loadPaths;
					System.Action action = default;
					List<string> list26 = default;
					List<string> list24 = default;
					while (true)
					{
						List<int> list33;
						List<int> list34;
						switch (num)
						{
						default:
							list33 = list;
							list34 = self.WaitLoadPSkillList;
							if (TraceRt.On)
							{
								list3 = list34;
								list2 = list33;
								num = 0;
								break;
							}
							goto IL_00bd;
						case 0:
							list33 = list2;
							list34 = list3;
							TraceRt.WS((112921481));
							goto IL_00bd;
						case 1:
							{
								list2.AddRange(list3);
								PooledObject<HashSet<int>> pooledObject2 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
								try
								{
									num = 3;
									while (true)
									{
										List<int> list31;
										HashSet<int> hashSet11;
										List<int> list32;
										switch (num)
										{
										case 2:
											list31 = list4;
											hashSet11 = hashSet2;
											TraceRt.WS((0x1C5E717B ^ 11088259));
											goto IL_01c4;
										case 0:
											list32 = list30;
											TraceRt.WS((ExprUtility.Xor((745561108), (732942991))));
											goto IL_01a6;
										default:
											((HashSet<int>)(hashSet)).AddRange((IEnumerable<int>)(self.WaitLoadPSkillList));
											list32 = self.WaitLoadPSkillList;
											if (TraceRt.On)
											{
												list30 = list32;
												num = 0;
												break;
											}
											goto IL_01a6;
										case 4:
											list30.Clear();
											list31 = self.WaitLoadPSkillList;
											hashSet11 = hashSet;
											if (TraceRt.On)
											{
												hashSet2 = hashSet11;
												list4 = list31;
												num = 2;
												break;
											}
											goto IL_01c4;
										case 1:
											{
												list4.AddRange(hashSet2);
												int num2 = 0;
												PooledObject<List<string>> pooledObject3 = ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list5)));
												try
												{
													switch (0)
													{
													default:
													{
														PooledObject<HashSet<int>> pooledObject4 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet3)));
														try
														{
															switch (0)
															{
															default:
															{
																PooledObject<HashSet<string>> pooledObject5 = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet4)));
																try
																{
																	switch (0)
																	{
																	default:
																	{
																		PooledObject<List<int>> pooledObject6 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list6)));
																		try
																		{
																			switch (0)
																			{
																			default:
																			{
																				PooledObject<List<string>> pooledObject7 = ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list7)));
																				try
																				{
																					while (true)
																					{
																						num = 11;
																						while (true)
																						{
																							IL_051f:
																							List<string> list14;
																							object obj3;
																							List<int> list28;
																							List<int> list16;
																							HashSet<int> hashSet9;
																							switch (num)
																							{
																							case 4:
																								list14 = list15;
																								obj3 = obj4;
																								TraceRt.WS((163238786));
																								goto IL_079b;
																							case 12:
																								num12 = list6[num2];
																								text2 = PathUtil.GetMacroGraphPath((num12), (((byte)(1))) != 0);
																								if (!AssetCache.HasCachedAsset((string)(text2)))
																								{
																									num = 1;
																									continue;
																								}
																								goto IL_0929;
																							case 10:
																								((HashSet<int>)(hashSet3)).AddRange((IEnumerable<int>)(oneGraphResourceMapping2.refMacro));
																								((HashSet<string>)(hashSet4)).AddRange((IEnumerable<string>)(oneGraphResourceMapping2.refTimeline));
																								goto IL_0673;
																							case 7:
																								list28 = list29;
																								TraceRt.WS((106759913));
																								goto IL_075d;
																							case 6:
																								list15.Add((string)obj4);
																								oneGraphResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetGraphResourceMapping((EGraphType)(7), (num12));
																								if (oneGraphResourceMapping != null)
																								{
																									num = 2;
																									continue;
																								}
																								goto IL_0929;
																							case 9:
																								list29.Clear();
																								list16 = list6;
																								hashSet9 = hashSet3;
																								if (TraceRt.On)
																								{
																									hashSet10 = hashSet9;
																									list17 = list16;
																									num = 3;
																									continue;
																								}
																								goto IL_077b;
																							case 8:
																								num2 = ExprUtility.Multiply((-1691519837), (0));
																								list28 = list6;
																								if (TraceRt.On)
																								{
																									list29 = list28;
																									num = 7;
																									continue;
																								}
																								goto IL_075d;
																							case 1:
																								list14 = list7;
																								obj3 = text2;
																								if (TraceRt.On)
																								{
																									obj4 = obj3;
																									list15 = list14;
																									num = 4;
																									continue;
																								}
																								goto IL_079b;
																							case 0:
																								list17.AddRange(hashSet10);
																								goto IL_0932;
																							case 13:
																								break;
																							case 3:
																								list16 = list17;
																								hashSet9 = hashSet10;
																								TraceRt.WS((453415561));
																								goto IL_077b;
																							case 11:
																								if (num2 < self.WaitLoadPSkillList.Count)
																								{
																									num = 2;
																									while (true)
																									{
																										List<string> list10;
																										object obj;
																										switch (num)
																										{
																										case 1:
																											list10 = list5;
																											obj = text;
																											if (TraceRt.On)
																											{
																												obj2 = obj;
																												list11 = list10;
																												num = 4;
																												continue;
																											}
																											goto IL_0388;
																										case 3:
																											break;
																										case 4:
																											list10 = list11;
																											obj = obj2;
																											TraceRt.WS((295228199));
																											goto IL_0388;
																										default:
																											goto IL_0340;
																										case 0:
																											goto IL_0398;
																											IL_0388:
																											obj2 = obj;
																											list11 = list10;
																											num = 3;
																											continue;
																										}
																										list11.Add((string)obj2);
																										onePSkillResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetPSkillResourceMapping((num7));
																										if (onePSkillResourceMapping != null)
																										{
																											num = 0;
																											continue;
																										}
																										goto IL_064d;
																										IL_0398:
																										List<int>.Enumerator enumerator = onePSkillResourceMapping.refPSkillsGraphs.GetEnumerator();
																										try
																										{
																											while (true)
																											{
																												IL_0445:
																												num = 1;
																												while (true)
																												{
																													HashSet<int> hashSet8;
																													int num11;
																													List<int> list12;
																													int num9;
																													switch (num)
																													{
																													case 1:
																														if (!enumerator.MoveNext())
																														{
																															goto end_IL_03b2;
																														}
																														num = 3;
																														continue;
																													case 0:
																														hashSet8 = hashSet7;
																														num11 = num8;
																														TraceRt.WS((264613154));
																														goto IL_04b8;
																													default:
																														current2 = enumerator.Current;
																														if (!((HashSet<int>)(hashSet)).Contains((current2)))
																														{
																															num = 2;
																															continue;
																														}
																														break;
																													case 4:
																														list12 = list13;
																														num9 = num10;
																														TraceRt.WS((ExprUtility.Add((1646196920), (-1323180313))));
																														goto IL_04d8;
																													case 6:
																														list13.Add(num10);
																														break;
																													case 2:
																														hashSet8 = hashSet;
																														num11 = current2;
																														if (TraceRt.On)
																														{
																															num8 = num11;
																															hashSet7 = hashSet8;
																															num = 0;
																															continue;
																														}
																														goto IL_04b8;
																													case 5:
																														{
																															((HashSet<int>)(hashSet7)).Add((num8));
																															list12 = self.WaitLoadPSkillList;
																															num9 = current2;
																															if (TraceRt.On)
																															{
																																num10 = num9;
																																list13 = list12;
																																num = 4;
																																continue;
																															}
																															goto IL_04d8;
																														}
																														IL_04b8:
																														num8 = num11;
																														hashSet7 = hashSet8;
																														num = 5;
																														continue;
																														IL_04d8:
																														num10 = num9;
																														list13 = list12;
																														num = 6;
																														continue;
																													}
																													goto IL_0445;
																													continue;
																													end_IL_03b2:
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
																										goto IL_064d;
																										IL_0340:
																										num7 = self.WaitLoadPSkillList[num2];
																										text = PathUtil.GetBuffGraphPath((num7));
																										if (AssetCache.HasCachedAsset((string)(text)))
																										{
																											break;
																										}
																										num = 1;
																										continue;
																										IL_064d:
																										num = 5;
																										goto IL_051f;
																									}
																									goto IL_0673;
																								}
																								num = 8;
																								continue;
																							default:
																								oneGraphResourceMapping2 = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetGraphResourceMapping((EGraphType)(3), (num7));
																								if (oneGraphResourceMapping2 != null)
																								{
																									num = 10;
																									continue;
																								}
																								goto IL_0673;
																							case 2:
																								{
																									List<int>.Enumerator enumerator = oneGraphResourceMapping.refMacro.GetEnumerator();
																									try
																									{
																										while (true)
																										{
																											IL_0820:
																											num = 0;
																											while (true)
																											{
																												HashSet<int> hashSet5;
																												int num5;
																												List<int> list8;
																												int num3;
																												switch (num)
																												{
																												case 6:
																													hashSet5 = hashSet3;
																													num5 = current;
																													if (TraceRt.On)
																													{
																														num6 = num5;
																														hashSet6 = hashSet5;
																														num = 3;
																														continue;
																													}
																													goto IL_08b0;
																												case 3:
																													hashSet5 = hashSet6;
																													num5 = num6;
																													TraceRt.WS((153590224));
																													goto IL_08b0;
																												case 4:
																													list9.Add(num4);
																													break;
																												default:
																													current = enumerator.Current;
																													if (!((HashSet<int>)(hashSet3)).Contains((current)))
																													{
																														num = 6;
																														continue;
																													}
																													break;
																												case 5:
																													((HashSet<int>)(hashSet6)).Add((num6));
																													list8 = list6;
																													num3 = current;
																													if (TraceRt.On)
																													{
																														num4 = num3;
																														list9 = list8;
																														num = 1;
																														continue;
																													}
																													goto IL_08d0;
																												case 0:
																													if (enumerator.MoveNext())
																													{
																														num = 2;
																														continue;
																													}
																													goto end_IL_07c5;
																												case 1:
																													{
																														list8 = list9;
																														num3 = num4;
																														TraceRt.WS((1676136224 ^ 0x76344AC7));
																														goto IL_08d0;
																													}
																													IL_08d0:
																													num4 = num3;
																													list9 = list8;
																													num = 4;
																													continue;
																													IL_08b0:
																													num6 = num5;
																													hashSet6 = hashSet5;
																													num = 5;
																													continue;
																												}
																												goto IL_0820;
																												continue;
																												end_IL_07c5:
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
																									goto IL_0929;
																								}
																								IL_0673:
																								num = 13;
																								continue;
																								IL_0929:
																								num = 2;
																								goto IL_0914;
																								IL_0914:
																								while (true)
																								{
																									switch (num)
																									{
																									case 1:
																										break;
																									default:
																										goto end_IL_0914;
																									case 0:
																									{
																										HashSet<string>.Enumerator enumerator2 = hashSet4.GetEnumerator();
																										try
																										{
																											while (true)
																											{
																												IL_09aa:
																												num = 2;
																												while (true)
																												{
																													List<string> list19;
																													object obj6;
																													switch (num)
																													{
																													default:
																														text3 = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
																														if (!AssetCache.HasCachedAsset((string)(PathUtil.GetTimelineReferencePath((string)(text3), (((byte)(1))) != 0))))
																														{
																															num = 0;
																															continue;
																														}
																														break;
																													case 0:
																														list19 = list7;
																														obj6 = PathUtil.GetTimelineReferencePath((string)(text3), (((byte)(1))) != 0);
																														if (TraceRt.On)
																														{
																															obj5 = obj6;
																															list18 = list19;
																															num = 4;
																															continue;
																														}
																														goto IL_0a62;
																													case 4:
																														list19 = list18;
																														obj6 = obj5;
																														TraceRt.WS((308962435));
																														goto IL_0a62;
																													case 2:
																														if (!((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
																														{
																															goto end_IL_0984;
																														}
																														num = 3;
																														continue;
																													case 1:
																														{
																															list18.Add((string)obj5);
																															break;
																														}
																														IL_0a62:
																														obj5 = obj6;
																														list18 = list19;
																														num = 1;
																														continue;
																													}
																													goto IL_09aa;
																													continue;
																													end_IL_0984:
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
																												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																												break;
																											}
																										}
																										num = 5;
																										while (true)
																										{
																											PassiveSkillMgrComponent passiveSkillMgrComponent4;
																											int num18;
																											PassiveSkillMgrComponent passiveSkillMgrComponent2;
																											int num16;
																											PrefetchPSkillGraphJob prefetchPSkillGraphJob9;
																											object obj8;
																											List<PrefetchPSkillGraphJob> list21;
																											PrefetchPSkillGraphJob prefetchPSkillGraphJob4;
																											PrefetchPSkillGraphJob prefetchPSkillGraphJob;
																											int num13;
																											List<PrefetchPSkillGraphJob> list27;
																											PrefetchPSkillGraphJob prefetchPSkillGraphJob8;
																											List<string> list23;
																											List<string> list25;
																											switch (num)
																											{
																											case 9:
																												passiveSkillMgrComponent4 = self;
																												num18 = 1;
																												if (TraceRt.On)
																												{
																													num15 = num18;
																													passiveSkillMgrComponent = passiveSkillMgrComponent4;
																													num = 4;
																													break;
																												}
																												goto IL_0ec8;
																											case 20:
																												passiveSkillMgrComponent2 = passiveSkillMgrComponent3;
																												num16 = TraceRt.WI((num17), (527194333));
																												goto IL_0ee8;
																											case 15:
																												prefetchPSkillGraphJob2.graphId = num14;
																												prefetchPSkillGraphJob9 = prefetchPSkillGraphJob5;
																												obj8 = "PrefetchPSkillGraphJob";
																												if (TraceRt.On)
																												{
																													obj7 = obj8;
																													prefetchPSkillGraphJob7 = prefetchPSkillGraphJob9;
																													num = 17;
																													break;
																												}
																												goto IL_0e68;
																											case 0:
																												list20.Add(prefetchPSkillGraphJob3);
																												list21 = prefetchJobs;
																												prefetchPSkillGraphJob4 = prefetchPSkillGraphJob5;
																												if (TraceRt.On)
																												{
																													prefetchPSkillGraphJob6 = prefetchPSkillGraphJob4;
																													list22 = list21;
																													num = 19;
																													break;
																												}
																												goto IL_0ea8;
																											case 11:
																												num = ((num19 >= list.Count) ? 9 : 13);
																												break;
																											case 16:
																												prefetchPSkillGraphJob5 = new PrefetchPSkillGraphJob();
																												prefetchPSkillGraphJob = prefetchPSkillGraphJob5;
																												num13 = list[num19];
																												if (TraceRt.On)
																												{
																													num14 = num13;
																													prefetchPSkillGraphJob2 = prefetchPSkillGraphJob;
																													num = 2;
																													break;
																												}
																												goto IL_0e48;
																											case 13:
																												if (list[num19] > 0)
																												{
																													num = 16;
																													break;
																												}
																												goto IL_0b6c;
																											case 3:
																												list27 = list20;
																												prefetchPSkillGraphJob8 = prefetchPSkillGraphJob3;
																												TraceRt.WS((307112207));
																												goto IL_0e88;
																											case 6:
																												num19 = ExprUtility.Add((num19), (1));
																												goto IL_0ba4;
																											case 10:
																												passiveSkillMgrComponent3.LoaderID = num17;
																												curLoaderID = self.LoaderID;
																												loadPaths = new List<string>(list7);
																												action = () =>
																												{
																													int num20;
																													if (TraceRt.On)
																													{
																														num20 = 1;
																														goto IL_0008;
																													}
																													goto IL_0020;
																													IL_0020:
																													num20 = 0;
																													goto IL_0008;
																													IL_0008:
																													switch (num20)
																													{
																													case 0:
																														((ETTask)(((PassiveSkillMgrComponent)(self)).StartLoadTask((List<string>)(loadPaths), (List<PrefetchPSkillGraphJob>)(prefetchJobs), (curLoaderID)))).Coroutine();
																														return;
																													}
																													TraceRt.E0((ExprUtility.Multiply((-1778086163), (982006754))));
																													goto IL_0020;
																												};
																												if (ThreadBoundary.ShouldDeferPresentation())
																												{
																													num = 12;
																													break;
																												}
																												goto IL_0d85;
																											case 17:
																												prefetchPSkillGraphJob9 = prefetchPSkillGraphJob7;
																												obj8 = obj7;
																												TraceRt.WO((obj8), (278534927));
																												goto IL_0e68;
																											case 19:
																												list21 = list22;
																												prefetchPSkillGraphJob4 = prefetchPSkillGraphJob6;
																												TraceRt.WS((1465698094 ^ 0x4B737F6B));
																												goto IL_0ea8;
																											default:
																												list23 = list7;
																												list25 = list5;
																												if (TraceRt.On)
																												{
																													list26 = list25;
																													list24 = list23;
																													num = 18;
																													break;
																												}
																												goto IL_0e28;
																											case 14:
																												list22.Add(prefetchPSkillGraphJob6);
																												goto IL_0b6c;
																											case 12:
																												if (!ThreadBoundary.TryEnqueuePresentationEvent((System.Action)(action), (((byte)(1))) != 0))
																												{
																													goto IL_0d85;
																												}
																												return;
																											case 1:
																												prefetchPSkillGraphJob7.ProfilerTag = (string)obj7;
																												list27 = self.PendingPrefetchJobs;
																												prefetchPSkillGraphJob8 = prefetchPSkillGraphJob5;
																												if (TraceRt.On)
																												{
																													prefetchPSkillGraphJob3 = prefetchPSkillGraphJob8;
																													list20 = list27;
																													num = 3;
																													break;
																												}
																												goto IL_0e88;
																											case 7:
																												list24.AddRange(list26);
																												Log.Info((string)(ZString.Format((string)("补充加载资源数量{0}"), (list7.Count))));
																												prefetchJobs = ListPool<PrefetchPSkillGraphJob>.Get();
																												num19 = ExprUtility.Multiply((-1691519837), (0));
																												goto IL_0ba4;
																											case 18:
																												list23 = list24;
																												list25 = list26;
																												TraceRt.WS((502856982));
																												goto IL_0e28;
																											case 4:
																												passiveSkillMgrComponent4 = passiveSkillMgrComponent;
																												num18 = TraceRt.WI((num15), (71825849));
																												goto IL_0ec8;
																											case 8:
																												passiveSkillMgrComponent.bInLoading = (byte)num15 != 0;
																												passiveSkillMgrComponent2 = self;
																												num16 = ExprUtility.Add((passiveSkillMgrComponent2.LoaderID), (1));
																												if (TraceRt.On)
																												{
																													num17 = num16;
																													passiveSkillMgrComponent3 = passiveSkillMgrComponent2;
																													num = 20;
																													break;
																												}
																												goto IL_0ee8;
																											case 2:
																												{
																													prefetchPSkillGraphJob = prefetchPSkillGraphJob2;
																													num13 = TraceRt.WI((num14), (50173152));
																													goto IL_0e48;
																												}
																												IL_0ea8:
																												prefetchPSkillGraphJob6 = prefetchPSkillGraphJob4;
																												list22 = list21;
																												num = 14;
																												break;
																												IL_0e28:
																												list26 = list25;
																												list24 = list23;
																												num = 7;
																												break;
																												IL_0d85:
																												action();
																												return;
																												IL_0ba4:
																												num = 11;
																												break;
																												IL_0e88:
																												prefetchPSkillGraphJob3 = prefetchPSkillGraphJob8;
																												list20 = list27;
																												num = 0;
																												break;
																												IL_0ec8:
																												num15 = num18;
																												passiveSkillMgrComponent = passiveSkillMgrComponent4;
																												num = 8;
																												break;
																												IL_0b6c:
																												num = 6;
																												break;
																												IL_0e68:
																												obj7 = obj8;
																												prefetchPSkillGraphJob7 = prefetchPSkillGraphJob9;
																												num = 1;
																												break;
																												IL_0e48:
																												num14 = num13;
																												prefetchPSkillGraphJob2 = prefetchPSkillGraphJob;
																												num = 15;
																												break;
																												IL_0ee8:
																												num17 = num16;
																												passiveSkillMgrComponent3 = passiveSkillMgrComponent2;
																												num = 10;
																												break;
																											}
																										}
																									}
																									}
																									if (num2 >= list6.Count)
																									{
																										num = 0;
																										continue;
																									}
																									goto IL_05c4;
																									continue;
																									end_IL_0914:
																									break;
																								}
																								num2 = ExprUtility.Add((num2), (1));
																								goto IL_0932;
																								IL_079b:
																								obj4 = obj3;
																								list15 = list14;
																								num = 6;
																								continue;
																								IL_0932:
																								num = 1;
																								goto IL_0914;
																								IL_077b:
																								hashSet10 = hashSet9;
																								list17 = list16;
																								num = 0;
																								continue;
																								IL_05c4:
																								num = 12;
																								continue;
																								IL_075d:
																								list29 = list28;
																								num = 9;
																								continue;
																							}
																							break;
																						}
																						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
																					}
																				}
																				finally
																				{
																					switch (0)
																					{
																					default:
																						((IDisposable)pooledObject7/*cast due to constrained. prefix*/).Dispose();
																						break;
																					}
																				}
																			}
																			}
																		}
																		finally
																		{
																			switch (0)
																			{
																			default:
																				((IDisposable)pooledObject6/*cast due to constrained. prefix*/).Dispose();
																				break;
																			}
																		}
																	}
																	}
																}
																finally
																{
																	switch (0)
																	{
																	default:
																		((IDisposable)pooledObject5/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
																}
															}
															}
														}
														finally
														{
															switch (0)
															{
															default:
																((IDisposable)pooledObject4/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
													}
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
											}
											IL_01c4:
											hashSet2 = hashSet11;
											list4 = list31;
											num = 1;
											break;
											IL_01a6:
											list30 = list32;
											num = 4;
											break;
										}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							IL_00bd:
							list3 = list34;
							list2 = list33;
							num = 1;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((271091155));
			goto IL_0023;
		}

		[AsyncStateMachine(typeof(<StartLoadTask>d__14))]
		public unsafe static ETTask StartLoadTask(this PassiveSkillMgrComponent self, List<string> list, List<PrefetchPSkillGraphJob> prefetchJobs, int curLoaderID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<StartLoadTask>d__14 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.list = list;
				obj.prefetchJobs = prefetchJobs;
				obj.curLoaderID = curLoaderID;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PassiveSkillMgrComponentSystem.<StartLoadTask>d__14*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((396304649), (curLoaderID));
			goto IL_0033;
		}

		internal static void CompleteLoad(this PassiveSkillMgrComponent self, int loaderId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00a7;
			IL_00a7:
			num = 2;
			goto IL_000b;
			IL_000b:
			PassiveSkillMgrComponent passiveSkillMgrComponent2 = default;
			int num3 = default;
			while (true)
			{
				PassiveSkillMgrComponent passiveSkillMgrComponent;
				int num2;
				switch (num)
				{
				case 1:
					passiveSkillMgrComponent2.bInLoading = (byte)num3 != 0;
					return;
				case 0:
					passiveSkillMgrComponent = self;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						passiveSkillMgrComponent2 = passiveSkillMgrComponent;
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 2:
					if (loaderId == self.LoaderID)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					{
						passiveSkillMgrComponent = passiveSkillMgrComponent2;
						num2 = TraceRt.WI((num3), (1452670380 ^ 0x46AD8F3F));
						goto IL_00bf;
					}
					IL_00bf:
					num3 = num2;
					passiveSkillMgrComponent2 = passiveSkillMgrComponent;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((67453391), (loaderId));
			goto IL_00a7;
		}

		public unsafe static void OnBattlePoint(this PassiveSkillMgrComponent self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_060e;
			IL_060e:
			num = 11;
			goto IL_000c;
			IL_000c:
			PassiveSkillMgrComponent passiveSkillMgrComponent14 = default;
			int num23 = default;
			int num5 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent = default;
			int valueOrDefault = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent6 = default;
			EventSystem eventSystem3 = default;
			Scene scene3 = default;
			ref Evt_BattlePointJumpText reference3 = default;
			int teamId = default;
			Evt_BattlePointJumpText evt_BattlePointJumpText = default;
			EAttackResult attackResult = default;
			FP hpDamage = default;
			FP guardDamage = default;
			Scene scene6 = default;
			Unit unit5 = default;
			Unit unit = default;
			int num25 = default;
			int num27 = default;
			BattleScriptComponent battleScriptComponent = default;
			Scene scene5 = default;
			BattlePlayerComponent battlePlayerComponent3 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent5 = default;
			long num10 = default;
			long num19 = default;
			long num20 = default;
			TeamEntity teamEntity2 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent10 = default;
			int num16 = default;
			int valueOrDefault2 = default;
			int num18 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent12 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj4 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_BattlePointJumpText reference2 = default;
			Scene scene12 = default;
			TeamEntity teamEntity3 = default;
			HurtComponent hurtComponent = default;
			CBattlePoint cBattlePoint = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent15 = default;
			long num24 = default;
			int? num3 = default;
			Scene scene11 = default;
			Entity entity = default;
			NumericComponent numericComponent = default;
			EventSystem eventSystem5 = default;
			Scene scene9 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent3 = default;
			int num7 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent8 = default;
			int? num14 = default;
			Unit unit3 = default;
			Unit unit4 = default;
			AttackComponent attackComponent = default;
			object obj7 = default;
			TeamEntity teamEntity = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				PassiveSkillMgrComponent passiveSkillMgrComponent4;
				int num8;
				PassiveSkillMgrComponent passiveSkillMgrComponent9;
				int num13;
				Unit unit2;
				PassiveSkillMgrComponent passiveSkillMgrComponent16;
				long num26;
				PassiveSkillMgrComponent passiveSkillMgrComponent11;
				int num17;
				int? num12;
				EventSystem eventSystem;
				Scene scene;
				ref Evt_BattlePointJumpText reference;
				int num4;
				int? num2;
				object obj2;
				long num9;
				object obj8;
				PassiveSkillMgrComponent passiveSkillMgrComponent13;
				int num21;
				object obj5;
				int num15;
				EventSystem eventSystem4;
				Scene scene8;
				PassiveSkillMgrComponent passiveSkillMgrComponent7;
				long num11;
				object obj6;
				PassiveSkillMgrComponent passiveSkillMgrComponent2;
				int num6;
				switch (num)
				{
				case 27:
					passiveSkillMgrComponent4 = passiveSkillMgrComponent14;
					num8 = num23;
					if (TraceRt.On)
					{
						num5 = num8;
						passiveSkillMgrComponent = passiveSkillMgrComponent4;
						num = 23;
						continue;
					}
					goto IL_0b9b;
				case 29:
					if (self.lastPointEventFrame == valueOrDefault)
					{
						num = 9;
						continue;
					}
					goto IL_04fe;
				case 56:
					passiveSkillMgrComponent9 = passiveSkillMgrComponent6;
					num13 = -2147483648;
					goto IL_0b7b;
				case 17:
				{
					EventSystem eventSystem7 = eventSystem3;
					Scene scene14 = scene3;
					reference3.TeamId = teamId;
					evt_BattlePointJumpText.AttackResult = attackResult;
					evt_BattlePointJumpText.HpDamage = hpDamage;
					evt_BattlePointJumpText.GuardDamage = guardDamage;
					((EventSystem)(eventSystem7)).PublishPresentation((Scene)(scene14), in *(Evt_BattlePointJumpText*)((UIntPtr)(&evt_BattlePointJumpText)));
					goto IL_0751;
				}
				case 25:
					if (self.lastPointEventIsTeam == argv.IsTeam)
					{
						return;
					}
					goto IL_04fe;
				case 11:
					if (argv.EventID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_04fe;
				case 28:
				{
					Scene scene7 = ((Entity)(self)).DomainScene();
					if (scene7 == null)
					{
						scene6 = scene7;
						num = 19;
					}
					else
					{
						scene6 = scene7;
						num = 65;
					}
					continue;
				}
				case 43:
					unit2 = ((Unit)(unit5)).RootUnit;
					if (unit2 == null)
					{
						unit = unit2;
						num = 4;
						continue;
					}
					goto IL_0be7;
				case 38:
					if (argv.EventID != 0)
					{
						num = 62;
						continue;
					}
					return;
				case 60:
					num25 = num27;
					if (self.lastPointEventId == argv.EventID)
					{
						num = 29;
						continue;
					}
					goto IL_04fe;
				case 39:
					((BattleScriptComponent)(battleScriptComponent)).OnBattlePointEvent((argv));
					if (argv.Unit != null)
					{
						num = 32;
						continue;
					}
					goto IL_0751;
				case 61:
				{
					BattlePlayerComponent battlePlayerComponent4 = ((Entity)(scene5)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent4 == null)
					{
						battlePlayerComponent3 = battlePlayerComponent4;
						num = 57;
					}
					else
					{
						battlePlayerComponent3 = battlePlayerComponent4;
						num = 67;
					}
					continue;
				}
				case 55:
					passiveSkillMgrComponent16 = passiveSkillMgrComponent5;
					num26 = TraceRt.WL((num10), (ExprUtility.Multiply((2041855857), (-2122076537))));
					goto IL_0b4b;
				case 5:
				{
					num19 = num20;
					TeamEntity team2 = argv.Team;
					if (team2 == null)
					{
						teamEntity2 = team2;
						num = 18;
					}
					else
					{
						teamEntity2 = team2;
						num = 21;
					}
					continue;
				}
				case 71:
					passiveSkillMgrComponent10.lastPointEventId = num16;
					passiveSkillMgrComponent11 = self;
					num17 = valueOrDefault2;
					if (TraceRt.On)
					{
						num18 = num17;
						passiveSkillMgrComponent12 = passiveSkillMgrComponent11;
						num = 7;
						continue;
					}
					goto IL_0afb;
				case 67:
					num12 = ((BattlePlayerComponent)(battlePlayerComponent3)).FrameIndex;
					goto IL_09c1;
				case 65:
				{
					BattlePlayerComponent battlePlayerComponent2 = ((Entity)(scene6)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent2 == null)
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 42;
					}
					else
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 6;
					}
					continue;
				}
				case 1:
					battleScriptComponent = (BattleScriptComponent)obj4;
					if (battleScriptComponent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 35:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference2;
					num4 = 0;
					goto IL_0c4b;
				case 6:
					num2 = ((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex;
					goto IL_0abd;
				case 33:
				{
					Scene scene15 = ((Entity)(self)).CurrentScene();
					if (scene15 == null)
					{
						scene12 = scene15;
						num = 58;
					}
					else
					{
						scene12 = scene15;
						num = 49;
					}
					continue;
				}
				case 53:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference2;
					num4 = ((TeamEntity)(teamEntity3)).TeamId;
					goto IL_0c4b;
				case 22:
					obj2 = null;
					goto IL_0a77;
				case 69:
					num9 = 0;
					goto IL_09eb;
				case 32:
					attackResult = (EAttackResult)(0);
					hurtComponent = ((Entity)(argv.Unit)).GetComponent<HurtComponent>();
					if (hurtComponent == null)
					{
						obj8 = null;
						goto IL_0bcb;
					}
					num = 63;
					continue;
				case 70:
					Log.LogBattleInfo((BattleLogTag)(14), (string)("GetBattlePoint"), (string)(((CBattlePoint)(cBattlePoint)).Name));
					goto IL_01dd;
				case 20:
					((PassiveSkillMgrComponent)(self)).CommonBattlePointEvent((argv));
					((PassiveSkillMgrComponent)(self)).OnPassiveEvent((argv));
					if (argv.EventID != 0)
					{
						num = 28;
						continue;
					}
					goto IL_01c0;
				case 7:
					passiveSkillMgrComponent11 = passiveSkillMgrComponent12;
					num17 = TraceRt.WI((num18), (164345312));
					goto IL_0afb;
				case 59:
					passiveSkillMgrComponent16 = passiveSkillMgrComponent15;
					num26 = num24;
					if (TraceRt.On)
					{
						num10 = num26;
						passiveSkillMgrComponent5 = passiveSkillMgrComponent16;
						num = 55;
						continue;
					}
					goto IL_0b4b;
				case 36:
				{
					int? num22 = num3;
					valueOrDefault2 = num22.GetValueOrDefault();
					passiveSkillMgrComponent13 = self;
					num21 = argv.EventID;
					if (TraceRt.On)
					{
						num16 = num21;
						passiveSkillMgrComponent10 = passiveSkillMgrComponent13;
						num = 52;
						continue;
					}
					goto IL_0adb;
				}
				case 48:
					if (((CBattlePoint)(cBattlePoint)).EvtId != 0)
					{
						num = 70;
						continue;
					}
					goto IL_01dd;
				case 9:
					if (self.lastPointEventUnitId == num19)
					{
						num = 14;
						continue;
					}
					goto IL_04fe;
				case 45:
					obj2 = ((Entity)(scene11)).GetComponent<BattleScriptComponent>();
					goto IL_0a77;
				case 26:
					obj5 = ((Entity)(entity)).GetComponent<NumericComponent>();
					goto IL_0bf5;
				case 63:
					obj8 = ((HurtComponent)(hurtComponent)).AttackInfo.Attacker;
					goto IL_0bcb;
				case 21:
					num15 = ((TeamEntity)(teamEntity2)).TeamId;
					goto IL_0a15;
				case 24:
					hpDamage = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(31));
					guardDamage = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(32));
					goto IL_0780;
				case 44:
					eventSystem4 = eventSystem5;
					scene8 = ((Entity)(self)).DomainScene();
					goto IL_0c13;
				case 54:
				{
					EventSystem eventSystem6 = eventSystem5;
					Scene scene13 = scene9;
					evt_BattlePointJumpText = new Evt_BattlePointJumpText
					{
						Tags = ((CBattlePoint)(cBattlePoint)).Tags,
						EventID = argv.EventID,
						Team = argv.Team,
						Unit = argv.Unit,
						UnitId = ((Unit)(argv.Unit)).LogicId
					};
					TeamEntity team3 = argv.Team;
					if (team3 == null)
					{
						teamEntity3 = team3;
						reference2 = ref evt_BattlePointJumpText;
						scene2 = scene13;
						eventSystem2 = eventSystem6;
						num = 35;
					}
					else
					{
						teamEntity3 = team3;
						reference2 = ref evt_BattlePointJumpText;
						scene2 = scene13;
						eventSystem2 = eventSystem6;
						num = 53;
					}
					continue;
				}
				case 4:
					unit2 = unit5;
					goto IL_0be7;
				case 47:
					passiveSkillMgrComponent3.lastPointEventIsTeam = (byte)num7 != 0;
					goto IL_01c0;
				case 3:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 48;
						continue;
					}
					return;
				case 14:
					if (self.lastPointEventTeamId == num25)
					{
						num = 25;
						continue;
					}
					goto IL_04fe;
				case 62:
					Log.LogBattleInfo((BattleLogTag)(0x7FE0CA88 ^ 2145438343), (argv.EventID));
					return;
				case 30:
					passiveSkillMgrComponent7 = passiveSkillMgrComponent8;
					num11 = 0;
					goto IL_0b2b;
				case 0:
				{
					int? num22 = num14;
					valueOrDefault = num22.GetValueOrDefault();
					Unit unit7 = argv.Unit;
					if (unit7 == null)
					{
						unit3 = unit7;
						num = 69;
					}
					else
					{
						unit3 = unit7;
						num = 46;
					}
					continue;
				}
				case 52:
					passiveSkillMgrComponent13 = passiveSkillMgrComponent10;
					num21 = TraceRt.WI((num16), (197980467));
					goto IL_0adb;
				case 16:
				{
					passiveSkillMgrComponent12.lastPointEventFrame = num18;
					Unit unit6 = argv.Unit;
					if (unit6 == null)
					{
						unit4 = unit6;
						passiveSkillMgrComponent8 = self;
						num = 30;
					}
					else
					{
						unit4 = unit6;
						passiveSkillMgrComponent8 = self;
						num = 40;
					}
					continue;
				}
				case 2:
					attackComponent = ((Entity)(unit)).GetComponent<AttackComponent>();
					if (attackComponent != null)
					{
						num = 51;
						continue;
					}
					goto IL_04a1;
				case 49:
					obj6 = ((Entity)(scene12)).GetComponent<BattleScriptComponent>();
					goto IL_0a3f;
				case 50:
					unit5 = (Unit)obj7;
					if (unit5 != null)
					{
						num = 43;
						continue;
					}
					goto IL_04a1;
				case 18:
					num15 = -2147483648;
					goto IL_0a15;
				case 58:
					obj6 = null;
					goto IL_0a3f;
				case 37:
				{
					Scene scene10 = ((Entity)(self)).DomainScene();
					if (scene10 == null)
					{
						scene11 = scene10;
						num = 22;
					}
					else
					{
						scene11 = scene10;
						num = 45;
					}
					continue;
				}
				case 64:
					passiveSkillMgrComponent9 = passiveSkillMgrComponent6;
					num13 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_0b7b;
				case 57:
					num12 = null;
					goto IL_09c1;
				case 68:
					num12 = null;
					goto IL_09c1;
				case 40:
					passiveSkillMgrComponent7 = passiveSkillMgrComponent8;
					num11 = ((Unit)(unit4)).Id;
					goto IL_0b2b;
				case 31:
					eventSystem4 = Singleton<EventSystem>.Instance;
					scene8 = ((Entity)(self)).CurrentScene();
					if (scene8 == null)
					{
						scene9 = scene8;
						eventSystem5 = eventSystem4;
						num = 44;
						continue;
					}
					goto IL_0c13;
				case 34:
					passiveSkillMgrComponent2 = passiveSkillMgrComponent3;
					num6 = TraceRt.WI((num7), (347488263));
					goto IL_0bbb;
				case 15:
				{
					passiveSkillMgrComponent5.lastPointEventUnitId = num10;
					TeamEntity team = argv.Team;
					if (team == null)
					{
						teamEntity = team;
						passiveSkillMgrComponent6 = self;
						num = 56;
					}
					else
					{
						teamEntity = team;
						passiveSkillMgrComponent6 = self;
						num = 64;
					}
					continue;
				}
				case 46:
					num9 = ((Unit)(unit3)).Id;
					goto IL_09eb;
				case 23:
					passiveSkillMgrComponent4 = passiveSkillMgrComponent;
					num8 = TraceRt.WI((num5), (330320867));
					goto IL_0b9b;
				case 13:
				{
					Scene scene4 = ((Entity)(self)).DomainScene();
					if (scene4 == null)
					{
						scene5 = scene4;
						num = 68;
					}
					else
					{
						scene5 = scene4;
						num = 61;
					}
					continue;
				}
				case 66:
					passiveSkillMgrComponent.lastPointEventTeamId = num5;
					passiveSkillMgrComponent2 = self;
					num6 = (argv.IsTeam ? 1 : 0);
					if (TraceRt.On)
					{
						num7 = num6;
						passiveSkillMgrComponent3 = passiveSkillMgrComponent2;
						num = 34;
						continue;
					}
					goto IL_0bbb;
				case 8:
					hpDamage = FP.Zero;
					guardDamage = FP.Zero;
					entity = ((Entity)(argv.Unit)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					if (entity == null)
					{
						obj5 = null;
						goto IL_0bf5;
					}
					num = 26;
					continue;
				case 10:
					obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 37;
						continue;
					}
					goto IL_0a77;
				case 41:
					numericComponent = (NumericComponent)obj;
					if (numericComponent != null)
					{
						num = 24;
						continue;
					}
					goto IL_0780;
				case 42:
					num2 = null;
					goto IL_0abd;
				case 19:
					num2 = null;
					goto IL_0abd;
				case 51:
					{
						attackResult = ((AttackComponent)(attackComponent)).AttackResult;
						goto IL_04a1;
					}
					IL_0abd:
					num3 = num2;
					num = 36;
					continue;
					IL_0c4b:
					teamId = num4;
					reference3 = ref reference;
					scene3 = scene;
					eventSystem3 = eventSystem;
					num = 17;
					continue;
					IL_0be7:
					unit = unit2;
					num = 2;
					continue;
					IL_0bbb:
					num7 = num6;
					passiveSkillMgrComponent3 = passiveSkillMgrComponent2;
					num = 47;
					continue;
					IL_0b9b:
					num5 = num8;
					passiveSkillMgrComponent = passiveSkillMgrComponent4;
					num = 66;
					continue;
					IL_09c1:
					num14 = num12;
					num = 0;
					continue;
					IL_0a3f:
					obj3 = obj6;
					num = 10;
					continue;
					IL_04fe:
					num = 33;
					continue;
					IL_04a1:
					num = 8;
					continue;
					IL_0afb:
					num18 = num17;
					passiveSkillMgrComponent12 = passiveSkillMgrComponent11;
					num = 16;
					continue;
					IL_0b2b:
					num24 = num11;
					passiveSkillMgrComponent15 = passiveSkillMgrComponent7;
					num = 59;
					continue;
					IL_0b4b:
					num10 = num26;
					passiveSkillMgrComponent5 = passiveSkillMgrComponent16;
					num = 15;
					continue;
					IL_0c13:
					scene9 = scene8;
					eventSystem5 = eventSystem4;
					num = 54;
					continue;
					IL_0780:
					num = 31;
					continue;
					IL_0a15:
					num27 = num15;
					num = 60;
					continue;
					IL_0bf5:
					obj = obj5;
					num = 41;
					continue;
					IL_0751:
					num = 38;
					continue;
					IL_0adb:
					num16 = num21;
					passiveSkillMgrComponent10 = passiveSkillMgrComponent13;
					num = 71;
					continue;
					IL_01c0:
					num = 39;
					continue;
					IL_01dd:
					num = 20;
					continue;
					IL_0bcb:
					obj7 = obj8;
					num = 50;
					continue;
					IL_0b7b:
					num23 = num13;
					passiveSkillMgrComponent14 = passiveSkillMgrComponent9;
					num = 27;
					continue;
					IL_09eb:
					num20 = num9;
					num = 5;
					continue;
					IL_0a77:
					obj4 = obj2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((104738160));
			goto IL_060e;
		}

		public static void CommonBattlePointEvent(this PassiveSkillMgrComponent self, Evt_PointEvent args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0054;
			IL_0054:
			num = 13;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			long num3 = default;
			CBattlePoint cBattlePoint = default;
			CCommonBattlePointEvent cCommonBattlePointEvent = default;
			int num5 = default;
			Entity entity = default;
			Unit unit = default;
			EBPType eBPType = default;
			CBattlePointEvent cBattlePointEvent = default;
			Unit unit2 = default;
			while (true)
			{
				int num4;
				long num6;
				switch (num)
				{
				case 1:
					Log.LogBattleInfo((BattleLogTag)(num2), (num3), (args.EventID), (string)(((CBattlePoint)(cBattlePoint)).Name));
					cCommonBattlePointEvent = ((TbCommonBattlePointEvent)(((Tables)(CfgManager.tables)).TbCommonBattlePointEvent)).GetOrDefault((args.EventID));
					if (cCommonBattlePointEvent != null)
					{
						num = 5;
						continue;
					}
					goto IL_0431;
				case 3:
					num4 = num5;
					num6 = -1;
					goto IL_026d;
				case 4:
				{
					int num7 = 14;
					if (entity == null)
					{
						num5 = num7;
						num = 3;
					}
					else
					{
						num5 = num7;
						num = 10;
					}
					continue;
				}
				case 11:
					unit = args.Unit;
					entity = unit;
					eBPType = ((CBattlePoint)(cBattlePoint)).Type;
					num = ((eBPType == EBPType.Character) ? 8 : 7);
					continue;
				case 9:
					num = ((args.Unit == null) ? 14 : 11);
					continue;
				case 8:
					entity = unit;
					goto IL_01de;
				case 0:
					Log.LogBattleInfo((BattleLogTag)(14), (string)("No Unit"), (args.EventID), (string)(((CBattlePoint)(cBattlePoint)).Name));
					return;
				case 7:
					if (eBPType == (EBPType)(1))
					{
						num = 2;
						continue;
					}
					goto IL_01de;
				case 6:
					Log.LogBattleInfo((BattleLogTag)(14), (string)("Id Error"), (args.EventID));
					return;
				case 14:
					if (args.EventID != 0)
					{
						num = 0;
						continue;
					}
					return;
				case 13:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((args.EventID));
					num = ((cBattlePoint == null) ? 6 : 9);
					continue;
				case 10:
					num4 = num5;
					num6 = ((Entity)(entity)).Id;
					goto IL_026d;
				case 2:
					entity = args.Team;
					goto IL_01de;
				case 5:
					{
						List<CConditionTask>.Enumerator enumerator = ((CCommonBattlePointEvent)(cCommonBattlePointEvent)).ConditionList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02af:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0299;
										}
										num = 0;
										continue;
									}
									CConditionTask current = enumerator.Current;
									if (!TaskExtension.CheckCondition((IUniAgent)(unit), (ConditionTask)(current)))
									{
										return;
									}
									goto IL_02af;
									continue;
									end_IL_0299:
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
						List<CActionTask>.Enumerator enumerator2 = ((CCommonBattlePointEvent)(cCommonBattlePointEvent)).ActionList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0387:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_034e;
										}
										num = 0;
										continue;
									}
									CActionTask current2 = enumerator2.Current;
									TaskExtension.ExecuteActionTask((IUniAgent)(entity as IUniAgent), (CActionTask)(current2));
									goto IL_0387;
									continue;
									end_IL_034e:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0431;
					}
					IL_0431:
					if (unit != null)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								cBattlePointEvent = ((TbBattlePointEvent)(((Tables)(CfgManager.tables)).TbBattlePointEvent)).Get((((Unit)(unit)).ConfigId), (args.EventID));
								if (cBattlePointEvent != null)
								{
									goto IL_0428;
								}
								break;
							case 1:
							{
								_ = args.IsTeam;
								List<CConditionTask>.Enumerator enumerator = ((CBattlePointEvent)(cBattlePointEvent)).ConditionList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_049d:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_045c;
												}
												num = 1;
												continue;
											}
											CConditionTask current3 = enumerator.Current;
											if (!TaskExtension.CheckCondition((IUniAgent)(unit), (ConditionTask)(current3)))
											{
												return;
											}
											goto IL_049d;
											continue;
											end_IL_045c:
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
								List<CActionTask>.Enumerator enumerator2 = ((CBattlePointEvent)(cBattlePointEvent)).ActionList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_052d:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0511;
												}
												num = 0;
												continue;
											}
											CActionTask current4 = enumerator2.Current;
											TaskExtension.ExecuteActionTask((IUniAgent)(entity as IUniAgent), (CActionTask)(current4));
											goto IL_052d;
											continue;
											end_IL_0511:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							}
							break;
							IL_0428:
							num = 1;
						}
					}
					num = 3;
					while (true)
					{
						switch (num)
						{
						default:
							if (!args.IsTeam && unit != null)
							{
								num = 1;
								continue;
							}
							return;
						case 0:
							if (args.EventID == BPDef.OnFocus)
							{
								num = 5;
								continue;
							}
							return;
						case 1:
							if (((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((Unit)(unit)).ConfigId)) != null)
							{
								num = 2;
								continue;
							}
							return;
						case 2:
							unit2 = ((Entity)(unit)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) as Unit;
							if (args.EventID == BPDef.OnCrush)
							{
								num = 4;
								continue;
							}
							break;
						case 5:
							((HurtComponent)(((Entity)(unit2)).GetComponent<HurtComponent>())).CacheFocus = (((byte)(1))) != 0;
							return;
						case 4:
							((HurtComponent)(((Entity)(unit2)).GetComponent<HurtComponent>())).CacheCrush = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							break;
						}
						num = 0;
					}
					IL_026d:
					num3 = num6;
					num2 = num4;
					num = 1;
					continue;
					IL_01de:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((18795490));
			goto IL_0054;
		}

		public unsafe static void OnPassiveEvent<T>(this PassiveSkillMgrComponent self, T argv)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((-260424211), (-1163011649))));
			}
			((PassiveSkillMgrComponent)(self)).TryFreshPSkillCache();
			List<PassiveSkillInstance> list = default;
			using (ListPool<PassiveSkillInstance>.Get(out *(List<PassiveSkillInstance>*)((UIntPtr)(&list))))
			{
				List<PassiveSkillInstance> list2 = list;
				List<PassiveSkillInstance> allSkillList_Cache = self.AllSkillList_Cache;
				if (TraceRt.On)
				{
					TraceRt.WS((266594178));
				}
				list2.AddRange(allSkillList_Cache);
				foreach (PassiveSkillInstance item in list)
				{
					if (item != null && ((PassiveSkillInstance)(item)).buff != null && ((PassiveSkillInstance)(item)).CanTriggerEvent())
					{
						((Entity)(item)).GetComponent<EventDispatcherComponent>()?.FireLogicAndViewLocalEvent(argv);
					}
				}
			}
		}

		public unsafe static void OnPassiveUpdate(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				((PassiveSkillMgrComponent)(self)).TryFreshPSkillCache();
				List<PassiveSkillInstance> list = default;
				PooledObject<List<PassiveSkillInstance>> pooledObject = ListPool<PassiveSkillInstance>.Get(out *(List<PassiveSkillInstance>*)((UIntPtr)(&list)));
				try
				{
					num = 0;
					List<PassiveSkillInstance> list2 = default;
					List<PassiveSkillInstance> list3 = default;
					PassiveSkillInstance current = default;
					while (true)
					{
						List<PassiveSkillInstance> list4;
						List<PassiveSkillInstance> list5;
						switch (num)
						{
						case 1:
							list4 = list2;
							list5 = list3;
							TraceRt.WS((0x6902155A ^ 1900872747));
							goto IL_00c2;
						default:
							list4 = list;
							list5 = self.AllSkillList_Cache;
							if (TraceRt.On)
							{
								list3 = list5;
								list2 = list4;
								num = 1;
								break;
							}
							goto IL_00c2;
						case 2:
							{
								list2.AddRange(list3);
								List<PassiveSkillInstance>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 0:
												((PassiveSkillInstance)(current)).Update();
												break;
											case 2:
												if (((PassiveSkillInstance)(current)).buff != null)
												{
													num = 0;
													continue;
												}
												break;
											case 3:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												return;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num = 2;
													continue;
												}
												break;
											}
											break;
										}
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
							IL_00c2:
							list3 = list5;
							list2 = list4;
							num = 2;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((512753008));
			goto IL_003a;
		}

		public static void TryFreshPSkillCache(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00b5;
			IL_00b5:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<PassiveSkillInstance> list2 = default;
			int num2 = default;
			int num3 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent = default;
			while (true)
			{
				List<PassiveSkillInstance> list;
				switch (num)
				{
				case 4:
					list2.Clear();
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_020e;
				case 2:
					list = list2;
					TraceRt.WS((495784607));
					goto IL_00cc;
				case 3:
					if (self.bAllSkillListDirty)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					list = self.AllSkillList_Cache;
					if (TraceRt.On)
					{
						list2 = list;
						num = 2;
						continue;
					}
					goto IL_00cc;
				case 0:
					{
						List<PassiveSlot>.Enumerator enumerator = self.SlotDic[(EPSkillSlotType)num2].GetEnumerator();
						try
						{
							while (true)
							{
								IL_0130:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00f2;
										}
										num = 0;
										continue;
									}
									((PassiveSlot)(enumerator.Current)).GetAllSkill((List<PassiveSkillInstance>)(self.AllSkillList_Cache));
									goto IL_0130;
									continue;
									end_IL_00f2:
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
						num = 4;
						goto IL_016b;
					}
					IL_020e:
					num = 0;
					goto IL_016b;
					IL_016b:
					while (true)
					{
						PassiveSkillMgrComponent passiveSkillMgrComponent2;
						int num4;
						switch (num)
						{
						case 3:
							InsertionSort.Sort<PassiveSkillInstance, PassiveSkillMgrComponentSystem.PassiveSkillEntityComparer>((IList<PassiveSkillInstance>)(self.AllSkillList_Cache));
							passiveSkillMgrComponent2 = self;
							num4 = 0;
							if (TraceRt.On)
							{
								num3 = num4;
								passiveSkillMgrComponent = passiveSkillMgrComponent2;
								num = 1;
								continue;
							}
							goto IL_0228;
						case 1:
							passiveSkillMgrComponent2 = passiveSkillMgrComponent;
							num4 = TraceRt.WI((num3), (464661494));
							goto IL_0228;
						case 0:
							goto IL_01da;
						case 2:
							{
								passiveSkillMgrComponent.bAllSkillListDirty = (byte)num3 != 0;
								return;
							}
							IL_0228:
							num3 = num4;
							passiveSkillMgrComponent = passiveSkillMgrComponent2;
							num = 2;
							continue;
						}
						break;
						IL_01da:
						if (num2 >= 4)
						{
							num = 3;
							continue;
						}
						goto IL_00a1;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_020e;
					IL_00a1:
					num = 0;
					continue;
					IL_00cc:
					list2 = list;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((289989941));
			goto IL_00b5;
		}

		public static void SetPSkillCacheDirty(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0085;
			IL_0085:
			num = 5;
			goto IL_0008;
			IL_0008:
			List<PassiveSkillInstance> list = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent = default;
			int num2 = default;
			while (true)
			{
				List<PassiveSkillInstance> list2;
				PassiveSkillMgrComponent passiveSkillMgrComponent2;
				int num3;
				switch (num)
				{
				case 2:
					list2 = list;
					TraceRt.WS((179363278));
					goto IL_00b7;
				case 5:
					list2 = self.AllSkillList_Cache;
					if (TraceRt.On)
					{
						list = list2;
						num = 2;
						continue;
					}
					goto IL_00b7;
				case 3:
					passiveSkillMgrComponent2 = passiveSkillMgrComponent;
					num3 = TraceRt.WI((num2), (260111599));
					goto IL_00d0;
				case 0:
					list.Clear();
					passiveSkillMgrComponent2 = self;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						passiveSkillMgrComponent = passiveSkillMgrComponent2;
						num = 3;
						continue;
					}
					goto IL_00d0;
				case 4:
					{
						passiveSkillMgrComponent.bAllSkillListDirty = (byte)num2 != 0;
						return;
					}
					IL_00d0:
					num2 = num3;
					passiveSkillMgrComponent = passiveSkillMgrComponent2;
					num = 4;
					continue;
					IL_00b7:
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((524189724));
			goto IL_0085;
		}

		private static void CollectCompletedPrefetchJobs(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0095;
			IL_0095:
			num = 6;
			goto IL_000c;
			IL_000c:
			int num5 = default;
			List<PrefetchPSkillGraphJob> pendingPrefetchJobs = default;
			List<PrefetchPSkillGraphJob> list2 = default;
			int num8 = default;
			int num7 = default;
			int num11 = default;
			Dictionary<int, Stack<VGame.Battle.Model.BuffGraph>> dictionary2 = default;
			int num3 = default;
			Stack<VGame.Battle.Model.BuffGraph> stack4 = default;
			Stack<VGame.Battle.Model.BuffGraph> value = default;
			PrefetchPSkillGraphJob prefetchPSkillGraphJob = default;
			VGame.Battle.Model.BuffGraph graph = default;
			Stack<VGame.Battle.Model.BuffGraph> stack2 = default;
			VGame.Battle.Model.BuffGraph buffGraph2 = default;
			PrefetchPSkillGraphJob prefetchPSkillGraphJob2 = default;
			int num9 = default;
			List<PrefetchPSkillGraphJob> list3 = default;
			while (true)
			{
				List<PrefetchPSkillGraphJob> list;
				int num4;
				int num6;
				Dictionary<int, Stack<VGame.Battle.Model.BuffGraph>> dictionary;
				int num2;
				Stack<VGame.Battle.Model.BuffGraph> stack3;
				Stack<VGame.Battle.Model.BuffGraph> stack;
				VGame.Battle.Model.BuffGraph buffGraph;
				List<PrefetchPSkillGraphJob> list4;
				int num10;
				PrefetchPSkillGraphJob prefetchPSkillGraphJob3;
				switch (num)
				{
				case 14:
					if (num5 < pendingPrefetchJobs.Count)
					{
						num = 11;
						continue;
					}
					return;
				case 18:
					list = list2;
					num4 = num8;
					num6 = num7;
					TraceRt.WS((1363942193 ^ 0x4684838F));
					goto IL_037b;
				case 7:
					num = ((num11 >= pendingPrefetchJobs.Count) ? 14 : 1);
					continue;
				case 16:
					dictionary = dictionary2;
					num2 = num3;
					stack3 = stack4;
					TraceRt.WS((0x29B69BFC ^ 674434751));
					goto IL_0313;
				case 10:
					value = new Stack<VGame.Battle.Model.BuffGraph>();
					dictionary = self.PSkillGraphCache;
					num2 = prefetchPSkillGraphJob.graphId;
					stack3 = value;
					if (TraceRt.On)
					{
						stack4 = stack3;
						num3 = num2;
						dictionary2 = dictionary;
						num = 16;
						continue;
					}
					goto IL_0313;
				case 8:
					graph = prefetchPSkillGraphJob.Graph;
					if (graph != null)
					{
						num = 19;
						continue;
					}
					goto IL_0080;
				case 5:
					num5 = 0;
					num11 = 0;
					goto IL_0089;
				case 13:
					dictionary2.Add(num3, stack4);
					goto IL_01aa;
				case 17:
					list2.RemoveRange(num8, num7);
					return;
				case 9:
					num11 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0089;
				case 4:
					stack2.Push(buffGraph2);
					goto IL_0080;
				case 1:
					prefetchPSkillGraphJob = pendingPrefetchJobs[num11];
					num = ((!((DeserializeJobBase)(prefetchPSkillGraphJob)).IsCompleted) ? 2 : 8);
					continue;
				case 0:
					stack = stack2;
					buffGraph = buffGraph2;
					TraceRt.WS((300122881));
					goto IL_0335;
				case 2:
					list4 = pendingPrefetchJobs;
					num10 = num5;
					prefetchPSkillGraphJob3 = prefetchPSkillGraphJob;
					if (TraceRt.On)
					{
						prefetchPSkillGraphJob2 = prefetchPSkillGraphJob3;
						num9 = num10;
						list3 = list4;
						num = 20;
						continue;
					}
					goto IL_0357;
				case 20:
					list4 = list3;
					num10 = num9;
					prefetchPSkillGraphJob3 = prefetchPSkillGraphJob2;
					TraceRt.WS((241756155));
					goto IL_0357;
				case 15:
					list3[num9] = prefetchPSkillGraphJob2;
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0080;
				case 19:
					if (!self.PSkillGraphCache.TryGetValue(prefetchPSkillGraphJob.graphId, out value))
					{
						num = 10;
						continue;
					}
					goto IL_01aa;
				case 11:
					list = pendingPrefetchJobs;
					num4 = num5;
					num6 = ExprUtility.Subtract((pendingPrefetchJobs.Count), (num5));
					if (TraceRt.On)
					{
						num7 = num6;
						num8 = num4;
						list2 = list;
						num = 18;
						continue;
					}
					goto IL_037b;
				case 6:
					pendingPrefetchJobs = self.PendingPrefetchJobs;
					if (pendingPrefetchJobs.Count == 0)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					{
						stack = value;
						buffGraph = graph;
						if (TraceRt.On)
						{
							buffGraph2 = buffGraph;
							stack2 = stack;
							num = 0;
							continue;
						}
						goto IL_0335;
					}
					IL_0080:
					num = 9;
					continue;
					IL_0313:
					stack4 = stack3;
					num3 = num2;
					dictionary2 = dictionary;
					num = 13;
					continue;
					IL_0357:
					prefetchPSkillGraphJob2 = prefetchPSkillGraphJob3;
					num9 = num10;
					list3 = list4;
					num = 15;
					continue;
					IL_0335:
					buffGraph2 = buffGraph;
					stack2 = stack;
					num = 4;
					continue;
					IL_037b:
					num7 = num6;
					num8 = num4;
					list2 = list;
					num = 17;
					continue;
					IL_01aa:
					num = 3;
					continue;
					IL_0089:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((170577505));
			goto IL_0095;
		}

		public static VGame.Battle.Model.BuffGraph TakePrefetchedPSkillGraph(this PassiveSkillMgrComponent self, int graphId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 5;
			goto IL_0008;
			IL_0008:
			Stack<VGame.Battle.Model.BuffGraph> stack = default;
			Stack<VGame.Battle.Model.BuffGraph> value = default;
			while (true)
			{
				Stack<VGame.Battle.Model.BuffGraph> stack2;
				switch (num)
				{
				case 0:
					stack2 = stack;
					TraceRt.WS((106343171 ^ 0x4ADF563));
					goto IL_00bb;
				case 1:
					stack2 = value;
					if (TraceRt.On)
					{
						stack = stack2;
						num = 0;
						continue;
					}
					goto IL_00bb;
				case 2:
					if (value.Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ad;
				case 5:
					PassiveSkillMgrComponentSystem.CollectCompletedPrefetchJobs((PassiveSkillMgrComponent)(self));
					if (self.PSkillGraphCache.TryGetValue(graphId, out value))
					{
						num = 2;
						continue;
					}
					goto IL_00ad;
				case 3:
					{
						return stack.Pop();
					}
					IL_00bb:
					stack = stack2;
					num = 3;
					continue;
					IL_00ad:
					return null;
				}
				break;
			}
			TraceRt.E1((485370759), (graphId));
			goto IL_0063;
		}

		public static bool DrainWaitInvokePSkills(this PassiveSkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0096;
			IL_0096:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 8:
				{
					int num3 = num2;
					num2 = num3 + (1);
					if (num3 >= 64)
					{
						goto IL_005e;
					}
					num = 2;
					continue;
				}
				case 6:
					num = ((self == null) ? 7 : 5);
					continue;
				case 2:
					if (!((PassiveSkillMgrComponent)(self)).TickInvokePSkill())
					{
						num = 1;
						continue;
					}
					goto IL_00e6;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e6;
				case 4:
					if (((PassiveSkillMgrComponent)(self)).HasPskillWaitInvoke())
					{
						num = 8;
						continue;
					}
					goto IL_005e;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					{
						return (((PassiveSkillMgrComponent)(self)).HasPskillWaitInvoke() ? 1 : 0) == 0;
					}
					IL_00e6:
					num = 4;
					continue;
					IL_005e:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((73960554));
			goto IL_0096;
		}

		public unsafe static PassiveSkillInstance AddPassiveByID(this PassiveSkillMgrComponent self, Entity owner, int confID, int level = 1, bool bDebug = false, PassiveSkillInstance ownerSkill = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 0;
			goto IL_0009;
			IL_0009:
			PassiveSkill passiveSkill = default;
			List<Entity> list = default;
			Unit unit3 = default;
			Unit unit2 = default;
			List<Entity> list6 = default;
			List<Entity> list4 = default;
			List<Entity> list2 = default;
			List<Unit> list3 = default;
			Unit unit4 = default;
			List<Entity> list8 = default;
			Entity entity = default;
			List<Entity> list7 = default;
			TeamEntity teamEntity = default;
			PassiveSlot passiveSlot = default;
			Entity current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					PassiveSkillInfo passiveSkillInfo = new PassiveSkillInfo
					{
						skillID = confID,
						level = level
					};
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((confID), (level));
					if (passiveSkill != null)
					{
						goto IL_00a2;
					}
					goto IL_05d9;
				}
				case 1:
					{
						BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
						EPSkillSlotType ePSkillSlotType = (EPSkillSlotType)(0);
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 13;
							while (true)
							{
								List<Entity> list5;
								Unit unit;
								List<Entity> list11;
								Unit unit5;
								List<Entity> list12;
								Entity entity2;
								List<Entity> list13;
								List<Entity> list9;
								List<Unit> list10;
								switch (num)
								{
								case 4:
									if (((Unit)(((Unit)(unit3)).RootUnit)).Type == (EEntityType)ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 2;
										continue;
									}
									goto IL_027b;
								case 2:
									list5 = list;
									unit = unit3;
									if (TraceRt.On)
									{
										unit2 = unit;
										list6 = list5;
										num = 18;
										continue;
									}
									goto IL_043a;
								case 10:
								{
									list4.Clear();
									EPSkillType ePSkillType = ((PassiveSkill)(passiveSkill)).Type;
									switch (ExprUtility.Subtract(((int)ePSkillType), (2)))
									{
									case 2:
										num = 17;
										continue;
									case 1:
									case 5:
									case 6:
										num = 3;
										continue;
									case 0:
									case 3:
									case 4:
										num = 6;
										continue;
									}
									goto IL_0343;
								}
								case 1:
									list2.AddRange(list3);
									goto IL_027b;
								case 17:
									ePSkillSlotType = (EPSkillSlotType)3;
									list11 = list;
									unit5 = ((BattleScriptComponent)(battleScriptComponent)).GetDirector();
									if (TraceRt.On)
									{
										unit4 = unit5;
										list8 = list11;
										num = 8;
										continue;
									}
									goto IL_03fa;
								case 3:
									ePSkillSlotType = (EPSkillSlotType)2;
									list12 = list;
									entity2 = ((Entity)(owner)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									if (TraceRt.On)
									{
										entity = entity2;
										list7 = list12;
										num = 11;
										continue;
									}
									goto IL_045a;
								case 7:
									list13 = list4;
									TraceRt.WS((190297623));
									goto IL_03dc;
								case 15:
									list9 = list2;
									list10 = list3;
									TraceRt.WS((320776165));
									goto IL_041a;
								default:
									list13 = list;
									if (TraceRt.On)
									{
										list4 = list13;
										num = 7;
										continue;
									}
									goto IL_03dc;
								case 11:
									list12 = list7;
									entity2 = entity;
									TraceRt.WS((50618071));
									goto IL_045a;
								case 8:
									list11 = list8;
									unit5 = unit4;
									TraceRt.WS((389240556));
									goto IL_03fa;
								case 19:
									list9 = list;
									list10 = ((TeamEntity)(teamEntity)).TeamMember;
									if (TraceRt.On)
									{
										list3 = list10;
										list2 = list9;
										num = 15;
										continue;
									}
									goto IL_041a;
								case 0:
									list6.Add(unit2);
									goto IL_027b;
								case 16:
									list8.Add(unit4);
									goto IL_0343;
								case 5:
									list7.Add(entity);
									goto IL_0343;
								case 14:
									unit3 = owner as Unit;
									if (unit3 != null)
									{
										num = 4;
										continue;
									}
									goto IL_027b;
								case 9:
									ePSkillSlotType = (EPSkillSlotType)(1);
									goto IL_0343;
								case 18:
									list5 = list6;
									unit = unit2;
									TraceRt.WS((156918993));
									goto IL_043a;
								case 6:
									teamEntity = owner as TeamEntity;
									num = ((teamEntity == null) ? 14 : 19);
									continue;
								case 12:
									{
										List<Entity>.Enumerator enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0566:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 2:
														passiveSlot = ((PassiveSlotComponent)(((Entity)(current)).GetComponent<PassiveSlotComponent>())).GetSlot((EPSkillSlotType)((int)ePSkillSlotType));
														if (passiveSlot != null)
														{
															num = ((ownerSkill == null) ? 4 : 3);
															continue;
														}
														break;
													case 1:
														if (!enumerator.MoveNext())
														{
															goto end_IL_047f;
														}
														num = 0;
														continue;
													case 3:
														return ((PassiveSlot)(passiveSlot)).AddPassiveByID((confID), (level), (((PassiveSkillInstance)(ownerSkill)).skill), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
													case 4:
														return ((PassiveSlot)(passiveSlot)).AddPassiveByID((confID), (level), (default), (((byte)(0))) != 0);
													default:
														current = enumerator.Current;
														if (current != null)
														{
															num = 2;
															continue;
														}
														break;
													}
													goto IL_0566;
													continue;
													end_IL_047f:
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
										break;
									}
									IL_0343:
									num = 12;
									continue;
									IL_027b:
									num = 9;
									continue;
									IL_041a:
									list3 = list10;
									list2 = list9;
									num = 1;
									continue;
									IL_03dc:
									list4 = list13;
									num = 10;
									continue;
									IL_043a:
									unit2 = unit;
									list6 = list5;
									num = 0;
									continue;
									IL_045a:
									entity = entity2;
									list7 = list12;
									num = 5;
									continue;
									IL_03fa:
									unit4 = unit5;
									list8 = list11;
									num = 16;
									continue;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_05d9;
					}
					IL_05d9:
					return null;
				}
				break;
				IL_00a2:
				num = 1;
			}
			TraceRt.E3((ExprUtility.Multiply((-2039729089), (1462864139))), (confID), (level), (bDebug ? 1 : 0));
			goto IL_001e;
		}
	}
}
