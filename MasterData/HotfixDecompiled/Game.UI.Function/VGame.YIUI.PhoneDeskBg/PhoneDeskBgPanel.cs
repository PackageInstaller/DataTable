namespace VGame.YIUI.PhoneDeskBg
{
	[PanelEvent]
	public sealed class PhoneDeskBgPanel : PhoneDeskBgPanelBase, IYIUIOpen<string, string>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ChangeBSortAnim>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhoneDeskBgPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhoneDeskBgPanel phoneDeskBgPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 8);
					float num3 = default;
					AnimationClip[] array = default;
					int num4 = default;
					AnimationClip animationClip = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num3 = 1913848805;
							array = ((RuntimeAnimatorController)(((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator_1)).runtimeAnimatorController)).animationClips;
							num4 = 0;
							goto IL_007a;
						case 6:
							if (num4 < array.Length)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d5;
						case 0:
							animationClip = array[num4];
							num2 = ((!(((UnityEngine.Object)(animationClip)).name == "UI_PhoneApp_RightToCenter")) ? 5 : 9);
							continue;
						case 7:
							if (num3 > 1913848805)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						case 5:
							num4 += 1;
							goto IL_007a;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)((num3 - ((UIDataValueBase<float>)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_DataChangeSortTime)).GetValue()) * 474423589)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							break;
						case 1:
							((ETTask)(eTTask)).GetResult();
							Log.LogInfo((string)("B ChangeBSortAnim"));
							goto end_IL_0037;
						case 9:
							{
								num3 = ((AnimationClip)(animationClip)).length;
								goto IL_00d5;
							}
							IL_00d5:
							num2 = 7;
							continue;
							IL_007a:
							num2 = 6;
							continue;
						}
						num2 = 1;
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
		private struct <OnOpen>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PhoneDeskBgPanel <>4__this;

			public string p1;

			public string p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhoneDeskBgPanel phoneDeskBgPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((PhoneDeskBgPanel)(phoneDeskBgPanel)).PhoneOpen((string)(p1), (string)(p2)))).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_004d:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PhoneOpen>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string p1;

			public string p2;

			public PhoneDeskBgPanel <>4__this;

			private BasePanel <pal1>5__2;

			private BasePanel <pal2>5__3;

			private Transform <pal1Parent>5__4;

			private Transform <pal2Parent>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhoneDeskBgPanel phoneDeskBgPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 12, 
						0 => 14, 
						2 => 19, 
						_ => 20, 
					};
					ref <PhoneOpen>d__1 reference2 = default;
					ref <PhoneOpen>d__1 reference3 = default;
					object obj2 = default;
					ETTask eTTask = default;
					ETTask<BasePanel> eTTask2 = default;
					while (true)
					{
						ref <PhoneOpen>d__1 reference;
						object obj;
						switch (num2)
						{
						case 7:
							reference = ref reference2;
							obj = null;
							goto IL_0695;
						case 15:
							reference3.<pal1Parent>5__4 = (Transform)obj2;
							<pal2Parent>5__5 = ((Transform)(<pal2>5__3.OwnerRectTransform)).parent;
							if (<pal1>5__2 != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_066d;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027e;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							((Transform)(<pal2>5__3.OwnerRectTransform)).parent = (Transform)(((UnityEngine.Component)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator_1)).transform);
							((Transform)(<pal2>5__3.OwnerRectTransform)).localPosition = (Vector3.zero);
							((Transform)(<pal2>5__3.OwnerRectTransform)).localRotation = (Quaternion.identity);
							((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPhoneDeskBgAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("UI_PhoneAppBg_Show"))), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (<pal1>5__2 != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_03f4;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 21:
							if (<pal1>5__2 == null)
							{
								reference2 = ref this;
								num2 = 7;
							}
							else
							{
								reference2 = ref this;
								num2 = 6;
							}
							continue;
						case 16:
							((Transform)(<pal1>5__2.OwnerRectTransform)).parent = (Transform)(((UnityEngine.Component)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator)).transform);
							((Transform)(<pal1>5__2.OwnerRectTransform)).localPosition = (Vector3.zero);
							((Transform)(<pal1>5__2.OwnerRectTransform)).localRotation = (Quaternion.identity);
							goto IL_066d;
						case 18:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(((PhoneDeskBgPanel)(phoneDeskBgPanel)).playBAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_027e;
						default:
							eTTask2 = ((ETTask<BasePanel>)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanelAsync((string)(p1)))).GetAwaiter();
							if (!((ETTask<BasePanel>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0645;
						case 11:
							Log.LogWarning((string)(ZString.Format((string)("[PhoneDeskBgPanel] 离场面板未就绪，跳过离场动画。p1={0} p2={1}"), (string)(p1), (string)(p2))));
							goto IL_0160;
						case 0:
							((GameObject)(<pal1>5__2.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							((Transform)(<pal1>5__2.OwnerRectTransform)).parent = (Transform)(<pal1Parent>5__4);
							goto IL_02a7;
						case 14:
							eTTask2 = (ETTask<BasePanel>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0645;
						case 4:
							Log.LogError((string)(ZString.Format((string)("[PhoneDeskBgPanel] 进入面板未就绪，取消切换动画。p1={0}(ready={1}) p2={2}(ready={3})"), (string)(p1), (((<pal1>5__2 != null) ? ((byte)1) : ((byte)0))) != 0, (string)(p2), (((<pal2>5__3 != null) ? ((byte)1) : ((byte)0))) != 0)));
							((ETTask)(((BasePanel)(phoneDeskBgPanel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
							break;
						case 12:
							eTTask2 = (ETTask<BasePanel>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029b;
						case 22:
						{
							BasePanel basePanel = ((ETTask<BasePanel>)(eTTask2)).GetResult();
							<pal1>5__2 = basePanel;
							eTTask2 = ((ETTask<BasePanel>)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanelAsync((string)(p2)))).GetAwaiter();
							if (!((ETTask<BasePanel>)(eTTask2)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_029b;
						}
						case 2:
						{
							BasePanel basePanel = ((ETTask<BasePanel>)(eTTask2)).GetResult();
							<pal2>5__3 = basePanel;
							num2 = ((<pal2>5__3 != null) ? 13 : 4);
							continue;
						}
						case 13:
							if (<pal1>5__2 == null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0160;
						case 6:
							reference = ref reference2;
							obj = ((Transform)(<pal1>5__2.OwnerRectTransform)).parent;
							goto IL_0695;
						case 17:
							((ETTask)(((PhoneDeskBgPanel)(phoneDeskBgPanel)).playAAnim((string)(p1)))).Coroutine();
							goto IL_03f4;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (<pal1>5__2 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_02a7;
						case 10:
							{
								((Transform)(<pal2>5__3.OwnerRectTransform)).parent = (Transform)(<pal2Parent>5__5);
								((ETTask)(((BasePanel)(phoneDeskBgPanel)).CloseAsync((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
								break;
							}
							IL_03f4:
							num2 = 8;
							continue;
							IL_029b:
							num2 = 2;
							continue;
							IL_02a7:
							num2 = 10;
							continue;
							IL_0160:
							num2 = 21;
							continue;
							IL_027e:
							num2 = 5;
							continue;
							IL_0645:
							num2 = 22;
							continue;
							IL_0695:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 15;
							continue;
							IL_066d:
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
					<pal1>5__2 = null;
					<pal2>5__3 = null;
					<pal1Parent>5__4 = null;
					<pal2Parent>5__5 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<pal1>5__2 = null;
				<pal2>5__3 = null;
				<pal1Parent>5__4 = null;
				<pal2Parent>5__5 = null;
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
		private struct <playAAnim>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhoneDeskBgPanel <>4__this;

			public string p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhoneDeskBgPanel phoneDeskBgPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 6, 
						1 => 9, 
						0 => 5, 
						_ => 8, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							Log.LogInfo((string)("A UI_PhoneApp_MoveLeft"));
							eTTask = ((ETTask)(((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("UI_PhoneApp_MoveLeft"))), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01bb;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bb;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0261;
						case 0:
							((ETTask)(eTTask)).GetResult();
							Log.LogInfo((string)("A ClosePanel"));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)(p1), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_006b;
						default:
							Log.LogInfo((string)("A UI_PhoneApp_ZoomOut"));
							eTTask = ((ETTask)(((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("UI_PhoneApp_ZoomOut"))), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0261;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0261:
							num2 = 7;
							continue;
							IL_006b:
							num2 = 3;
							continue;
							IL_01bb:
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
		private struct <playBAnim>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PhoneDeskBgPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhoneDeskBgPanel phoneDeskBgPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 3, 
						0 => 13, 
						2 => 8, 
						_ => 11, 
					};
					ETTask eTTask = default;
					int num3 = default;
					AnimationClip[] array = default;
					float num4 = default;
					AnimationClip animationClip = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 15:
							if (num3 >= array.Length)
							{
								goto IL_00df;
							}
							num2 = 4;
							continue;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c1;
						case 6:
							if (num4 > 1913848805)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num4 = 1913848805;
							array = ((RuntimeAnimatorController)(((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator)).runtimeAnimatorController)).animationClips;
							num3 = 0;
							goto IL_03a9;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 2:
							((ETTask)(eTTask)).GetResult();
							((ETTask)(((PhoneDeskBgPanel)(phoneDeskBgPanel)).ChangeBSortAnim())).Coroutine();
							Log.LogInfo((string)("B UI_PhoneApp_MoveRight"));
							eTTask = ((ETTask)(((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator_1)).PlayAndWaitAnimation((Animator.StringToHash((string)("UI_PhoneApp_MoveRight"))), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							break;
						case 0:
							Log.LogInfo((string)("B wait"));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)((num4 - ((UIDataValueBase<float>)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_DataBRightBeforeTime)).GetValue()) * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_03c1;
						case 5:
							num3 += 1;
							goto IL_03a9;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							num4 = ((AnimationClip)(animationClip)).length;
							goto IL_00df;
						case 4:
							animationClip = array[num3];
							num2 = ((!(((UnityEngine.Object)(animationClip)).name == "UI_PhoneApp_ZoomOut")) ? 5 : 14);
							continue;
						case 10:
							((ETTask)(eTTask)).GetResult();
							((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPhoneDeskBgAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("UI_PhoneAppBg_Hide"))), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							Log.LogInfo((string)("B UI_PhoneApp_ZoomIn"));
							eTTask = ((ETTask)(((Animator)(((PhoneDeskBgPanelBase)(phoneDeskBgPanel)).u_ComPanelAnimator_1)).PlayAndWaitAnimation((Animator.StringToHash((string)("UI_PhoneApp_ZoomIn"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_03cd;
						case 8:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03cd;
							}
							IL_03cd:
							num2 = 1;
							continue;
							IL_03c1:
							num2 = 2;
							continue;
							IL_00df:
							num2 = 6;
							continue;
							IL_03a9:
							num2 = 15;
							continue;
						}
						num2 = 10;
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

		[AsyncStateMachine(typeof(<OnOpen>d__0))]
		public unsafe ETTask<bool> OnOpen(string p1, string p2)
		{
			<OnOpen>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PhoneOpen>d__1))]
		public unsafe ETTask PhoneOpen(string p1, string p2)
		{
			<PhoneOpen>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<playAAnim>d__2))]
		public unsafe ETTask playAAnim(string p1)
		{
			<playAAnim>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<playBAnim>d__3))]
		public unsafe ETTask playBAnim()
		{
			<playBAnim>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ChangeBSortAnim>d__4))]
		public unsafe ETTask ChangeBSortAnim()
		{
			<ChangeBSortAnim>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
