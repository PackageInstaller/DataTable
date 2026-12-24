namespace VGame.YIUI.ActivityCenter
{
	internal sealed class ActivityViewMgr
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateAndShowAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<IActivity> <>t__builder;

			public ActivityViewMgr <>4__this;

			public ActivityData data;

			public int token;

			public ETTask hideTask;

			private BaseComponent <view>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewMgr activityViewMgr = <>4__this;
				IActivity activity;
				try
				{
					int num2 = num switch
					{
						0 => 7, 
						2 => 15, 
						1 => 13, 
						_ => 4, 
					};
					ETTask<BaseComponent> eTTask2 = default;
					ETTask eTTask3 = default;
					ETTask<IActivity> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask2 = (ETTask<BaseComponent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_033f;
						default:
							eTTask2 = ((ETTask<BaseComponent>)(((ActivityViewMgr)(activityViewMgr)).CreateViewAsync((ActivityData)(data)))).GetAwaiter();
							if (!((ETTask<BaseComponent>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_033f;
						case 13:
							eTTask3 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a6;
						case 14:
							activityViewMgr.m_ActivityComponents[data.ActId] = <view>5__2;
							activityViewMgr.m_CurrentActId = data.ActId;
							eTTask3 = ((ETTask)(hideTask)).GetAwaiter();
							if (!((ETTask)(eTTask3)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02a6;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							num2 = ((token == activityViewMgr.m_ShowToken) ? 14 : 1);
							continue;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 15:
							eTTask = (ETTask<IActivity>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0261;
						case 10:
							activity = null;
							break;
						case 2:
							((ETTask)(eTTask3)).GetResult();
							num2 = ((token == activityViewMgr.m_ShowToken) ? 0 : 8);
							continue;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							activity = null;
							break;
						case 0:
							eTTask = ((ETTask<IActivity>)(ActivityViewMgr.PlayShowAsync((BaseComponent)(<view>5__2), (ActivityData)(data)))).GetAwaiter();
							if (!((ETTask<IActivity>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0261;
						case 12:
						{
							BaseComponent baseComponent = ((ETTask<BaseComponent>)(eTTask2)).GetResult();
							<view>5__2 = baseComponent;
							num2 = ((<view>5__2 == null) ? 10 : 5);
							continue;
						}
						case 1:
							ActivityViewMgr.DestroyComponent((BaseComponent)(<view>5__2));
							activity = null;
							break;
						case 11:
							{
								activity = ((ETTask<IActivity>)(eTTask)).GetResult();
								break;
							}
							IL_02a6:
							num2 = 2;
							continue;
							IL_0261:
							num2 = 11;
							continue;
							IL_033f:
							num2 = 12;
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
					<view>5__2 = null;
					((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<view>5__2 = null;
				((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((IActivity)(activity));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateViewAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BaseComponent> <>t__builder;

			public ActivityData data;

			public ActivityViewMgr <>4__this;

			private string <resName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewMgr activityViewMgr = <>4__this;
				BaseComponent baseComponent;
				try
				{
					int num2 = ((num == 0) ? 5 : 4);
					ETTask<BaseComponent> eTTask = default;
					BaseComponent baseComponent2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<resName>5__2 = ActivityViewRouter.ResolveResName((ActivityData)(data));
							num2 = ((!string.IsNullOrEmpty(<resName>5__2)) ? 2 : 8);
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<BaseComponent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							baseComponent2 = ((ETTask<BaseComponent>)(eTTask)).GetResult();
							num2 = ((baseComponent2 != null) ? 1 : 6);
							continue;
						case 2:
							eTTask = ((ETTask<BaseComponent>)(YIUIFactory.InstantiateAsync<BaseComponent>((string)("ActivityCenter"), (string)(<resName>5__2), (RectTransform)(activityViewMgr.m_Root)))).GetAwaiter();
							if (!((ETTask<BaseComponent>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_019b;
						case 5:
							eTTask = (ETTask<BaseComponent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019b;
						case 6:
							baseComponent = null;
							break;
						case 8:
							Log.LogError((string)("[Act][View] 未解析到视图 actId={0} type={1}"), (data.ActId), (EActShowType)((int)data.Type));
							baseComponent = null;
							break;
						case 7:
							Log.LogError((string)("[Act][View] {0} 未实现 IActivity"), (string)(<resName>5__2));
							ActivityViewMgr.DestroyComponent((BaseComponent)(baseComponent2));
							baseComponent = null;
							break;
						case 1:
							((UIBase)(baseComponent2)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((RectTransform)(baseComponent2.OwnerRectTransform)).ResetToFullScreen();
							num2 = ((!(baseComponent2 is IActivity)) ? 7 : 3);
							continue;
						case 3:
							{
								baseComponent = baseComponent2;
								break;
							}
							IL_019b:
							num2 = 9;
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
					<resName>5__2 = null;
					((ETAsyncTaskMethodBuilder<BaseComponent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<resName>5__2 = null;
				((ETAsyncTaskMethodBuilder<BaseComponent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((BaseComponent)(baseComponent));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<BaseComponent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideCurrent>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityViewMgr <>4__this;

			private int <actId>5__2;

			private BaseComponent <view>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewMgr activityViewMgr = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if ((UnityEngine.Object)(<view>5__3.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							eTTask = ((ETTask)(((UIBase)(<view>5__3)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c5;
						default:
							<actId>5__2 = activityViewMgr.m_CurrentActId;
							if (<actId>5__2 == 0)
							{
								break;
							}
							num2 = 7;
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							activityViewMgr.m_CurrentActId = ExprUtility.Multiply((-1691519837), (0));
							if (activityViewMgr.m_ActivityComponents.TryGetValue(<actId>5__2, out <view>5__3))
							{
								num2 = 6;
								continue;
							}
							break;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (activityViewMgr.m_CurrentActId != <actId>5__2)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((UIBase)(<view>5__3)).SetActive((((byte)(0))) != 0);
							break;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00c5;
							}
							IL_00c5:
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
					<view>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<view>5__3 = null;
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
		private struct <PauseCurrent>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityViewMgr <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewMgr activityViewMgr = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					int currentActId = default;
					ETTask eTTask = default;
					BaseComponent value = default;
					while (true)
					{
						switch (num2)
						{
						default:
							currentActId = activityViewMgr.m_CurrentActId;
							if (currentActId == 0)
							{
								goto end_IL_0037;
							}
							num2 = 5;
							break;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							if ((UnityEngine.Object)(value.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 5:
							if (activityViewMgr.m_ActivityComponents.TryGetValue(currentActId, out value))
							{
								num2 = 0;
								break;
							}
							goto end_IL_0037;
						case 4:
							{
								eTTask = ((ETTask)(((UIBase)(value)).PlayByAnimEventHide())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									break;
								}
								goto IL_00dc;
							}
							IL_00dc:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <PlayShowAsync>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<IActivity> <>t__builder;

			public BaseComponent view;

			public ActivityData data;

			private IActivity <act>5__2;

			private ETTask <openTask>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IActivity activity;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							<act>5__2 = ActivityViewMgr.ApplyActivity((BaseComponent)(view), (ActivityData)(data));
							((UIBase)(view)).SetActive((((byte)(1))) != 0);
							<openTask>5__3 = ((IActivity)(<act>5__2)).OnOpen();
							eTTask = ((ETTask)(((UIBase)(view)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_018b;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(<openTask>5__3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f9;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 5);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018b;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								activity = <act>5__2;
								break;
							}
							IL_01f9:
							num2 = 6;
							continue;
							IL_018b:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<act>5__2 = null;
					<openTask>5__3 = null;
					((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<act>5__2 = null;
				<openTask>5__3 = null;
				((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((IActivity)(activity));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ResumeCurrent>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityViewMgr <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewMgr activityViewMgr = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask eTTask = default;
					BaseComponent value = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (activityViewMgr.m_CurrentActId != 0)
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013f;
						case 2:
							if ((UnityEngine.Object)(value.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							break;
						case 6:
							((UIBase)(value)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIBase)(value)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_013f;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 0:
							{
								if (activityViewMgr.m_ActivityComponents.TryGetValue(activityViewMgr.m_CurrentActId, out value))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_013f:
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
		private struct <ShowAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<IActivity> <>t__builder;

			public ActivityData data;

			public ActivityViewMgr <>4__this;

			private int <token>5__2;

			private BaseComponent <cached>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityViewMgr activityViewMgr = <>4__this;
				IActivity activity;
				try
				{
					int num2 = num switch
					{
						2 => 11, 
						0 => 18, 
						1 => 1, 
						_ => 16, 
					};
					ETTask eTTask2 = default;
					ETTask eTTask3 = default;
					ETTask<IActivity> eTTask = default;
					BaseComponent value = default;
					while (true)
					{
						switch (num2)
						{
						case 18:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016e;
						case 2:
							<token>5__2 = (activityViewMgr.m_ShowToken += ExprUtility.Xor((-2097817526), (-2097817525)));
							eTTask3 = ((ActivityViewMgr)(activityViewMgr)).HideCurrent();
							num2 = (activityViewMgr.m_ActivityComponents.TryGetValue(data.ActId, out <cached>5__3) ? 12 : 9);
							continue;
						case 13:
							eTTask = ((ETTask<IActivity>)(ActivityViewMgr.PlayShowAsync((BaseComponent)(<cached>5__3), (ActivityData)(data)))).GetAwaiter();
							if (!((ETTask<IActivity>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_03db;
						case 9:
							eTTask = ((ETTask<IActivity>)(((ActivityViewMgr)(activityViewMgr)).CreateAndShowAsync((ActivityData)(data), (<token>5__2), (ETTask)(eTTask3)))).GetAwaiter();
							if (!((ETTask<IActivity>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02c6;
						case 11:
							eTTask = (ETTask<IActivity>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c6;
						case 17:
							if (activityViewMgr.m_CurrentActId == data.ActId)
							{
								num2 = 6;
								continue;
							}
							goto IL_0310;
						default:
							num2 = ((data != null) ? 17 : 3);
							continue;
						case 6:
							if (activityViewMgr.m_ActivityComponents.TryGetValue(data.ActId, out value))
							{
								num2 = 0;
								continue;
							}
							goto IL_0310;
						case 15:
							((ETTask)(eTTask2)).GetResult();
							num2 = ((<token>5__2 != activityViewMgr.m_ShowToken) ? 4 : 13);
							continue;
						case 0:
							activity = ActivityViewMgr.ApplyActivity((BaseComponent)(value), (ActivityData)(data));
							break;
						case 1:
							eTTask = (ETTask<IActivity>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03db;
						case 10:
							activity = ((ETTask<IActivity>)(eTTask)).GetResult();
							break;
						case 12:
							activityViewMgr.m_CurrentActId = data.ActId;
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_016e;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							activity = null;
							break;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							activity = null;
							break;
						case 14:
							{
								activity = ((ETTask<IActivity>)(eTTask)).GetResult();
								break;
							}
							IL_02c6:
							num2 = 14;
							continue;
							IL_016e:
							num2 = 15;
							continue;
							IL_03db:
							num2 = 10;
							continue;
							IL_0310:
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
					<cached>5__3 = null;
					((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cached>5__3 = null;
				((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((IActivity)(activity));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<IActivity>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly RectTransform m_Root;

		private readonly Dictionary<int, BaseComponent> m_ActivityComponents = new Dictionary<int, BaseComponent>();

		private readonly HashSet<int> m_AliveActIds = new HashSet<int>();

		private readonly List<int> m_RecycleActIds = new List<int>();

		private int m_CurrentActId;

		private int m_ShowToken;

		public ActivityViewMgr(RectTransform root)
		{
			m_Root = root;
		}

		[AsyncStateMachine(typeof(<ShowAsync>d__7))]
		public unsafe ETTask<IActivity> ShowAsync(ActivityData data)
		{
			<ShowAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<IActivity>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<IActivity>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<IActivity>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideCurrent>d__8))]
		public unsafe ETTask HideCurrent()
		{
			<HideCurrent>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PauseCurrent>d__9))]
		public unsafe ETTask PauseCurrent()
		{
			<PauseCurrent>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ResumeCurrent>d__10))]
		public unsafe ETTask ResumeCurrent()
		{
			<ResumeCurrent>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Refresh(int actId, ActivityData data)
		{
			int num = 1;
			BaseComponent value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_ActivityComponents.TryGetValue(actId, out value))
					{
						break;
					}
					return;
				case 0:
					ActivityViewMgr.ApplyActivity((BaseComponent)(value), (ActivityData)(data));
					return;
				}
				num = 0;
			}
		}

		public void Recycle(int actId)
		{
			BaseComponent value = default;
						goto __obf_state_1105_default;
			__obf_state_1105_default:
				if (!m_ActivityComponents.TryGetValue(actId, out value))
				{
					return;
				}
				goto __obf_state_1105_1;
			__obf_state_1105_1:
				m_ActivityComponents.Remove(actId);
				if (m_CurrentActId == actId)
				{
					goto __obf_state_1105_2;
				}
				goto IL_0061;
			__obf_state_1105_2:
				m_CurrentActId = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0061;
			__obf_state_1105_3:
				{
					ActivityViewMgr.DestroyComponent((BaseComponent)(value));
					return;
				}
			IL_0061:
				goto __obf_state_1105_3;


		}

		public void RecycleNotIn(List<ActivityData> aliveList)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_ActivityComponents.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					((ActivityViewMgr)(this)).CollectRecycleActIds((List<ActivityData>)(aliveList));
					List<int>.Enumerator enumerator = m_RecycleActIds.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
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
									return;
								}
								break;
							}
							int current = enumerator.Current;
							((ActivityViewMgr)(this)).Recycle((current));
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
				}
				}
				num = 1;
			}
		}

		public void Clear()
		{
			switch (0)
			{
			}
			m_CurrentActId = 0;
			m_ShowToken += ExprUtility.Xor((-2097817526), (-2097817525));
			Dictionary<int, BaseComponent>.Enumerator enumerator = m_ActivityComponents.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0098:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0060;
							}
							num = 1;
							continue;
						}
						ActivityViewMgr.DestroyComponent((BaseComponent)(enumerator.Current.Value));
						goto IL_0098;
						continue;
						end_IL_0060:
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
			m_ActivityComponents.Clear();
		}

		[AsyncStateMachine(typeof(<CreateAndShowAsync>d__15))]
		private unsafe ETTask<IActivity> CreateAndShowAsync(ActivityData data, int token, ETTask hideTask)
		{
			<CreateAndShowAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<IActivity>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.token = token;
			obj.hideTask = hideTask;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<IActivity>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<IActivity>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CreateViewAsync>d__16))]
		private unsafe ETTask<BaseComponent> CreateViewAsync(ActivityData data)
		{
			<CreateViewAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<BaseComponent>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<BaseComponent>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<BaseComponent>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAsync>d__17))]
		private unsafe static ETTask<IActivity> PlayShowAsync(BaseComponent view, ActivityData data)
		{
			<PlayShowAsync>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<IActivity>.Create();
			obj.view = view;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<IActivity>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<IActivity>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static IActivity ApplyActivity(BaseComponent view, ActivityData data)
		{
			IActivity obj = view as IActivity;
			((IActivity)(obj)).SetActivity((ActivityData)(data));
			return obj;
		}

		private void CollectRecycleActIds(List<ActivityData> aliveList)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((HashSet<int>)(m_AliveActIds)).Clear();
					if (aliveList != null)
					{
						goto IL_0021;
					}
					break;
				case 1:
				{
					List<ActivityData>.Enumerator enumerator = aliveList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009a:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0052;
								}
								ActivityData current = enumerator.Current;
								((HashSet<int>)(m_AliveActIds)).Add((current.ActId));
								goto IL_009a;
								continue;
								end_IL_0052:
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
					break;
				}
				}
				break;
				IL_0021:
				num = 1;
			}
			switch (0)
			{
			default:
			{
				m_RecycleActIds.Clear();
				Dictionary<int, BaseComponent>.Enumerator enumerator2 = m_ActivityComponents.GetEnumerator();
				try
				{
					KeyValuePair<int, BaseComponent> current2 = default;
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current2 = enumerator2.Current;
								if (!((HashSet<int>)(m_AliveActIds)).Contains((current2.Key)))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								m_RecycleActIds.Add(current2.Key);
								break;
							case 2:
								if (enumerator2.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void DestroyComponent(BaseComponent view)
		{
			if (view == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(view.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(view.OwnerGameObject));
					return;
				}
				num = 1;
			}
		}
	}
}
