namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class Item_NightScheduleTopOptionGroup : Item_NightScheduleTopOptionGroupBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public Action<INightScheduleDetailData, RectTransform> callback;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchTopOptionsAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<INightScheduleDetailData, RectTransform> callback;

			public Item_NightScheduleTopOptionGroup <>4__this;

			public List<INightScheduleDetailData> scheduleList;

			public int version;

			public System.Action matchedCallback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = <>4__this;
				try
				{
					<>c__DisplayClass10_0 CS$<>8__locals2 = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						CS$<>8__locals2 = new <>c__DisplayClass10_0();
						CS$<>8__locals2.callback = callback;
						item_NightScheduleTopOptionGroup._isMatching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					try
					{
						int num2 = ((num != 0) ? 6 : 5);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						System.Action action = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00b2;
							case 2:
								break;
							case 3:
							{
								System.Action action2 = matchedCallback;
								if (action2 == null)
								{
									action = action2;
									num2 = 2;
								}
								else
								{
									action = action2;
									num2 = 1;
								}
								continue;
							}
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<INightScheduleDetailData>)(scheduleList), (PooledUIElementCollection<Item_NightScheduleTopOption>)(item_NightScheduleTopOptionGroup._topOptionItems), (Action<INightScheduleDetailData, Item_NightScheduleTopOption, int>)(new Action<INightScheduleDetailData, Item_NightScheduleTopOption, int>(SetTopOptionData)), (RectTransform)(((Item_NightScheduleTopOptionGroupBase)(item_NightScheduleTopOptionGroup)).u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_00b2;
							case 0:
							{
								YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (version == item_NightScheduleTopOptionGroup._matchVersion && yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
								{
									num2 = 3;
									continue;
								}
								break;
							}
							case 1:
								{
									action();
									break;
								}
								IL_00b2:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((Item_NightScheduleTopOptionGroup)(item_NightScheduleTopOptionGroup)).FinishMatch();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								if (version == item_NightScheduleTopOptionGroup._matchVersion)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					void SetTopOptionData(INightScheduleDetailData data, Item_NightScheduleTopOption item, int index)
					{
						((Item_NightScheduleTopOption)(item)).SetClickNightTopOptionCallback((Action<INightScheduleDetailData, RectTransform>)(CS$<>8__locals2.callback));
						((Item_NightScheduleTopOption)(item)).SetData((INightScheduleDetailData)(data));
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
		private struct <PlayHideAnimation>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_NightScheduleTopOptionGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_NightScheduleTopOptionGroupBase)(item_NightScheduleTopOptionGroup)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleTopOptionGroup_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_011e;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011e;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011e:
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
		private struct <PlayShowAnimation>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_NightScheduleTopOptionGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005b;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_NightScheduleTopOptionGroupBase)(item_NightScheduleTopOptionGroup)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleTopOptionGroup_Show"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_005b;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_005b:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitMatchCompleted>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_NightScheduleTopOptionGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (item_NightScheduleTopOptionGroup._isMatching)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
						{
							ETTask eTTask2 = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							item_NightScheduleTopOptionGroup._matchWaiters.Add(eTTask2);
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00a0;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a0;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a0:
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

		private Action<INightScheduleDetailData, RectTransform> _clickNightTopOptionCallback;

		private PooledUIElementCollection<Item_NightScheduleTopOption> _topOptionItems;

		private const string showName = "UI_Item_ScheduleTopOptionGroup_Show";

		private const string hideName = "UI_Item_ScheduleTopOptionGroup_Hide";

		private int _matchVersion;

		private bool _isMatching;

		private readonly List<ETTask> _matchWaiters = new List<ETTask>();

		private LayoutElement _slotLayoutElement;

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)("[CultivationNightHealing][TopOptionGroup] Slot_ScheduleList1_Option 缺少 LayoutElement，无法提前固定组高度"));
					return;
				}
				_topOptionItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_NightScheduleTopOption>((UIBase)(this));
				_slotLayoutElement = ((UnityEngine.Component)(((Item_NightScheduleTopOptionGroupBase)(this)).u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot.rectTransform)).GetComponent<LayoutElement>();
				if ((UnityEngine.Object)(_slotLayoutElement) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void Update(List<INightScheduleDetailData> scheduleList, Action<INightScheduleDetailData, RectTransform> callback, System.Action matchedCallback = null)
		{
						goto __obf_state_768_default;
			__obf_state_768_3:
				_clickNightTopOptionCallback = callback;
				if ((UnityEngine.Object)(_slotLayoutElement) != (UnityEngine.Object)(null))
				{
					goto __obf_state_768_0;
				}
				goto IL_00df;
			__obf_state_768_default:
				_matchVersion += 1;
				if (scheduleList != null)
				{
					goto __obf_state_768_5;
				}
				goto IL_00d4;
			__obf_state_768_5:
				if (scheduleList.Count == 0)
				{
					goto IL_00d4;
				}
				goto __obf_state_768_3;
			__obf_state_768_4:
				((Item_NightScheduleTopOptionGroup)(this)).FinishMatch();
				((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_768_0:
				((LayoutElement)(_slotLayoutElement)).minHeight = (CultivationViewUtil.CalcTopOptionSlotHeight((scheduleList.Count)));
				goto IL_00df;
			__obf_state_768_1:
				{
					((ETTask)(((Item_NightScheduleTopOptionGroup)(this)).MatchTopOptionsAsync((List<INightScheduleDetailData>)(scheduleList), (Action<INightScheduleDetailData, RectTransform>)(callback), (_matchVersion), (System.Action)(matchedCallback)))).Coroutine();
					((TMP_Text)(((Item_NightScheduleTopOptionGroupBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((Item_NightScheduleTopOptionGroup)(this)).GetNightScheduleCategoryName((ENightScheduleCategory)((int)((INightScheduleDetailData)(scheduleList[0])).ScheduleCategory)));
					return;
				}
			IL_00df:
				goto __obf_state_768_1;
			IL_00d4:
				goto __obf_state_768_4;


		}

		[AsyncStateMachine(typeof(<MatchTopOptionsAsync>d__10))]
		private unsafe ETTask MatchTopOptionsAsync(List<INightScheduleDetailData> scheduleList, Action<INightScheduleDetailData, RectTransform> callback, int version, System.Action matchedCallback)
		{
			<MatchTopOptionsAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scheduleList = scheduleList;
			obj.callback = callback;
			obj.version = version;
			obj.matchedCallback = matchedCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void AddTopOptionBlockRoots(ClickEventPenetration penetration)
		{
			int num = 1;
			Item_NightScheduleTopOption current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_topOptionItems != null)
					{
						num = 2;
						break;
					}
					return;
				default:
					if (!(UnityEngine.Object)(penetration) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 2:
				{
					using IEnumerator<Item_NightScheduleTopOption> enumerator = _topOptionItems.GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								((ClickEventPenetration)(penetration)).AddBlockRoot((Transform)(current.OwnerRectTransform));
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 2:
								if ((UnityEngine.Object)(current.OwnerRectTransform) != (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitMatchCompleted>d__12))]
		public unsafe ETTask WaitMatchCompleted()
		{
			<WaitMatchCompleted>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void FinishMatch()
		{
			int num = 3;
			ETTask[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					array = _matchWaiters.ToArray();
					_matchWaiters.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001e;
				case 2:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					{
						((ETTask)(array[num2])).SetResult();
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				_isMatching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (_matchWaiters.Count != 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private string GetNightScheduleCategoryName(ENightScheduleCategory scheduleType)
		{
			int num = ((scheduleType == ENightScheduleCategory.Emotion) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					if (scheduleType == (ENightScheduleCategory)(1))
					{
						break;
					}
					return "未配置";
				case 0:
					return Lang.GetText((300635), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				default:
					return Lang.GetText((300634), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				num = 0;
			}
		}

		public void PrepareShowAnimation()
		{
			((UIAnimationAdapter)(((Item_NightScheduleTopOptionGroupBase)(this)).u_ComUIAnimationAdapter)).StopAll();
			((UIAnimationAdapter)(((Item_NightScheduleTopOptionGroupBase)(this)).u_ComUIAnimationAdapter)).SampleCustomAnimEvent((string)("ClickTopOption_Show"), (1913848805));
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__16))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__17))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
