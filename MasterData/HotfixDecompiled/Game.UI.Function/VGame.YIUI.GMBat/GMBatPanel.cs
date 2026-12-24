namespace VGame.YIUI.GMBat
{
	[PanelEvent]
	public sealed class GMBatPanel : GMBatPanelBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass24_0
		{
			public GMBatGroupData g;

			internal bool <OnDeleteGroup>b__0(GMBatGroupData x)
			{
				return ((x != null) ? 0 : 1) switch
				{
					1 => (byte)(0) != 0, 
					_ => x.Id == g.Id, 
				};
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecuteGroupAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GMBatGroupData g;

			public GMBatPanel <>4__this;

			private int <total>5__2;

			private int <i>5__3;

			private int <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GMBatPanel gMBatPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 8);
					int num3 = default;
					ETTask<int> eTTask = default;
					string text2 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
						{
							int num6 = <i>5__3;
							<i>5__3 = num6 + (1);
							goto IL_017f;
						}
						case 2:
							num2 = ((<i>5__3 >= g.Cmds.Count) ? 3 : 4);
							continue;
						default:
							<total>5__2 = g.Cmds.Count;
							num3 = 0;
							<i>5__3 = 0;
							goto IL_017f;
						case 1:
							<>7__wrap3 = num3;
							eTTask = ((ETTask<int>)(((GMBatPanel)(gMBatPanel)).SendCmdAsync((string)(text2)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0127;
						case 0:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap3 + num6;
							goto IL_01ea;
						}
						case 8:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0127;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							text2 = g.Cmds[<i>5__3];
							if (!string.IsNullOrEmpty(text2))
							{
								num2 = 1;
								continue;
							}
							goto IL_01ea;
						case 3:
							{
								string text = ZString.Format((string)("批处理 {0} 执行完成：{1}/{2} 成功"), (g.Id), (num3), (<total>5__2));
								int num4 = 0;
								int num5 = 0;
								TraceRt.ViewEnter((ExprUtility.Xor((644122521), (880021119))));
								UIHelper.ShowTips((string)(text), (TipsMode)(num4), (num5));
								TraceRt.ViewExit();
								break;
							}
							IL_01ea:
							num2 = 5;
							continue;
							IL_017f:
							num2 = 2;
							continue;
							IL_0127:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GMBatPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GMBatPanel gMBatPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((GMBatPanel)(gMBatPanel)).ReloadFromFile();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00df:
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
		private struct <SendCmdAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<int> <>t__builder;

			public string cmd;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				int num3;
				try
				{
					if (num == 0)
					{
						goto IL_00d7;
					}
					int num2 = 3;
					Scene clientScene = default;
					NetworkComponent networkComponent = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 0:
							Log.Warning((string)(ZString.Concat((string)("[GMBat] NetworkComponent 不存在，跳过: "), (string)(cmd))));
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto end_IL_002d;
						case 2:
							obj = ((Entity)(clientScene)).GetComponent<NetworkComponent>();
							goto IL_00c8;
						case 1:
							networkComponent = (NetworkComponent)obj2;
							if (networkComponent == null)
							{
								num2 = 0;
								continue;
							}
							break;
						default:
							{
								clientScene = YIUIComponent.ClientScene;
								if (clientScene == null)
								{
									obj = null;
									goto IL_00c8;
								}
								num2 = 2;
								continue;
							}
							IL_00c8:
							obj2 = obj;
							num2 = 1;
							continue;
						}
						goto IL_00d7;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00d7:
					try
					{
						num2 = ((num != 0) ? 8 : 0);
						NetworkResult<ZoneGmCmdResp> networkResult = default;
						ETTask<NetworkResult<ZoneGmCmdResp>> eTTask = default;
						int num4 = default;
						string text = default;
						IResp resp = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								networkResult = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).GetResult();
								num2 = (((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 5 : 6);
								continue;
							case 0:
								eTTask = (ETTask<NetworkResult<ZoneGmCmdResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01b4;
							case 6:
								num4 = ExprUtility.Multiply((-1691519837), (0));
								text = string.Empty;
								resp = ((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data;
								if (resp != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_02a3;
							case 7:
								num4 = ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode;
								text = ((RetInfo)(((IResp)(resp)).RetInfo)).RetMsg;
								goto IL_02a3;
							case 5:
								num3 = 1;
								break;
							case 4:
								if (((IResp)(resp)).RetInfo != null)
								{
									num2 = 7;
									continue;
								}
								goto IL_02a3;
							default:
							{
								ZoneGmCmdReq zoneGmCmdReq = new ZoneGmCmdReq();
								((ZoneGmCmdReq)(zoneGmCmdReq)).LuaString = (string)(cmd);
								ZoneGmCmdReq zoneGmCmdReq2 = zoneGmCmdReq;
								eTTask = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneGmCmdResp>(((uint)ExprUtility.Add((-625355282), (676739607))), (IMsg)(zoneGmCmdReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_01b4;
							}
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									Log.Warning((string)(ZString.Format((string)("[GMBat] 服务端拒绝: {0} (RetCode={1}, RetMsg={2})"), (string)(cmd), (num4), (string)(text))));
									num3 = 0;
									break;
								}
								IL_01b4:
								num2 = 3;
								continue;
								IL_02a3:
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
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("[GMBat] 命令下发异常: {0}\n{1}"), (string)(cmd), (Exception)(ex2))));
							num3 = ExprUtility.Multiply((-1691519837), (0));
							break;
						}
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((num3));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private YIUILoopScroll<GMBatGroupData, GMBatItem> _loopScroll;

		private List<GMBatGroupData> _allGroups = new List<GMBatGroupData>();

		private List<GMBatGroupData> _visibleGroups = new List<GMBatGroupData>();

		private string _filter = string.Empty;

		private static string _lastFilter = string.Empty;

		protected override void Initialize()
		{
			int num = 2;
			object filter = default;
			GMBatPanel gMBatPanel = default;
			while (true)
			{
				GMBatPanel gMBatPanel2;
				string text;
				switch (num)
				{
				default:
					_loopScroll = new YIUILoopScroll<GMBatGroupData, GMBatItem>(((GMBatPanelBase)(this)).u_ComLoopScrollVertical_Items, ItemRenderer);
					gMBatPanel2 = this;
					text = _lastFilter;
					if (text == null)
					{
						filter = text;
						gMBatPanel = gMBatPanel2;
						num = 1;
						break;
					}
					goto IL_00f7;
				case 4:
					((TMP_InputField)(((GMBatPanelBase)(this)).u_ComInput_Search)).SetTextWithoutNotify((string)(_filter));
					((UnityEvent<string>)(((TMP_InputField)(((GMBatPanelBase)(this)).u_ComInput_Search)).onValueChanged)).AddListener((UnityAction<string>)(new UnityAction<string>(OnSearchChanged)));
					goto IL_00b1;
				case 1:
					gMBatPanel2 = gMBatPanel;
					text = string.Empty;
					goto IL_00f7;
				case 0:
					gMBatPanel._filter = (string)filter;
					if ((UnityEngine.Object)(((GMBatPanelBase)(this)).u_ComInput_Search) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00b1;
				case 3:
					{
						((GMBatPanel)(this)).CreateBlankCatcher();
						return;
					}
					IL_00f7:
					filter = text;
					gMBatPanel = gMBatPanel2;
					num = 0;
					break;
					IL_00b1:
					num = 3;
					break;
				}
			}
		}

		private void CreateBlankCatcher()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					System.Type[] array = new System.Type[3];
					array[ExprUtility.Multiply((-1691519837), (0))] = typeof(RectTransform);
					array[1] = typeof(Image);
					array[2] = typeof(Button);
					GameObject gameObject = new GameObject("BlankCatcher", array);
					RectTransform rectTransform = ((GameObject)(gameObject)).GetComponent<RectTransform>();
					((Transform)(rectTransform)).SetParent((Transform)(OwnerRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(rectTransform)).SetSiblingIndex((ExprUtility.Multiply((-1691519837), (0))));
					((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					Image image = ((GameObject)(gameObject)).GetComponent<Image>();
					((Graphic)(image)).color = (new Color(1913848805, 1913848805, 1913848805, 1913848805));
					((Graphic)(image)).raycastTarget = (((byte)(1))) != 0;
					Button button = ((GameObject)(gameObject)).GetComponent<Button>();
					((Selectable)(button)).transition = (Selectable.Transition)(0);
					((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).AddListener((UnityAction)(new UnityAction(Collapse)));
					return;
				}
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
				default:
					if (_loopScroll != null)
					{
						break;
					}
					return;
				case 0:
					((GMBatPanel)(this)).ReloadFromFile();
					return;
				}
				num = 0;
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEvent<string>)(((TMP_InputField)(((GMBatPanelBase)(this)).u_ComInput_Search)).onValueChanged)).RemoveListener((UnityAction<string>)(new UnityAction<string>(OnSearchChanged)));
					return;
				}
				if ((UnityEngine.Object)(((GMBatPanelBase)(this)).u_ComInput_Search) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReloadFromFile()
		{
			_allGroups = GMBatSharedFile.Load();
			((GMBatPanel)(this)).ApplyFilterAndSort();
		}

		public void ReloadPublic()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_loopScroll == null)
					{
						return;
					}
					break;
				case 0:
					((GMBatPanel)(this)).ReloadFromFile();
					return;
				}
				num = 0;
			}
		}

		public void Collapse()
		{
			int num = 0;
			object lastFilter = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					text = _filter;
					if (text == null)
					{
						lastFilter = text;
						num = 1;
						break;
					}
					goto IL_003f;
				case 1:
					text = string.Empty;
					goto IL_003f;
				case 2:
					{
						_lastFilter = (string)lastFilter;
						((BindableProperty<bool>)(((GMBatRecorder)(GMBatRecorder.Instance)).MiniButtonVisible)).SetValueAndForceNotify((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel((string)("GMBatPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
						return;
					}
					IL_003f:
					lastFilter = text;
					num = 2;
					break;
				}
			}
		}

		private void ApplyFilterAndSort()
		{
			switch (0)
			{
			}
			_visibleGroups.Clear();
			IReadOnlyList<int> pinIds = GMBatLocalPrefs.PinnedIds;
			List<GMBatGroupData> list = new List<GMBatGroupData>();
			List<GMBatGroupData> list2 = new List<GMBatGroupData>();
			List<GMBatGroupData>.Enumerator enumerator = _allGroups.GetEnumerator();
			try
			{
				GMBatGroupData current = default;
				while (true)
				{
					IL_0080:
					int num = 4;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (((GMBatPanel)(this)).MatchesFilter((GMBatGroupData)(current)))
							{
								num = 5;
								continue;
							}
							break;
						case 0:
							list2.Add(current);
							break;
						case 5:
							num = ((!GMBatLocalPrefs.IsPinned((current.Id))) ? 0 : 1);
							continue;
						case 1:
							list.Add(current);
							break;
						default:
							current = enumerator.Current;
							if (current != null)
							{
								num = 2;
								continue;
							}
							break;
						case 4:
							if (enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							goto end_IL_005f;
						}
						goto IL_0080;
						continue;
						end_IL_005f:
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
			list.Sort((GMBatGroupData a, GMBatGroupData b) =>
			{
				int num2 = GMBatPanel.IndexOf((IReadOnlyList<int>)(pinIds), (a.Id));
				int value = GMBatPanel.IndexOf((IReadOnlyList<int>)(pinIds), (b.Id));
				return num2.CompareTo(value);
			});
			_visibleGroups.AddRange(list);
			_visibleGroups.AddRange(list2);
			((YIUILoopScroll<GMBatGroupData, GMBatItem>)(_loopScroll)).SetDataRefresh((IList<GMBatGroupData>)(_visibleGroups));
		}

		private static int IndexOf(IReadOnlyList<int> list, int value)
		{
			int num = ((list == null) ? 3 : 0);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (list[num2] == value)
					{
						return num2;
					}
					num = 4;
					break;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0046;
				default:
					return 2147483647;
				case 5:
					num = ((num2 >= list.Count) ? 2 : 1);
					break;
				case 4:
					num2 += 1;
					goto IL_0046;
				case 2:
					{
						return ExprUtility.Multiply((1818923289), (1456587991));
					}
					IL_0046:
					num = 5;
					break;
				}
			}
		}

		private bool MatchesFilter(GMBatGroupData g)
		{
			int num = 2;
			string filter = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 1:
					if (g.Cmds != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					return (byte)(1) != 0;
				case 6:
					if (!string.IsNullOrEmpty(g.Name))
					{
						num = 8;
						continue;
					}
					goto IL_0077;
				case 0:
					return (byte)(1) != 0;
				default:
					num = ((!string.IsNullOrEmpty(_filter)) ? 3 : 7);
					continue;
				case 3:
					filter = _filter;
					num = ((!g.Id.ToString().Contains(filter)) ? 6 : 0);
					continue;
				case 8:
					if (g.Name.IndexOf(filter, (StringComparison)5) >= 0)
					{
						num = 5;
						continue;
					}
					goto IL_0077;
				case 4:
					{
						List<string>.Enumerator enumerator = g.Cmds.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01bf:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(1) != 0;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0140;
									default:
										current = enumerator.Current;
										if (!string.IsNullOrEmpty(current))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										if (current.IndexOf(filter, (StringComparison)5) >= ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_01bf;
									continue;
									end_IL_0140:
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
					IL_0077:
					num = 1;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}

		private void OnSearchChanged(string text)
		{
			int num = 0;
			GMBatPanel gMBatPanel = default;
			object filter = default;
			while (true)
			{
				GMBatPanel gMBatPanel2;
				string text2;
				switch (num)
				{
				case 1:
					gMBatPanel2 = gMBatPanel;
					text2 = string.Empty;
					goto IL_003d;
				default:
					gMBatPanel2 = this;
					text2 = text;
					if (text2 == null)
					{
						filter = text2;
						gMBatPanel = gMBatPanel2;
						num = 1;
						break;
					}
					goto IL_003d;
				case 2:
					{
						gMBatPanel._filter = (string)filter;
						_lastFilter = _filter;
						((GMBatPanel)(this)).ApplyFilterAndSort();
						return;
					}
					IL_003d:
					filter = text2;
					gMBatPanel = gMBatPanel2;
					num = 2;
					break;
				}
			}
		}

		private void ItemRenderer(int index, GMBatGroupData data, GMBatItem item, bool selected)
		{
			item.OnExecute = OnExecuteGroup;
			item.OnEdit = OnEditGroup;
			item.OnDelete = OnDeleteGroup;
			item.OnCopy = OnCopyGroup;
			item.OnPin = OnPinGroup;
			((GMBatItem)(item)).UpdateData((GMBatGroupData)(data));
		}

		private void OnExecuteGroup(GMBatGroupData g)
		{
			int num;
			if (g != null)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0091;
			IL_0091:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((91618205));
					UIHelper.ShowTips((string)("命令列表为空"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					if (g.Cmds.Count == 0)
					{
						break;
					}
					num = 1;
					continue;
				default:
					if (g.Cmds != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					((ETTask)(((GMBatPanel)(this)).ExecuteGroupAsync((GMBatGroupData)(g)))).Coroutine();
					return;
				}
				break;
			}
			goto IL_0091;
		}

		[AsyncStateMachine(typeof(<ExecuteGroupAsync>d__21))]
		private unsafe ETTask ExecuteGroupAsync(GMBatGroupData g)
		{
			<ExecuteGroupAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.g = g;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendCmdAsync>d__22))]
		private unsafe ETTask<int> SendCmdAsync(string cmd)
		{
			<SendCmdAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<int>.Create();
			obj.cmd = cmd;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEditGroup(GMBatGroupData g)
		{
			if (g != null)
			{
				switch (0)
				{
				}
				((GMBatPanel)(this)).OpenEditPanel((GMBatGroupData)(((GMBatGroupData)(g)).Clone()), (((byte)(0))) != 0);
			}
		}

		private void OnDeleteGroup(GMBatGroupData g)
		{
			int num = 0;
			<>c__DisplayClass24_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass24_0();
					obj.g = g;
					if (obj.g == null)
					{
						return;
					}
					break;
				case 1:
				{
					_allGroups.RemoveAll(obj.<OnDeleteGroup>b__0);
					GMBatLocalPrefs.Unpin((obj.g.Id));
					GMBatSharedFile.Save((List<GMBatGroupData>)(_allGroups));
					((GMBatPanel)(this)).ApplyFilterAndSort();
					string text = ZString.Format((string)("已删除 {0}"), (obj.g.Id));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((377781735));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		private void OnCopyGroup(GMBatGroupData g)
		{
			if (g != null)
			{
				switch (0)
				{
				}
				GMBatGroupData gMBatGroupData = ((GMBatGroupData)(g)).Clone();
				gMBatGroupData.Id = GMBatSharedFile.AllocateNewId((IEnumerable<GMBatGroupData>)(_allGroups));
				_allGroups.Add(gMBatGroupData);
				GMBatSharedFile.Save((List<GMBatGroupData>)(_allGroups));
				((GMBatPanel)(this)).ApplyFilterAndSort();
				string text = ZString.Format((string)("已复制为 {0}"), (gMBatGroupData.Id));
				int num = 0;
				int num2 = 0;
				TraceRt.ViewEnter((349216141));
				UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
				TraceRt.ViewExit();
			}
		}

		private void OnPinGroup(GMBatGroupData g)
		{
			if (g != null)
			{
				switch (0)
				{
				}
				GMBatLocalPrefs.Toggle((g.Id));
				((GMBatPanel)(this)).ApplyFilterAndSort();
			}
		}

		private void OpenEditPanel(GMBatGroupData draft, bool isNew)
		{
			((GMBatRecorder)(GMBatRecorder.Instance)).StartEdit((GMBatGroupData)(draft), ((isNew ? ((byte)1) : ((byte)0))) != 0);
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("GMBatEditPanel"), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventButton_AddAction()
		{
			GMBatGroupData gMBatGroupData = new GMBatGroupData
			{
				Id = GMBatSharedFile.AllocateNewId((IEnumerable<GMBatGroupData>)(_allGroups)),
				Name = string.Empty,
				Cmds = new List<string>()
			};
			((GMBatPanel)(this)).OpenEditPanel((GMBatGroupData)(gMBatGroupData), (((byte)(1))) != 0);
		}

		protected override void OnEventButton_CloseAction()
		{
			((BindableProperty<bool>)(((GMBatRecorder)(GMBatRecorder.Instance)).MiniButtonVisible)).SetValueAndForceNotify((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}
	}
}
