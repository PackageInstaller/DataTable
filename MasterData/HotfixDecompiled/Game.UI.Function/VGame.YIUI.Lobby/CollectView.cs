namespace VGame.YIUI.Lobby
{
	public sealed class CollectView : CollectViewBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<MainSystemMenuDate> <>9__12_0;

			internal int <BuildData>b__12_0(MainSystemMenuDate x1, MainSystemMenuDate x2)
			{
				return x1.Sequence.CompareTo(x2.Sequence);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CollectView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CollectView collectView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<task>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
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
								goto IL_016b;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((YIUILoopScroll<YIUI_Item_BtnCollectElementData, Item_BtnCollect>)(collectView.u_UILoopScrollItem_BtnCollect)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (((byte)(0))) != 0));
								list.Add(((CollectView)(collectView)).<>n__1());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_016b;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_016b:
								num2 = 1;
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
									goto IL_01c2;
								}
								break;
							case 0:
								((IDisposable)<task>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01c2:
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
					<task>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<task>5__2 = default;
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
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CollectView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CollectView collectView = <>4__this;
				bool flag;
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
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((CollectView)(collectView)).BuildData();
								((YIUILoopScroll<YIUI_Item_BtnCollectElementData, Item_BtnCollect>)(collectView.u_UILoopScrollItem_BtnCollect)).SetDataRefresh((IList<YIUI_Item_BtnCollectElementData>)(collectView._allData));
								flag = (byte)(1) != 0;
								break;
							}
							IL_009f:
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
		private struct <OnOpenTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CollectView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CollectView collectView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<task>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((YIUILoopScroll<YIUI_Item_BtnCollectElementData, Item_BtnCollect>)(collectView.u_UILoopScrollItem_BtnCollect)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								list.Add(((CollectView)(collectView)).<>n__0());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00f4;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f4;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00f4:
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
								((IDisposable)<task>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<task>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<task>5__2 = default;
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

		private List<YIUI_Item_BtnCollectElementData> _allData = new List<YIUI_Item_BtnCollectElementData>();

		private YIUILoopScroll<YIUI_Item_BtnCollectElementData, Item_BtnCollect> u_UILoopScrollItem_BtnCollect;

		protected override void Initialize()
		{
			u_UILoopScrollItem_BtnCollect = new YIUILoopScroll<YIUI_Item_BtnCollectElementData, Item_BtnCollect>(((CollectViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, u_UILoopScrollItem_BtnCollectItemRenderer);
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

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__8))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__9))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 1;
			LobbyPanel lobbyPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					lobbyPanel = ((BaseView)(this)).Owner as LobbyPanel;
					if (lobbyPanel != null)
					{
						break;
					}
					return;
				case 0:
					((LobbyPanel)(lobbyPanel)).ResetCollectBtnToNormal();
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventClickBgAction()
		{
			((BaseView)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void BuildData()
		{
			switch (0)
			{
			default:
			{
				_allData.Clear();
				Dictionary<ESystemType, CMainSystemMenu> dictionary = ((TbMainSystemMenu)(((Tables)(CfgManager.tables)).TbMainSystemMenu)).DataMap;
				SystemEntryComponent systemEntryComponent = ((Entity)(YIUIComponent.ClientScene)).SystemEntryComp();
				List<MainSystemMenuDate> list = new List<MainSystemMenuDate>();
				Dictionary<ESystemType, CMainSystemMenu>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator();
				int num;
				try
				{
					ESystemType current = default;
					CSystemOpenConf cSystemOpenConf = default;
					while (true)
					{
						IL_018e:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)((int)current)))
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								list.Add(new MainSystemMenuDate
								{
									ESystemType = current,
									Name = Lang.GetText((((CSystemOpenConf)(cSystemOpenConf)).NameTextID), (((byte)(0))) != 0),
									Icon = ((CSystemOpenConf)(cSystemOpenConf)).Icon,
									Sequence = ((CMainSystemMenu)(dictionary[current])).Sequence
								});
								break;
							default:
								current = enumerator.Current;
								cSystemOpenConf = ((TbSystemOpenConf)(((Tables)(CfgManager.tables)).TbSystemOpenConf)).GetOrDefault((ESystemType)((int)current));
								if (cSystemOpenConf != null)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0075;
								}
								num = 2;
								continue;
							case 0:
								if (((SystemEntryComponent)(systemEntryComponent)).GetSystemEntryStatus((ESystemType)((int)current)) == ESystemEntryStatus.Show)
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_018e;
							continue;
							end_IL_0075:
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
				Comparison<MainSystemMenuDate> comparison = default;
				List<MainSystemMenuDate> list2 = default;
				while (true)
				{
					List<MainSystemMenuDate> list3;
					Comparison<MainSystemMenuDate> comparison2;
					switch (num)
					{
					default:
						list3 = list;
						comparison2 = <>c.<>9__12_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list2 = list3;
							num = 2;
							break;
						}
						goto IL_023b;
					case 2:
						list3 = list2;
						comparison2 = (<>c.<>9__12_0 = (MainSystemMenuDate x1, MainSystemMenuDate x2) => x1.Sequence.CompareTo(x2.Sequence));
						goto IL_023b;
					case 1:
						{
							list2.Sort(comparison);
							List<MainSystemMenuDate>.Enumerator enumerator2 = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator2.MoveNext())
											{
												num = 0;
												continue;
											}
											return;
										}
										break;
									}
									MainSystemMenuDate current2 = enumerator2.Current;
									_allData.Add(new YIUI_Item_BtnCollectElementData
									{
										SystemType = current2.ESystemType,
										Name = current2.Name,
										Icon = current2.Icon,
										Seq = current2.Sequence,
										ClickAction = OnSystemItemClick
									});
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						IL_023b:
						comparison = comparison2;
						list2 = list3;
						num = 1;
						break;
					}
				}
			}
			}
		}

		private void OnSystemItemClick(ESystemType eSystemType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((ETTask)(((BaseView)(this)).CloseAsync((((byte)(1))) != 0))).Coroutine();
					num = ((eSystemType != (ESystemType)8) ? 3 : 1);
					break;
				case 3:
					if (eSystemType == (ESystemType)(12))
					{
						num = 2;
						break;
					}
					return;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AchievementPanel>((EWindowOpenOption)(0)))).Coroutine();
					return;
				case 2:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<BagPanel, int>((0), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		public void u_UILoopScrollItem_BtnCollectItemRenderer(int index, YIUI_Item_BtnCollectElementData data, Item_BtnCollect element, bool select)
		{
			((Item_BtnCollect)(element)).UpdateData((YIUI_Item_BtnCollectElementData)(data), ((select ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
