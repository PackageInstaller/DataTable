namespace VGame.YIUI.ActivityCenter
{
	public sealed class SevenLogin2Activity : SevenLogin2ActivityBase, IActivity
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass27_0
		{
			public List<(string title, string content)> contentList;

			internal void <OnEventClickAction>b__0(object o)
			{
				int num = 0;
				ScrollRulesGroup scrollRulesGroup = default;
				while (true)
				{
					switch (num)
					{
					default:
						scrollRulesGroup = o as ScrollRulesGroup;
						if (scrollRulesGroup != null)
						{
							break;
						}
						return;
					case 1:
						((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
						return;
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnItemClick>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public SevenLogin2Activity <>4__this;

			public int taskId;

			private ActivityCenterComponent <comp>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SevenLogin2Activity sevenLogin2Activity = <>4__this;
				try
				{
					int num2 = 0;
					ETTask awaiter = default;
					ETTask<bool> awaiter2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 1;
								continue;
							}
							break;
						case 4:
							<comp>5__2 = ((SevenLogin2Activity)(sevenLogin2Activity)).GetActivityCenter();
							if (<comp>5__2 == null)
							{
								goto end_IL_0032;
							}
							num2 = 3;
							continue;
						case 5:
							if (sevenLogin2Activity.m_Data == null)
							{
								goto end_IL_0032;
							}
							num2 = 2;
							continue;
						case 3:
							sevenLogin2Activity.m_Claiming = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 2:
							if (!((SevenLogin2Activity)(sevenLogin2Activity)).CanClaim((taskId)))
							{
								goto end_IL_0032;
							}
							num2 = 4;
							continue;
						case 1:
							if (!sevenLogin2Activity.m_Claiming)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0032;
						}
						try
						{
							num2 = ((num != 0) ? 3 : 8);
							while (true)
							{
								switch (num2)
								{
								case 7:
									((ETTask)(awaiter)).GetResult();
									((SevenLogin2Activity)(sevenLogin2Activity)).CloseRedDotIfAllClaimed((ActivityCenterComponent)(<comp>5__2));
									goto end_IL_0128;
								default:
									num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 4);
									break;
								case 1:
									if (((ETTask<bool>)(awaiter2)).GetResult())
									{
										num2 = 0;
										break;
									}
									goto end_IL_0128;
								case 6:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								case 2:
									num = (<>1__state = 1);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								case 5:
									awaiter2 = ((ETTask<bool>)(((ActivityCenterComponent)(<comp>5__2)).ClaimActTaskReward((sevenLogin2Activity.m_Data.ActId), (taskId)))).GetAwaiter();
									if (!((ETTask<bool>)(awaiter2)).IsCompleted)
									{
										num2 = 6;
										break;
									}
									goto IL_0287;
								case 4:
									awaiter = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0192;
								case 8:
									awaiter2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0287;
								case 0:
									{
										awaiter = ((ETTask)(((SevenLogin2Activity)(sevenLogin2Activity)).RefreshAllAsync())).GetAwaiter();
										if (!((ETTask)(awaiter)).IsCompleted)
										{
											num2 = 2;
											break;
										}
										goto IL_0192;
									}
									IL_0192:
									num2 = 7;
									break;
									IL_0287:
									num2 = 1;
									break;
								}
								continue;
								end_IL_0128:
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									sevenLogin2Activity.m_Claiming = (byte)(0) != 0;
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0032:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<comp>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByAnimEventHide>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SevenLogin2Activity <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SevenLogin2Activity sevenLogin2Activity = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<>7__wrap1 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((SevenLogin2Activity)(sevenLogin2Activity)).<>n__1());
								list.Add(((SevenLogin2Activity)(sevenLogin2Activity)).PlayItemsAsync((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525)))));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0144;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0144;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0144:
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_01b4;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01b4:
							num2 = 1;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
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
		private struct <PlayByAnimEventShow>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SevenLogin2Activity <>4__this;

			private ETTask <shell>5__2;

			private object <>u__1;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SevenLogin2Activity sevenLogin2Activity = <>4__this;
				try
				{
					ETTask eTTask = default;
					List<ETTask> list = default;
					ETTask refreshTask = default;
					int num2;
					switch (num)
					{
					case 1:
						num2 = 8;
						goto IL_0037;
					default:
						num2 = 10;
						goto IL_0037;
					case 0:
						num2 = 2;
						goto IL_0037;
					case 2:
						break;
						IL_0037:
						while (true)
						{
							switch (num2)
							{
							case 5:
								eTTask = ((ETTask)(<shell>5__2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_0253;
							default:
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30148), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
								<shell>5__2 = ((SevenLogin2Activity)(sevenLogin2Activity)).<>n__0();
								if (sevenLogin2Activity.m_Items != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0319;
							case 11:
								if (!(UnityEngine.Object)(sevenLogin2Activity.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_027d;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a7;
							case 0:
								<>7__wrap2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
								break;
							case 9:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0253;
							case 4:
								if (!((GameObject)(sevenLogin2Activity.OwnerGameObject)).activeInHierarchy)
								{
									goto IL_027d;
								}
								num2 = 0;
								continue;
							case 1:
								if (((PooledUIElementCollection<Item_SevenLogin_3>)(sevenLogin2Activity.m_Items)).Count != 0)
								{
									goto IL_009e;
								}
								goto IL_0319;
							case 3:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0037;
							case 12:
								refreshTask = sevenLogin2Activity.m_RefreshTask;
								if (refreshTask != null)
								{
									num2 = 13;
									continue;
								}
								goto IL_009e;
							case 7:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 13:
								eTTask = ((ETTask)(refreshTask)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_00a7;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									goto IL_009e;
								}
								IL_0253:
								num2 = 3;
								continue;
								IL_009e:
								num2 = 11;
								continue;
								IL_0319:
								num2 = 12;
								continue;
								IL_00a7:
								num2 = 6;
								continue;
								IL_027d:
								num2 = 5;
								continue;
							}
							goto end_IL_016d;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
						end_IL_016d:
						break;
					}
					try
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03a4;
							case 1:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								list.Add(<shell>5__2);
								list.Add(((SevenLogin2Activity)(sevenLogin2Activity)).PlayItemsAsync((UIAnimationAdapter.UIAnimEvent)(0)));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_03a4;
							default:
								num2 = ((num == 2) ? 3 : 2);
								continue;
							case 4:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_03a4:
								num2 = 4;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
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
					switch (0)
					{
					default:
						<>7__wrap2 = default;
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<shell>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<shell>5__2 = null;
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
		private struct <RefreshAllAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SevenLogin2Activity <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SevenLogin2Activity sevenLogin2Activity = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					List<SevenLoginDayData> list2 = default;
					while (true)
					{
						List<SevenLoginDayData> list;
						switch (num2)
						{
						case 5:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<SevenLoginDayData>)(list2), (PooledUIElementCollection<Item_SevenLogin_3>)(sevenLogin2Activity.m_Items), (Action<SevenLoginDayData, Item_SevenLogin_3, int>)(new Action<SevenLoginDayData, Item_SevenLogin_3, int>(sevenLogin2Activity.SetItem)), (RectTransform)(((SevenLogin2ActivityBase)(sevenLogin2Activity)).u_ComGroup_ItemYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b3;
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b3;
						case 2:
							list = list2;
							Log.LogWarning((string)("[Act][SevenLogin2] 详情无任务数据 actId={0}"), (sevenLogin2Activity.m_Data.ActId));
							goto IL_01a5;
						default:
							if (sevenLogin2Activity.m_Data == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 6:
							list = SevenLoginDataHelper.Build((ZoneActClientDetailInfo)(sevenLogin2Activity.m_Data.Detail));
							if (list.Count == 0)
							{
								list2 = list;
								num2 = 2;
								continue;
							}
							goto IL_01a5;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_00b3:
							num2 = 0;
							continue;
							IL_01a5:
							list2 = list;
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

		private PooledUIElementCollection<Item_SevenLogin_3> m_Items;

		private ActivityData m_Data;

		private Action<int> m_ItemClick;

		private bool m_Claiming;

		private int m_CountdownGuid;

		private CountDownMgr.TimerCallback m_CountdownTick;

		private ETTask m_RefreshTask;

		protected override void Initialize()
		{
			m_ItemClick = OnItemClick;
			m_CountdownTick = OnCountdownTick;
			m_Items = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SevenLogin_3>((UIBase)(this));
		}

		protected override void OnEnable()
		{
			((SevenLogin2Activity)(this)).StartCountdown();
		}

		protected override void OnDisable()
		{
			((SevenLogin2Activity)(this)).StopCountdown();
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__10))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventHide>d__11))]
		public unsafe override ETTask PlayByAnimEventHide()
		{
			<PlayByAnimEventHide>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask OnOpen()
		{
			return ETTask.CompletedTask;
		}

		public void SetActivity(ActivityData data)
		{
			int num = 2;
			SevenLogin2Activity sevenLogin2Activity3 = default;
			SevenLogin2Activity sevenLogin2Activity = default;
			object obj = default;
			while (true)
			{
				SevenLogin2Activity sevenLogin2Activity2;
				object obj2;
				switch (num)
				{
				case 3:
					sevenLogin2Activity2 = sevenLogin2Activity3;
					obj2 = null;
					goto IL_0052;
				case 1:
					sevenLogin2Activity2 = sevenLogin2Activity3;
					obj2 = data.Skin;
					goto IL_0052;
				case 0:
					{
						ActivitySkinApplier.ApplyViewSkin((BaseComponent)(sevenLogin2Activity), (ActivitySkin)(obj));
						((SevenLogin2Activity)(this)).RefreshSubTitle();
						((SevenLogin2Activity)(this)).RefreshAll();
						((SevenLogin2Activity)(this)).StartCountdown();
						return;
					}
					IL_0052:
					obj = obj2;
					sevenLogin2Activity = sevenLogin2Activity2;
					num = 0;
					continue;
				}
				m_Data = data;
				if (data == null)
				{
					sevenLogin2Activity3 = this;
					num = 3;
				}
				else
				{
					sevenLogin2Activity3 = this;
					num = 1;
				}
			}
		}

		public void RefreshAll()
		{
			m_RefreshTask = ((SevenLogin2Activity)(this)).RefreshAllAsync();
		}

		[AsyncStateMachine(typeof(<RefreshAllAsync>d__15))]
		private unsafe ETTask RefreshAllAsync()
		{
			<RefreshAllAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetItem(SevenLoginDayData data, Item_SevenLogin_3 item, int index)
		{
			((Item_SevenLogin_3)(item)).SetData((SevenLoginDayData)(data), (Action<int>)(m_ItemClick));
		}

		private ETTask PlayItemsAsync(UIAnimationAdapter.UIAnimEvent animEvent)
		{
						goto __obf_state_1128_default;
			__obf_state_1128_2:
				return ETTask.CompletedTask;
			__obf_state_1128_default:
				if (m_Items != null)
				{
					goto __obf_state_1128_1;
				}
				goto IL_0065;
			__obf_state_1128_1:
				if (!(UnityEngine.Object)(((SevenLogin2ActivityBase)(this)).u_ComGroup_ItemYIUIMatchUIElementSlot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1128_0;
				}
				goto IL_0065;
			__obf_state_1128_0:
				{
					return YIUIMatchUIElementHelper.PlayElementsAnimAsync((IReadOnlyList<Item_SevenLogin_3>)(m_Items), (RectTransform)(((SevenLogin2ActivityBase)(this)).u_ComGroup_ItemYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)((int)animEvent));
				}
			IL_0065:
				goto __obf_state_1128_2;


		}

		private unsafe void StartCountdown()
		{
			int num = 1;
			long num2 = default;
			CActConfig cfg = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((CActConfig)(cfg)).EndTime * (1000) - TimeHelper.ServerNow();
					if (num2 > 0)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					cfg = m_Data.Cfg;
					if (cfg == null)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					if (!((ActivityData)(m_Data)).IsPermanent)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if (((CActConfig)(cfg)).EndTime <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref m_CountdownGuid, ((num2 + 999) / ExprUtility.Multiply((654786763), (-1431824712))), (-690150853), (CountDownMgr.TimerCallback)(m_CountdownTick), (((byte)(0))) != 0);
					return;
				}
				((SevenLogin2Activity)(this)).StopCountdown();
				((SevenLogin2Activity)(this)).RefreshCountdownText();
				if (m_Data != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void StopCountdown()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_CountdownGuid == 0)
					{
						return;
					}
					break;
				case 0:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref m_CountdownGuid);
					return;
				}
				num = 0;
			}
		}

		private void OnCountdownTick(double residueTime, double elapseTime, double totalTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((SevenLogin2Activity)(this)).RefreshCountdownText();
					if (residueTime <= 1124146265)
					{
						break;
					}
					return;
				case 0:
					((SevenLogin2Activity)(this)).StopCountdown();
					return;
				}
				num = 0;
			}
		}

		private void RefreshSubTitle()
		{
			int num = 9;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num4 = default;
			ActivityData activityData = default;
			int num3 = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				object obj2;
				int num2;
				switch (num)
				{
				case 5:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((num4), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0137;
				case 7:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_0137;
				case 3:
					obj2 = activityData.Skin;
					goto IL_0104;
				case 4:
				{
					num4 = num3;
					TextMeshProUGUI textMeshProUGUI4 = ((SevenLogin2ActivityBase)(this)).u_ComTxt_TipTextMeshProUGUI;
					if (num4 <= 0)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 7;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 5;
					}
					break;
				}
				case 1:
					obj2 = null;
					goto IL_0104;
				case 6:
					num = ((obj3 != null) ? 8 : 2);
					break;
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 1;
					}
					else
					{
						activityData = data;
						num = 3;
					}
					break;
				}
				case 2:
					num2 = 0;
					goto IL_0110;
				case 8:
					num2 = m_Data.Skin.SubDescId;
					goto IL_0110;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0110:
					num3 = num2;
					num = 4;
					break;
					IL_0137:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
					IL_0104:
					obj3 = obj2;
					num = 6;
					break;
				}
			}
		}

		private void RefreshCountdownText()
		{
			((TMP_Text)(((SevenLogin2ActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(ActivityTimeText.Get((ActivityData)(m_Data)));
		}

		[AsyncStateMachine(typeof(<OnItemClick>d__23))]
		private void OnItemClick(int taskId)
		{
			<OnItemClick>d__23 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.taskId = taskId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void CloseRedDotIfAllClaimed(ActivityCenterComponent comp)
		{
			if (comp == null)
			{
				return;
			}
			ActivityData activityData = default;
						goto __obf_state_1129_default;
			__obf_state_1129_1:
				if (!((ActivityCenterComponent)(comp)).HasClaimableTask((ActivityData)(activityData)))
				{
					goto __obf_state_1129_0;
				}
				return;
			__obf_state_1129_0:
				((ActivityCenterComponent)(comp)).CloseActRedDot((activityData.ActId));
				return;
			__obf_state_1129_default:
				if (m_Data != null)
				{
					goto __obf_state_1129_2;
				}
				return;
			__obf_state_1129_2:
				activityData = ((ActivityCenterComponent)(comp)).GetActivity((m_Data.ActId));
				if (activityData != null)
				{
					goto __obf_state_1129_1;
				}
				return;


		}

		private bool CanClaim(int taskId)
		{
			int num = 5;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj3 = default;
			object obj5 = default;
			int? num3 = default;
			object obj2 = default;
			ActivityData activityData = default;
			ActivityData activityData2 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			EnumComRewardStatus enumComRewardStatus = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				object obj4;
				int? num2;
				object obj;
				switch (num)
				{
				case 4:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj3;
					num = ((repeatedField != null) ? 6 : 1);
					break;
				case 7:
					Log.LogWarning((string)(obj5), (num3), (taskId));
					return (byte)(0) != 0;
				case 3:
					obj4 = obj2;
					num2 = activityData.ActId;
					goto IL_014d;
				case 8:
					obj4 = obj2;
					num2 = null;
					goto IL_014d;
				case 9:
					obj = null;
					goto IL_011f;
				default:
				{
					ActivityData data2 = m_Data;
					if (data2 == null)
					{
						activityData2 = data2;
						num = 2;
					}
					else
					{
						activityData2 = data2;
						num = 10;
					}
					break;
				}
				case 10:
				{
					ZoneActClientDetailInfo detail = activityData2.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 9;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 0;
					}
					break;
				}
				case 2:
					obj = null;
					goto IL_011f;
				case 0:
					obj = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					goto IL_011f;
				case 1:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						obj2 = "[Act][SevenLogin2] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 8;
					}
					else
					{
						activityData = data;
						obj2 = "[Act][SevenLogin2] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 3;
					}
					break;
				}
				case 6:
					{
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_01b1:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										Log.LogWarning((string)("[Act][SevenLogin2] 任务{0}不可领取 state={1}"), (taskId), (EnumComRewardStatus)((int)enumComRewardStatus));
										return (byte)(0) != 0;
									case 3:
										enumComRewardStatus = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(current)).Status;
										num = ((enumComRewardStatus == (EnumComRewardStatus)(1)) ? 4 : 2);
										continue;
									case 4:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0170;
									}
									current = enumerator.Current;
									if (((ZoneActTaskDataItemMsg)(current)).TaskId == taskId)
									{
										num = 3;
										continue;
									}
									goto IL_01b1;
									continue;
									end_IL_0170:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							Log.LogWarning((string)("[Act][SevenLogin2] 详情无该任务 taskId={0}"), (taskId));
							return (byte)(0) != 0;
						}
					}
					IL_011f:
					obj3 = obj;
					num = 4;
					break;
					IL_014d:
					num3 = num2;
					obj5 = obj4;
					num = 7;
					break;
				}
			}
		}

		private ActivityCenterComponent GetActivityCenter()
		{
			return ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
		}

		protected override void OnEventClickAction()
		{
			int num = 0;
			<>c__DisplayClass27_0 obj = default;
			ActivityData activityData = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				default:
				{
					obj = new <>c__DisplayClass27_0();
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 3;
					}
					else
					{
						activityData = data;
						num = 2;
					}
					break;
				}
				case 2:
					obj3 = activityData.Cfg;
					goto IL_0073;
				case 4:
					if (obj2 == null)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					obj3 = null;
					goto IL_0073;
				case 1:
					{
						List<TextParagraph> list = Lang.GetTextParagraphs((string)(Lang.GetText((((CActConfig)(m_Data.Cfg)).Desc), (((byte)(0))) != 0)));
						obj.contentList = new List<(string, string)>(list.Count);
						List<TextParagraph>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e5:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d4;
										}
										num = 0;
										continue;
									}
									TextParagraph current = enumerator.Current;
									obj.contentList.Add((current.Title, current.Content));
									goto IL_00e5;
									continue;
									end_IL_00d4:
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
						switch (0)
						{
						}
						PopupData popupData = new PopupData
						{
							Title = ActivityName.GetRuleTitle((ActivityData)(m_Data)),
							CloseOnClickBackground = ((byte)(1) != 0),
							Style = (MessageBoxStyle)(4),
							PopupState = (CommonPopupState)2,
							ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
							UIType = typeof(ScrollRulesGroup),
							SetupUIAction = obj.<OnEventClickAction>b__0
						};
						TraceRt.ViewEnter((105835438));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_0073:
					obj2 = obj3;
					num = 4;
					break;
				}
			}
		}
	}
}
