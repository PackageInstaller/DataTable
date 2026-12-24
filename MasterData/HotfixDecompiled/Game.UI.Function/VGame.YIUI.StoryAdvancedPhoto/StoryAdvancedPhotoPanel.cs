namespace VGame.YIUI.StoryAdvancedPhoto
{
	[PanelEvent]
	public sealed class StoryAdvancedPhotoPanel : StoryAdvancedPhotoPanelBase, IYIUIOpen<bool, bool, System.Action>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryAdvancedPhotoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryAdvancedPhotoPanel storyAdvancedPhotoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								storyAdvancedPhotoPanel._testMode = (byte)(0) != 0;
								flag = (byte)(1) != 0;
								break;
							}
							IL_008f:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryAdvancedPhotoPanel <>4__this;

			public bool p1;

			public bool p2;

			public System.Action action;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryAdvancedPhotoPanel storyAdvancedPhotoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								storyAdvancedPhotoPanel._testMode = p1;
								storyAdvancedPhotoPanel._transStage = p2;
								storyAdvancedPhotoPanel._action = action;
								flag = (byte)(1) != 0;
								break;
							}
							IL_00df:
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
		private struct <OnTakePhotoEnd>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryAdvancedPhotoPanel <>4__this;

			public Texture2D photo;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryAdvancedPhotoPanel storyAdvancedPhotoPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					System.Action action = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							System.Action action2 = storyAdvancedPhotoPanel._action;
							if (action2 == null)
							{
								action = action2;
								num2 = 1;
							}
							else
							{
								action = action2;
								num2 = 6;
							}
							continue;
						}
						default:
							num2 = ((num == (1)) ? 13 : 7);
							continue;
						case 6:
							action();
							goto case 1;
						case 5:
							eTTask = ((ETTask)(((BasePanel)(storyAdvancedPhotoPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0134;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (!storyAdvancedPhotoPanel._transStage)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f9;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							storyAdvancedPhotoPanel._action = null;
							goto IL_01f9;
						case 7:
							Log.LogInfo((string)("[Cultivation][PhotoPanel] 拍照完成回调: _testMode:{0} _transStage:{1}"), ((storyAdvancedPhotoPanel._testMode ? ((byte)1) : ((byte)0))) != 0, ((storyAdvancedPhotoPanel._transStage ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).SaveMemoryCard((Texture2D)(photo)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0344;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 11:
							Log.LogInfo((string)("[Cultivation][PhotoPanel] 立即进结算：拍照面板驱动切换下一阶段(结算)"));
							((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStage((cfg.Cultivation.EScheduleStageType)(980));
							goto IL_00bb;
						case 14:
							((ETTask)(eTTask)).GetResult();
							UnityEngine.Object.Destroy((UnityEngine.Object)(photo));
							Log.LogInfo((string)("[Cultivation][PhotoPanel] 回忆卡保存完成"));
							if (!storyAdvancedPhotoPanel._testMode)
							{
								num2 = 8;
								continue;
							}
							goto IL_00bb;
						case 8:
							if (storyAdvancedPhotoPanel._transStage)
							{
								num2 = 11;
								continue;
							}
							goto IL_00bb;
						case 1:
							num2 = 12;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0344;
						case 15:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								Log.LogInfo((string)("[Cultivation][PhotoPanel] 拍照面板已关闭"));
								break;
							}
							IL_0134:
							num2 = 10;
							continue;
							IL_00bb:
							num2 = 5;
							continue;
							IL_0344:
							num2 = 14;
							continue;
							IL_01f9:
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
		private struct <TakePhoto>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryAdvancedPhotoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryAdvancedPhotoPanel CS$<>8__locals6 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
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
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						default:
							if (CS$<>8__locals6._photoTriggered)
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							CS$<>8__locals6._photoTriggered = (byte)(1) != 0;
							eTTask = ((ETTask)(((Animator)(((StoryAdvancedPhotoPanelBase)(CS$<>8__locals6)).u_ComCultivationPhotosPanleAnimator)).PlayAndWaitAnimation((ClickHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00dd;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((UI_AdvancedPhotoSystem)(((StoryAdvancedPhotoPanelBase)(CS$<>8__locals6)).u_ComPhotoViewUI_AdvancedPhotoSystem)).TakePhotoWithEffectsAndEndAction((Action<Texture2D>)((Action<Texture2D>)((Texture2D photo) =>
								{
									int num3 = 1;
									while (true)
									{
										switch (num3)
										{
										case 2:
											CS$<>8__locals6._photoTriggered = (byte)(0) != 0;
											return;
										default:
											num3 = ((UnityEngine.Object)(photo) == (UnityEngine.Object)(null) ? 2 : 0);
											break;
										case 0:
											((ETTask)(((StoryAdvancedPhotoPanel)(CS$<>8__locals6)).OnTakePhotoEnd((Texture2D)(photo)))).Coroutine();
											return;
										}
									}
								})));
								break;
							}
							IL_00dd:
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

		private bool _photoTriggered;

		private bool _testMode;

		private bool _transStage;

		private static int ClickHash = Animator.StringToHash((string)("Click"));

		private System.Action _action;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationTakePhoto>)(new Action<Evt_UI_CultivationTakePhoto>(OnTakePhoto)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationTakePhoto>)(new Action<Evt_UI_CultivationTakePhoto>(OnTakePhoto)));
			_photoTriggered = (byte)(0) != 0;
			_testMode = (byte)(0) != 0;
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(bool p1, bool p2, System.Action action)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.action = action;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventTakePhotoAction()
		{
			((ETTask)(((StoryAdvancedPhotoPanel)(this)).TakePhoto())).Coroutine();
		}

		private void OnTakePhoto(Evt_UI_CultivationTakePhoto evtUI)
		{
			((ETTask)(((StoryAdvancedPhotoPanel)(this)).TakePhoto())).Coroutine();
		}

		[AsyncStateMachine(typeof(<TakePhoto>d__14))]
		private unsafe ETTask TakePhoto()
		{
			<TakePhoto>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnTakePhotoEnd>d__15))]
		private unsafe ETTask OnTakePhotoEnd(Texture2D photo)
		{
			<OnTakePhotoEnd>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.photo = photo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
