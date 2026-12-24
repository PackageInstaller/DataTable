namespace VGame.YIUI.ActivityCenter
{
	internal sealed class ActivityViewSwitcher
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SelectFirstAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityViewSwitcher <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewSwitcher activityViewSwitcher = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ActivityCenterComponent activityCenterComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							activityCenterComponent = activityViewSwitcher.m_GetComponent();
							if (activityCenterComponent != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (activityCenterComponent.SortedList.Count == 0)
							{
								break;
							}
							num2 = 1;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 1:
							eTTask = ((ETTask)(((ActivityViewSwitcher)(activityViewSwitcher)).SwitchAsync((ActivityData)(activityCenterComponent.SortedList[ExprUtility.Multiply((-1691519837), (0))])))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0058;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0058:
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
		private struct <SwitchAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityData data;

			public ActivityViewSwitcher <>4__this;

			private int <token>5__2;

			private ActivityCenterComponent <comp>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewSwitcher activityViewSwitcher = <>4__this;
				try
				{
					int num2 = 2;
					ActivityCenterComponent activityCenterComponent = default;
					ETTask<IActivity> eTTask = default;
					Action<ActivityData> action = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							<token>5__2 = (activityViewSwitcher.m_SwitchToken += 1);
							activityViewSwitcher.m_SwitchingActId = data.ActId;
							break;
						case 0:
							if (data == null)
							{
								goto end_IL_0032;
							}
							num2 = 1;
							continue;
						}
						try
						{
							num2 = ((num == 0) ? 16 : 13);
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num == (1)) ? 6 : 0);
									continue;
								case 11:
									if (<comp>5__3 != null)
									{
										num2 = 9;
										continue;
									}
									goto IL_02aa;
								case 9:
									if (data.Detail == null)
									{
										num2 = 4;
										continue;
									}
									goto IL_02aa;
								case 18:
									num2 = 2;
									continue;
								case 0:
								{
									<comp>5__3 = activityViewSwitcher.m_GetComponent();
									ActivityCenterComponent activityCenterComponent2 = <comp>5__3;
									if (activityCenterComponent2 == null)
									{
										activityCenterComponent = activityCenterComponent2;
										num2 = 18;
									}
									else
									{
										activityCenterComponent = activityCenterComponent2;
										num2 = 14;
									}
									continue;
								}
								case 8:
									eTTask = ((ETTask<IActivity>)(((ActivityViewMgr)(activityViewSwitcher.m_ViewMgr)).ShowAsync((ActivityData)(data)))).GetAwaiter();
									if (!((ETTask<IActivity>)(eTTask)).IsCompleted)
									{
										num2 = 12;
										continue;
									}
									goto IL_0327;
								case 2:
								{
									((ActivityTabList)(activityViewSwitcher.m_Tabs)).RefreshSelectedState();
									Action<ActivityData> applyFrameworkSkin = activityViewSwitcher.m_ApplyFrameworkSkin;
									if (applyFrameworkSkin == null)
									{
										action = applyFrameworkSkin;
										num2 = 3;
									}
									else
									{
										action = applyFrameworkSkin;
										num2 = 5;
									}
									continue;
								}
								case 4:
									eTTask2 = ((ETTask<bool>)(((ActivityCenterComponent)(<comp>5__3)).RequestActDetail((data.ActId)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 10;
										continue;
									}
									goto IL_03a0;
								case 16:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03a0;
								case 12:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 15:
									if (!data.IsVisibleInCenter)
									{
										num2 = 1;
										continue;
									}
									goto IL_02aa;
								case 7:
									((ETTask<bool>)(eTTask2)).GetResult();
									if (<token>5__2 != activityViewSwitcher.m_SwitchToken)
									{
										break;
									}
									num2 = 15;
									continue;
								case 1:
									((ActivityCenterComponent)(<comp>5__3)).ReevaluateActivity((data.ActId));
									break;
								case 6:
									eTTask = (ETTask<IActivity>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0327;
								case 14:
									((ActivityCenterComponent)(activityCenterComponent)).SelectActivity((data.ActId));
									goto case 18;
								case 3:
									num2 = 11;
									continue;
								case 5:
									action(data);
									goto case 3;
								case 10:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 17:
									{
										((ETTask<IActivity>)(eTTask)).GetResult();
										<comp>5__3 = null;
										break;
									}
									IL_03a0:
									num2 = 7;
									continue;
									IL_02aa:
									num2 = 8;
									continue;
									IL_0327:
									num2 = 17;
									continue;
								}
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
								case 2:
									if (<token>5__2 == activityViewSwitcher.m_SwitchToken)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									activityViewSwitcher.m_SwitchingActId = ExprUtility.Multiply((-1691519837), (0));
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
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
		private struct <TrySwitchToAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityViewSwitcher <>4__this;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewSwitcher activityViewSwitcher = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					ActivityData activityData = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0064;
						case 2:
							eTTask = ((ETTask)(((ActivityViewSwitcher)(activityViewSwitcher)).SwitchAsync((ActivityData)(activityData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0064;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							activityData = ((ActivityViewSwitcher)(activityViewSwitcher)).FindShownData((actId));
							num2 = ((activityData != null) ? 2 : 0);
							continue;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0064:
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

		private readonly ActivityViewMgr m_ViewMgr;

		private readonly ActivityTabList m_Tabs;

		private readonly Func<ActivityCenterComponent> m_GetComponent;

		private readonly Action<ActivityData> m_ApplyFrameworkSkin;

		private int m_SwitchingActId;

		private int m_SwitchToken;

		public ActivityViewSwitcher(RectTransform viewRoot, ActivityTabList tabs, Func<ActivityCenterComponent> getComponent, Action<ActivityData> applyFrameworkSkin)
		{
			m_Tabs = tabs;
			m_GetComponent = getComponent;
			m_ApplyFrameworkSkin = applyFrameworkSkin;
			m_ViewMgr = new ActivityViewMgr(viewRoot);
		}

		public bool IsSwitching(int actId)
		{
			return actId == m_SwitchingActId;
		}

		[AsyncStateMachine(typeof(<SelectFirstAsync>d__8))]
		public unsafe ETTask SelectFirstAsync()
		{
			<SelectFirstAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TrySwitchToAsync>d__9))]
		public unsafe ETTask<bool> TrySwitchToAsync(int actId)
		{
			<TrySwitchToAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private ActivityData FindShownData(int actId)
		{
			ActivityCenterComponent activityCenterComponent = default;
			int num2 = default;
						goto __obf_state_1106_default;
			__obf_state_1106_0:
				activityCenterComponent = m_GetComponent();
				if (activityCenterComponent == null)
				{
					return null;
				}
				goto __obf_state_1106_1;
			__obf_state_1106_default:
				num2 = ((ActivityViewSwitcher)(this)).GetIndex((actId));
				if (num2 < 0)
				{
					return null;
				}
				goto __obf_state_1106_0;
			__obf_state_1106_1:
				return activityCenterComponent.SortedList[num2];


		}

		public int GetIndex(int actId)
		{
			return ((ActivityTabList)(m_Tabs)).IndexOf((actId));
		}

		[AsyncStateMachine(typeof(<SwitchAsync>d__12))]
		public unsafe ETTask SwitchAsync(ActivityData data)
		{
			<SwitchAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask HideCurrentAsync()
		{
			return ((ActivityViewMgr)(m_ViewMgr)).HideCurrent();
		}

		public ETTask PauseCurrentAsync()
		{
			return ((ActivityViewMgr)(m_ViewMgr)).PauseCurrent();
		}

		public ETTask ResumeCurrentAsync()
		{
			return ((ActivityViewMgr)(m_ViewMgr)).ResumeCurrent();
		}

		public void EnsureSelected()
		{
			int num = 4;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData = default;
			ActivityData activityData2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					if (activityCenterComponent.SortedList.Contains(activityData))
					{
						num = 7;
						break;
					}
					goto IL_0051;
				case 1:
					activityData2 = (ActivityData)obj2;
					num = ((activityData2 == null) ? 0 : 5);
					break;
				case 3:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
					if (activityData != null)
					{
						num = 6;
						break;
					}
					goto IL_0051;
				default:
					activityCenterComponent = m_GetComponent();
					if (activityCenterComponent != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					obj = ActivityViewSwitcher.FindSameTypeReplacement((ActivityCenterComponent)(activityCenterComponent), (ActivityData)(activityData));
					goto IL_00f5;
				case 5:
					((ETTask)(((ActivityViewSwitcher)(this)).SwitchAsync((ActivityData)(activityData2)))).Coroutine();
					return;
				case 7:
					((ActivityViewMgr)(m_ViewMgr)).Refresh((activityCenterComponent.SelectedActId), (ActivityData)(activityData));
					return;
				case 0:
					{
						((ETTask)(((ActivityViewSwitcher)(this)).SelectFirstAsync())).Coroutine();
						return;
					}
					IL_0051:
					if (activityData != null)
					{
						num = 2;
						break;
					}
					obj = null;
					goto IL_00f5;
					IL_00f5:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static ActivityData FindSameTypeReplacement(ActivityCenterComponent comp, ActivityData gone)
		{
			int num = 5;
			int num2 = default;
			List<ActivityData> sortedList = default;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < sortedList.Count)
					{
						num = 2;
						continue;
					}
					return null;
				default:
					sortedList = comp.SortedList;
					num2 = 0;
					goto IL_009f;
				case 4:
					if (activityData.Type == gone.Type)
					{
						return activityData;
					}
					break;
				case 0:
					if (activityData.ActId != gone.ActId)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009f;
				case 2:
					{
						activityData = sortedList[num2];
						if (activityData != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_009f:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public void RecycleNotIn(List<ActivityData> aliveList)
		{
			((ActivityViewMgr)(m_ViewMgr)).RecycleNotIn((List<ActivityData>)(aliveList));
		}

		public void RefreshActivity(int actId, ActivityData data)
		{
			((ActivityViewMgr)(m_ViewMgr)).Refresh((actId), (ActivityData)(data));
		}

		public void Clear()
		{
			m_SwitchToken += 1;
			m_SwitchingActId = ExprUtility.Multiply((-1691519837), (0));
			((ActivityViewMgr)(m_ViewMgr)).Clear();
		}
	}
}
