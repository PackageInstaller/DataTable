namespace VGame.YIUI.CharacterUnlock
{
	[PanelEvent]
	public sealed class CharacterUnlockPanel : CharacterUnlockPanelBase, IYIUIOpen<bool, int>, IYIUIOpen, IYIUIOpen<List<string>>, IYIUIOpen<Action<bool>, Action<bool>>, IYIUIOpen<int>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <<BackToDormitory>b__90_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0104;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((BasePanel)(characterUnlockPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0104;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0104:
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
		private struct <<BackToLobby>b__89_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((BasePanel)(characterUnlockPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_004d;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <AfterUnlockStory>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						3 => 12, 
						0 => 10, 
						1 => 11, 
						2 => 14, 
						_ => 1, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PureWhitePanel>((EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_017b;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_017b;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0279;
						case 2:
							if (((CharacterUnlockPanel)(characterUnlockPanel)).GetNeedUnlockCount() <= 0)
							{
								num2 = 4;
								break;
							}
							goto IL_0255;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).UpdateServerInfo())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								break;
							}
							goto IL_01ec;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0398;
						default:
							characterUnlockPanel._playAnyStory = (byte)(1) != 0;
							if (characterUnlockPanel.isNewbieGuide)
							{
								num2 = 2;
								break;
							}
							goto IL_0255;
						case 7:
							((ETTask)(eTTask)).GetResult();
							((ETTask)(((CharacterUnlockHelper)(characterUnlockPanel.unlockHelper)).FlushUnlockStoryAsync())).Coroutine();
							eTTask = ((ETTask)(((CharacterUnlockHelper)(characterUnlockPanel.unlockHelper)).RequestCharacterUnlockCost())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								break;
							}
							goto IL_0279;
						case 9:
							((ETTask)(eTTask)).GetResult();
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<WhiteScreenLoadingPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							goto end_IL_0037;
						case 16:
							((CharacterUnlockPanel)(characterUnlockPanel)).SetCanOperation((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((CharacterUnlockPanel)(characterUnlockPanel)).PlayBGM((SignalStateType)(0));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<WhiteScreenLoadingPanel, WhiteScreenLoadingFadeMode>((WhiteScreenLoadingFadeMode)(2), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_0398;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ec;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							((ETTask)(((CharacterUnlockHelper)(characterUnlockPanel.unlockHelper)).FlushUnlockStoryAsync())).Coroutine();
							Log.LogInfo((string)("[Newbie] 完成角色解锁，进入下一步"));
							((ETTask)(NewbieHelper.NewbieEnterGame((System.Action)(null)))).Coroutine();
							goto end_IL_0037;
						case 8:
							((ETTask)(eTTask)).GetResult();
							if (((CharacterUnlockPanel)(characterUnlockPanel)).IsNewbieLastUnlock())
							{
								num2 = 3;
								break;
							}
							goto IL_0285;
						case 3:
							{
								((ETTask)(((BasePanel)(characterUnlockPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
								goto IL_0285;
							}
							IL_0285:
							num2 = 15;
							break;
							IL_0279:
							num2 = 5;
							break;
							IL_0398:
							num2 = 7;
							break;
							IL_01ec:
							num2 = 9;
							break;
							IL_017b:
							num2 = 8;
							break;
							IL_0255:
							num2 = 16;
							break;
						}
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackFromCharacterDetail>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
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
							goto IL_00c4;
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterDetailsPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00c4;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterUnlockPanel)(characterUnlockPanel)).RefreshNewbieUnlockTips();
								break;
							}
							IL_00c4:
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
		private struct <BackToDormitory>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel CS$<>8__locals4 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 6);
					ETTask eTTask = default;
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					string text = default;
					object obj = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num != (1)) ? 5 : 10);
							break;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0204;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0155;
						case 1:
							eTTask = ((ETTask)(((BasePanel)(CS$<>8__locals4)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_0204;
						case 2:
							eTTask = ((ETTask)(SystemStoryUtil.PlayDormitoryStory((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (string)(text), (Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<<BackToDormitory>b__90_0>d))] () =>
							{
								<<BackToDormitory>b__90_0>d obj2 = default;
								obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj2.<>4__this = CS$<>8__locals4;
								obj2.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref obj2);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_0155;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							text = (string)obj;
							num2 = ((!CS$<>8__locals4._playAnyStory) ? 1 : 2);
							break;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 5:
							{
								iPCharacterEnum = ((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).GetCurrentDormCharacter();
								obj = ((!CS$<>8__locals4._playAnyStory) ? string.Empty : "CommonLoadingPanel");
								num2 = 0;
								break;
							}
							IL_0155:
							num2 = 7;
							break;
							IL_0204:
							num2 = 4;
							break;
						}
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackToLobby>d__89 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel CS$<>8__locals4 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 10 : 7);
					ETTask eTTask = default;
					string text = default;
					object obj = default;
					while (true)
					{
						string text2;
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013e;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 4:
							text = (string)obj;
							num2 = ((!CS$<>8__locals4._playAnyStory) ? 8 : 6);
							continue;
						case 9:
							text2 = ((!CS$<>8__locals4._playAnyStory) ? string.Empty : "CommonLoadingPanel");
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d4;
						case 8:
							eTTask = ((ETTask)(((BasePanel)(CS$<>8__locals4)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_013e;
						default:
							num2 = ((num == (1)) ? 1 : 9);
							continue;
						case 6:
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)(text), (Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<<BackToLobby>b__89_0>d))] () =>
							{
								<<BackToLobby>b__89_0>d obj2 = default;
								obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj2.<>4__this = CS$<>8__locals4;
								obj2.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref obj2);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
							})), (LobbyDisplayRequest)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01d4;
						case 3:
							{
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_01d4:
							num2 = 0;
							continue;
							IL_013e:
							num2 = 2;
							continue;
						}
						obj = text2;
						num2 = 4;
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
		private struct <OnCloseTween>d__87 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComCharacterUnlockPanelUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0103;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0103:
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
		private struct <OnEventCloseAction>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 15, 
						2 => 5, 
						1 => 13, 
						_ => 16, 
					};
					ETTask awaiter = default;
					SystemDomainComponent systemDomainComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							((ETTask)(awaiter)).GetResult();
							goto end_IL_0037;
						case 15:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0246;
						case 9:
							((ETTask)(awaiter)).GetResult();
							goto end_IL_0037;
						case 5:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 2:
							awaiter = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).BackToLobby())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0246;
						case 7:
							awaiter = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).BackToDormitory())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_039a;
						case 13:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_039a;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 4:
							characterUnlockPanel._closeCallback(characterUnlockPanel._playAnyStory);
							goto end_IL_0037;
						case 11:
							systemDomainComponent = ((Entity)(YIUIComponent.ClientScene)).SystemDomainComp();
							num2 = ((!((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(ExprUtility.Xor((-2097817526), (-2097817525))))) ? 14 : 2);
							continue;
						case 14:
							num2 = (((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(4)) ? 7 : 6);
							continue;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 3:
							((ETTask)(awaiter)).GetResult();
							goto end_IL_0037;
						case 1:
							if (characterUnlockPanel._playAnyStory)
							{
								num2 = 4;
								continue;
							}
							goto IL_0274;
						case 6:
							awaiter = ((ETTask)(((BasePanel)(characterUnlockPanel)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							break;
						default:
							{
								if (characterUnlockPanel._closeCallback != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0274;
							}
							IL_0246:
							num2 = 3;
							continue;
							IL_039a:
							num2 = 9;
							continue;
							IL_0274:
							num2 = 11;
							continue;
						}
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventHomeAction>d__91 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 3:
							awaiter = ((ETTask)(((BasePanel)(characterUnlockPanel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0174;
						default:
							if (characterUnlockPanel._homeCallback != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_015c;
						case 5:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0174;
						case 1:
							characterUnlockPanel._homeCallback(characterUnlockPanel._playAnyStory);
							break;
						case 0:
							if (characterUnlockPanel._playAnyStory)
							{
								num2 = 1;
								continue;
							}
							goto IL_015c;
						case 4:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_0174:
							num2 = 4;
							continue;
							IL_015c:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((CharacterUnlockPanel)(characterUnlockPanel)).OpenNormal((1), (Action<bool>)(null), (Action<bool>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0064;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0064;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0064:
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
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterUnlockPanel <>4__this;

			public int periodId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((CharacterUnlockPanel)(characterUnlockPanel)).OpenNormal((periodId), (Action<bool>)(null), (Action<bool>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b3;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b3;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00b3:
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
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<string> pParams;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							bool flag2 = Convert.ToBoolean(pParams[0]);
							int num3 = Convert.ToInt32(pParams[1]);
							eTTask = ((ETTask<bool>)(((CharacterUnlockPanel)(characterUnlockPanel)).OnOpen(((flag2 ? ((byte)1) : ((byte)0))) != 0, (num3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00f2;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00f2:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__79 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool IsNewbieGuide;

			public CharacterUnlockPanel <>4__this;

			public int count;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (IsNewbieGuide)
							{
								num2 = 9;
								continue;
							}
							goto IL_00d6;
						case 10:
							Log.Error((string)("传入待解锁个数与实际个数不符合!!!"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f6;
						case 7:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01f6;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0283;
						case 4:
							((CharacterUnlockPanel)(characterUnlockPanel)).CharacterItemBindIP();
							((CharacterUnlockPanel)(characterUnlockPanel)).SyncPeriodToggle();
							((CharacterUnlockPanel)(characterUnlockPanel)).RefreshMysteryCharacterVisible();
							characterUnlockPanel.isNewbieGuide = IsNewbieGuide;
							((UIBase)(characterUnlockPanel)).SetActive((((byte)(0))) != 0);
							eTTask = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).UpdateServerInfo())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0283;
						default:
							num2 = ((num == (1)) ? 0 : 7);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							if (((CharacterUnlockPanel)(characterUnlockPanel)).GetNeedUnlockCount() != count)
							{
								num2 = 10;
								continue;
							}
							goto IL_00d6;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterUnlockPanel)(characterUnlockPanel)).SetCanOperation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((UIBase)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_UIPanel_Back)).SetActive(((((characterUnlockPanel.isNewbieGuide ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_01f6:
							num2 = 6;
							continue;
							IL_0283:
							num2 = 2;
							continue;
							IL_00d6:
							num2 = 4;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterUnlockPanel <>4__this;

			public Action<bool> closeCallback;

			public Action<bool> homeCallback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						default:
							eTTask = ((ETTask<bool>)(((CharacterUnlockPanel)(characterUnlockPanel)).OpenNormal((ExprUtility.Xor((-2097817526), (-2097817525))), (Action<bool>)(closeCallback), (Action<bool>)(homeCallback)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_008b;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_008b:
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
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpenDetails>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			public Evt_OpenDetails evt;

			private void MoveNext()
			{
				switch (0)
				{
				}
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).OpenCharacterDetailPanel((evt)))).Coroutine();
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							((ETTask)(((UIAnimationAdapter)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComPnl_BgUIAnimationAdapter)).Play((string)("UI_Pnl_Bg_Loop"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
							ETTask[] array = new ETTask[2];
							array[0] = ((UIAnimationAdapter)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComCharacterUnlockPanelUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0));
							array[1] = ((CharacterUnlockPanel)(characterUnlockPanel)).PlayItemShowAnimSequence();
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_015a;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015a;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015a:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OpenCharacterDetailPanel>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			public Evt_OpenDetails evt;

			private cfg.ip_character.IPCharacterEnum <characterIP>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel CS$<>8__locals10 = <>4__this;
				try
				{
					int num2 = 1;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							if (CS$<>8__locals10._openingDetail)
							{
								goto end_IL_0032;
							}
							num2 = 2;
							continue;
						case 2:
							((CharacterUnlockPanel)(CS$<>8__locals10)).SetCanOperation((((byte)(0))) != 0);
							break;
						}
						try
						{
							num2 = num switch
							{
								1 => 7, 
								0 => 2, 
								2 => 6, 
								_ => 11, 
							};
							while (true)
							{
								switch (num2)
								{
								case 7:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0408;
								case 8:
									if (!((ETTask<bool>)(eTTask2)).GetResult())
									{
										break;
									}
									num2 = 5;
									continue;
								case 5:
									eTTask = ((ETTask)(SystemStoryUtil.PlayCharacterDetailStory((cfg.ip_character.IPCharacterEnum)((int)<characterIP>5__2), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 10;
										continue;
									}
									goto IL_0408;
								case 2:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0267;
								case 0:
									((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
									{
										Key = "FourthCharacterUnlockSucceed"
									}));
									CS$<>8__locals10._openingDetail = (byte)(1) != 0;
									eTTask2 = ((ETTask<bool>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).RequestCharacterDetailInfo((cfg.ip_character.IPCharacterEnum)((int)<characterIP>5__2)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0267;
								case 6:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0256;
								default:
									<characterIP>5__2 = (cfg.ip_character.IPCharacterEnum)evt.IP;
									if (!CharacterUnlockHelper.CheckCharacterDetailOrTips((cfg.ip_character.IPCharacterEnum)((int)<characterIP>5__2)))
									{
										break;
									}
									num2 = 0;
									continue;
								case 9:
									((ETTask)(eTTask)).GetResult();
									CS$<>8__locals10._playAnyStory = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterDetailsPanel, int, bool, System.Action, string, bool>((evt.IP), ((((CS$<>8__locals10.isNewbieGuide ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (System.Action)((System.Action)(() =>
									{
										((ETTask)(((CharacterUnlockPanel)(CS$<>8__locals10)).BackFromCharacterDetail())).Coroutine();
									})), (string)("CharacterUnlockPanel"), ((CS$<>8__locals10.isNewbieGuide ? ((byte)1) : ((byte)0))) != 0, (EWindowOpenOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0256;
								case 10:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 3:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 4:
									{
										((ETTask)(eTTask)).GetResult();
										CS$<>8__locals10._openingDetail = (byte)(0) != 0;
										break;
									}
									IL_0256:
									num2 = 4;
									continue;
									IL_0408:
									num2 = 9;
									continue;
									IL_0267:
									num2 = 8;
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
								case 0:
									CS$<>8__locals10._openingDetail = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									((CharacterUnlockPanel)(CS$<>8__locals10)).SetCanOperation((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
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
						continue;
						end_IL_0032:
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
		private struct <OpenNormal>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterUnlockPanel <>4__this;

			public Action<bool> closeCallback;

			public Action<bool> homeCallback;

			public int targetPeriodId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask<bool> eTTask = default;
					CharacterUnlockPanel characterUnlockPanel3 = default;
					CharacterUnlockPanel characterUnlockPanel4 = default;
					int periodId = default;
					while (true)
					{
						CharacterUnlockPanel characterUnlockPanel2;
						int num3;
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							characterUnlockPanel2 = characterUnlockPanel3;
							num3 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01be;
						case 6:
							characterUnlockPanel4.periodId = periodId;
							eTTask = ((ETTask<bool>)(((CharacterUnlockPanel)(characterUnlockPanel)).OnOpen((((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00a3;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						default:
							characterUnlockPanel._closeCallback = closeCallback;
							characterUnlockPanel._homeCallback = homeCallback;
							characterUnlockPanel._playAnyStory = (byte)(0) != 0;
							if (targetPeriodId <= 0)
							{
								characterUnlockPanel3 = characterUnlockPanel;
								num2 = 1;
							}
							else
							{
								characterUnlockPanel3 = characterUnlockPanel;
								num2 = 0;
							}
							continue;
						case 0:
							characterUnlockPanel2 = characterUnlockPanel3;
							num3 = targetPeriodId;
							goto IL_01be;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01be:
							periodId = num3;
							characterUnlockPanel4 = characterUnlockPanel2;
							num2 = 6;
							continue;
							IL_00a3:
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
		private struct <PlayItemShowAnimSequence>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						case 6:
							num2 = ((num3 < characterUnlockPanel._characterItems.Count) ? 3 : 5);
							continue;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0130;
						case 3:
							((ETTask)(((CharacterUnlockItem)(characterUnlockPanel._characterItems[num3])).PlayShowAnimation())).Coroutine();
							num3 = ExprUtility.Add((num3), (1));
							goto IL_008d;
						default:
							num3 = 0;
							goto IL_008d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008d:
							num2 = 6;
							continue;
							IL_0130:
							num2 = 4;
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
		private struct <PlayUnlockAnim>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			public int IP;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					ETTask eTTask = default;
					CharacterUnlockItem characterUnlockItem = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							characterUnlockItem = ((CharacterUnlockPanel)(characterUnlockPanel)).GetItemByID((cfg.ip_character.IPCharacterEnum)(IP));
							((CharacterUnlockPanel)(characterUnlockPanel)).SetCanOperation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (characterUnlockItem != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_010f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014f;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_010f;
						case 0:
							eTTask = ((ETTask)(((CharacterUnlockItem)(characterUnlockItem)).PlayUnlockAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_014f;
						case 5:
							{
								((CharacterUnlockPanel)(characterUnlockPanel)).PlayBGM((SignalStateType)(1));
								break;
							}
							IL_010f:
							num2 = 5;
							continue;
							IL_014f:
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
		private struct <RefreshAfterDetailUnlock>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).UpdateServerInfo())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_010b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						default:
							num2 = ((num != (1)) ? 3 : 6);
							continue;
						case 3:
							eTTask = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).RequestCharacterUnlockCost())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01ad;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterUnlockPanel)(characterUnlockPanel)).RefreshNewbieUnlockTips();
								break;
							}
							IL_010b:
							num2 = 1;
							continue;
							IL_01ad:
							num2 = 4;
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
		private struct <RefreshPeriodItemsShow>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).UpdateServerInfo())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f5;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f5;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f5:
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
		private struct <RequestCharacterUnlockCost>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c7;
						default:
							((CharacterUnlockPanel)(characterUnlockPanel)).InitUnlockHelper();
							eTTask = ((ETTask)(((CharacterUnlockHelper)(characterUnlockPanel.unlockHelper)).RequestCharacterUnlockCost())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c7;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c7:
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
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestNetworkAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006d;
						default:
							eTTask = ((ETTask)(((CharacterUnlockPanel)(characterUnlockPanel)).RequestCharacterUnlockCost())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_006d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006d:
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
		private struct <ShowUnlockRuleTips>d__94 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					List<(string, string)> list = default;
					int num3 = default;
					List<TextParagraph> list2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01bb;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bb;
						case 2:
							num2 = ((num3 < list2.Count) ? 5 : 3);
							continue;
						default:
							list2 = Lang.GetTextParagraphs((string)(YIUIL10N.GetText((300767))));
							list = new List<(string, string)>(list2.Count);
							num3 = 0;
							goto IL_015c;
						case 5:
							list.Add((list2[num3].Title, list2[num3].Content));
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_015c;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015c:
							num2 = 2;
							continue;
							IL_01bb:
							num2 = 6;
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
		private struct <SwitchPeriod>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int targetPeriodId;

			public CharacterUnlockPanel <>4__this;

			private bool <periodSwitchable>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = 3;
					List<cfg.ip_character.IPCharacterEnum> list = default;
					bool flag = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (targetPeriodId == characterUnlockPanel.periodId)
							{
								goto end_IL_0032;
							}
							num2 = 4;
							continue;
						case 2:
							if (list.Count == 0)
							{
								goto IL_007c;
							}
							num2 = 1;
							continue;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 0;
								continue;
							}
							break;
						case 4:
							list = CharacterComponentSystem.GetPeriodCycleCharacterList((targetPeriodId));
							if (list != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_007c;
						case 5:
						{
							string text = YIUIL10N.GetText((0x1B3A5ABE ^ 457100683));
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((213689366));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0032;
						}
						case 1:
							{
								flag = targetPeriodId > (1);
								characterUnlockPanel.periodId = targetPeriodId;
								<periodSwitchable>5__2 = ((CanvasGroup)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComToggleGruopCanvasGroup)).interactable;
								((CanvasGroup)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComToggleGruopCanvasGroup)).interactable = (((byte)(0))) != 0;
								break;
							}
							IL_007c:
							num2 = 5;
							continue;
						}
						try
						{
							num2 = ((num != 0) ? 6 : 7);
							while (true)
							{
								switch (num2)
								{
								case 1:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_01b8;
								case 8:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_01b8;
								case 5:
									((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30155), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
									eTTask = ((ETTask)(((UIAnimationAdapter)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComCharacterUnlockPanelUIAnimationAdapter)).Play((string)("UI_CharacterUnlockPanel_Switch_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 8;
										break;
									}
									goto IL_0354;
								default:
									if (num == (1))
									{
										num2 = 4;
									}
									else
									{
										num2 = ((!flag) ? 0 : 5);
									}
									break;
								case 0:
									((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((1458463055), (-1458432899))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
									eTTask = ((ETTask)(((UIAnimationAdapter)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComCharacterUnlockPanelUIAnimationAdapter)).Play((string)("UI_CharacterUnlockPanel_Switch_Show"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										break;
									}
									goto IL_0348;
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0348;
								case 7:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0354;
								case 3:
									{
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									}
									IL_0348:
									num2 = 1;
									break;
									IL_0354:
									num2 = 2;
									break;
								}
								continue;
								end_IL_01b8:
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
									((CanvasGroup)(((CharacterUnlockPanelBase)(characterUnlockPanel)).u_ComToggleGruopCanvasGroup)).interactable = ((<periodSwitchable>5__2 ? ((byte)1) : ((byte)0))) != 0;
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
						continue;
						end_IL_0032:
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
		private struct <UpdateServerInfo>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockPanel characterUnlockPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(characterUnlockPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0054;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								List<CharacterUnlockItem>.Enumerator enumerator = characterUnlockPanel._characterItems.GetEnumerator();
								try
								{
									while (true)
									{
										IL_015c:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_013e;
												}
												num2 = 1;
												continue;
											}
											((CharacterUnlockItem)(enumerator.Current)).UpdateServerInfo((List<(int, int)>)(((CharacterUnlockHelper)(characterUnlockPanel.unlockHelper)).CommonCostData), (List<(int, int)>)(((CharacterUnlockHelper)(characterUnlockPanel.unlockHelper)).SpecialCostData));
											goto IL_015c;
											continue;
											end_IL_013e:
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
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
								switch (0)
								{
								default:
									((CharacterUnlockPanel)(characterUnlockPanel)).UpdateCurrency();
									break;
								}
								break;
							}
							IL_0054:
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

		private const int DefaultPeriodId = 1;

		private List<CharacterUnlockItem> _characterItems = new List<CharacterUnlockItem>();

		private RectTransform[] _unkownSlots;

		private CharacterUnkownItem[] _slotUnkownItems;

		private CharacterComponent _characterComponent;

		private CharacterUnlockHelper unlockHelper;

		private bool stopRun;

		private bool isNewbieGuide;

		private Action<bool> _closeCallback;

		private Action<bool> _homeCallback;

		private bool _playAnyStory;

		private bool _openingDetail;

		private const int NewbieFirstUnlockHint = 300553;

		private const int UnKnowHintID = 300555;

		private const int UnlockRuleHintID = 300767;

		private const int HelpLabelTextID = 300852;

		private const int PeriodClosedTextID = 300853;

		private const int UnlockRuleTitleTextID = 300854;

		public const int NewbieTwiceHintID = 300561;

		private const int NewbieLastHintID = 300562;

		private const int Play_ui_system_charmain_enter = 30033;

		private const int Play_ui_system_charmain_loop = 30034;

		private const int Play_ui_system_charmain_zoom_in = 30155;

		private const int Play_ui_system_charmain_zoom_out = 30156;

		private const string PeriodSwitchHideAnim = "UI_CharacterUnlockPanel_Switch_Hide";

		private const string PeriodSwitchShowAnim = "UI_CharacterUnlockPanel_Switch_Show";

		private const string PnlBgLoopAnim = "UI_Pnl_Bg_Loop";

		private int periodId = ExprUtility.Xor((-2097817526), (-2097817525));

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__27))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitializeData()
		{
			((CharacterUnlockPanel)(this)).BuildUnkownSlots();
			((Panel_Back)(((CharacterUnlockPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnEventCloseAction)));
			((Panel_Back)(((CharacterUnlockPanelBase)(this)).u_UIPanel_Back)).SetClickHome((System.Action)(new System.Action(OnEventHomeAction)));
			((CharacterUnlockPanel)(this)).InitText();
			((CharacterUnlockPanel)(this)).InitUnlockHelper();
			((CharacterUnlockPanel)(this)).InitCurrency();
			((CharacterUnlockPanel)(this)).InitPeriodToggle();
		}

		private void InitText()
		{
			((TMP_Text)(((CharacterUnlockPanelBase)(this)).u_ComTxt_Name_1TextMeshProUGUI)).text = (string)(Lang.GetText((300812), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((CharacterUnlockPanelBase)(this)).u_ComTxt_Name_2TextMeshProUGUI)).text = (string)(Lang.GetText((300813), (((byte)(0))) != 0));
			((TMP_Text)(((CharacterUnlockPanelBase)(this)).u_ComTxt_HelpTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300852)));
		}

		private void InitUnlockHelper()
		{
						goto __obf_state_841_default;
			__obf_state_841_1:
				if (unlockHelper == null)
				{
					goto __obf_state_841_3;
				}
				return;
			__obf_state_841_3:
				unlockHelper = new CharacterUnlockHelper();
				unlockHelper.BeforeUnlockStory = PlayUnlockAnim;
				unlockHelper.AfterUnlockStory = AfterUnlockStory;
				return;
			__obf_state_841_2:
				_characterComponent = ((Entity)(YIUIComponent.Instance)).CharacterComp();
				goto IL_0066;
			__obf_state_841_default:
				{
					if (_characterComponent == null)
					{
						goto __obf_state_841_2;
					}
					goto IL_0066;
				}
			IL_0066:
				goto __obf_state_841_1;


		}

		private void CharacterItemBindIP()
		{
			int num = 1;
			List<CharacterUnlockItem> list = default;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			List<cfg.ip_character.IPCharacterEnum> list2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					((UIBase)(list[num2])).SetActive((((byte)(0))) != 0);
					((CharacterUnlockPanel)(this)).ShowUnkownAtSlot((num2));
					goto IL_0101;
				case 3:
					((UIBase)(list[num4])).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CharacterUnlockPanel)(this)).HideUnkownAtSlot((num4));
					num4 += 1;
					goto IL_0076;
				case 8:
					if (num4 >= num5)
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					Log.Error((string)("星图角色序列不正确!!"));
					num4 = 0;
					goto IL_0076;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c5;
				case 11:
					num3 = 0;
					break;
				case 7:
					if (num2 < num5)
					{
						num = 12;
						continue;
					}
					return;
				case 0:
					num5 = num6;
					if (list2 != null)
					{
						num = 6;
						continue;
					}
					goto IL_0210;
				case 12:
					num = ((num2 >= list2.Count) ? 2 : 5);
					continue;
				case 9:
					num2 = 0;
					goto IL_01c5;
				case 6:
					if (list2.Count != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0210;
				default:
					list = ((CharacterUnlockPanelBase)(this)).CharacterUnlockItemList;
					list2 = CharacterComponentSystem.GetPeriodCycleCharacterList((periodId));
					_characterItems.Clear();
					if (list != null)
					{
						num3 = list.Count;
						break;
					}
					num = 11;
					continue;
				case 5:
					{
						((UIBase)(list[num2])).SetActive((((byte)(1))) != 0);
						_characterItems.Add(list[num2]);
						((CharacterUnlockItem)(list[num2])).InitBaseInfo((cfg.ip_character.IPCharacterEnum)((int)list2[num2]), (Func<cfg.ip_character.IPCharacterEnum, bool>)(new Func<cfg.ip_character.IPCharacterEnum, bool>(unlockHelper.QueryUnlockable)), (num2));
						((CharacterUnlockPanel)(this)).HideUnkownAtSlot((num2));
						goto IL_0101;
					}
					IL_01c5:
					num = 7;
					continue;
					IL_0101:
					num = 10;
					continue;
					IL_0076:
					num = 8;
					continue;
					IL_0210:
					num = 4;
					continue;
				}
				num6 = num3;
				num = 0;
			}
		}

		private void BuildUnkownSlots()
		{
			RectTransform[] array = new RectTransform[8];
			array[0] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_1RectTransform;
			array[1] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_2RectTransform;
			array[2] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_3RectTransform;
			array[3] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_4RectTransform;
			array[4] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_5RectTransform;
			array[5] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_6RectTransform;
			array[6] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_7RectTransform;
			array[7] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_8RectTransform;
			_unkownSlots = array;
			_slotUnkownItems = new CharacterUnkownItem[_unkownSlots.Length];
		}

		private void ShowUnkownAtSlot(int index)
		{
			CharacterUnkownItem characterUnkownItem = default;
						goto __obf_state_842_default;
			__obf_state_842_2:
				if ((UnityEngine.Object)(((CharacterUnkownItemBase)(characterUnkownItem)).u_ComHeadUnkownRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_842_3;
				}
				goto IL_010e;
			__obf_state_842_default:
				if (((CharacterUnlockPanel)(this)).IsUnkownSlotValid((index)))
				{
					goto __obf_state_842_1;
				}
				return;
			__obf_state_842_3:
				((GameObject)(((UnityEngine.Component)(((CharacterUnkownItemBase)(characterUnkownItem)).u_ComHeadUnkownRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_010e;
			__obf_state_842_4:
				((GameObject)(((UnityEngine.Component)(((CharacterUnkownItemBase)(characterUnkownItem)).u_ComHeadUnkown_1RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_00ab;
			__obf_state_842_1:
				characterUnkownItem = _slotUnkownItems[index];
				if (characterUnkownItem == null)
				{
					goto __obf_state_842_5;
				}
				goto IL_00a5;
			__obf_state_842_5:
				characterUnkownItem = YIUIFactory.Instantiate<CharacterUnkownItem>((RectTransform)(_unkownSlots[index]));
				_slotUnkownItems[index] = characterUnkownItem;
				goto IL_00a5;
			__obf_state_842_7:
				if ((UnityEngine.Object)(((CharacterUnkownItemBase)(characterUnkownItem)).u_ComHeadUnkown_1RectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_842_4;
				}
				goto IL_00ab;
			__obf_state_842_0:
				{
					((UIBase)(characterUnkownItem)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			IL_010e:
				goto __obf_state_842_0;
			IL_00a5:
				if (characterUnkownItem != null)
				{
					goto __obf_state_842_7;
				}
				return;
			IL_00ab:
				goto __obf_state_842_2;


		}

		private void HideUnkownAtSlot(int index)
		{
						goto __obf_state_843_default;
			__obf_state_843_0:
				if (_slotUnkownItems[index] != null)
				{
					goto __obf_state_843_3;
				}
				return;
			__obf_state_843_default:
				if (_slotUnkownItems == null)
				{
					return;
				}
				goto __obf_state_843_2;
			__obf_state_843_2:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_843_1;
				}
				return;
			__obf_state_843_1:
				if (index < _slotUnkownItems.Length)
				{
					goto __obf_state_843_0;
				}
				return;
			__obf_state_843_3:
				((UIBase)(_slotUnkownItems[index])).SetActive((((byte)(0))) != 0);
				return;


		}

		private bool IsUnkownSlotValid(int index)
		{
						goto __obf_state_844_default;
			__obf_state_844_2:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_844_4;
				}
				goto IL_002a;
			__obf_state_844_4:
				if (index < _unkownSlots.Length)
				{
					goto __obf_state_844_1;
				}
				goto IL_002a;
			__obf_state_844_1:
				return (UnityEngine.Object)(_unkownSlots[index]) != (UnityEngine.Object)(null);
			__obf_state_844_default:
				if (_unkownSlots != null)
				{
					goto __obf_state_844_2;
				}
				goto IL_002a;
			__obf_state_844_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_002a:
				goto __obf_state_844_3;


		}

		private void InitPeriodToggle()
		{
			((VGameToggleGroup)(((CharacterUnlockPanelBase)(this)).u_ComToggleGruopVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnPeriodToggleChanged)));
		}

		private void SyncPeriodToggle()
		{
			((VGameToggleGroup)(((CharacterUnlockPanelBase)(this)).u_ComToggleGruopVGameToggleGroup)).SetSelectedIndex((Mathf.Max((ExprUtility.Subtract((periodId), (ExprUtility.Xor((-2097817526), (-2097817525))))), (0))));
		}

		private void OnPeriodToggleChanged(int index)
		{
			int num = index + ExprUtility.Xor((-2097817526), (-2097817525));
			((ETTask)(((CharacterUnlockPanel)(this)).SwitchPeriod((num)))).Coroutine();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = ZString.Concat((string)("GuideCompleteKey_EventUnlockTogChange_"), (num))
			}));
		}

		[AsyncStateMachine(typeof(<SwitchPeriod>d__40))]
		private unsafe ETTask SwitchPeriod(int targetPeriodId)
		{
			<SwitchPeriod>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetPeriodId = targetPeriodId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshMysteryCharacterVisible()
		{
			((GameObject)(((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_13.OwnerGameObject)).SetActive((((periodId == ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<RefreshPeriodItemsShow>d__42))]
		private unsafe ETTask RefreshPeriodItemsShow()
		{
			<RefreshPeriodItemsShow>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCharacterUnlockCost>d__43))]
		private unsafe ETTask RequestCharacterUnlockCost()
		{
			<RequestCharacterUnlockCost>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateServerInfo>d__44))]
		private unsafe ETTask UpdateServerInfo()
		{
			<UpdateServerInfo>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitCurrency()
		{
			BackpackComponent backpackComponent = ((Entity)(YIUIComponent.Instance)).BackpackComp();
			((Item_Resource)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource)).UpdateCurrencyInfo((0x3BEADC55 ^ 2054500631), ((int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((0x3BEADC55 ^ 2054500631))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (Action<int>)(null), (Action<RectTransform, string, string>)((Action<RectTransform, string, string>)((RectTransform target, string _, string _) =>
			{
				((CharacterUnlockPanel)(this)).OpenResourceTips((RectTransform)(target), (0x3BEADC55 ^ 2054500631));
			})));
			((Item_Resource)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource_1)).UpdateCurrencyInfo((1101000003), ((int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1101000003))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (Action<int>)(null), (Action<RectTransform, string, string>)((Action<RectTransform, string, string>)((RectTransform target, string _, string _) =>
			{
				((CharacterUnlockPanel)(this)).OpenResourceTips((RectTransform)(target), (1101000003));
			})));
			((Item_ResourceBase)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource)).u_ComBg_ResUIButton.btnAudioId = 30040;
			((Item_ResourceBase)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource_1)).u_ComBg_ResUIButton.btnAudioId = 30040;
			((CharacterUnlockPanel)(this)).RefreshResourceVisibilityByGuide();
		}

		private void RefreshResourceVisibilityByGuide()
		{
			bool flag = ((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS - ((CharacterUnlockPanel)(this)).GetNeedUnlockCount() < 2) ? 1 : 0) == 0;
			((GameObject)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource_1.OwnerGameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource.OwnerGameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateCurrency()
		{
			BackpackComponent backpackComponent = ((Entity)(YIUIComponent.Instance)).BackpackComp();
			((TMP_Text)(((Item_ResourceBase)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((ExprUtility.Xor((1005247573), (2054500631)))).ToString());
			((TMP_Text)(((Item_ResourceBase)(((CharacterUnlockPanelBase)(this)).u_UIItem_Resource_1)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1101000003)).ToString());
		}

		[AsyncStateMachine(typeof(<OnOpenDetails>d__48))]
		private void OnOpenDetails(Evt_OpenDetails evt)
		{
			<OnOpenDetails>d__48 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.evt = evt;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<OpenCharacterDetailPanel>d__49))]
		private unsafe ETTask OpenCharacterDetailPanel(Evt_OpenDetails evt)
		{
			<OpenCharacterDetailPanel>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackFromCharacterDetail>d__50))]
		private unsafe ETTask BackFromCharacterDetail()
		{
			<BackFromCharacterDetail>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnOpenCostPop(Evt_OpenUnlockCostPop evt)
		{
			unlockHelper.isNewbieGuide = isNewbieGuide;
			((CharacterUnlockHelper)(unlockHelper)).OnOpenCostPop((evt), (string)("CharacterUnlockPanel"));
		}

		public unsafe bool TryGetNthUnlockedCharacterRect(int n, string direction, out RectTransform rect)
		{
			int num = 6;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			bool flag3 = default;
			int num2 = default;
			int num3 = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = default;
			bool flag2 = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			int count = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 0:
					if (list.Count != 0)
					{
						num = 24;
						break;
					}
					goto IL_01f6;
				case 11:
				{
					flag3 = string.Equals(direction, "front", (StringComparison)5);
					bool flag4 = string.Equals(direction, "back", (StringComparison)5);
					num = ((flag3 || flag4) ? 23 : 19);
					break;
				}
				case 10:
					num2 = ExprUtility.Subtract((num3), (1));
					goto IL_0311;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					list = CharacterComponentSystem.GetPeriodCycleCharacterList((CharacterComponentSystem.GetCharacterInWhichPeriodCycle((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2))));
					if (list != null)
					{
						num = 0;
						break;
					}
					goto IL_01f6;
				case 8:
					return (byte)(0) != 0;
				case 2:
					return ((CharacterUnlockPanel)(this)).TryGetActiveItemRect((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2), out rect);
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					if (num3 > 0)
					{
						num = 10;
						break;
					}
					if (flag2)
					{
						num = 5;
						break;
					}
					goto IL_0311;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (num2 != num3)
					{
						num = 17;
						break;
					}
					goto IL_008c;
				case 17:
					iPCharacterEnum = list[num2];
					flag = (byte)(0) != 0;
					if (unlockHelper != null)
					{
						num = 20;
						break;
					}
					goto IL_0202;
				case 23:
					count = list.Count;
					flag2 = ((count < ((cfg.ip_character.TbIPCharacterCONST)(((Tables)(CfgManager.tables)).TbIPCharacterCONST)).CycleWholeCount) ? 1 : 0) == 0;
					num2 = -1;
					num = ((!flag3) ? 12 : 14);
					break;
				case 22:
					if (num2 >= 0)
					{
						num = 3;
						break;
					}
					goto IL_008c;
				case 24:
					num3 = list.IndexOf(iPCharacterEnum2);
					num = ((num3 >= 0) ? 11 : 7);
					break;
				case 1:
					num2 = num3 + (1);
					goto IL_0311;
				case 13:
					num = ((!string.IsNullOrEmpty(direction)) ? 9 : 2);
					break;
				case 12:
					if (num3 >= count - (1))
					{
						if (flag2)
						{
							num = 4;
							break;
						}
						goto IL_0311;
					}
					num = 1;
					break;
				default:
					rect = null;
					num = (CharacterUnlockPanel.TryGetNthUnlockedIp((n), out iPCharacterEnum2) ? 13 : 16);
					break;
				case 4:
					num2 = 0;
					goto IL_0311;
				case 5:
					num2 = count - (1);
					goto IL_0311;
				case 20:
					flag = ((CharacterUnlockHelper)(unlockHelper)).QueryUnlockable((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					goto IL_0202;
				case 19:
					return (byte)(0) != 0;
				case 18:
					{
						return ((CharacterUnlockPanel)(this)).TryGetActiveItemRect((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), out rect);
					}
					IL_008c:
					num = 8;
					break;
					IL_0311:
					num = 22;
					break;
					IL_01f6:
					num = 21;
					break;
					IL_0202:
					num = ((!flag) ? 15 : 18);
					break;
				}
			}
		}

		private static bool TryGetNthUnlockedIp(int n, out cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 4;
			CharacterComponent characterComponent = default;
			IPCharacterData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (characterComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0052;
				default:
					ip = (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					num = ((n > ExprUtility.Multiply((-1691519837), (0)) && YIUIComponent.ClientScene != null) ? 3 : 5);
					break;
				case 0:
					if (characterComponent.IPCharacters == null)
					{
						goto IL_0052;
					}
					num = 2;
					break;
				case 2:
					{
						List<IPCharacterData> list = new List<IPCharacterData>();
						List<IPCharacterData>.Enumerator enumerator = characterComponent.IPCharacters.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0144:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										list.Add(current);
										break;
									case 3:
										if (current.Unlocked)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00ee;
									}
									goto IL_0144;
									continue;
									end_IL_00ee:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							default:
								list.Sort(CompareUnlockOrder);
								num = ((n > list.Count) ? 2 : 1);
								break;
							case 1:
								ip = list[ExprUtility.Subtract((n), (1))].IP;
								return (byte)(1) != 0;
							}
						}
					}
					IL_0052:
					num = 1;
					break;
				}
			}
		}

		private static int CompareUnlockOrder(IPCharacterData a, IPCharacterData b)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = a.UnlockTime.CompareTo(b.UnlockTime);
					if (num2 != 0)
					{
						return num2;
					}
					break;
				}
				case 0:
				{
					int iP = (int)a.IP;
					return iP.CompareTo((int)b.IP);
				}
				}
				num = 0;
			}
		}

		private bool TryGetActiveItemRect(cfg.ip_character.IPCharacterEnum ip, out RectTransform rect)
		{
			CharacterUnlockItem characterUnlockItem = default;
						goto __obf_state_845_default;
			__obf_state_845_1:
				if (!(UnityEngine.Object)(characterUnlockItem.OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_845_3;
				}
				goto IL_0047;
			__obf_state_845_default:
				rect = null;
				characterUnlockItem = ((CharacterUnlockPanel)(this)).GetItemByID((cfg.ip_character.IPCharacterEnum)((int)ip));
				if (characterUnlockItem != null)
				{
					goto __obf_state_845_1;
				}
				goto IL_0047;
			__obf_state_845_2:
				return (byte)(0) != 0;
			__obf_state_845_3:
				if (((GameObject)(((UnityEngine.Component)(characterUnlockItem.OwnerRectTransform)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_845_0;
				}
				goto IL_0047;
			__obf_state_845_0:
				{
					rect = ((CharacterUnlockItemBase)(characterUnlockItem)).u_ComNewbieGuideRectRectTransform;
					return (UnityEngine.Object)(rect) != (UnityEngine.Object)(null);
				}
			IL_0047:
				goto __obf_state_845_2;


		}

		private CharacterUnlockItem GetItemByID(cfg.ip_character.IPCharacterEnum iPCharacterEnum)
		{
			switch (0)
			{
			default:
			{
				List<CharacterUnlockItem>.Enumerator enumerator = _characterItems.GetEnumerator();
				try
				{
					CharacterUnlockItem current = default;
					while (true)
					{
						IL_007b:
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
								goto end_IL_002e;
							case 1:
								return current;
							}
							current = enumerator.Current;
							if (((CharacterUnlockItem)(current)).GetIPCharacter() == iPCharacterEnum)
							{
								num = 1;
								continue;
							}
							goto IL_007b;
							continue;
							end_IL_002e:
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
				return null;
			}
			}
		}

		[AsyncStateMachine(typeof(<PlayUnlockAnim>d__57))]
		private unsafe ETTask PlayUnlockAnim(int IP)
		{
			<PlayUnlockAnim>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.IP = IP;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCanOperation(bool canOperation)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isNewbieGuide)
					{
						num = 0;
						break;
					}
					goto IL_002c;
				case 0:
					((UIBase)(((CharacterUnlockPanelBase)(this)).u_UIPanel_Back)).SetActive(((canOperation ? ((byte)1) : ((byte)0))) != 0);
					goto IL_002c;
				case 2:
					{
						((CanvasGroup)(((CharacterUnlockPanelBase)(this)).u_ComToggleGruopCanvasGroup)).interactable = ((canOperation ? ((byte)1) : ((byte)0))) != 0;
						List<CharacterUnlockItem>.Enumerator enumerator = _characterItems.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0098:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_007e;
									}
									((CharacterUnlockItem)(enumerator.Current)).SetCanOperation(((canOperation ? ((byte)1) : ((byte)0))) != 0);
									goto IL_0098;
									continue;
									end_IL_007e:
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
						AutoTestUiLock.Set(((((canOperation ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_002c:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<AfterUnlockStory>d__59))]
		private unsafe ETTask AfterUnlockStory()
		{
			<AfterUnlockStory>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnFacePopClose()
		{
			((CharacterUnlockPanel)(this)).RefreshNewbieUnlockTips();
		}

		private void NewbieGuideTrigger()
		{
			int num = 2;
			int guideID = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CharacterUnlockPanel)(this)).RestoreNewbieUnlockTipsIfNeeded();
					if (!isNewbieGuide)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					guideID = 3002002;
					goto IL_0038;
				case 0:
					guideID = 3002001;
					goto IL_0038;
				case 4:
					switch (ExprUtility.Subtract((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS), (((CharacterUnlockPanel)(this)).GetNeedUnlockCount())))
					{
					default:
						return;
					case 2:
						break;
					case 1:
						num = 1;
						goto end_IL_0007;
					case 0:
						num = 0;
						goto end_IL_0007;
					}
					guideID = 3002003;
					goto IL_0038;
				case 3:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_UI_NewbieGuide evt_UI_NewbieGuide = new Evt_UI_NewbieGuide
						{
							GuideID = guideID,
							CompleteCallback = OnFacePopClose
						};
						TraceRt.ViewEnter((98131765));
						ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_UI_NewbieGuide));
						TraceRt.ViewExit();
						((ETTask)(eTTask)).Coroutine();
						return;
					}
					IL_0038:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void RestoreNewbieUnlockTipsIfNeeded()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isNewbieGuide)
					{
						return;
					}
					break;
				case 0:
					((CharacterUnlockPanel)(this)).RefreshNewbieUnlockTips();
					return;
				}
				num = 0;
			}
		}

		private void RefreshNewbieUnlockTips()
		{
			int num2 = default;
						goto __obf_state_846_default;
			__obf_state_846_default:
				if (isNewbieGuide)
				{
					goto __obf_state_846_2;
				}
				return;
			__obf_state_846_2:
				num2 = ((CharacterUnlockPanel)(this)).GetRTTextID();
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_846_0;
			__obf_state_846_0:
				((GameObject)(((UnityEngine.Component)(((CharacterUnlockPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((TMP_Text)(((CharacterUnlockPanelBase)(this)).u_ComW_TextTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(YIUIL10N.GetText((num2))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;


		}

		[AsyncStateMachine(typeof(<PlayItemShowAnimSequence>d__64))]
		public unsafe ETTask PlayItemShowAnimSequence()
		{
			<PlayItemShowAnimSequence>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsNewbieFirstUnlock()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CharacterUnlockPanel)(this)).GetNeedUnlockCount() == ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS;
				case 1:
					return (byte)(0) != 0;
				}
				num = (isNewbieGuide ? 2 : 1);
			}
		}

		private bool IsNewbieLastUnlock()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((((CharacterUnlockPanel)(this)).GetNeedUnlockCount() > ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!isNewbieGuide) ? 0 : 1);
			}
		}

		private int GetNeedUnlockCount()
		{
			CharacterComponent characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
			return ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS - ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacterCount();
		}

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CharacterUnlocked>)(new Action<Evt_UI_CharacterUnlocked>(OnCharacterUnlocked)), (((byte)(0))) != 0);
			((CharacterUnlockPanel)(this)).InitializeData();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)), (((byte)(0))) != 0);
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					((CharacterUnlockPanel)(this)).InitCurrency();
					((GameObject)(((UnityEngine.Component)(((CharacterUnlockPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CharacterUnlockPanel)(this)).RestoreNewbieUnlockTipsIfNeeded();
					return;
				}
				((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OpenDetails>)(new Action<Evt_OpenDetails>(OnOpenDetails)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OpenUnlockCostPop>)(new Action<Evt_OpenUnlockCostPop>(OnOpenCostPop)), (((byte)(0))) != 0);
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)));
					goto case 0;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CharacterUnlockPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				}
				((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OpenDetails>)(new Action<Evt_OpenDetails>(OnOpenDetails)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OpenUnlockCostPop>)(new Action<Evt_OpenUnlockCostPop>(OnOpenCostPop)));
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
			}
		}

		protected override void OnDestroy()
		{
			_characterItems.Clear();
			_slotUnkownItems = null;
			_unkownSlots = null;
			unlockHelper = null;
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CharacterUnlocked>)(new Action<Evt_UI_CharacterUnlocked>(OnCharacterUnlocked)));
		}

		private void OnUIAnimFrame(Evt_UIAnimFrame evt)
		{
						goto __obf_state_847_default;
			__obf_state_847_0:
				((CharacterUnlockPanel)(this)).CharacterItemBindIP();
				((CharacterUnlockPanel)(this)).RefreshMysteryCharacterVisible();
				((ETTask)(((CharacterUnlockPanel)(this)).RefreshPeriodItemsShow())).Coroutine();
				return;
			__obf_state_847_2:
				if (evt.EventName == "SecondHide")
				{
					goto IL_001a;
				}
				return;
			__obf_state_847_default:
				{
					if (!(evt.EventName == "FirstHide"))
					{
						goto __obf_state_847_2;
					}
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_847_0;


		}

		private void OnCharacterUnlocked(Evt_UI_CharacterUnlocked unlocked)
		{
			((ETTask)(((CharacterUnlockPanel)(this)).RefreshAfterDetailUnlock())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshAfterDetailUnlock>d__75))]
		private unsafe ETTask RefreshAfterDetailUnlock()
		{
			<RefreshAfterDetailUnlock>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__76))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__77))]
		public unsafe ETTask<bool> OnOpen(int periodId)
		{
			<OnOpen>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.periodId = periodId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__78))]
		public unsafe ETTask<bool> OnOpen(List<string> pParams)
		{
			<OnOpen>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pParams = pParams;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__79))]
		public unsafe ETTask<bool> OnOpen(bool IsNewbieGuide, int count)
		{
			<OnOpen>d__79 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.IsNewbieGuide = IsNewbieGuide;
			obj.count = count;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__80))]
		public unsafe ETTask<bool> OnOpen(Action<bool> closeCallback, Action<bool> homeCallback)
		{
			<OnOpen>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.closeCallback = closeCallback;
			obj.homeCallback = homeCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenNormal>d__81))]
		private unsafe ETTask<bool> OpenNormal(int targetPeriodId, Action<bool> closeCallback = null, Action<bool> homeCallback = null)
		{
			<OpenNormal>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.targetPeriodId = targetPeriodId;
			obj.closeCallback = closeCallback;
			obj.homeCallback = homeCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 0;
			DataAnalysisComponent dataAnalysisComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DataAnalysisComponent)(dataAnalysisComponent)).ClosePanelTimeLog((string)("CharacterUnlockPanel"));
					return;
				}
				((CharacterUnlockPanel)(this)).PlayBGM((SignalStateType)(1));
				dataAnalysisComponent = ((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp();
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30033), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((CharacterUnlockPanel)(this)).PlayBGM((SignalStateType)(ExprUtility.Multiply((-1691519837), (0))));
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__84))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__84 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30034), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((CharacterUnlockPanel)(this)).NewbieGuideTrigger();
			((CharacterUnlockPanel)(this)).SetCanOperation((((byte)(1))) != 0);
			((CharacterUnlockPanel)(this)).ProcessReturnDetail();
			((BasePanel)(this)).OnOpenTweenEnd();
		}

		private int GetRTTextID()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 300553;
				case 2:
					return 300562;
				case 0:
					Log.Warning((string)("错误的调用！！！"));
					return -1;
				}
				int num2 = ((CharacterUnlockPanel)(this)).GetNeedUnlockCount();
				switch (num2 - (1))
				{
				case 1:
					return 300561;
				case 0:
					num = 2;
					break;
				case 2:
					num = 1;
					break;
				default:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__87))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__87 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__88))]
		private void OnEventCloseAction()
		{
			<OnEventCloseAction>d__88 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<BackToLobby>d__89))]
		private unsafe ETTask BackToLobby()
		{
			<BackToLobby>d__89 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackToDormitory>d__90))]
		private unsafe ETTask BackToDormitory()
		{
			<BackToDormitory>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventHomeAction>d__91))]
		private void OnEventHomeAction()
		{
			<OnEventHomeAction>d__91 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnEventClickUnKownItemAction()
		{
			string text = YIUIL10N.GetText((ExprUtility.Xor((1674999780), (1674764783))));
			int num = 0;
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((479199624));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		protected override void OnEventClickHelpBtnAction()
		{
			Panel_SmallTipsPanel panel_SmallTipsPanel = default;
						goto __obf_state_848_default;
			__obf_state_848_3:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<Panel_SmallTipsPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;
			__obf_state_848_0:
				if (((UIBase)(panel_SmallTipsPanel)).ActiveSelf)
				{
					goto __obf_state_848_1;
				}
				goto IL_0096;
			__obf_state_848_1:
				if (((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).IsTriggeredBy((Transform)(((CharacterUnlockPanelBase)(this)).u_ComImg_HelpRectTransform)))
				{
					goto __obf_state_848_3;
				}
				goto IL_0096;
			__obf_state_848_default:
				panel_SmallTipsPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<Panel_SmallTipsPanel>();
				if (panel_SmallTipsPanel != null)
				{
					goto __obf_state_848_0;
				}
				goto IL_0096;
			__obf_state_848_4:
				{
					((ETTask)(((CharacterUnlockPanel)(this)).ShowUnlockRuleTips())).Coroutine();
					return;
				}
			IL_0096:
				goto __obf_state_848_4;


		}

		[AsyncStateMachine(typeof(<ShowUnlockRuleTips>d__94))]
		private unsafe ETTask ShowUnlockRuleTips()
		{
			<ShowUnlockRuleTips>d__94 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseResourceTipAction()
		{
		}

		private void PlayBGM(SignalStateType opentype)
		{
			switch ((opentype == SignalStateType.on) ? 0 : 1)
			{
			default:
				((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(4));
				break;
			case 1:
				((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(4));
				break;
			}
		}

		private void OpenResourceTips(RectTransform target, int itemId)
		{
			UITipsPanelHelper.ShowItemTips((RectTransform)(target), (itemId), (TipsAlignCorner)(3), (TipsAlignDir)(3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (default));
		}

		private void ProcessReturnDetail()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_playAnyStory)
					{
						break;
					}
					return;
				case 1:
					if (!_openingDetail)
					{
						SystemStoryUtil.StopCharacterDetailStory();
					}
					return;
				}
				num = 1;
			}
		}
	}
}
