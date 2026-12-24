namespace VGame.YIUI.LobbyCultivate
{
	public sealed class LobbyCultivate_BigItem : LobbyCultivate_BigItemBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public ERedDot redDot;

			internal bool <AddFullTag>b__0((ERedDot RedDot, int TextId) x)
			{
				return x.RedDot == redDot;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivate_BigItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivate_BigItem lobbyCultivate_BigItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					SystemEntryComponent systemEntryComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0136;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 8:
							((ETTask)(((LobbyCultivate_BigItem)(lobbyCultivate_BigItem)).PlayClickAnimation())).Coroutine();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1966246577), (1069259934))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							num2 = ((!((LobbyCultivate_BigItem)(lobbyCultivate_BigItem)).IsSystemUnlocked()) ? 7 : 5);
							break;
						case 10:
							if (((SystemEntryComponent)(systemEntryComponent)).GetSystemEntryStatus((ESystemType)((int)lobbyCultivate_BigItem.m_SystemType)) != ESystemEntryStatus.Show)
							{
								goto IL_017b;
							}
							num2 = 8;
							break;
						default:
							num2 = (lobbyCultivate_BigItem.m_HasData ? 1 : 9);
							break;
						case 7:
							((LobbyCultivate_BigItem)(lobbyCultivate_BigItem)).ShowLockTips();
							((LobbyCultivate_BigItem)(lobbyCultivate_BigItem)).RefreshState();
							goto end_IL_0037;
						case 6:
							((LobbyCultivate_BigItem)(lobbyCultivate_BigItem)).RefreshState();
							goto end_IL_0037;
						case 9:
							Log.Error((string)("[LobbyCultivate][BigItem] 点击时入口数据未初始化"));
							goto end_IL_0037;
						case 5:
							if (lobbyCultivate_BigItem.m_OnClick != null)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						case 1:
							systemEntryComponent = ((Entity)(YIUIComponent.ClientScene)).SystemEntryComp();
							if (systemEntryComponent != null)
							{
								num2 = 10;
								break;
							}
							goto IL_017b;
						case 3:
							eTTask = ((ETTask)(lobbyCultivate_BigItem.m_OnClick())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								break;
							}
							goto IL_0136;
						case 11:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_017b:
							num2 = 6;
							break;
							IL_0136:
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
		private struct <PlayClickAnimation>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivate_BigItem <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivate_BigItem lobbyCultivate_BigItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					UIAnimationAdapter uIAnimationAdapter = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							uIAnimationAdapter = ((LobbyCultivate_BigItemBase)(lobbyCultivate_BigItem)).u_ComLobbyCultivate_BigItemUIAnimationAdapter;
							if ((UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 6;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							lobbyCultivate_BigItem.m_PlayingClick = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((LobbyCultivate_BigItem)(lobbyCultivate_BigItem)).RefreshPointerAnimation();
							break;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == lobbyCultivate_BigItem.m_ClickVersion)
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0129;
						case 0:
							((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Pressed"));
							lobbyCultivate_BigItem.m_PlayingClick = (byte)(1) != 0;
							<version>5__2 = (lobbyCultivate_BigItem.m_ClickVersion += 1);
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByCustomAnimEvent((string)("ClickPressed")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0129;
						case 6:
							{
								if (!((Behaviour)(uIAnimationAdapter)).isActiveAndEnabled)
								{
									break;
								}
								num2 = 0;
								continue;
							}
							IL_0129:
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
		private struct <PlayShow>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivate_BigItem <>4__this;

			private UIAnimationAdapter <adapter>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivate_BigItem lobbyCultivate_BigItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					string text = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							text = "UI_Item_Growth_Show";
							if (((LobbyCultivate_BigItem)(lobbyCultivate_BigItem)).IsSystemUnlocked())
							{
								text = "UI_Item_Growth_Unlock_Show";
							}
							num2 = 5;
							continue;
						default:
							<adapter>5__2 = ((LobbyCultivate_BigItemBase)(lobbyCultivate_BigItem)).u_ComLobbyCultivate_BigItemUIAnimationAdapter;
							if ((UnityEngine.Object)(<adapter>5__2) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
							eTTask = ((ETTask)(((UIAnimationAdapter)(<adapter>5__2)).Play((string)(text), (((byte)(1))) != 0, (((UIAnimationAdapter)(<adapter>5__2)).GetPlayDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (0))), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01da;
						case 1:
							if (!((GameObject)(lobbyCultivate_BigItem.OwnerGameObject)).activeSelf)
							{
								break;
							}
							num2 = 6;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01da;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIAnimationAdapter)(<adapter>5__2)).Play((string)("UI_Item_Growth_Loop"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_01da:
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
					<adapter>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<adapter>5__2 = null;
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

		private const string ClipUnlockShow = "UI_Item_Growth_Unlock_Show";

		private const string ClipLockShow = "UI_Item_Growth_Show";

		private const string ClipLoop = "UI_Item_Growth_Loop";

		private ESystemType m_SystemType;

		private Func<ETTask> m_OnClick;

		private bool m_HasData;

		private bool m_PointerInside;

		private bool m_PlayingClick;

		private int m_ClickVersion;

		private ERedDot m_PrimaryRedDot;

		private ERedDot m_SecondaryRedDot;

		private readonly List<(ERedDot RedDot, int TextId)> m_FullTags = new List<(ERedDot, int)>();

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((CEdgeDetect)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect)).SetInteract((((byte)(0))) != 0);
					((CEdgeDetect)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect)).OnEnterArea += (System.Action)(new System.Action(OnPointerEnter));
					((CEdgeDetect)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect)).OnExitArea += (System.Action)(new System.Action(OnPointerExit));
					return;
				}
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((LobbyCultivate_BigItem)(this)).SetRedDotKeys((ERedDot)((int)m_PrimaryRedDot), (ERedDot)((int)m_SecondaryRedDot));
					return;
				}
				if (m_HasData)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnDisable()
		{
			((LobbyCultivate_BigItem)(this)).ResetClickAnimation();
		}

		protected override void OnDestroy()
		{
						goto __obf_state_557_default;
			__obf_state_557_default:
				if ((UnityEngine.Object)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_557_0;
				}
				goto IL_0044;
			__obf_state_557_0:
				((CEdgeDetect)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect)).OnEnterArea -= (System.Action)(new System.Action(OnPointerEnter));
				((CEdgeDetect)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect)).OnExitArea -= (System.Action)(new System.Action(OnPointerExit));
				goto IL_0044;
			__obf_state_557_2:
				{
					((LobbyCultivate_BigItem)(this)).ResetClickAnimation();
					m_OnClick = null;
					((LobbyCultivate_BigItem)(this)).UnsubscribeRedDot();
					return;
				}
			IL_0044:
				goto __obf_state_557_2;


		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__17))]
		protected unsafe override ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(ESystemType systemType, EGrowth style, Func<ETTask> onClick, ERedDot primaryRedDot = ERedDot.None, ERedDot secondaryRedDot = ERedDot.None)
		{
			m_SystemType = systemType;
			m_OnClick = onClick;
			m_HasData = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((LobbyCultivate_BigItemBase)(this)).ApplyStateGrowth((LobbyCultivate_BigItemBase.EGrowth)((int)style));
			((LobbyCultivate_BigItem)(this)).RefreshText();
			((LobbyCultivate_BigItem)(this)).RefreshState();
			((LobbyCultivate_BigItem)(this)).SetRedDotKeys((ERedDot)((int)primaryRedDot), (ERedDot)((int)secondaryRedDot));
		}

		public void SetRedDotKeys(ERedDot primary, ERedDot secondary)
		{
			((LobbyCultivate_BigItem)(this)).UnsubscribeRedDot();
			m_PrimaryRedDot = primary;
			m_SecondaryRedDot = secondary;
			((LobbyCultivate_BigItem)(this)).SubscribeRedDot();
			((LobbyCultivate_BigItem)(this)).RefreshRedDot();
		}

		public void SetFullTag(ERedDot redDot, int textId)
		{
			((LobbyCultivate_BigItem)(this)).UnsubscribeRedDot();
			m_FullTags.Clear();
			m_FullTags.Add((redDot, textId));
			((LobbyCultivate_BigItem)(this)).SubscribeRedDot();
			((LobbyCultivate_BigItem)(this)).RefreshRedDot();
		}

		public void AddFullTag(ERedDot redDot, int textId)
		{
			int num = 0;
			<>c__DisplayClass21_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass21_0();
					obj.redDot = redDot;
					if (m_FullTags.Exists(obj.<AddFullTag>b__0))
					{
						return;
					}
					break;
				case 1:
					((LobbyCultivate_BigItem)(this)).UnsubscribeRedDot();
					m_FullTags.Add((obj.redDot, textId));
					((LobbyCultivate_BigItem)(this)).SubscribeRedDot();
					((LobbyCultivate_BigItem)(this)).RefreshRedDot();
					return;
				}
				num = 1;
			}
		}

		private void SubscribeRedDot()
		{
			int num = 3;
			RedDotMgr redDotMgr5 = default;
			RedDotMgr redDotMgr4 = default;
			RedDotMgr redDotMgr2 = default;
			(ERedDot, int) current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					RedDotMgr redDotMgr6 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr6 == null)
					{
						redDotMgr5 = redDotMgr6;
						num = 2;
					}
					else
					{
						redDotMgr5 = redDotMgr6;
						num = 4;
					}
					break;
				}
				case 8:
				{
					RedDotMgr redDotMgr3 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr3 == null)
					{
						redDotMgr4 = redDotMgr3;
						num = 0;
					}
					else
					{
						redDotMgr4 = redDotMgr3;
						num = 5;
					}
					break;
				}
				default:
					if (m_PrimaryRedDot != ERedDot.None)
					{
						num = 1;
						break;
					}
					goto case 2;
				case 5:
					redDotMgr4.AddChanged((int)m_SecondaryRedDot, OnRedDotChanged);
					goto case 0;
				case 4:
					redDotMgr5.AddChanged((int)m_PrimaryRedDot, OnRedDotChanged);
					goto case 2;
				case 6:
					if (m_SecondaryRedDot != ERedDot.None)
					{
						num = 8;
						break;
					}
					goto case 0;
				case 0:
					num = 7;
					break;
				case 2:
					num = 6;
					break;
				case 7:
				{
					List<(ERedDot, int)>.Enumerator enumerator = m_FullTags.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									redDotMgr2.AddChanged((int)current.Item1, OnRedDotChanged);
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									if (current.Item1 != ERedDot.None)
									{
										num = 2;
										continue;
									}
									break;
								case 4:
									break;
								case 2:
								{
									RedDotMgr redDotMgr = YIUIFramework.Singleton<RedDotMgr>.Inst;
									if (redDotMgr == null)
									{
										redDotMgr2 = redDotMgr;
										num = 4;
									}
									else
									{
										redDotMgr2 = redDotMgr;
										num = 3;
									}
									continue;
								}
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

		private void OnRedDotChanged(int key, int count)
		{
			((LobbyCultivate_BigItem)(this)).RefreshRedDot();
		}

		private void UnsubscribeRedDot()
		{
			int num = 2;
			RedDotMgr redDotMgr4 = default;
			RedDotMgr redDotMgr3 = default;
			RedDotMgr redDotMgr = default;
			(ERedDot, int) current = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					RedDotMgr redDotMgr6 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr6 == null)
					{
						redDotMgr4 = redDotMgr6;
						num = 0;
					}
					else
					{
						redDotMgr4 = redDotMgr6;
						num = 8;
					}
					break;
				}
				case 7:
					if (m_SecondaryRedDot != ERedDot.None)
					{
						num = 9;
						break;
					}
					goto case 3;
				case 3:
					num = 6;
					break;
				case 4:
					if (m_PrimaryRedDot != ERedDot.None)
					{
						num = 5;
						break;
					}
					goto case 0;
				case 0:
					num = 7;
					break;
				case 9:
				{
					RedDotMgr redDotMgr5 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr5 == null)
					{
						redDotMgr3 = redDotMgr5;
						num = 3;
					}
					else
					{
						redDotMgr3 = redDotMgr5;
						num = 1;
					}
					break;
				}
				case 8:
					redDotMgr4.RemoveChanged((int)m_PrimaryRedDot, OnRedDotChanged);
					goto case 0;
				case 1:
					redDotMgr3.RemoveChanged((int)m_SecondaryRedDot, OnRedDotChanged);
					goto case 3;
				default:
					if (SingletonMgr.Disposing)
					{
						return;
					}
					num = 4;
					break;
				case 6:
				{
					List<(ERedDot, int)>.Enumerator enumerator = m_FullTags.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									break;
								case 4:
									redDotMgr.RemoveChanged((int)current.Item1, OnRedDotChanged);
									break;
								default:
									current = enumerator.Current;
									if (current.Item1 != ERedDot.None)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
								{
									RedDotMgr redDotMgr2 = YIUIFramework.Singleton<RedDotMgr>.Inst;
									if (redDotMgr2 == null)
									{
										redDotMgr = redDotMgr2;
										num = 3;
									}
									else
									{
										redDotMgr = redDotMgr2;
										num = 4;
									}
									continue;
								}
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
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

		private void RefreshRedDot()
		{
			int num = 6;
			bool flag3 = default;
			int num7 = default;
			int num2 = default;
			CRedDot cRedDot = default;
			(ERedDot, int) current = default;
			bool flag2 = default;
			RectTransform rectTransform = default;
			RectTransform rectTransform2 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				int num6;
				int num5;
				switch (num)
				{
				default:
					num = ((m_PrimaryRedDot != ERedDot.None) ? 2 : 3);
					break;
				case 2:
					num6 = ((RedDotHelper.GetCount(((int)m_PrimaryRedDot), (((byte)(0))) != 0) > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00ff;
				case 4:
					num5 = ((RedDotHelper.GetCount(((int)m_SecondaryRedDot), (((byte)(0))) != 0) > 0) ? 1 : 0);
					goto IL_010d;
				case 0:
					flag3 = (byte)num7 != 0;
					num = ((m_SecondaryRedDot != ERedDot.None) ? 4 : 5);
					break;
				case 5:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010d;
				case 3:
					num6 = 0;
					goto IL_00ff;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						int num3 = 0;
						int num4 = -2147483648;
						List<(ERedDot, int)>.Enumerator enumerator = m_FullTags.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0248:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((CRedDot)(cRedDot)).Priority > num4)
										{
											num = 5;
											continue;
										}
										break;
									case 2:
										if (RedDotHelper.GetCount(((int)current.Item1), (((byte)(0))) != 0) > 0)
										{
											num = 3;
											continue;
										}
										break;
									case 5:
										num4 = ((CRedDot)(cRedDot)).Priority;
										num3 = current.Item2;
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0149;
									case 3:
										cRedDot = ((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)((int)current.Item1));
										if (cRedDot != null)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current.Item1 != ERedDot.None)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0248;
									continue;
									end_IL_0149:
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
						while (true)
						{
							switch (num)
							{
							default:
								flag2 = (uint)num3 > (uint)(0);
								if (flag2)
								{
									num = 0;
									break;
								}
								goto IL_0303;
							case 11:
							{
								RectTransform rectTransform4 = ((LobbyCultivate_BigItemBase)(this)).u_ComNode_RedPointNew;
								if ((object)rectTransform4 == null)
								{
									rectTransform = rectTransform4;
									num = 9;
								}
								else
								{
									rectTransform = rectTransform4;
									num = 8;
								}
								break;
							}
							case 9:
								num = 3;
								break;
							case 8:
								((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive(((flag3 ? ((byte)1) : ((byte)0))) != 0);
								goto case 9;
							case 0:
								if ((UnityEngine.Object)(((LobbyCultivate_BigItemBase)(this)).u_ComTxt_ItemTextMeshProUGUI) != (UnityEngine.Object)(null))
								{
									num = 10;
									break;
								}
								goto IL_0303;
							case 7:
								num = 1;
								break;
							case 3:
							{
								RectTransform rectTransform3 = ((LobbyCultivate_BigItemBase)(this)).u_ComNode_RedPoint;
								if ((object)rectTransform3 == null)
								{
									rectTransform2 = rectTransform3;
									num = 7;
								}
								else
								{
									rectTransform2 = rectTransform3;
									num = 6;
								}
								break;
							}
							case 5:
								return;
							case 10:
								((TMP_Text)(((LobbyCultivate_BigItemBase)(this)).u_ComTxt_ItemTextMeshProUGUI)).text = (string)(Lang.GetText((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								goto IL_0303;
							case 6:
								((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).SetActive((((((flag3 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & flag) ? ((byte)1) : ((byte)0))) != 0);
								goto case 7;
							case 1:
							{
								UIAnimationAdapter uIAnimationAdapter2 = ((LobbyCultivate_BigItemBase)(this)).u_ComItem_RedPointFullUIAnimationAdapter;
								if ((object)uIAnimationAdapter2 == null)
								{
									uIAnimationAdapter = uIAnimationAdapter2;
									num = 5;
								}
								else
								{
									uIAnimationAdapter = uIAnimationAdapter2;
									num = 2;
								}
								break;
							}
							case 2:
								{
									((GameObject)(((UnityEngine.Component)(uIAnimationAdapter)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
									return;
								}
								IL_0303:
								num = 11;
								break;
							}
						}
					}
					IL_010d:
					num2 = num5;
					num = 1;
					break;
					IL_00ff:
					num7 = num6;
					num = 0;
					break;
				}
			}
		}

		public void RefreshState()
		{
			int num = 5;
			ESystemEntryStatus eSystemEntryStatus = default;
			SystemEntryComponent systemEntryComponent = default;
			RectTransform rectTransform2 = default;
			Transform transform = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
				case 15:
					num = 4;
					break;
				case 1:
					((LobbyCultivate_BigItem)(this)).SetClickAnimationInteract((((byte)(0))) != 0);
					Log.Error((string)("[LobbyCultivate][BigItem] SystemEntryComp 为空，无法刷新入口状态"));
					return;
				case 4:
					num = ((eSystemEntryStatus != (ESystemEntryStatus)2) ? 14 : 8);
					break;
				case 9:
					((LobbyCultivate_BigItemBase)(this)).ApplyStateLock((LobbyCultivate_BigItemBase.ELock)(1));
					goto IL_018e;
				default:
					if (!m_HasData)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					systemEntryComponent = ((Entity)(YIUIComponent.ClientScene)).SystemEntryComp();
					num = ((systemEntryComponent == null) ? 1 : 13);
					break;
				case 13:
				{
					eSystemEntryStatus = ((SystemEntryComponent)(systemEntryComponent)).GetSystemEntryStatus((ESystemType)((int)m_SystemType));
					((LobbyCultivate_BigItem)(this)).SetClickAnimationInteract((((eSystemEntryStatus == (ESystemEntryStatus)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					bool flag2 = ((eSystemEntryStatus == (ESystemEntryStatus)(1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					((GameObject)(OwnerGameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if (flag2)
					{
						num = 6;
						break;
					}
					return;
				}
				case 3:
				{
					Transform transform2 = ((Transform)(rectTransform2)).parent;
					if ((object)transform2 == null)
					{
						transform = transform2;
						num = 15;
					}
					else
					{
						transform = transform2;
						num = 11;
					}
					break;
				}
				case 6:
				{
					flag = ((LobbyCultivate_BigItem)(this)).IsSystemUnlocked();
					RectTransform rectTransform = ((LobbyCultivate_BigItemBase)(this)).u_ComNode_RedPoint;
					if ((object)rectTransform == null)
					{
						rectTransform2 = rectTransform;
						num = 7;
					}
					else
					{
						rectTransform2 = rectTransform;
						num = 3;
					}
					break;
				}
				case 11:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto case 7;
				case 14:
					num3 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_02b1;
				case 8:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02b1;
				case 0:
					num = ((num2 != 0) ? 12 : 9);
					break;
				case 12:
					((LobbyCultivate_BigItemBase)(this)).ApplyStateLock((LobbyCultivate_BigItemBase.ELock)(0));
					goto IL_018e;
				case 10:
					{
						((LobbyCultivate_BigItem)(this)).RefreshRedDot();
						return;
					}
					IL_02b1:
					num2 = num3;
					num = 0;
					break;
					IL_018e:
					num = 10;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShow>d__27))]
		public unsafe ETTask PlayShow()
		{
			<PlayShow>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetClickAnimationInteract(bool interact)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CEdgeDetect)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect)).SetInteract(((interact ? ((byte)1) : ((byte)0))) != 0);
					break;
				default:
					if ((UnityEngine.Object)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					((LobbyCultivate_BigItem)(this)).ResetClickAnimation();
					return;
				}
				if (!interact)
				{
					num = 1;
					continue;
				}
				break;
			}
		}

		private void OnPointerEnter()
		{
			((LobbyCultivate_BigItem)(this)).SetPointerInside((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void OnPointerExit()
		{
			((LobbyCultivate_BigItem)(this)).SetPointerInside((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void SetPointerInside(bool inside)
		{
			m_PointerInside = inside;
			((LobbyCultivate_BigItem)(this)).RefreshPointerAnimation();
		}

		private void RefreshPointerAnimation()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter5 = default;
			object obj = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter4;
				string text;
				switch (num)
				{
				case 0:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter5)).PlayByCustomAnimEvent((string)(obj)))).Coroutine();
					return;
				case 4:
					if (((Behaviour)(uIAnimationAdapter2)).isActiveAndEnabled)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					uIAnimationAdapter4 = uIAnimationAdapter3;
					text = "ClickHighlighted";
					goto IL_00da;
				case 3:
					if ((UnityEngine.Object)(uIAnimationAdapter2) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				default:
					uIAnimationAdapter2 = ((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemUIAnimationAdapter;
					if (!m_PlayingClick)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					uIAnimationAdapter4 = uIAnimationAdapter3;
					text = "ClickNormal";
					goto IL_00da;
				case 1:
					{
						UIAnimationAdapter uIAnimationAdapter = uIAnimationAdapter2;
						if (!m_PointerInside)
						{
							uIAnimationAdapter3 = uIAnimationAdapter;
							num = 5;
						}
						else
						{
							uIAnimationAdapter3 = uIAnimationAdapter;
							num = 6;
						}
						break;
					}
					IL_00da:
					obj = text;
					uIAnimationAdapter5 = uIAnimationAdapter4;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayClickAnimation>d__33))]
		private unsafe ETTask PlayClickAnimation()
		{
			<PlayClickAnimation>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResetClickAnimation()
		{
			int num = 3;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(((LobbyCultivate_BigItemBase)(this)).u_ComUI_ClickCanvasGroup) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((CanvasGroup)(((LobbyCultivate_BigItemBase)(this)).u_ComUI_ClickCanvasGroup)).alpha = (1913848805);
					return;
				default:
					m_ClickVersion += 1;
					m_PlayingClick = (byte)(0) != 0;
					m_PointerInside = (byte)(0) != 0;
					uIAnimationAdapter = ((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemUIAnimationAdapter;
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Highlighted"));
					((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Pressed"));
					((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Normal"));
					break;
				}
				num = 0;
			}
		}

		private void RefreshText()
		{
			int num = 5;
			CSystemOpenConf cSystemOpenConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((LobbyCultivate_BigItemBase)(this)).u_ComTxt_Tip_ExplanationTextMeshProUGUI)).text = (string)(Lang.GetText((((CSystemOpenConf)(cSystemOpenConf)).DescTextID), (((byte)(0))) != 0));
					return;
				case 4:
					Log.Error((string)(ZString.Concat((string)("[LobbyCultivate][BigItem] 系统开放配置不存在 SystemType="), (string)(m_SystemType.ToString()))));
					return;
				case 2:
					if ((UnityEngine.Object)(((LobbyCultivate_BigItemBase)(this)).u_ComTxt_Tip_ExplanationTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(((LobbyCultivate_BigItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_011d;
				case 3:
					((TMP_Text)(((LobbyCultivate_BigItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((((CSystemOpenConf)(cSystemOpenConf)).NameTextID), (((byte)(0))) != 0));
					goto IL_011d;
				default:
					{
						cSystemOpenConf = ((TbSystemOpenConf)(((Tables)(CfgManager.tables)).TbSystemOpenConf)).GetOrDefault((ESystemType)((int)m_SystemType));
						num = ((cSystemOpenConf != null) ? 1 : 4);
						break;
					}
					IL_011d:
					num = 2;
					break;
				}
			}
		}

		private bool IsSystemUnlocked()
		{
			int num = 0;
			FunctionUnlockComponent functionUnlockComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)((int)m_SystemType));
				}
				functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
				num = ((functionUnlockComponent == null) ? 1 : 2);
			}
		}

		private void ShowLockTips()
		{
			int num = 0;
			CSystemUnlockConf cSystemUnlockConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					cSystemUnlockConf = ((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)((int)m_SystemType));
					num = ((cSystemUnlockConf == null) ? 2 : 1);
					break;
				case 2:
					Log.Error((string)(ZString.Concat((string)("[LobbyCultivate][BigItem] 系统解锁配置不存在 SystemType="), (string)(m_SystemType.ToString()))));
					return;
				case 1:
				{
					string text = Lang.GetText((((CSystemUnlockConf)(cSystemUnlockConf)).LockTextID), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((276613804));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
