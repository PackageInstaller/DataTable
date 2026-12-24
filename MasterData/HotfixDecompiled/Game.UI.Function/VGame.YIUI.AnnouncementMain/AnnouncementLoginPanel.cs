namespace VGame.YIUI.AnnouncementMain
{
	[PanelEvent]
	public sealed class AnnouncementLoginPanel : AnnouncementLoginPanelBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<NoticeItemRenderer>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass17_0 <>4__this;

				public Btn_Tap tap;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass17_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((AnnouncementLoginPanel)(obj.<>4__this)).OnTabClickEvent((obj.capturedIndex), (NoticeData)(obj.capturedData), (Btn_Tap)(tap)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00a9;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a9;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00a9:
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

			public AnnouncementLoginPanel <>4__this;

			public int capturedIndex;

			public NoticeData capturedData;

			[AsyncStateMachine(typeof(<<NoticeItemRenderer>b__0>d))]
			internal unsafe ETTask <NoticeItemRenderer>b__0(Btn_Tap tap)
			{
				<<NoticeItemRenderer>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.tap = tap;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AnnouncementLoginPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				AnnouncementLoginPanel announcementLoginPanel = <>4__this;
				bool flag;
				try
				{
					int num = 0;
					NoticeSDKModule noticeSDKModule = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							((NoticeSDKModule)(noticeSDKModule)).LoadCommonNotice();
							goto IL_0040;
						default:
							noticeSDKModule = ((AnnouncementLoginPanel)(announcementLoginPanel)).EnsureNoticeModule();
							if (noticeSDKModule != null)
							{
								num = 2;
								continue;
							}
							goto IL_0040;
						case 1:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0040:
							num = 1;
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
		private struct <OnTabClickEvent>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AnnouncementLoginPanel <>4__this;

			public Btn_Tap tap;

			public int index;

			public NoticeData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AnnouncementLoginPanel announcementLoginPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ee;
						case 4:
							announcementLoginPanel._selectedTap = tap;
							((Btn_Tap)(announcementLoginPanel._selectedTap)).UpdateSelectState((((byte)(1))) != 0);
							announcementLoginPanel._selectedIndex = index;
							((AnnouncementLoginPanel)(announcementLoginPanel)).ShowNoticeDetail((NoticeData)(data));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01ee;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30012), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							if (announcementLoginPanel._selectedTap != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_01e2;
						case 2:
							if (announcementLoginPanel._selectedTap != tap)
							{
								num2 = 5;
								continue;
							}
							goto IL_01e2;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((Btn_Tap)(announcementLoginPanel._selectedTap)).UpdateSelectState((((byte)(0))) != 0);
							goto IL_01e2;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ee:
							num2 = 0;
							continue;
							IL_01e2:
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

		private NoticeSDKModule _noticeModule;

		private YIUILoopScroll<NoticeData, Btn_Tap> _noticeItemScroll;

		private readonly List<NoticeData> _preLoginNoticeData = new List<NoticeData>();

		private int _selectedIndex = -1;

		private Btn_Tap _selectedTap;

		private const int Play_ui_login_common_tab_switch = 30012;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((AnnouncementLoginPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Btn_Tap.prefab");
		}

		protected override void Initialize()
		{
			((AnnouncementLoginPanel)(this)).InitNoticeItemScroll();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_LoadNoticeFinish>((System.Action)(new System.Action(OnLoadNoticeData)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Animator)(((AnnouncementLoginPanelBase)(this)).u_ComAnnouncementLoginPanelAnimator)).Play((string)("show"));
		}

		protected override void OnDisable()
		{
			((Animator)(((AnnouncementLoginPanelBase)(this)).u_ComAnnouncementLoginPanelAnimator)).Play((string)("hide"));
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent<Evt_LoadNoticeFinish>((System.Action)(new System.Action(OnLoadNoticeData)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventU_closPanelAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CloseTopPanelInPanelStackAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}

		private void OnLoadNoticeData()
		{
			((AnnouncementLoginPanel)(this)).RefreshNoticeList();
		}

		private void InitNoticeItemScroll()
		{
			_noticeItemScroll = new YIUILoopScroll<NoticeData, Btn_Tap>(((AnnouncementLoginPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, NoticeItemRenderer);
		}

		private void RefreshNoticeList()
		{
			int num = 1;
			YIUILoopScroll<NoticeData, Btn_Tap> yIUILoopScroll = default;
			List<NoticeData> list = default;
			NoticeSDKModule noticeSDKModule = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					((YIUILoopScroll<NoticeData, Btn_Tap>)(yIUILoopScroll)).SetDataRefresh((IList<NoticeData>)(_preLoginNoticeData));
					goto case 10;
				case 3:
				{
					YIUILoopScroll<NoticeData, Btn_Tap> noticeItemScroll = _noticeItemScroll;
					if (noticeItemScroll == null)
					{
						yIUILoopScroll = noticeItemScroll;
						num = 10;
					}
					else
					{
						yIUILoopScroll = noticeItemScroll;
						num = 11;
					}
					break;
				}
				case 0:
					_selectedIndex = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0191;
				case 5:
					_preLoginNoticeData.AddRange(list);
					goto IL_0049;
				case 9:
					if (_selectedIndex < 0)
					{
						num = 0;
						break;
					}
					goto IL_0191;
				case 7:
					list = ((NoticeSDKModule)(noticeSDKModule)).GetPreLoginNotices();
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_0049;
				case 8:
					_selectedIndex = -1;
					((AnnouncementLoginPanel)(this)).ShowNoticeDetail((NoticeData)(null));
					return;
				default:
					noticeSDKModule = ((AnnouncementLoginPanel)(this)).EnsureNoticeModule();
					_preLoginNoticeData.Clear();
					if (noticeSDKModule != null)
					{
						num = 7;
						break;
					}
					goto IL_0049;
				case 6:
					((AnnouncementLoginPanel)(this)).UpdateEmptyState((((_preLoginNoticeData.Count > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					num = ((_preLoginNoticeData.Count != 0) ? 9 : 8);
					break;
				case 4:
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 10:
					num = 6;
					break;
				case 2:
					{
						int num2 = (_selectedIndex = Mathf.Clamp((_selectedIndex), (0), (_preLoginNoticeData.Count - (1))));
						((YIUILoopScroll<NoticeData, Btn_Tap>)(_noticeItemScroll)).ScrollToCellImmediately((num2));
						((AnnouncementLoginPanel)(this)).ShowNoticeDetail((NoticeData)(_preLoginNoticeData[num2]));
						return;
					}
					IL_0049:
					num = 3;
					break;
					IL_0191:
					num = 2;
					break;
				}
			}
		}

		private void NoticeItemRenderer(int index, NoticeData data, Btn_Tap item, bool select)
		{
			int num = 6;
			Btn_Tap btn_Tap3 = default;
			Btn_Tap btn_Tap5 = default;
			object obj5 = default;
			object obj6 = default;
			Btn_Tap btn_Tap6 = default;
			Btn_Tap btn_Tap2 = default;
			Btn_Tap btn_Tap8 = default;
			Btn_Tap btn_Tap10 = default;
			object obj9 = default;
			object obj3 = default;
			<>c__DisplayClass17_0 obj = default;
			bool flag = default;
			while (true)
			{
				Btn_Tap btn_Tap9;
				object obj8;
				Btn_Tap btn_Tap4;
				object obj4;
				Btn_Tap btn_Tap;
				object obj2;
				Btn_Tap btn_Tap7;
				object obj7;
				switch (num)
				{
				case 2:
					btn_Tap9 = btn_Tap3;
					obj8 = null;
					goto IL_016e;
				case 3:
					_selectedTap = item;
					return;
				case 5:
					btn_Tap4 = btn_Tap5;
					obj4 = obj5;
					if (obj4 == null)
					{
						obj6 = obj4;
						btn_Tap6 = btn_Tap4;
						num = 7;
						break;
					}
					goto IL_018c;
				case 1:
					btn_Tap = btn_Tap2;
					obj2 = string.Empty;
					goto IL_01d3;
				case 8:
					btn_Tap7 = btn_Tap8;
					obj7 = ((NoticeData)(data)).Title;
					goto IL_01b5;
				case 0:
					btn_Tap9 = btn_Tap3;
					obj8 = ((NoticeData)(data)).Title;
					goto IL_016e;
				case 9:
					btn_Tap = btn_Tap10;
					obj2 = obj9;
					if (obj2 == null)
					{
						obj3 = obj2;
						btn_Tap2 = btn_Tap;
						num = 1;
						break;
					}
					goto IL_01d3;
				case 7:
					btn_Tap4 = btn_Tap6;
					obj4 = string.Empty;
					goto IL_018c;
				case 11:
					((Btn_Tap)(btn_Tap6)).SetData((string)(obj6), (Func<Btn_Tap, ETTask>)(new Func<Btn_Tap, ETTask>(obj.<NoticeItemRenderer>b__0)));
					if (data == null)
					{
						btn_Tap8 = item;
						num = 4;
					}
					else
					{
						btn_Tap8 = item;
						num = 8;
					}
					break;
				case 12:
					((Btn_Tap)(btn_Tap2)).UpdateItem((string)(obj3), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					btn_Tap7 = btn_Tap8;
					obj7 = null;
					goto IL_01b5;
				case 10:
					obj.capturedIndex = index;
					obj.capturedData = data;
					flag = obj.capturedIndex == _selectedIndex;
					if (data == null)
					{
						btn_Tap3 = item;
						num = 2;
					}
					else
					{
						btn_Tap3 = item;
						num = 0;
					}
					break;
				default:
					{
						obj = new <>c__DisplayClass17_0();
						obj.<>4__this = this;
						if (item == null)
						{
							return;
						}
						num = 10;
						break;
					}
					IL_01d3:
					obj3 = obj2;
					btn_Tap2 = btn_Tap;
					num = 12;
					break;
					IL_016e:
					obj5 = obj8;
					btn_Tap5 = btn_Tap9;
					num = 5;
					break;
					IL_018c:
					obj6 = obj4;
					btn_Tap6 = btn_Tap4;
					num = 11;
					break;
					IL_01b5:
					obj9 = obj7;
					btn_Tap10 = btn_Tap7;
					num = 9;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnTabClickEvent>d__18))]
		private unsafe ETTask OnTabClickEvent(int index, NoticeData data, Btn_Tap tap)
		{
			<OnTabClickEvent>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.data = data;
			obj.tap = tap;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowNoticeDetail(NoticeData data)
		{
			int num = ((data == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(((AnnouncementLoginPanelBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 2:
					if (!string.IsNullOrEmpty(((NoticeData)(data)).Content))
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((AnnouncementLoginPanelBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(((NoticeData)(data)).Content);
					return;
				}
				num = 0;
			}
		}

		private void UpdateEmptyState(bool hasNotice)
		{
			int num = 1;
			RectTransform rectTransform3 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((GameObject)(((UnityEngine.Component)(rectTransform3)).gameObject)).Active(((hasNotice ? ((byte)1) : ((byte)0))) != 0);
					goto case 4;
				case 4:
					num = 3;
					break;
				case 0:
					return;
				case 3:
				{
					RectTransform rectTransform4 = ((AnnouncementLoginPanelBase)(this)).u_ComPanel_EmptyRectTransform;
					if ((object)rectTransform4 == null)
					{
						rectTransform = rectTransform4;
						num = 0;
					}
					else
					{
						rectTransform = rectTransform4;
						num = 2;
					}
					break;
				}
				default:
				{
					RectTransform rectTransform2 = ((AnnouncementLoginPanelBase)(this)).u_ComPanel_AnnouncementRectTransform;
					if ((object)rectTransform2 == null)
					{
						rectTransform3 = rectTransform2;
						num = 4;
					}
					else
					{
						rectTransform3 = rectTransform2;
						num = 5;
					}
					break;
				}
				case 2:
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).Active(((((hasNotice ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		private NoticeSDKModule EnsureNoticeModule()
		{
						goto __obf_state_1088_default;
			__obf_state_1088_default:
				if (_noticeModule == null)
				{
					goto __obf_state_1088_1;
				}
				goto IL_002c;
			__obf_state_1088_1:
				_noticeModule = ((SDKManager)(SDKManager.Instance)).GetModule<NoticeSDKModule>();
				goto IL_002c;
			__obf_state_1088_2:
				{
					return _noticeModule;
				}
			IL_002c:
				goto __obf_state_1088_2;


		}
	}
}
