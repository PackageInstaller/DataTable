namespace VGame.YIUI.ShortVideo
{
	[PanelEvent]
	public sealed class ShortVideoPanel : ShortVideoPanelBase, IYIUIOpen<List<ShortVideoData>>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ShortVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShortVideoPanel shortVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							List<ShortVideoData> list = new List<ShortVideoData>
							{
								new ShortVideoData(),
								new ShortVideoData(),
								new ShortVideoData()
							};
							((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(shortVideoPanel.LoopScroll)).SetDataRefresh((IList<ShortVideoData>)(list));
							((ShortVideoPanel)(shortVideoPanel)).ScrollTOIndex((0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((ShortVideoPanel)(shortVideoPanel))._refreshItemAlpha((-1));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						}
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0050:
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
		private struct <OnOpen>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ShortVideoPanel <>4__this;

			public List<ShortVideoData> data;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				ShortVideoPanel CS$<>8__locals7 = <>4__this;
				bool flag;
				try
				{
					int num = 2;
					ShortVideoItem shortVideoItem = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						default:
						{
							((ShortVideoPanel)(CS$<>8__locals7)).CreateVideoPlayerAgents((List<ShortVideoData>)(data));
							((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(CS$<>8__locals7.LoopScroll)).SetDataRefresh((IList<ShortVideoData>)(data));
							((ShortVideoPanel)(CS$<>8__locals7)).ScrollTOIndex((0), (((byte)(0))) != 0);
							((ShortVideoPanel)(CS$<>8__locals7))._refreshItemAlpha((-1));
							ShortVideoItem shortVideoItem2 = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(CS$<>8__locals7.LoopScroll)).GetItemByIndex((0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (shortVideoItem2 == null)
							{
								shortVideoItem = shortVideoItem2;
								num = 0;
							}
							else
							{
								shortVideoItem = shortVideoItem2;
								num = 3;
							}
							continue;
						}
						case 3:
							((ETTask)(((ShortVideoItem)(shortVideoItem)).StartGuide())).Coroutine();
							goto case 0;
						case 1:
							((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(CS$<>8__locals7.LoopScroll)).CanDrag = (((byte)(0))) != 0;
							((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add((ExprUtility.Add((GuideWait1), (GuideWait2))), (CountDownMgr.TimerCallback)((CountDownMgr.TimerCallback)((double _, double _, double _) =>
							{
								((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(CS$<>8__locals7.LoopScroll)).CanDrag = (((byte)(1))) != 0;
							})), (((byte)(0))) != 0);
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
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
		private struct <PlayHackEffect>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShortVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShortVideoPanel shortVideoPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007b;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((shortVideoPanel._EnterSoundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
							{
								Duration = (FP)(hackDuration),
								PathType = (VolumeAssetPathType)(1)
							};
							TraceRt.ViewEnter((71167466));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowPostProcess));
							TraceRt.ViewExit();
							LogicTimerComponent logicTimerComponent = ET.Singleton<LogicTimerComponent>.Instance;
							FP fP = (FP)(hackDuration);
							TraceRt.ViewEnter((75917964));
							ETTask<bool> eTTask2 = ((LogicTimerComponent)(logicTimerComponent)).WaitAsync((fP), (ETCancellationToken)(null));
							TraceRt.ViewExit();
							eTTask = ((ETTask<bool>)(eTTask2)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007b;
						}
						case 1:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								((ETTask)(((BasePanel)(shortVideoPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
								break;
							}
							IL_007b:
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

		public YIUILoopScroll<ShortVideoData, ShortVideoItem> LoopScroll;

		public static float hackDuration = -1492999995;

		public const float ScrollSpeed = 3120f;

		public static int GuideWait1;

		public static int GuideWait2;

		private int _curIndex = -1;

		private const int TextNoVideo = 900011;

		private int _EnterSoundId = 0x4ED622A5 ^ 1322669975;

		private Vector2 _previousPosition;

		private float _previousTime;

		private const float _autoScrollArea = 0.35f;

		private const float _autoScrollSpeed = 1000f;

		public readonly List<ShortVideoCriMovieAgent> CriVideoPlayerAgents = new List<ShortVideoCriMovieAgent>();

		public const string AgentsParentName = "VideoPlayerAgents";

		public const string AgentsPreName = "VideoPlayerAgent_";

		public Transform AgentsParent;

		public Vector2 DragVelocity { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((ShortVideoPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Danmaku/DanmakuPanel.prefab");
			DanmakuPanel.GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
		}

		protected override void Initialize()
		{
			GuideWait1 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SHOWUI;
			GuideWait2 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0SHOWTIPS;
			LoopScroll = new YIUILoopScroll<ShortVideoData, ShortVideoItem>(((ShortVideoPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ItemRefresh);
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetScrollRect();
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(new Action<PointerEventData>(_onEndDrag)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnDragCB((Action<PointerEventData>)(new Action<PointerEventData>(_onDrag)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnBeginDragCB((Action<PointerEventData>)(new Action<PointerEventData>(_onBeginDrag)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnScrollToCB((Action<Vector2>)(new Action<Vector2>(_onScrollTo)));
			((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ClearSelect((((byte)(1))) != 0);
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

		[AsyncStateMachine(typeof(<OnOpen>d__26))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 5;
			ShortVideoItem shortVideoItem = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					shortVideoItem = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetItemByIndex((num2), (((byte)(1))) != 0);
					if (shortVideoItem != null)
					{
						num = 3;
						break;
					}
					goto IL_0048;
				default:
					((BaseWindow)(this)).OnClose();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b8;
				case 2:
					num2 += 1;
					goto IL_00b8;
				case 1:
					num = ((num2 >= ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount) ? 4 : 0);
					break;
				case 3:
					((ShortVideoItem)(shortVideoItem)).OnClose();
					goto IL_0048;
				case 4:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUIClose
						{
							PanelName = "ShortVideoPanel"
						}));
						return;
					}
					IL_0048:
					num = 2;
					break;
					IL_00b8:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__28))]
		public unsafe ETTask<bool> OnOpen(List<ShortVideoData> data)
		{
			<OnOpen>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CreateVideoPlayerAgents(List<ShortVideoData> data)
		{
			int num2 = default;
						goto __obf_state_244_default;
			__obf_state_244_default:
				if ((UnityEngine.Object)(AgentsParent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_244_6;
				}
				goto IL_002a;
			__obf_state_244_2:
				if (num2 >= CriVideoPlayerAgents.Count)
				{
					goto __obf_state_244_0;
				}
				goto IL_0065;
			__obf_state_244_5:
				num2 = 0;
				goto IL_0109;
			__obf_state_244_1:
				if (num2 >= data.Count)
				{
					return;
				}
				goto __obf_state_244_2;
			__obf_state_244_0:
				{
					GameObject gameObject2 = new GameObject(string.Format("{0}{1}", "VideoPlayerAgent_", num2));
					((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(AgentsParent));
					CriVideoPlayerAgents.Add(((GameObject)(gameObject2)).AddComponent<ShortVideoCriMovieAgent>());
					((ShortVideoCriMovieAgent)(CriVideoPlayerAgents[num2])).Init();
					goto IL_0065;
				}
			__obf_state_244_6:
				{
					GameObject gameObject = new GameObject("VideoPlayerAgents");
					AgentsParent = ((GameObject)(gameObject)).transform;
					((Transform)(((UnityEngine.Component)(AgentsParent)).transform)).SetParent((Transform)(((ShortVideoPanelBase)(this)).u_ComPanelRectTransform));
					goto IL_002a;
				}
			__obf_state_244_4:
				{
					((ShortVideoCriMovieAgent)(CriVideoPlayerAgents[num2])).SetUrl((string)(data[num2].videoUrl), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0109;
				}
			IL_0109:
				goto __obf_state_244_1;
			IL_002a:
				goto __obf_state_244_5;
			IL_0065:
				goto __obf_state_244_4;


		}

		private void ItemRefresh(int index, ShortVideoData data, ShortVideoItem item, bool select)
		{
			Vector2 vector = ((RectTransform)(((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas)).GetComponent<RectTransform>())).sizeDelta;
			((ShortVideoItem)(item)).initVideoAgetnt((ShortVideoCriMovieAgent)(CriVideoPlayerAgents[index]));
			((ShortVideoItem)(item)).Refresh((ShortVideoData)(data), (((index == _curIndex) ? ((byte)1) : ((byte)0))) != 0, (vector), (((byte)(0))) != 0);
		}

		public void ScrollTOIndex(int index, bool jump = false)
		{
			int num = 9;
			ShortVideoItem shortVideoItem3 = default;
			int num2 = default;
			ShortVideoItem shortVideoItem6 = default;
			int num4 = default;
			ShortVideoItem shortVideoItem2 = default;
			while (true)
			{
				ShortVideoItem shortVideoItem4;
				int num3;
				ShortVideoItem shortVideoItem;
				switch (num)
				{
				case 6:
					shortVideoItem4 = shortVideoItem3;
					num3 = 0;
					goto IL_01df;
				case 2:
					if (num2 < ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount)
					{
						num = 3;
					}
					else
					{
						num = (jump ? 5 : 11);
					}
					break;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0125;
				default:
					_curIndex = index;
					num2 = 0;
					goto IL_0125;
				case 7:
					shortVideoItem = shortVideoItem3;
					if (((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).CanDrag)
					{
						shortVideoItem3 = shortVideoItem;
						num = 0;
						break;
					}
					goto IL_01d3;
				case 4:
					((ShortVideoItem)(shortVideoItem6)).Refresh((((byte)num4)) != 0, (((byte)(1))) != 0);
					goto case 1;
				case 3:
				{
					ShortVideoItem shortVideoItem5 = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetItemByIndex((num2), (((byte)(1))) != 0);
					if (shortVideoItem5 == null)
					{
						shortVideoItem2 = shortVideoItem5;
						num = 1;
					}
					else
					{
						shortVideoItem2 = shortVideoItem5;
						num = 10;
					}
					break;
				}
				case 1:
					num = 8;
					break;
				case 5:
					((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ScrollToCellImmediately((index));
					((ShortVideoPanel)(this))._refreshItemAlpha((-1));
					return;
				case 0:
					shortVideoItem4 = shortVideoItem3;
					num3 = ((((index == ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount - (1)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01df;
				case 10:
					shortVideoItem = shortVideoItem2;
					if (num2 == _curIndex)
					{
						shortVideoItem3 = shortVideoItem;
						num = 7;
						break;
					}
					goto IL_01d3;
				case 11:
					{
						((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ScrollToCell((index), (400173321), (1913848805), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollMode)(ExprUtility.Multiply((-1691519837), (0))), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollCurve)(1));
						return;
					}
					IL_0125:
					num = 2;
					break;
					IL_01df:
					num4 = num3;
					shortVideoItem6 = shortVideoItem4;
					num = 4;
					break;
					IL_01d3:
					shortVideoItem3 = shortVideoItem;
					num = 6;
					break;
				}
			}
		}

		private void _onEndDrag(PointerEventData eventData)
		{
			int num = 9;
			float num8 = default;
			ShortVideoItem shortVideoItem2 = default;
			float num6 = default;
			float num4 = default;
			ShortVideoItem shortVideoItem = default;
			float num12 = default;
			float num13 = default;
			int num2 = default;
			float num9 = default;
			while (true)
			{
				float num10;
				float num7;
				float num3;
				float num5;
				switch (num)
				{
				case 16:
					num10 = num8;
					if (((ShortVideoPanel)(this)).DragVelocity.y <= -299268898)
					{
						goto IL_02b8;
					}
					num8 = num10;
					num = 15;
					break;
				case 1:
				{
					ShortVideoItem shortVideoItem4 = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetItemByIndex((0), (((byte)(1))) != 0);
					if (shortVideoItem4 == null)
					{
						shortVideoItem2 = shortVideoItem4;
						num = 12;
					}
					else
					{
						shortVideoItem2 = shortVideoItem4;
						num = 7;
					}
					break;
				}
				case 5:
					num7 = num6;
					if (((ShortVideoPanel)(this)).DragVelocity.y >= 474423589)
					{
						goto IL_02df;
					}
					num6 = num7;
					num = 14;
					break;
				case 3:
					num3 = num4;
					((ShortVideoItem)(shortVideoItem)).ResumeVideo();
					goto IL_0331;
				case 11:
				{
					float num14 = num12;
					ShortVideoItem shortVideoItem3 = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetItemByIndex((_curIndex), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (shortVideoItem3 == null)
					{
						shortVideoItem = shortVideoItem3;
						num4 = num14;
						num = 10;
					}
					else
					{
						shortVideoItem = shortVideoItem3;
						num4 = num14;
						num = 3;
					}
					break;
				}
				case 6:
					num3 = num13;
					num2 = Math.Clamp(num2, 0, ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount);
					if (num2 == _curIndex)
					{
						num12 = num3;
						num = 11;
						break;
					}
					goto IL_0331;
				case 8:
					num5 = num6;
					num2 = ExprUtility.Add((_curIndex), (1));
					goto IL_02f9;
				default:
					if (!((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).CanDrag)
					{
						return;
					}
					num = 2;
					break;
				case 7:
					((ShortVideoItem)(shortVideoItem2)).ShowMsg((string)(Lang.GetText((ExprUtility.Xor((1984420996), (1984587567))), (((byte)(0))) != 0)), (1908845755));
					goto case 12;
				case 0:
					if (num12 < 1913848805)
					{
						num = 1;
						break;
					}
					goto case 12;
				case 13:
					num5 = num8;
					num2 = _curIndex - (1);
					goto IL_02f9;
				case 2:
				{
					num10 = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetCurVerticalPercent();
					float num11 = 1908845755 / (float)ExprUtility.Subtract((((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount), (1));
					num9 = ExprUtility.Divide((ExprUtility.Subtract((num10), (num11 * (float)_curIndex))), (num11));
					if (!(num9 <= 957592840))
					{
						num8 = num10;
						num = 16;
						break;
					}
					goto IL_02b8;
				}
				case 15:
					num7 = num8;
					if (!(num9 >= -1446002369))
					{
						num6 = num7;
						num = 5;
						break;
					}
					goto IL_02df;
				case 14:
					num5 = num6;
					num2 = _curIndex;
					goto IL_02f9;
				case 10:
					num3 = num4;
					goto IL_0331;
				case 12:
					num = 4;
					break;
				case 4:
					{
						((ShortVideoPanel)(this)).ScrollTOIndex((num2), (((byte)(0))) != 0);
						return;
					}
					IL_0331:
					num12 = num3;
					num = 0;
					break;
					IL_02df:
					num6 = num7;
					num = 8;
					break;
					IL_02f9:
					num13 = num5;
					num = 6;
					break;
					IL_02b8:
					num8 = num10;
					num = 13;
					break;
				}
			}
		}

		private void _onDrag(PointerEventData eventData)
		{
			int num = 1;
			Vector2 vector = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((ShortVideoPanel)(this))._refreshItemAlpha((_curIndex));
					vector = ((PointerEventData)(eventData)).position;
					num3 = Time.unscaledTime;
					num2 = num3 - _previousTime;
					if (Mathf.Approximately((num2), (1913848805)))
					{
						return;
					}
					break;
				case 0:
					((ShortVideoPanel)(this)).DragVelocity = (((vector) - (_previousPosition)) / (num2));
					_previousPosition = vector;
					_previousTime = num3;
					return;
				}
				num = 0;
			}
		}

		private void _onBeginDrag(PointerEventData eventData)
		{
		}

		private void _onScrollTo(Vector2 delta)
		{
			((ShortVideoPanel)(this))._refreshItemAlpha((-1));
		}

		private void _refreshItemAlpha(int pauseIdx = -1)
		{
			int num = 1;
			int num4 = default;
			ShortVideoItem shortVideoItem = default;
			float num5 = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).CanDrag)
					{
						return;
					}
					num = 2;
					break;
				case 4:
				{
					ShortVideoItem shortVideoItem2 = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetItemByIndex((num4), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (shortVideoItem2 == null)
					{
						shortVideoItem = shortVideoItem2;
						num = 7;
					}
					else
					{
						shortVideoItem = shortVideoItem2;
						num = 5;
					}
					break;
				}
				case 0:
					if (num4 == ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount - (1))
					{
						num = 10;
						break;
					}
					goto IL_0127;
				case 5:
					((ShortVideoItem)(shortVideoItem)).SetAlpha((num5));
					goto case 7;
				case 3:
					if (num4 >= ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount)
					{
						return;
					}
					num = 9;
					break;
				case 11:
					num4 += 1;
					goto IL_00f2;
				case 10:
					if (num5 >= 1671585825)
					{
						num = 8;
						break;
					}
					goto IL_0127;
				case 9:
					num5 = ExprUtility.Subtract((1908845755), (Math.Clamp(MathF.Abs(ExprUtility.Subtract(((float)num4 * num3), (num2)) / num3), 1913848805, 1908845755)));
					if (Mathf.Approximately((num5), (1913848805)))
					{
						num5 = 1913848805;
					}
					num = 6;
					break;
				case 7:
					num = 0;
					break;
				case 6:
					if (Mathf.Approximately((num5), (1908845755)))
					{
						num5 = 1908845755;
					}
					num = 4;
					break;
				case 2:
					num2 = ((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).GetCurVerticalPercent();
					num3 = ExprUtility.Divide((1908845755), (ExprUtility.Subtract((((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).ItemCount), (1))));
					num4 = 0;
					goto IL_00f2;
				case 8:
					{
						((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).CanDrag = (((byte)(0))) != 0;
						((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(LoopScroll)).PauseScroll = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((ETTask)(((ShortVideoPanel)(this)).PlayHackEffect())).Coroutine();
						return;
					}
					IL_0127:
					num = 11;
					break;
					IL_00f2:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayHackEffect>d__37))]
		public unsafe ETTask PlayHackEffect()
		{
			<PlayHackEffect>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
