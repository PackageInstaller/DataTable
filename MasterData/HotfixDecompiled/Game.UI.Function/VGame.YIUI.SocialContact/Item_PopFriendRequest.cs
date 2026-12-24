namespace VGame.YIUI.SocialContact
{
	public sealed class Item_PopFriendRequest : Item_PopFriendRequestBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AcceptFriendRequest>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneFriendListItem data;

			public Item_PopFriendRequest <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_PopFriendRequest item_PopFriendRequest = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 12);
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							int num5 = ExprUtility.Multiply((-1691519837), (0));
							int num6 = 0;
							TraceRt.ViewEnter((359502916));
							UIHelper.ShowTips((string)("您的好友数量已达上限，请前往好友管理"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013f;
						case 11:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ec;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							break;
						case 4:
						{
							int num7 = 0;
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((462743468));
							UIHelper.ShowTips((string)("操作失败，请稍后重试"), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							break;
						}
						case 5:
							eTTask = ((ETTask<bool>)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).AcceptFriend((((ZoneFriendListItem)(data)).Id)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_013f;
						case 3:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 2 : 4);
							continue;
						case 7:
							num2 = ((((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).FriendList.Count < 100) ? 5 : 0);
							continue;
						case 9:
							if (data == null)
							{
								break;
							}
							num2 = 13;
							continue;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 11);
							continue;
						case 2:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Xor((-144022550), (-365767605))));
							UIHelper.ShowTips((string)("已同意好友申请"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(((Item_PopFriendRequest)(item_PopFriendRequest)).RefreshRequestList())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01ec;
						}
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							{
								yIUI_SocialContactComponent = ((Item_PopFriendRequest)(item_PopFriendRequest)).SocialContact;
								if (yIUI_SocialContactComponent == null)
								{
									break;
								}
								num2 = 7;
								continue;
							}
							IL_01ec:
							num2 = 6;
							continue;
							IL_013f:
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
		private struct <RefreshRequestList>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_PopFriendRequest <>4__this;

			private YIUI_SocialContactComponent <component>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_PopFriendRequest item_PopFriendRequest = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							item_PopFriendRequest._requestDataList.AddRange(((YIUI_SocialContactComponent)(<component>5__2)).RequestList);
							goto IL_01ff;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0068;
						case 0:
							item_PopFriendRequest._requestDataList.Clear();
							goto IL_0157;
						case 3:
							((Item_PopFriendRequest)(item_PopFriendRequest)).RefreshLoopScroll();
							break;
						case 2:
							if (item_PopFriendRequest._requestDataList.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 0;
								continue;
							}
							goto IL_0157;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(<component>5__2)).RefreshRequestList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0068;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (((YIUI_SocialContactComponent)(<component>5__2)).TotalRequestCount > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_01ff;
						default:
							<component>5__2 = ((Item_PopFriendRequest)(item_PopFriendRequest)).SocialContact;
							num2 = ((<component>5__2 != null) ? 2 : 3);
							continue;
						case 4:
							{
								((Item_PopFriendRequest)(item_PopFriendRequest)).RefreshLoopScroll();
								break;
							}
							IL_0157:
							num2 = 8;
							continue;
							IL_0068:
							num2 = 1;
							continue;
							IL_01ff:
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
					<>1__state = -2;
					<component>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<component>5__2 = null;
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
		private struct <RefuseFriendRequest>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneFriendListItem data;

			public Item_PopFriendRequest <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_PopFriendRequest item_PopFriendRequest = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 10);
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0037;
						default:
							num2 = ((num != (1)) ? 8 : 7);
							break;
						case 3:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((5462092));
							UIHelper.ShowTips((string)("操作失败，请稍后重试"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 11:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 3 : 4);
							break;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							if (data == null)
							{
								goto end_IL_0037;
							}
							num2 = 5;
							break;
						case 5:
							yIUI_SocialContactComponent = ((Item_PopFriendRequest)(item_PopFriendRequest)).SocialContact;
							if (yIUI_SocialContactComponent == null)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							break;
						case 1:
							eTTask = ((ETTask<bool>)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).RejectFriend((((ZoneFriendListItem)(data)).Id)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_018d;
						case 7:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 4:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((299342482));
							UIHelper.ShowTips((string)("已拒绝好友申请"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(((Item_PopFriendRequest)(item_PopFriendRequest)).RefreshRequestList())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0137;
						}
						case 6:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0137:
							num2 = 2;
							break;
							IL_018d:
							num2 = 11;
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

		private YIUILoopScroll<ZoneFriendListItem, FriendListItem> _requestLoopScroll;

		private List<ZoneFriendListItem> _requestDataList = new List<ZoneFriendListItem>();

		private Func<ETTask> _closeAction;

		private YIUI_SocialContactComponent SocialContact
		{
			get
			{
				int num = 2;
				Scene scene = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 1:
						return ((Entity)(scene)).GetComponent<YIUI_SocialContactComponent>();
					}
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
				}
			}
		}

		protected override void Initialize()
		{
			((Item_PopFriendRequest)(this)).InitLoopScroll();
			((ETTask)(((Item_PopFriendRequest)(this)).RefreshRequestList())).Coroutine();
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

		private void InitLoopScroll()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((UnityEngine.Object)(((Item_PopFriendRequestBase)(this)).u_ComU_RequestFriendlist) == (UnityEngine.Object)(null) ? 2 : 3);
					continue;
				case 2:
					Log.Error((string)("[Item_PopFriendRequest] u_ComU_RequestFriendlist 为空"));
					return;
				case 3:
					_requestLoopScroll = new YIUILoopScroll<ZoneFriendListItem, FriendListItem>(((Item_PopFriendRequestBase)(this)).u_ComU_RequestFriendlist, OnRequestItemRenderer);
					return;
				}
				if (_requestLoopScroll == null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnRequestItemRenderer(int index, ZoneFriendListItem data, FriendListItem item, bool isSelect)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((FriendListItem)(item)).SetData((ZoneFriendListItem)(data), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (Action<ZoneFriendListItem>)(null), (Action<ZoneFriendListItem>)(new Action<ZoneFriendListItem>(OnAcceptFriend)), (Action<ZoneFriendListItem>)(new Action<ZoneFriendListItem>(OnRefuseFriend)), (Action<ZoneFriendListItem>)(null));
				((FriendListItem)(item)).SetSelected((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			}
		}

		private void RefreshLoopScroll()
		{
			bool flag = default;
						goto __obf_state_212_default;
			__obf_state_212_0:
				((GameObject)(((UnityEngine.Component)(((Item_PopFriendRequestBase)(this)).u_ComLoopScrollObj)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_212_4:
				((YIUILoopScroll<ZoneFriendListItem, FriendListItem>)(_requestLoopScroll)).SetDataRefresh((IList<ZoneFriendListItem>)(_requestDataList));
				flag = _requestDataList.Count == ExprUtility.Multiply((-1691519837), (0));
				if ((UnityEngine.Object)(((Item_PopFriendRequestBase)(this)).u_ComEmptyObj) != (UnityEngine.Object)(null))
				{
					goto __obf_state_212_2;
				}
				goto IL_00c2;
			__obf_state_212_3:
				if ((UnityEngine.Object)(((Item_PopFriendRequestBase)(this)).u_ComLoopScrollObj) != (UnityEngine.Object)(null))
				{
					goto __obf_state_212_0;
				}
				return;
			__obf_state_212_default:
				if (_requestLoopScroll != null)
				{
					goto __obf_state_212_4;
				}
				return;
			__obf_state_212_2:
				{
					((GameObject)(((UnityEngine.Component)(((Item_PopFriendRequestBase)(this)).u_ComEmptyObj)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00c2;
				}
			IL_00c2:
				goto __obf_state_212_3;


		}

		public void SetCloseAction(Func<ETTask> closeAction)
		{
			_closeAction = closeAction;
		}

		[AsyncStateMachine(typeof(<RefreshRequestList>d__14))]
		private unsafe ETTask RefreshRequestList()
		{
			<RefreshRequestList>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnAcceptFriend(ZoneFriendListItem data)
		{
			((ETTask)(((Item_PopFriendRequest)(this)).AcceptFriendRequest((ZoneFriendListItem)(data)))).Coroutine();
		}

		private void OnRefuseFriend(ZoneFriendListItem data)
		{
			((ETTask)(((Item_PopFriendRequest)(this)).RefuseFriendRequest((ZoneFriendListItem)(data)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<AcceptFriendRequest>d__17))]
		private unsafe ETTask AcceptFriendRequest(ZoneFriendListItem data)
		{
			<AcceptFriendRequest>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefuseFriendRequest>d__18))]
		private unsafe ETTask RefuseFriendRequest(ZoneFriendListItem data)
		{
			<RefuseFriendRequest>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
