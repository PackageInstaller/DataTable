namespace VGame.YIUI.MessageBox
{
	public class MessageBox
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public List<MessageBoxData> datas;

			internal int <ShowAsync>b__0(MessageBoxData a, MessageBoxData b)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return a.type.CompareTo(b.type);
					case 2:
						return datas.IndexOf(a).CompareTo(datas.IndexOf(b));
					}
					num = ((a.type != b.type) ? 1 : 2);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxData data;

			private YIUI_MessageBoxComponent <messageboxComponent>5__2;

			private MessageBoxData <newData>5__3;

			private AsyncLockComponent <asyncLock>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 9);
					<>c__DisplayClass2_0 obj = default;
					ETTask<AsyncLockComponent> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							obj.datas.Sort(obj.<ShowAsync>b__0);
							<messageboxComponent>5__2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_MessageBoxComponent>();
							PopupMessagePanel popupMessagePanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PopupMessagePanel>();
							if (((PanelInfo)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetTopPanel((EPanelLayer)((int)((BasePanel)(popupMessagePanel)).Layer), (EPanelOption)(0)))).ResName == ((UIBase)(popupMessagePanel)).UIResName)
							{
								num2 = 1;
								continue;
							}
							goto IL_0269;
						}
						case 0:
							<newData>5__3 = obj.datas[0];
							obj.datas.RemoveAt(0);
							<messageboxComponent>5__2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_MessageBoxComponent>();
							((YIUI_MessageBoxComponent)(<messageboxComponent>5__2)).OnCloseCallback = (Action<MessageBoxCallbackData>)(new Action<MessageBoxCallbackData>(OnClose));
							eTTask = ((ETTask<AsyncLockComponent>)(((AsyncLockMgr)(YIUIFramework.Singleton<AsyncLockMgr>.Inst)).Wait(("MessageBox".GetHashCode()), (-1)))).GetAwaiter();
							if (!((ETTask<AsyncLockComponent>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02ee;
						case 1:
							if (obj.datas[ExprUtility.Multiply((-1691519837), (0))].type <= ((YIUI_MessageBoxComponent)(<messageboxComponent>5__2)).Data.type)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0030;
						case 3:
							eTTask = (ETTask<AsyncLockComponent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ee;
						case 6:
							obj.datas.Insert(1, ((YIUI_MessageBoxComponent)(<messageboxComponent>5__2)).Data);
							((YIUI_MessageBoxComponent)(<messageboxComponent>5__2)).Kill();
							goto IL_0269;
						case 2:
						{
							AsyncLockComponent asyncLockComponent = ((ETTask<AsyncLockComponent>)(eTTask)).GetResult();
							<asyncLock>5__4 = asyncLockComponent;
							break;
						}
						case 5:
							obj = new <>c__DisplayClass2_0();
							obj.datas = YIUI_MessageBoxComponent.datas;
							if (data != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_035a;
						case 8:
							obj.datas.Insert(0, data);
							goto IL_035a;
						default:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 5;
								continue;
							}
							break;
						case 7:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0269:
							num2 = 0;
							continue;
							IL_02ee:
							num2 = 2;
							continue;
							IL_035a:
							num2 = 4;
							continue;
						}
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 3:
									eTTask2 = ((ETTask)(((YIUI_MessageBoxComponent)(<messageboxComponent>5__2)).SetData((MessageBoxData)(<newData>5__3)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0449;
								case 0:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0449;
								case 4:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								default:
									num2 = ((num == (1)) ? 0 : 3);
									continue;
								case 2:
									{
										((ETTask)(eTTask2)).GetResult();
										Log.Info((string)("MessageBox show (" + <newData>5__3.content + ")"));
										break;
									}
									IL_0449:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 1:
									if (<asyncLock>5__4 != null)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									((IDisposable)<asyncLock>5__4).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0030:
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
					<messageboxComponent>5__2 = null;
					<newData>5__3 = null;
					<asyncLock>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<messageboxComponent>5__2 = null;
				<newData>5__3 = null;
				<asyncLock>5__4 = null;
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

		public static void Show(string content, Action<MessageBoxCallbackData> callback = null, MessageBoxStyle style = MessageBoxStyle.BTN_OK, MessageBoxType type = MessageBoxType.Normal, string okLabel = "确 认", string cancelLabel = "取 消")
		{
			MessageBox.Show((MessageBoxData)(new MessageBoxData
			{
				content = content,
				callback = callback,
				style = style,
				type = type,
				okLabel = okLabel,
				cancelLabel = cancelLabel
			}));
		}

		public static void Show(MessageBoxData data)
		{
			((ETTask)(MessageBox.ShowAsync((MessageBoxData)(data)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowAsync>d__2))]
		public unsafe static ETTask ShowAsync(MessageBoxData data)
		{
			<ShowAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool RemoveByContent(string content)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= 1;
					goto IL_00e4;
				case 3:
					num = ((num2 >= ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 5);
					break;
				case 0:
					YIUI_MessageBoxComponent.datas.RemoveAt(num2);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((!(YIUI_MessageBoxComponent.datas[num2].content == content)) ? 1 : 0);
					break;
				default:
					((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_MessageBoxComponent>();
					num2 = YIUI_MessageBoxComponent.datas.Count - (1);
					goto IL_00e4;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00e4:
					num = 3;
					break;
				}
			}
		}

		public static void Clear()
		{
			YIUI_MessageBoxComponent.datas.Clear();
			((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<PopupMessagePanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private static void OnClose(MessageBoxCallbackData callbackData)
		{
			int num = 2;
			Action<MessageBoxCallbackData> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (YIUI_MessageBoxComponent.datas.Count > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					action(callbackData);
					goto case 1;
				case 3:
					MessageBox.Show((MessageBoxData)(null));
					return;
				case 1:
					num = 0;
					continue;
				}
				Action<MessageBoxCallbackData> callback = callbackData.data.callback;
				if (callback == null)
				{
					action = callback;
					num = 1;
				}
				else
				{
					action = callback;
					num = 4;
				}
			}
		}
	}
}
