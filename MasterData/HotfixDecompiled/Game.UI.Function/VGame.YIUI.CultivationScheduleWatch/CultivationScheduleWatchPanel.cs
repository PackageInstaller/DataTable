namespace VGame.YIUI.CultivationScheduleWatch
{
	[PanelEvent]
	public sealed class CultivationScheduleWatchPanel : CultivationScheduleWatchPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AcquireItemAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationWatchItem[] result;

			public int index;

			public int itemType;

			private ICultivationWatchItem[] <>7__wrap1;

			private int <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<ICultivationWatchItem> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask<ICultivationWatchItem>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						default:
							<>7__wrap1 = result;
							<>7__wrap2 = index;
							eTTask = ((ETTask<ICultivationWatchItem>)(CultivationWatchItemManager.GetItemAsync((itemType)))).GetAwaiter();
							if (!((ETTask<ICultivationWatchItem>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009d;
						case 2:
							{
								ICultivationWatchItem cultivationWatchItem = ((ETTask<ICultivationWatchItem>)(eTTask)).GetResult();
								<>7__wrap1[<>7__wrap2] = cultivationWatchItem;
								<>7__wrap1 = null;
								break;
							}
							IL_009d:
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

		[CompilerGenerated]
		private sealed class <MoveUpAnim>d__23 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public CultivationScheduleWatchPanel <>4__this;

			public float speed;

			public float distance;

			private Vector2 <originPosition>5__2;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <MoveUpAnim>d__23(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 0;
				float num2 = default;
				CultivationScheduleWatchPanel cultivationScheduleWatchPanel = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)(0) != 0;
					case 4:
					{
						ref float y = ref <originPosition>5__2.y;
						y = ExprUtility.Add((y), (num2));
						((RectTransform)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComContentRectTransform)).anchoredPosition = (<originPosition>5__2);
						goto IL_0042;
					}
					default:
					{
						int num3 = <>1__state;
						cultivationScheduleWatchPanel = <>4__this;
						num = num3 switch
						{
							1 => 7, 
							0 => 3, 
							2 => 2, 
							_ => 1, 
						};
						break;
					}
					case 3:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds(((float)CultivationScheduleWatchConst.StartMoveItemPos * CultivationScheduleWatchConst.ItemAnimIntervalTime));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 6:
						<>2__current = 338362722;
						<>1__state = 2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 2:
						<>1__state = -1;
						num2 = ExprUtility.Multiply((speed), (Time.deltaTime));
						distance = ExprUtility.Subtract((distance), (num2));
						num = ((distance <= 1913848805) ? 5 : 4);
						break;
					case 7:
						<>1__state = -1;
						<originPosition>5__2 = ((RectTransform)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComContentRectTransform)).anchoredPosition;
						goto IL_0042;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_0042:
						num = 6;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleWatchPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleWatchPanel cultivationScheduleWatchPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComCultivationScheduleWatchPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006f;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006f:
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
		private struct <OnOpen>d__2 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e4;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e4:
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
		private struct <OnOpenTween>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleWatchPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleWatchPanel cultivationScheduleWatchPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComCultivationScheduleWatchPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0099;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0099;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0099:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowItemsAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleWatchPanel <>4__this;

			public long delayMs;

			public ETCancellationToken token;

			public int version;

			private int <dataCount>5__2;

			private ICultivationWatchItem[] <newItems>5__3;

			private int[] <newTypes>5__4;

			private int <generation>5__5;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__6;

			private float <totalHeight>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleWatchPanel cultivationScheduleWatchPanel = <>4__this;
				try
				{
					int num2 = 2;
					ref <ShowItemsAsync>d__18 reference2 = default;
					int num3 = default;
					int num4 = default;
					int count = default;
					List<ETTask> list = default;
					ref <ShowItemsAsync>d__18 reference = default;
					while (true)
					{
						ref <ShowItemsAsync>d__18 reference3;
						int num5;
						switch (num2)
						{
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 1:
							reference2.<dataCount>5__2 = num3;
							num4 = Mathf.Max((0), (ExprUtility.Subtract((<dataCount>5__2), (count))));
							<newItems>5__3 = new ICultivationWatchItem[num4];
							<newTypes>5__4 = new int[num4];
							<generation>5__5 = CultivationWatchItemManager.Generation;
							<__taskList>5__6 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						case 4:
							reference3 = ref reference;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0198;
						case 0:
							reference3 = ref reference;
							num5 = cultivationScheduleWatchPanel._cultivationWatchItemDatas.Count;
							goto IL_0198;
						case 3:
							{
								((GameObject)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_UICultivationWatchTitleItem.OwnerGameObject)).SetActive((((byte)(0))) != 0);
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComItemListRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								count = cultivationScheduleWatchPanel.items.Count;
								if (cultivationScheduleWatchPanel._cultivationWatchItemDatas != null)
								{
									reference = ref this;
									num2 = 0;
								}
								else
								{
									reference = ref this;
									num2 = 4;
								}
								continue;
							}
							IL_0198:
							num3 = num5;
							reference2 = ref reference3;
							num2 = 1;
							continue;
						}
						break;
					}
					try
					{
						num2 = ((num == 0) ? 4 : 0);
						int num8 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 15:
								list.Add(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((delayMs), (ETCancellationToken)(token), (((byte)(0))) != 0));
								num8 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_057e;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0566;
							case 2:
								if ((UnityEngine.Object)(cultivationScheduleWatchPanel.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									goto IL_03bf;
								}
								num2 = 5;
								continue;
							case 7:
								if (!(UnityEngine.Object)(cultivationScheduleWatchPanel.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									num2 = 6;
									continue;
								}
								break;
							case 9:
								<newTypes>5__4[num8] = (int)((ICultivationWatchItemData)(cultivationScheduleWatchPanel._cultivationWatchItemDatas[count + num8])).Type;
								list.Add(((CultivationScheduleWatchPanel)(cultivationScheduleWatchPanel)).AcquireItemAsync((<newItems>5__3), (num8), (<newTypes>5__4[num8])));
								num8 = ExprUtility.Add((num8), (1));
								goto IL_057e;
							case 8:
								((ETTask)(eTTask)).GetResult();
								if (version != cultivationScheduleWatchPanel._showVersion)
								{
									break;
								}
								num2 = 7;
								continue;
							case 11:
								((ETTask)(eTTask)).GetResult();
								if (version == cultivationScheduleWatchPanel._showVersion)
								{
									num2 = 2;
									continue;
								}
								goto IL_03bf;
							case 3:
								num2 = ((num8 >= num4) ? 13 : 9);
								continue;
							case 12:
								((CultivationScheduleWatchPanel)(cultivationScheduleWatchPanel)).DiscardItems((<newItems>5__3), (<newTypes>5__4), (<generation>5__5));
								break;
							case 10:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								cultivationScheduleWatchPanel._shownVersion = version;
								((GameObject)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_UICultivationWatchTitleItem.OwnerGameObject)).SetActive((((byte)(1))) != 0);
								((GameObject)(((UnityEngine.Component)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComItemListRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								((CultivationScheduleWatchPanel)(cultivationScheduleWatchPanel)).ResetItemsShowAnim();
								<totalHeight>5__7 = ((CultivationScheduleWatchPanel)(cultivationScheduleWatchPanel)).AttachNewItems((<newItems>5__3));
								((CultivationScheduleWatchPanel)(cultivationScheduleWatchPanel)).ApplyItemsData();
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(token)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0566;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_055a;
							default:
								num2 = ((num == (1)) ? 1 : 15);
								continue;
							case 13:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 14;
									continue;
								}
								goto IL_055a;
							case 14:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								{
									<totalHeight>5__7 += (float)(<dataCount>5__2 - (1)) * ((HorizontalOrVerticalLayoutGroup)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComContentVerticalLayoutGroup)).spacing;
									float num6 = <totalHeight>5__7;
									Rect rect = ((RectTransform)(((CultivationScheduleWatchPanelBase)(cultivationScheduleWatchPanel)).u_ComItemListRectTransform)).rect;
									float num7 = num6 - ((Rect*)((nint)(&rect)))->height;
									((CultivationScheduleWatchPanel)(cultivationScheduleWatchPanel)).StopMoveCoroutine();
									cultivationScheduleWatchPanel.coroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((CultivationScheduleWatchPanel)(cultivationScheduleWatchPanel)).MoveUpAnim((num7), (CultivationScheduleWatchConst.ItemMoveSpeed))), (GameObject)(cultivationScheduleWatchPanel.OwnerGameObject));
									break;
								}
								IL_055a:
								num2 = 11;
								continue;
								IL_03bf:
								num2 = 12;
								continue;
								IL_057e:
								num2 = 3;
								continue;
								IL_0566:
								num2 = 8;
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
							default:
								if (num < 0)
								{
									goto IL_0694;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__6/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0694:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<newItems>5__3 = null;
					<newTypes>5__4 = null;
					<__taskList>5__6 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<newItems>5__3 = null;
				<newTypes>5__4 = null;
				<__taskList>5__6 = default;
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

		private List<ICultivationWatchItemData> _cultivationWatchItemDatas;

		public List<IUIElement<ICultivationWatchItemData>> items = new List<IUIElement<ICultivationWatchItemData>>();

		private CoroutineHandle coroutineHandle;

		private int _showVersion;

		private int _shownVersion = -1;

		private ETCancellationToken _showCancelToken;

		private Vector2 _contentOriginPosition;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CultivationScheduleWatchPanelResPath.CultivationScheduleWatchSpace);
			lstRes.Add(CultivationScheduleWatchPanelResPath.CultivationWatchAttributeGradeItem);
			lstRes.Add(CultivationScheduleWatchPanelResPath.CultivationWatchAttributeValueItem);
			lstRes.Add(CultivationScheduleWatchPanelResPath.CultivationWatchPressureItem);
			lstRes.Add(CultivationScheduleWatchPanelResPath.CultivationWatchTeamItem);
			lstRes.Add(CultivationScheduleWatchPanelResPath.CultivationWatchTitleItem);
		}

		protected override void Initialize()
		{
			((UIBase)(((CultivationScheduleWatchPanelBase)(this)).u_UICultivationWatchTitleItem)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleWatchPanelBase)(this)).u_ComItemListRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			_contentOriginPosition = ((RectTransform)(((CultivationScheduleWatchPanelBase)(this)).u_ComContentRectTransform)).anchoredPosition;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__2))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((CultivationScheduleWatchPanel)(this)).HideItems((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			CultivationWatchItemManager.Release();
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationWatchShowItems>)(new Action<Evt_UI_CultivationWatchShowItems>(OnShowItems)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationWatchHideItems>)(new Action<Evt_UI_CultivationWatchHideItems>(OnHideItems)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationWatchShowItemsOnly>)(new Action<Evt_UI_CultivationWatchShowItemsOnly>(OnShowItems)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationWatchShowItems>)(new Action<Evt_UI_CultivationWatchShowItems>(OnShowItems)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationWatchHideItems>)(new Action<Evt_UI_CultivationWatchHideItems>(OnHideItems)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationWatchShowItemsOnly>)(new Action<Evt_UI_CultivationWatchShowItemsOnly>(OnShowItems)));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__6))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__7))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnShowItems(Evt_UI_CultivationWatchShowItems evt)
		{
			((CultivationScheduleWatchPanel)(this)).SetWatchShowItemData((evt));
			((CultivationScheduleWatchPanel)(this)).StartShowItems((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CultivationSettlementDelay));
		}

		private void SetWatchShowItemData(Evt_UI_CultivationWatchShowItems evt)
		{
			((CultivationScheduleWatchPanel)(this)).StopMoveCoroutine();
			((CultivationScheduleWatchPanel)(this)).RecycleItems();
			((CultivationScheduleWatchPanel)(this)).ResetContentPosition();
			((CultivationWatchTitleItem)(((CultivationScheduleWatchPanelBase)(this)).u_UICultivationWatchTitleItem)).Update((CultivationWatchTitleData)(evt.cultivationWatchTitleData));
			_cultivationWatchItemDatas = evt.cultivationWatchItemDatas;
			((CultivationScheduleWatchPanel)(this)).HandleSpace((List<ICultivationWatchItemData>)(_cultivationWatchItemDatas));
		}

		private void StartShowItems(long delayMs)
		{
			((CultivationScheduleWatchPanel)(this)).StopAwaitShowCoroutine();
			_showCancelToken = new ETCancellationToken();
			((ETTask)(((CultivationScheduleWatchPanel)(this)).ShowItemsAsync((_showVersion), (ETCancellationToken)(_showCancelToken), (delayMs)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowItemsAsync>d__18))]
		private unsafe ETTask ShowItemsAsync(int version, ETCancellationToken token, long delayMs)
		{
			<ShowItemsAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.token = token;
			obj.delayMs = delayMs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AcquireItemAsync>d__19))]
		private unsafe ETTask AcquireItemAsync(ICultivationWatchItem[] result, int index, int itemType)
		{
			<AcquireItemAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.result = result;
			obj.index = index;
			obj.itemType = itemType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe float AttachNewItems(ICultivationWatchItem[] newItems)
		{
			int num = 1;
			int num2 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					items.Add(null);
					goto IL_0073;
				case 5:
					num = ((newItems[num2] == null) ? 3 : 2);
					break;
				default:
					num4 = 1913848805;
					num2 = 0;
					goto IL_009c;
				case 0:
					num2 += 1;
					goto IL_009c;
				case 4:
					if (num2 < newItems.Length)
					{
						num = 5;
						break;
					}
					return num4;
				case 2:
					{
						UIBase uIBase = newItems[num2] as UIBase;
						((Transform)(uIBase.OwnerRectTransform)).SetParent((Transform)(((CultivationScheduleWatchPanelBase)(this)).u_ComContentRectTransform), (((byte)(0))) != 0);
						((Transform)(uIBase.OwnerRectTransform)).SetAsLastSibling();
						float num3 = num4;
						Rect rect = ((RectTransform)(uIBase.OwnerRectTransform)).rect;
						num4 = num3 + ((Rect*)((nint)(&rect)))->height;
						((RectTransform)(uIBase.OwnerRectTransform)).pivot = (new Vector2(1671585825, 1908845755));
						((RectTransform)(uIBase.OwnerRectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
						((RectTransform)(uIBase.OwnerRectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
						items.Add(newItems[num2] as IUIElement<ICultivationWatchItemData>);
						goto IL_0073;
					}
					IL_0073:
					num = 0;
					break;
					IL_009c:
					num = 4;
					break;
				}
			}
		}

		private void ApplyItemsData()
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_990_default;
			__obf_state_990_4:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0048;
			__obf_state_990_1:
				if (items[num2] != null)
				{
					goto __obf_state_990_2;
				}
				goto IL_00a2;
			__obf_state_990_5:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_990_1;
			__obf_state_990_3:
				num3 = Mathf.Min((items.Count), (_cultivationWatchItemDatas.Count));
				num2 = 0;
				goto IL_0048;
			__obf_state_990_default:
				if (_cultivationWatchItemDatas == null)
				{
					return;
				}
				goto __obf_state_990_3;
			__obf_state_990_2:
				{
					((IUIElement<ICultivationWatchItemData>)(items[num2])).SetData((ICultivationWatchItemData)(_cultivationWatchItemDatas[num2]), (num2));
					goto IL_00a2;
				}
			IL_00a2:
				goto __obf_state_990_4;
			IL_0048:
				goto __obf_state_990_5;


		}

		private void DiscardItems(ICultivationWatchItem[] newItems, int[] newTypes, int generation)
		{
			int num = 1;
			ICultivationWatchItem cultivationWatchItem = default;
			bool flag = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((ICultivationWatchItem)(cultivationWatchItem)).Owner));
					goto IL_00fd;
				default:
					num = ((generation != CultivationWatchItemManager.Generation) ? 9 : 5);
					continue;
				case 8:
					if (!(UnityEngine.Object)(((ICultivationWatchItem)(cultivationWatchItem)).Owner) == (UnityEngine.Object)(null))
					{
						num = ((!flag) ? 6 : 2);
						continue;
					}
					goto IL_00fd;
				case 7:
					if (num3 >= newItems.Length)
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					flag = (byte)num4 != 0;
					num3 = 0;
					goto IL_006d;
				case 5:
					num2 = ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 2:
					CultivationWatchItemManager.ReturnItem((ICultivationWatchItem)(cultivationWatchItem), (newTypes[num3]), (Transform)(((CultivationScheduleWatchPanelBase)(this)).u_ComCacheRectTransform));
					goto IL_00fd;
				case 3:
					cultivationWatchItem = newItems[num3];
					if (cultivationWatchItem != null)
					{
						num = 8;
						continue;
					}
					goto IL_00fd;
				case 0:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_006d;
				case 9:
					{
						num2 = 0;
						break;
					}
					IL_006d:
					num = 7;
					continue;
					IL_00fd:
					num = 0;
					continue;
				}
				num4 = num2;
				num = 4;
			}
		}

		[IteratorStateMachine(typeof(<MoveUpAnim>d__23))]
		private IEnumerator<float> MoveUpAnim(float distance, float speed)
		{
			return new <MoveUpAnim>d__23(0)
			{
				<>4__this = this,
				distance = distance,
				speed = speed
			};
		}

		private void HandleSpace(List<ICultivationWatchItemData> cultivationWatchItemDatas)
		{
			if (cultivationWatchItemDatas == null)
			{
				return;
			}
			int num = 1;
			int num2 = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= cultivationWatchItemDatas.Count)
					{
						goto IL_00c0;
					}
					num = 7;
					break;
				case 6:
					flag = (byte)(0) != 0;
					num3 = 0;
					num2 = 0;
					goto IL_0053;
				case 4:
					if (num3 > 0)
					{
						num = 8;
						break;
					}
					return;
				case 2:
					num3 = num2;
					goto IL_00c0;
				case 3:
					flag = (byte)(1) != 0;
					num = 5;
					break;
				default:
					if (cultivationWatchItemDatas.Count <= 0)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					num2 += 1;
					goto IL_0053;
				case 8:
					cultivationWatchItemDatas.Insert(num3, new CultivationWatchSpaceData());
					return;
				case 7:
					{
						num = ((!((ICultivationWatchItemData)(cultivationWatchItemDatas[num2])).GreatSuccess) ? 3 : 2);
						break;
					}
					IL_0053:
					num = 0;
					break;
					IL_00c0:
					if (flag)
					{
						num = 4;
						break;
					}
					return;
				}
			}
		}

		private void OnHideItems(Evt_UI_CultivationWatchHideItems evt)
		{
			((CultivationScheduleWatchPanel)(this)).HideItems(((evt.cleanData ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnShowItems(Evt_UI_CultivationWatchShowItemsOnly evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_shownVersion == _showVersion)
					{
						return;
					}
					break;
				case 0:
					((CultivationScheduleWatchPanel)(this)).StartShowItems((0));
					return;
				}
				num = 0;
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((CultivationScheduleWatchPanel)(this)).StopAwaitShowCoroutine();
					if ((coroutineHandle) != (default))
					{
						break;
					}
					return;
				case 1:
					Timing.KillCoroutines((coroutineHandle));
					coroutineHandle = default;
					return;
				}
				num = 1;
			}
		}

		private void HideItems(bool cleanData = true)
		{
			int num = 0;
			List<ICultivationWatchItemData> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
				{
					((CultivationScheduleWatchPanel)(this)).StopMoveCoroutine();
					((CultivationScheduleWatchPanel)(this)).RecycleItems();
					((CultivationScheduleWatchPanel)(this)).ResetContentPosition();
					List<ICultivationWatchItemData> cultivationWatchItemDatas = _cultivationWatchItemDatas;
					if (cultivationWatchItemDatas == null)
					{
						list = cultivationWatchItemDatas;
						num = 1;
					}
					else
					{
						list = cultivationWatchItemDatas;
						num = 3;
					}
					break;
				}
				default:
					((GameObject)(((CultivationScheduleWatchPanelBase)(this)).u_UICultivationWatchTitleItem.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleWatchPanelBase)(this)).u_ComItemListRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CultivationScheduleWatchPanel)(this)).StopAwaitShowCoroutine();
					if (!cleanData)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					list.Clear();
					return;
				}
			}
		}

		private void RecycleItems()
		{
			int num = 0;
			ICultivationWatchItem cultivationWatchItem = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (items == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<IUIElement<ICultivationWatchItemData>>.Enumerator enumerator = items.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009b:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0045;
									}
									num = 1;
									continue;
								case 2:
									if (((ICultivationWatchItem)(cultivationWatchItem)).Data != null)
									{
										num = 3;
										continue;
									}
									break;
								default:
									cultivationWatchItem = enumerator.Current as ICultivationWatchItem;
									if (cultivationWatchItem != null)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									CultivationWatchItemManager.ReturnItem((ICultivationWatchItem)(cultivationWatchItem), (Transform)(((CultivationScheduleWatchPanelBase)(this)).u_ComCacheRectTransform));
									break;
								}
								goto IL_009b;
								continue;
								end_IL_0045:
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
					items.Clear();
					return;
				}
				}
				num = 1;
			}
		}

		private void ResetItemsShowAnim()
		{
			int num = 0;
			ICultivationWatchItem cultivationWatchItem = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (items == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<IUIElement<ICultivationWatchItemData>>.Enumerator enumerator = items.GetEnumerator();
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
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								case 2:
									CultivationWatchItemManager.ResetShowAnim((ICultivationWatchItem)(cultivationWatchItem));
									break;
								default:
									cultivationWatchItem = enumerator.Current as ICultivationWatchItem;
									if (cultivationWatchItem != null)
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

		private void ResetContentPosition()
		{
			((RectTransform)(((CultivationScheduleWatchPanelBase)(this)).u_ComContentRectTransform)).anchoredPosition = (_contentOriginPosition);
		}

		private void StopAwaitShowCoroutine()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_showVersion = ExprUtility.Add((_showVersion), (1));
					if (_showCancelToken != null)
					{
						break;
					}
					return;
				case 1:
					((ETCancellationToken)(_showCancelToken)).Cancel();
					_showCancelToken = null;
					return;
				}
				num = 1;
			}
		}

		private void StopMoveCoroutine()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((coroutineHandle) != (default))
					{
						break;
					}
					return;
				case 1:
					Timing.KillCoroutines((coroutineHandle));
					coroutineHandle = default;
					return;
				}
				num = 1;
			}
		}
	}
}
