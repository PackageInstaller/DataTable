namespace Slate.ActionClips
{
	[Name("手持物区域配置")]
	[Attachable(new System.Type[] { typeof(CLeftHandheldTrack) })]
	[Category("C类编辑器")]
	public class CLeftHandheldClip : BaseDialogueActorActionClip<CHandHeldParams>, ICutscenePreload, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CLeftHandheldClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CLeftHandheldClip cLeftHandheldClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						default:
							if (cLeftHandheldClip.loadTimes <= 0)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							eTTask = ((ETTask)(((CLeftHandheldClip)(cLeftHandheldClip)).SetEnter())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_005f;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_005f:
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
		private struct <SetEnter>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CLeftHandheldClip <>4__this;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CLeftHandheldClip cLeftHandheldClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 6);
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_01b5;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 3:
							if ((UnityEngine.Object)(cLeftHandheldClip.handheldManager) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							break;
						default:
							if (cLeftHandheldClip._entered)
							{
								break;
							}
							num2 = 5;
							continue;
						case 5:
							cLeftHandheldClip.performer = ((Slate.ActionClip)(cLeftHandheldClip)).GetActor();
							cLeftHandheldClip.handheldManager = ((GameObject)(cLeftHandheldClip.performer)).GetComponent<HandheldManage>();
							((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().handheldSlotID = 1;
							if ((UnityEngine.Object)(cLeftHandheldClip.performer) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							taskAwaiter = ((CHandHeldParams)(((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg())).LoadHandHeldConfigAssets((((byte)(0))) != 0).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01b5;
						case 2:
							{
								taskAwaiter.GetResult();
								HandHoldState handHoldState = new HandHoldState
								{
									objectID = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectID,
									useHandAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().overwriteHandAnim,
									useHoldObject = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().isHoldingObject,
									useHoldObjectAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().useHoldObjectAnim,
									overwriteRightHand = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().overwriteRightHand,
									overwriteLeftHand = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().overwriteLeftHand,
									handAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().overwriteAnim,
									holdObject = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObject,
									holdObjectAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimation,
									playingMode = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().playingMode,
									startTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().startTime,
									loopStartTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().loopStartTime,
									endTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().endTime,
									holdObjectAnimBlendToNext = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimBlendToNext,
									holdObjectAnimBlendType = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimBlendType,
									holdObjectAnimBlendTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimBlendTime,
									holdObjectAnimBlendCurve = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimBlendCurve,
									holdObjectAnimStaticBlendType = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimStaticBlendType,
									holdObjectAnimStaticBlendTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimStaticBlendTime,
									holdObjectAnimStaticBlendCurve = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().holdObjectAnimStaticBlendCurve,
									refBoneName = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().refBoneName,
									positionOffset = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().positionOffset,
									rotateOffset = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().rotateOffset,
									localscale = ((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().localScale
								};
								((HandheldManage)(cLeftHandheldClip.handheldManager)).ClipRelevanceSetHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(cLeftHandheldClip)).GetCfg().handheldSlotID), (HandHoldState)(handHoldState), (cLeftHandheldClip));
								cLeftHandheldClip.loadTimes += 1;
								cLeftHandheldClip._entered = (byte)(1) != 0;
								break;
							}
							IL_01b5:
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

		private HandheldManage handheldManager;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		private int loadTimes;

		private bool _entered;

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

		public override string info => "左手手持物片段";

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = 1;
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().refBoneName = "Bip01_L_Hand";
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().overwriteLeftHand = (byte)(1) != 0;
		}

		[AsyncStateMachine(typeof(<SetEnter>d__11))]
		private unsafe ETTask SetEnter()
		{
			<SetEnter>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CLeftHandheldClip.<SetEnter>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Prepare>d__12))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CLeftHandheldClip.<Prepare>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((ETTask)(((CLeftHandheldClip)(this)).SetEnter())).Coroutine();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			((ETTask)(((CLeftHandheldClip)(this)).SetEnter())).Coroutine();
		}

		protected override void OnExit()
		{
						goto __obf_state_642_default;
			__obf_state_642_0:
				if (loadTimes <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_642_1;
			__obf_state_642_3:
				if ((UnityEngine.Object)(handheldManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_642_2;
				}
				return;
			__obf_state_642_1:
				((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = ExprUtility.Xor((-2097817526), (-2097817525));
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_642_3;
				}
				return;
			__obf_state_642_2:
				((HandheldManage)(handheldManager)).ClipRelevanceClearHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID));
				loadTimes -= 1;
				return;
			__obf_state_642_default:
				_entered = (byte)(0) != 0;
				if (!((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().holdObjectAnimBlendToNext)
				{
					goto __obf_state_642_0;
				}
				return;


		}

		protected override void OnReverse()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(handheldManager) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((HandheldManage)(handheldManager)).ClipRelevanceClearHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID));
					loadTimes = ExprUtility.Subtract((loadTimes), (1));
					return;
				case 0:
					if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				}
				_entered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = ExprUtility.Xor((-2097817526), (-2097817525));
				if (loadTimes <= 0)
				{
					return;
				}
				num = 0;
			}
		}

		protected override void OnRootDisabled()
		{
			((CLeftHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		public override void OnCutsceneStopped()
		{
			((CLeftHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		protected override void OnRootDestroyed()
		{
			((CLeftHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		private void ReleaseToPendingHandoff()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_entered = (byte)(0) != 0;
					if (loadTimes <= 0)
					{
						return;
					}
					break;
				case 1:
					loadTimes = 0;
					((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = ExprUtility.Xor((-2097817526), (-2097817525));
					HandheldPendingReleaseResolver.MarkPendingRelease((HandheldManage)(handheldManager), (((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID), (this));
					return;
				}
				num = 1;
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((CHandHeldParams)(((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg())).GetDependencies((List<string>)(lstRes));
		}
	}
}
