namespace VGame.YIUI.Achievement
{
	public sealed class StoryView : StoryViewBase, IYIUIOpen<List<AchievementItemData>, int, int, string, int>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((VGame.YIUI.Achievement.StoryView)(storyView)).PlayListHideAnimAsync());
								list.Add(((UIBase)(storyView)).PlayByCustomAnimEvent((string)("ClickHide")));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00d5;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00d5;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00d5:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0192;
								}
								break;
							case 1:
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0192:
							num2 = 1;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<_taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<_taskList>5__2 = default;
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007f:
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
		private struct <OnOpen>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryView <>4__this;

			public List<AchievementItemData> _achievementItemDatas;

			public int cur;

			public int target;

			public string tabName;

			public int redDotKey;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((VGame.YIUI.Achievement.StoryView)(storyView)).InitializeData((List<AchievementItemData>)(_achievementItemDatas), (cur), (target), (string)(tabName), (redDotKey));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_010b;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_010b:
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
		private struct <OnOpenTween>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIBase)(storyView)).PlayByCustomAnimEvent((string)("ClickShow")))).Coroutine();
								((ETTask)(((UIBase)(storyView)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
								((VGame.YIUI.Achievement.StoryView)(storyView)).PlayListShowAnim();
								break;
							}
							IL_00bb:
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

		private const string AnimEventClickShow = "ClickShow";

		private const string AnimEventClickHide = "ClickHide";

		private YIUILoopScroll<AchievementItemData, AchievementItem> _loopScroll;

		private List<AchievementItemData> achievementItemDatas;

		private int _currentRedDotKey;

		protected override void Initialize()
		{
			_loopScroll = new YIUILoopScroll<AchievementItemData, AchievementItem>(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, ItemRenderer);
			((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataCurrentNum)).AddValueChangeAction((Action<int, int>)(new Action<int, int>(OnCurrentNumChanged)));
		}

		private void InitializeData(List<AchievementItemData> _achievementItemDatas, int cur, int target, string tabName, int redDotKey)
		{
			_currentRedDotKey = redDotKey;
			achievementItemDatas = _achievementItemDatas;
			((YIUILoopScroll<AchievementItemData, AchievementItem>)(_loopScroll)).SetDataRefresh((IList<AchievementItemData>)(achievementItemDatas));
			((VGame.YIUI.Achievement.StoryView)(this)).SetVisibleItemRootsActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataNeedNum)).SetValue((target), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
			((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataCurrentNum)).SetValue((cur), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
			((TMP_Text)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(tabName);
			AchievementRedPointHelper.RefreshRedPoint((_currentRedDotKey), (List<AchievementItemData>)(achievementItemDatas));
		}

		public void RefreshOpened(List<AchievementItemData> data, int cur, int target)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_loopScroll == null || data == null)
					{
						return;
					}
					break;
				case 0:
					achievementItemDatas = data;
					((YIUILoopScroll<AchievementItemData, AchievementItem>)(_loopScroll)).SetDataRefresh((IList<AchievementItemData>)(achievementItemDatas));
					((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataNeedNum)).SetValue((target), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataCurrentNum)).SetValue((cur), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					AchievementRedPointHelper.RefreshRedPoint((_currentRedDotKey), (List<AchievementItemData>)(achievementItemDatas));
					return;
				}
				num = 0;
			}
		}

		private void PlayListShowAnim()
		{
			int num = 0;
			YIUILoopScroll<AchievementItemData, AchievementItem> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ETTask)(((YIUILoopScroll<AchievementItemData, AchievementItem>)(yIUILoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				((VGame.YIUI.Achievement.StoryView)(this)).SetVisibleItemRootsActive((((byte)(1))) != 0);
				YIUILoopScroll<AchievementItemData, AchievementItem> loopScroll = _loopScroll;
				if (loopScroll == null)
				{
					yIUILoopScroll = loopScroll;
					num = 1;
				}
				else
				{
					yIUILoopScroll = loopScroll;
					num = 2;
				}
			}
		}

		private ETTask PlayListHideAnimAsync()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((YIUILoopScroll<AchievementItemData, AchievementItem>)(_loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (((byte)(0))) != 0);
				case 0:
					return ETTask.CompletedTask;
				}
				num = ((_loopScroll != null) ? 1 : 0);
			}
		}

		private void SetVisibleItemRootsActive(bool active)
		{
			int num = 4;
			int num2 = default;
			AchievementItem achievementItem = default;
			GameObject gameObject = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					num2 = ((YIUILoopScroll<AchievementItemData, AchievementItem>)(_loopScroll)).ItemStart;
					goto IL_00e3;
				case 5:
					obj2 = null;
					break;
				case 8:
					num2 += 1;
					goto IL_00e3;
				case 6:
					obj2 = achievementItem.OwnerGameObject;
					break;
				case 0:
				{
					AchievementItem achievementItem2 = ((YIUILoopScroll<AchievementItemData, AchievementItem>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (achievementItem2 == null)
					{
						achievementItem = achievementItem2;
						num = 5;
					}
					else
					{
						achievementItem = achievementItem2;
						num = 6;
					}
					continue;
				}
				default:
					if (_loopScroll != null)
					{
						num = 1;
						continue;
					}
					return;
				case 7:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0050;
				case 3:
					if (num2 >= ((YIUILoopScroll<AchievementItemData, AchievementItem>)(_loopScroll)).ItemEnd)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					{
						gameObject = (GameObject)obj;
						if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
						{
							num = 7;
							continue;
						}
						goto IL_0050;
					}
					IL_0050:
					num = 8;
					continue;
					IL_00e3:
					num = 3;
					continue;
				}
				obj = obj2;
				num = 2;
			}
		}

		public void OnCurrentNumChanged(int newNum, int oldNum)
		{
			((UnityEngine.UI.Slider)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_ComSliderItemSlider)).value = ((float)((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataCurrentNum)).GetValue() / (float)((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataNeedNum)).GetValue());
		}

		public void ItemRenderer(int index, AchievementItemData data, AchievementItem item, bool select)
		{
			((AchievementItem)(item)).UpdateData((AchievementItemData)(data));
			item.GetAwardChanged = ChangeValueInvoke;
		}

		private void ChangeValueInvoke(ZoneAchievementInfo achieve)
		{
			if (achieve == null)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			int num4 = default;
			AchievementPanel achievementPanel = default;
			AchievementItemData achievementItemData = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += 1;
					goto IL_0059;
				case 9:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0260;
				case 5:
					AchievementItemData.SortForDisplay((List<AchievementItemData>)(achievementItemDatas));
					((YIUILoopScroll<AchievementItemData, AchievementItem>)(_loopScroll)).SetDataRefresh((IList<AchievementItemData>)(achievementItemDatas));
					((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataCurrentNum)).SetValue((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					AchievementRedPointHelper.RefreshRedPoint((_currentRedDotKey), (List<AchievementItemData>)(achievementItemDatas));
					achievementPanel = ((BaseView)(this)).Owner as AchievementPanel;
					if (achievementPanel != null)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0260;
				case 11:
					achievementItemData = achievementItemDatas[num3];
					if (achievementItemData.Status != (AchievementItemStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_014b;
				case 1:
					if (achievementItemDatas[num4].AchievementID == ((ZoneAchievementInfo)(achieve)).AchieveId)
					{
						num = 12;
						break;
					}
					goto IL_0254;
				default:
					if (achievementItemDatas != null)
					{
						num = 6;
						break;
					}
					return;
				case 13:
					if (achievementItemData.Status != (AchievementItemStatus)2)
					{
						goto IL_0059;
					}
					goto IL_014b;
				case 4:
					((AchievementPanel)(achievementPanel)).OnAchievementClaimed();
					return;
				case 3:
					num = ((num4 < achievementItemDatas.Count) ? 1 : 7);
					break;
				case 10:
					num = ((num3 >= achievementItemDatas.Count) ? 5 : 11);
					break;
				case 0:
					num3 += 1;
					goto IL_01e5;
				case 12:
					((AchievementItemData)(achievementItemDatas[num4])).ApplyServerInfo((ZoneAchievementInfo)(achieve));
					goto IL_0254;
				case 7:
					{
						num2 = 0;
						num3 = 0;
						goto IL_01e5;
					}
					IL_01e5:
					num = 10;
					break;
					IL_014b:
					num = 8;
					break;
					IL_0059:
					num = 0;
					break;
					IL_0260:
					num = 3;
					break;
					IL_0254:
					num = 9;
					break;
				}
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
			((UIDataValueBase<int>)(((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataCurrentNum)).RemoveValueChangeAction((Action<int, int>)(new Action<int, int>(OnCurrentNumChanged)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__19))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__20))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask PlayHideWithListAsync()
		{
			return ((BaseWindow)(this)).OnCloseTween();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__22))]
		public unsafe ETTask<bool> OnOpen(List<AchievementItemData> _achievementItemDatas, int cur, int target, string tabName, int redDotKey)
		{
			<OnOpen>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj._achievementItemDatas = _achievementItemDatas;
			obj.cur = cur;
			obj.target = target;
			obj.tabName = tabName;
			obj.redDotKey = redDotKey;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Prewarm(List<AchievementItemData> data, int cur, int target, string tabName, int redDotKey)
		{
			((VGame.YIUI.Achievement.StoryView)(this)).InitializeData((List<AchievementItemData>)(data), (cur), (target), (string)(tabName), (redDotKey));
		}
	}
}
