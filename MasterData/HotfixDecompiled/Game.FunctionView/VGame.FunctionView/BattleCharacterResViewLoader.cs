namespace VGame.FunctionView
{
	public static class BattleCharacterResViewLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BuildAndPostAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleBackupResComponent self;

			public BattleCharacterLoad load;

			public int count;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask<BattleCharacterInstall> eTTask = default;
					BattleCharacterInstall battleCharacterInstall2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<BattleCharacterInstall>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<BattleCharacterInstall>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						case 1:
							battleCharacterInstall2 = ((ETTask<BattleCharacterInstall>)(eTTask)).GetResult();
							num2 = ((battleCharacterInstall2 != null) ? 4 : 0);
							continue;
						default:
							eTTask = ((ETTask<BattleCharacterInstall>)(BattleCharacterResViewLoader.ParseAsync((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (BattleResSink)(null), (count), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<BattleCharacterInstall>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00bd;
						case 4:
							{
								Scene scene = ((Entity)(self)).DomainScene();
								BattleCharacterInstall battleCharacterInstall = battleCharacterInstall2;
								TraceRt.ViewEnter((249255702));
								BattleAPI.InstallCharacterData((Scene)(scene), (BattleCharacterInstall)(battleCharacterInstall));
								TraceRt.ViewExit();
								load.PostMs = BattleBackupResComponentSystem.NowMs();
								BattleCharacterLoadsSystem.AddLogicCopies((load.CharacterId), (count));
								Log.Info((string)(ZString.Format((string)("[BackupRes] 交出角色 {0} 逻辑数据，{1} 份"), (load.CharacterId), (count))));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00bd:
							num2 = 1;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BuildCombatAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleBackupResComponent self;

			public BattleCharacterLoad load;

			public BattleResSink sink;

			public int count;

			private int <generation>5__2;

			private BattleCharacterInstall <install>5__3;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 5;
					ALoader loader = default;
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					ETTask<BattleCharacterInstall> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (load == null)
							{
								goto end_IL_002b;
							}
							num2 = 3;
							continue;
						case 1:
							if (count < ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto end_IL_002b;
							}
							num2 = 2;
							continue;
						case 3:
							if (sink == null)
							{
								goto end_IL_002b;
							}
							num2 = 1;
							continue;
						case 6:
							if (self == null)
							{
								goto end_IL_002b;
							}
							num2 = 4;
							continue;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 0;
								continue;
							}
							goto IL_0113;
						case 0:
							if (num != 2)
							{
								num2 = 6;
								continue;
							}
							break;
						case 2:
							{
								load.CombatInstall = null;
								<generation>5__2 = BattleCharacterLoads.Generation;
								goto IL_0113;
							}
							IL_0113:
							try
							{
								num2 = ((num == 0) ? 3 : 8);
								while (true)
								{
									switch (num2)
									{
									case 4:
										loader = load.Loader;
										num2 = ((loader == null) ? 7 : 0);
										continue;
									default:
										num2 = ((num == (1)) ? 6 : 4);
										continue;
									case 0:
										eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 5;
											continue;
										}
										goto IL_02b7;
									case 1:
										num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
										<>u__2 = taskAwaiter;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
										return;
									case 3:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_02b7;
									case 5:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 2:
										((ETTask)(eTTask)).GetResult();
										taskAwaiter = DeserializeJobThread.WaitForComplete().GetAwaiter();
										if (!taskAwaiter.IsCompleted)
										{
											num2 = 1;
											continue;
										}
										goto IL_02f3;
									case 6:
										taskAwaiter = <>u__2;
										<>u__2 = default;
										num = (<>1__state = -1);
										goto IL_02f3;
									case 7:
										{
											Log.Warning((string)(ZString.Format((string)("[BackupRes] 角色 {0} 局内包没有 loader，只交已有的"), (load.CharacterId))));
											break;
										}
										IL_02f3:
										taskAwaiter.GetResult();
										break;
										IL_02b7:
										num2 = 2;
										continue;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
									Log.Error((Exception)(ex));
									Log.Warning((string)(ZString.Format((string)("[BackupRes] 角色 {0} 局内包加载出错，只交已有的"), (load.CharacterId))));
									break;
								}
							}
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (BattleCharacterResViewLoader.Alive((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (<generation>5__2)))
									{
										goto IL_03c6;
									}
									goto end_IL_037e;
								case 0:
									<install>5__3 = null;
									break;
								}
								goto end_IL_002d;
								IL_03c6:
								num2 = 0;
								continue;
								end_IL_037e:
								break;
							}
							goto end_IL_002b;
							end_IL_002d:
							break;
						}
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num == 2) ? 4 : 2);
									continue;
								case 0:
									num = (<>1__state = 2);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<BattleCharacterInstall>*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 2:
									eTTask2 = ((ETTask<BattleCharacterInstall>)(BattleCharacterResViewLoader.ParseAsync((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (BattleResSink)(sink), (count), (((byte)(1))) != 0))).GetAwaiter();
									if (!((ETTask<BattleCharacterInstall>)(eTTask2)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_043a;
								case 4:
									eTTask2 = (ETTask<BattleCharacterInstall>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_043a;
								case 3:
									{
										BattleCharacterInstall battleCharacterInstall = ((ETTask<BattleCharacterInstall>)(eTTask2)).GetResult();
										<install>5__3 = battleCharacterInstall;
										break;
									}
									IL_043a:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						catch (Exception ex2)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex2));
								break;
							}
						}
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
							{
								Log.Warning((string)(ZString.Format((string)("[BackupRes] 角色 {0} 局内包交不出，只交编号"), (load.CharacterId))));
								<install>5__3 = new BattleCharacterInstall();
								BattleCharacterInstall battleCharacterInstall2 = <install>5__3;
								int characterId = load.CharacterId;
								TraceRt.ViewDirect((166104710));
								battleCharacterInstall2.CharacterId = characterId;
								BattleCharacterInstall battleCharacterInstall3 = <install>5__3;
								int combatStage = 1;
								TraceRt.ViewDirect((62724227));
								battleCharacterInstall3.CombatStage = (byte)combatStage != 0;
								load.CombatCopies = 2147483647;
								goto IL_0674;
							}
							default:
								if (BattleCharacterResViewLoader.Alive((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (<generation>5__2)))
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								num2 = ((<install>5__3 == null) ? 0 : 4);
								continue;
							case 4:
								load.CombatCopies = count;
								Log.Info((string)(ZString.Format((string)("[BackupRes] 角色 {0} 局内包解析好，{1} 份，开战再交"), (load.CharacterId), (count))));
								goto IL_0674;
							case 3:
								{
									load.CombatInstall = <install>5__3;
									BattleLineupGate.OnDataPosted((BattleBackupResComponent)(self));
									break;
								}
								IL_0674:
								num2 = 3;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_002b:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<install>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<install>5__3 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BuildFirstStageAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleCharacterLoad load;

			public BattleBackupResComponent self;

			public int count;

			private int <characterId>5__2;

			private bool <posted>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<characterId>5__2 = load.CharacterId;
						<posted>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					int num2;
					try
					{
						num2 = ((num == 0) ? 0 : 3);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask<bool>)(BattleCharacterResViewLoader.BuildAndPostAsync((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (count)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_00e5;
							case 0:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00e5;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								{
									bool flag = ((ETTask<bool>)(eTTask)).GetResult();
									<posted>5__3 = flag;
									break;
								}
								IL_00e5:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex));
							break;
						}
					}
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.Error((string)(ZString.Format((string)("[BackupRes] 角色 {0} 逻辑数据交不出，照常上场"), (<characterId>5__2))));
							BattleCharacterLoadsSystem.AddLogicCopies((<characterId>5__2), (count));
							goto IL_01fa;
						default:
							if (!<posted>5__3)
							{
								num2 = 1;
								continue;
							}
							goto IL_01fa;
						case 2:
							{
								BattleBackupResComponentSystem.OnLogicDataPosted((BattleBackupResComponent)(self), (<characterId>5__2));
								break;
							}
							IL_01fa:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ParseAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BattleCharacterInstall> <>t__builder;

			public BattleBackupResComponent self;

			public BattleCharacterLoad load;

			public int count;

			public bool combatStage;

			public BattleResSink sink;

			private int <generation>5__2;

			private VGame.Core.Pool.PooledObject<List<PreloadSkillJob>> <__skillJobs>5__3;

			private List<PreloadSkillJob> <skillJobs>5__4;

			private VGame.Core.Pool.PooledObject<List<PreloadFSMJob>> <__fsmJobs>5__5;

			private List<PreloadFSMJob> <fsmJobs>5__6;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleCharacterInstall battleCharacterInstall;
				try
				{
					if (num == 0)
					{
						goto IL_0173;
					}
					int num2 = 8;
					while (true)
					{
						switch (num2)
						{
						case 2:
							<generation>5__2 = BattleCharacterLoads.Generation;
							num2 = (BattleCharacterResViewLoader.Alive((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (<generation>5__2)) ? 6 : 0);
							continue;
						case 3:
							BattleBackupResComponentSystem.ReleaseUiBlock((BattleBackupResComponent)(self), (load.CharacterId));
							goto IL_00dd;
						case 6:
							<__skillJobs>5__3 = VGame.Core.Pool.ListPool<PreloadSkillJob>.Get(out <skillJobs>5__4);
							break;
						case 7:
							if (load != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0145;
						case 1:
							battleCharacterInstall = null;
							goto end_IL_0030;
						default:
							if (self != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0145;
						case 5:
							battleCharacterInstall = null;
							goto end_IL_0030;
						case 0:
							if (!combatStage)
							{
								num2 = 3;
								continue;
							}
							goto IL_00dd;
						case 4:
							{
								if (count >= (1))
								{
									num2 = 2;
									continue;
								}
								goto IL_0145;
							}
							IL_00dd:
							num2 = 5;
							continue;
							IL_0145:
							num2 = 1;
							continue;
						}
						goto IL_0173;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0173:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							<__fsmJobs>5__5 = VGame.Core.Pool.ListPool<PreloadFSMJob>.Get(out <fsmJobs>5__6);
						}
						try
						{
							if (num != 0)
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 0:
										BattleBackupResComponentSystem.HoldUiBlock((BattleBackupResComponent)(self), (load.CharacterId));
										break;
									default:
										load.Installing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										if (!combatStage)
										{
											goto IL_01f5;
										}
										break;
									}
									break;
									IL_01f5:
									num2 = 0;
								}
							}
							try
							{
								num2 = ((num == 0) ? 6 : 16);
								int num4 = default;
								ALoader loader = default;
								int num3 = default;
								TaskAwaiter taskAwaiter = default;
								while (true)
								{
									switch (num2)
									{
									case 10:
										num2 = ((num4 >= <fsmJobs>5__6.Count) ? 14 : 0);
										continue;
									case 12:
										BattleCharacterResViewLoader.QueueSkillJobs((ALoader)(loader), (BattleResSink)(sink), (load.CharacterId), (count), (List<PreloadSkillJob>)(<skillJobs>5__4));
										BattleCharacterResViewLoader.QueueFsmJobs((ALoader)(loader), (BattleResSink)(sink), (load.CharacterId), (count), (List<PreloadFSMJob>)(<fsmJobs>5__6));
										num3 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_03da;
									case 3:
										num2 = ((sink == null) ? 5 : 12);
										continue;
									case 8:
										if (sink == null)
										{
											num2 = 11;
											continue;
										}
										goto IL_03e6;
									case 9:
										num4 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_03b6;
									case 7:
									{
										PreloadSkillJob preloadSkillJob = <skillJobs>5__4[num3];
										TraceRt.ViewEnter((ExprUtility.Multiply((-935063063), (1929053847))));
										((DeserializeJobBase)(preloadSkillJob)).ScheduleParallel();
										TraceRt.ViewExit();
										num3 += 1;
										goto IL_03da;
									}
									case 14:
										taskAwaiter = DeserializeJobThread.WaitForComplete().GetAwaiter();
										if (!taskAwaiter.IsCompleted)
										{
											num2 = 1;
											continue;
										}
										goto IL_05b3;
									case 17:
										battleCharacterInstall = null;
										break;
									case 0:
									{
										PreloadFSMJob preloadFSMJob = <fsmJobs>5__6[num4];
										TraceRt.ViewEnter((ExprUtility.Add((437890234), (-233724393))));
										((DeserializeJobBase)(preloadFSMJob)).ScheduleParallel();
										TraceRt.ViewExit();
										num4 += 1;
										goto IL_03b6;
									}
									default:
										loader = load.Loader;
										num2 = ((loader == null) ? 17 : 8);
										continue;
									case 11:
										sink = BattleCharacterResViewLoader.FillSink((BattleBackupResComponent)(self), (BattleCharacterLoad)(load));
										goto IL_03e6;
									case 5:
										battleCharacterInstall = null;
										break;
									case 6:
										taskAwaiter = <>u__1;
										<>u__1 = default;
										num = (<>1__state = -1);
										goto IL_05b3;
									case 2:
										taskAwaiter.GetResult();
										num2 = (BattleCharacterResViewLoader.Alive((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (<generation>5__2)) ? 13 : 4);
										continue;
									case 1:
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = taskAwaiter;
										((ETAsyncTaskMethodBuilder<BattleCharacterInstall>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
										return;
									case 15:
										num2 = ((num3 < <skillJobs>5__4.Count) ? 7 : 9);
										continue;
									case 4:
										battleCharacterInstall = null;
										break;
									case 13:
										{
											battleCharacterInstall = BattleCharacterResViewLoader.MakeInstall((load.CharacterId), (BattleResSink)(sink), (List<PreloadSkillJob>)(<skillJobs>5__4), (List<PreloadFSMJob>)(<fsmJobs>5__6), ((combatStage ? ((byte)1) : ((byte)0))) != 0);
											break;
										}
										IL_03b6:
										num2 = 10;
										continue;
										IL_03e6:
										num2 = 3;
										continue;
										IL_03da:
										num2 = 15;
										continue;
										IL_05b3:
										num2 = 2;
										continue;
									}
									break;
								}
							}
							finally
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num < 0)
										{
											goto IL_0626;
										}
										break;
									case 0:
										BattleCharacterResViewLoader.ReleaseJobs((List<PreloadSkillJob>)(<skillJobs>5__4), (List<PreloadFSMJob>)(<fsmJobs>5__6));
										load.Installing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										break;
									}
									break;
									IL_0626:
									num2 = 0;
								}
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_0688;
									}
									break;
								case 0:
									((IDisposable)<__fsmJobs>5__5/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0688:
								num2 = 0;
							}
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
									goto IL_0702;
								}
								break;
							case 1:
								((IDisposable)<__skillJobs>5__3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0702:
							num2 = 1;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__skillJobs>5__3 = default;
					<skillJobs>5__4 = null;
					<__fsmJobs>5__5 = default;
					<fsmJobs>5__6 = null;
					((ETAsyncTaskMethodBuilder<BattleCharacterInstall>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__skillJobs>5__3 = default;
				<skillJobs>5__4 = null;
				<__fsmJobs>5__5 = default;
				<fsmJobs>5__6 = null;
				((ETAsyncTaskMethodBuilder<BattleCharacterInstall>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((BattleCharacterInstall)(battleCharacterInstall));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<BattleCharacterInstall>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StaticField]
		private static readonly Dictionary<string, RMDependency> RmDeps = new Dictionary<string, RMDependency>();

		private static readonly Action<string> RmLoaded = OnRmLoaded;

		private static readonly Action<string> AnimMetaLoaded = OnAnimMetaLoaded;

		private static readonly Action<string> EffectLoaded = OnEffectLoaded;

		private static readonly Action<string> AnimBlendLoaded = OnAnimBlendLoaded;

		public unsafe static void Schedule(ALoader loader, BattleResSink sink)
		{
			if (loader == null || sink == null)
			{
				return;
			}
			int num = 2;
			Dictionary<string, RMDependency> rmByPath = default;
			string text3 = default;
			RMDependency value = default;
			int num6 = default;
			List<string> rmPaths = default;
			HashSet<string> hashSet = default;
			List<FSMLoadingData> fsmList = default;
			int num5 = default;
			string text2 = default;
			int num4 = default;
			List<int> skillList2 = default;
			string text = default;
			List<int> list = default;
			List<string> list2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (rmByPath.TryGetValue(text3, out value) && value != null)
					{
						num = 1;
						break;
					}
					goto IL_0033;
				case 5:
					num = ((num6 < rmPaths.Count) ? 3 : 7);
					break;
				case 1:
					RmDeps[text3] = value;
					goto IL_0033;
				default:
					rmPaths = sink.RmPaths;
					rmByPath = sink.RmByPath;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f0;
				case 3:
					text3 = rmPaths[num6];
					if (!string.IsNullOrEmpty(text3))
					{
						num = 4;
						break;
					}
					goto IL_00bd;
				case 0:
					num6 += 1;
					goto IL_00f0;
				case 6:
					((ALoader)(loader)).AddLoadTask((string)(text3), (Action<string>)(RmLoaded));
					goto IL_00bd;
				case 7:
					{
						BattleCharacterResViewLoader.AddList((ALoader)(loader), (List<string>)(sink.AnimMetas), (Action<string>)(AnimMetaLoaded));
						BattleCharacterResViewLoader.AddList((ALoader)(loader), (List<string>)(sink.EffectJsons), (Action<string>)(EffectLoaded));
						BattleCharacterResViewLoader.AddList((ALoader)(loader), (List<string>)(sink.AnimBlends), (Action<string>)(AnimBlendLoaded));
						VGame.Core.Pool.PooledObject<HashSet<string>> pooledObject = VGame.Core.Pool.HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
						try
						{
							num = 11;
							while (true)
							{
								switch (num)
								{
								case 5:
									fsmList = sink.FsmList;
									num5 = 0;
									goto IL_01be;
								case 0:
									((ALoader)(loader)).AddLoadTask((string)(text2));
									goto IL_032e;
								case 2:
									num5 += 1;
									goto IL_01be;
								case 3:
									if (((HashSet<string>)(hashSet)).Add((string)(text2)))
									{
										num = 0;
										break;
									}
									goto IL_032e;
								case 4:
									num = ((num4 >= skillList2.Count) ? 5 : 8);
									break;
								default:
									skillList2 = sink.SkillList;
									num4 = 0;
									goto IL_022b;
								case 10:
									((ALoader)(loader)).AddLoadTask((string)(text));
									goto IL_01c7;
								case 12:
									num4 = ExprUtility.Add((num4), (1));
									goto IL_022b;
								case 6:
									num = ((num5 >= fsmList.Count) ? 9 : 1);
									break;
								case 7:
									if (((HashSet<string>)(hashSet)).Add((string)(text)))
									{
										num = 10;
										break;
									}
									goto IL_01c7;
								case 1:
									text2 = PathUtil.GetFSMPath((fsmList[num5].FsmId));
									if (!string.IsNullOrEmpty(text2))
									{
										num = 3;
										break;
									}
									goto IL_032e;
								case 8:
									text = PathUtil.GetSkillGraphPath((skillList2[num4]));
									if (!string.IsNullOrEmpty(text))
									{
										num = 7;
										break;
									}
									goto IL_01c7;
								case 9:
									{
										VGame.Core.Pool.PooledObject<List<int>> pooledObject2 = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
										try
										{
											switch (0)
											{
											default:
											{
												VGame.Core.Pool.PooledObject<List<string>> pooledObject3 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
												try
												{
													num = 7;
													while (true)
													{
														switch (num)
														{
														case 2:
															BattleCharacterResViewLoader.AddListRes((ALoader)(loader), (HashSet<string>)(sink.ListRes));
															BattleCharacterResViewLoader.AddList((ALoader)(loader), (List<string>)(sink.HurtEffects), (Action<string>)(null));
															if (!BattleCutsceneStreaming.Adopt((HashSet<string>)(sink.Cutscenes)))
															{
																num = 1;
																break;
															}
															goto IL_0425;
														case 6:
															BattleCharacterResViewLoader.Add((ALoader)(loader), (string)(PathUtil.GetTimelineReferencePath((string)(list2[num3]), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)), (Action<string>)(null));
															num3 += ExprUtility.Xor((-2097817526), (-2097817525));
															goto IL_048b;
														case 3:
															num3 = ExprUtility.Multiply((-1691519837), (0));
															goto IL_048b;
														case 0:
															num = ((num3 < list2.Count) ? 6 : 2);
															break;
														case 4:
															BattleCharacterResViewLoader.Add((ALoader)(loader), (string)(PathUtil.GetMacroGraphPath((list[num2]), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)), (Action<string>)(null));
															num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
															goto IL_0577;
														default:
														{
															List<int> skillList = sink.SkillList;
															List<int> list3 = list;
															List<string> list4 = list2;
															TraceRt.ViewEnter((510765763));
															BattleCharacterResCollector.CollectGraphRefs((List<int>)(skillList), (List<int>)(null), (List<int>)(list3), (List<string>)(list4));
															TraceRt.ViewExit();
															num2 = 0;
															goto IL_0577;
														}
														case 1:
															BattleCharacterResViewLoader.AddSet((ALoader)(loader), (HashSet<string>)(sink.Cutscenes));
															goto IL_0425;
														case 5:
															num = ((num2 >= list.Count) ? 3 : 4);
															break;
														case 8:
															{
																BattleCharacterResViewLoader.AddSet((ALoader)(loader), (HashSet<string>)(sink.ConfigPaths));
																BattleCharacterResViewLoader.AddSet((ALoader)(loader), (HashSet<string>)(sink.ListDependencyRes));
																return;
															}
															IL_048b:
															num = 0;
															break;
															IL_0577:
															num = 5;
															break;
															IL_0425:
															num = 8;
															break;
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
									IL_01be:
									num = 6;
									break;
									IL_01c7:
									num = 12;
									break;
									IL_022b:
									num = 4;
									break;
									IL_032e:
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
					IL_0033:
					num = 6;
					break;
					IL_00bd:
					num = 0;
					break;
					IL_00f0:
					num = 5;
					break;
				}
			}
		}

		public static void BuildAndPost(BattleBackupResComponent self, BattleCharacterLoad load, int count)
		{
			((ETTask)(BattleCharacterResViewLoader.BuildFirstStageAsync((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (count)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<BuildFirstStageAsync>d__7))]
		private unsafe static ETTask BuildFirstStageAsync(BattleBackupResComponent self, BattleCharacterLoad load, int count)
		{
			<BuildFirstStageAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.load = load;
			obj.count = count;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCharacterResViewLoader.<BuildFirstStageAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void BuildCombat(BattleBackupResComponent self, BattleCharacterLoad load, BattleResSink sink, int count)
		{
			((ETTask)(BattleCharacterResViewLoader.BuildCombatAsync((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (BattleResSink)(sink), (count)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<BuildCombatAsync>d__9))]
		private unsafe static ETTask BuildCombatAsync(BattleBackupResComponent self, BattleCharacterLoad load, BattleResSink sink, int count)
		{
			<BuildCombatAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.load = load;
			obj.sink = sink;
			obj.count = count;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCharacterResViewLoader.<BuildCombatAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void PostCombat(BattleBackupResComponent self, BattleCharacterLoad load)
		{
			BattleCharacterInstall combatInstall = load.CombatInstall;
			load.CombatInstall = null;
			Scene scene = ((Entity)(self)).DomainScene();
			TraceRt.ViewEnter((503639252));
			BattleAPI.InstallCharacterData((Scene)(scene), (BattleCharacterInstall)(combatInstall));
			TraceRt.ViewExit();
			((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Remove((load.CharacterId));
			Log.Info((string)(ZString.Format((string)("[BackupRes] 交出角色 {0} 局内包，{1} 份"), (load.CharacterId), (load.CombatCopies))));
		}

		[AsyncStateMachine(typeof(<BuildAndPostAsync>d__11))]
		private unsafe static ETTask<bool> BuildAndPostAsync(BattleBackupResComponent self, BattleCharacterLoad load, int count)
		{
			<BuildAndPostAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.load = load;
			obj.count = count;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCharacterResViewLoader.<BuildAndPostAsync>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ParseAsync>d__12))]
		private unsafe static ETTask<BattleCharacterInstall> ParseAsync(BattleBackupResComponent self, BattleCharacterLoad load, BattleResSink sink, int count, bool combatStage)
		{
			<ParseAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<BattleCharacterInstall>.Create();
			obj.self = self;
			obj.load = load;
			obj.sink = sink;
			obj.count = count;
			obj.combatStage = combatStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<BattleCharacterInstall>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCharacterResViewLoader.<ParseAsync>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<BattleCharacterInstall>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static BattleResSink FillSink(BattleBackupResComponent self, BattleCharacterLoad load)
		{
			if (load != null)
			{
				int num = 2;
				BattleWorldSnapshot battleWorldSnapshot = default;
				int num9 = default;
				int num7 = default;
				int num5 = default;
				List<int> processIds = default;
				int num2 = default;
				int num3 = default;
				int num4 = default;
				while (true)
				{
					int num6;
					int num8;
					int num10;
					switch (num)
					{
					case 1:
					{
						load.Sink = new BattleResSink();
						Scene scene = ((Entity)(self)).DomainScene();
						TraceRt.ViewEnter((0x35BD209D ^ 880817111));
						BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
						TraceRt.ViewExit();
						battleWorldSnapshot = battleWorldSnapshot2;
						int characterId = load.CharacterId;
						int num11 = 1;
						if (battleWorldSnapshot != null)
						{
							num9 = num11;
							num7 = characterId;
							num = 3;
						}
						else
						{
							num9 = num11;
							num7 = characterId;
							num = 6;
						}
						break;
					}
					case 4:
						num = ((num5 >= processIds.Count) ? 5 : 8);
						break;
					case 6:
						num6 = num7;
						num8 = num9;
						num10 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01ba;
					default:
						num = ((load.Sink != null) ? 7 : 1);
						break;
					case 3:
						num6 = num7;
						num8 = num9;
						num10 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InPreBattle ? 1 : 0);
						goto IL_01ba;
					case 8:
						BattleCharacterLoadsSystem.Link((processIds[num5]), (BattleCharacterLoad)(load));
						num5 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00f0;
					case 7:
						return load.Sink;
					case 0:
						BattleCharacterResCollector.Collect((num2), (num3), (EBattleResStage)(((byte)BattleCharacterLoadsSystem.BackupCollectStage((((byte)num4)) != 0))), (((byte)(1))) != 0, (BattleResContext)(BattleCharacterLoads.Context), (BattleResSink)(load.Sink), (PreBattlePresentationAssets)(null));
						processIds = load.Sink.ProcessIds;
						num5 = 0;
						goto IL_00f0;
					case 5:
						{
							return load.Sink;
						}
						IL_00f0:
						num = 4;
						break;
						IL_01ba:
						num4 = num10;
						num3 = num8;
						num2 = num6;
						num = 0;
						break;
					}
				}
			}
			return null;
		}

		private static void QueueSkillJobs(ALoader loader, BattleResSink sink, int characterId, int count, List<PreloadSkillJob> jobs)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, int>.Enumerator enumerator = sink.SkillCopies.GetEnumerator();
				try
				{
					string key = default;
					int num2 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (((ALoader)(loader)).ResCache != null)
								{
									num = 3;
									continue;
								}
								goto IL_0161;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 6;
								continue;
							case 4:
							{
								PreloadSkillJob preloadSkillJob = PreloadSkillJob.GetFromPool();
								preloadSkillJob.ProfilerTag = string.Intern("PreloadSkillJob");
								preloadSkillJob.skillPath = key;
								preloadSkillJob.Count = num2;
								jobs.Add(preloadSkillJob);
								break;
							}
							default:
							{
								KeyValuePair<string, int> current = enumerator.Current;
								key = current.Key;
								num2 = ExprUtility.Multiply((current.Value), (count));
								if (!string.IsNullOrEmpty(key))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 1:
								Log.Warning((string)(ZString.Format((string)("[BackupRes] 角色 {0} 缓存里没有技能图 {1}"), (characterId), (string)(key))));
								break;
							case 3:
								if (((HashSet<string>)(((ALoader)(loader)).ResCache)).Contains((string)(key)))
								{
									num = 4;
									continue;
								}
								goto IL_0161;
							case 0:
								{
									if (num2 >= (1))
									{
										num = 5;
										continue;
									}
									break;
								}
								IL_0161:
								num = 1;
								continue;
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
			}
		}

		private static void QueueFsmJobs(ALoader loader, BattleResSink sink, int characterId, int count, List<PreloadFSMJob> jobs)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, FSMLoadingData>.Enumerator enumerator = sink.FsmByPath.GetEnumerator();
				try
				{
					int num2 = default;
					string key = default;
					KeyValuePair<string, FSMLoadingData> current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (num2 >= (1))
								{
									num = 3;
									continue;
								}
								break;
							case 6:
								if (!((HashSet<string>)(((ALoader)(loader)).ResCache)).Contains((string)(key)))
								{
									goto IL_00ca;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								key = current.Key;
								num2 = current.Value.Count * count;
								if (!string.IsNullOrEmpty(key))
								{
									num = 5;
									continue;
								}
								break;
							case 1:
							{
								PreloadFSMJob preloadFSMJob = PreloadFSMJob.GetFromPool();
								preloadFSMJob.ProfilerTag = string.Intern("PreloadFSMJob");
								preloadFSMJob.fsmPath = key;
								preloadFSMJob.fsmID = current.Value.FsmId;
								preloadFSMJob.Count = num2;
								jobs.Add(preloadFSMJob);
								break;
							}
							case 0:
								Log.Warning((string)(ZString.Format((string)("[BackupRes] 角色 {0} 缓存里没有状态机 {1}"), (characterId), (string)(key))));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								return;
							case 3:
								{
									if (((ALoader)(loader)).ResCache != null)
									{
										num = 6;
										continue;
									}
									goto IL_00ca;
								}
								IL_00ca:
								num = 0;
								continue;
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
			}
		}

		private static BattleCharacterInstall MakeInstall(int characterId, BattleResSink sink, List<PreloadSkillJob> skillJobs, List<PreloadFSMJob> fsmJobs, bool combatStage)
		{
			int num = 10;
			BattleCharacterInstall battleCharacterInstall = default;
			List<int> skillOwners = default;
			int num6 = default;
			PreloadSkillJob preloadSkillJob = default;
			List<SkillGraph> list = default;
			int num2 = default;
			List<SkillGraph> graphs = default;
			int num4 = default;
			int num5 = default;
			List<List<int>> skillGroups = default;
			int num3 = default;
			int num7 = default;
			List<UniFSM> graphs2 = default;
			PreloadFSMJob preloadFSMJob = default;
			List<UniFSM> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleCharacterInstall = new BattleCharacterInstall();
					battleCharacterInstall.CharacterId = characterId;
					battleCharacterInstall.CombatStage = combatStage;
					skillOwners = sink.SkillOwners;
					num6 = 0;
					goto IL_0279;
				case 14:
					battleCharacterInstall.Skills[preloadSkillJob.skillPath] = list;
					goto IL_01a5;
				case 4:
					preloadSkillJob = skillJobs[num2];
					graphs = preloadSkillJob.Graphs;
					if (graphs.Count != 0)
					{
						num = 17;
						break;
					}
					goto IL_01a5;
				case 16:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e3;
				case 3:
					num4 = 0;
					goto IL_01c9;
				case 1:
					num = ((num5 < skillGroups.Count) ? 12 : 20);
					break;
				case 5:
					list.Add(graphs[num3]);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0143;
				case 9:
					if (num7 >= graphs2.Count)
					{
						goto IL_02b0;
					}
					num = 6;
					break;
				case 23:
					if (num4 < fsmJobs.Count)
					{
						num = 15;
						break;
					}
					return battleCharacterInstall;
				case 18:
					if (!battleCharacterInstall.Fsms.TryGetValue(preloadFSMJob.fsmID, out value))
					{
						num = 2;
						break;
					}
					goto IL_014f;
				case 6:
					value.Add(graphs2[num7]);
					num7 += 1;
					goto IL_0248;
				case 13:
					num7 = 0;
					goto IL_0248;
				case 17:
					if (!string.IsNullOrEmpty(preloadSkillJob.skillPath))
					{
						num = 8;
						break;
					}
					goto IL_01a5;
				case 7:
					num = ((num3 >= graphs.Count) ? 14 : 5);
					break;
				case 19:
					battleCharacterInstall.SkillOwners.Add(skillOwners[num6]);
					num6 += 1;
					goto IL_0279;
				case 12:
					battleCharacterInstall.SkillGroups.Add(skillGroups[num5]);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_021a;
				case 11:
					skillGroups = sink.SkillGroups;
					num5 = 0;
					goto IL_021a;
				case 8:
					list = new List<SkillGraph>(graphs.Count);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0143;
				case 20:
					num2 = 0;
					goto IL_00e3;
				case 2:
					value = new List<UniFSM>(graphs2.Count);
					battleCharacterInstall.Fsms.Add(preloadFSMJob.fsmID, value);
					goto IL_014f;
				case 21:
					num = ((num6 >= skillOwners.Count) ? 11 : 19);
					break;
				case 15:
					preloadFSMJob = fsmJobs[num4];
					graphs2 = preloadFSMJob.Graphs;
					if (graphs2.Count != 0)
					{
						num = 18;
						break;
					}
					goto IL_02b0;
				case 22:
					num4 += 1;
					goto IL_01c9;
				case 0:
					{
						num = ((num2 >= skillJobs.Count) ? 3 : 4);
						break;
					}
					IL_0143:
					num = 7;
					break;
					IL_01a5:
					num = 16;
					break;
					IL_021a:
					num = 1;
					break;
					IL_01c9:
					num = 23;
					break;
					IL_0248:
					num = 9;
					break;
					IL_00e3:
					num = 0;
					break;
					IL_014f:
					num = 13;
					break;
					IL_0279:
					num = 21;
					break;
					IL_02b0:
					num = 22;
					break;
				}
			}
		}

		private static void ReleaseJobs(List<PreloadSkillJob> skillJobs, List<PreloadFSMJob> fsmJobs)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					skillJobs.Clear();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005d;
				case 0:
					num = ((num3 >= fsmJobs.Count) ? 5 : 1);
					break;
				case 1:
					PreloadFSMJob.Release((PreloadFSMJob)(fsmJobs[num3]));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005d;
				case 6:
					num = ((num2 < skillJobs.Count) ? 4 : 2);
					break;
				case 4:
					PreloadSkillJob.Release((PreloadSkillJob)(skillJobs[num2]));
					num2 += 1;
					goto IL_0065;
				default:
					num2 = 0;
					goto IL_0065;
				case 5:
					{
						fsmJobs.Clear();
						return;
					}
					IL_0065:
					num = 6;
					break;
					IL_005d:
					num = 0;
					break;
				}
			}
		}

		private static bool Alive(BattleBackupResComponent self, BattleCharacterLoad load, int generation)
		{
			int num;
			if (self != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004b;
			IL_004b:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return BattleCharacterLoadsSystem.IsLoaderActive((BattleCharacterLoad)(load));
				case 1:
					if (generation == BattleCharacterLoads.Generation)
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_004b;
		}

		private static void AddList(ALoader loader, List<string> paths, Action<string> onLoaded)
		{
			if (paths == null)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= paths.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num2 = 0;
					break;
				case 2:
					BattleCharacterResViewLoader.Add((ALoader)(loader), (string)(paths[num2]), (Action<string>)(onLoaded));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				num = 1;
			}
		}

		private unsafe static void AddSet(ALoader loader, HashSet<string> paths)
		{
			if (paths == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<string>.Enumerator enumerator = paths.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
						BattleCharacterResViewLoader.Add((ALoader)(loader), (string)(text), (Action<string>)(null));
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

		internal unsafe static void AddListRes(ALoader loader, HashSet<string> paths)
		{
			if (paths == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<string>.Enumerator enumerator = paths.GetEnumerator();
				try
				{
					string text = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!string.IsNullOrEmpty(text))
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								if (SerializedPrefabMap.GetSerializeFileInfoByName((string)(text)).FileIndex == -1)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 1:
								((ALoader)(loader)).AddLoadTask((string)(text));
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
			}
		}

		private static void Add(ALoader loader, string path, Action<string> onLoaded)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ALoader)(loader)).AddLoadTask((string)(path));
					return;
				case 1:
					((ALoader)(loader)).AddLoadTask((string)(path), (Action<string>)(onLoaded));
					return;
				}
				if (string.IsNullOrEmpty(path))
				{
					return;
				}
				num = ((onLoaded == null) ? 2 : 1);
			}
		}

		private static void OnRmLoaded(string path)
		{
			RMDependency value = default;
						goto __obf_state_63_default;
			__obf_state_63_default:
				if (!RmDeps.TryGetValue(path, out value) || value == null)
				{
					return;
				}
				goto __obf_state_63_1;
			__obf_state_63_1:
				{
					RMDependency rMDependency = value;
					TraceRt.ViewEnter((513222722));
					bool flag = BattleCharacterResCollector.ScheduleRmDeserialize((string)(path), (RMDependency)(rMDependency));
					TraceRt.ViewExit();
					if (flag)
					{
						return;
					}
					goto __obf_state_63_0;
				}
			__obf_state_63_0:
				BattleCharacterResViewLoader.OnEffectLoaded((string)(path));
				return;


		}

		private static void OnAnimMetaLoaded(string path)
		{
			CustomDeserializeJob customDeserializeJob = CustomDeserializeJob.GetFromPool();
			customDeserializeJob.ProfilerTag = string.Intern("OnLoadedAnimMeta");
			customDeserializeJob.path = path;
			customDeserializeJob.deserializeFunc = ET.Singleton<GameCfgDataCache>.Instance.DeserializeData<Dictionary<int, AnimationMeta>>;
			TraceRt.ViewEnter((0x7315086B ^ 1928934371));
			((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
			TraceRt.ViewExit();
		}

		private static void OnEffectLoaded(string path)
		{
			CustomDeserializeJob customDeserializeJob = CustomDeserializeJob.GetFromPool();
			customDeserializeJob.ProfilerTag = string.Intern("BackupResEffect");
			customDeserializeJob.path = path;
			customDeserializeJob.deserializeFunc = ET.Singleton<GameCfgDataCache>.Instance.DeserializeData<EffectInfo>;
			TraceRt.ViewEnter((188180891));
			((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
			TraceRt.ViewExit();
		}

		private static void OnAnimBlendLoaded(string path)
		{
			CustomDeserializeJob customDeserializeJob = CustomDeserializeJob.GetFromPool();
			customDeserializeJob.ProfilerTag = string.Intern("BackupResAnimBlend");
			customDeserializeJob.path = path;
			customDeserializeJob.deserializeFunc = GameConfigCache.DeserializeAnimBlend;
			TraceRt.ViewEnter((1400428547 ^ 0x50920D63));
			((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
			TraceRt.ViewExit();
		}
	}
}
