namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_ScheduleTopOptionGroup : Item_ScheduleTopOptionGroupBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public Action<IScheduleDetailData, RectTransform> callback;

			internal void <MatchTopOptionsAsync>b__0(IScheduleDetailData data, Item_ScheduleTopOption item, int idx)
			{
				((Item_ScheduleTopOption)(item)).Update((IScheduleDetailData)(data), (Action<IScheduleDetailData, RectTransform>)(callback));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchTopOptionsAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<IScheduleDetailData, RectTransform> callback;

			public Item_ScheduleTopOptionGroup <>4__this;

			public List<IScheduleDetailData> scheduleList;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = <>4__this;
				try
				{
					<>c__DisplayClass11_0 obj = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						obj = new <>c__DisplayClass11_0();
						obj.callback = callback;
						item_ScheduleTopOptionGroup._isMatching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ac;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<IScheduleDetailData>)(scheduleList), (PooledUIElementCollection<Item_ScheduleTopOption>)(item_ScheduleTopOptionGroup._topOptionItems), (Action<IScheduleDetailData, Item_ScheduleTopOption, int>)(new Action<IScheduleDetailData, Item_ScheduleTopOption, int>(obj.<MatchTopOptionsAsync>b__0)), (RectTransform)(((Item_ScheduleTopOptionGroupBase)(item_ScheduleTopOptionGroup)).u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00ac;
							case 3:
								{
									((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
									break;
								}
								IL_00ac:
								num2 = 3;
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
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								if (version == item_ScheduleTopOptionGroup._matchVersion)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								((Item_ScheduleTopOptionGroup)(item_ScheduleTopOptionGroup)).FinishMatch();
								break;
							}
							break;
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
		private struct <PlayHideAnimation>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleTopOptionGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_ScheduleTopOptionGroupBase)(item_ScheduleTopOptionGroup)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleTopOptionGroup_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0078;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0078:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ScheduleTopOptionGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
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
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_ScheduleTopOptionGroupBase)(item_ScheduleTopOptionGroup)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleTopOptionGroup_Show"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
							num2 = 0;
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

			public Item_ScheduleTopOptionGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ScheduleTopOptionGroup item_ScheduleTopOptionGroup = <>4__this;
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
							if (item_ScheduleTopOptionGroup._isMatching)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
						{
							ETTask eTTask2 = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							item_ScheduleTopOptionGroup._matchWaiters.Add(eTTask2);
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

		private Action<IScheduleDetailData, RectTransform> _clickTopOptionCallback;

		private Action<INightScheduleDetailData, RectTransform> _clickNightTopOptionCallback;

		private PooledUIElementCollection<Item_ScheduleTopOption> _topOptionItems;

		private const string showName = "UI_Item_ScheduleTopOptionGroup_Show";

		private const string hideName = "UI_Item_ScheduleTopOptionGroup_Hide";

		private int _matchVersion;

		private bool _isMatching;

		private readonly List<ETTask> _matchWaiters = new List<ETTask>();

		private LayoutElement _slotLayoutElement;

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)("[CultivationSchedule][TopOptionGroup] Slot_ScheduleList1_Option 缺少 LayoutElement，无法提前固定组高度"));
					return;
				}
				_topOptionItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ScheduleTopOption>((UIBase)(this));
				_slotLayoutElement = ((UnityEngine.Component)(((Item_ScheduleTopOptionGroupBase)(this)).u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot.rectTransform)).GetComponent<LayoutElement>();
				if ((UnityEngine.Object)(_slotLayoutElement) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void Update(List<IScheduleDetailData> scheduleList, Action<IScheduleDetailData, RectTransform> callback)
		{
						goto __obf_state_759_default;
			__obf_state_759_1:
				if (scheduleList.Count == 0)
				{
					goto IL_0026;
				}
				goto __obf_state_759_3;
			__obf_state_759_3:
				_clickTopOptionCallback = callback;
				if ((UnityEngine.Object)(_slotLayoutElement) != (UnityEngine.Object)(null))
				{
					goto __obf_state_759_0;
				}
				goto IL_00d6;
			__obf_state_759_default:
				_matchVersion += 1;
				if (scheduleList != null)
				{
					goto __obf_state_759_1;
				}
				goto IL_0026;
			__obf_state_759_4:
				((Item_ScheduleTopOptionGroup)(this)).FinishMatch();
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_759_0:
				((LayoutElement)(_slotLayoutElement)).minHeight = (CultivationViewUtil.CalcTopOptionSlotHeight((scheduleList.Count)));
				goto IL_00d6;
			__obf_state_759_5:
				{
					((ETTask)(((Item_ScheduleTopOptionGroup)(this)).MatchTopOptionsAsync((List<IScheduleDetailData>)(scheduleList), (Action<IScheduleDetailData, RectTransform>)(callback), (_matchVersion)))).Coroutine();
					((TMP_Text)(((Item_ScheduleTopOptionGroupBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((Item_ScheduleTopOptionGroup)(this)).GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(scheduleList[ExprUtility.Multiply((-1691519837), (0))])).ScheduleType)));
					return;
				}
			IL_0026:
				goto __obf_state_759_4;
			IL_00d6:
				goto __obf_state_759_5;


		}

		[AsyncStateMachine(typeof(<MatchTopOptionsAsync>d__11))]
		private unsafe ETTask MatchTopOptionsAsync(List<IScheduleDetailData> scheduleList, Action<IScheduleDetailData, RectTransform> callback, int version)
		{
			<MatchTopOptionsAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scheduleList = scheduleList;
			obj.callback = callback;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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
			int num = 1;
			ETTask[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					array = _matchWaiters.ToArray();
					_matchWaiters.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004c;
				case 2:
					((ETTask)(array[num2])).SetResult();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004c;
				case 0:
					{
						if (num2 >= array.Length)
						{
							return;
						}
						num = 2;
						continue;
					}
					IL_004c:
					num = 0;
					continue;
				}
				_isMatching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (_matchWaiters.Count == 0)
				{
					return;
				}
				num = 3;
			}
		}

		private string GetScheduleCategoryName(cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationScheduleTypeCategory>.Enumerator enumerator = ((TbCultivationScheduleTypeCategory)(((Tables)(CfgManager.tables)).TbCultivationScheduleTypeCategory)).DataList.GetEnumerator();
				try
				{
					string text = default;
					CCultivationScheduleTypeCategory current = default;
					while (true)
					{
						IL_006a:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 1:
								text = Lang.GetText((((CCultivationScheduleTypeCategory)(current)).TextID), (((byte)(0))) != 0);
								num = ((!string.IsNullOrEmpty(text)) ? 2 : 3);
								continue;
							case 3:
								return ((CCultivationScheduleTypeCategory)(current)).DefaultText;
							case 2:
								return text;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_004d;
							}
							current = enumerator.Current;
							if (((CCultivationScheduleTypeCategory)(current)).ScheduleTypes.Contains(scheduleType))
							{
								num = 1;
								continue;
							}
							goto IL_006a;
							continue;
							end_IL_004d:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return "未配置";
			}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__15))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__16))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public Item_ScheduleTopOption GetTopOption(cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<Item_ScheduleTopOption> enumerator = _topOptionItems.GetEnumerator())
				{
					Item_ScheduleTopOption current = default;
					while (true)
					{
						IL_005e:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_002e;
							case 2:
								return current;
							}
							current = enumerator.Current;
							if (((Item_ScheduleTopOption)(current)).GetScheduleType() == scheduleType)
							{
								num = 2;
								continue;
							}
							goto IL_005e;
							continue;
							end_IL_002e:
							break;
						}
						break;
					}
				}
				return null;
			}
			}
		}
	}
}
