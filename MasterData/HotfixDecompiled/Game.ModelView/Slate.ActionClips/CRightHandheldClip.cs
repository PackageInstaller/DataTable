namespace Slate.ActionClips
{
	[Name("手持物区域配置")]
	[Attachable(new System.Type[] { typeof(CRightHandheldTrack) })]
	[Category("C类编辑器")]
	public class CRightHandheldClip : BaseDialogueActorActionClip<CHandHeldParams>, ICutscenePreload, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CRightHandheldClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CRightHandheldClip cRightHandheldClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((CRightHandheldClip)(cRightHandheldClip)).SetEnter())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0051;
						default:
							if (cRightHandheldClip.loadTimes <= 0)
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0051;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0051:
							num2 = 4;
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
		private struct <SetEnter>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CRightHandheldClip <>4__this;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CRightHandheldClip cRightHandheldClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 0:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_009f;
						case 6:
							if ((UnityEngine.Object)(cRightHandheldClip.handheldManager) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						case 2:
							cRightHandheldClip.performer = ((Slate.ActionClip)(cRightHandheldClip)).GetActor();
							cRightHandheldClip.handheldManager = ((GameObject)(cRightHandheldClip.performer)).GetComponent<HandheldManage>();
							((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().handheldSlotID = 0;
							if ((UnityEngine.Object)(cRightHandheldClip.performer) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								break;
							}
							goto end_IL_0037;
						default:
							if (cRightHandheldClip._entered)
							{
								goto end_IL_0037;
							}
							num2 = 2;
							break;
						case 5:
						{
							taskAwaiter.GetResult();
							HandHoldState handHoldState = new HandHoldState
							{
								objectID = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectID,
								useHandAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().overwriteHandAnim,
								useHoldObject = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().isHoldingObject,
								useHoldObjectAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().useHoldObjectAnim,
								overwriteRightHand = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().overwriteRightHand,
								overwriteLeftHand = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().overwriteLeftHand,
								handAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().overwriteAnim,
								holdObject = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObject,
								holdObjectAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimation,
								playingMode = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().playingMode,
								startTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().startTime,
								loopStartTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().loopStartTime,
								endTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().endTime,
								holdObjectAnimBlendToNext = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimBlendToNext,
								holdObjectAnimBlendType = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimBlendType,
								holdObjectAnimBlendTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimBlendTime,
								holdObjectAnimBlendCurve = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimBlendCurve,
								holdObjectAnimStaticBlendType = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimStaticBlendType,
								holdObjectAnimStaticBlendTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimStaticBlendTime,
								holdObjectAnimStaticBlendCurve = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().holdObjectAnimStaticBlendCurve,
								refBoneName = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().refBoneName,
								positionOffset = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().positionOffset,
								rotateOffset = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().rotateOffset,
								localscale = ((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().localScale
							};
							((HandheldManage)(cRightHandheldClip.handheldManager)).ClipRelevanceSetHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg().handheldSlotID), (HandHoldState)(handHoldState), (cRightHandheldClip));
							cRightHandheldClip.loadTimes += 1;
							cRightHandheldClip._entered = (byte)(1) != 0;
							goto end_IL_0037;
						}
						case 3:
							{
								taskAwaiter = ((CHandHeldParams)(((BaseDialogueActorActionClip<CHandHeldParams>)(cRightHandheldClip)).GetCfg())).LoadHandHeldConfigAssets((((byte)(0))) != 0).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_009f;
							}
							IL_009f:
							num2 = 5;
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

		public override string info => "右手手持物片段";

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = 0;
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().refBoneName = "Bip01_R_Hand";
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().overwriteRightHand = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		[AsyncStateMachine(typeof(<Prepare>d__11))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CRightHandheldClip.<Prepare>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetEnter>d__12))]
		private unsafe ETTask SetEnter()
		{
			<SetEnter>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CRightHandheldClip.<SetEnter>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((ETTask)(((CRightHandheldClip)(this)).SetEnter())).Coroutine();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			((ETTask)(((CRightHandheldClip)(this)).SetEnter())).Coroutine();
		}

		protected override void OnExit()
		{
						goto __obf_state_643_default;
			__obf_state_643_1:
				if ((UnityEngine.Object)(handheldManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_643_2;
				}
				return;
			__obf_state_643_3:
				((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = 0;
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_643_1;
				}
				return;
			__obf_state_643_4:
				if (loadTimes <= 0)
				{
					return;
				}
				goto __obf_state_643_3;
			__obf_state_643_default:
				_entered = (byte)(0) != 0;
				if (!((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().holdObjectAnimBlendToNext)
				{
					goto __obf_state_643_4;
				}
				return;
			__obf_state_643_2:
				((HandheldManage)(handheldManager)).ClipRelevanceClearHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID));
				loadTimes -= ExprUtility.Xor((-2097817526), (-2097817525));
				return;


		}

		protected override void OnReverse()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					((HandheldManage)(handheldManager)).ClipRelevanceClearHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID));
					loadTimes -= 1;
					return;
				case 0:
					if ((UnityEngine.Object)(handheldManager) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				}
				_entered = (byte)(0) != 0;
				((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = 0;
				if (loadTimes <= 0)
				{
					return;
				}
				num = 1;
			}
		}

		protected override void OnRootDisabled()
		{
			((CRightHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		public override void OnCutsceneStopped()
		{
			((CRightHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		protected override void OnRootDestroyed()
		{
			((CRightHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		private void ReleaseToPendingHandoff()
		{
			int num = 1;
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
				case 0:
					loadTimes = 0;
					((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = 0;
					HandheldPendingReleaseResolver.MarkPendingRelease((HandheldManage)(handheldManager), (((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID), (this));
					return;
				}
				num = 0;
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((CHandHeldParams)(((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg())).GetDependencies((List<string>)(lstRes));
		}
	}
}
