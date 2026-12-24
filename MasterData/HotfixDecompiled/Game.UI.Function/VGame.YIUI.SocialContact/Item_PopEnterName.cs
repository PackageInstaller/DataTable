namespace VGame.YIUI.SocialContact
{
	public sealed class Item_PopEnterName : Item_PopEnterNameBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SearchAndAddFriend>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_PopEnterName <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_PopEnterName item_PopEnterName = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 3);
					ETTask<ZoneFriendListItem> eTTask = default;
					TMP_InputField tMP_InputField = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
					string text2 = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 9:
							eTTask = (ETTask<ZoneFriendListItem>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01db;
						case 6:
						{
							int num9 = ExprUtility.Multiply((-1691519837), (0));
							int num10 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Add((-1933387498), (-2039345225))));
							UIHelper.ShowTips((string)("请输入玩家ID或名称"), (TipsMode)(num9), (num10));
							TraceRt.ViewExit();
							break;
						}
						default:
						{
							TMP_InputField tMP_InputField2 = ((Item_PopEnterNameBase)(item_PopEnterName)).u_ComU_enterFriendName;
							if ((object)tMP_InputField2 == null)
							{
								tMP_InputField = tMP_InputField2;
								num2 = 2;
							}
							else
							{
								tMP_InputField = tMP_InputField2;
								num2 = 0;
							}
							continue;
						}
						case 10:
							if (((ZoneFriendListItem)(item_PopEnterName._searchResult)).Id == 0L)
							{
								goto IL_0150;
							}
							num2 = 11;
							continue;
						case 2:
							obj = null;
							goto IL_0337;
						case 8:
							yIUI_SocialContactComponent = ((Item_PopEnterName)(item_PopEnterName)).SocialContact;
							num2 = ((yIUI_SocialContactComponent == null) ? 5 : 7);
							continue;
						case 5:
						{
							int num11 = 0;
							int num12 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((391862616));
							UIHelper.ShowTips((string)("系统错误，请稍后重试"), (TipsMode)(num11), (num12));
							TraceRt.ViewExit();
							break;
						}
						case 1:
							text2 = (string)obj2;
							num2 = (string.IsNullOrWhiteSpace(text2) ? 6 : 8);
							continue;
						case 0:
							obj = ((TMP_InputField)(tMP_InputField)).text;
							goto IL_0337;
						case 7:
							eTTask = ((ETTask<ZoneFriendListItem>)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).SearchFriend((string)(text2)))).GetAwaiter();
							if (!((ETTask<ZoneFriendListItem>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_01db;
						case 4:
						{
							ZoneFriendListItem searchResult = ((ETTask<ZoneFriendListItem>)(eTTask)).GetResult();
							item_PopEnterName._searchResult = searchResult;
							if (item_PopEnterName._searchResult != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0150;
						}
						case 13:
						{
							int num7 = 0;
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((53917081));
							UIHelper.ShowTips((string)("无该玩家"), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							break;
						}
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							{
								string text = "确定添加 " + ((ZoneFriendListItem)(item_PopEnterName._searchResult)).Name + " 为好友吗？";
								Action<MessageBoxCallbackData> action = item_PopEnterName.OnAddFriendConfirm;
								int num3 = 3;
								int num4 = 1;
								int num5 = 1;
								int num6 = 1;
								TraceRt.ViewEnter((48302652));
								UIHelper.ShowMessageBox((string)(text), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num3), (MessageBoxType)(num4), (string)("确定"), (string)("取消"), (((byte)num5)) != 0, (BtnColor)(num6), (System.Action)(null));
								TraceRt.ViewExit();
								break;
							}
							IL_0150:
							num2 = 13;
							continue;
							IL_01db:
							num2 = 4;
							continue;
							IL_0337:
							obj2 = obj;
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
		private struct <SendAddFriendRequest>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_PopEnterName <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_PopEnterName item_PopEnterName = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 3);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 12:
							eTTask = ((ETTask)(item_PopEnterName._closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02d5;
						case 5:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((ExprUtility.Xor((1899354476), (1912385599))));
							UIHelper.ShowTips((string)("添加好友失败，请稍后重试"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 9:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 5 : 11);
							continue;
						case 0:
							if (item_PopEnterName._searchResult == null)
							{
								break;
							}
							num2 = 4;
							continue;
						case 11:
						{
							int num5 = 0;
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((480165234));
							UIHelper.ShowTips((string)("好友申请已发送"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							if (item_PopEnterName._closeAction != null)
							{
								num2 = 12;
								continue;
							}
							break;
						}
						case 7:
							eTTask2 = ((ETTask<bool>)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).AddFriend((((ZoneFriendListItem)(item_PopEnterName._searchResult)).Id)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00b2;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							yIUI_SocialContactComponent = ((Item_PopEnterName)(item_PopEnterName)).SocialContact;
							if (yIUI_SocialContactComponent != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d5;
						default:
							num2 = ((num != (1)) ? 0 : 2);
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b2:
							num2 = 9;
							continue;
							IL_02d5:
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

		private Func<ETTask> _closeAction;

		private ZoneFriendListItem _searchResult;

		private YIUI_SocialContactComponent SocialContact
		{
			get
			{
				int num = 1;
				Scene scene = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 2:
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
						num = 2;
					}
				}
			}
		}

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_PopEnterNameBase)(this)).u_ComU_enterFriendName) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((TMP_InputField)(((Item_PopEnterNameBase)(this)).u_ComU_enterFriendName)).characterLimit = (50);
					return;
				}
				num = 1;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_PopEnterNameBase)(this)).u_ComU_enterFriendName) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((TMP_InputField)(((Item_PopEnterNameBase)(this)).u_ComU_enterFriendName)).text = (string)(string.Empty);
					return;
				}
				num = 1;
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetCloseAction(Func<ETTask> closeAction)
		{
			_closeAction = closeAction;
		}

		protected override void OnEventU_confirmclickAction()
		{
			((ETTask)(((Item_PopEnterName)(this)).SearchAndAddFriend())).Coroutine();
		}

		[AsyncStateMachine(typeof(<SearchAndAddFriend>d__11))]
		private unsafe ETTask SearchAndAddFriend()
		{
			<SearchAndAddFriend>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnAddFriendConfirm(MessageBoxCallbackData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.style == (MessageBoxStyle)(1))
					{
						break;
					}
					return;
				case 0:
					((ETTask)(((Item_PopEnterName)(this)).SendAddFriendRequest())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<SendAddFriendRequest>d__13))]
		private unsafe ETTask SendAddFriendRequest()
		{
			<SendAddFriendRequest>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
