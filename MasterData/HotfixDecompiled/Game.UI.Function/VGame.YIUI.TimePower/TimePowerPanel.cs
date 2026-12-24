namespace VGame.YIUI.TimePower
{
	[PanelEvent]
	public sealed class TimePowerPanel : TimePowerPanelBase, IYIUIOpen<long, long>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TimePowerPanel <>4__this;

			public long p1;

			public long p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TimePowerPanel timePowerPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask2 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							flag = (byte)(0) != 0;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
						{
							((ETTask)(eTTask2)).GetResult();
							long num3 = ((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).PlayerComp())).GetMaxEnergyCount();
							((TMP_Text)(((TimePowerPanelBase)(timePowerPanel)).u_ComTextLimitNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("/{0}"), (num3)));
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(int, int)>)(((TimePowerPanel)(timePowerPanel)).TwoNumberToTupleList((p1), (p2))), (PooledUIElementCollection<TimePowerItem>)(timePowerPanel.timePowerItems), (Action<(int, int), TimePowerItem, int>)(new Action<(int, int), TimePowerItem, int>(timePowerPanel.SetData)), (RectTransform)(((TimePowerPanelBase)(timePowerPanel)).u_ComW_LabelRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_006b;
						}
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 5:
							num2 = ((((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed) ? 9 : 0);
							continue;
						case 3:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b8;
						case 6:
							eTTask2 = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b8;
						default:
							num2 = ((num == (1)) ? 7 : 6);
							continue;
						case 0:
							{
								((Transform)(((TMP_Text)(((TimePowerPanelBase)(timePowerPanel)).u_ComTextLimitNumTextMeshProUGUI)).rectTransform)).SetAsLastSibling();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00b8:
							num2 = 8;
							continue;
							IL_006b:
							num2 = 5;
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

		private PooledUIElementCollection<TimePowerItem> timePowerItems;

		protected override void Initialize()
		{
			timePowerItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<TimePowerItem>((UIBase)(this));
		}

		protected override void OnDestroy()
		{
			int num = 1;
			PooledUIElementCollection<TimePowerItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((PooledUIElementCollection<TimePowerItem>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 2:
					timePowerItems = null;
					return;
				}
				PooledUIElementCollection<TimePowerItem> pooledUIElementCollection2 = timePowerItems;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 3;
				}
			}
		}

		protected override void OnEventClickCloseAction()
		{
			int num = 0;
			TimePowerItem current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (timePowerItems != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
				{
					using (IEnumerator<TimePowerItem> enumerator = timePowerItems.GetEnumerator())
					{
						while (true)
						{
							IL_005b:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0047;
									}
									num = 1;
									continue;
								case 0:
									((TimePowerItem)(current)).StopAnimation();
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_005b;
								continue;
								end_IL_0047:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_001e:
				num = 1;
			}
			switch (0)
			{
			}
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__4))]
		public unsafe ETTask<bool> OnOpen(long p1, long p2)
		{
			<OnOpen>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private List<(int org, int target)> TwoNumberToTupleList(long org, long final)
		{
			List<(int, int)> list = default;
			List<int> list2 = default;
			List<int> list3 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_173_default;
			__obf_state_173_default:
				list = new List<(int, int)>();
				list2 = TimePowerPanel.NumberToList((org));
				list3 = TimePowerPanel.NumberToList((final));
				num4 = list3.Count - list2.Count;
				if (num4 > 0)
				{
					goto __obf_state_173_1;
				}
				goto IL_0136;
			__obf_state_173_4:
				if (num3 >= num4)
				{
					goto IL_0136;
				}
				goto __obf_state_173_2;
			__obf_state_173_2:
				list2.Insert(ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)));
				num3 += 1;
				goto IL_0106;
			__obf_state_173_5:
				if (num2 < list3.Count)
				{
					goto __obf_state_173_3;
				}
				return list;
			__obf_state_173_0:
				num2 = 0;
				goto IL_002c;
			__obf_state_173_1:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0106;
			__obf_state_173_3:
				{
					list.Add((list2[num2], list3[num2]));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_173_5;
			IL_0136:
				goto __obf_state_173_0;
			IL_0106:
				goto __obf_state_173_4;


		}

		private static List<int> NumberToList(long value)
		{
			int num = ((value != 0L) ? 4 : 2);
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list.Add((int)(value % (10)));
					value = ExprUtility.Divide((value), (10));
					goto IL_0024;
				case 4:
					list = new List<int>();
					goto IL_0024;
				case 1:
					num = ((value > 0) ? 3 : 0);
					break;
				default:
					return new List<int> { 0 };
				case 0:
					{
						list.Reverse();
						return list;
					}
					IL_0024:
					num = 1;
					break;
				}
			}
		}

		private void SetData((int org, int target) value, TimePowerItem item, int idx)
		{
			((TimePowerItem)(item)).SetItemData((value));
		}
	}
}
