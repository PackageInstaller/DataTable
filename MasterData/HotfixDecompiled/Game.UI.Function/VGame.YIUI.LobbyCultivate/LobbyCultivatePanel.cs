namespace VGame.YIUI.LobbyCultivate
{
	[PanelEvent]
	public sealed class LobbyCultivatePanel : LobbyCultivatePanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LobbyCultivatePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivatePanel lobbyCultivatePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ee;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ee;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((LobbyCultivatePanel)(lobbyCultivatePanel)).RefreshEntryStates();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ee:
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
		private struct <OpenAssistCardPanel>d__11 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardPanel>((EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0041;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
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
		private struct <OpenCharacterUnlockPanel>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private bool <consumeRedDot>5__2;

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
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							OneShotRedDotHelper.Dismiss((ERedDot)(0x7D30D9B4 ^ 2100353423));
							goto end_IL_002c;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (<consumeRedDot>5__2)
							{
								num2 = 4;
								break;
							}
							goto end_IL_002c;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b1;
						default:
							{
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30047), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
								<consumeRedDot>5__2 = LobbyCultivatePanel.IsUnlockNewCharacterRedDotShowing();
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterUnlockPanel>((EWindowOpenOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_00b1;
							}
							IL_00b1:
							num2 = 0;
							break;
						}
						continue;
						end_IL_002c:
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
		private struct <OpenGloryMemoryPanel>d__16 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 0);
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
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d2;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30047), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
								((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<GloryMemoryPanel, EOpenGloryMode, GloryMemoryOpenExtraParam>((EOpenGloryMode)(0), (GloryMemoryOpenExtraParam)(null), (EWindowOpenOption)(0)))).Coroutine();
								break;
							}
							IL_00d2:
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
		private struct <OpenMatchRecordPanel>d__10 : IAsyncStateMachine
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
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30047), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MatchRecordPanel, MatchRecordPanelMode>((MatchRecordPanelMode)(0), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011f;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
								{
									Type = (EGuideTriggerType)ExprUtility.Add((2018297415), (-2018297411)),
									Args = GuideTriggerArgs.ForGuideNotify((ExprUtility.Add((-1148820030), (1151831031))), (0))
								};
								TraceRt.ViewEnter((487464763));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
								TraceRt.ViewExit();
								break;
							}
							IL_011f:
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
		private struct <OpenReflectEntry>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivatePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivatePanel lobbyCultivatePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(CultivationInheritUtil.InheritProcess((Action<CultivationInheritSourceData>)(new Action<CultivationInheritSourceData>(lobbyCultivatePanel.OpenInheritPanel)), (System.Action)(new System.Action(lobbyCultivatePanel.OpenReflectionCardBagPanel))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0054;
						case 1:
							((LobbyCultivatePanel)(lobbyCultivatePanel)).OpenReflectionCardBagPanel();
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0054;
							}
							IL_0054:
							num2 = 0;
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
		private struct <OpenRubbingAssistPanel>d__15 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_009c;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<RubbingAssistPanel>((EWindowOpenOption)(0)))).Coroutine();
								break;
							}
							IL_009c:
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
		[CompilerGenerated]
		private struct <PlayByAnimEventShow>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivatePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivatePanel lobbyCultivatePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((2123300496 ^ 0x7E8E8B27), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
						<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00c3;
							default:
								list.Add(((LobbyCultivatePanel)(lobbyCultivatePanel)).PlayEntryShows());
								list.Add(((LobbyCultivatePanel)(lobbyCultivatePanel)).<>n__0());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00c3;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00c3:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_01bb;
								}
								break;
							case 1:
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01bb:
							num2 = 1;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<_taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_taskList>5__2 = default;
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
		private struct <PlayEntryShows>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivatePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivatePanel lobbyCultivatePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 5 : 9);
						int num3 = default;
						ETTask eTTask = default;
						List<LobbyCultivate_BigItem> list3 = default;
						int num4 = default;
						List<LobbyCultivate_SmallItem> list2 = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_01af;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 13:
								if (list3[num4] != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0146;
							case 7:
								list2 = ((LobbyCultivatePanelBase)(lobbyCultivatePanel)).LobbyCultivate_SmallItemList;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_01af;
							case 11:
								num2 = ((num4 >= list3.Count) ? 7 : 13);
								continue;
							case 1:
								list.Add(((LobbyCultivate_BigItem)(list3[num4])).PlayShow());
								goto IL_0146;
							default:
								list3 = ((LobbyCultivatePanelBase)(lobbyCultivatePanel)).LobbyCultivate_BigItemList;
								num4 = 0;
								goto IL_00cf;
							case 10:
								num2 = ((num3 < list2.Count) ? 3 : 12);
								continue;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01d9;
							case 12:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_01d9;
							case 8:
								num4 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_00cf;
							case 3:
								if (list2[num3] != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_02a9;
							case 4:
								list.Add(((LobbyCultivate_SmallItem)(list2[num3])).PlayShow());
								goto IL_02a9;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_02a9:
								num2 = 0;
								continue;
								IL_01d9:
								num2 = 2;
								continue;
								IL_01af:
								num2 = 10;
								continue;
								IL_0146:
								num2 = 8;
								continue;
								IL_00cf:
								num2 = 11;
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
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<_taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_taskList>5__2 = default;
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

		protected override void Initialize()
		{
						goto __obf_state_556_default;
			__obf_state_556_9:
				((LobbyCultivate_SmallItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Memory)).SetData((ESystemType)(19), (LobbyCultivate_SmallItemBase.EMemory)(2), (Func<ETTask>)(new Func<ETTask>(OpenGloryMemoryPanel)));
				return;
			__obf_state_556_7:
				((LobbyCultivate_BigItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_ProtocolSkill)).SetData((ESystemType)(ExprUtility.Multiply((-875938825), (1760768908))), (LobbyCultivate_BigItemBase.EGrowth)(2), (Func<ETTask>)(new Func<ETTask>(OpenRubbingAssistPanel)), (ERedDot)(0), (ERedDot)(ExprUtility.Multiply((-1691519837), (0))));
				goto IL_00e5;
			__obf_state_556_0:
				if (((LobbyCultivatePanelBase)(this)).u_UIItem_Memory != null)
				{
					goto __obf_state_556_9;
				}
				return;
			__obf_state_556_2:
				if (((LobbyCultivatePanelBase)(this)).u_UIItem_Record != null)
				{
					goto __obf_state_556_6;
				}
				goto IL_007f;
			__obf_state_556_1:
				((LobbyCultivate_BigItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Character)).SetData((ESystemType)(4), (LobbyCultivate_BigItemBase.EGrowth)(0), (Func<ETTask>)(new Func<ETTask>(OpenCharacterUnlockPanel)), (ERedDot)(0), (ERedDot)(0));
				((LobbyCultivate_BigItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Character)).SetFullTag((ERedDot)(0x7D30D9B4 ^ 2100353423), (300868));
				((LobbyCultivate_BigItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Character)).AddFullTag((ERedDot)(60), (300881));
				goto IL_0237;
			__obf_state_556_11:
				if (((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Character != null)
				{
					goto __obf_state_556_1;
				}
				goto IL_0237;
			__obf_state_556_10:
				((LobbyCultivate_SmallItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Inheirt)).SetData((ESystemType)(7), (LobbyCultivate_SmallItemBase.EMemory)(ExprUtility.Xor((-2097817526), (-2097817525))), (Func<ETTask>)(new Func<ETTask>(OpenReflectEntry)));
				goto IL_01e1;
			__obf_state_556_4:
				if (((LobbyCultivatePanelBase)(this)).u_UIItem_Inheirt != null)
				{
					goto __obf_state_556_10;
				}
				goto IL_01e1;
			__obf_state_556_6:
				((LobbyCultivate_SmallItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Record)).SetData((ESystemType)(5), (LobbyCultivate_SmallItemBase.EMemory)(0), (Func<ETTask>)(new Func<ETTask>(OpenMatchRecordPanel)));
				goto IL_007f;
			__obf_state_556_3:
				if (((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Protocol != null)
				{
					goto __obf_state_556_5;
				}
				goto IL_0242;
			__obf_state_556_5:
				((LobbyCultivate_BigItem)(((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Protocol)).SetData((ESystemType)(6), (LobbyCultivate_BigItemBase.EGrowth)(1), (Func<ETTask>)(new Func<ETTask>(OpenAssistCardPanel)), (ERedDot)(55), (ERedDot)(54));
				goto IL_0242;
			__obf_state_556_default:
				{
					((Panel_Back)(((LobbyCultivatePanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
					if (((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_ProtocolSkill != null)
					{
						goto __obf_state_556_7;
					}
					goto IL_00e5;
				}
			IL_007f:
				goto __obf_state_556_4;
			IL_0242:
				goto __obf_state_556_11;
			IL_01e1:
				goto __obf_state_556_0;
			IL_0237:
				goto __obf_state_556_2;
			IL_00e5:
				goto __obf_state_556_3;


		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((LobbyCultivatePanel)(this)).RefreshEntryStates();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(34));
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__7))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayEntryShows>d__8))]
		private unsafe ETTask PlayEntryShows()
		{
			<PlayEntryShows>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshEntryStates()
		{
			int num = 7;
			List<LobbyCultivate_SmallItem> list = default;
			int num2 = default;
			List<LobbyCultivate_BigItem> list2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (list[num2] != null)
					{
						num = 6;
						break;
					}
					goto IL_009b;
				case 9:
					((LobbyCultivate_BigItem)(list2[num3])).RefreshState();
					goto IL_00a7;
				case 3:
					if (list2[num3] != null)
					{
						num = 9;
						break;
					}
					goto IL_00a7;
				case 2:
					num2 += 1;
					goto IL_00cd;
				case 5:
					list = ((LobbyCultivatePanelBase)(this)).LobbyCultivate_SmallItemList;
					num2 = 0;
					goto IL_00cd;
				case 0:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_004f;
				case 8:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					num = ((num3 >= list2.Count) ? 5 : 3);
					break;
				default:
					list2 = ((LobbyCultivatePanelBase)(this)).LobbyCultivate_BigItemList;
					num3 = 0;
					goto IL_004f;
				case 6:
					{
						((LobbyCultivate_SmallItem)(list[num2])).RefreshState();
						goto IL_009b;
					}
					IL_00a7:
					num = 0;
					break;
					IL_004f:
					num = 1;
					break;
					IL_00cd:
					num = 8;
					break;
					IL_009b:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenMatchRecordPanel>d__10))]
		private unsafe ETTask OpenMatchRecordPanel()
		{
			<OpenMatchRecordPanel>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenAssistCardPanel>d__11))]
		private unsafe ETTask OpenAssistCardPanel()
		{
			<OpenAssistCardPanel>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenCharacterUnlockPanel>d__12))]
		private unsafe ETTask OpenCharacterUnlockPanel()
		{
			<OpenCharacterUnlockPanel>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsUnlockNewCharacterRedDotShowing()
		{
			int num = 4;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Entity)(clientScene)).IsDisposed)
					{
						goto IL_008d;
					}
					num = 3;
					break;
				case 3:
					num = ((((Entity)(clientScene)).GetComponent<UIRedDotComponent>() != null) ? 5 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 1;
						break;
					}
					goto IL_008d;
				case 5:
					{
						return RedDotHelper.GetCount((ExprUtility.Xor((2100353460), (2100353423))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) > ExprUtility.Multiply((-1691519837), (0));
					}
					IL_008d:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenReflectEntry>d__14))]
		private unsafe ETTask OpenReflectEntry()
		{
			<OpenReflectEntry>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenRubbingAssistPanel>d__15))]
		private unsafe ETTask OpenRubbingAssistPanel()
		{
			<OpenRubbingAssistPanel>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenGloryMemoryPanel>d__16))]
		private unsafe ETTask OpenGloryMemoryPanel()
		{
			<OpenGloryMemoryPanel>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OpenInheritPanel(CultivationInheritSourceData data)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30047), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<ReflectionCardInheritPanel, CultivationInheritSourceData>((CultivationInheritSourceData)(data), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void OpenReflectionCardBagPanel()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30047), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<ReflectionCardBagSelectPanel, ReflectionCardBagPanelMode>((ReflectionCardBagPanelMode)(ExprUtility.Multiply((-1691519837), (0))), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void OnClickBack()
		{
			((Panel_Back)(((LobbyCultivatePanelBase)(this)).u_UIPanel_Back)).DefaultBack();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(1));
		}
	}
}
