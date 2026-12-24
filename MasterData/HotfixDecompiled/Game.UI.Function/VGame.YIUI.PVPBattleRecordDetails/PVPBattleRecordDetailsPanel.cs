namespace VGame.YIUI.PVPBattleRecordDetails
{
	[PanelEvent]
	public sealed class PVPBattleRecordDetailsPanel : PVPBattleRecordDetailsPanelBase, IYIUIOpen<long>, IYIUIOpen
	{
		private sealed class DetailTab
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitPressedThenHoldSelected>d__22 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public DetailTab <>4__this;

				private ETCancellationToken <token>5__2;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					DetailTab detailTab = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 2 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0080;
							case 6:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((detailTab._pressedMs), (ETCancellationToken)(<token>5__2), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0080;
							case 7:
								if (!((ETCancellationToken)(<token>5__2)).IsDispose())
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								<token>5__2 = new ETCancellationToken();
								detailTab._playToken = <token>5__2;
								if (detailTab._pressedMs > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 6;
									continue;
								}
								goto IL_0165;
							case 5:
								((ETTask)(eTTask)).GetResult();
								goto IL_0165;
							case 0:
								if (!((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).IsSelected)
								{
									break;
								}
								num2 = 4;
								continue;
							case 4:
								{
									detailTab._playToken = null;
									((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).HoldSelectedFrame0();
									break;
								}
								IL_0165:
								num2 = 7;
								continue;
								IL_0080:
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
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
						<token>5__2 = null;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					<token>5__2 = null;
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
			private struct <WaitSelectedThenNormal>d__23 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public DetailTab <>4__this;

				private ETCancellationToken <token>5__2;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					DetailTab detailTab = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 5 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).PlayFromStart((string)("Normal"));
								goto end_IL_0037;
							case 4:
								detailTab._playToken = null;
								num2 = ((!detailTab._hover) ? 6 : 0);
								continue;
							default:
								<token>5__2 = new ETCancellationToken();
								detailTab._playToken = <token>5__2;
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((detailTab._selectedMs), (ETCancellationToken)(<token>5__2), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								break;
							case 3:
								if (!((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).IsSelected)
								{
									num2 = 4;
									continue;
								}
								goto end_IL_0037;
							case 7:
								((ETTask)(eTTask)).GetResult();
								if (!((ETCancellationToken)(<token>5__2)).IsDispose())
								{
									num2 = 3;
									continue;
								}
								goto end_IL_0037;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								break;
							case 0:
								((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).CrossFade((string)("Highlighted"));
								goto end_IL_0037;
							}
							num2 = 7;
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
						<token>5__2 = null;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					<token>5__2 = null;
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

			private const string StatePressed = "Pressed";

			private const string StateSelected = "Selected";

			private const string StateNormal = "Normal";

			private const string StateHighlighted = "Highlighted";

			private const float FadeTime = 0.1f;

			private readonly Animator _animator;

			private readonly UIButton _button;

			private readonly long _pressedMs;

			private readonly long _selectedMs;

			private bool _hover;

			private ETCancellationToken _playToken;

			public bool IsSelected { get; private set; }

			private bool IsPlaying => _playToken != null;

			public unsafe DetailTab(Animator animator)
			{
								goto __obf_state_345_default;
				__obf_state_345_default:
					base..ctor();
					_animator = animator;
					_pressedMs = PVPBattleRecordDetailsPanel.DetailTab.GetClipMs((Animator)(animator), (string)("Pressed"));
					_selectedMs = PVPBattleRecordDetailsPanel.DetailTab.GetClipMs((Animator)(animator), (string)("Selected"));
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_345_0;
					}
					goto IL_0094;
				__obf_state_345_2:
					if ((UnityEngine.Object)(_button) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_345_1;
				__obf_state_345_0:
					((Animator)(_animator)).keepAnimatorStateOnDisable = (((byte)(1))) != 0;
					_button = ((UnityEngine.Component)(_animator)).GetComponent<UIButton>();
					goto IL_0094;
				__obf_state_345_1:
					{
						((Selectable)(_button)).transition = (Selectable.Transition)(0);
						UIButton button = _button;
						Navigation navigation = default;
						((Navigation*)((nint)(&navigation)))->mode = (Navigation.Mode)(0);
						((Selectable)(button)).navigation = (navigation);
						((UIButton)(_button)).OnPointerEnterEvent += (System.Action)(new System.Action(OnPointerEnter));
						((UIButton)(_button)).OnPointerExitEvent += (System.Action)(new System.Action(OnPointerExit));
						return;
					}
				IL_0094:
					goto __obf_state_345_2;


			}

			public void Dispose()
			{
								goto __obf_state_346_default;
				__obf_state_346_3:
					if (!(UnityEngine.Object)(_button) == (UnityEngine.Object)(null))
					{
						goto __obf_state_346_0;
					}
					return;
				__obf_state_346_2:
					((Animator)(_animator)).speed = (1908845755);
					goto IL_004b;
				__obf_state_346_default:
					((PVPBattleRecordDetailsPanel.DetailTab)(this)).CancelPlay();
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_346_2;
					}
					goto IL_004b;
				__obf_state_346_0:
					{
						((UIButton)(_button)).OnPointerEnterEvent -= (System.Action)(new System.Action(OnPointerEnter));
						((UIButton)(_button)).OnPointerExitEvent -= (System.Action)(new System.Action(OnPointerExit));
						return;
					}
				IL_004b:
					goto __obf_state_346_3;


			}

			public void Select(bool playAnim)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						((PVPBattleRecordDetailsPanel.DetailTab)(this)).CancelPlay();
						((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsSelected = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						num = ((!playAnim) ? 2 : 1);
						break;
					case 1:
						((PVPBattleRecordDetailsPanel.DetailTab)(this)).PlayFromStart((string)("Pressed"));
						((ETTask)(((PVPBattleRecordDetailsPanel.DetailTab)(this)).WaitPressedThenHoldSelected())).Coroutine();
						return;
					case 2:
						((PVPBattleRecordDetailsPanel.DetailTab)(this)).HoldSelectedFrame0();
						return;
					}
				}
			}

			public void Deselect(bool playAnim)
			{
								goto __obf_state_347_default;
				__obf_state_347_4:
					((PVPBattleRecordDetailsPanel.DetailTab)(this)).PlayFromStart((string)("Selected"));
					((ETTask)(((PVPBattleRecordDetailsPanel.DetailTab)(this)).WaitSelectedThenNormal())).Coroutine();
					return;
				__obf_state_347_2:
					if (_selectedMs > 0)
					{
						goto __obf_state_347_3;
					}
					goto IL_0076;
				__obf_state_347_3:
					if (((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsAnimatorReady())
					{
						goto __obf_state_347_4;
					}
					goto IL_0076;
				__obf_state_347_default:
					((PVPBattleRecordDetailsPanel.DetailTab)(this)).CancelPlay();
					((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsSelected = (((byte)(0))) != 0;
					if (playAnim)
					{
						goto __obf_state_347_2;
					}
					goto IL_0076;
				__obf_state_347_1:
					{
						((PVPBattleRecordDetailsPanel.DetailTab)(this)).PlayAtEnd((string)("Normal"));
						return;
					}
				IL_0076:
					goto __obf_state_347_1;


			}

			private void CancelPlay()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_playToken == null)
						{
							return;
						}
						break;
					case 0:
					{
						ETCancellationToken playToken = _playToken;
						_playToken = null;
						((ETCancellationToken)(playToken)).Cancel();
						return;
					}
					}
					num = 0;
				}
			}

			[AsyncStateMachine(typeof(<WaitPressedThenHoldSelected>d__22))]
			private unsafe ETTask WaitPressedThenHoldSelected()
			{
				<WaitPressedThenHoldSelected>d__22 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<WaitSelectedThenNormal>d__23))]
			private unsafe ETTask WaitSelectedThenNormal()
			{
				<WaitSelectedThenNormal>d__23 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			private void OnPointerEnter()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsPlaying)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						((PVPBattleRecordDetailsPanel.DetailTab)(this)).CrossFade((string)("Highlighted"));
						return;
					}
					_hover = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsSelected)
					{
						num = 2;
						continue;
					}
					return;
				}
			}

			private void OnPointerExit()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((PVPBattleRecordDetailsPanel.DetailTab)(this)).CrossFadeAtEnd((string)("Normal"));
						return;
					case 2:
						if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsPlaying)
						{
							num = 1;
							continue;
						}
						return;
					}
					_hover = (byte)(0) != 0;
					if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsSelected)
					{
						num = 2;
						continue;
					}
					return;
				}
			}

			private bool IsAnimatorReady()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Behaviour)(_animator)).isActiveAndEnabled;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null) ? 2 : 1);
				}
			}

			private void HoldSelectedFrame0()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsAnimatorReady())
						{
							return;
						}
						break;
					case 1:
						((Animator)(_animator)).speed = (1908845755);
						((Animator)(_animator)).Play((string)("Selected"), (0), (1913848805));
						((Animator)(_animator)).Update((1913848805));
						((Animator)(_animator)).speed = (1913848805);
						return;
					}
					num = 1;
				}
			}

			private void CrossFade(string state)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsAnimatorReady())
						{
							return;
						}
						break;
					case 0:
						((Animator)(_animator)).speed = (1908845755);
						((Animator)(_animator)).CrossFadeInFixedTime((string)(state), (1657413863), (0), (1913848805));
						return;
					}
					num = 0;
				}
			}

			private void PlayFromStart(string state)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsAnimatorReady())
						{
							return;
						}
						break;
					case 0:
						((Animator)(_animator)).speed = (1908845755);
						((Animator)(_animator)).Play((string)(state), (0), (1913848805));
						return;
					}
					num = 0;
				}
			}

			private void PlayAtEnd(string state)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsAnimatorReady())
						{
							return;
						}
						break;
					case 0:
						((Animator)(_animator)).speed = (1908845755);
						((Animator)(_animator)).Play((string)(state), (ExprUtility.Multiply((-1691519837), (0))), (1908845755));
						return;
					}
					num = 0;
				}
			}

			private void CrossFadeAtEnd(string state)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((PVPBattleRecordDetailsPanel.DetailTab)(this)).IsAnimatorReady())
						{
							return;
						}
						break;
					case 0:
						((Animator)(_animator)).speed = (1908845755);
						((Animator)(_animator)).CrossFadeInFixedTime((string)(state), (1657413863), (0), (1908845755));
						return;
					}
					num = 0;
				}
			}

			private static long GetClipMs(Animator animator, string stateName)
			{
				int num = 0;
				int num2 = default;
				AnimationClip[] array = default;
				RuntimeAnimatorController runtimeAnimatorController = default;
				object obj = default;
				AnimationClip animationClip = default;
				string value = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 1:
						num = ((num2 < array.Length) ? 10 : 8);
						break;
					case 9:
						obj2 = ((Animator)(animator)).runtimeAnimatorController;
						goto IL_0197;
					case 2:
						runtimeAnimatorController = (RuntimeAnimatorController)obj;
						num = ((!(UnityEngine.Object)(runtimeAnimatorController) == (UnityEngine.Object)(null)) ? 5 : 4);
						break;
					case 7:
						if (((UnityEngine.Object)(animationClip)).name.EndsWith(value))
						{
							num = 6;
							break;
						}
						goto IL_012f;
					case 5:
						value = "_" + stateName;
						array = ((RuntimeAnimatorController)(runtimeAnimatorController)).animationClips;
						num2 = 0;
						goto IL_018b;
					case 3:
						num2 += 1;
						goto IL_018b;
					case 6:
						return Mathf.CeilToInt((((AnimationClip)(animationClip)).length * 474423589));
					case 4:
						return 0;
					default:
						if (!(UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
						{
							obj2 = null;
							goto IL_0197;
						}
						num = 9;
						break;
					case 10:
						animationClip = array[num2];
						if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_012f;
					case 8:
						{
							return ExprUtility.Multiply((-1691519837), (0));
						}
						IL_0197:
						obj = obj2;
						num = 2;
						break;
						IL_018b:
						num = 1;
						break;
						IL_012f:
						num = 3;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00d8:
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPBattleRecordDetailsPanel <>4__this;

			public long id;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPBattleRecordDetailsPanel pVPBattleRecordDetailsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_005c;
							}
							break;
						case 0:
							pVPBattleRecordDetailsPanel._switching = (byte)(1) != 0;
							break;
						}
						break;
						IL_005c:
						num2 = 0;
					}
					try
					{
						num2 = ((num != 0) ? 1 : 0);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0201;
							default:
								num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 5);
								continue;
							case 0:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_030a;
							case 5:
								pVPBattleRecordDetailsPanel.Comp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PVPBattleRecordDetailsComponent>();
								eTTask = ((ETTask<bool>)(((YIUI_PVPBattleRecordDetailsComponent)(pVPBattleRecordDetailsPanel.Comp)).LoadDetail((id)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_030a;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								((ETTask<bool>)(eTTask)).GetResult();
								((Item_EmptyState)(((PVPBattleRecordDetailsPanelBase)(pVPBattleRecordDetailsPanel)).u_UIItem_EmptyState)).SetEmptyState((EmptyStateType)(ExprUtility.Xor((-2097817526), (-2097817525))), (EmptyColorType)(ExprUtility.Multiply((-1691519837), (0))));
								pVPBattleRecordDetailsPanel._tab = 0;
								((PVPBattleRecordDetailsPanel)(pVPBattleRecordDetailsPanel)).ApplyTabSelect((0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								eTTask = ((ETTask<bool>)(((PVPBattleRecordDetailsPanel)(pVPBattleRecordDetailsPanel)).OpenTabView((0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0201;
							case 7:
								{
									((ETTask<bool>)(eTTask)).GetResult();
									break;
								}
								IL_0201:
								num2 = 7;
								continue;
								IL_030a:
								num2 = 4;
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
								pVPBattleRecordDetailsPanel._switching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					flag = 0 switch
					{
						_ => (byte)(1) != 0, 
					};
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
		private struct <OpenTabView>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int index;

			public PVPBattleRecordDetailsPanel <>4__this;

			public bool firstOpen;

			public int from;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPBattleRecordDetailsPanel pVPBattleRecordDetailsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						2 => 6, 
						0 => 1, 
						1 => 29, 
						3 => 14, 
						5 => 23, 
						4 => 30, 
						_ => 8, 
					};
					ETTask<CharacterAttriView> eTTask = default;
					SkillStatisticsView skillStatisticsView = default;
					ETTask<SkillStatisticsView> eTTask2 = default;
					ETTask<BattleDataView> eTTask3 = default;
					BattleDataView battleDataView = default;
					CharacterAttriView characterAttriView = default;
					while (true)
					{
						switch (num2)
						{
						case 23:
							eTTask = (ETTask<CharacterAttriView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0594;
						case 17:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							PVPBattleRecordDetailsPanel.PlayDetailAnim(((firstOpen ? ((byte)1) : ((byte)0))) != 0, (from), (SkillStatisticsView)(skillStatisticsView));
							eTTask2 = ((ETTask<SkillStatisticsView>)(((BasePanel)(pVPBattleRecordDetailsPanel)).OpenViewAsync<SkillStatisticsView>())).GetAwaiter();
							if (!((ETTask<SkillStatisticsView>)(eTTask2)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_046f;
						case 22:
							eTTask = ((ETTask<CharacterAttriView>)(((BasePanel)(pVPBattleRecordDetailsPanel)).GetView<CharacterAttriView>())).GetAwaiter();
							if (!((ETTask<CharacterAttriView>)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_04c1;
						case 21:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 30:
							eTTask = (ETTask<CharacterAttriView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c1;
						case 16:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 11:
							eTTask3 = ((ETTask<BattleDataView>)(((BasePanel)(pVPBattleRecordDetailsPanel)).OpenViewAsync<BattleDataView>())).GetAwaiter();
							if (!((ETTask<BattleDataView>)(eTTask3)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0436;
						case 19:
							flag = (byte)(0) != 0;
							break;
						case 13:
							flag = (byte)(0) != 0;
							break;
						case 10:
							((BattleDataView)(battleDataView)).PlayFirstOpen();
							goto IL_0532;
						case 3:
							((ETTask<SkillStatisticsView>)(eTTask2)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 14:
							eTTask2 = (ETTask<SkillStatisticsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_046f;
						case 25:
							((ETTask<CharacterAttriView>)(eTTask)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 20:
							PVPBattleRecordDetailsPanel.PlayDetailAnim(((firstOpen ? ((byte)1) : ((byte)0))) != 0, (from), (CharacterAttriView)(characterAttriView));
							eTTask = ((ETTask<CharacterAttriView>)(((BasePanel)(pVPBattleRecordDetailsPanel)).OpenViewAsync<CharacterAttriView>())).GetAwaiter();
							if (!((ETTask<CharacterAttriView>)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_0594;
						case 27:
							eTTask2 = ((ETTask<SkillStatisticsView>)(((BasePanel)(pVPBattleRecordDetailsPanel)).GetView<SkillStatisticsView>())).GetAwaiter();
							if (!((ETTask<SkillStatisticsView>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_05ea;
						case 31:
							num2 = (firstOpen ? 10 : 26);
							continue;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 15:
							eTTask3 = ((ETTask<BattleDataView>)(((BasePanel)(pVPBattleRecordDetailsPanel)).GetView<BattleDataView>())).GetAwaiter();
							if (!((ETTask<BattleDataView>)(eTTask3)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_01ae;
						default:
							num2 = index switch
							{
								1 => 27, 
								0 => 15, 
								2 => 22, 
								_ => 0, 
							};
							continue;
						case 29:
							eTTask3 = (ETTask<BattleDataView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0436;
						case 5:
							skillStatisticsView = ((ETTask<SkillStatisticsView>)(eTTask2)).GetResult();
							num2 = ((skillStatisticsView == null) ? 17 : 4);
							continue;
						case 26:
							((BattleDataView)(battleDataView)).PlaySwitch();
							goto IL_0532;
						case 6:
							eTTask2 = (ETTask<SkillStatisticsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05ea;
						case 9:
							((ETTask<BattleDataView>)(eTTask3)).GetResult();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 1:
							eTTask3 = (ETTask<BattleDataView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ae;
						case 24:
							characterAttriView = ((ETTask<CharacterAttriView>)(eTTask)).GetResult();
							num2 = ((characterAttriView == null) ? 13 : 20);
							continue;
						case 2:
							battleDataView = ((ETTask<BattleDataView>)(eTTask3)).GetResult();
							num2 = ((battleDataView == null) ? 19 : 31);
							continue;
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 18:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 28:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0436:
							num2 = 9;
							continue;
							IL_01ae:
							num2 = 2;
							continue;
							IL_04c1:
							num2 = 24;
							continue;
							IL_0594:
							num2 = 25;
							continue;
							IL_05ea:
							num2 = 5;
							continue;
							IL_046f:
							num2 = 3;
							continue;
							IL_0532:
							num2 = 11;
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
		private struct <SwitchTabAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPBattleRecordDetailsPanel <>4__this;

			public int index;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPBattleRecordDetailsPanel pVPBattleRecordDetailsPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00d1;
					}
					int num2 = 2;
					int tab = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (pVPBattleRecordDetailsPanel._switching)
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						case 1:
							if (index == pVPBattleRecordDetailsPanel._tab)
							{
								goto end_IL_0034;
							}
							num2 = 0;
							continue;
						case 0:
							pVPBattleRecordDetailsPanel._switching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							tab = pVPBattleRecordDetailsPanel._tab;
							((PVPBattleRecordDetailsPanel)(pVPBattleRecordDetailsPanel)).ApplyTabSelect((index), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							break;
						}
						goto IL_00d1;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00d1:
					try
					{
						num2 = ((num != 0) ? 5 : 0);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 2 : 1);
								continue;
							case 1:
								pVPBattleRecordDetailsPanel._tab = index;
								goto end_IL_00dd;
							case 2:
								((PVPBattleRecordDetailsPanel)(pVPBattleRecordDetailsPanel)).ApplyTabSelect((pVPBattleRecordDetailsPanel._tab), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								goto end_IL_00dd;
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								break;
							default:
								eTTask = ((ETTask<bool>)(((PVPBattleRecordDetailsPanel)(pVPBattleRecordDetailsPanel)).OpenTabView((index), (((byte)(0))) != 0, (tab)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							num2 = 3;
							continue;
							end_IL_00dd:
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
								pVPBattleRecordDetailsPanel._switching = (byte)(0) != 0;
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
					end_IL_002b:;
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

		public YIUI_PVPBattleRecordDetailsComponent Comp;

		private const int TabBattleData = 0;

		private const int TabSkill = 1;

		private const int TabAttri = 2;

		private int _tab;

		private bool _switching;

		private DetailTab[] _tabs;

		public static YIUI_PVPBattleRecordDetailsComponent GetDetailComp()
		{
			return ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PVPBattleRecordDetailsComponent>();
		}

		protected override void Initialize()
		{
			Comp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PVPBattleRecordDetailsComponent>();
			DetailTab[] array = new DetailTab[3];
			array[0] = new DetailTab(((PVPBattleRecordDetailsPanelBase)(this)).u_ComBattleDataAnimator);
			array[1] = new DetailTab(((PVPBattleRecordDetailsPanelBase)(this)).u_ComSkillStatisticsAnimator);
			array[2] = new DetailTab(((PVPBattleRecordDetailsPanelBase)(this)).u_ComCharaterAttriAnimator);
			_tabs = array;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		public unsafe ETTask<bool> OnOpen(long id)
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.id = id;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnClose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIBase)(u_CurrentOpenView)).SetActive((((byte)(0))) != 0);
					return;
				}
				_tab = 0;
				((PVPBattleRecordDetailsPanel)(this)).ApplyTabSelect((0), (((byte)(0))) != 0);
				if (u_CurrentOpenView != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnDestroy()
		{
			int num = 3;
			int num2 = default;
			DetailTab[] tabs = default;
			DetailTab detailTab = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_00a4;
				case 4:
					num = 2;
					break;
				case 0:
				{
					DetailTab obj = tabs[num2];
					if (obj == null)
					{
						detailTab = obj;
						num = 4;
					}
					else
					{
						detailTab = obj;
						num = 5;
					}
					break;
				}
				case 5:
					((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).Dispose();
					goto case 4;
				default:
					if (_tabs != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					tabs = _tabs;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a4;
				case 6:
					{
						if (num2 < tabs.Length)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_00a4:
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventBattleDataAction()
		{
			((ETTask)(((PVPBattleRecordDetailsPanel)(this)).SwitchTabAsync((0)))).Coroutine();
		}

		protected override void OnEventSkillStatisticsAction()
		{
			((ETTask)(((PVPBattleRecordDetailsPanel)(this)).SwitchTabAsync((1)))).Coroutine();
		}

		protected override void OnEventCharacterAttributesAction()
		{
			((ETTask)(((PVPBattleRecordDetailsPanel)(this)).SwitchTabAsync((2)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<SwitchTabAsync>d__19))]
		private unsafe ETTask SwitchTabAsync(int index)
		{
			<SwitchTabAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyTabSelect(int index, bool playAnim)
		{
			int num = 14;
			DetailTab detailTab = default;
			UIStateBinder uIStateBinder4 = default;
			UIStateBinder uIStateBinder2 = default;
			int num5 = default;
			UIStateBinder uIStateBinder8 = default;
			bool flag = default;
			UIStateBinder uIStateBinder11 = default;
			int num8 = default;
			UIStateBinder uIStateBinder9 = default;
			int num7 = default;
			UIStateBinder uIStateBinder5 = default;
			int num4 = default;
			while (true)
			{
				UIStateBinder uIStateBinder3;
				int num3;
				UIStateBinder uIStateBinder;
				int num2;
				UIStateBinder uIStateBinder7;
				int num6;
				switch (num)
				{
				case 7:
					((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).Select(((playAnim ? ((byte)1) : ((byte)0))) != 0);
					goto IL_018f;
				case 6:
					uIStateBinder3 = uIStateBinder4;
					num3 = 1;
					break;
				case 2:
					uIStateBinder = uIStateBinder2;
					num2 = 1;
					goto IL_027e;
				case 15:
					num5 += 1;
					goto IL_0067;
				default:
				{
					UIStateBinder uIStateBinder10 = ((PVPBattleRecordDetailsPanelBase)(this)).u_ComBattleDataUIStateBinder;
					if (index != 0)
					{
						uIStateBinder8 = uIStateBinder10;
						num = 12;
					}
					else
					{
						uIStateBinder8 = uIStateBinder10;
						num = 9;
					}
					continue;
				}
				case 0:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0067;
				case 8:
					if (num5 < _tabs.Length)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					flag = num5 == index;
					if (playAnim)
					{
						num = 11;
						continue;
					}
					goto IL_009e;
				case 4:
					detailTab = _tabs[num5];
					if (detailTab != null)
					{
						num = 3;
						continue;
					}
					goto IL_018f;
				case 17:
				{
					((UIStateBinder)(uIStateBinder11)).ApplyState((num8));
					UIStateBinder uIStateBinder12 = ((PVPBattleRecordDetailsPanelBase)(this)).u_ComSkillStatisticsUIStateBinder;
					if (index != (1))
					{
						uIStateBinder2 = uIStateBinder12;
						num = 2;
					}
					else
					{
						uIStateBinder2 = uIStateBinder12;
						num = 16;
					}
					continue;
				}
				case 9:
					uIStateBinder7 = uIStateBinder8;
					num6 = 0;
					goto IL_0255;
				case 1:
					((UIStateBinder)(uIStateBinder9)).ApplyState((num7));
					if (_tabs == null)
					{
						return;
					}
					num = 0;
					continue;
				case 12:
					uIStateBinder7 = uIStateBinder8;
					num6 = 1;
					goto IL_0255;
				case 5:
					((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).Deselect(((playAnim ? ((byte)1) : ((byte)0))) != 0);
					goto IL_018f;
				case 13:
				{
					((UIStateBinder)(uIStateBinder5)).ApplyState((num4));
					UIStateBinder uIStateBinder6 = ((PVPBattleRecordDetailsPanelBase)(this)).u_ComCharaterAttriUIStateBinder;
					if (index != 2)
					{
						uIStateBinder4 = uIStateBinder6;
						num = 6;
					}
					else
					{
						uIStateBinder4 = uIStateBinder6;
						num = 10;
					}
					continue;
				}
				case 10:
					uIStateBinder3 = uIStateBinder4;
					num3 = 0;
					break;
				case 11:
					if (flag != ((PVPBattleRecordDetailsPanel.DetailTab)(detailTab)).IsSelected)
					{
						goto IL_009e;
					}
					goto IL_018f;
				case 16:
					{
						uIStateBinder = uIStateBinder2;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_027e;
					}
					IL_0255:
					num8 = num6;
					uIStateBinder11 = uIStateBinder7;
					num = 17;
					continue;
					IL_018f:
					num = 15;
					continue;
					IL_0067:
					num = 8;
					continue;
					IL_009e:
					num = ((!flag) ? 5 : 7);
					continue;
					IL_027e:
					num4 = num2;
					uIStateBinder5 = uIStateBinder;
					num = 13;
					continue;
				}
				num7 = num3;
				uIStateBinder9 = uIStateBinder3;
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OpenTabView>d__22))]
		private unsafe ETTask<bool> OpenTabView(int index, bool firstOpen, int from)
		{
			<OpenTabView>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.firstOpen = firstOpen;
			obj.from = from;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PlayDetailAnim(bool firstOpen, int from, SkillStatisticsView view)
		{
			switch ((!firstOpen) ? ((from != 0) ? 2 : 1) : 0)
			{
			default:
				((SkillStatisticsView)(view)).PlayFirstOpen();
				break;
			case 1:
				((SkillStatisticsView)(view)).PlaySwitch();
				break;
			case 2:
				((SkillStatisticsView)(view)).PlaySwap();
				break;
			}
		}

		private static void PlayDetailAnim(bool firstOpen, int from, CharacterAttriView view)
		{
			switch (firstOpen ? 0 : ((from == 0) ? 2 : 1))
			{
			default:
				((CharacterAttriView)(view)).PlayFirstOpen();
				break;
			case 2:
				((CharacterAttriView)(view)).PlaySwitch();
				break;
			case 1:
				((CharacterAttriView)(view)).PlaySwap();
				break;
			}
		}
	}
}
