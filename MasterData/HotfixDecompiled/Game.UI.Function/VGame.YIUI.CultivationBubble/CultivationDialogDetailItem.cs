namespace VGame.YIUI.CultivationBubble
{
	public sealed class CultivationDialogDetailItem : CultivationDialogDetailItemBase, ICultivationBubbleItem, IUIBasePoolable
	{
		public enum DialogBubbleType
		{
			None,
			Normal,
			Healing
		}

		public enum PlayState
		{
			None,
			Waiting,
			Playing,
			Finished
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnPlayAnimator>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDialogDetailItem <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDialogDetailItem cultivationDialogDetailItem = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 21, 
						0 => 15, 
						2 => 5, 
						_ => 8, 
					};
					int num3 = default;
					CultivationDialogDetailItemData cultivationDialogDetailItemData = default;
					Action<CultivationDialogDetailItem> playFinished = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							cultivationDialogDetailItem.playState = (PlayState)2;
							((UIBase)(cultivationDialogDetailItem)).SetActive((((byte)(1))) != 0);
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).PlayVoice((string)(((BubbleDialogue)(cultivationDialogDetailItem.CfgData)).WwiseID));
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).PlayAnimator((string)("Show"));
							num3 = 3000;
							cultivationDialogDetailItemData = ((CultivationDialogDetailItem)(cultivationDialogDetailItem)).Data as CultivationDialogDetailItemData;
							if (cultivationDialogDetailItemData != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_04d3;
						case 6:
							cultivationDialogDetailItem.playState = (PlayState)3;
							((UIBase)(cultivationDialogDetailItem)).SetActive((((byte)(0))) != 0);
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).StopVoice();
							playFinished = cultivationDialogDetailItem.PlayFinished;
							if (playFinished != null)
							{
								num2 = 14;
								continue;
							}
							goto end_IL_0037;
						case 20:
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).PlayAnimator((string)("Hide"));
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).DispatchBubbleFinish();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((330), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02a1;
						case 11:
							if (<version>5__2 != cultivationDialogDetailItem.playVersion)
							{
								goto end_IL_0037;
							}
							num2 = 7;
							continue;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0360;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == cultivationDialogDetailItem.playVersion)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 12:
							if (cultivationDialogDetailItem.destroyed)
							{
								goto end_IL_0037;
							}
							goto IL_04c7;
						case 4:
							<version>5__2 = (cultivationDialogDetailItem.playVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
							num2 = 11;
							continue;
						case 7:
							if (cultivationDialogDetailItem.CfgData != null)
							{
								num2 = 17;
								continue;
							}
							goto end_IL_0037;
						case 14:
							playFinished(cultivationDialogDetailItem);
							goto end_IL_0037;
						case 10:
							if (cultivationDialogDetailItem.destroyed)
							{
								goto end_IL_0037;
							}
							num2 = 20;
							continue;
						case 19:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != cultivationDialogDetailItem.playVersion)
							{
								goto end_IL_0037;
							}
							num2 = 12;
							continue;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a1;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							cultivationDialogDetailItem.playState = (PlayState)(1);
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((((BubbleDialogue)(cultivationDialogDetailItem.CfgData)).DelayTime), (1000))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							break;
						case 23:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != cultivationDialogDetailItem.playVersion)
							{
								goto end_IL_0037;
							}
							num2 = 10;
							continue;
						case 3:
							num3 = Mathf.CeilToInt((cultivationDialogDetailItemData.ShowTime * 474423589));
							goto IL_04d3;
						case 1:
							if (!cultivationDialogDetailItem.destroyed)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 16:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((num3), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_0360;
						case 17:
							if (((BubbleDialogue)(cultivationDialogDetailItem.CfgData)).DelayTime > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_04c7;
						default:
							if (cultivationDialogDetailItem.CfgData == null)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						case 22:
							{
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0360:
							num2 = 23;
							continue;
							IL_04d3:
							num2 = 16;
							continue;
							IL_02a1:
							num2 = 9;
							continue;
							IL_04c7:
							num2 = 0;
							continue;
						}
						num2 = 19;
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
		private struct <PlayAfterAnim>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDialogDetailItem <>4__this;

			public BubbleDialogue pData;

			public cfg.Cultivation.EActionStage actionStage;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDialogDetailItem cultivationDialogDetailItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							<version>5__2 = (cultivationDialogDetailItem.playVersion += 1);
							if ((UnityEngine.Object)(((CultivationDialogDetailItemBase)(cultivationDialogDetailItem)).u_ComContentAnimator) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto IL_02fc;
						default:
							num2 = ((num != (1)) ? 5 : 8);
							continue;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013f;
						case 6:
							((Animator)(((CultivationDialogDetailItemBase)(cultivationDialogDetailItem)).u_ComContentAnimator)).Play((string)("Hide"));
							goto IL_02fc;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != cultivationDialogDetailItem.playVersion)
							{
								break;
							}
							num2 = 7;
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0070;
						case 11:
						{
							cultivationDialogDetailItem.CfgData = pData;
							CultivationDialogDetailItemData cultivationDialogDetailItemData = new CultivationDialogDetailItemData
							{
								Content = Lang.GetText((((BubbleDialogue)(pData)).Text), (((byte)(0))) != 0),
								DelayTime = 1913848805,
								ShowTime = ((BubbleDialogue)(pData)).Time
							};
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).Data = (ICultivationBubbleTag)(cultivationDialogDetailItemData);
							((UnityEngine.Object)(((CultivationDialogDetailItem)(cultivationDialogDetailItem)).Owner)).name = (string)(ZString.Format((string)("DialogDetail_Position_{0}"), (((CultivationDialogDetailItem)(cultivationDialogDetailItem)).GetPosition())));
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).UpdateContent((string)(cultivationDialogDetailItemData.Content));
							((CultivationDialogDetailItem)(cultivationDialogDetailItem)).UpdateBGStyle((cfg.bubbleDialogue.Type)((int)((BubbleDialogue)(pData)).Type), (cfg.Cultivation.EActionStage)((int)actionStage));
							eTTask = ((ETTask)(((CultivationDialogDetailItem)(cultivationDialogDetailItem)).OnPlayAnimator())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0070;
						}
						case 7:
							if (cultivationDialogDetailItem.destroyed)
							{
								break;
							}
							num2 = 11;
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((330), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_013f;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0070:
							num2 = 0;
							continue;
							IL_02fc:
							num2 = 1;
							continue;
							IL_013f:
							num2 = 10;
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
		private struct <PlayHideAnimation>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0044;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0041;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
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

		public const string ShowAnimName = "Show";

		public const string HideAnimName = "Hide";

		private const int HideAnimWaitTime = 330;

		private const int DefaultShowTime = 3000;

		public BubbleDialogue CfgData;

		public Action<CultivationDialogDetailItem> PlayFinished;

		private int playVersion;

		private bool destroyed;

		private ulong gameSndInstance;

		private PlayState playState;

		public ICultivationBubbleTag Data { get; set; }

		public GameObject Owner => OwnerGameObject;

		public bool IsWaiting => playState == (PlayState)ExprUtility.Xor((-2097817526), (-2097817525));

		public bool IsPlaying => playState == (PlayState)2;

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((UIBase)(this)).OnDisable();
					if (destroyed)
					{
						return;
					}
					break;
				case 1:
					((CultivationDialogDetailItem)(this)).StopPlayingAnim();
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
			destroyed = (byte)(1) != 0;
			playVersion += 1;
			((CultivationDialogDetailItem)(this)).StopVoice();
		}

		public void OnRelease()
		{
			PlayFinished = null;
			((CultivationDialogDetailItem)(this)).StopPlayingAnim();
			((CultivationDialogDetailItem)(this)).Data = (ICultivationBubbleTag)(null);
		}

		public bool InitData(BubbleDialogue pData, cfg.Cultivation.EActionStage actionStage)
		{
			int num = 2;
			CultivationDialogDetailItemData cultivationDialogDetailItemData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Concat((string)("[DialogDetailItem]Content is empty, Text Id: "), (((BubbleDialogue)(pData)).Text))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					playVersion += 1;
					CfgData = pData;
					cultivationDialogDetailItemData = new CultivationDialogDetailItemData
					{
						Content = Lang.GetText((((BubbleDialogue)(pData)).Text), (((byte)(0))) != 0),
						DelayTime = 1913848805,
						ShowTime = ((BubbleDialogue)(pData)).Time
					};
					num = ((!string.IsNullOrEmpty(cultivationDialogDetailItemData.Content)) ? 0 : 1);
					break;
				case 0:
					((CultivationDialogDetailItem)(this)).Data = (ICultivationBubbleTag)(cultivationDialogDetailItemData);
					((UnityEngine.Object)(((CultivationDialogDetailItem)(this)).Owner)).name = (string)(ZString.Format((string)("DialogDetail_Position_{0}"), (((CultivationDialogDetailItem)(this)).GetPosition())));
					((CultivationDialogDetailItem)(this)).UpdateContent((string)(cultivationDialogDetailItemData.Content));
					((CultivationDialogDetailItem)(this)).UpdateBGStyle((cfg.bubbleDialogue.Type)((int)((BubbleDialogue)(pData)).Type), (cfg.Cultivation.EActionStage)((int)actionStage));
					playState = (PlayState)(0);
					return (byte)(1) != 0;
				}
			}
		}

		public void RefreshData(BubbleDialogue pData, cfg.Cultivation.EActionStage actionStage)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((CfgData == null) ? 0 : 1);
					break;
				case 0:
					((CultivationDialogDetailItem)(this)).InitData((BubbleDialogue)(pData), (cfg.Cultivation.EActionStage)((int)actionStage));
					((ETTask)(((CultivationDialogDetailItem)(this)).OnPlayAnimator())).Coroutine();
					return;
				case 1:
					((ETTask)(((CultivationDialogDetailItem)(this)).PlayAfterAnim((BubbleDialogue)(pData), (cfg.Cultivation.EActionStage)((int)actionStage)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayAfterAnim>d__27))]
		private unsafe ETTask PlayAfterAnim(BubbleDialogue pData, cfg.Cultivation.EActionStage actionStage)
		{
			<PlayAfterAnim>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.pData = pData;
			obj.actionStage = actionStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public int GetPosition()
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((BubbleDialogue)(CfgData)).Position == (Position)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 3);
					break;
				case 1:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetCharacterByStoryID((((BubbleDialogue)(CfgData)).Charater));
					num = ((cultivationCharacterData != null) ? 2 : 4);
					break;
				case 2:
					return cultivationCharacterData.Position;
				case 4:
					return 0;
				case 3:
					return (int)((BubbleDialogue)(CfgData)).Position;
				}
			}
		}

		public void Update()
		{
			int num = 1;
			CultivationDialogDetailItemData cultivationDialogDetailItemData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				default:
					cultivationDialogDetailItemData = ((CultivationDialogDetailItem)(this)).Data as CultivationDialogDetailItemData;
					num = ((cultivationDialogDetailItemData == null) ? 2 : 0);
					break;
				case 0:
					((UnityEngine.Object)(((CultivationDialogDetailItem)(this)).Owner)).name = (string)(ZString.Format((string)("DialogDetail_Position_{0}"), (cultivationDialogDetailItemData.Position)));
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationDialogDetailItem)(this)).UpdateContent((string)(cultivationDialogDetailItemData.Content));
					return;
				}
			}
		}

		public void SetAnchoredPosition(Vector2 position)
		{
		}

		private void UpdateContent(string content)
		{
			((TMP_Text)(((CultivationDialogDetailItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).text = (string)(content);
		}

		private void UpdateBGStyle(cfg.bubbleDialogue.Type bubbleType, cfg.Cultivation.EActionStage actionStage)
		{
			int num;
			if (bubbleType != cfg.bubbleDialogue.Type.NORMAL)
			{
				num = 11;
				goto IL_0008;
			}
			goto IL_008d;
			IL_008d:
			num = 9;
			goto IL_0008;
			IL_0008:
			ref Vector2 reference2 = default;
			ref Vector2 reference3 = default;
			float x = default;
			Vector2 vector = default;
			bool flag = default;
			HorizontalLayoutGroup horizontalLayoutGroup3 = default;
			HorizontalLayoutGroup horizontalLayoutGroup = default;
			int num2 = default;
			while (true)
			{
				ref Vector2 reference;
				float num3;
				HorizontalLayoutGroup horizontalLayoutGroup2;
				int num4;
				switch (num)
				{
				case 9:
					num = ((actionStage == (cfg.Cultivation.EActionStage)2) ? 5 : 7);
					continue;
				case 0:
					reference = ref reference2;
					num3 = 1908845755;
					goto IL_01ec;
				case 7:
					((CultivationDialogDetailItem)(this)).UpdateBGStyle_Day();
					goto IL_0188;
				case 8:
				{
					reference3 = new Vector2(x, 1913848805);
					RectTransform rectTransform = (RectTransform)((UnityEngine.Component)(((CultivationDialogDetailItemBase)(this)).u_ComContentHorizontalLayoutGroup)).transform;
					((RectTransform)(rectTransform)).anchorMin = (vector);
					((RectTransform)(rectTransform)).anchorMax = (vector);
					((RectTransform)(rectTransform)).pivot = (vector);
					((RectTransform)(((TMP_Text)(((CultivationDialogDetailItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).rectTransform)).pivot = (vector);
					HorizontalLayoutGroup horizontalLayoutGroup4 = ((CultivationDialogDetailItemBase)(this)).u_ComContentHorizontalLayoutGroup;
					if (!flag)
					{
						horizontalLayoutGroup3 = horizontalLayoutGroup4;
						num = 1;
					}
					else
					{
						horizontalLayoutGroup3 = horizontalLayoutGroup4;
						num = 4;
					}
					continue;
				}
				case 4:
					horizontalLayoutGroup2 = horizontalLayoutGroup3;
					num4 = 8;
					goto IL_0215;
				case 1:
					horizontalLayoutGroup2 = horizontalLayoutGroup3;
					num4 = 7;
					goto IL_0215;
				case 3:
					((RectOffset)(((LayoutGroup)(((CultivationDialogDetailItemBase)(this)).u_ComContentHorizontalLayoutGroup)).padding)).bottom = (32);
					flag = ((UIStateBinder)(((CultivationDialogDetailItemBase)(this)).u_ComStates)).CurrentState == ExprUtility.Multiply((-1691519837), (0));
					if (!flag)
					{
						reference2 = ref vector;
						num = 6;
					}
					else
					{
						reference2 = ref vector;
						num = 0;
					}
					continue;
				case 5:
					((CultivationDialogDetailItem)(this)).UpdateBGStyle_NightNormal();
					goto IL_0188;
				case 10:
					((CultivationDialogDetailItem)(this)).UpdateBGStyle_Night();
					goto IL_0188;
				case 6:
					reference = ref reference2;
					num3 = 1671585825;
					goto IL_01ec;
				case 2:
					{
						((LayoutGroup)(horizontalLayoutGroup)).childAlignment = (TextAnchor)(num2);
						return;
					}
					IL_0188:
					num = 3;
					continue;
					IL_0215:
					num2 = num4;
					horizontalLayoutGroup = horizontalLayoutGroup2;
					num = 2;
					continue;
					IL_01ec:
					x = num3;
					reference3 = ref reference;
					num = 8;
					continue;
				}
				if (bubbleType == (cfg.bubbleDialogue.Type)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 10;
					continue;
				}
				break;
			}
			goto IL_008d;
		}

		private void UpdateBGStyle_Day()
		{
			int num = 6;
			UIStateBinder uIStateBinder2 = default;
			Transform transform3 = default;
			Vector2 value = default;
			UIStateBinder uIStateBinder3 = default;
			int num3 = default;
			int num2 = default;
			Transform transform = default;
			Vector2 vector = default;
			while (true)
			{
				UIStateBinder uIStateBinder4;
				int num4;
				Transform transform2;
				Vector2 vector2;
				UIStateBinder uIStateBinder;
				switch (num)
				{
				case 7:
					uIStateBinder4 = uIStateBinder2;
					num4 = 1;
					goto IL_00ee;
				case 0:
					transform2 = transform3;
					vector2 = value;
					goto IL_0117;
				case 4:
					uIStateBinder4 = uIStateBinder2;
					num4 = 0;
					goto IL_00ee;
				case 3:
				{
					((UIStateBinder)(uIStateBinder3)).ApplyState((num3));
					Transform transform4 = ((GameObject)(OwnerGameObject)).transform;
					if (!CultivationConstants.DialogItemDayNormalOffsets.TryGetValue(num2, out value))
					{
						transform3 = transform4;
						num = 2;
					}
					else
					{
						transform3 = transform4;
						num = 0;
					}
					break;
				}
				case 5:
					uIStateBinder = uIStateBinder2;
					if (num2 != 2)
					{
						uIStateBinder2 = uIStateBinder;
						num = 4;
						break;
					}
					goto IL_00e2;
				default:
					num2 = ((CultivationDialogDetailItem)(this)).GetPosition();
					uIStateBinder = ((CultivationDialogDetailItemBase)(this)).u_ComStates;
					if (num2 != (1))
					{
						uIStateBinder2 = uIStateBinder;
						num = 5;
						break;
					}
					goto IL_00e2;
				case 2:
					transform2 = transform3;
					vector2 = CultivationConstants.DialogItemDayNormalDefaultOffset;
					goto IL_0117;
				case 1:
					{
						((Transform)(transform)).localPosition = ((Vector3)(vector));
						return;
					}
					IL_0117:
					vector = vector2;
					transform = transform2;
					num = 1;
					break;
					IL_00e2:
					uIStateBinder2 = uIStateBinder;
					num = 7;
					break;
					IL_00ee:
					num3 = num4;
					uIStateBinder3 = uIStateBinder4;
					num = 3;
					break;
				}
			}
		}

		private void UpdateBGStyle_NightNormal()
		{
			int num = 1;
			int num3 = default;
			UIStateBinder uIStateBinder4 = default;
			Transform transform3 = default;
			Vector2 value = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			Transform transform = default;
			Vector2 vector = default;
			while (true)
			{
				UIStateBinder uIStateBinder3;
				UIStateBinder uIStateBinder2;
				int num4;
				Transform transform4;
				Vector2 vector2;
				switch (num)
				{
				default:
					num3 = ((CultivationDialogDetailItem)(this)).GetPosition();
					uIStateBinder3 = ((CultivationDialogDetailItemBase)(this)).u_ComStates;
					if (num3 != 2)
					{
						uIStateBinder4 = uIStateBinder3;
						num = 2;
						break;
					}
					goto IL_00f0;
				case 7:
					uIStateBinder2 = uIStateBinder4;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fc;
				case 2:
					uIStateBinder3 = uIStateBinder4;
					if (num3 != 3)
					{
						uIStateBinder4 = uIStateBinder3;
						num = 7;
						break;
					}
					goto IL_00f0;
				case 3:
					transform4 = transform3;
					vector2 = Vector2.zero;
					goto IL_0125;
				case 5:
					transform4 = transform3;
					vector2 = value;
					goto IL_0125;
				case 4:
					uIStateBinder2 = uIStateBinder4;
					num4 = 1;
					goto IL_00fc;
				case 6:
				{
					((UIStateBinder)(uIStateBinder)).ApplyState((num2));
					Transform transform2 = ((GameObject)(OwnerGameObject)).transform;
					if (!CultivationConstants.DialogItemNightNormalOffsets.TryGetValue(num3, out value))
					{
						transform3 = transform2;
						num = 3;
					}
					else
					{
						transform3 = transform2;
						num = 5;
					}
					break;
				}
				case 0:
					{
						((Transform)(transform)).localPosition = ((Vector3)(vector));
						return;
					}
					IL_00fc:
					num2 = num4;
					uIStateBinder = uIStateBinder2;
					num = 6;
					break;
					IL_0125:
					vector = vector2;
					transform = transform4;
					num = 0;
					break;
					IL_00f0:
					uIStateBinder4 = uIStateBinder3;
					num = 4;
					break;
				}
			}
		}

		private void UpdateBGStyle_Night()
		{
			int num = 4;
			UIStateBinder uIStateBinder2 = default;
			int num4 = default;
			UIStateBinder uIStateBinder3 = default;
			int num3 = default;
			Vector2 value = default;
			Transform transform3 = default;
			Transform transform = default;
			Vector2 vector = default;
			while (true)
			{
				UIStateBinder uIStateBinder4;
				UIStateBinder uIStateBinder;
				int num2;
				Transform transform2;
				Vector2 vector2;
				switch (num)
				{
				case 6:
					uIStateBinder4 = uIStateBinder2;
					if (num4 != 3)
					{
						uIStateBinder2 = uIStateBinder4;
						num = 3;
						break;
					}
					goto IL_00cf;
				default:
					num4 = ((CultivationDialogDetailItem)(this)).GetPosition();
					uIStateBinder4 = ((CultivationDialogDetailItemBase)(this)).u_ComStates;
					if (num4 != 2)
					{
						uIStateBinder2 = uIStateBinder4;
						num = 6;
						break;
					}
					goto IL_00cf;
				case 3:
					uIStateBinder = uIStateBinder2;
					num2 = 2;
					goto IL_00db;
				case 0:
				{
					((UIStateBinder)(uIStateBinder3)).ApplyState((num3));
					Transform transform4 = ((GameObject)(OwnerGameObject)).transform;
					if (!CultivationConstants.DialogItemNightHealingOffsets.TryGetValue(num4, out value))
					{
						transform3 = transform4;
						num = 2;
					}
					else
					{
						transform3 = transform4;
						num = 5;
					}
					break;
				}
				case 7:
					uIStateBinder = uIStateBinder2;
					num2 = 3;
					goto IL_00db;
				case 5:
					transform2 = transform3;
					vector2 = value;
					goto IL_0104;
				case 2:
					transform2 = transform3;
					vector2 = Vector2.zero;
					goto IL_0104;
				case 1:
					{
						((Transform)(transform)).localPosition = ((Vector3)(vector));
						return;
					}
					IL_0104:
					vector = vector2;
					transform = transform2;
					num = 1;
					break;
					IL_00cf:
					uIStateBinder2 = uIStateBinder4;
					num = 7;
					break;
					IL_00db:
					num3 = num2;
					uIStateBinder3 = uIStateBinder;
					num = 0;
					break;
				}
			}
		}

		public void StopPlayingAnim()
		{
			playVersion += 1;
			CfgData = null;
			playState = (PlayState)(0);
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
			((CultivationDialogDetailItem)(this)).StopVoice();
		}

		[AsyncStateMachine(typeof(<OnPlayAnimator>d__37))]
		public unsafe ETTask OnPlayAnimator()
		{
			<OnPlayAnimator>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__38))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__39))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayAnimator(string animName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CultivationDialogDetailItemBase)(this)).u_ComContentAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Animator)(((CultivationDialogDetailItemBase)(this)).u_ComContentAnimator)).Play((string)(animName));
					return;
				}
				num = 1;
			}
		}

		private void PlayVoice(string wwiseID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrWhiteSpace(wwiseID))
					{
						return;
					}
					break;
				case 0:
					gameSndInstance = ((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(wwiseID), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null));
					return;
				}
				num = 0;
			}
		}

		private void StopVoice()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (gameSndInstance == 0L)
					{
						return;
					}
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((gameSndInstance), (((byte)(1))) != 0);
					gameSndInstance = (ulong)ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				num = 0;
			}
		}

		private void DispatchBubbleFinish()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_802_default;
			__obf_state_802_default:
				if (CfgData == null)
				{
					return;
				}
				goto __obf_state_802_2;
			__obf_state_802_2:
				eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent == null)
				{
					return;
				}
				goto __obf_state_802_0;
			__obf_state_802_0:
				((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_BubbleFinish
				{
					BubbleId = ((BubbleDialogue)(CfgData)).ID
				}));
				return;


		}
	}
}
