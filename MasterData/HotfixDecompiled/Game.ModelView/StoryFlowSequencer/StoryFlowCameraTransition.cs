namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCameraTransition : StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>
	{
		private readonly IStoryFlowCameraBackend _backend;

		private readonly StoryFlowCameraFrameResolver _frameResolver;

		private object _jumpTransitionOwner;

		private IStoryFlowCameraBrain _jumpTransitionBrain;

		private IStoryFlowCameraHandle _jumpTransitionFromCamera;

		private IStoryFlowCameraHandle _jumpTransitionToCamera;

		private bool _jumpTransitionTargetIsBlend;

		private IStoryFlowCameraHandle _jumpTransitionTargetCamA;

		private IStoryFlowCameraHandle _jumpTransitionTargetCamB;

		private float _jumpTransitionTargetWeight;

		public float normalizedTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).isTransitioning)
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).transitionNormalizedTime;
					}
					num = 0;
				}
			}
		}

		public StoryFlowCameraTransition(IStoryFlowCameraBackend backend, StoryFlowCameraFrameResolver frameResolver)
		{
			_backend = backend;
			_frameResolver = frameResolver;
			((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).SetChannelLabel((string)("Camera"));
		}

		public void NotifyProducedOutput()
		{
			((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).MarkProducedOutput();
		}

		public unsafe StoryFlowCameraJumpTransitionDebugSnapshot CreateJumpTransitionDebugSnapshot(Func<IStoryFlowCameraHandle, string> nameResolver)
		{
			int num = 5;
			<>c__DisplayClass14_0 obj = default;
			bool flag = default;
			float num12 = default;
			int num13 = default;
			int num8 = default;
			float num7 = default;
			object obj4 = default;
			int num4 = default;
			float num6 = default;
			object obj3 = default;
			int isActive = default;
			float num2 = default;
			object fromCameraName = default;
			object toCameraName = default;
			while (true)
			{
				int num10;
				float num9;
				object obj6;
				object obj5;
				int num14;
				float num15;
				object obj7;
				switch (num)
				{
				default:
				{
					obj.nameResolver = nameResolver;
					flag = ((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).isTransitioning;
					bool flag2 = flag;
					float num11 = ((StoryFlowCameraTransition)(this)).normalizedTime;
					if (!flag)
					{
						num12 = num11;
						num13 = (flag2 ? 1 : 0);
						num = 1;
					}
					else
					{
						num12 = num11;
						num13 = (flag2 ? 1 : 0);
						num = 4;
					}
					break;
				}
				case 2:
					num10 = num8;
					num9 = num7;
					obj6 = obj4;
					obj5 = ResolveName((IStoryFlowCameraHandle)(_jumpTransitionToCamera), ref *(StoryFlowCameraTransition.<>c__DisplayClass14_0*)((UIntPtr)(&obj)));
					goto IL_00f4;
				case 3:
					num10 = num8;
					num9 = num7;
					obj6 = obj4;
					obj5 = null;
					goto IL_00f4;
				case 1:
					num14 = num13;
					num15 = num12;
					obj7 = null;
					goto IL_00c1;
				case 4:
					num14 = num13;
					num15 = num12;
					obj7 = ResolveName((IStoryFlowCameraHandle)(_jumpTransitionFromCamera), ref *(StoryFlowCameraTransition.<>c__DisplayClass14_0*)((UIntPtr)(&obj)));
					goto IL_00c1;
				case 6:
				{
					int num3 = num4;
					float num5 = num6;
					object obj2 = obj3;
					if (!flag)
					{
						obj4 = obj2;
						num7 = num5;
						num8 = num3;
						num = 3;
					}
					else
					{
						obj4 = obj2;
						num7 = num5;
						num8 = num3;
						num = 2;
					}
					break;
				}
				case 0:
					{
						return new StoryFlowCameraJumpTransitionDebugSnapshot((byte)isActive != 0, num2, (string)fromCameraName, (string)toCameraName, _jumpTransitionTargetIsBlend, ResolveName((IStoryFlowCameraHandle)(_jumpTransitionTargetCamA), ref *(StoryFlowCameraTransition.<>c__DisplayClass14_0*)((UIntPtr)(&obj))), ResolveName((IStoryFlowCameraHandle)(_jumpTransitionTargetCamB), ref *(StoryFlowCameraTransition.<>c__DisplayClass14_0*)((UIntPtr)(&obj))), _jumpTransitionTargetWeight);
					}
					IL_00f4:
					toCameraName = obj5;
					fromCameraName = obj6;
					num2 = num9;
					isActive = num10;
					num = 0;
					break;
					IL_00c1:
					obj3 = obj7;
					num6 = num15;
					num4 = num14;
					num = 6;
					break;
				}
			}
		}

		public void ResetProducedOutput()
		{
			((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).ClearProducedOutput();
		}

		public bool TrySubmit(IStoryFlowCameraBrain brain, object owner, in StoryFlowCameraSubmission submission)
		{
			StoryFlowCameraTransitionRequest transitionRequest = submission.transitionRequest;
			StoryFlowCameraJumpTarget storyFlowCameraJumpTarget = new StoryFlowCameraJumpTarget(brain, owner, submission.sourceId, submission.displayName, submission.states, transitionRequest);
			((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).SubmitTarget((storyFlowCameraJumpTarget), (StoryFlowTransitionMode)((int)transitionRequest.mode), (transitionRequest.duration), (AnimationCurve)(transitionRequest.curve));
			return ((StoryFlowCameraTransition)(this)).IsActiveFor((owner), (IStoryFlowCameraBrain)(brain));
		}

		public void Refresh()
		{
						goto __obf_state_142_default;
			__obf_state_142_0:
				((IStoryFlowCameraBackend)(_backend)).ReleaseAllOverride();
				((StoryFlowCameraTransition)(this)).Clear();
				return;
			__obf_state_142_default:
				if (((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).isTransitioning)
				{
					goto __obf_state_142_2;
				}
				goto IL_001e;
			__obf_state_142_2:
				if (!((StoryFlowCameraTransition)(this)).HasLiveOutputTargets())
				{
					goto __obf_state_142_0;
				}
				goto IL_001e;
			__obf_state_142_3:
				{
					((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).AdvanceTransition();
					return;
				}
			IL_001e:
				goto __obf_state_142_3;


		}

		public bool IsActiveFor(object owner, IStoryFlowCameraBrain brain)
		{
						goto __obf_state_143_default;
			__obf_state_143_3:
				if (object.Equals(_jumpTransitionOwner, owner))
				{
					goto __obf_state_143_2;
				}
				goto IL_0062;
			__obf_state_143_default:
				if (((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).isTransitioning)
				{
					goto __obf_state_143_3;
				}
				goto IL_0062;
			__obf_state_143_2:
				return object.Equals(_jumpTransitionBrain, brain);
			__obf_state_143_0:
				{
					return (byte)(0) != 0;
				}
			IL_0062:
				goto __obf_state_143_0;


		}

		public void ReleaseIfOwned(object owner)
		{
						goto __obf_state_144_default;
			__obf_state_144_0:
				if (!object.Equals(_jumpTransitionOwner, owner))
				{
					return;
				}
				goto __obf_state_144_1;
			__obf_state_144_default:
				if (!((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).isTransitioning)
				{
					return;
				}
				goto __obf_state_144_0;
			__obf_state_144_1:
				((StoryFlowCameraTransition)(this)).Clear();
				return;


		}

		public void Clear()
		{
			_jumpTransitionOwner = null;
			_jumpTransitionBrain = null;
			_jumpTransitionFromCamera = null;
			_jumpTransitionToCamera = null;
			((StoryFlowCameraTransition)(this)).ClearTargetState();
			((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(this)).ClearTransitionState();
		}

		protected override bool ShouldIgnoreSubmission(StoryFlowCameraJumpTarget target, StoryFlowTransitionMode transitionMode)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (((StoryFlowCameraTransition)(this)).IsActiveFor((target.owner), (IStoryFlowCameraBrain)(target.brain)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
				num = ((!StoryFlowTransitionDecisionPolicy.ShouldStartTransition((StoryFlowTransitionMode)((int)transitionMode), (target.request.duration))) ? 0 : 2);
			}
		}

		protected override string DescribeTargetForDebug(StoryFlowCameraJumpTarget target)
		{
			int num = 2;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(target.displayName))
					{
						num = 1;
						break;
					}
					text = "<未命名轨道>";
					goto IL_0048;
				case 1:
					text = target.displayName;
					goto IL_0048;
				case 0:
					{
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)("#"), (string)(target.sourceId.ToString()));
					}
					IL_0048:
					obj = text;
					num = 0;
					break;
				}
			}
		}

		protected override void CaptureTransitionOrigin(StoryFlowCameraJumpTarget target, bool wasTransitioning)
		{
			((IStoryFlowCameraBackend)(_backend)).ReleaseOverrideIfDifferentOwnerOrBrain((target.owner), (IStoryFlowCameraBrain)(target.brain));
			_jumpTransitionFromCamera = ((IStoryFlowCameraBackend)(_backend)).CaptureBrainSnapshot((IStoryFlowCameraBrain)(target.brain));
			_jumpTransitionOwner = target.owner;
			_jumpTransitionBrain = target.brain;
		}

		protected unsafe override bool TryAdoptTransitionTarget(StoryFlowCameraJumpTarget target, bool isNewTransition)
		{
			int num = 1;
			IStoryFlowCameraHandle jumpTransitionToCamera = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = (((StoryFlowCameraTransition)(this)).TryResolveTimelineCameraTarget((IList<StoryFlowCameraClipState>)(target.states), out *(IStoryFlowCameraHandle*)((UIntPtr)(&jumpTransitionToCamera))) ? 0 : 2);
					break;
				case 0:
					_jumpTransitionToCamera = jumpTransitionToCamera;
					((StoryFlowCameraTransition)(this)).UpdateJumpTransitionTargetState();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		protected override void ApplyTargetImmediately(StoryFlowCameraJumpTarget target, bool wasTransitioning)
		{
			int num;
			if (wasTransitioning)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				_jumpTransitionOwner = null;
				_jumpTransitionBrain = null;
				_jumpTransitionFromCamera = null;
				_jumpTransitionToCamera = null;
				((StoryFlowCameraTransition)(this)).ClearTargetState();
				return;
			}
			((IStoryFlowCameraBackend)(_backend)).ReleaseOverride((target.owner));
			goto IL_0035;
		}

		protected override void PublishTransitionOutput(float weight, bool isComplete)
		{
			((StoryFlowCameraTransition)(this)).UpdateJumpTransitionTargetState();
			((IStoryFlowCameraBackend)(_backend)).SetOverride((IStoryFlowCameraBrain)(_jumpTransitionBrain), (_jumpTransitionOwner), (IStoryFlowCameraHandle)(_jumpTransitionFromCamera), (IStoryFlowCameraHandle)(_jumpTransitionToCamera), (weight));
		}

		protected override void CommitTransitionTargetAsStable()
		{
			int num = 1;
			IStoryFlowCameraBrain jumpTransitionBrain = default;
			object jumpTransitionOwner = default;
			IStoryFlowCameraHandle jumpTransitionToCamera = default;
			int num3 = default;
			int num5 = default;
			IStoryFlowCameraHandle jumpTransitionTargetCamA = default;
			IStoryFlowCameraHandle jumpTransitionTargetCamB = default;
			float jumpTransitionTargetWeight = default;
			int num8 = default;
			int num7 = default;
			while (true)
			{
				int num10;
				int num4;
				int num6;
				int num2;
				switch (num)
				{
				case 7:
					((IStoryFlowCameraBackend)(_backend)).SetOverride((IStoryFlowCameraBrain)(jumpTransitionBrain), (jumpTransitionOwner), (IStoryFlowCameraHandle)(jumpTransitionToCamera), (IStoryFlowCameraHandle)(jumpTransitionToCamera), (1908845755));
					return;
				case 0:
					num10 = num3;
					if (!_jumpTransitionTargetIsBlend)
					{
						num5 = num10;
						num = 9;
						break;
					}
					goto IL_0192;
				case 9:
					num10 = num5;
					if (jumpTransitionBrain != null)
					{
						num5 = num10;
						num = 3;
						break;
					}
					goto IL_0192;
				default:
					jumpTransitionBrain = _jumpTransitionBrain;
					jumpTransitionOwner = _jumpTransitionOwner;
					jumpTransitionTargetCamA = _jumpTransitionTargetCamA;
					jumpTransitionTargetCamB = _jumpTransitionTargetCamB;
					jumpTransitionTargetWeight = _jumpTransitionTargetWeight;
					jumpTransitionToCamera = _jumpTransitionToCamera;
					num = ((_jumpTransitionTargetIsBlend && jumpTransitionBrain != null && jumpTransitionTargetCamA != null) ? 5 : 6);
					break;
				case 8:
					((IStoryFlowCameraBackend)(_backend)).SetOverride((IStoryFlowCameraBrain)(jumpTransitionBrain), (jumpTransitionOwner), (IStoryFlowCameraHandle)(jumpTransitionTargetCamA), (IStoryFlowCameraHandle)(jumpTransitionTargetCamB), (jumpTransitionTargetWeight));
					return;
				case 10:
				{
					int num9 = num8;
					bool flag = (byte)num7 != 0;
					((StoryFlowCameraTransition)(this)).Clear();
					if (num9 != 0)
					{
						num = 8;
					}
					else
					{
						num = ((!flag) ? 2 : 7);
					}
					break;
				}
				case 4:
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a0;
				case 3:
					num4 = num5;
					num6 = ((jumpTransitionToCamera != null) ? 1 : 0);
					goto IL_01a0;
				case 6:
					num2 = 0;
					goto IL_0168;
				case 5:
					num2 = ((jumpTransitionTargetCamB != null) ? 1 : 0);
					goto IL_0168;
				case 2:
					{
						((IStoryFlowCameraBackend)(_backend)).ReleaseAllOverride();
						return;
					}
					IL_0168:
					num3 = num2;
					num = 0;
					break;
					IL_01a0:
					num7 = num6;
					num8 = num4;
					num = 10;
					break;
					IL_0192:
					num5 = num10;
					num = 4;
					break;
				}
			}
		}

		private bool HasLiveOutputTargets()
		{
						goto __obf_state_145_default;
			__obf_state_145_default:
				if (_jumpTransitionBrain != null)
				{
					goto __obf_state_145_3;
				}
				goto IL_0044;
			__obf_state_145_3:
				if (_jumpTransitionFromCamera != null)
				{
					goto __obf_state_145_2;
				}
				goto IL_0044;
			__obf_state_145_2:
				return _jumpTransitionToCamera != null;
			__obf_state_145_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0044:
				goto __obf_state_145_0;


		}

		private bool TryResolveTimelineCameraTarget(IList<StoryFlowCameraClipState> states, out IStoryFlowCameraHandle targetCamera)
		{
			int num = 4;
			StoryFlowResolvedCameraFrame storyFlowResolvedCameraFrame = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_jumpTransitionTargetIsBlend = (byte)(1) != 0;
					_jumpTransitionTargetCamA = storyFlowResolvedCameraFrame.camA;
					_jumpTransitionTargetCamB = storyFlowResolvedCameraFrame.camB;
					_jumpTransitionTargetWeight = storyFlowResolvedCameraFrame.weightB;
					targetCamera = ((IStoryFlowCameraBackend)(_backend)).CreateBlendTargetHandle();
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					targetCamera = null;
					((StoryFlowCameraTransition)(this)).ClearTargetState();
					storyFlowResolvedCameraFrame = ((StoryFlowCameraFrameResolver)(_frameResolver)).Resolve((IList<StoryFlowCameraClipState>)(states));
					storyFlowResolvedCameraFrame = StoryFlowCameraMoveBlendExpander.Expand((IStoryFlowCameraBackend)(_backend), (IList<StoryFlowCameraClipState>)(states), (storyFlowResolvedCameraFrame));
					num = (storyFlowResolvedCameraFrame.isValid ? 3 : 2);
					break;
				case 3:
					num = (storyFlowResolvedCameraFrame.isBlend ? 1 : 0);
					break;
				case 0:
					targetCamera = storyFlowResolvedCameraFrame.singleCamera;
					return targetCamera != null;
				}
			}
		}

		private void ClearTargetState()
		{
			_jumpTransitionTargetIsBlend = (byte)(0) != 0;
			_jumpTransitionTargetCamA = null;
			_jumpTransitionTargetCamB = null;
			_jumpTransitionTargetWeight = 1908845755;
		}

		private void UpdateJumpTransitionTargetState()
		{
						goto __obf_state_146_default;
			__obf_state_146_default:
				if (!_jumpTransitionTargetIsBlend)
				{
					return;
				}
				goto __obf_state_146_2;
			__obf_state_146_0:
				if (_jumpTransitionTargetCamB == null)
				{
					return;
				}
				goto __obf_state_146_1;
			__obf_state_146_2:
				if (_jumpTransitionTargetCamA == null)
				{
					return;
				}
				goto __obf_state_146_0;
			__obf_state_146_1:
				((IStoryFlowCameraBackend)(_backend)).UpdateBlendTarget((IStoryFlowCameraHandle)(_jumpTransitionToCamera), (IStoryFlowCameraHandle)(_jumpTransitionTargetCamA), (IStoryFlowCameraHandle)(_jumpTransitionTargetCamB), (_jumpTransitionTargetWeight), (IStoryFlowCameraBrain)(_jumpTransitionBrain));
				return;


		}
	}
}
