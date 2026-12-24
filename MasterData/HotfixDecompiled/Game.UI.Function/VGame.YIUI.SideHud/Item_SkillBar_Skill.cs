namespace VGame.YIUI.SideHud
{
	public sealed class Item_SkillBar_Skill : Item_SkillBar_SkillBase, IUIBasePoolable
	{
		private enum SkillState
		{
			Null,
			Lock,
			Normal,
			Silenced,
			Insufficient
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayExitAnim>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SkillState state;

			public Item_SkillBar_Skill <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillBar_Skill item_SkillBar_Skill = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					SkillState skillState = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							skillState = state;
							num2 = ((skillState != (SkillState)3) ? 9 : 2);
							continue;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 8:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("insufficient_Hide")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Seal_Hide")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0169;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							if (skillState == (SkillState)(4))
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0037;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0169;
						default:
							{
								num2 = ((num == (1)) ? 7 : 5);
								continue;
							}
							IL_0169:
							num2 = 6;
							continue;
						}
						num2 = 10;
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
		private struct <PlayShowAnim>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SkillState state;

			public Item_SkillBar_Skill <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillBar_Skill item_SkillBar_Skill = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 12 : 9);
					SkillState skillState = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							skillState = state;
							num2 = ((skillState != (SkillState)3) ? 5 : 4);
							continue;
						case 4:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Seal_Show")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d7;
						case 5:
							if (skillState != (SkillState)ExprUtility.Add((2018297415), (-2018297411)))
							{
								break;
							}
							num2 = 10;
							continue;
						case 11:
							((ETTask)(((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Seal_Loop")))).Coroutine();
							break;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (version != item_SkillBar_Skill._stateVersion)
							{
								break;
							}
							num2 = 8;
							continue;
						case 10:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("insufficient_Show")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01b0;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (version == item_SkillBar_Skill._stateVersion)
							{
								num2 = 11;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b0;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 3);
							continue;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						case 8:
							((ETTask)(((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("insufficient_Loop")))).Coroutine();
							break;
						case 7:
							{
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_00d7:
							num2 = 6;
							continue;
							IL_01b0:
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
		private struct <PlayStateTransition>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillBar_Skill <>4__this;

			public SkillState oldState;

			public SkillState newState;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillBar_Skill item_SkillBar_Skill = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
						{
							SkillState skillState = newState;
							switch (ExprUtility.Subtract(((int)skillState), (1)))
							{
							case 1:
								num2 = 0;
								continue;
							case 3:
								num2 = 4;
								continue;
							case 0:
								num2 = 8;
								continue;
							case 2:
								num2 = 2;
								continue;
							}
							goto IL_01d1;
						}
						case 11:
							<version>5__2 = (item_SkillBar_Skill._stateVersion = ExprUtility.Add((item_SkillBar_Skill._stateVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))));
							eTTask = ((ETTask)(((Item_SkillBar_Skill)(item_SkillBar_Skill)).PlayExitAnim((Item_SkillBar_Skill.SkillState)((int)oldState)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_00b4;
						default:
							num2 = ((num == (1)) ? 10 : 11);
							continue;
						case 13:
							eTTask = ((ETTask)(((Item_SkillBar_Skill)(item_SkillBar_Skill)).PlayShowAnim((Item_SkillBar_Skill.SkillState)((int)newState), (<version>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0145;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != item_SkillBar_Skill._stateVersion)
							{
								break;
							}
							num2 = 3;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_01d1;
						case 4:
							((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(2));
							goto IL_01d1;
						case 2:
							((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(3));
							goto IL_01d1;
						case 0:
							((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(ExprUtility.Multiply((-1691519837), (0))));
							goto IL_01d1;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01d1:
							num2 = 13;
							continue;
							IL_0145:
							num2 = 9;
							continue;
							IL_00b4:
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
		private struct <PlayTriggerShow>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillBar_Skill <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillBar_Skill item_SkillBar_Skill = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 7);
					UIAnimationAdapter uIAnimationAdapter6 = default;
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter8 = default;
					object obj2 = default;
					UIAnimationAdapter uIAnimationAdapter3 = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					object obj = default;
					while (true)
					{
						UIAnimationAdapter uIAnimationAdapter7;
						string text2;
						UIAnimationAdapter uIAnimationAdapter2;
						string text;
						switch (num2)
						{
						case 5:
						{
							item_SkillBar_Skill._isTriggering = (byte)(1) != 0;
							<version>5__2 = (item_SkillBar_Skill._triggerVersion += 1);
							UIAnimationAdapter uIAnimationAdapter5 = ((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter;
							if (!item_SkillBar_Skill.isEnemy)
							{
								uIAnimationAdapter6 = uIAnimationAdapter5;
								num2 = 11;
							}
							else
							{
								uIAnimationAdapter6 = uIAnimationAdapter5;
								num2 = 3;
							}
							continue;
						}
						default:
							if (item_SkillBar_Skill._isTriggering)
							{
								break;
							}
							num2 = 5;
							continue;
						case 1:
							if (<version>5__2 != item_SkillBar_Skill._triggerVersion)
							{
								break;
							}
							num2 = 8;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c5;
						case 11:
							uIAnimationAdapter7 = uIAnimationAdapter6;
							text2 = "Trigger_Blue_Show";
							goto IL_0251;
						case 12:
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter8)).PlayByCustomAnimEvent((string)(obj2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01c5;
						case 3:
							uIAnimationAdapter7 = uIAnimationAdapter6;
							text2 = "Trigger_Show";
							goto IL_0251;
						case 8:
						{
							UIAnimationAdapter uIAnimationAdapter4 = ((Item_SkillBar_SkillBase)(item_SkillBar_Skill)).u_ComUIAnimationAdapter;
							if (!item_SkillBar_Skill.isEnemy)
							{
								uIAnimationAdapter3 = uIAnimationAdapter4;
								num2 = 9;
							}
							else
							{
								uIAnimationAdapter3 = uIAnimationAdapter4;
								num2 = 10;
							}
							continue;
						}
						case 10:
							uIAnimationAdapter2 = uIAnimationAdapter3;
							text = "Trigger_Loop";
							goto IL_027d;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (!item_SkillBar_Skill._isTriggering)
							{
								break;
							}
							num2 = 1;
							continue;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							uIAnimationAdapter2 = uIAnimationAdapter3;
							text = "Trigger_Blue_Loop";
							goto IL_027d;
						case 4:
							{
								((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByCustomAnimEvent((string)(obj)))).Coroutine();
								break;
							}
							IL_01c5:
							num2 = 2;
							continue;
							IL_027d:
							obj = text;
							uIAnimationAdapter = uIAnimationAdapter2;
							num2 = 4;
							continue;
							IL_0251:
							obj2 = text2;
							uIAnimationAdapter8 = uIAnimationAdapter7;
							num2 = 12;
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

		private Item_SkillBar_SkillData _data;

		private Action<RectTransform, string, string> _onLongPressShowTips;

		private System.Action _onPointUpHideTips;

		private bool isEnemy;

		private SkillState currentState;

		private bool _isTriggering;

		private int _triggerVersion;

		private int _stateVersion;

		public void OnRelease()
		{
			((Item_SkillBar_Skill)(this)).ResetDisplayState();
		}

		public override void SetActive(bool value)
		{
			int num;
			if (!value)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_SkillBar_Skill)(this)).ResetDisplayState();
					break;
				default:
					if (((UIBase)(this)).ActiveSelf)
					{
						goto IL_001c;
					}
					break;
				case 2:
					((UIBase)(this)).SetActive(((value ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			goto IL_003e;
		}

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SkillBar_SkillBase)(this)).u_ComClickYIUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickShowTips)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SkillBar_SkillBase)(this)).u_ComClickYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickShowTips)));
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

		protected override void OnDestroy()
		{
		}

		public void SetTipsCallback(Action<RectTransform, string, string> onLongPressShowTips, System.Action onPointUpHideTips)
		{
			_onLongPressShowTips = onLongPressShowTips;
			_onPointUpHideTips = onPointUpHideTips;
		}

		public void SetTeam(bool isEnemy)
		{
			this.isEnemy = isEnemy;
			((UIStateBinder)(((Item_SkillBar_SkillBase)(this)).u_ComTypeUIStateBinder)).ApplyState(((isEnemy ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayTriggerShow>d__18))]
		public unsafe ETTask PlayTriggerShow()
		{
			<PlayTriggerShow>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void PlayTriggerHide()
		{
			int num = 0;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter4;
				string text;
				switch (num)
				{
				case 2:
				{
					_isTriggering = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_triggerVersion += 1;
					UIAnimationAdapter uIAnimationAdapter2 = ((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter;
					if (!isEnemy)
					{
						uIAnimationAdapter3 = uIAnimationAdapter2;
						num = 1;
					}
					else
					{
						uIAnimationAdapter3 = uIAnimationAdapter2;
						num = 3;
					}
					break;
				}
				case 3:
					uIAnimationAdapter4 = uIAnimationAdapter3;
					text = "Trigger_Hide";
					goto IL_00ac;
				case 1:
					uIAnimationAdapter4 = uIAnimationAdapter3;
					text = "Trigger_Blue_Hide";
					goto IL_00ac;
				default:
					if (_isTriggering)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					{
						((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByCustomAnimEvent((string)(obj)))).Coroutine();
						return;
					}
					IL_00ac:
					obj = text;
					uIAnimationAdapter = uIAnimationAdapter4;
					num = 4;
					break;
				}
			}
		}

		public void ResetDisplayState()
		{
			int num = 0;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter2;
				string text;
				switch (num)
				{
				case 4:
					uIAnimationAdapter2 = uIAnimationAdapter3;
					text = "Trigger_Hide";
					goto IL_0103;
				case 3:
				{
					((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter)).StopAll();
					UIAnimationAdapter uIAnimationAdapter4 = ((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter;
					if (!isEnemy)
					{
						uIAnimationAdapter3 = uIAnimationAdapter4;
						num = 1;
					}
					else
					{
						uIAnimationAdapter3 = uIAnimationAdapter4;
						num = 4;
					}
					continue;
				}
				case 1:
					uIAnimationAdapter2 = uIAnimationAdapter3;
					text = "Trigger_Blue_Hide";
					goto IL_0103;
				case 2:
					{
						((UIAnimationAdapter)(uIAnimationAdapter)).SampleCustomAnimEvent((string)(obj), (1908845755));
						return;
					}
					IL_0103:
					obj = text;
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
					continue;
				}
				_isTriggering = (byte)(0) != 0;
				_triggerVersion = ExprUtility.Add((_triggerVersion), (1));
				_stateVersion += 1;
				currentState = (SkillState)(0);
				if ((UnityEngine.Object)(((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 3;
			}
		}

		public void SetData(Item_SkillBar_SkillData data, bool instant = false)
		{
			int num = 7;
			int cnt = default;
			SkillState skillState = default;
			bool flag2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cnt = data.Cnt;
					num = ((cnt <= 0) ? 12 : 11);
					break;
				case 5:
				{
					int charge = data.Charge;
					int maxCharge = data.MaxCharge;
					((TMP_Text)(((Item_SkillBar_SkillBase)(this)).u_ComTxt_PrgTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (charge), (maxCharge)));
					((Image)(((Item_SkillBar_SkillBase)(this)).u_ComImg_PrgImage)).fillAmount = (ExprUtility.Divide((charge), (maxCharge)));
					goto IL_029f;
				}
				case 1:
					((Item_SkillBar_Skill)(this)).ClearAnimToState((Item_SkillBar_Skill.SkillState)((int)skillState));
					currentState = skillState;
					return;
				case 2:
					((ETTask)(((Item_SkillBar_Skill)(this)).PlayStateTransition((Item_SkillBar_Skill.SkillState)((int)currentState), (Item_SkillBar_Skill.SkillState)((int)skillState)))).Coroutine();
					currentState = skillState;
					return;
				default:
					flag2 = ((data.ID == _data.ID) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					_data = data;
					if (flag2)
					{
						num = 9;
						break;
					}
					goto IL_0054;
				case 13:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBar_SkillBase)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((data.Level > (1)) ? ((byte)1) : ((byte)0))) != 0);
					num = ((data.EChangeSkillType != (ECharacterPassiveType)5) ? 3 : 6);
					break;
				case 6:
					flag = data.MaxCharge > 0;
					if (flag)
					{
						num = 5;
						break;
					}
					goto IL_029f;
				case 0:
					skillState = ((Item_SkillBar_Skill)(this)).ResolveSkillState((data));
					num = ((instant & flag2) ? 1 : 8);
					break;
				case 11:
					((TMP_Text)(((Item_SkillBar_SkillBase)(this)).u_ComRef_Txt_NumTextMeshProUGUI)).text = (string)(cnt.ToString());
					((GameObject)(((UnityEngine.Component)(((Item_SkillBar_SkillBase)(this)).u_ComNumRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_027b;
				case 8:
					if (currentState != skillState)
					{
						num = 2;
						break;
					}
					return;
				case 9:
					((ETTask)(((Image)(((Item_SkillBar_SkillBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0054;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBar_SkillBase)(this)).u_ComPrgRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Item_SkillBar_SkillBase)(this)).ApplyStateSkillType((Item_SkillBar_SkillBase.ESkillType)(0));
					goto IL_01ea;
				case 10:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBar_SkillBase)(this)).u_ComPrgRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((Item_SkillBar_SkillBase)(this)).ApplyStateSkillType((Item_SkillBar_SkillBase.ESkillType)(1));
					goto IL_01ea;
				case 12:
					{
						((GameObject)(((UnityEngine.Component)(((Item_SkillBar_SkillBase)(this)).u_ComNumRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						goto IL_027b;
					}
					IL_01ea:
					num = 4;
					break;
					IL_027b:
					num = 0;
					break;
					IL_0054:
					num = 13;
					break;
					IL_029f:
					num = 10;
					break;
				}
			}
		}

		private void ClearAnimToState(SkillState state)
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			object obj = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter;
				string text;
				int num3;
				switch (num)
				{
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter3)).SampleCustomAnimEvent((string)(obj), (1908845755));
					goto IL_0139;
				case 9:
					((Item_SkillBar_SkillBase)(this)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0156;
				case 13:
					switch (ExprUtility.Subtract(((int)state), (1)))
					{
					case 2:
						num = 8;
						goto end_IL_0007;
					case 3:
						num = 10;
						goto end_IL_0007;
					case 0:
						num = 9;
						goto end_IL_0007;
					case 1:
						num = 6;
						goto end_IL_0007;
					}
					goto IL_0156;
				case 10:
					((Item_SkillBar_SkillBase)(this)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(2));
					goto IL_0156;
				case 5:
				{
					((UIAnimationAdapter)(((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter)).StopAll();
					UIAnimationAdapter uIAnimationAdapter4 = ((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter;
					if (!isEnemy)
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 3;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 7;
					}
					break;
				}
				case 4:
					if (num4 != 0)
					{
						num = 11;
						break;
					}
					goto IL_0139;
				case 8:
					((Item_SkillBar_SkillBase)(this)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(3));
					goto IL_0156;
				case 6:
					((Item_SkillBar_SkillBase)(this)).ApplyStateSkillStates((Item_SkillBar_SkillBase.ESkillStates)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0156;
				case 3:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "Trigger_Blue_Hide";
					goto IL_0287;
				default:
					_isTriggering = (byte)(0) != 0;
					_triggerVersion += 1;
					num2 = (_stateVersion = ExprUtility.Add((_stateVersion), (1)));
					num = ((state == (SkillState)3) ? 12 : 1);
					break;
				case 11:
					if ((UnityEngine.Object)(((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0139;
				case 1:
					num3 = ((state == (SkillState)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0);
					goto IL_0261;
				case 7:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "Trigger_Hide";
					goto IL_0287;
				case 12:
					num3 = 1;
					goto IL_0261;
				case 14:
					{
						((ETTask)(((Item_SkillBar_Skill)(this)).PlayShowAnim((Item_SkillBar_Skill.SkillState)((int)state), (num2)))).Coroutine();
						return;
					}
					IL_0261:
					num4 = num3;
					num = 4;
					break;
					IL_0287:
					obj = text;
					uIAnimationAdapter3 = uIAnimationAdapter;
					num = 0;
					break;
					IL_0156:
					num = 14;
					break;
					IL_0139:
					num = 13;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe void OnClickShowTips()
		{
			int num = 1;
			Action<RectTransform, string, string> action3 = default;
			RectTransform rectTransform2 = default;
			RectTransform arg = default;
			Action<RectTransform, string, string> action = default;
			string arg2 = default;
			object obj = default;
			while (true)
			{
				Action<RectTransform, string, string> action2;
				RectTransform rectTransform;
				string text;
				switch (num)
				{
				case 2:
					return;
				case 8:
					action2 = action3;
					rectTransform = rectTransform2;
					if ((object)rectTransform == null)
					{
						arg = rectTransform;
						action = action2;
						num = 4;
						break;
					}
					goto IL_0135;
				case 6:
					if (!_data.suppressLockTipsSuffix)
					{
						num = 7;
						break;
					}
					goto IL_00f5;
				default:
					rectTransform2 = ((UnityEngine.Component)(((Item_SkillBar_SkillBase)(this)).u_ComClickYIUIButton)).transform as RectTransform;
					if (_data.isLock)
					{
						num = 6;
						break;
					}
					goto IL_00f5;
				case 3:
				{
					arg2 = (string)obj;
					Action<RectTransform, string, string> onLongPressShowTips = _onLongPressShowTips;
					if (onLongPressShowTips == null)
					{
						action3 = onLongPressShowTips;
						num = 2;
					}
					else
					{
						action3 = onLongPressShowTips;
						num = 8;
					}
					break;
				}
				case 0:
					text = _data.Name;
					goto IL_0100;
				case 4:
					action2 = action;
					rectTransform = OwnerRectTransform;
					goto IL_0135;
				case 7:
					text = ZString.Format((string)("{0}{1}"), (string)(_data.Name), (string)(Lang.GetText((300866), (((byte)(0))) != 0)));
					goto IL_0100;
				case 5:
					{
						action(arg, arg2, ((Item_SkillBar_SkillData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _data)))->GetDescription());
						return;
					}
					IL_0100:
					obj = text;
					num = 3;
					break;
					IL_00f5:
					num = 0;
					break;
					IL_0135:
					arg = rectTransform;
					action = action2;
					num = 5;
					break;
				}
			}
		}

		private SkillState ResolveSkillState(Item_SkillBar_SkillData data)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					num = (data.isLock ? 1 : 4);
					break;
				case 2:
					return (SkillState)ExprUtility.Add((2018297415), (-2018297411));
				case 0:
					if (!data.isSilenced)
					{
						num = 3;
						break;
					}
					return (SkillState)3;
				case 3:
					if (data.isInsufficient)
					{
						num = 2;
						break;
					}
					return (SkillState)2;
				case 4:
					if (data.EChangeSkillType != (ECharacterPassiveType)3)
					{
						num = 0;
						break;
					}
					return (SkillState)2;
				case 1:
					return (SkillState)(1);
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayStateTransition>d__25))]
		private unsafe ETTask PlayStateTransition(SkillState oldState, SkillState newState)
		{
			<PlayStateTransition>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.oldState = oldState;
			obj.newState = newState;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__26))]
		private unsafe ETTask PlayShowAnim(SkillState state, int version)
		{
			<PlayShowAnim>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.state = state;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayExitAnim>d__27))]
		private unsafe ETTask PlayExitAnim(SkillState state)
		{
			<PlayExitAnim>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.state = state;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
