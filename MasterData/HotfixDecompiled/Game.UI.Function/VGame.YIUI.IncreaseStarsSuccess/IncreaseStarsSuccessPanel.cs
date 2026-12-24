namespace VGame.YIUI.IncreaseStarsSuccess
{
	[PanelEvent]
	public sealed class IncreaseStarsSuccessPanel : IncreaseStarsSuccessPanelBase, IYIUIOpen<int, IncreaseStarsData, bool>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InternalCloseAction>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IncreaseStarsSuccessPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsSuccessPanel increaseStarsSuccessPanel = <>4__this;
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
							goto IL_0056;
						default:
							eTTask = ((ETTask)(((BasePanel)(increaseStarsSuccessPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0056;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0056:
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
		private struct <OnCloseTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IncreaseStarsSuccessPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsSuccessPanel increaseStarsSuccessPanel = <>4__this;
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
							goto IL_0100;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((IncreaseStarsSuccessPanelBase)(increaseStarsSuccessPanel)).u_ComUI_RootIncreaseStarsUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0100;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0100:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public IncreaseStarsSuccessPanel <>4__this;

			public IncreaseStarsData data;

			public int battleID;

			public bool reachMaxLevel;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsSuccessPanel increaseStarsSuccessPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							increaseStarsSuccessPanel._data = data;
							increaseStarsSuccessPanel._battleId = battleID;
							increaseStarsSuccessPanel._reachMaxLevel = reachMaxLevel;
							((IncreaseStarsSuccessPanel)(increaseStarsSuccessPanel)).RefreshRender();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0050:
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
		private struct <OnOpenTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IncreaseStarsSuccessPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__takslist>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsSuccessPanel increaseStarsSuccessPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__takslist>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0094;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((UIAnimationAdapter)(((IncreaseStarsSuccessPanelBase)(increaseStarsSuccessPanel)).u_ComUI_RootIncreaseStarsUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0)))));
								list.Add(((IncreaseStarsSuccessPanel)(increaseStarsSuccessPanel)).PlayStarUpgradeAnim());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0094;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0094:
								num2 = 2;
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
							default:
								if (num < 0)
								{
									goto IL_01ba;
								}
								break;
							case 0:
								((IDisposable)<__takslist>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01ba:
							num2 = 0;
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
					<__takslist>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__takslist>5__2 = default;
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
		private struct <PlayStarUpgradeAnim>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IncreaseStarsSuccessPanel <>4__this;

			private int <i>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsSuccessPanel increaseStarsSuccessPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 6);
					ETTask eTTask = default;
					int lv = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__2;
							<i>5__2 = num3 + (1);
							goto IL_0175;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ae;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = ((ETTask)(((StarItem)(increaseStarsSuccessPanel._starsB[lv])).PlayUpgradeAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01c6;
						case 0:
							num2 = ((<i>5__2 < 8) ? 3 : 5);
							continue;
						default:
							num2 = ((num != (1)) ? 7 : 11);
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c6;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01ae;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 5:
							lv = increaseStarsSuccessPanel._data.Lv;
							if (lv < increaseStarsSuccessPanel._starsB.Count)
							{
								num2 = 9;
								continue;
							}
							break;
						case 7:
							{
								<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0175;
							}
							IL_01c6:
							num2 = 1;
							continue;
							IL_01ae:
							num2 = 4;
							continue;
							IL_0175:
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

		private IncreaseStarsData _data;

		private bool _reachMaxLevel;

		private List<StarItem> _starsB;

		private List<Item_IncreaseMedal> _medals;

		private List<Item_Attribute> _attributes;

		private int _ipId;

		private int _battleId;

		private const int TitleID = 300032;

		private const int MedalTitleID = 300025;

		private const int GrowthTitleID = 300026;

		private const int BattleStyleTitleID = 300027;

		private const int IncreaseSuccessHintID = 300031;

		private const int Play_ui_system_upgrade_fate_done = 30143;

		private const int WaitFrameCount = 8;

		protected override void Initialize()
		{
			_starsB = new List<StarItem>
			{
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_1,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_2,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_3,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_4,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_5
			};
			_medals = new List<Item_IncreaseMedal>
			{
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_1,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_2,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_3
			};
			_attributes = new List<Item_Attribute>
			{
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_1,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_2,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_3
			};
			((UnityEngine.Events.UnityEvent)(((Button)(((IncreaseStarsSuccessPanelBase)(this)).u_ComCloseBtnUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnCloseAction)));
			((IncreaseStarsSuccessPanel)(this)).InitText();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(int battleID, IncreaseStarsData data, bool reachMaxLevel)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.battleID = battleID;
			obj.data = data;
			obj.reachMaxLevel = reachMaxLevel;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30143), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__16))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
						goto __obf_state_573_default;
			__obf_state_573_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "IncreaseStarsPanel"
					};
					TraceRt.ViewEnter((472231465));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					goto IL_001a;
				}
			__obf_state_573_default:
				if (_reachMaxLevel)
				{
					goto __obf_state_573_0;
				}
				goto IL_001a;
			__obf_state_573_1:
				{
					((BasePanel)(this)).OnOpenTweenEnd();
					return;
				}
			IL_001a:
				goto __obf_state_573_1;


		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__18))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCloseAction()
		{
			((ETTask)(((IncreaseStarsSuccessPanel)(this)).InternalCloseAction())).Coroutine();
		}

		[AsyncStateMachine(typeof(<InternalCloseAction>d__21))]
		private unsafe ETTask InternalCloseAction()
		{
			<InternalCloseAction>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitText()
		{
			((TMP_Text)(((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ExprUtility.Add((-1812430685), (1812730717)))));
			((TMP_Text)(((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_Medal_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300025)));
			((TMP_Text)(((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_Growth_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((0x184EECAD ^ 407535447)));
			((TMP_Text)(((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_Style_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300027)));
		}

		[AsyncStateMachine(typeof(<PlayStarUpgradeAnim>d__23))]
		private unsafe ETTask PlayStarUpgradeAnim()
		{
			<PlayStarUpgradeAnim>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetLevStar()
		{
			int num2 = default;
						goto __obf_state_574_default;
			__obf_state_574_default:
				num2 = 0;
				goto IL_001a;
			__obf_state_574_2:
				((StarItem)(_starsB[num2])).SetStarStatus((ExprUtility.Add((num2), (1))), (ExprUtility.Add((_data.Lv), (ExprUtility.Xor((-2097817526), (-2097817525))))), (((byte)(1))) != 0);
				num2 += 1;
				goto IL_001a;
			__obf_state_574_0:
				{
					if (num2 < _starsB.Count)
					{
						goto __obf_state_574_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_574_0;


		}

		private void SetMedal()
		{
			int num = 1;
			int count = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					count = _data.MedalDatas.Count;
					((GameObject)(((UnityEngine.Component)(((IncreaseStarsSuccessPanelBase)(this)).u_ComMedalRectTransform)).gameObject)).SetActive((((count > 0) ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0026;
				case 5:
					num = ((num2 >= count) ? 0 : 3);
					break;
				case 4:
					num2 += 1;
					goto IL_0026;
				case 3:
				{
					IncreaseMedalData increaseMedalData = _data.MedalDatas[num2];
					((Item_IncreaseMedal)(_medals[num2])).Update((cfg.Cultivation.ESpecialityType)((int)increaseMedalData.SpecialityType), (increaseMedalData.AfterLev), (Action<RectTransform, string, string>)(null));
					goto IL_002e;
				}
				case 2:
					if (num2 < _medals.Count)
					{
						num = 5;
						break;
					}
					return;
				case 0:
					{
						((GameObject)(_medals[num2].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_002e;
					}
					IL_0026:
					num = 2;
					break;
					IL_002e:
					num = 4;
					break;
				}
			}
		}

		private void SetStatus()
		{
			int num = 3;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (num3 >= ((IncreaseStarsSuccessPanelBase)(this)).CultivationStatusBriefList.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 1:
					((UIBase)(((IncreaseStarsSuccessPanelBase)(this)).CultivationStatusBriefList[num3])).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationStatusBrief)(((IncreaseStarsSuccessPanelBase)(this)).CultivationStatusBriefList[num3])).UpdateCultivationStatus((cfg.Cultivation.CCultivationStatus)(_data.StatusDatas[num3]));
					goto IL_005c;
				case 2:
					num2 = ((_data.StatusDatas.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 9:
				{
					bool flag = (byte)num4 != 0;
					((GameObject)(((UnityEngine.Component)(((IncreaseStarsSuccessPanelBase)(this)).u_ComStatusRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (!flag)
					{
						return;
					}
					num = 6;
					continue;
				}
				case 4:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00c1;
				case 8:
					((UIBase)(((IncreaseStarsSuccessPanelBase)(this)).CultivationStatusBriefList[num3])).SetActive((((byte)(0))) != 0);
					goto IL_005c;
				case 7:
					num = ((num3 >= _data.StatusDatas.Count) ? 8 : 1);
					continue;
				case 6:
					num3 = 0;
					goto IL_00c1;
				default:
					{
						num = ((_data.StatusDatas == null) ? 5 : 2);
						continue;
					}
					IL_005c:
					num = 4;
					continue;
					IL_00c1:
					num = 0;
					continue;
				}
				num4 = num2;
				num = 9;
			}
		}

		private void SetAttribute()
		{
			int num = 0;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 >= count) ? 4 : 5);
					break;
				case 5:
				{
					IncreaseGrowthData increaseGrowthData = _data.GrowthDatas[num2];
					((Item_Attribute)(_attributes[num2])).Update((cfg.Cultivation.EAttributeType)((int)increaseGrowthData.AttributeType), (increaseGrowthData.CurrentValue), (Action<RectTransform, string, string>)(null));
					goto IL_002f;
				}
				default:
					count = _data.GrowthDatas.Count;
					((GameObject)(((UnityEngine.Component)(((IncreaseStarsSuccessPanelBase)(this)).u_ComGrowthRectTransform)).gameObject)).SetActive((((count > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006e;
				case 1:
					if (num2 >= _attributes.Count)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					((GameObject)(_attributes[num2].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_002f;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_006e;
					}
					IL_006e:
					num = 1;
					break;
					IL_002f:
					num = 2;
					break;
				}
			}
		}

		private void SetStyle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((IncreaseStarsSuccessPanelBase)(this)).u_ComStyleRectTransform)).gameObject)).SetActive(((((uint)_data.StyleId > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
					if (_data.StyleId == 0)
					{
						return;
					}
					break;
				case 1:
					((Item_StyleCardSmall_1)(((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_StyleCardSmall_1)).OnUpdate((_battleId), (_data.StyleId), (((byte)(1))) != 0, (Action<int, int, string, string, string>)(null));
					return;
				}
				num = 1;
			}
		}

		private void RefreshRender()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data != null)
					{
						break;
					}
					return;
				case 1:
					((IncreaseStarsSuccessPanel)(this)).SetLevStar();
					((IncreaseStarsSuccessPanel)(this)).SetMedal();
					((IncreaseStarsSuccessPanel)(this)).SetStatus();
					((IncreaseStarsSuccessPanel)(this)).SetAttribute();
					((IncreaseStarsSuccessPanel)(this)).SetStyle();
					return;
				}
				num = 1;
			}
		}
	}
}
