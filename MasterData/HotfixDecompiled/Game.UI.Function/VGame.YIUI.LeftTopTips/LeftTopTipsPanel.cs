namespace VGame.YIUI.LeftTopTips
{
	[PanelEvent]
	public sealed class LeftTopTipsPanel : LeftTopTipsPanelBase, IYIUIOpen<LeftTopTipsArgs>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AddTipsShow>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ILeftTopTipsItem tipsShow;

			public LeftTopTipsDataBase data;

			public LeftTopTipsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeftTopTipsPanel leftTopTipsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_PlaySoundUIOpenTween evt_PlaySoundUIOpenTween = new Evt_PlaySoundUIOpenTween
							{
								Category = ((BaseWindow)(leftTopTipsPanel)).Category
							};
							TraceRt.ViewEnter((199772447));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_PlaySoundUIOpenTween));
							TraceRt.ViewExit();
							goto IL_00fc;
						}
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							((ILeftTopTipsItem)(tipsShow)).SetOnHideAnim((Action<RectTransform>)(new Action<RectTransform>(leftTopTipsPanel.ReturnToPool)));
							BaseComponent baseComponent = (BaseComponent)tipsShow;
							((Transform)(baseComponent.OwnerRectTransform)).SetParent((Transform)(((LeftTopTipsPanelBase)(leftTopTipsPanel)).u_ComTipsContainerRectTransform));
							((LeftTopTipsPanel)(leftTopTipsPanel)).SetNewTipsPos((RectTransform)(baseComponent.OwnerRectTransform));
							((Transform)(baseComponent.OwnerRectTransform)).localScale = (Vector3.one);
							num2 = ((data.SoundID != 0) ? 2 : 3);
							continue;
						}
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						default:
							eTTask = ((ETTask)(((ILeftTopTipsItem)(tipsShow)).InitializeData((LeftTopTipsDataBase)(data)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f0;
						case 2:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((data.SoundID), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							goto IL_00fc;
						case 1:
							{
								((ETTask)(((ILeftTopTipsItem)(tipsShow)).ShowEffect())).Coroutine();
								leftTopTipsPanel.CurShowTipsCount += 1;
								break;
							}
							IL_00f0:
							num2 = 0;
							continue;
							IL_00fc:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LeftTopTipsPanel <>4__this;

			public LeftTopTipsArgs args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeftTopTipsPanel leftTopTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<SpriteAtlas> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<SpriteAtlas>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<SpriteAtlas>)(ResUtils.LoadOneAssetAsync<SpriteAtlas>((string)("LeftTopTipsPanel"), (string)(null)))).GetAwaiter();
							if (!((ETTask<SpriteAtlas>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f1;
						case 1:
							{
								((ETTask<SpriteAtlas>)(eTTask)).GetResult();
								leftTopTipsPanel._tipsCmdQ.Enqueue(args);
								((ETTask)(((LeftTopTipsPanel)(leftTopTipsPanel)).ShowNextTips())).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00f1:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowNextTips>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeftTopTipsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LeftTopTipsPanel leftTopTipsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (leftTopTipsPanel._tipsCmdQ.Count <= ExprUtility.Multiply((-1691519837), (0)))
							{
								break;
							}
							num2 = 6;
							continue;
						case 3:
						{
							leftTopTipsPanel._lastTipsTime = TimeHelper.ClientFrameTime();
							LeftTopTipsArgs leftTopTipsArgs = leftTopTipsPanel._tipsCmdQ.Dequeue();
							((LeftTopTipsPanel)(leftTopTipsPanel)).ShowTips((leftTopTipsArgs));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00fd;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fd;
						case 6:
							if (leftTopTipsPanel.CurShowTipsCount < 5)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							if (TimeHelper.ClientFrameTime() - leftTopTipsPanel._lastTipsTime >= 500)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((LeftTopTipsPanel)(leftTopTipsPanel)).ShowNextTips())).Coroutine();
								break;
							}
							IL_00fd:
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

		private int CurShowTipsCount;

		private const int MaxTips = 5;

		private const long Interval = 500L;

		private readonly Queue<LeftTopTipsArgs> _tipsCmdQ = new Queue<LeftTopTipsArgs>();

		private long _lastTipsTime;

		private int _updateGuid;

		private const float _interval = 1f / 60f;

		private const int _topPadding = 150;

		private const int _spacing = 16;

		private bool _pauseUpdate;

		public const float MoveSpeed = 10f;

		public override bool PlaySoundOnCloseTween => (byte)(0) != 0;

		public override bool PlaySoundOnOpenTween => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((LeftTopTipsPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("LeftTopTipsPanel");
		}

		protected override void Initialize()
		{
			LeftTopTipsPanelManager.ClearTips();
			_lastTipsTime = 0;
			((LeftTopTipsPanel)(this)).EnableUpdate((((byte)(1))) != 0);
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(LeftTopTipsArgs args)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDestroy()
		{
			LeftTopTipsPanelManager.ClearTips();
			((LeftTopTipsPanel)(this)).EnableUpdate((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<ShowNextTips>d__19))]
		private unsafe ETTask ShowNextTips()
		{
			<ShowNextTips>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ShowTips(LeftTopTipsArgs args)
		{
			ILeftTopTipsItem leftTopTipsItem = LeftTopTipsPanelManager.GetTips((ELeftTopTips)((int)args.ETips));
			LeftTopTipsDataBase leftTopTipsDataBase = LeftTopTipsPanelManager.GetTipsData((ELeftTopTips)((int)args.ETips));
			((LeftTopTipsDataBase)(leftTopTipsDataBase)).Init((args));
			((ETTask)(((LeftTopTipsPanel)(this)).AddTipsShow((ILeftTopTipsItem)(leftTopTipsItem), (LeftTopTipsDataBase)(leftTopTipsDataBase)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<AddTipsShow>d__21))]
		public unsafe ETTask AddTipsShow(ILeftTopTipsItem tipsShow, LeftTopTipsDataBase data)
		{
			<AddTipsShow>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tipsShow = tipsShow;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe void EnableUpdate(bool b)
		{
			int num;
			if (b)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _updateGuid, (1124146265), (-2014325709), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(Update)), (((byte)(1))) != 0);
					return;
				case 2:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_updateGuid));
					_updateGuid = 0;
					return;
				}
				if (_updateGuid != 0)
				{
					break;
				}
				num = 1;
			}
			goto IL_006b;
		}

		private unsafe void Update(double residueTime, double elapseTime, double totalTime)
		{
			int num = 7;
			int num2 = default;
			RectTransform rectTransform3 = default;
			RectTransform rectTransform = default;
			float num3 = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 0:
				{
					RectTransform rectTransform2 = (RectTransform)((Transform)(((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform)).GetChild((num2));
					float y2 = ((Transform)(rectTransform3)).localPosition.y;
					rect = ((RectTransform)(rectTransform2)).rect;
					float num4 = ExprUtility.Subtract((y2), (((Rect*)((nint)(&rect)))->height / -1492999995)) - 1904539547;
					rect = ((RectTransform)(rectTransform2)).rect;
					float y3 = ExprUtility.Subtract((num4), (((Rect*)((nint)(&rect)))->height / -1492999995));
					((Transform)(rectTransform2)).localPosition = (new Vector3(((Transform)(rectTransform2)).localPosition.x, y3, 1913848805));
					rectTransform3 = rectTransform2;
					num2 += 1;
					goto IL_028f;
				}
				case 4:
					_pauseUpdate = (byte)(1) != 0;
					break;
				default:
					if (!_pauseUpdate)
					{
						num = 8;
						continue;
					}
					return;
				case 1:
				{
					float y = Mathf.Min((ExprUtility.Add((((Transform)(rectTransform)).localPosition.y), (-649406715))), (ExprUtility.Negate((num3 / -2092366935))));
					((Transform)(rectTransform)).localPosition = (new Vector3(((Transform)(rectTransform)).localPosition.x, y, 1913848805));
					break;
				}
				case 5:
					_pauseUpdate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 2:
					rectTransform3 = rectTransform;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_028f;
				case 6:
					rectTransform = (RectTransform)((Transform)(((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform)).GetChild((0));
					rect = ((RectTransform)(rectTransform)).rect;
					num3 = ((Rect*)((nint)(&rect)))->height;
					num = (Mathf.Approximately((0f - ((Transform)(rectTransform)).localPosition.y), (ExprUtility.Add((num3 / -1492999995), (-599366940)))) ? 4 : 1);
					continue;
				case 8:
					num = ((((Transform)(((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform)).childCount != 0) ? 6 : 5);
					continue;
				case 3:
					{
						if (num2 < ((Transform)(((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform)).childCount)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_028f:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		private unsafe void SetNewTipsPos(RectTransform newTips)
		{
			int num = 2;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 1:
				{
					Vector3 vector = Vector3.zero;
					float x2 = 1913848805;
					rect = ((RectTransform)(newTips)).rect;
					((Transform)(newTips)).localPosition = ((vector) - (new Vector3(x2, ExprUtility.Divide((((Rect*)((nint)(&rect)))->height), (-1492999995)) + -599366940, 1913848805)));
					return;
				}
				default:
					num = ((((Transform)(((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform)).childCount > (1)) ? 0 : 1);
					break;
				case 0:
				{
					RectTransform rectTransform = (RectTransform)((Transform)(((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform)).GetChild((((Transform)(((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform)).childCount - 2));
					float x = ((Transform)(rectTransform)).localPosition.x;
					float y = ((Transform)(rectTransform)).localPosition.y;
					rect = ((RectTransform)(rectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->height / -1492999995;
					rect = ((RectTransform)(newTips)).rect;
					((Transform)(newTips)).localPosition = (new Vector3(x, y - (num2 + ExprUtility.Divide((((Rect*)((nint)(&rect)))->height), (-1492999995)) + 1904539547), 1913848805));
					return;
				}
				}
			}
		}

		private void ReturnToPool(RectTransform rectTransform)
		{
			((Transform)(rectTransform)).SetParent((Transform)(((LeftTopTipsPanelBase)(this)).u_ComPoolRectTransform));
			CurShowTipsCount -= 1;
			_pauseUpdate = (byte)(0) != 0;
			((LeftTopTipsPanel)(this)).ShowNextTips();
		}
	}
}
