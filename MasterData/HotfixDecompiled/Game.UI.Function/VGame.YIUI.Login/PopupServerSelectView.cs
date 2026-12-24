namespace VGame.YIUI.Login
{
	public sealed class PopupServerSelectView : PopupServerSelectViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PopupServerSelectView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopupServerSelectView popupServerSelectView = <>4__this;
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
							goto IL_0086;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((PopupServerSelectView)(popupServerSelectView)).ShowServerScroll();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0086:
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

		private YIUILoopScroll<ServerItemInfo, ServerListItem> _serverScroll;

		private List<ServerItemInfo> _allServerList;

		private List<ServerItemInfo> _serverList;

		private int _selectedIndex;

		private ServerFilterType _currentFilter;

		protected override void Initialize()
		{
			((PopupServerSelectView)(this)).InitServerScroll();
			((Animator)(((PopupServerSelectViewBase)(this)).u_ComPopupServerSelectViewAnimator)).Play((string)("show"));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__1))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCancelAction()
		{
			((Animator)(((PopupServerSelectViewBase)(this)).u_ComPopupServerSelectViewAnimator)).Play((string)("hide"));
			((BaseView)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventASelectAllServerAction()
		{
			((PopupServerSelectView)(this)).SetServerFilter((ServerFilterType)(0));
		}

		protected override void OnEventASelectDevServerAction()
		{
			((PopupServerSelectView)(this)).SetServerFilter((ServerFilterType)(1));
		}

		protected override void OnEventASelectIDCServerAction()
		{
			((PopupServerSelectView)(this)).SetServerFilter((ServerFilterType)(2));
		}

		protected override void OnEventASelectSelfServerAction()
		{
			((PopupServerSelectView)(this)).SetServerFilter((ServerFilterType)(3));
		}

		private void InitServerScroll()
		{
			_serverScroll = new YIUILoopScroll<ServerItemInfo, ServerListItem>(((PopupServerSelectViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ListItemRenderer);
			((YIUILoopScroll<ServerItemInfo, ServerListItem>)(_serverScroll)).SetOnClickInfo((string)("u_EventSelectServer"), (YIUILoopScroll<ServerItemInfo, ServerListItem>.OnClickItemEvent)(new YIUILoopScroll<ServerItemInfo, ServerListItem>.OnClickItemEvent(ListItemClick)));
		}

		private void ShowServerScroll()
		{
			YIUI_LoginComponent yIUI_LoginComponent = default;
						goto __obf_state_553_default;
			__obf_state_553_0:
				_allServerList.AddRange(yIUI_LoginComponent.RemoteServerList);
				goto IL_006d;
			__obf_state_553_default:
				_allServerList = new List<ServerItemInfo>();
				yIUI_LoginComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
				if (yIUI_LoginComponent.RemoteServerList != null)
				{
					goto __obf_state_553_3;
				}
				goto IL_0075;
			__obf_state_553_2:
				((YIUI_LoginComponent)(yIUI_LoginComponent)).GetVisibleServerList((List<ServerItemInfo>)(_allServerList));
				goto IL_006d;
			__obf_state_553_3:
				if (yIUI_LoginComponent.RemoteServerList.Count > 0)
				{
					goto __obf_state_553_0;
				}
				goto IL_0075;
			__obf_state_553_4:
				{
					((PopupServerSelectView)(this)).UpdateSerTypeStates();
					((PopupServerSelectView)(this)).SetServerFilter((ServerFilterType)(0));
					return;
				}
			IL_006d:
				goto __obf_state_553_4;
			IL_0075:
				goto __obf_state_553_2;


		}

		private void SetServerFilter(ServerFilterType filterType)
		{
			_currentFilter = filterType;
			((PopupServerSelectView)(this)).UpdateFilterButtonStates();
			((PopupServerSelectView)(this)).RefreshFilteredServerList();
		}

		private void UpdateFilterButtonStates()
		{
			int num = 10;
			UIStateBinder uIStateBinder8 = default;
			UIStateBinder uIStateBinder6 = default;
			UIStateBinder uIStateBinder11 = default;
			UIStateBinder uIStateBinder14 = default;
			int num8 = default;
			UIStateBinder uIStateBinder4 = default;
			UIStateBinder uIStateBinder12 = default;
			int num7 = default;
			UIStateBinder uIStateBinder2 = default;
			int num3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder7;
				int num4;
				UIStateBinder uIStateBinder16;
				int num9;
				UIStateBinder uIStateBinder10;
				int num6;
				UIStateBinder uIStateBinder9;
				int num5;
				switch (num)
				{
				case 8:
					uIStateBinder7 = uIStateBinder8;
					num4 = 0;
					goto IL_01c9;
				case 11:
					uIStateBinder16 = uIStateBinder6;
					num9 = 0;
					goto IL_01a2;
				case 0:
					uIStateBinder7 = uIStateBinder8;
					num4 = 1;
					goto IL_01c9;
				default:
				{
					UIStateBinder uIStateBinder5 = ((PopupServerSelectViewBase)(this)).u_ComSever_selectAll;
					if (_currentFilter != ServerFilterType.All)
					{
						uIStateBinder6 = uIStateBinder5;
						num = 11;
					}
					else
					{
						uIStateBinder6 = uIStateBinder5;
						num = 2;
					}
					break;
				}
				case 7:
					uIStateBinder10 = uIStateBinder11;
					num6 = 1;
					goto IL_01f2;
				case 2:
					uIStateBinder16 = uIStateBinder6;
					num9 = 1;
					goto IL_01a2;
				case 12:
				{
					((UIStateBinder)(uIStateBinder14)).ApplyState((num8));
					UIStateBinder uIStateBinder15 = ((PopupServerSelectViewBase)(this)).u_ComSever_selectDev;
					if (_currentFilter != (ServerFilterType)(1))
					{
						uIStateBinder8 = uIStateBinder15;
						num = 8;
					}
					else
					{
						uIStateBinder8 = uIStateBinder15;
						num = 0;
					}
					break;
				}
				case 1:
					uIStateBinder9 = uIStateBinder4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021b;
				case 6:
				{
					((UIStateBinder)(uIStateBinder12)).ApplyState((num7));
					UIStateBinder uIStateBinder13 = ((PopupServerSelectViewBase)(this)).u_ComSever_selectIDC;
					if (_currentFilter != (ServerFilterType)2)
					{
						uIStateBinder11 = uIStateBinder13;
						num = 3;
					}
					else
					{
						uIStateBinder11 = uIStateBinder13;
						num = 7;
					}
					break;
				}
				case 3:
					uIStateBinder10 = uIStateBinder11;
					num6 = 0;
					goto IL_01f2;
				case 9:
					uIStateBinder9 = uIStateBinder4;
					num5 = 1;
					goto IL_021b;
				case 5:
				{
					((UIStateBinder)(uIStateBinder2)).ApplyState((num3));
					UIStateBinder uIStateBinder3 = ((PopupServerSelectViewBase)(this)).u_ComSever_selectSelf;
					if (_currentFilter != (ServerFilterType)3)
					{
						uIStateBinder4 = uIStateBinder3;
						num = 1;
					}
					else
					{
						uIStateBinder4 = uIStateBinder3;
						num = 9;
					}
					break;
				}
				case 4:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_01c9:
					num7 = num4;
					uIStateBinder12 = uIStateBinder7;
					num = 6;
					break;
					IL_021b:
					num2 = num5;
					uIStateBinder = uIStateBinder9;
					num = 4;
					break;
					IL_01a2:
					num8 = num9;
					uIStateBinder14 = uIStateBinder16;
					num = 12;
					break;
					IL_01f2:
					num3 = num6;
					uIStateBinder2 = uIStateBinder10;
					num = 5;
					break;
				}
			}
		}

		private void UpdateSerTypeStates()
		{
			int num = 1;
			bool flag4 = default;
			bool flag = default;
			bool flag3 = default;
			bool flag2 = default;
			ServerItemInfo current = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag4 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					if (!YIUI_LoginComponentSystem.ShouldUseDir())
					{
						goto IL_006b;
					}
					break;
				case 0:
				{
					List<ServerItemInfo>.Enumerator enumerator = _allServerList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c8:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 0:
									flag2 = (byte)(1) != 0;
									break;
								case 1:
									flag3 = (byte)(1) != 0;
									break;
								case 5:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0093;
									}
									num = 2;
									continue;
								default:
									current = enumerator.Current;
									if (current.ZoneType != EServerEnvType.Dev)
									{
										num = 3;
										continue;
									}
									if (!flag)
									{
										num = 6;
										continue;
									}
									break;
								case 3:
									if (current.ZoneType != (EServerEnvType)(1))
									{
										num = 4;
										continue;
									}
									if (!flag3)
									{
										num = 1;
										continue;
									}
									break;
								case 4:
									if (current.ZoneType == (EServerEnvType)2 && !flag2)
									{
										num = 0;
										continue;
									}
									break;
								case 6:
									flag = (byte)(1) != 0;
									break;
								}
								goto IL_00c8;
								continue;
								end_IL_0093:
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
				}
				break;
				IL_006b:
				num = 0;
			}
			switch (0)
			{
			}
			((GameObject)(((UnityEngine.Component)(((PopupServerSelectViewBase)(this)).u_ComBtn_totalButton)).gameObject)).SetActive(((flag4 ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((PopupServerSelectViewBase)(this)).u_ComBtn_devButton)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((PopupServerSelectViewBase)(this)).u_ComBtn_IDCButton)).gameObject)).SetActive(((flag3 ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((PopupServerSelectViewBase)(this)).u_ComBtn_selfButton)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RefreshFilteredServerList()
		{
			switch (0)
			{
			}
			_serverList = new List<ServerItemInfo>();
			List<ServerItemInfo>.Enumerator enumerator = _allServerList.GetEnumerator();
			try
			{
				ServerItemInfo current = default;
				while (true)
				{
					IL_0114:
					int num = 6;
					while (true)
					{
						switch (num)
						{
						case 6:
							if (!enumerator.MoveNext())
							{
								goto end_IL_003c;
							}
							num = 11;
							continue;
						case 9:
							if (_currentFilter == (ServerFilterType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 8;
								continue;
							}
							goto IL_0171;
						case 0:
							if (current.ZoneType == (EServerEnvType)2)
							{
								num = 5;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							num = ((_currentFilter == ServerFilterType.All) ? 2 : 9);
							continue;
						case 5:
							_serverList.Add(current);
							break;
						case 7:
							if (_currentFilter == (ServerFilterType)3)
							{
								num = 0;
								continue;
							}
							break;
						case 2:
							_serverList.Add(current);
							break;
						case 1:
							if (_currentFilter == (ServerFilterType)2)
							{
								num = 3;
								continue;
							}
							goto IL_0130;
						case 10:
							_serverList.Add(current);
							break;
						case 4:
							_serverList.Add(current);
							break;
						case 3:
							if (current.ZoneType == (EServerEnvType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 10;
								continue;
							}
							goto IL_0130;
						case 8:
							{
								if (current.ZoneType == EServerEnvType.Dev)
								{
									num = 4;
									continue;
								}
								goto IL_0171;
							}
							IL_0130:
							num = 7;
							continue;
							IL_0171:
							num = 1;
							continue;
						}
						goto IL_0114;
						continue;
						end_IL_003c:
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
			((YIUILoopScroll<ServerItemInfo, ServerListItem>)(_serverScroll)).SetDataRefresh((IList<ServerItemInfo>)(_serverList));
		}

		private void ListItemRenderer(int index, ServerItemInfo info, ServerListItem item, bool select)
		{
			((ServerListItem)(item)).UpdateItem((ServerItemInfo)(info), ((select ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ListItemClick(int index, ServerItemInfo info, ServerListItem item, bool select)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PopupServerSelectView)(this)).OnSelectionChanged((index), (ServerItemInfo)(info));
					return;
				}
				((ServerListItem)(item)).UpdateSelectState(((select ? ((byte)1) : ((byte)0))) != 0);
				if (select)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnSelectionChanged(int index, ServerItemInfo info)
		{
			int num = 9;
			Scene scene2 = default;
			LocalStorageComponent localStorageComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
				{
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 4;
					}
					else
					{
						scene2 = scene;
						num = 0;
					}
					break;
				}
				case 8:
					localStorageComponent = (LocalStorageComponent)obj;
					if (localStorageComponent != null)
					{
						num = 10;
						break;
					}
					goto IL_003d;
				case 10:
					((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)("ServerID"), (info.ServerID), (string)("ServerID"));
					((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)("ZoneID"), (info.ZoneID), (string)("ZoneID"));
					((LocalStorageComponent)(localStorageComponent)).SetLongGlobalPref((string)("GID"), (0), (string)("GID"));
					goto IL_003d;
				case 1:
					if (info.ZoneID == 0)
					{
						goto IL_0102;
					}
					num = 2;
					break;
				case 0:
					obj2 = ((Entity)(scene2)).LocalStorageComp();
					goto IL_01ad;
				case 3:
					if (string.IsNullOrEmpty(info.ServerUrl))
					{
						goto IL_0102;
					}
					goto IL_0166;
				default:
					_selectedIndex = index;
					if (info != null)
					{
						num = 7;
						break;
					}
					goto IL_0102;
				case 4:
					obj2 = null;
					goto IL_01ad;
				case 6:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((109127213));
					UIHelper.ShowTips((string)("选中的服务器数据非法"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					if (!YIUI_LoginComponentSystem.ShouldUseDir())
					{
						num = 3;
						break;
					}
					goto IL_0166;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_LoginServerChanged
						{
							SelectedInfo = info
						}));
						((BaseView)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
						return;
					}
					IL_0166:
					num = 1;
					break;
					IL_01ad:
					obj = obj2;
					num = 8;
					break;
					IL_0102:
					num = 6;
					break;
					IL_003d:
					num = 5;
					break;
				}
			}
		}
	}
}
