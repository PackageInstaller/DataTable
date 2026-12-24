namespace VGame.YIUI.PreBattleSystemProgress
{
	[PanelEvent]
	public sealed class PreBattleSystemProgressPanel : PreBattleSystemProgressPanelBase, IYIUIOpen<int, int>, IYIUIOpen
	{
		public enum SystemList
		{
			Audio,
			Vision,
			LifeSupport,
			VST,
			Subconscious,
			VType
		}

		public enum LoadItemType
		{
			Normal,
			Success,
			Error
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ChangeItem>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public PreBattleSystemProgressPanel <>4__this;

			public Evt_PreBattleSystemProgressPanelChange e;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreBattleSystemProgressPanel preBattleSystemProgressPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask awaiter = default;
					LoadItem loadItem = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015e;
						case 0:
							awaiter = ((ETTask)(((LoadItem)(loadItem)).PlayAnimation((PreBattleSystemProgressPanel.LoadItemType)(e.status)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_015e;
						case 2:
							if (((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).isActive((LoadItem)(loadItem), (2)))
							{
								goto IL_0182;
							}
							goto end_IL_0037;
						case 4:
							((ETTask)(awaiter)).GetResult();
							goto end_IL_0037;
						case 3:
							if (!((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).isActive((LoadItem)(loadItem), (ExprUtility.Xor((-2097817526), (-2097817525)))))
							{
								num2 = 2;
								break;
							}
							goto IL_0182;
						default:
							loadItem = preBattleSystemProgressPanel._itemDict[(SystemList)e.type];
							if (!((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).isActive((LoadItem)(loadItem), (0)))
							{
								num2 = 3;
								break;
							}
							goto IL_0182;
						case 1:
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							IL_015e:
							num2 = 4;
							break;
							IL_0182:
							num2 = 0;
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <ClosePanel>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public PreBattleSystemProgressPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreBattleSystemProgressPanel preBattleSystemProgressPanel = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						((Behaviour)(((PreBattleSystemProgressPanelBase)(preBattleSystemProgressPanel)).u_ComPreBattleSystemProgressPanelAnimator)).enabled = (((byte)(1))) != 0;
						Dictionary<SystemList, LoadItem>.Enumerator enumerator = preBattleSystemProgressPanel._itemDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0098:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										goto end_IL_0087;
									}
									((Behaviour)(((LoadItemBase)(enumerator.Current.Value)).u_ComLoadItemAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
									goto IL_0098;
									continue;
									end_IL_0087:
									break;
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
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 0;
					}
					else
					{
						num2 = 3;
					}
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0168;
						default:
							awaiter = ((ETTask)(((BasePanel)(preBattleSystemProgressPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0168;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_0168:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <LoadItem>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public PreBattleSystemProgressPanel <>4__this;

			public Evt_PreBattleSystemProgressPanelLoad e;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreBattleSystemProgressPanel preBattleSystemProgressPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							awaiter = ((ETTask)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).ShowItem((e.type), (e.status)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 1:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_0050:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <OnCloseTween>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleSystemProgressPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreBattleSystemProgressPanel preBattleSystemProgressPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((Animator)(((PreBattleSystemProgressPanelBase)(preBattleSystemProgressPanel)).u_ComPreBattleSystemProgressPanelAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0));
								list.Add(((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((0)))).PlayAnimationWithPositon((((byte)(0))) != 0));
								list.Add(((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((ExprUtility.Xor((-2097817526), (-2097817525)))))).PlayAnimationWithPositon((((byte)(0))) != 0));
								list.Add(((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((2)))).PlayAnimationWithPositon((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01f1;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01f1;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01f1:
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
									goto IL_0270;
								}
								break;
							case 1:
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0270:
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
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__list>5__2 = default;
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
		private struct <OnEventOnCloseAction>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PreBattleSystemProgressPanel <>4__this;

			public int index;

			public int status;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreBattleSystemProgressPanel preBattleSystemProgressPanel = <>4__this;
				bool flag;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).openTask());
								if (index != -1)
								{
									num2 = 4;
									continue;
								}
								goto IL_008e;
							case 1:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0097;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0097;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								list.Add(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).ShowItem((index), (status)));
								goto IL_008e;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									flag = (byte)(1) != 0;
									break;
								}
								IL_008e:
								num2 = 1;
								continue;
								IL_0097:
								num2 = 5;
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
							case 1:
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__list>5__2 = default;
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
		private struct <ShowItem>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleSystemProgressPanel <>4__this;

			public int index;

			public int status;

			private LoadItem <item>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreBattleSystemProgressPanel preBattleSystemProgressPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							if (((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).isActive((LoadItem)(<item>5__2), (1)))
							{
								break;
							}
							num2 = 5;
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0083;
						case 13:
							((GameObject)(<item>5__2.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							((LoadItem)(<item>5__2)).ApplyStatus((PreBattleSystemProgressPanel.LoadItemType)(status));
							eTTask = ((ETTask)(((LoadItem)(<item>5__2)).PlayAnimationWithPositon((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0563;
						case 15:
							num2 = ((preBattleSystemProgressPanel._count >= 3) ? 4 : 10);
							continue;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 12);
							continue;
						case 7:
							((LoadItem)(<item>5__2)).SetIndex((preBattleSystemProgressPanel._count));
							preBattleSystemProgressPanel._queryDict[preBattleSystemProgressPanel._count] = <item>5__2;
							((Transform)(<item>5__2.OwnerRectTransform)).localPosition = (preBattleSystemProgressPanel._positions[preBattleSystemProgressPanel._count]);
							preBattleSystemProgressPanel._count += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_054b;
						case 10:
							if (<item>5__2 != ((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((preBattleSystemProgressPanel._count)))
							{
								num2 = 6;
								continue;
							}
							goto IL_0434;
						case 9:
							((ETTask)(eTTask)).GetResult();
							((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((ExprUtility.Multiply((-1691519837), (0)))))).SetIndex((-1));
							((Transform)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((1)).OwnerRectTransform)).DOLocalMove((preBattleSystemProgressPanel._positions[0]), (-300083321), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((Transform)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((2)).OwnerRectTransform)).DOLocalMove((preBattleSystemProgressPanel._positions[1]), (-1530698754), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((1)))).SetIndex((0));
							preBattleSystemProgressPanel._queryDict[0] = ((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((1));
							((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((2)))).SetIndex((1));
							preBattleSystemProgressPanel._queryDict[1] = ((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((2));
							((Transform)(<item>5__2.OwnerRectTransform)).localPosition = (preBattleSystemProgressPanel._positions[2]);
							((LoadItem)(<item>5__2)).SetIndex((2));
							preBattleSystemProgressPanel._queryDict[2] = <item>5__2;
							goto IL_054b;
						case 12:
							<item>5__2 = preBattleSystemProgressPanel._itemDict[(SystemList)index];
							if (!((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).isActive((LoadItem)(<item>5__2), (0)))
							{
								num2 = 14;
								continue;
							}
							break;
						case 6:
							((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((preBattleSystemProgressPanel._count)))).SetIndex((-1));
							goto IL_0434;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0563;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((LoadItem)(((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).GetIndex((0)))).PlayAnimationWithPositon((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0083;
						case 5:
							if (((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).isActive((LoadItem)(<item>5__2), (2)))
							{
								break;
							}
							num2 = 15;
							continue;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0083:
							num2 = 9;
							continue;
							IL_0434:
							num2 = 7;
							continue;
							IL_054b:
							num2 = 13;
							continue;
							IL_0563:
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
					<item>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<item>5__2 = null;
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
		private struct <openTask>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleSystemProgressPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreBattleSystemProgressPanel preBattleSystemProgressPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((PreBattleSystemProgressPanel)(preBattleSystemProgressPanel)).SetParentNull();
							((Behaviour)(((PreBattleSystemProgressPanelBase)(preBattleSystemProgressPanel)).u_ComPreBattleSystemProgressPanelAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((PreBattleSystemProgressPanelBase)(preBattleSystemProgressPanel)).u_ComPreBattleSystemProgressPanelAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0150;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0150;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Animator)(((PreBattleSystemProgressPanelBase)(preBattleSystemProgressPanel)).u_ComPreBattleSystemProgressPanelAnimator)).Play((Animator.StringToHash((string)("Loop"))));
								break;
							}
							IL_0150:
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

		private List<LoadItem> itemList = new List<LoadItem>();

		private Dictionary<SystemList, LoadItem> _itemDict = new Dictionary<SystemList, LoadItem>();

		private Dictionary<int, LoadItem> _queryDict = new Dictionary<int, LoadItem>();

		private YIUI_PreBattleSystemProgressComponent self;

		private Vector3[] _positions = new Vector3[6];

		private int _count;

		private int indexs;

		protected override void Initialize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((LoadItem)(_itemDict[(SystemList)num2])).SetIndex((num2));
					_queryDict.Add(num2, _itemDict[(SystemList)num2]);
					_positions[num2] = ((Transform)(_itemDict[(SystemList)num2].OwnerRectTransform)).localPosition;
					num2 += 1;
					break;
				case 1:
					if (num2 >= _itemDict.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PreBattleSystemProgressPanelLoad>)(new Action<Evt_PreBattleSystemProgressPanelLoad>(LoadItem)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PreBattleSystemProgressPanelChange>)(new Action<Evt_PreBattleSystemProgressPanelChange>(ChangeItem)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PreBattleSystemProgressPanelClose>)(new Action<Evt_PreBattleSystemProgressPanelClose>(ClosePanel)), (((byte)(0))) != 0);
					_itemDict.Clear();
					_itemDict.Add((SystemList)(0), ((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem);
					_itemDict.Add((SystemList)ExprUtility.Xor((-2097817526), (-2097817525)), ((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_1);
					_itemDict.Add((SystemList)2, ((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_2);
					_itemDict.Add((SystemList)3, ((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_3);
					_itemDict.Add((SystemList)(4), ((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_4);
					_itemDict.Add((SystemList)5, ((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_5);
					self = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PreBattleSystemProgressComponent>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				}
				num = 1;
			}
		}

		private void SetParentNull()
		{
			switch (0)
			{
			default:
			{
				Dictionary<SystemList, LoadItem>.Enumerator enumerator = _itemDict.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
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
								return;
							}
							break;
						}
						((UIBase)(enumerator.Current.Value)).SetActive((((byte)(0))) != 0);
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
		}

		protected override void OnDestroy()
		{
			_count = 0;
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PreBattleSystemProgressPanelLoad>)(new Action<Evt_PreBattleSystemProgressPanelLoad>(LoadItem)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PreBattleSystemProgressPanelChange>)(new Action<Evt_PreBattleSystemProgressPanelChange>(ChangeItem)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PreBattleSystemProgressPanelClose>)(new Action<Evt_PreBattleSystemProgressPanelClose>(ClosePanel)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(int index, int status)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.status = status;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<openTask>d__11))]
		private unsafe ETTask openTask()
		{
			<openTask>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadItem>d__12))]
		private void LoadItem(Evt_PreBattleSystemProgressPanelLoad e)
		{
			<LoadItem>d__12 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.e = e;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<ChangeItem>d__13))]
		private void ChangeItem(Evt_PreBattleSystemProgressPanelChange e)
		{
			<ChangeItem>d__13 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.e = e;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<ClosePanel>d__14))]
		private void ClosePanel(Evt_PreBattleSystemProgressPanelClose e)
		{
			<ClosePanel>d__14 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__15))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowItem>d__17))]
		private unsafe ETTask ShowItem(int index, int status)
		{
			<ShowItem>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.status = status;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool isActive(LoadItem item, int index)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((GameObject)(((PreBattleSystemProgressPanel)(this)).GetIndex((index)).OwnerGameObject)).activeInHierarchy;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((item != ((PreBattleSystemProgressPanel)(this)).GetIndex((index))) ? 2 : 0);
			}
		}

		private LoadItem GetIndex(int index)
		{
			return _queryDict[index];
		}

		[AsyncStateMachine(typeof(<OnEventOnCloseAction>d__21))]
		protected unsafe override ETTask OnEventOnCloseAction()
		{
			<OnEventOnCloseAction>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
