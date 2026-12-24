namespace VGame.YIUI.CharacterUnlock
{
	public class CharacterUnlockHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<IPCharacterData, bool> <>9__39_0;

			internal bool <CheckUnlockCondition>b__39_0(IPCharacterData ip)
			{
				return ((ip.Level < 2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass41_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowUnlockConfirmPopup>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				public MessageBoxStyle click;

				public <>c__DisplayClass41_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass41_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 1 : 3);
						EnumVtuberUnlockType enumVtuberUnlockType = default;
						List<(int, int)> list = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 12:
								enumVtuberUnlockType = obj.leftUnlockType;
								list = obj.leftCost;
								goto IL_0262;
							case 5:
								if (obj.confirmDraftCard)
								{
									num2 = 7;
									continue;
								}
								goto IL_01d7;
							case 4:
								eTTask = ((ETTask)(((CharacterUnlockHelper)(obj.<>4__this)).TryUnlockWithCost((cfg.ip_character.IPCharacterEnum)((int)obj.ip), (EnumVtuberUnlockType)((int)enumVtuberUnlockType), (List<(int, int)>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_00a7;
							case 10:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a7;
							case 2:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_02bd;
							default:
								num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 2);
								continue;
							case 13:
								((ETTask)(eTTask)).GetResult();
								if (click != (MessageBoxStyle)(4))
								{
									num2 = 9;
									continue;
								}
								break;
							case 11:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02bd;
							case 8:
								((CharacterUnlockHelper)(obj.<>4__this)).ShowDraftCardSecondConfirm((cfg.ip_character.IPCharacterEnum)((int)obj.ip), (List<(int, int)>)(list));
								break;
							case 7:
								if (enumVtuberUnlockType == (EnumVtuberUnlockType)2)
								{
									num2 = 8;
									continue;
								}
								goto IL_01d7;
							case 9:
								enumVtuberUnlockType = obj.rightUnlockType;
								list = obj.rightCost;
								if (click == (MessageBoxStyle)2)
								{
									num2 = 12;
									continue;
								}
								goto IL_0262;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00a7:
								num2 = 0;
								continue;
								IL_0262:
								num2 = 5;
								continue;
								IL_01d7:
								num2 = 4;
								continue;
								IL_02bd:
								num2 = 13;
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

			public EnumVtuberUnlockType rightUnlockType;

			public List<(int, int)> rightCost;

			public EnumVtuberUnlockType leftUnlockType;

			public List<(int, int)> leftCost;

			public bool confirmDraftCard;

			public CharacterUnlockHelper <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			[AsyncStateMachine(typeof(<<ShowUnlockConfirmPopup>b__0>d))]
			internal unsafe ETTask <ShowUnlockConfirmPopup>b__0(MessageBoxStyle click, Func<ETTask> closeAction)
			{
				<<ShowUnlockConfirmPopup>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.click = click;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass42_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowDraftCardSecondConfirm>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				public MessageBoxStyle click;

				public <>c__DisplayClass42_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass42_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 3 : 4);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 5);
								continue;
							case 1:
								((ETTask)(eTTask)).GetResult();
								if (click != (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									break;
								}
								num2 = 2;
								continue;
							case 7:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_008b;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_008b;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_010a;
							case 8:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = ((ETTask)(((CharacterUnlockHelper)(obj.<>4__this)).TryUnlockWithCost((cfg.ip_character.IPCharacterEnum)((int)obj.ip), (EnumVtuberUnlockType)(2), (List<(int, int)>)(obj.draftCost)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_010a;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_010a:
								num2 = 6;
								continue;
								IL_008b:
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

			public CharacterUnlockHelper <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			public List<(int, int)> draftCost;

			[AsyncStateMachine(typeof(<<ShowDraftCardSecondConfirm>b__0>d))]
			internal unsafe ETTask <ShowDraftCardSecondConfirm>b__0(MessageBoxStyle click, Func<ETTask> closeAction)
			{
				<<ShowDraftCardSecondConfirm>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.click = click;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FlushUnlockStoryAsync>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0076;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)(0))) != 0);
								break;
							}
							IL_0076:
							num2 = 3;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestCharacterUnlockCost>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockHelper <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockHelper characterUnlockHelper = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b8;
						default:
							eTTask = ((ETTask)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetUnlockIPCharactersCost((List<(int, int)>)(characterUnlockHelper._commonCostData), (List<(int, int)>)(characterUnlockHelper._specialCostData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b8:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryUnlockWithCost>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockHelper <>4__this;

			public List<(int, int)> payCost;

			public cfg.ip_character.IPCharacterEnum ip;

			public EnumVtuberUnlockType unlockType;

			private int <logicId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockHelper characterUnlockHelper = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 5, 
						1 => 8, 
						3 => 23, 
						0 => 16, 
						_ => 13, 
					};
					ETTask eTTask = default;
					Func<int, ETTask> func2 = default;
					ETTask<(bool, int)> eTTask4 = default;
					ETTask eTTask2 = default;
					Func<ETTask> func = default;
					object obj4 = default;
					ETTask eTTask3 = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						object obj3;
						switch (num2)
						{
						case 15:
							obj = null;
							break;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_033e;
						case 21:
						{
							Func<int, ETTask> beforeUnlockStory = characterUnlockHelper.BeforeUnlockStory;
							if (beforeUnlockStory == null)
							{
								func2 = beforeUnlockStory;
								num2 = 0;
							}
							else
							{
								func2 = beforeUnlockStory;
								num2 = 17;
							}
							continue;
						}
						case 18:
						{
							bool flag;
							(flag, <logicId>5__2) = ((ETTask<(bool, int)>)(eTTask4)).GetResult();
							if (flag)
							{
								num2 = 21;
								continue;
							}
							goto end_IL_0037;
						}
						case 3:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_04c6;
						case 17:
							obj3 = func2((int)ip);
							goto IL_05a0;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c6;
						case 14:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
						{
							((ETTask)(eTTask)).GetResult();
							Func<ETTask> afterUnlockStory = characterUnlockHelper.AfterUnlockStory;
							if (afterUnlockStory == null)
							{
								func = afterUnlockStory;
								num2 = 15;
							}
							else
							{
								func = afterUnlockStory;
								num2 = 4;
							}
							continue;
						}
						case 22:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(bool, int)>*)((UIntPtr)(&eTTask4)), ref this);
							return;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_053c;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0357;
						case 16:
							eTTask4 = (ETTask<(bool, int)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						case 10:
							eTTask2 = (ETTask)obj4;
							if (eTTask2 != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0357;
						case 9:
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_053c;
						case 0:
							obj3 = null;
							goto IL_05a0;
						case 6:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory
							{
								LogicArgs = new LogicStartArgs(<logicId>5__2, (ESystemType)ExprUtility.Multiply((-1691519837), (0)), 0, 0, null, null, null, null, null, (byte)(0) != 0),
								PlayMode = (EStoryPlayMode)(0),
								DisposeMode = (EStoryDisposeMode)2,
								LoadingPanelName = "WhiteScreenLoadingPanel"
							};
							TraceRt.ViewEnter((256927075));
							ETTask eTTask5 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayLogicStory));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_033e;
						}
						case 19:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((109835828));
							UIHelper.ShowTips((string)("解锁失败，对应解锁资源不足"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 24:
							eTTask4 = ((ETTask<(bool, int)>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).UnlockCharacter(((int)ip), ((int)unlockType), (NetworkReceiveErrorHandle)(new NetworkReceiveErrorHandle(characterUnlockHelper.ErrCodeCallback))))).GetAwaiter();
							if (!((ETTask<(bool, int)>)(eTTask4)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0161;
						case 12:
							eTTask3 = (ETTask)obj2;
							if (eTTask3 != null)
							{
								num2 = 9;
								continue;
							}
							goto end_IL_0037;
						default:
							num2 = ((!((CharacterUnlockHelper)(characterUnlockHelper)).HasEnoughGoods((List<(int, int)>)(payCost))) ? 19 : 24);
							continue;
						case 4:
							{
								obj = func();
								break;
							}
							IL_033e:
							num2 = 11;
							continue;
							IL_04c6:
							num2 = 2;
							continue;
							IL_0161:
							num2 = 18;
							continue;
							IL_0357:
							num2 = 6;
							continue;
							IL_053c:
							num2 = 1;
							continue;
							IL_05a0:
							obj4 = obj3;
							num2 = 10;
							continue;
						}
						obj2 = obj;
						num2 = 12;
						continue;
						end_IL_0037:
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

		private List<(int, int)> _commonCostData = new List<(int, int)>();

		private List<(int, int)> _specialCostData = new List<(int, int)>();

		private const int NewbieFirstCostHint = 300560;

		private const int NormalCostPopHintID = 300557;

		private const int SpecialCostPopHintID = 300556;

		private const int UnlockFiveConditionHintID = 300606;

		private const int DraftCardSecondConfirmTextID = 300851;

		private const int UnlockConfirmTextID = 300855;

		private const int SpendButtonTextID = 300856;

		private const int NoDetailTextID = 300857;

		private const int AlreadyUnlockedTextID = 300858;

		public bool isNewbieGuide;

		public string ResName;

		public Func<bool> IsNewbieFirstUnlock;

		public Action<LogicFinishInfo> OnLogicFinishCall;

		public Func<ETTask> ShowWhiteBg;

		public Func<ETTask> UpdateServerInfo;

		public Func<int, ETTask> BeforeUnlockStory;

		public Func<ETTask> AfterUnlockStory;

		public List<(int, int)> CommonCostData => _commonCostData;

		public List<(int, int)> SpecialCostData => _specialCostData;

		public static string BuildCostSpriteLabel(List<(int, int)> costs)
		{
			if (costs != null)
			{
				int num = 3;
				int num2 = default;
				StringBuilder stringBuilder = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (num2 > 0)
						{
							num = 0;
							continue;
						}
						goto IL_002c;
					case 4:
						stringBuilder = new StringBuilder();
						stringBuilder.Append(" ");
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0034;
					case 1:
						stringBuilder.Append("<sprite name=\"icon_");
						stringBuilder.Append(costs[num2].Item1);
						stringBuilder.Append("\"> x");
						stringBuilder.Append(costs[num2].Item2);
						num2 += 1;
						goto IL_0034;
					case 5:
						num = ((num2 >= costs.Count) ? 6 : 2);
						continue;
					case 0:
						stringBuilder.Append("，");
						goto IL_002c;
					case 6:
						{
							stringBuilder.Append(" ");
							return stringBuilder.ToString();
						}
						IL_002c:
						num = 1;
						continue;
						IL_0034:
						num = 5;
						continue;
					}
					if (costs.Count == 0)
					{
						break;
					}
					num = 4;
				}
			}
			return string.Empty;
		}

		private static string BuildSpendButtonLabel(List<(int, int)> costs)
		{
			return YIUIL10N.GetText((ExprUtility.Multiply((-796049221), (-1613443544))), (string)(CharacterUnlockHelper.BuildCostSpriteLabel((List<(int, int)>)(costs))));
		}

		public static List<cfg.ip_character.IPCharacterEnum> GetCycleOfCharacter(cfg.ip_character.IPCharacterEnum character)
		{
			int num2 = default;
						goto __obf_state_839_default;
			__obf_state_839_1:
				num2 = CharacterUnlockHelper.GetLastUnlockPeriodCycle();
				goto IL_004b;
			__obf_state_839_default:
				num2 = CharacterComponentSystem.GetCharacterInWhichPeriodCycle((cfg.ip_character.IPCharacterEnum)((int)character));
				if (num2 <= 0)
				{
					goto __obf_state_839_1;
				}
				goto IL_004b;
			__obf_state_839_2:
				{
					return CharacterComponentSystem.GetPeriodCycleCharacterList((num2));
				}
			IL_004b:
				goto __obf_state_839_2;


		}

		public static bool HasCharacterDetail(cfg.ip_character.IPCharacterEnum character)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((cfg.ip_character.TbCharacterDetail)(((Tables)(CfgManager.tables)).TbCharacterDetail)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)character)) != null;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((((Tables)(CfgManager.tables)).TbCharacterDetail == null) ? 1 : 0);
			}
		}

		public static bool CheckCharacterDetailOrTips(cfg.ip_character.IPCharacterEnum character)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (CharacterUnlockHelper.HasCharacterDetail((cfg.ip_character.IPCharacterEnum)((int)character)) ? 1 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
				{
					string text = YIUIL10N.GetText((300857));
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((305847420));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				}
			}
		}

		public static int GetLastUnlockPeriodCycle()
		{
			int num = 0;
			CharacterComponent characterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return characterComponent.LastUnlockPeriodCycle;
				}
				CharacterComponent characterComponent2 = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
				if (characterComponent2 == null)
				{
					characterComponent = characterComponent2;
					num = 1;
				}
				else
				{
					characterComponent = characterComponent2;
					num = 2;
				}
			}
		}

		public static int GetPeriodUnlockedCount(int periodId)
		{
			int num = 7;
			List<IPCharacterData> list2 = default;
			object obj = default;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			CharacterComponent characterComponent2 = default;
			int num3 = default;
			int num2 = default;
			IPCharacterData iPCharacterData = default;
			cfg.ip_character.IPCharacterEnum current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_00f6;
				case 2:
					Log.LogInfo((string)("[CharacterUnlock] 第{0}期环表为空，已解锁人数=0"), (periodId));
					return 0;
				case 4:
					list2 = (List<IPCharacterData>)obj;
					if (list2 != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					if (list.Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a2;
				case 3:
					obj2 = characterComponent2.IPCharacters;
					goto IL_00f6;
				default:
					list = CharacterComponentSystem.GetPeriodCycleCharacterList((periodId));
					if (list != null)
					{
						num = 0;
						continue;
					}
					goto IL_00a2;
				case 5:
				{
					num3 = 0;
					CharacterComponent characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (characterComponent == null)
					{
						characterComponent2 = characterComponent;
						num = 1;
					}
					else
					{
						characterComponent2 = characterComponent;
						num = 3;
					}
					continue;
				}
				case 6:
					{
						List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0214:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (num2 >= list2.Count)
										{
											break;
										}
										num = 1;
										continue;
									case 1:
										iPCharacterData = list2[num2];
										if (iPCharacterData != null)
										{
											num = 7;
											continue;
										}
										goto IL_0162;
									case 5:
										num3 += 1;
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0117;
										}
										num = 6;
										continue;
									case 4:
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_0208;
									case 0:
										if (iPCharacterData.Unlocked)
										{
											num = 5;
											continue;
										}
										goto IL_0162;
									default:
										current = enumerator.Current;
										num2 = 0;
										goto IL_0208;
									case 7:
										{
											if (iPCharacterData.IP == current)
											{
												num = 0;
												continue;
											}
											goto IL_0162;
										}
										IL_0208:
										num = 3;
										continue;
										IL_0162:
										num = 4;
										continue;
									}
									goto IL_0214;
									continue;
									end_IL_0117:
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
					IL_00f6:
					obj = obj2;
					num = 4;
					continue;
					IL_00a2:
					num = 2;
					continue;
				}
				break;
			}
			switch (0)
			{
			default:
				Log.LogInfo((string)("[CharacterUnlock] 第{0}期环上共{1}人，已解锁{2}人"), (periodId), (list.Count), (num3));
				return num3;
			}
		}

		public static bool IsCycleNoneUnlocked(cfg.ip_character.IPCharacterEnum character)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((CharacterUnlockHelper.GetPeriodUnlockedCount((num2)) > 0) ? 1 : 0) == 0;
				}
				num2 = CharacterComponentSystem.GetCharacterInWhichPeriodCycle((cfg.ip_character.IPCharacterEnum)((int)character));
				num = ((num2 <= 0) ? 1 : 2);
			}
		}

		public static bool CanCrossCycleWithDraftCard()
		{
			return (byte)(1) != 0;
		}

		public bool QueryUnlockable(cfg.ip_character.IPCharacterEnum characterEnum)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((CharacterUnlockHelper)(this)).HasEnoughCostItem((List<(int, int)>)(_commonCostData), (1101000003)) ? 0 : 3);
					break;
				default:
					num = ((!CharacterUnlockHelper.QueryInvitationUnlockable((cfg.ip_character.IPCharacterEnum)((int)characterEnum))) ? 6 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = ((!CharacterUnlockHelper.IsCycleNoneUnlocked((cfg.ip_character.IPCharacterEnum)((int)characterEnum))) ? 4 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return ((CharacterUnlockHelper)(this)).HasEnoughCostItem((List<(int, int)>)(_specialCostData), (0x3BEADC55 ^ 2054500631));
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private bool HasEnoughCostItem(List<(int, int)> costs, int itemId)
		{
			int num = 6;
			List<(int, int)> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<(int, int)>();
					num2 = 0;
					goto IL_0078;
				case 4:
					num = ((list.Count != 0) ? 5 : 1);
					break;
				case 0:
					if (costs[num2].Item1 == itemId)
					{
						num = 7;
						break;
					}
					goto IL_0080;
				case 2:
					num = ((num2 >= costs.Count) ? 4 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num2 += 1;
					goto IL_0078;
				case 7:
					list.Add(costs[num2]);
					goto IL_0080;
				case 5:
					{
						return ((CharacterUnlockHelper)(this)).HasEnoughGoods((List<(int, int)>)(list));
					}
					IL_0078:
					num = 2;
					break;
					IL_0080:
					num = 3;
					break;
				}
			}
		}

		public static bool QueryInvitationUnlockable(cfg.ip_character.IPCharacterEnum characterEnum)
		{
			int num = 22;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			int num3 = default;
			CharacterComponent characterComponent = default;
			int num4 = default;
			int count = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (list.Count == 0)
					{
						goto IL_00b6;
					}
					num = 5;
					break;
				case 17:
					num3 = list.IndexOf(characterEnum);
					num = ((num3 < 0) ? 23 : 15);
					break;
				case 5:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					num = ((characterComponent != null) ? 21 : 13);
					break;
				case 19:
					num4 = num3 + (1);
					goto IL_0100;
				case 16:
					num4 = -1;
					if (num3 < count - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					if (flag)
					{
						num = 2;
						break;
					}
					goto IL_0100;
				case 12:
					num2 = count - (1);
					goto IL_015a;
				case 3:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 0:
					num2 = num3 - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015a;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)characterEnum)) != null) ? 3 : 17);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					list = CharacterComponentSystem.GetPeriodCycleCharacterList((CharacterComponentSystem.GetCharacterInWhichPeriodCycle((cfg.ip_character.IPCharacterEnum)((int)characterEnum))));
					if (list != null)
					{
						num = 10;
						break;
					}
					goto IL_00b6;
				case 20:
					if (((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)list[num2])) != null)
					{
						num = 4;
						break;
					}
					goto IL_01f9;
				case 1:
					if (num4 != num3)
					{
						num = 8;
						break;
					}
					goto IL_0258;
				case 8:
					if (((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)list[num4])) != null)
					{
						num = 9;
						break;
					}
					goto IL_0258;
				case 2:
					num4 = 0;
					goto IL_0100;
				case 18:
					if (num2 != num3)
					{
						num = 20;
						break;
					}
					goto IL_01f9;
				case 23:
					return (byte)(0) != 0;
				case 7:
					if (num2 >= 0)
					{
						num = 18;
						break;
					}
					goto IL_01f9;
				case 14:
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_0258;
				case 15:
					count = list.Count;
					flag = ((count < ((cfg.ip_character.TbIPCharacterCONST)(((Tables)(CfgManager.tables)).TbIPCharacterCONST)).CycleWholeCount) ? 1 : 0) == 0;
					num2 = -1;
					if (num3 <= 0)
					{
						if (flag)
						{
							num = 12;
							break;
						}
						goto IL_015a;
					}
					num = 0;
					break;
				case 4:
					return (byte)(1) != 0;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_015a:
					num = 16;
					break;
					IL_00b6:
					num = 11;
					break;
					IL_0258:
					num = 6;
					break;
					IL_01f9:
					num = 14;
					break;
					IL_0100:
					num = 7;
					break;
				}
			}
		}

		public static bool CanUseInvitation(cfg.ip_character.IPCharacterEnum characterEnum)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return CharacterUnlockHelper.IsCycleNoneUnlocked((cfg.ip_character.IPCharacterEnum)((int)characterEnum));
				}
				num = ((!CharacterUnlockHelper.QueryInvitationUnlockable((cfg.ip_character.IPCharacterEnum)((int)characterEnum))) ? 1 : 0);
			}
		}

		public static int GetPrimaryUnlockType(cfg.ip_character.IPCharacterEnum characterEnum, bool unlockable)
		{
			if (unlockable)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ExprUtility.Xor((-2097817526), (-2097817525));
					}
					if (CharacterUnlockHelper.CanUseInvitation((cfg.ip_character.IPCharacterEnum)((int)characterEnum)))
					{
						num = 1;
						continue;
					}
					return 2;
				}
			}
			return 2;
		}

		[AsyncStateMachine(typeof(<RequestCharacterUnlockCost>d__37))]
		public unsafe ETTask RequestCharacterUnlockCost()
		{
			<RequestCharacterUnlockCost>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool HasEnoughGoods(List<(int, int)> cost)
		{
			int num = 2;
			bool result = default;
			BackpackComponent backpackComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					result = (byte)(1) != 0;
					backpackComponent = ((Entity)(YIUIComponent.Instance)).BackpackComp();
					num = ((cost != null) ? 1 : 0);
					break;
				case 1:
				{
					List<(int, int)>.Enumerator enumerator = cost.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
								{
									(int, int) current = enumerator.Current;
									if (((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((current.Item1)) < current.Item2)
									{
										num = 0;
										continue;
									}
									break;
								}
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return result;
								case 0:
									result = (byte)(0) != 0;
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
		}

		public bool CheckUnlockCondition()
		{
			int num = 2;
			CharacterComponent characterComponent2 = default;
			Func<IPCharacterData, bool> func2 = default;
			while (true)
			{
				CharacterComponent characterComponent;
				Func<IPCharacterData, bool> func;
				switch (num)
				{
				case 3:
					characterComponent = characterComponent2;
					func = (<>c.<>9__39_0 = (IPCharacterData ip) => ((ip.Level < 2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
					goto IL_00d1;
				default:
					num = ((ExprUtility.Add((((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetUnlockedIPCharacterCount()), (ExprUtility.Xor((-2097817526), (-2097817525)))) == 5) ? 0 : 4);
					break;
				case 1:
					return ((CharacterComponent)(characterComponent2)).GetUnlockedIPCharacter((Func<IPCharacterData, bool>)(func2)) != null;
				case 0:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					func = <>c.<>9__39_0;
					if (func == null)
					{
						func2 = func;
						characterComponent2 = characterComponent;
						num = 3;
						break;
					}
					goto IL_00d1;
				case 4:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00d1:
					func2 = func;
					characterComponent2 = characterComponent;
					num = 1;
					break;
				}
			}
		}

		public void OnOpenCostPop(Evt_OpenUnlockCostPop evt, string resName)
		{
			int num = 13;
			cfg.ip_character.IPCharacterEnum iP = default;
			string text = default;
			List<(int, int)> commonCostData = default;
			int num3 = default;
			CharacterComponent characterComponent = default;
			bool flag = default;
			List<(int, int)> specialCostData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					List<(int, int)> commonCostData2 = _commonCostData;
					((CharacterUnlockHelper)(this)).ShowUnlockConfirmPopup((cfg.ip_character.IPCharacterEnum)((int)iP), (string)(text), (List<(int, int)>)(commonCostData2), (EnumVtuberUnlockType)(ExprUtility.Xor((-2097817526), (-2097817525))), (List<(int, int)>)(null), (EnumVtuberUnlockType)(0), (((byte)(0))) != 0);
					goto IL_004b;
				}
				case 1:
					((CharacterUnlockHelper)(this)).ShowUnlockConfirmPopup((cfg.ip_character.IPCharacterEnum)((int)iP), (string)(text), (List<(int, int)>)(commonCostData), (EnumVtuberUnlockType)(ExprUtility.Xor((-2097817526), (-2097817525))), (List<(int, int)>)(null), (EnumVtuberUnlockType)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0);
					goto IL_004b;
				case 10:
				{
					string text2 = ((string)(YIUIL10N.GetText((300561)))).ToStyle((ETextStyle)(2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num4 = 0;
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((0x5A220E09 ^ 1212886783));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					goto IL_004b;
				}
				case 12:
					num3 = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacterCount();
					goto IL_02de;
				case 8:
				{
					string text4 = YIUIL10N.GetText((ExprUtility.Add((-2087125583), (2087426189))));
					int num6 = 0;
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((360358482));
					UIHelper.ShowTips((string)(text4), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 2:
				{
					iP = (cfg.ip_character.IPCharacterEnum)evt.IP;
					flag = CharacterUnlockHelper.CanUseInvitation((cfg.ip_character.IPCharacterEnum)((int)iP));
					specialCostData = _specialCostData;
					string arg = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName((evt.IP));
					string text3 = $"<绿>{arg}<End>";
					text = YIUIL10N.GetText((300855), (string)(text3));
					if (isNewbieGuide)
					{
						num = 7;
					}
					else
					{
						num = (flag ? 0 : 11);
					}
					break;
				}
				default:
					ResName = resName;
					num = ((!((CharacterUnlockHelper)(this)).CheckUnlockCondition()) ? 8 : 2);
					break;
				case 0:
					commonCostData = _commonCostData;
					num = ((!((CharacterUnlockHelper)(this)).HasEnoughCostItem((List<(int, int)>)(_specialCostData), (ExprUtility.Xor((1005247573), (2054500631))))) ? 1 : 5);
					break;
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (characterComponent != null)
					{
						num = 12;
						break;
					}
					goto IL_02de;
				case 6:
					((CharacterUnlockHelper)(this)).ShowUnlockConfirmPopup((cfg.ip_character.IPCharacterEnum)((int)iP), (string)(text), (List<(int, int)>)(specialCostData), (EnumVtuberUnlockType)(2), (List<(int, int)>)(null), (EnumVtuberUnlockType)(0), (((byte)(0))) != 0);
					goto IL_004b;
				case 9:
				{
					int num2 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS - (1);
					if (num3 >= num2)
					{
						num = 6;
					}
					else
					{
						num = ((!flag) ? 10 : 3);
					}
					break;
				}
				case 11:
					((CharacterUnlockHelper)(this)).ShowUnlockConfirmPopup((cfg.ip_character.IPCharacterEnum)((int)iP), (string)(text), (List<(int, int)>)(specialCostData), (EnumVtuberUnlockType)(2), (List<(int, int)>)(null), (EnumVtuberUnlockType)(ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_004b;
				case 5:
					((CharacterUnlockHelper)(this)).ShowUnlockConfirmPopup((cfg.ip_character.IPCharacterEnum)((int)iP), (string)(text), (List<(int, int)>)(commonCostData), (EnumVtuberUnlockType)(ExprUtility.Xor((-2097817526), (-2097817525))), (List<(int, int)>)(specialCostData), (EnumVtuberUnlockType)(2), (((byte)(1))) != 0);
					goto IL_004b;
				case 4:
					{
						((DataAnalysisComponent)(((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp())).OpenSpecialPanelNumberLog((string)("UnLockCharacterTip"), (string)(ResName));
						return;
					}
					IL_02de:
					num = 9;
					break;
					IL_004b:
					num = 4;
					break;
				}
			}
		}

		private void ShowUnlockConfirmPopup(cfg.ip_character.IPCharacterEnum ip, string content, List<(int, int)> rightCost, EnumVtuberUnlockType rightUnlockType, List<(int, int)> leftCost, EnumVtuberUnlockType leftUnlockType, bool confirmDraftCard)
		{
			int num = 5;
			<>c__DisplayClass41_0 obj = default;
			PopupData popupData6 = default;
			PopupData popupData5 = default;
			bool flag = default;
			int num3 = default;
			MessageBoxStyle messageBoxStyle = default;
			PopupData popupData2 = default;
			PopupData popupData3 = default;
			object cancelLabel = default;
			while (true)
			{
				int num2;
				PopupData popupData7;
				PopupData popupData8;
				string text;
				switch (num)
				{
				case 0:
					num2 = ((obj.leftCost.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0150;
				case 7:
					popupData7 = popupData6;
					popupData8 = popupData5;
					text = "取消";
					goto IL_017b;
				default:
					obj = new <>c__DisplayClass41_0();
					obj.rightUnlockType = rightUnlockType;
					obj.rightCost = rightCost;
					obj.leftUnlockType = leftUnlockType;
					obj.leftCost = leftCost;
					obj.confirmDraftCard = confirmDraftCard;
					obj.<>4__this = this;
					obj.ip = ip;
					num = ((obj.leftCost != null) ? 0 : 6);
					break;
				case 1:
					popupData7 = popupData6;
					popupData8 = popupData5;
					text = CharacterUnlockHelper.BuildSpendButtonLabel((List<(int, int)>)(obj.leftCost));
					goto IL_017b;
				case 8:
					flag = (byte)num3 != 0;
					messageBoxStyle = (MessageBoxStyle)5;
					if (flag)
					{
						num = 4;
						break;
					}
					goto IL_012e;
				case 2:
				{
					PopupData popupData4 = new PopupData
					{
						Title = "提示",
						ContentText = content,
						OkLabel = CharacterUnlockHelper.BuildSpendButtonLabel((List<(int, int)>)(obj.rightCost))
					};
					if (!flag)
					{
						popupData5 = popupData4;
						popupData6 = popupData4;
						num = 7;
					}
					else
					{
						popupData5 = popupData4;
						popupData6 = popupData4;
						num = 1;
					}
					break;
				}
				case 6:
					num2 = 0;
					goto IL_0150;
				case 4:
					messageBoxStyle = (MessageBoxStyle)((int)messageBoxStyle | 2);
					goto IL_012e;
				case 3:
					{
						PopupData popupData = popupData2;
						popupData3.CancelLabel = (string)cancelLabel;
						popupData.Style = messageBoxStyle;
						popupData.PopupState = (CommonPopupState)(1);
						popupData.ConfirmBtnStyle = (BtnPopupStyle)(0);
						popupData.CancelBtnStyle = (BtnPopupStyle)ExprUtility.Multiply((-1691519837), (0));
						popupData.Callback = obj.<ShowUnlockConfirmPopup>b__0;
						TraceRt.ViewEnter((ExprUtility.Add((1410614892), (-1085251097))));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_0150:
					num3 = num2;
					num = 8;
					break;
					IL_017b:
					cancelLabel = text;
					popupData3 = popupData8;
					popupData2 = popupData7;
					num = 3;
					break;
					IL_012e:
					num = 2;
					break;
				}
			}
		}

		private unsafe void ShowDraftCardSecondConfirm(cfg.ip_character.IPCharacterEnum ip, List<(int, int)> draftCost)
		{
			<>c__DisplayClass42_0 CS$<>8__locals4 = new <>c__DisplayClass42_0();
			CS$<>8__locals4.<>4__this = this;
			CS$<>8__locals4.ip = ip;
			CS$<>8__locals4.draftCost = draftCost;
			string contentText = ((string)(YIUIL10N.GetText((300851)))).ToStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0);
			PopupData popupData = new PopupData
			{
				Title = "提示",
				ContentText = contentText,
				OkLabel = "确定",
				CancelLabel = "取消",
				Style = (MessageBoxStyle)7,
				PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
				ConfirmBtnStyle = (BtnPopupStyle)ExprUtility.Multiply((-1691519837), (0)),
				CancelBtnStyle = (BtnPopupStyle)(0),
				Callback = [AsyncStateMachine(typeof(<>c__DisplayClass42_0.<<ShowDraftCardSecondConfirm>b__0>d))] (MessageBoxStyle click, Func<ETTask> closeAction) =>
				{
					<>c__DisplayClass42_0.<<ShowDraftCardSecondConfirm>b__0>d obj = default;
					obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
					obj.<>4__this = CS$<>8__locals4;
					obj.click = click;
					obj.closeAction = closeAction;
					obj.<>1__state = -1;
					((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
					return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
				}
			};
			TraceRt.ViewEnter((0x44A71F1B ^ 1146983043));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<TryUnlockWithCost>d__43))]
		private unsafe ETTask TryUnlockWithCost(cfg.ip_character.IPCharacterEnum ip, EnumVtuberUnlockType unlockType, List<(int, int)> payCost)
		{
			<TryUnlockWithCost>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.ip = ip;
			obj.unlockType = unlockType;
			obj.payCost = payCost;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ErrCodeCallback(string retMsg, int errCode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					string text = YIUIL10N.GetText((300858));
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((46346149));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = ((errCode == -300601) ? 2 : 1);
					break;
				case 1:
					NetWorkUtils.ShowErrorMessageFromServer((string)(retMsg), (errCode), (Scene)(YIUIComponent.ClientScene), (System.Action)(null));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<FlushUnlockStoryAsync>d__45))]
		public unsafe ETTask FlushUnlockStoryAsync()
		{
			<FlushUnlockStoryAsync>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
