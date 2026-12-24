namespace VGame.YIUI.BeforeBattleAnimation
{
	[PanelEvent]
	public sealed class BeforeBattleAnimationPanel : BeforeBattleAnimationPanelBase, IYIUIOpen<EBeforeLoadingAnimationMode>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BeforeBattleAnimationPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BeforeBattleAnimationPanel beforeBattleAnimationPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 4);
						ETTask eTTask = default;
						Animator animator = default;
						GameObject gameObject = default;
						object obj2 = default;
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_010b;
							case 6:
								obj = null;
								goto IL_028e;
							case 7:
								list.Add(((Animator)(animator)).PlayAndWaitAnimationEnd((VolumeHideHash), (1913848805), (1908845755), (0)));
								goto IL_025a;
							default:
							{
								list.Add(((Animator)(((BeforeBattleAnimationPanelBase)(beforeBattleAnimationPanel)).u_ComPanelAnimator)).PlayAndWaitAnimation((((BeforeBattleAnimationPanel)(beforeBattleAnimationPanel)).GetPanelHideAnimationHash()), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								GameObject gameObject2 = ((UIPostProcessComponent)(UIPostProcessComponentSystem.GetOrAdd((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())))).GetVolumePrefab((beforeBattleAnimationPanel.curVolumeId));
								if ((object)gameObject2 == null)
								{
									gameObject = gameObject2;
									num2 = 6;
								}
								else
								{
									gameObject = gameObject2;
									num2 = 2;
								}
								continue;
							}
							case 3:
								animator = (Animator)obj2;
								if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
								{
									num2 = 7;
									continue;
								}
								goto IL_025a;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_010b;
							case 8:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								obj = ((GameObject)(gameObject)).GetComponent<Animator>();
								goto IL_028e;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
									Evt_HidePostProcessPrefab evt_HidePostProcessPrefab = new Evt_HidePostProcessPrefab
									{
										VolumeId = beforeBattleAnimationPanel.curVolumeId
									};
									TraceRt.ViewEnter((0x2D0EA664 ^ 667610607));
									((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HidePostProcessPrefab));
									TraceRt.ViewExit();
									break;
								}
								IL_028e:
								obj2 = obj;
								num2 = 3;
								continue;
								IL_010b:
								num2 = 5;
								continue;
								IL_025a:
								num2 = 0;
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
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__tasks>5__2 = default;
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BeforeBattleAnimationPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BeforeBattleAnimationPanel beforeBattleAnimationPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								beforeBattleAnimationPanel._animMode = (EBeforeLoadingAnimationMode)(0);
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_007d:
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BeforeBattleAnimationPanel <>4__this;

			public EBeforeLoadingAnimationMode p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BeforeBattleAnimationPanel beforeBattleAnimationPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0074;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								beforeBattleAnimationPanel._animMode = p1;
								flag = (byte)(1) != 0;
								break;
							}
							IL_0074:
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
		private struct <PlayAniShow>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BeforeBattleAnimationPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BeforeBattleAnimationPanel beforeBattleAnimationPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 6);
						ETTask eTTask = default;
						GameObject gameObject = default;
						Animator animator = default;
						object obj = default;
						while (true)
						{
							object obj2;
							switch (num2)
							{
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 7:
								obj2 = ((GameObject)(gameObject)).GetComponent<Animator>();
								goto IL_0330;
							default:
							{
								UIPostProcessComponent uIPostProcessComponent = UIPostProcessComponentSystem.GetOrAdd((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene()));
								beforeBattleAnimationPanel.curVolumeId = ((UIPostProcessComponent)(uIPostProcessComponent)).AddVolumePrefab((VolumePrefabAssetPathType)(1), (string)(null), ((FP)(0)), (default));
								GameObject gameObject2 = ((UIPostProcessComponent)(uIPostProcessComponent)).GetVolumePrefab((beforeBattleAnimationPanel.curVolumeId));
								if ((object)gameObject2 == null)
								{
									gameObject = gameObject2;
									num2 = 3;
								}
								else
								{
									gameObject = gameObject2;
									num2 = 7;
								}
								continue;
							}
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00d9;
							case 8:
								list.Add(((Animator)(animator)).PlayAndWaitAnimation((VolumeShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0));
								goto IL_00f3;
							case 3:
								obj2 = null;
								goto IL_0330;
							case 0:
								animator = (Animator)obj;
								if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
								{
									num2 = 8;
									continue;
								}
								goto IL_00f3;
							case 5:
								list.Add(((Animator)(((BeforeBattleAnimationPanelBase)(beforeBattleAnimationPanel)).u_ComPanelAnimator)).PlayAndWaitAnimation((((BeforeBattleAnimationPanel)(beforeBattleAnimationPanel)).GetPanelShowAnimationHash()), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30094), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_00d9;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00f3:
								num2 = 5;
								continue;
								IL_00d9:
								num2 = 2;
								continue;
								IL_0330:
								obj = obj2;
								num2 = 0;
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
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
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
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__tasks>5__2 = default;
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

		private EBeforeLoadingAnimationMode _animMode;

		private int curVolumeId = -1;

		private static readonly int NormalShowHash = Animator.StringToHash((string)("panel_vx_02_CutScene_In"));

		private static readonly int NormalHideHash = Animator.StringToHash((string)("panel_vx_02_CutScene_Out"));

		private static readonly int NightShowHash = Animator.StringToHash((string)("Show"));

		private static readonly int NightHideHash = Animator.StringToHash((string)("Hide"));

		private static readonly int VolumeShowHash = Animator.StringToHash((string)("UI_PP_RadiuBlur_In"));

		private static readonly int VolumeHideHash = Animator.StringToHash((string)("UI_PP_RadiuBlur_Out"));

		[AsyncStateMachine(typeof(<OnCloseTween>d__8))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayAniShow>d__9))]
		public unsafe ETTask PlayAniShow()
		{
			<PlayAniShow>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetPanelShowAnimationHash()
		{
			switch (0)
			{
			default:
				if (_animMode == (EBeforeLoadingAnimationMode)(1))
				{
					return NightShowHash;
				}
				return NormalShowHash;
			}
		}

		private int GetPanelHideAnimationHash()
		{
			switch (0)
			{
			default:
				if (_animMode == (EBeforeLoadingAnimationMode)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return NightHideHash;
				}
				return NormalHideHash;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(EBeforeLoadingAnimationMode p1)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
