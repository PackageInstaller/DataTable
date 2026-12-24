namespace VGame.YIUI.CommonBigTips
{
	[PanelEvent]
	public sealed class CommonBigTipsPanel : CommonBigTipsPanelBase, IYIUIOpen<CommonBigTipsData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CommonBigTipsPanel <>4__this;

			public CommonBigTipsData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonBigTipsPanel commonBigTipsPanel = <>4__this;
				bool flag2;
				try
				{
					int num2 = ((num == 0) ? 5 : 1);
					ETTask eTTask = default;
					TextMeshProUGUI textMeshProUGUI = default;
					object obj = default;
					while (true)
					{
						TextMeshProUGUI textMeshProUGUI2;
						string text;
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0116;
						case 0:
							((ETTask)(eTTask)).GetResult();
							commonBigTipsPanel._data = p1;
							num2 = ((commonBigTipsPanel._data == null) ? 7 : 4);
							continue;
						case 7:
							flag2 = (byte)(0) != 0;
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 6:
							textMeshProUGUI2 = textMeshProUGUI;
							text = string.Empty;
							goto IL_0190;
						case 4:
							textMeshProUGUI2 = ((CommonBigTipsPanelBase)(commonBigTipsPanel)).u_ComTxt_ContentTextMeshProUGUI;
							text = commonBigTipsPanel._data.Content;
							if (text == null)
							{
								obj = text;
								textMeshProUGUI = textMeshProUGUI2;
								num2 = 6;
								continue;
							}
							goto IL_0190;
						case 2:
							{
								((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
								((GameObject)(((UnityEngine.Component)(((CommonBigTipsPanelBase)(commonBigTipsPanel)).u_ComLockRectTransform)).gameObject)).SetActive(((commonBigTipsPanel._data.ShowLock ? ((byte)1) : ((byte)0))) != 0);
								bool flag = commonBigTipsPanel._data.GoAction != null;
								((GameObject)(((UnityEngine.Component)(((CommonBigTipsPanelBase)(commonBigTipsPanel)).u_ComBtn_GoUIButton)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
								RectTransform rectTransform = ((TMP_Text)(((CommonBigTipsPanelBase)(commonBigTipsPanel)).u_ComTxt_ContentTextMeshProUGUI)).rectTransform;
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)((RectTransform)((Transform)(((Transform)(rectTransform)).parent)).parent));
								flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0116:
							num2 = 0;
							continue;
							IL_0190:
							obj = text;
							textMeshProUGUI = textMeshProUGUI2;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag2 ? ((byte)1) : ((byte)0))) != 0);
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

		private CommonBigTipsData _data;

		private const int Play_ui_system_common_pop_large_detail = 30032;

		public override bool PlaySoundOnOpenTween => (byte)(0) != 0;

		public override bool PlaySoundOnCloseTween => (byte)(0) != 0;

		protected override void Initialize()
		{
			((CommonBigTipsPanelBase)(this)).u_ComUIBlockBGUIButton.btnAudioId = 9999;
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
			_data = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(CommonBigTipsData p1)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30032), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30039), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnEventBtnGoAction()
		{
			int num = 1;
			object obj2 = default;
			object obj = default;
			CommonBigTipsData commonBigTipsData = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 4:
				{
					object obj4 = obj2;
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
					if (obj4 == null)
					{
						obj = obj4;
						num = 5;
					}
					else
					{
						obj = obj4;
						num = 0;
					}
					break;
				}
				case 3:
					obj3 = commonBigTipsData.GoAction;
					goto IL_009c;
				case 5:
					return;
				case 2:
					obj3 = null;
					goto IL_009c;
				default:
				{
					CommonBigTipsData data = _data;
					if (data == null)
					{
						commonBigTipsData = data;
						num = 2;
					}
					else
					{
						commonBigTipsData = data;
						num = 3;
					}
					break;
				}
				case 0:
					{
						obj();
						return;
					}
					IL_009c:
					obj2 = obj3;
					num = 4;
					break;
				}
			}
		}

		protected override void OnEventCloseAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}
	}
}
