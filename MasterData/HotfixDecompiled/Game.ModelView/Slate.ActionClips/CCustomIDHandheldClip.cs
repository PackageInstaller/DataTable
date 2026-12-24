namespace Slate.ActionClips
{
	[Name("手持物区域配置")]
	[Attachable(new System.Type[] { typeof(CCustomIDHandheldTrack) })]
	[Category("C类编辑器")]
	public class CCustomIDHandheldClip : BaseDialogueActorActionClip<CHandHeldParams>, ICutscenePreload
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetEnter>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CCustomIDHandheldClip <>4__this;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CCustomIDHandheldClip cCustomIDHandheldClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 2:
							awaiter = ((CHandHeldParams)(((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg())).LoadHandHeldConfigAssets((((byte)(0))) != 0).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 1;
								continue;
							}
							break;
						default:
							cCustomIDHandheldClip.performer = ((Slate.ActionClip)(cCustomIDHandheldClip)).GetActor();
							cCustomIDHandheldClip.handheldManager = ((GameObject)(cCustomIDHandheldClip.performer)).GetComponent<HandheldManage>();
							if ((UnityEngine.Object)(cCustomIDHandheldClip.performer) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 5:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							break;
						case 4:
							if ((UnityEngine.Object)(cCustomIDHandheldClip.handheldManager) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 0:
						{
							awaiter.GetResult();
							HandHoldState handHoldState = new HandHoldState
							{
								objectID = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectID,
								useHandAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().overwriteHandAnim,
								useHoldObject = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().isHoldingObject,
								useHoldObjectAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().useHoldObjectAnim,
								overwriteRightHand = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().overwriteRightHand,
								overwriteLeftHand = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().overwriteLeftHand,
								handAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().overwriteAnim,
								holdObject = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObject,
								holdObjectAnim = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimation,
								playingMode = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().playingMode,
								startTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().startTime,
								loopStartTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().loopStartTime,
								endTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().endTime,
								holdObjectAnimBlendToNext = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimBlendToNext,
								holdObjectAnimBlendType = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimBlendType,
								holdObjectAnimBlendTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimBlendTime,
								holdObjectAnimBlendCurve = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimBlendCurve,
								holdObjectAnimStaticBlendType = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimStaticBlendType,
								holdObjectAnimStaticBlendTime = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimStaticBlendTime,
								holdObjectAnimStaticBlendCurve = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().holdObjectAnimStaticBlendCurve,
								refBoneName = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().refBoneName,
								positionOffset = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().positionOffset,
								rotateOffset = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().rotateOffset,
								localscale = ((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().localScale
							};
							((HandheldManage)(cCustomIDHandheldClip.handheldManager)).ClipRelevanceSetHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(cCustomIDHandheldClip)).GetCfg().handheldSlotID), (HandHoldState)(handHoldState), (cCustomIDHandheldClip));
							cCustomIDHandheldClip.loadTimes += 1;
							goto end_IL_0037;
						}
						}
						num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private GameObject performer;

		private HandheldManage handheldManager;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		private int loadTimes;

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

		public override string info => $"槽位 {((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID} 手持物片段";

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID = 2;
			((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().refBoneName = "";
		}

		[AsyncStateMachine(typeof(<SetEnter>d__10))]
		private void SetEnter()
		{
			<SetEnter>d__10 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((CCustomIDHandheldClip)(this)).SetEnter();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			((CCustomIDHandheldClip)(this)).SetEnter();
		}

		protected override void OnExit()
		{
						goto __obf_state_639_default;
			__obf_state_639_4:
				if (loadTimes <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_639_2;
			__obf_state_639_0:
				if ((UnityEngine.Object)(handheldManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_639_1;
				}
				return;
			__obf_state_639_default:
				if (!((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().holdObjectAnimBlendToNext)
				{
					goto __obf_state_639_4;
				}
				return;
			__obf_state_639_1:
				((HandheldManage)(handheldManager)).ClipRelevanceClearHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID));
				loadTimes -= ExprUtility.Xor((-2097817526), (-2097817525));
				return;
			__obf_state_639_2:
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_639_0;
				}
				return;


		}

		protected override void OnReverse()
		{
						goto __obf_state_640_default;
			__obf_state_640_3:
				if ((UnityEngine.Object)(handheldManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_640_1;
				}
				return;
			__obf_state_640_default:
				if (loadTimes <= 0)
				{
					return;
				}
				goto __obf_state_640_2;
			__obf_state_640_2:
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_640_3;
				}
				return;
			__obf_state_640_1:
				((HandheldManage)(handheldManager)).ClipRelevanceClearHandHoldState((((BaseDialogueActorActionClip<CHandHeldParams>)(this)).GetCfg().handheldSlotID));
				loadTimes -= ExprUtility.Xor((-2097817526), (-2097817525));
				return;


		}

		protected override void OnRootDisabled()
		{
			((CCustomIDHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		public override void OnCutsceneStopped()
		{
			((CCustomIDHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		protected override void OnRootDestroyed()
		{
			((CCustomIDHandheldClip)(this)).ReleaseToPendingHandoff();
		}

		private void ReleaseToPendingHandoff()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (loadTimes <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					break;
				case 0:
					loadTimes = ExprUtility.Multiply((-1691519837), (0));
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
