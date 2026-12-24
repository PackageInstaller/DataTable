namespace VGame.YIUI.MyIdolMedal
{
	[PanelEvent]
	public sealed class MyIdolMedalPanel : MyIdolMedalPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClickConfirmAction>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public MyIdolMedalPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolMedalPanel myIdolMedalPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask<bool> awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							awaiter = ((ETTask<bool>)(((MyIdolNetworkComponent)(((MyIdolComponent)(myIdolMedalPanel._myIdolComponent)).NetworkComp())).RequestMyIdolWear((cfg.ip_character.IPCharacterEnum)((int)myIdolMedalPanel._currentWearMedalEnum), ((myIdolMedalPanel._isWearMedal ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a4;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 3:
							((BasePanel)(myIdolMedalPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							break;
						case 1:
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a4;
						default:
							if (myIdolMedalPanel._currentWearMedalEnum != cfg.ip_character.IPCharacterEnum.None)
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							{
								if (((ETTask<bool>)(awaiter)).GetResult())
								{
									num2 = 3;
									continue;
								}
								break;
							}
							IL_00a4:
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
		private struct <OnCloseTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolMedalPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolMedalPanel myIdolMedalPanel = <>4__this;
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
						int num2 = ((num != 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_011b;
							default:
								list.Add(((MyIdolMedalPanel)(myIdolMedalPanel)).<>n__0());
								list.Add(((YIUILoopScroll<FollowIdolData, MyIdolMedalItem>)(myIdolMedalPanel._loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_011b;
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
								IL_011b:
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
								if (num < 0)
								{
									goto IL_01ae;
								}
								break;
							case 1:
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01ae:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolMedalPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolMedalPanel myIdolMedalPanel = <>4__this;
				bool flag;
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
							goto IL_008f;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((MyIdolMedalPanel)(myIdolMedalPanel)).SetMedalList();
								((YIUILoopScroll<FollowIdolData, MyIdolMedalItem>)(myIdolMedalPanel._loopScroll)).SetDataRefresh((IList<FollowIdolData>)(myIdolMedalPanel._dataList));
								((ETTask)(((YIUILoopScroll<FollowIdolData, MyIdolMedalItem>)(myIdolMedalPanel._loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_008f:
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

		private MyIdolComponent _myIdolComponent;

		private YIUILoopScroll<FollowIdolData, MyIdolMedalItem> _loopScroll;

		private List<FollowIdolData> _dataList = new List<FollowIdolData>();

		private cfg.ip_character.IPCharacterEnum _currentWearMedalEnum;

		private bool _isWearMedal;

		protected override void Initialize()
		{
			_myIdolComponent = ((Entity)(YIUIComponent.ClientScene)).MyIdolComp();
			((TMP_Text)(((MyIdolMedalPanelBase)(this)).u_ComNoHaveTexTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Add((2005094009), (-2004290995))), (((byte)(0))) != 0));
			((Btn_Common_Mid)(((MyIdolMedalPanelBase)(this)).u_UIConfirmBtn)).SetBtnAction((UnityAction)(new UnityAction(ClickConfirmAction)));
			((Btn_Common_Mid)(((MyIdolMedalPanelBase)(this)).u_UICancelBtn)).SetBtnAction((UnityAction)(new UnityAction(OnEventClickCancelAction)));
			_loopScroll = new YIUILoopScroll<FollowIdolData, MyIdolMedalItem>(((MyIdolMedalPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, ItemRenderer);
			((YIUILoopScroll<FollowIdolData, MyIdolMedalItem>)(_loopScroll)).CanDrag = (((byte)(0))) != 0;
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MyIdolSelectWearMedal>)(new Action<Evt_MyIdolSelectWearMedal>(SetSelectWearMedalData)), (((byte)(0))) != 0);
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
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MyIdolSelectWearMedal>)(new Action<Evt_MyIdolSelectWearMedal>(SetSelectWearMedalData)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__11))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickTipsAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((MyIdolMedalPanelBase)(this)).u_ComTipBtnRectTransform), (string)(Lang.GetText((803007), (((byte)(0))) != 0)), (string)(Lang.GetText((803006), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventClickCancelAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		[AsyncStateMachine(typeof(<ClickConfirmAction>d__14))]
		protected void ClickConfirmAction()
		{
			<ClickConfirmAction>d__14 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void ItemRenderer(int index, FollowIdolData data, MyIdolMedalItem item, bool isSelect)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((MyIdolMedalItem)(item)).SetFansData((FollowIdolData)(data));
			}
		}

		private void SetMedalList()
		{
			int num = 7;
			int num3 = default;
			MyIdolMedalPanel myIdolMedalPanel3 = default;
			MyIdolMedalPanel myIdolMedalPanel = default;
			int num2 = default;
			while (true)
			{
				MyIdolMedalPanel myIdolMedalPanel2;
				int num4;
				switch (num)
				{
				case 2:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0035;
				case 6:
					myIdolMedalPanel2 = myIdolMedalPanel3;
					num4 = 0;
					goto IL_015a;
				case 4:
					if (_dataList.Count <= 0)
					{
						myIdolMedalPanel3 = this;
						num = 8;
					}
					else
					{
						myIdolMedalPanel3 = this;
						num = 6;
					}
					break;
				case 1:
					if (num3 < _dataList.Count)
					{
						num = 3;
						break;
					}
					goto IL_003d;
				case 8:
					myIdolMedalPanel2 = myIdolMedalPanel3;
					num4 = 1;
					goto IL_015a;
				case 3:
					num = ((!_dataList[num3].IsWearingMedal) ? 2 : 0);
					break;
				default:
					_dataList.Clear();
					_dataList.AddRange(((MyIdolComponent)(_myIdolComponent)).GetFollowIdols());
					num3 = 0;
					goto IL_0035;
				case 0:
					_currentWearMedalEnum = _dataList[num3].CharacterIP;
					goto IL_003d;
				case 5:
					{
						((MyIdolMedalPanelBase)(myIdolMedalPanel)).ApplyStateMedalLocation((MyIdolMedalPanelBase.EMedalLocation)(num2));
						return;
					}
					IL_0035:
					num = 1;
					break;
					IL_003d:
					num = 4;
					break;
					IL_015a:
					num2 = num4;
					myIdolMedalPanel = myIdolMedalPanel2;
					num = 5;
					break;
				}
			}
		}

		private void SetSelectWearMedalData(Evt_MyIdolSelectWearMedal evt)
		{
			int num = 3;
			MyIdolMedalItem myIdolMedalItem = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((MyIdolMedalItem)(myIdolMedalItem)).SetSelectStatus((cfg.ip_character.IPCharacterEnum)((int)_currentWearMedalEnum), ((_isWearMedal ? ((byte)1) : ((byte)0))) != 0);
					goto IL_004e;
				case 1:
					num2 += 1;
					break;
				case 4:
					myIdolMedalItem = ((YIUILoopScroll<FollowIdolData, MyIdolMedalItem>)(_loopScroll)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (myIdolMedalItem != null)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 0:
					if (num2 < ((YIUILoopScroll<FollowIdolData, MyIdolMedalItem>)(_loopScroll)).ItemEnd)
					{
						num = 4;
						continue;
					}
					return;
				default:
					{
						_currentWearMedalEnum = evt.CharacterIP;
						_isWearMedal = evt.WearMedal;
						num2 = ((YIUILoopScroll<FollowIdolData, MyIdolMedalItem>)(_loopScroll)).ItemStart;
						break;
					}
					IL_004e:
					num = 1;
					continue;
				}
				num = 0;
			}
		}
	}
}
