namespace VGame.YIUI.Phone
{
	public sealed class FriendView : FriendViewBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<FriendItemData, bool> <>9__4_0;

			public static Func<FriendItemData, bool> <>9__13_0;

			internal bool <OnAddOrChangeMsgProperty>b__4_0(FriendItemData f)
			{
				return (f.RedPoint ? 1 : 0) == 0;
			}

			internal bool <OnOpen>b__13_0(FriendItemData f)
			{
				return (f.RedPoint ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FriendView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FriendView friendView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					ETTask eTTask = default;
					Func<FriendItemData, bool> func2 = default;
					List<FriendItemData> list2 = default;
					while (true)
					{
						List<FriendItemData> list;
						Func<FriendItemData, bool> func;
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							((YIUI_PhoneComponent)(friendView.phoneComponent)).RefreshFriendListDerived();
							if (friendView.phoneComponent.FriendListChange)
							{
								num2 = 3;
								continue;
							}
							goto IL_0090;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0102;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0102;
						case 3:
							list = friendView.phoneComponent.friendItemDataList;
							func = <>c.<>9__13_0;
							if (func == null)
							{
								func2 = func;
								list2 = list;
								num2 = 6;
								continue;
							}
							goto IL_01b2;
						case 7:
							((IList<FriendItemData>)(list2)).OrderSelf((Func<FriendItemData, bool>)(func2), (((byte)(0))) != 0);
							goto IL_0090;
						case 6:
							list = list2;
							func = (<>c.<>9__13_0 = (FriendItemData f) => (f.RedPoint ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
							goto IL_01b2;
						case 1:
							{
								((YIUILoopScroll<FriendItemData, FriendViewItem>)(friendView._friendScroll)).SetDataRefresh((IList<FriendItemData>)(friendView.phoneComponent.friendItemDataList));
								((YIUILoopScroll<FriendItemData, FriendViewItem>)(friendView._friendScroll)).ScrollToCell((0), (1908845755), (1913848805), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollMode)(ExprUtility.Multiply((-1691519837), (0))), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollCurve)(ExprUtility.Multiply((-1691519837), (0))));
								flag = (byte)(1) != 0;
								break;
							}
							IL_01b2:
							func2 = func;
							list2 = list;
							num2 = 7;
							continue;
							IL_0090:
							num2 = 1;
							continue;
							IL_0102:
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

		private YIUILoopScroll<FriendItemData, FriendViewItem> _friendScroll;

		private YIUI_PhoneComponent phoneComponent;

		private int _selectedFriendItem;

		protected override void Initialize()
		{
			phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).NewMsgProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).MsgChangeProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
			((FriendView)(this)).InitTeamScroll();
		}

		private void OnAddOrChangeMsgProperty(ChatItemData chatItemData)
		{
			int num = 4;
			List<FriendItemData> list2 = default;
			Func<FriendItemData, bool> func2 = default;
			while (true)
			{
				List<FriendItemData> list;
				Func<FriendItemData, bool> func;
				switch (num)
				{
				case 2:
					if (phoneComponent.FriendListChange)
					{
						num = 6;
						continue;
					}
					return;
				case 0:
					if (!chatItemData.isSendOver)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					((IList<FriendItemData>)(list2)).OrderSelf((Func<FriendItemData, bool>)(func2), (((byte)(0))) != 0);
					((YIUILoopScroll<FriendItemData, FriendViewItem>)(_friendScroll)).SetDataRefresh((IList<FriendItemData>)(phoneComponent.friendItemDataList));
					return;
				case 6:
					list = phoneComponent.friendItemDataList;
					func = <>c.<>9__4_0;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						num = 5;
						continue;
					}
					break;
				case 3:
					if (chatItemData.ItemType != (ChatItemType)7)
					{
						num = 0;
						continue;
					}
					return;
				default:
					if (chatItemData.ItemType != (ChatItemType)6)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					list = list2;
					func = (<>c.<>9__4_0 = (FriendItemData f) => (f.RedPoint ? 1 : 0) == 0);
					break;
				}
				func2 = func;
				list2 = list;
				num = 1;
			}
		}

		private void InitTeamScroll()
		{
			_friendScroll = new YIUILoopScroll<FriendItemData, FriendViewItem>(((FriendViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ListItemRenderer);
			((YIUILoopScroll<FriendItemData, FriendViewItem>)(_friendScroll)).SetOnClickInfo((string)("u_EventSelect"), (YIUILoopScroll<FriendItemData, FriendViewItem>.OnClickItemEvent)(new YIUILoopScroll<FriendItemData, FriendViewItem>.OnClickItemEvent(ListItemClick)));
		}

		private void ListItemRenderer(int index, FriendItemData data, FriendViewItem item, bool select)
		{
			((FriendViewItem)(item)).UpdateData((FriendItemData)(data), ((select ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ListItemClick(int index, FriendItemData data, FriendViewItem item, bool select)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((FriendView)(this)).OnSelectionChanged((index), (FriendItemData)(data));
					return;
				}
				((FriendViewItem)(item)).UpdateSelectState(((select ? ((byte)1) : ((byte)0))) != 0);
				if (select)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnSelectionChanged(int index, FriendItemData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((YIUI_PhoneComponent)(phoneComponent)).SetIsRead((FriendItemData)(data));
					return;
				}
				((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value = (data.DirectoryId);
				Log.LogInfo((string)("OnSelectionChanged index={0} directoryID={1}"), (index), (data.DirectoryId));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CurDirectoryIdChange
				{
					CurDirectoryId = data.DirectoryId
				}));
				_selectedFriendItem = index;
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).ChangePhoneView((EPhonePanelViewEnum)(2));
				if (data.RedPoint)
				{
					num = 1;
					continue;
				}
				return;
			}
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
			((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value = (-1);
			Log.LogInfo((string)("OnDestroy CurDirectoryId={0}"), (((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).GetCurDirectoryId())).Value));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).NewMsgProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(phoneComponent)).MsgChangeProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
