namespace VGame.YIUI.ScreenSubtitles
{
	[PanelEvent]
	public sealed class ScreenSubtitlesPanel : ScreenSubtitlesPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00d8:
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
		private struct <ShowTalk>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScreenSubtitlesPanel <>4__this;

			public int pos;

			public int textId;

			public FP delay;

			public FP time;

			private int <idx>5__2;

			private cfg.common.Text <text>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScreenSubtitlesPanel screenSubtitlesPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 12);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(2), (string)(((cfg.common.Text)(<text>5__3)).Audio), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							goto IL_00df;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0251;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)((time) * ((FP)(ExprUtility.Multiply((654786763), (-1431824712)))))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_03e6;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 10);
							continue;
						case 13:
							screenSubtitlesPanel.showCnt += 1;
							screenSubtitlesPanel.showIndex[pos] = screenSubtitlesPanel.showCnt;
							screenSubtitlesPanel.isShowing[pos] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							<idx>5__2 = screenSubtitlesPanel.showCnt;
							<text>5__3 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((textId));
							if (<text>5__3 == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 5:
							((ScreenSubtitlesPanel)(screenSubtitlesPanel)).SetText((textId), (pos));
							if (!string.IsNullOrWhiteSpace(((cfg.common.Text)(<text>5__3)).Audio))
							{
								num2 = 9;
								continue;
							}
							goto IL_00df;
						case 11:
							((ETTask)(eTTask)).GetResult();
							if (((ScreenSubtitlesPanel)(screenSubtitlesPanel)).IsOld((pos), (<idx>5__2)))
							{
								break;
							}
							num2 = 2;
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (((ScreenSubtitlesPanel)(screenSubtitlesPanel)).IsOld((pos), (<idx>5__2)))
							{
								break;
							}
							goto IL_03a7;
						case 3:
							((ScreenSubtitlesPanel)(screenSubtitlesPanel)).SetText((0), (pos));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)((delay) * ((FP)(1000)))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0251;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03e6;
						case 6:
							if ((delay) > ((FP)(0)))
							{
								num2 = 3;
								continue;
							}
							goto IL_03a7;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ScreenSubtitlesPanel)(screenSubtitlesPanel)).HideTalk((pos));
								break;
							}
							IL_03a7:
							num2 = 5;
							continue;
							IL_00df:
							num2 = 0;
							continue;
							IL_03e6:
							num2 = 11;
							continue;
							IL_0251:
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
					<text>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<text>5__3 = null;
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

		public static readonly Color ColorPink = (Color)(new Color32((byte)(255), (byte)47, (byte)145, (byte)(200)));

		public static readonly Color ColorBlue = (Color)(new Color32((byte)(0), (byte)ExprUtility.Xor((399458781), (399458647)), (byte)ExprUtility.Xor((-1274468328), (-1274468121)), (byte)(255)));

		private List<TextMeshProUGUI> text1List;

		private List<TextMeshProUGUI> text2List;

		private bool[] isShowing;

		private int[] showIndex;

		private int showCnt;

		private Queue<Evt_ShowScreenSubtitlesText>[] showQueue;

		private YIUI_ScreenSubtitlesComponent comp;

		protected override void Initialize()
		{
			int num = 4;
			SubtitlesPosition subtitlesPosition2 = default;
			SubtitlesPosition subtitlesPosition = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int index = (int)subtitlesPosition2;
					((TMP_Text)(text1List[index])).outlineColor = ((Color32)(ColorPink));
					((TMP_Text)(text2List[index])).outlineColor = ((Color32)(ColorPink));
					subtitlesPosition2 = (SubtitlesPosition)ExprUtility.Add(((int)subtitlesPosition2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0138;
				}
				default:
					comp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_ScreenSubtitlesComponent>();
					((BindableProperty<Evt_ShowScreenSubtitlesText>)(comp.Evt_ShowScreenSubtitlesTextProperty)).Register((Action<Evt_ShowScreenSubtitlesText>)(new Action<Evt_ShowScreenSubtitlesText>(OnShowScreenSubtitlesText)));
					isShowing = new bool[3];
					showIndex = new int[3];
					showQueue = new Queue<Evt_ShowScreenSubtitlesText>[3];
					subtitlesPosition = (SubtitlesPosition)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0269;
				case 1:
					text1List = new List<TextMeshProUGUI>();
					text2List = new List<TextMeshProUGUI>();
					text1List.Add(((ScreenSubtitlesPanelBase)(this)).u_ComTop_Text1TextMeshProUGUI);
					text1List.Add(((ScreenSubtitlesPanelBase)(this)).u_ComCenter_Text1TextMeshProUGUI);
					text1List.Add(((ScreenSubtitlesPanelBase)(this)).u_ComBottom_Text1TextMeshProUGUI);
					text2List.Add(((ScreenSubtitlesPanelBase)(this)).u_ComTop_Text2TextMeshProUGUI);
					text2List.Add(((ScreenSubtitlesPanelBase)(this)).u_ComCenter_Text2TextMeshProUGUI);
					text2List.Add(((ScreenSubtitlesPanelBase)(this)).u_ComBottom_Text2TextMeshProUGUI);
					((TMP_Text)(((ScreenSubtitlesPanelBase)(this)).u_ComTop_Text1TextMeshProUGUI)).outlineColor = ((Color32)(ColorBlue));
					((TMP_Text)(((ScreenSubtitlesPanelBase)(this)).u_ComCenter_Text1TextMeshProUGUI)).outlineColor = ((Color32)(ColorBlue));
					subtitlesPosition2 = (SubtitlesPosition)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0138;
				case 3:
					showQueue[(int)subtitlesPosition] = new Queue<Evt_ShowScreenSubtitlesText>();
					subtitlesPosition += 1;
					goto IL_0269;
				case 0:
					if ((int)subtitlesPosition2 <= 2)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					{
						num = (((int)subtitlesPosition > 2) ? 1 : 3);
						break;
					}
					IL_0269:
					num = 5;
					break;
					IL_0138:
					num = 0;
					break;
				}
			}
		}

		private void OnShowScreenSubtitlesText(Evt_ShowScreenSubtitlesText evt)
		{
			((ScreenSubtitlesPanel)(this)).TryShowTalk((evt));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			SubtitlesPosition subtitlesPosition = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((int)subtitlesPosition > 2)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((ScreenSubtitlesPanel)(this)).SetText((0), ((int)subtitlesPosition));
					subtitlesPosition += 1;
					break;
				default:
					comp.showing = (byte)(1) != 0;
					showCnt = 0;
					subtitlesPosition = (SubtitlesPosition)(0);
					break;
				}
				num = 1;
			}
		}

		protected override void OnDisable()
		{
			comp.showing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void TryShowTalk(Evt_ShowScreenSubtitlesText evt)
		{
			int num = 0;
			int pos = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					showQueue[pos].Enqueue(evt);
					return;
				case 2:
					isShowing[pos] = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					showQueue[pos].Clear();
					goto IL_009c;
				default:
					pos = (int)evt.Pos;
					if (!evt.BQueue)
					{
						num = 2;
						break;
					}
					goto IL_009c;
				case 3:
					num = ((!isShowing[pos]) ? 1 : 4);
					break;
				case 1:
					{
						((ETTask)(((ScreenSubtitlesPanel)(this)).ShowTalk((evt.TextID), (evt.Duration), (pos), (evt.Delay)))).Coroutine();
						return;
					}
					IL_009c:
					num = 3;
					break;
				}
			}
		}

		private bool IsOld(int pos, int idx)
		{
			return ((showIndex[pos] == idx) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		[AsyncStateMachine(typeof(<ShowTalk>d__18))]
		public unsafe ETTask ShowTalk(int textId, FP time, int pos, FP delay)
		{
			<ShowTalk>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.textId = textId;
			obj.time = time;
			obj.pos = pos;
			obj.delay = delay;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void HideTalk(int pos)
		{
			int num = 3;
			SubtitlesPosition subtitlesPosition = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					subtitlesPosition = (SubtitlesPosition)ExprUtility.Add(((int)subtitlesPosition), (1));
					goto IL_014f;
				case 1:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0123;
				case 0:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				default:
					num = ((showQueue[pos].Count > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 7);
					break;
				case 7:
					isShowing[pos] = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((ScreenSubtitlesPanel)(this)).SetText((ExprUtility.Multiply((-1691519837), (0))), (pos));
					flag = (byte)(0) != 0;
					subtitlesPosition = (SubtitlesPosition)(0);
					goto IL_014f;
				case 6:
					if ((int)subtitlesPosition <= 2)
					{
						num = 5;
						break;
					}
					goto IL_0123;
				case 5:
					num = (isShowing[(int)subtitlesPosition] ? 1 : 2);
					break;
				case 4:
					{
						Evt_ShowScreenSubtitlesText evt_ShowScreenSubtitlesText = showQueue[pos].Dequeue();
						((ETTask)(((ScreenSubtitlesPanel)(this)).ShowTalk((evt_ShowScreenSubtitlesText.TextID), (evt_ShowScreenSubtitlesText.Duration), ((int)evt_ShowScreenSubtitlesText.Pos), (evt_ShowScreenSubtitlesText.Delay)))).Coroutine();
						return;
					}
					IL_0123:
					if (!flag)
					{
						num = 0;
						break;
					}
					return;
					IL_014f:
					num = 6;
					break;
				}
			}
		}

		private void SetText(int textId, int pos)
		{
			string text;
			if (textId == 0)
			{
				text = "";
				goto IL_0083;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			string text3 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				string text4;
				switch (num)
				{
				case 2:
					text4 = Lang.GetText((textId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_008f;
				case 0:
					text3 = (string)obj2;
					if (textId != 0)
					{
						num = 2;
						continue;
					}
					text4 = "";
					goto IL_008f;
				case 1:
					{
						string text2 = (string)obj;
						((TMP_Text)(text1List[pos])).text = (string)(text3);
						((TMP_Text)(text2List[pos])).text = (string)(text2);
						return;
					}
					IL_008f:
					obj = text4;
					num = 1;
					continue;
				}
				break;
			}
			text = Lang.GetText((textId), (((byte)(0))) != 0);
			goto IL_0083;
			IL_0083:
			obj2 = text;
			num = 0;
			goto IL_0008;
		}
	}
}
