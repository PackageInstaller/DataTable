namespace VGame.FunctionView
{
	public class MaterialUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ChangeGroupMaterial>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterActorGroup group;

			public int unitId;

			public bool is2P;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					ETTask eTTask2 = default;
					Scene scene3 = default;
					Scene scene2 = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 4:
							obj = ((Scene)(scene3)).CurrentScene();
							goto IL_0176;
						case 0:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 6:
						{
							((ETTask)(eTTask2)).GetResult();
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene3 = clientScene;
								num2 = 1;
							}
							else
							{
								scene3 = clientScene;
								num2 = 4;
							}
							continue;
						}
						default:
							eTTask2 = ((ETTask)(((CharacterHostActorGroup)(group)).Prepare())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009c;
						case 7:
							scene2 = (Scene)obj2;
							if (scene2 == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							obj = null;
							goto IL_0176;
						case 3:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = scene2;
								Evt_ChangeEnemyMat evt_ChangeEnemyMat = new Evt_ChangeEnemyMat
								{
									UnitId = unitId,
									CutsceneGroup = group,
									IsEnemy = is2P
								};
								TraceRt.ViewEnter((78546279));
								ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ChangeEnemyMat));
								TraceRt.ViewExit();
								((ETTask)(eTTask)).Coroutine();
								break;
							}
							IL_009c:
							num2 = 6;
							continue;
							IL_0176:
							obj2 = obj;
							num2 = 7;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CutsceneChangeMaterial>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Cutscene cutscene;

			public int unitId;

			public bool is2P;

			private CharacterActorGroup <firstCharacterGroup>5__2;

			private bool <hasSelf>5__3;

			private IEnumerator<CutsceneGroup> <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 1;
					CharacterActorGroup characterActorGroup = default;
					ETTask eTTask = default;
					ICutsceneGroupPrepare cutsceneGroupPrepare = default;
					CutsceneGroup current = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (num != 3)
							{
								num2 = 0;
								continue;
							}
							num2 = 3;
							break;
						case 0:
							<firstCharacterGroup>5__2 = null;
							<hasSelf>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<>7__wrap3 = ((Cutscene)(cutscene)).EnumerateGroupsIncludingSubCutscenes().GetEnumerator();
							goto IL_00b1;
						default:
							{
								if ((uint)num > (uint)2)
								{
									num2 = 2;
									continue;
								}
								goto IL_00b1;
							}
							IL_00b1:
							try
							{
								switch (num)
								{
								default:
									num2 = 17;
									goto IL_00bd;
								case 1:
									num2 = 15;
									goto IL_00bd;
								case 0:
									num2 = 1;
									goto IL_00bd;
								case 2:
									{
										num2 = 10;
										goto IL_00bd;
									}
									IL_00bd:
									while (true)
									{
										switch (num2)
										{
										case 7:
											<firstCharacterGroup>5__2 = characterActorGroup;
											goto IL_041e;
										case 15:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0174;
										case 2:
											num = (<>1__state = 2);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 11:
											((ETTask)(eTTask)).GetResult();
											break;
										case 16:
											eTTask = ((ETTask)(MaterialUtil.ChangeGroupMaterial((CharacterActorGroup)(characterActorGroup), (unitId), ((is2P ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 14;
												continue;
											}
											goto IL_02a9;
										case 14:
											num = (<>1__state = 0);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 1:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_02a9;
										case 0:
											eTTask = ((ETTask)(((ICutsceneGroupPrepare)(cutsceneGroupPrepare)).Prepare())).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 2;
												continue;
											}
											goto IL_0224;
										default:
											current = <>7__wrap3.Current;
											characterActorGroup = current as CharacterActorGroup;
											num2 = ((UnityEngine.Object)(characterActorGroup) ? 3 : 9);
											continue;
										case 5:
											((ETTask)(eTTask)).GetResult();
											<hasSelf>5__3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											break;
										case 9:
											cutsceneGroupPrepare = current as ICutsceneGroupPrepare;
											if (cutsceneGroupPrepare != null)
											{
												num2 = 0;
												continue;
											}
											break;
										case 13:
											((ETTask)(eTTask)).GetResult();
											break;
										case 8:
											num2 = ((characterActorGroup.MaterialChangeTag == (EMaterialChangeTag)(1)) ? 16 : 12);
											continue;
										case 10:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0224;
										case 6:
											num = (<>1__state = 1);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 12:
											eTTask = ((ETTask)(((CharacterHostActorGroup)(characterActorGroup)).Prepare())).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 6;
												continue;
											}
											goto IL_0174;
										case 3:
											if ((UnityEngine.Object)(<firstCharacterGroup>5__2) == (UnityEngine.Object)(null))
											{
												num2 = 7;
												continue;
											}
											goto IL_041e;
										case 17:
											{
												if (<>7__wrap3.MoveNext())
												{
													num2 = 4;
													continue;
												}
												goto end_IL_00bd;
											}
											IL_041e:
											num2 = 8;
											continue;
											IL_02a9:
											num2 = 5;
											continue;
											IL_0174:
											num2 = 13;
											continue;
											IL_0224:
											num2 = 11;
											continue;
										}
										goto default;
										continue;
										end_IL_00bd:
										break;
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
									case 0:
										<>7__wrap3.Dispose();
										break;
									case 2:
										if (<>7__wrap3 != null)
										{
											num2 = 0;
											continue;
										}
										break;
									default:
										if (num < 0)
										{
											num2 = 2;
											continue;
										}
										break;
									}
									break;
								}
							}
							num2 = 0;
							break;
						}
						break;
					}
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0508;
						case 2:
							eTTask = ((ETTask)(MaterialUtil.ChangeGroupMaterial((CharacterActorGroup)(<firstCharacterGroup>5__2), (unitId), ((is2P ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0508;
						case 4:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							if ((UnityEngine.Object)(<firstCharacterGroup>5__2) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							break;
						default:
							<>7__wrap3 = null;
							if (!<hasSelf>5__3)
							{
								num2 = 1;
								continue;
							}
							break;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0508:
							num2 = 5;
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
					<firstCharacterGroup>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<firstCharacterGroup>5__2 = null;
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

		[AsyncStateMachine(typeof(<CutsceneChangeMaterial>d__0))]
		public unsafe static ETTask CutsceneChangeMaterial(Cutscene cutscene, int unitId, bool is2P)
		{
			<CutsceneChangeMaterial>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.cutscene = cutscene;
			obj.unitId = unitId;
			obj.is2P = is2P;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MaterialUtil.<CutsceneChangeMaterial>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ChangeGroupMaterial>d__1))]
		private unsafe static ETTask ChangeGroupMaterial(CharacterActorGroup group, int unitId, bool is2P)
		{
			<ChangeGroupMaterial>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.group = group;
			obj.unitId = unitId;
			obj.is2P = is2P;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MaterialUtil.<ChangeGroupMaterial>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
