namespace Slate.ActionClips
{
	[Name("坐姿高度偏移事件配置")]
	[Attachable(new System.Type[] { typeof(CSitOffsetIKTransTrack) })]
	[Category("C类编辑器")]
	public class CSitOffsetIKTransClip : BaseDialogueActorActionClip<CSitHeightOffsetClipParams>, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CSitOffsetIKTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CSitOffsetIKTransClip cSitOffsetIKTransClip = <>4__this;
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
							goto IL_0062;
						default:
							((Slate.ActionClip)(cSitOffsetIKTransClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0062;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0062:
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

		private GameObject performer;

		public override string info => "eventSitHeightOffset: " + ((BaseDialogueActorActionClip<CSitHeightOffsetClipParams>)(this)).GetCfg().pelvisHeightOffset;

		[AsyncStateMachine(typeof(<Prepare>d__3))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CSitOffsetIKTransClip.<Prepare>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 8;
			CharacterPerformMaster characterPerformMaster = default;
			CSitOffsetIKTransTrack cSitOffsetIKTransTrack = default;
			while (true)
			{
				switch (num)
				{
				default:
					performer = ((Slate.ActionClip)(this)).GetActor();
					characterPerformMaster = ((GameObject)(performer)).GetComponent<CharacterPerformMaster>();
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_023f;
				case 2:
					((CSitOffsetIKTransTrack)(cSitOffsetIKTransTrack)).ClearOffsetWhenExitTrack = (((byte)(0))) != 0;
					return;
				case 7:
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_00c4;
				case 10:
					((CharacterPerformMaster)(characterPerformMaster)).RevertSitOffsetWhenStoryEnd = (((byte)(1))) != 0;
					goto IL_0120;
				case 14:
					cSitOffsetIKTransTrack = ((Slate.ActionClip)(this)).parent as CSitOffsetIKTransTrack;
					switch (((BaseDialogueActorActionClip<CSitHeightOffsetClipParams>)(this)).GetCfg().restoreType)
					{
					default:
						return;
					case SitOffsetRestoreType.DoNothing:
						num = 5;
						break;
					case SitOffsetRestoreType.EndOfCutscene:
						num = 7;
						break;
					case SitOffsetRestoreType.EndOfStory:
						num = 4;
						break;
					}
					break;
				case 12:
					if ((UnityEngine.Object)(cSitOffsetIKTransTrack) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(cSitOffsetIKTransTrack) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					return;
				case 4:
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0120;
				case 5:
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0229;
				case 1:
					((CharacterPerformMaster)(characterPerformMaster)).SetNewSitPelvisHeightOffset((((BaseDialogueActorActionClip<CSitHeightOffsetClipParams>)(this)).GetCfg().pelvisHeightOffset), (((BaseDialogueActorActionClip<CSitHeightOffsetClipParams>)(this)).GetCfg().pelvisHeightBlendTime), ((((BaseDialogueActorActionClip<CSitHeightOffsetClipParams>)(this)).GetCfg().useIkFootOffset ? ((byte)1) : ((byte)0))) != 0, ((((BaseDialogueActorActionClip<CSitHeightOffsetClipParams>)(this)).GetCfg().useIKFootOffsetWhenBodyUp ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((BaseDialogueActorActionClip<CSitHeightOffsetClipParams>)(this)).GetCutsceneInstanceID()));
					goto IL_023f;
				case 3:
					if ((UnityEngine.Object)(cSitOffsetIKTransTrack) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 15:
					((CSitOffsetIKTransTrack)(cSitOffsetIKTransTrack)).ClearOffsetWhenExitTrack = (((byte)(1))) != 0;
					return;
				case 9:
					((CharacterPerformMaster)(characterPerformMaster)).RevertSitOffsetWhenStoryEnd = (((byte)(1))) != 0;
					goto IL_00c4;
				case 11:
					((CSitOffsetIKTransTrack)(cSitOffsetIKTransTrack)).ClearOffsetWhenExitTrack = (((byte)(0))) != 0;
					return;
				case 13:
					((CharacterPerformMaster)(characterPerformMaster)).RevertSitOffsetWhenStoryEnd = (((byte)(0))) != 0;
					goto IL_0229;
				case 6:
					{
						if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_023f;
					}
					IL_0120:
					num = 3;
					break;
					IL_023f:
					num = 14;
					break;
					IL_0229:
					num = 12;
					break;
					IL_00c4:
					num = 0;
					break;
				}
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}
	}
}
