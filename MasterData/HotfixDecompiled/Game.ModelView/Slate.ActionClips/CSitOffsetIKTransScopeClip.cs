namespace Slate.ActionClips
{
	[Name("坐姿高度偏移范围配置")]
	[Attachable(new System.Type[] { typeof(CSitOffsetIKTransTrack) })]
	[Category("C类编辑器")]
	public class CSitOffsetIKTransScopeClip : BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CSitOffsetIKTransScopeClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CSitOffsetIKTransScopeClip cSitOffsetIKTransScopeClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c7;
						default:
							((CSitOffsetIKTransScopeClip)(cSitOffsetIKTransScopeClip)).DoOnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c7;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c7:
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

		private GameObject performer;

		private CharacterPerformMaster master;

		private CSitOffsetIKTransTrack track;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override string info => "scopeSitHeightOffset: " + ((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().pelvisHeightOffset;

		[AsyncStateMachine(typeof(<Prepare>d__9))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CSitOffsetIKTransScopeClip.<Prepare>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void DoOnEnter()
		{
						goto __obf_state_658_default;
			__obf_state_658_3:
				((CSitOffsetIKTransTrack)(track)).ClearOffsetWhenExitTrack = (((byte)(1))) != 0;
				return;
			__obf_state_658_4:
				master = ((GameObject)(performer)).GetComponent<CharacterPerformMaster>();
				goto IL_0164;
			__obf_state_658_2:
				if ((UnityEngine.Object)(track) == (UnityEngine.Object)(null))
				{
					goto __obf_state_658_10;
				}
				goto IL_0106;
			__obf_state_658_default:
				if ((UnityEngine.Object)(performer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_658_0;
				}
				goto IL_0041;
			__obf_state_658_0:
				performer = ((Slate.ActionClip)(this)).GetActor();
				goto IL_0041;
			__obf_state_658_10:
				track = ((Slate.ActionClip)(this)).parent as CSitOffsetIKTransTrack;
				goto IL_0106;
			__obf_state_658_5:
				if ((UnityEngine.Object)(master) == (UnityEngine.Object)(null))
				{
					goto __obf_state_658_4;
				}
				goto IL_0164;
			__obf_state_658_6:
				if (!(UnityEngine.Object)(performer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_658_5;
				}
				return;
			__obf_state_658_9:
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_658_1;
				}
				goto IL_0170;
			__obf_state_658_11:
				if ((UnityEngine.Object)(track) != (UnityEngine.Object)(null))
				{
					goto __obf_state_658_3;
				}
				return;
			__obf_state_658_7:
				if ((UnityEngine.Object)(master) != (UnityEngine.Object)(null))
				{
					goto __obf_state_658_9;
				}
				goto IL_0170;
			__obf_state_658_1:
				{
					((CharacterPerformMaster)(master)).SetNewSitPelvisHeightOffset((((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().pelvisHeightOffset), (((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().pelvisHeightEnterBlendTime), ((((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().useIkFootOffset ? ((byte)1) : ((byte)0))) != 0, ((((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().useIKFootOffsetWhenBodyUp ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCutsceneInstanceID()));
					goto IL_0170;
				}
			IL_0041:
				goto __obf_state_658_6;
			IL_0170:
				goto __obf_state_658_2;
			IL_0106:
				goto __obf_state_658_11;
			IL_0164:
				goto __obf_state_658_7;


		}

		private void DoOnExit()
		{
						goto __obf_state_659_default;
			__obf_state_659_3:
				((CSitOffsetIKTransTrack)(track)).ClearOffsetWhenExitTrack = (((byte)(0))) != 0;
				return;
			__obf_state_659_1:
				((CharacterPerformMaster)(master)).SetNewSitPelvisHeightOffset((1913848805), (((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().pelvisHeightExitBlendTime), ((((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().useIkFootOffset ? ((byte)1) : ((byte)0))) != 0, ((((BaseDialogueActorActionClip<CSitHeightOffsetScopeClipParams>)(this)).GetCfg().useIKFootOffsetWhenBodyUp ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))));
				goto IL_01e4;
			__obf_state_659_5:
				if ((UnityEngine.Object)(master) != (UnityEngine.Object)(null))
				{
					goto __obf_state_659_9;
				}
				goto IL_01e4;
			__obf_state_659_7:
				if ((UnityEngine.Object)(track) != (UnityEngine.Object)(null))
				{
					goto __obf_state_659_3;
				}
				return;
			__obf_state_659_4:
				track = ((Slate.ActionClip)(this)).parent as CSitOffsetIKTransTrack;
				goto IL_01b0;
			__obf_state_659_9:
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_659_1;
				}
				goto IL_01e4;
			__obf_state_659_default:
				if ((UnityEngine.Object)(performer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_659_0;
				}
				goto IL_0225;
			__obf_state_659_11:
				if ((UnityEngine.Object)(track) == (UnityEngine.Object)(null))
				{
					goto __obf_state_659_4;
				}
				goto IL_01b0;
			__obf_state_659_2:
				master = ((GameObject)(performer)).GetComponent<CharacterPerformMaster>();
				goto IL_010c;
			__obf_state_659_0:
				performer = ((Slate.ActionClip)(this)).GetActor();
				goto IL_0225;
			__obf_state_659_6:
				if (!(UnityEngine.Object)(performer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_659_10;
				}
				return;
			__obf_state_659_10:
				{
					if ((UnityEngine.Object)(master) == (UnityEngine.Object)(null))
					{
						goto __obf_state_659_2;
					}
					goto IL_010c;
				}
			IL_01e4:
				goto __obf_state_659_11;
			IL_010c:
				goto __obf_state_659_5;
			IL_0225:
				goto __obf_state_659_6;
			IL_01b0:
				goto __obf_state_659_7;


		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((CSitOffsetIKTransScopeClip)(this)).DoOnEnter();
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			((CSitOffsetIKTransScopeClip)(this)).DoOnExit();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			((CSitOffsetIKTransScopeClip)(this)).DoOnEnter();
		}

		protected override void OnReverse()
		{
			((Slate.ActionClip)(this)).OnReverse();
			((CSitOffsetIKTransScopeClip)(this)).DoOnExit();
		}
	}
}
