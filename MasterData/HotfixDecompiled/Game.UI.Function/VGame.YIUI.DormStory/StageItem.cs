namespace VGame.YIUI.DormStory
{
	public sealed class StageItem : StageItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StageItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StageItem stageItem = <>4__this;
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
							goto IL_00d0;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((StageItemBase)(stageItem)).u_ComUIAnimationAdapter)).Play((string)("UI_StageItem_Hide"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d0:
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
		private struct <PlayShowAnimation>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StageItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StageItem stageItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((StageItemBase)(stageItem)).u_ComUIAnimationAdapter)).Play((string)("UI_StageItem_Show"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0089;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIAnimationAdapter)(((StageItemBase)(stageItem)).u_ComUIAnimationAdapter)).Play((string)("UI_StageItem_Loop"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_0089:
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

		private const string ShowAnim = "UI_StageItem_Show";

		private const string LoopAnim = "UI_StageItem_Loop";

		private const string HideAnim = "UI_StageItem_Hide";

		private const string PressedAnim = "UI_StageItem_Pressed";

		protected override void Initialize()
		{
		}

		protected override void OnEnable()
		{
			((ETTask)(((StageItem)(this)).PlayShowAnimation())).Coroutine();
		}

		protected override void OnDisable()
		{
			((ETTask)(((StageItem)(this)).PlayHideAnimation())).Coroutine();
		}

		protected override void OnDestroy()
		{
		}

		public void UpdateData(MemoryFragDisplayData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 2;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				TextMeshProUGUI textMeshProUGUI6;
				string text2;
				switch (num)
				{
				case 7:
				{
					((StageItemBase)(this)).ApplyStatestatue((StageItemBase.Estatue)(0));
					TextMeshProUGUI textMeshProUGUI4 = ((StageItemBase)(this)).u_ComStoryNameTextMeshProUGUI;
					if (data.StoryTitle <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI5 = textMeshProUGUI4;
						num = 5;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI4;
						num = 0;
					}
					continue;
				}
				case 4:
					((TMP_Text)(textMeshProUGUI7)).text = (string)(obj2);
					if (!string.IsNullOrEmpty(data.Icon))
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((data.LockedTitle), (((byte)(0))) != 0);
					break;
				case 9:
				{
					((StageItemBase)(this)).ApplyStatestatue((StageItemBase.Estatue)(ExprUtility.Xor((-2097817526), (-2097817525))));
					TextMeshProUGUI textMeshProUGUI8 = ((StageItemBase)(this)).u_ComStoryNameTextMeshProUGUI;
					if (data.LockedTitle <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI2 = textMeshProUGUI8;
						num = 8;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI8;
						num = 6;
					}
					continue;
				}
				case 5:
					textMeshProUGUI6 = textMeshProUGUI5;
					text2 = string.Empty;
					goto IL_01e5;
				case 0:
					textMeshProUGUI6 = textMeshProUGUI5;
					text2 = Lang.GetText((data.StoryTitle), (((byte)(0))) != 0);
					goto IL_01e5;
				default:
					num = ((!data.Unlocked) ? 9 : 7);
					continue;
				case 1:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					return;
				case 3:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((StageItemBase)(this)).u_ComImg_PictureImage), (string)(data.Icon), (string)("StageItem"), (((byte)(0))) != 0);
					return;
				case 8:
					{
						textMeshProUGUI = textMeshProUGUI2;
						text = "未解锁";
						break;
					}
					IL_01e5:
					obj2 = text2;
					textMeshProUGUI7 = textMeshProUGUI6;
					num = 4;
					continue;
				}
				obj = text;
				textMeshProUGUI3 = textMeshProUGUI;
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__9))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void PlayPressedAnimation()
		{
			((ETTask)(((UIAnimationAdapter)(((StageItemBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_StageItem_Pressed"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__11))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
