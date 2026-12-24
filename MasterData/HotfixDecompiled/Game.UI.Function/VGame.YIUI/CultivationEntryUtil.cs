namespace VGame.YIUI
{
	public static class CultivationEntryUtil
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowCannotClaimCommissionPopup>b__17_0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				public MessageBoxStyle style;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 7 : 8);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0141;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0136;
							case 4:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 1);
								continue;
							case 0:
								eTTask = ((ETTask)(CultivationCancelPopupUtil.ShowProgressPopupAsync())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0136;
							case 5:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0141;
							case 2:
								((ETTask)(eTTask)).GetResult();
								if (style == (MessageBoxStyle)(1))
								{
									num2 = 0;
									continue;
								}
								break;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0136:
								num2 = 6;
								continue;
								IL_0141:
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
			private struct <<ShowGloryMemoryUnsavePopup>b__18_0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				public MessageBoxStyle style;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = num switch
						{
							0 => 11, 
							1 => 16, 
							2 => 15, 
							3 => 8, 
							_ => 7, 
						};
						ETTask eTTask = default;
						ETTask<bool> eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 9:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								((ETTask)(eTTask)).GetResult();
								break;
							case 10:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 13:
								if (style == (MessageBoxStyle)2)
								{
									num2 = 2;
									continue;
								}
								break;
							case 3:
								Log.LogError((string)("[GloryMemory][UI] 放弃未保存荣耀回忆失败"));
								break;
							case 6:
								eTTask = ((ETTask)(CultivationEntryUtil.EnterScenario())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 17;
									continue;
								}
								goto IL_01c4;
							case 16:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0157;
							case 15:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0084;
							case 2:
								eTTask2 = ((ETTask<bool>)(((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).DiscardAllUnsaveTeamAsync())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0084;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01c4;
							case 17:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_0201;
							case 11:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0201;
							case 4:
								num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 3 : 6);
								continue;
							case 14:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<GloryMemoryPanel, EOpenGloryMode, GloryMemoryOpenExtraParam>((EOpenGloryMode)(ExprUtility.Multiply((-1691519837), (0))), (GloryMemoryOpenExtraParam)(null), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0157;
							case 0:
								num = (<>1__state = 2);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 5:
								((ETTask)(eTTask)).GetResult();
								num2 = ((style != (MessageBoxStyle)(1)) ? 13 : 14);
								continue;
							case 12:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01c4:
								num2 = 12;
								continue;
								IL_0201:
								num2 = 5;
								continue;
								IL_0084:
								num2 = 4;
								continue;
								IL_0157:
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

			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__9_0;

			public static Func<bool> <>9__13_0;

			public static Func<MessageBoxStyle, Func<ETTask>, ETTask> <>9__17_0;

			public static Func<MessageBoxStyle, Func<ETTask>, ETTask> <>9__18_0;

			internal void <TryEnterWhenInLobby>b__9_0()
			{
				((ETTask)(CultivationEntryUtil.EnterScenario())).Coroutine();
			}

			internal bool <TryTriggerLobbyOpenGuide>b__13_0()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("LobbyPanel"), (((byte)(1))) != 0);
					case 2:
						return (byte)(0) != 0;
					}
					num = ((YIUIFramework.Singleton<PanelMgr>.Inst == null) ? 2 : 0);
				}
			}

			[AsyncStateMachine(typeof(<<ShowCannotClaimCommissionPopup>b__17_0>d))]
			internal unsafe ETTask <ShowCannotClaimCommissionPopup>b__17_0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<ShowCannotClaimCommissionPopup>b__17_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.style = style;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<ShowGloryMemoryUnsavePopup>b__18_0>d))]
			internal unsafe ETTask <ShowGloryMemoryUnsavePopup>b__18_0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<ShowGloryMemoryUnsavePopup>b__18_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.style = style;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ContinueCultivation>d__11 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = 2;
							TraceRt.ViewEnter((ExprUtility.Multiply((1555528817), (761788638))));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num3), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0049;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0049:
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
		private struct <EnterScenario>d__15 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = 6;
							TraceRt.ViewEnter((430534898));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num3), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0057;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0057:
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
		private struct <EnterScenarioScript>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptID;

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
						default:
						{
							PanelOpenOptions panelOpenOptions = new PanelOpenOptions
							{
								PanelName = "SelectInstancePanel"
							};
							object[] array = new object[1];
							array[ExprUtility.Multiply((-1691519837), (0))] = scriptID;
							panelOpenOptions.Parameters = array;
							PanelOpenOptions panelOpenOptions2 = panelOpenOptions;
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = 6;
							TraceRt.ViewEnter((335711868));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num3), (string)(""), (panelOpenOptions2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0159;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0159;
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
							IL_0159:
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
		private struct <ForfeitOutsideCultivation>d__12 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 4 : 1);
					EventDispatcherComponent eventDispatcherComponent = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
							goto case 2;
						case 7:
						{
							EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 2;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 0;
							}
							continue;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							num2 = 7;
							continue;
						default:
						{
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(cultivationComponent)).NetworkComp())).RequestCultivateScriptForfeit((((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0)), (ECultivateScriptForfeitType)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0184;
						}
						case 2:
							num2 = 5;
							continue;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0184;
						case 5:
							{
								CultivationEntryUtil.TryTriggerLobbyOpenGuide();
								break;
							}
							IL_0184:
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
		private struct <OnInheritPopupCallbackAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonPopupCallbackData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 13);
					ETTask eTTask2 = default;
					CultivationInheritSourceData cultivationInheritSourceData = default;
					ETTask<bool> eTTask = default;
					CultivationNetworkComponent cultivationNetworkComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015a;
						case 15:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							cultivationInheritSourceData = data.args[0] as CultivationInheritSourceData;
							if (cultivationInheritSourceData != null)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0030;
						case 5:
							if (data.args.Length != 0)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0030;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0030;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 9);
							break;
						case 7:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(cultivationNetworkComponent)).RequestCultivateSaveChessCard((List<CultivateInheritResultData>)(null), (ECultivateGiveUpSaveChessType)(1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_0131;
						case 2:
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<ReflectionCardInheritPanel, CultivationInheritSourceData>((CultivationInheritSourceData)(cultivationInheritSourceData), (EWindowOpenOption)(0)))).Coroutine();
							goto end_IL_0030;
						case 1:
							eTTask2 = ((ETTask)(CultivationEntryUtil.EnterScenario())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 15;
								break;
							}
							goto IL_015a;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							if (data.style == (MessageBoxStyle)2)
							{
								num2 = 7;
								break;
							}
							goto end_IL_0030;
						case 10:
							if (data.args != null)
							{
								num2 = 5;
								break;
							}
							goto end_IL_0030;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0131;
						case 11:
							Log.Error((string)("网络错误"));
							goto end_IL_0030;
						case 0:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 11 : 1);
							break;
						case 8:
							{
								cultivationNetworkComponent = ((CultivationComponent)(((Entity)(YIUIComponent.Instance)).CultivationComp())).NetworkComp();
								num2 = ((data.style != (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 14 : 10);
								break;
							}
							IL_0131:
							num2 = 0;
							break;
							IL_015a:
							num2 = 6;
							break;
						}
						continue;
						end_IL_0030:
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
		private struct <TryEnterAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int targetScriptId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						2 => 5, 
						1 => 6, 
						0 => 2, 
						_ => 0, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((ExprUtility.Add((120012342), (129426615))));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0327;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0327;
						case 10:
							Log.LogWarning((string)("[Cultivation][Entry] 回大厅后仍不在大厅域，放弃本次进入养成"));
							break;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask)(CultivationEntryUtil.TryEnterWhenInLobby((targetScriptId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_010c;
						default:
							num2 = (CultivationEntryUtil.IsInLobby() ? 9 : 1);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0164;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010c;
						case 12:
							((ETTask)(eTTask)).GetResult();
							break;
						case 13:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!CultivationEntryUtil.IsInLobby()) ? 10 : 3);
							continue;
						case 9:
							eTTask = ((ETTask)(CultivationEntryUtil.TryEnterWhenInLobby((targetScriptId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0164;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0164:
							num2 = 12;
							continue;
							IL_0327:
							num2 = 13;
							continue;
							IL_010c:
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
		private struct <TryEnterWhenInLobby>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int targetScriptId;

			private GloryMemoryComponent <gloryComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						3 => 15, 
						5 => 13, 
						1 => 5, 
						0 => 19, 
						2 => 28, 
						4 => 22, 
						_ => 20, 
					};
					Action<CultivationInheritSourceData> action2 = default;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					int item = default;
					System.Action action4 = default;
					while (true)
					{
						Action<CultivationInheritSourceData> action;
						System.Action action3;
						switch (num2)
						{
						case 23:
							action = action2;
							action3 = (<>c.<>9__9_0 = () =>
							{
								((ETTask)(CultivationEntryUtil.EnterScenario())).Coroutine();
							});
							break;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0317;
						case 17:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 16:
							num2 = ((targetScriptId != 0) ? 14 : 9);
							continue;
						case 7:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 10 : 12);
							continue;
						case 25:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03a5;
						case 15:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bd;
						default:
						{
							bool flag = CultivationUtil.IsValidScriptState((EnumCultivateScriptState)((int)((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptState()));
							(bool, int) tuple = CultivationEntryUtil.FindFirstClaimableScript();
							bool item2 = tuple.Item1;
							item = tuple.Item2;
							if (item2)
							{
								num2 = (flag ? 8 : 26);
							}
							else
							{
								num2 = ((!flag) ? 24 : 3);
							}
							continue;
						}
						case 21:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							num2 = (((GloryMemoryComponent)(<gloryComp>5__2)).IsFirstGloryMemory() ? 27 : 29);
							continue;
						case 27:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<GloryMemoryPanel, EOpenGloryMode, GloryMemoryOpenExtraParam>((EOpenGloryMode)(ExprUtility.Multiply((-1691519837), (0))), (GloryMemoryOpenExtraParam)(null), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_018b;
						case 4:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 16;
								continue;
							}
							goto end_IL_0030;
						case 5:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e7;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 29:
							CultivationEntryUtil.ShowGloryMemoryUnsavePopup();
							goto end_IL_0030;
						case 14:
							eTTask = ((ETTask)(CultivationEntryUtil.EnterScenarioScript((targetScriptId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0317;
						case 3:
							((ETTask)(CultivationCancelPopupUtil.ShowProgressPopupAsync())).Coroutine();
							goto end_IL_0030;
						case 18:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask2 = ((ETTask<bool>)(CultivationInheritUtil.InheritProcess((Action<CultivationInheritSourceData>)(action2), (System.Action)(action4)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_01bd;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_064f;
						case 12:
							action = ShowCultivationInheritPopup;
							action3 = <>c.<>9__9_0;
							if (action3 == null)
							{
								action4 = action3;
								action2 = action;
								num2 = 23;
								continue;
							}
							break;
						case 28:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018b;
						case 24:
							<gloryComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
							eTTask2 = ((ETTask<bool>)(((GloryMemoryComponent)(<gloryComp>5__2)).RequestAndCheckUnsaveTeamAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_02e7;
						case 31:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 9:
							eTTask = ((ETTask)(CultivationEntryUtil.EnterScenario())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_03a5;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 1:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 30:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 26:
							eTTask = ((ETTask)(CultivationEntryUtil.EnterScenarioScript((item)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 30;
								continue;
							}
							goto IL_064f;
						case 8:
							{
								CultivationEntryUtil.ShowCannotClaimCommissionPopup();
								goto end_IL_0030;
							}
							IL_0317:
							num2 = 11;
							continue;
							IL_064f:
							num2 = 25;
							continue;
							IL_01bd:
							num2 = 4;
							continue;
							IL_02e7:
							num2 = 7;
							continue;
							IL_03a5:
							num2 = 0;
							continue;
							IL_018b:
							num2 = 31;
							continue;
						}
						action4 = action3;
						action2 = action;
						num2 = 2;
						continue;
						end_IL_0030:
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
					<gloryComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<gloryComp>5__2 = null;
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

		private const int ReflectionCardInheritPopTitle = 300588;

		private const int ReflectionCardPopContentTextID = 300534;

		private const int ReflectionCardPopCancelTextID = 300535;

		private const int ReflectionCardPopConfirmTextID = 300536;

		private const int GloryMemoryUnsavePopTitleTextID = 300705;

		private const int GloryMemoryUnsavePopContentTextID = 300706;

		private const int GloryMemoryUnsavePopConfirmTextID = 300707;

		private const int GloryMemoryUnsavePopCancelTextID = 300708;

		[AsyncStateMachine(typeof(<TryEnterAsync>d__8))]
		public unsafe static ETTask TryEnterAsync(int targetScriptId = 0)
		{
			<TryEnterAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.targetScriptId = targetScriptId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryEnterWhenInLobby>d__9))]
		private unsafe static ETTask TryEnterWhenInLobby(int targetScriptId)
		{
			<TryEnterWhenInLobby>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.targetScriptId = targetScriptId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsInLobby()
		{
			int num = 1;
			SystemDomainComponent systemDomainComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(1));
				case 2:
					return (byte)(0) != 0;
				}
				systemDomainComponent = ((Entity)(YIUIComponent.ClientScene)).SystemDomainComp();
				num = ((systemDomainComponent == null) ? 2 : 0);
			}
		}

		[AsyncStateMachine(typeof(<ContinueCultivation>d__11))]
		public unsafe static ETTask ContinueCultivation()
		{
			<ContinueCultivation>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ForfeitOutsideCultivation>d__12))]
		public unsafe static ETTask ForfeitOutsideCultivation()
		{
			<ForfeitOutsideCultivation>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void TryTriggerLobbyOpenGuide()
		{
			int num = 3;
			LobbyPanel lobbyPanel = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_NewbieGuideTrigger reference = default;
			Evt_NewbieGuideTrigger evt_NewbieGuideTrigger2 = default;
			Func<bool> triggerAliveChecker = default;
			while (true)
			{
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_NewbieGuideTrigger reference2;
				Func<bool> func;
				switch (num)
				{
				default:
					if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					if (((UIBase)(lobbyPanel)).ActiveSelf)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					eventSystem3 = eventSystem2;
					scene3 = scene2;
					reference2 = ref reference;
					func = (<>c.<>9__13_0 = () =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("LobbyPanel"), (((byte)(1))) != 0);
							default:
								num2 = ((YIUIFramework.Singleton<PanelMgr>.Inst == null) ? 2 : 0);
								break;
							case 2:
								return (byte)(0) != 0;
							}
						}
					});
					goto IL_0119;
				case 4:
					eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					scene3 = YIUIComponent.ClientScene;
					evt_NewbieGuideTrigger2 = new Evt_NewbieGuideTrigger
					{
						Type = (EGuideTriggerType)2,
						Args = GuideTriggerArgs.ForUIOpenTweenFinished((string)(((UIBase)(lobbyPanel)).UIResName), (string)(((UIBase)(lobbyPanel)).UIPkgName))
					};
					reference2 = ref evt_NewbieGuideTrigger2;
					func = <>c.<>9__13_0;
					if (func == null)
					{
						triggerAliveChecker = func;
						reference = ref reference2;
						scene2 = scene3;
						eventSystem2 = eventSystem3;
						num = 2;
						break;
					}
					goto IL_0119;
				case 0:
					lobbyPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<LobbyPanel>();
					if (lobbyPanel == null)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.TriggerAliveChecker = triggerAliveChecker;
						Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = evt_NewbieGuideTrigger2;
						TraceRt.ViewEnter((309668758));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
						TraceRt.ViewExit();
						return;
					}
					IL_0119:
					triggerAliveChecker = func;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 1;
					break;
				}
			}
		}

		public static (bool hasClaimable, int scriptID) FindFirstClaimableScript()
		{
			int num = 4;
			List<int> list = default;
			object obj = default;
			ScenarioComponent scenarioComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					list = (List<int>)obj;
					if (list != null)
					{
						num = 0;
						continue;
					}
					goto IL_0066;
				case 3:
					obj2 = null;
					goto IL_00c9;
				case 2:
					return (hasClaimable: (byte)(0) != 0, scriptID: ExprUtility.Multiply((-1691519837), (0)));
				case 1:
					obj2 = ((ScenarioCommissionData)(scenarioComponent.CommissionData)).ClaimableScriptIds;
					goto IL_00c9;
				case 0:
					if (list.Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0066;
				case 5:
					{
						return (hasClaimable: (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, scriptID: list[ExprUtility.Multiply((-1691519837), (0))]);
					}
					IL_00c9:
					obj = obj2;
					num = 6;
					continue;
					IL_0066:
					num = 2;
					continue;
				}
				ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scenarioComponent2 == null)
				{
					scenarioComponent = scenarioComponent2;
					num = 3;
				}
				else
				{
					scenarioComponent = scenarioComponent2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnterScenario>d__15))]
		private unsafe static ETTask EnterScenario()
		{
			<EnterScenario>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterScenarioScript>d__16))]
		private unsafe static ETTask EnterScenarioScript(int scriptID)
		{
			<EnterScenarioScript>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static void ShowCannotClaimCommissionPopup()
		{
			int num = 0;
			PopupData popupData2 = default;
			PopupData popupData3 = default;
			Func<MessageBoxStyle, Func<ETTask>, ETTask> callback = default;
			while (true)
			{
				PopupData popupData4;
				PopupData popupData5;
				Func<MessageBoxStyle, Func<ETTask>, ETTask> func;
				switch (num)
				{
				case 2:
					popupData4 = popupData2;
					popupData5 = popupData3;
					func = (<>c.<>9__17_0 = [AsyncStateMachine(typeof(<>c.<<ShowCannotClaimCommissionPopup>b__17_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
					{
						<>c.<<ShowCannotClaimCommissionPopup>b__17_0>d obj = default;
						obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
						obj.style = style;
						obj.closeAction = closeAction;
						obj.<>1__state = -1;
						((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
						return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
					});
					goto IL_00b4;
				default:
					popupData4 = new PopupData
					{
						Title = "提示",
						ContentText = "当前有正在进行中的联赛，无法领取委托奖励，请结束联赛后再领取",
						Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
						OkLabel = "确认",
						PopupState = (CommonPopupState)ExprUtility.Multiply((-1691519837), (0))
					};
					popupData5 = popupData4;
					func = <>c.<>9__17_0;
					if (func == null)
					{
						callback = func;
						popupData3 = popupData5;
						popupData2 = popupData4;
						num = 2;
						break;
					}
					goto IL_00b4;
				case 1:
					{
						PopupData popupData = popupData2;
						popupData3.Callback = callback;
						TraceRt.ViewEnter((45633049));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_00b4:
					callback = func;
					popupData3 = popupData5;
					popupData2 = popupData4;
					num = 1;
					break;
				}
			}
		}

		private unsafe static void ShowGloryMemoryUnsavePopup()
		{
			int num = 2;
			PopupData popupData2 = default;
			PopupData popupData3 = default;
			Func<MessageBoxStyle, Func<ETTask>, ETTask> callback = default;
			while (true)
			{
				PopupData popupData4;
				PopupData popupData5;
				Func<MessageBoxStyle, Func<ETTask>, ETTask> func;
				switch (num)
				{
				case 1:
					popupData4 = popupData2;
					popupData5 = popupData3;
					func = (<>c.<>9__18_0 = [AsyncStateMachine(typeof(<>c.<<ShowGloryMemoryUnsavePopup>b__18_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
					{
						<>c.<<ShowGloryMemoryUnsavePopup>b__18_0>d obj = default;
						obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
						obj.style = style;
						obj.closeAction = closeAction;
						obj.<>1__state = -1;
						((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
						return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
					});
					goto IL_013a;
				default:
				{
					string title = YIUIL10N.GetText((ExprUtility.Add((-2033440534), (2033741239))));
					string contentText = ((string)(YIUIL10N.GetText((300706)))).ToStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0);
					string okLabel = YIUIL10N.GetText((0x555F735C ^ 1432086015));
					string cancelLabel = YIUIL10N.GetText((ExprUtility.Add((2082985703), (-2082684995))));
					popupData4 = new PopupData
					{
						Title = title,
						ContentText = contentText,
						Style = (MessageBoxStyle)3,
						OkLabel = okLabel,
						CancelLabel = cancelLabel,
						PopupState = (CommonPopupState)ExprUtility.Multiply((-1691519837), (0))
					};
					popupData5 = popupData4;
					func = <>c.<>9__18_0;
					if (func == null)
					{
						callback = func;
						popupData3 = popupData5;
						popupData2 = popupData4;
						num = 1;
						break;
					}
					goto IL_013a;
				}
				case 0:
					{
						PopupData popupData = popupData2;
						popupData3.Callback = callback;
						TraceRt.ViewEnter((420140993));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_013a:
					callback = func;
					popupData3 = popupData5;
					popupData2 = popupData4;
					num = 0;
					break;
				}
			}
		}

		private static void ShowCultivationInheritPopup(CultivationInheritSourceData data)
		{
			string text = ((string)(YIUIL10N.GetText((300534)))).ToStyle((ETextStyle)(1), (((byte)(1))) != 0);
			string text2 = YIUIL10N.GetText((300588));
			string text3 = YIUIL10N.GetText((300535));
			string text4 = YIUIL10N.GetText((300536));
			Action<CommonPopupCallbackData> action = OnInheritPopupCallback;
			int num = 3;
			int num2 = 1;
			int num3 = 0;
			object[] array = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = data;
			TraceRt.ViewEnter((ExprUtility.Multiply((1666434775), (-2124334292))));
			UIHelper.ShowCommonPopup((string)(text), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num), (string)(text2), (string)(text4), (string)(text3), (((byte)num2)) != 0, (CommonPopupState)(num3), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (array), (string)(""), (Action<bool>)(null));
			TraceRt.ViewExit();
		}

		private static void OnInheritPopupCallback(CommonPopupCallbackData data)
		{
			((ETTask)(CultivationEntryUtil.OnInheritPopupCallbackAsync((CommonPopupCallbackData)(data)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnInheritPopupCallbackAsync>d__21))]
		private unsafe static ETTask OnInheritPopupCallbackAsync(CommonPopupCallbackData data)
		{
			<OnInheritPopupCallbackAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
