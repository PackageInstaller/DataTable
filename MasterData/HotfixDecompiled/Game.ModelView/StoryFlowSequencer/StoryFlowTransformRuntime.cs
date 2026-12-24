namespace StoryFlowSequencer
{
	public sealed class StoryFlowTransformRuntime
	{
		private readonly StoryFlowTransformTransition _transition;

		private GameObject _actor;

		private Animator _animator;

		private StoryFlowMotionOutputDriver _motionOutputDriver;

		private bool _hasLastResolvedFrame;

		private StoryFlowResolvedTransformFrame _lastResolvedFrame;

		private bool _hasContinuationState;

		private StoryFlowTransformContinuationState _continuationState;

		private bool _hasContinuationOriginState;

		private StoryFlowTransformState _continuationOriginState;

		private int _continuationVersion;

		private bool _hasOutputControl;

		private bool _allowAnimatorRootMotion;

		public bool hasCurrentState => ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).hasProducedOutput;

		public StoryFlowTransformState currentState => ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).currentOutput;

		public StoryFlowTransformRuntime()
		{
			_transition = new StoryFlowTransformTransition(this);
		}

		public bool TryGetCurrentState(out StoryFlowTransformState state)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return state.isValid;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				state = ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).currentOutput;
				num = (((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).hasProducedOutput ? 0 : 1);
			}
		}

		public bool TryGetContinuationState(out StoryFlowTransformContinuationState continuationState)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return continuationState.isValid;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				continuationState = _continuationState;
				num = ((!_hasContinuationState) ? 0 : 2);
			}
		}

		public void BindActor(GameObject actor)
		{
			int num = 0;
			StoryFlowTransformTransition storyFlowTransformTransition2 = default;
			object obj4 = default;
			StoryFlowTransformRuntime storyFlowTransformRuntime2 = default;
			StoryFlowTransformRuntime storyFlowTransformRuntime3 = default;
			object animator = default;
			StoryFlowTransformTransition storyFlowTransformTransition = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				StoryFlowTransformTransition storyFlowTransformTransition3;
				object obj5;
				string text;
				StoryFlowTransformRuntime storyFlowTransformRuntime;
				object obj3;
				switch (num)
				{
				case 2:
					storyFlowTransformTransition3 = storyFlowTransformTransition2;
					obj5 = obj4;
					text = "null";
					goto IL_0143;
				case 4:
					storyFlowTransformTransition3 = storyFlowTransformTransition2;
					obj5 = obj4;
					text = ((UnityEngine.Object)(actor)).name;
					goto IL_0143;
				case 6:
					storyFlowTransformRuntime = storyFlowTransformRuntime2;
					obj3 = ((GameObject)(actor)).GetComponentInChildren<Animator>();
					goto IL_0118;
				case 8:
					_actor = actor;
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						storyFlowTransformRuntime2 = this;
						num = 1;
					}
					else
					{
						storyFlowTransformRuntime2 = this;
						num = 6;
					}
					break;
				case 3:
				{
					storyFlowTransformRuntime3._animator = (Animator)animator;
					((StoryFlowTransformRuntime)(this)).BindMotionOutputDriver();
					StoryFlowTransformTransition transition = _transition;
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						obj4 = "Transform:";
						storyFlowTransformTransition2 = transition;
						num = 2;
					}
					else
					{
						obj4 = "Transform:";
						storyFlowTransformTransition2 = transition;
						num = 4;
					}
					break;
				}
				case 7:
					((StoryFlowTransformRuntime)(this)).UnbindMotionOutputDriver();
					((StoryFlowTransformTransition)(_transition)).Clear();
					goto IL_00be;
				default:
					if ((object)_actor != actor)
					{
						num = 7;
						break;
					}
					goto IL_00be;
				case 1:
					storyFlowTransformRuntime = storyFlowTransformRuntime2;
					obj3 = null;
					goto IL_0118;
				case 5:
					{
						((StoryFlowTransformTransition)(storyFlowTransformTransition)).SetActorDebugLabel((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)(obj2))));
						return;
					}
					IL_00be:
					num = 8;
					break;
					IL_0118:
					animator = obj3;
					storyFlowTransformRuntime3 = storyFlowTransformRuntime;
					num = 3;
					break;
					IL_0143:
					obj2 = text;
					obj = obj5;
					storyFlowTransformTransition = storyFlowTransformTransition3;
					num = 5;
					break;
				}
			}
		}

		internal void ApplyFrame(StoryFlowResolvedTransformFrame frame)
		{
						goto __obf_state_122_default;
			__obf_state_122_0:
				if (frame.isValid)
				{
					goto __obf_state_122_2;
				}
				return;
			__obf_state_122_default:
				if ((UnityEngine.Object)(_actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_122_0;
			__obf_state_122_2:
				((StoryFlowTransformTransition)(_transition)).SetTarget((frame.targetState), (StoryFlowTransitionMode)((int)frame.transitionMode), (frame.transitionDuration), (AnimationCurve)(frame.transitionCurve));
				((StoryFlowTransformTransition)(_transition)).Update();
				((StoryFlowTransformRuntime)(this)).ApplyContinuationFrame((frame));
				_hasOutputControl = (byte)(1) != 0;
				if (((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).isTransitioning)
				{
					StoryFlowRuntimeRefreshManager.RequestRefresh();
				}
				return;


		}

		internal void SetAnimatorRootMotionAllowed(bool allowed)
		{
			_allowAnimatorRootMotion = allowed;
		}

		internal void ReapplyCurrentOutput()
		{
						goto __obf_state_123_default;
			__obf_state_123_default:
				if (_hasOutputControl)
				{
					goto __obf_state_123_2;
				}
				return;
			__obf_state_123_2:
				if ((UnityEngine.Object)(_actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_123_0;
			__obf_state_123_0:
				if (((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).hasProducedOutput)
				{
					goto __obf_state_123_3;
				}
				return;
			__obf_state_123_3:
				((StoryFlowTransformTransition)(_transition)).Update();
				if (((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).isTransitioning)
				{
					StoryFlowRuntimeRefreshManager.RequestRefresh();
				}
				return;


		}

		private StoryFlowTransformState ResolveVisibleState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).currentOutput;
				}
				StoryFlowTransformState result = ((StoryFlowTransformTransition)(_transition)).visible;
				if (!result.isValid)
				{
					num = 1;
					continue;
				}
				return result;
			}
		}

		public StoryFlowTransformRuntimeDebugSnapshot GetDebugSnapshot()
		{
			int num = 43;
			int num7 = default;
			Vector3 vector2 = default;
			Quaternion quaternion2 = default;
			int num9 = default;
			Vector3 vector4 = default;
			Quaternion quaternion4 = default;
			int num11 = default;
			int num13 = default;
			int num15 = default;
			StoryFlowResolvedTransformFrame lastResolvedFrame = default;
			int num18 = default;
			Vector3 vector6 = default;
			Quaternion quaternion6 = default;
			int num20 = default;
			Vector3 vector8 = default;
			Quaternion quaternion8 = default;
			int num22 = default;
			int num170 = default;
			Vector3 vector70 = default;
			Quaternion quaternion61 = default;
			int num169 = default;
			Vector3 vector69 = default;
			Quaternion quaternion60 = default;
			int num168 = default;
			int num167 = default;
			int num90 = default;
			Vector3 vector35 = default;
			Quaternion quaternion30 = default;
			int num92 = default;
			Vector3 vector37 = default;
			int num126 = default;
			Vector3 vector49 = default;
			Quaternion quaternion42 = default;
			Transform transform = default;
			int num225 = default;
			Quaternion quaternion79 = default;
			Vector3 vector92 = default;
			int num223 = default;
			int num84 = default;
			Vector3 vector29 = default;
			Quaternion quaternion24 = default;
			int num83 = default;
			Vector3 vector28 = default;
			Quaternion quaternion23 = default;
			int num82 = default;
			int num81 = default;
			int num80 = default;
			int num79 = default;
			object obj12 = default;
			object obj11 = default;
			int num78 = default;
			int num77 = default;
			Vector3 vector27 = default;
			StoryFlowTransformContinuationState continuationState = default;
			int num220 = default;
			Vector3 vector89 = default;
			StoryFlowTransformState storyFlowTransformState = default;
			Vector3 vector39 = default;
			int num96 = default;
			int num25 = default;
			int num27 = default;
			Vector3 vector11 = default;
			Quaternion quaternion10 = default;
			int num29 = default;
			Vector3 vector13 = default;
			Quaternion quaternion12 = default;
			int num31 = default;
			int num33 = default;
			int num35 = default;
			int num37 = default;
			object obj3 = default;
			object obj5 = default;
			int num39 = default;
			int num41 = default;
			int num172 = default;
			Vector3 vector72 = default;
			Quaternion quaternion63 = default;
			int num174 = default;
			Vector3 vector74 = default;
			Quaternion quaternion65 = default;
			int num176 = default;
			int num178 = default;
			int num180 = default;
			int num182 = default;
			object obj30 = default;
			object obj32 = default;
			int num110 = default;
			object obj17 = default;
			object obj15 = default;
			int num108 = default;
			int num106 = default;
			int num104 = default;
			int num102 = default;
			Quaternion quaternion36 = default;
			Vector3 vector43 = default;
			int num100 = default;
			Quaternion quaternion34 = default;
			Vector3 vector41 = default;
			int num98 = default;
			int num94 = default;
			int num62 = default;
			Vector3 vector22 = default;
			Quaternion quaternion20 = default;
			int num64 = default;
			Vector3 vector24 = default;
			Quaternion quaternion22 = default;
			int num66 = default;
			int num68 = default;
			int num70 = default;
			int num72 = default;
			object obj8 = default;
			object obj10 = default;
			int num74 = default;
			int num76 = default;
			Vector3 vector26 = default;
			int num60 = default;
			Vector3 vector20 = default;
			Quaternion quaternion18 = default;
			int num59 = default;
			Vector3 vector19 = default;
			Quaternion quaternion17 = default;
			int num58 = default;
			int num57 = default;
			int num56 = default;
			int num55 = default;
			int num53 = default;
			int num51 = default;
			int num49 = default;
			int num47 = default;
			Quaternion quaternion16 = default;
			Vector3 vector18 = default;
			int num45 = default;
			Quaternion quaternion14 = default;
			Vector3 vector16 = default;
			int num43 = default;
			int num128 = default;
			Vector3 vector51 = default;
			Quaternion quaternion44 = default;
			int num130 = default;
			Vector3 vector53 = default;
			Quaternion quaternion46 = default;
			int num132 = default;
			int num134 = default;
			int num136 = default;
			int num138 = default;
			object obj22 = default;
			object obj24 = default;
			int num140 = default;
			int num142 = default;
			Vector3 vector55 = default;
			Quaternion quaternion48 = default;
			Vector3 vector57 = default;
			int num233 = default;
			Vector3 vector97 = default;
			Quaternion quaternion82 = default;
			int num232 = default;
			Vector3 vector96 = default;
			Quaternion quaternion81 = default;
			int num231 = default;
			int num230 = default;
			int num229 = default;
			int num228 = default;
			object obj40 = default;
			object obj39 = default;
			int num227 = default;
			int num226 = default;
			Vector3 vector95 = default;
			Quaternion quaternion80 = default;
			Vector3 vector94 = default;
			int num247 = default;
			Vector3 vector102 = default;
			Quaternion quaternion87 = default;
			int num246 = default;
			Vector3 vector101 = default;
			Quaternion quaternion86 = default;
			int num245 = default;
			int num244 = default;
			int num243 = default;
			int num242 = default;
			object obj44 = default;
			object obj43 = default;
			int num241 = default;
			int num240 = default;
			Vector3 vector100 = default;
			Quaternion quaternion85 = default;
			Quaternion quaternion55 = default;
			Vector3 vector63 = default;
			int num158 = default;
			int num156 = default;
			object obj28 = default;
			object obj26 = default;
			int num154 = default;
			int num152 = default;
			int num150 = default;
			int num148 = default;
			Quaternion quaternion53 = default;
			Vector3 vector61 = default;
			int num146 = default;
			Quaternion quaternion51 = default;
			Vector3 vector59 = default;
			int num144 = default;
			int num219 = default;
			Vector3 vector88 = default;
			Quaternion quaternion77 = default;
			int num218 = default;
			Vector3 vector87 = default;
			Quaternion quaternion76 = default;
			int num217 = default;
			int num216 = default;
			int num215 = default;
			int num214 = default;
			object obj38 = default;
			int num249 = default;
			Vector3 vector104 = default;
			Quaternion quaternion89 = default;
			int num251 = default;
			Vector3 vector106 = default;
			Quaternion quaternion91 = default;
			int num253 = default;
			int num255 = default;
			int num257 = default;
			int num125 = default;
			Vector3 vector48 = default;
			Quaternion quaternion41 = default;
			int num124 = default;
			Vector3 vector47 = default;
			Quaternion quaternion40 = default;
			int num123 = default;
			int num122 = default;
			int num121 = default;
			int num120 = default;
			object obj20 = default;
			int num205 = default;
			Vector3 vector82 = default;
			Quaternion quaternion73 = default;
			int num207 = default;
			Vector3 vector84 = default;
			int num184 = default;
			Vector3 vector76 = default;
			Quaternion quaternion67 = default;
			int num186 = default;
			Vector3 vector78 = default;
			Quaternion quaternion69 = default;
			int num188 = default;
			int num190 = default;
			int num192 = default;
			int num194 = default;
			object obj34 = default;
			object obj36 = default;
			int num196 = default;
			int num198 = default;
			int num160 = default;
			Vector3 vector66 = default;
			Quaternion quaternion57 = default;
			int num162 = default;
			Vector3 vector68 = default;
			Quaternion quaternion59 = default;
			int num164 = default;
			int num166 = default;
			int num86 = default;
			Vector3 vector31 = default;
			Quaternion quaternion26 = default;
			int num88 = default;
			Vector3 vector33 = default;
			Quaternion quaternion28 = default;
			int num4 = default;
			int num5 = default;
			object obj = default;
			int num2 = default;
			Vector3 currentPosition = default;
			Quaternion currentRotation = default;
			int hasOutputControl = default;
			Vector3 actorPosition = default;
			Quaternion actorRotation = default;
			int hasLastResolvedFrame = default;
			int lastSubmitOrder = default;
			int lifecyclePolicy = default;
			int sourceCategory = default;
			object sourceDisplayName = default;
			object sourceOwnerObject = default;
			int hasContinuationState = default;
			int continuationVersion = default;
			Vector3 continuationAccumulatedPositionDelta = default;
			Quaternion continuationAccumulatedRotationDelta = default;
			Vector3 continuationVelocity = default;
			Quaternion continuationFacingRotation = default;
			while (true)
			{
				int num6;
				Vector3 vector;
				Quaternion quaternion;
				int num8;
				Vector3 vector3;
				Quaternion quaternion3;
				int num10;
				int num12;
				int num14;
				int num16;
				int num17;
				Vector3 vector5;
				Quaternion quaternion5;
				int num19;
				Vector3 vector7;
				Quaternion quaternion7;
				int num21;
				int num23;
				int num199;
				Vector3 vector79;
				Quaternion quaternion70;
				int num200;
				Vector3 vector80;
				Quaternion quaternion71;
				int num201;
				int num202;
				int num203;
				int num89;
				Vector3 vector34;
				Quaternion quaternion29;
				int num91;
				Vector3 vector36;
				Quaternion quaternion31;
				int num61;
				Vector3 vector21;
				Quaternion quaternion19;
				int num63;
				Vector3 vector23;
				Quaternion quaternion21;
				int num65;
				int num67;
				int num69;
				int num71;
				object obj7;
				object obj9;
				int num73;
				int num75;
				Vector3 vector25;
				int num24;
				Vector3 vector9;
				int num26;
				Vector3 vector10;
				Quaternion quaternion9;
				int num28;
				Vector3 vector12;
				Quaternion quaternion11;
				int num30;
				int num32;
				int num34;
				int num36;
				object obj2;
				object obj4;
				int num38;
				int num40;
				Vector3 vector14;
				int num93;
				object obj13;
				int num183;
				Vector3 vector75;
				Quaternion quaternion66;
				int num185;
				Vector3 vector77;
				Quaternion quaternion68;
				int num187;
				int num189;
				int num191;
				int num193;
				object obj33;
				object obj35;
				int num195;
				int num197;
				int num222;
				Vector3 vector91;
				Quaternion quaternion78;
				int num224;
				Vector3 vector93;
				int num127;
				Vector3 vector50;
				Quaternion quaternion43;
				int num129;
				Vector3 vector52;
				Quaternion quaternion45;
				int num131;
				int num133;
				int num135;
				int num137;
				object obj21;
				object obj23;
				int num139;
				int num141;
				Vector3 vector54;
				Quaternion quaternion47;
				Vector3 vector56;
				Quaternion quaternion49;
				int num234;
				Vector3 vector98;
				Quaternion quaternion83;
				int num235;
				Vector3 vector99;
				Quaternion quaternion84;
				int num236;
				int num237;
				int num238;
				int num239;
				object obj41;
				object obj42;
				int num112;
				Vector3 vector44;
				Quaternion quaternion37;
				int num113;
				Vector3 vector45;
				Quaternion quaternion38;
				int num114;
				int num115;
				int num116;
				int num117;
				object obj18;
				object obj19;
				int num118;
				int num119;
				Vector3 vector46;
				Quaternion quaternion39;
				int num143;
				Vector3 vector58;
				Quaternion quaternion50;
				int num145;
				Vector3 vector60;
				Quaternion quaternion52;
				int num147;
				int num149;
				int num151;
				int num153;
				object obj25;
				object obj27;
				int num155;
				int num157;
				Vector3 vector62;
				Quaternion quaternion54;
				Vector3 vector64;
				int num97;
				Vector3 vector40;
				Quaternion quaternion33;
				int num99;
				Vector3 vector42;
				Quaternion quaternion35;
				int num101;
				int num103;
				int num105;
				int num107;
				object obj14;
				object obj16;
				int num109;
				int num111;
				int num95;
				Vector3 vector38;
				Quaternion quaternion32;
				int num42;
				Vector3 vector15;
				Quaternion quaternion13;
				int num44;
				Vector3 vector17;
				Quaternion quaternion15;
				int num46;
				int num48;
				int num50;
				int num52;
				object obj6;
				int num3;
				switch (num)
				{
				case 12:
					num6 = num7;
					vector = vector2;
					quaternion = quaternion2;
					num8 = num9;
					vector3 = vector4;
					quaternion3 = quaternion4;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = (int)lastResolvedFrame.sourceInfo.category;
					goto IL_09b4;
				case 49:
					num17 = num18;
					vector5 = vector6;
					quaternion5 = quaternion6;
					num19 = num20;
					vector7 = vector8;
					quaternion7 = quaternion8;
					num21 = num22;
					num23 = lastResolvedFrame.submitOrder;
					goto IL_0906;
				case 39:
					num199 = num170;
					vector79 = vector70;
					quaternion70 = quaternion61;
					num200 = num169;
					vector80 = vector69;
					quaternion71 = quaternion60;
					num201 = num168;
					num202 = num167;
					num203 = (int)lastResolvedFrame.lifecyclePolicy;
					goto IL_095a;
				case 19:
					num89 = num90;
					vector34 = vector35;
					quaternion29 = quaternion30;
					num91 = num92;
					vector36 = vector37;
					quaternion31 = default;
					goto IL_08ba;
				case 4:
				{
					int num274 = num126;
					Vector3 vector114 = vector49;
					Quaternion quaternion98 = quaternion42;
					bool hasOutputControl2 = _hasOutputControl;
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num225 = (hasOutputControl2 ? 1 : 0);
						quaternion79 = quaternion98;
						vector92 = vector114;
						num223 = num274;
						num = 18;
					}
					else
					{
						num225 = (hasOutputControl2 ? 1 : 0);
						quaternion79 = quaternion98;
						vector92 = vector114;
						num223 = num274;
						num = 29;
					}
					break;
				}
				case 17:
					num6 = num7;
					vector = vector2;
					quaternion = quaternion2;
					num8 = num9;
					vector3 = vector4;
					quaternion3 = quaternion4;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = 0;
					goto IL_09b4;
				case 14:
					num61 = num84;
					vector21 = vector29;
					quaternion19 = quaternion24;
					num63 = num83;
					vector23 = vector28;
					quaternion21 = quaternion23;
					num65 = num82;
					num67 = num81;
					num69 = num80;
					num71 = num79;
					obj7 = obj12;
					obj9 = obj11;
					num73 = num78;
					num75 = num77;
					vector25 = vector27;
					if (!continuationState.hasAccumulatedRotationDelta)
					{
						goto IL_0bde;
					}
					vector27 = vector25;
					num77 = num75;
					num78 = num73;
					obj11 = obj9;
					obj12 = obj7;
					num79 = num71;
					num80 = num69;
					num81 = num67;
					num82 = num65;
					quaternion23 = quaternion21;
					vector28 = vector23;
					num83 = num63;
					quaternion24 = quaternion19;
					vector29 = vector21;
					num84 = num61;
					num = 24;
					break;
				case 22:
				{
					int num221 = num220;
					Vector3 vector90 = vector89;
					if (!storyFlowTransformState.hasRotation)
					{
						vector39 = vector90;
						num96 = num221;
						num = 0;
					}
					else
					{
						vector39 = vector90;
						num96 = num221;
						num = 5;
					}
					break;
				}
				case 27:
					num24 = num25;
					vector9 = default;
					goto IL_080e;
				case 41:
					num26 = num27;
					vector10 = vector11;
					quaternion9 = quaternion10;
					num28 = num29;
					vector12 = vector13;
					quaternion11 = quaternion12;
					num30 = num31;
					num32 = num33;
					num34 = num35;
					num36 = num37;
					obj2 = obj3;
					obj4 = obj5;
					num38 = num39;
					num40 = num41;
					vector14 = continuationState.accumulatedPositionDelta;
					goto IL_0b8a;
				case 16:
				{
					int num171 = num172;
					Vector3 vector71 = vector72;
					Quaternion quaternion62 = quaternion63;
					int num173 = num174;
					Vector3 vector73 = vector74;
					Quaternion quaternion64 = quaternion65;
					int num175 = num176;
					int num177 = num178;
					int num179 = num180;
					int num181 = num182;
					object obj29 = obj30;
					object obj31 = obj32;
					bool hasContinuationState2 = _hasContinuationState;
					if (!_hasContinuationState)
					{
						num110 = (hasContinuationState2 ? 1 : 0);
						obj17 = obj31;
						obj15 = obj29;
						num108 = num181;
						num106 = num179;
						num104 = num177;
						num102 = num175;
						quaternion36 = quaternion64;
						vector43 = vector73;
						num100 = num173;
						quaternion34 = quaternion62;
						vector41 = vector71;
						num98 = num171;
						num = 32;
					}
					else
					{
						num110 = (hasContinuationState2 ? 1 : 0);
						obj17 = obj31;
						obj15 = obj29;
						num108 = num181;
						num106 = num179;
						num104 = num177;
						num102 = num175;
						quaternion36 = quaternion64;
						vector43 = vector73;
						num100 = num173;
						quaternion34 = quaternion62;
						vector41 = vector71;
						num98 = num171;
						num = 26;
					}
					break;
				}
				case 35:
					num93 = num94;
					obj13 = ((GameObject)(_actor)).transform;
					goto IL_07c6;
				case 1:
					num61 = num62;
					vector21 = vector22;
					quaternion19 = quaternion20;
					num63 = num64;
					vector23 = vector24;
					quaternion21 = quaternion22;
					num65 = num66;
					num67 = num68;
					num69 = num70;
					num71 = num72;
					obj7 = obj8;
					obj9 = obj10;
					num73 = num74;
					num75 = num76;
					vector25 = vector26;
					if (_hasContinuationState)
					{
						vector27 = vector25;
						num77 = num75;
						num78 = num73;
						obj11 = obj9;
						obj12 = obj7;
						num79 = num71;
						num80 = num69;
						num81 = num67;
						num82 = num65;
						quaternion23 = quaternion21;
						vector28 = vector23;
						num83 = num63;
						quaternion24 = quaternion19;
						vector29 = vector21;
						num84 = num61;
						num = 14;
						break;
					}
					goto IL_0bde;
				case 36:
				{
					int num275 = num60;
					Vector3 vector115 = vector20;
					Quaternion quaternion99 = quaternion18;
					int num276 = num59;
					Vector3 vector116 = vector19;
					Quaternion quaternion100 = quaternion17;
					int num277 = num58;
					int num278 = num57;
					int num279 = num56;
					int num280 = num55;
					if (!_hasLastResolvedFrame)
					{
						num53 = num280;
						num51 = num279;
						num49 = num278;
						num47 = num277;
						quaternion16 = quaternion100;
						vector18 = vector116;
						num45 = num276;
						quaternion14 = quaternion99;
						vector16 = vector115;
						num43 = num275;
						num = 46;
					}
					else
					{
						num53 = num280;
						num51 = num279;
						num49 = num278;
						num47 = num277;
						quaternion16 = quaternion100;
						vector18 = vector116;
						num45 = num276;
						quaternion14 = quaternion99;
						vector16 = vector115;
						num43 = num275;
						num = 15;
					}
					break;
				}
				case 3:
					num183 = num27;
					vector75 = vector11;
					quaternion66 = quaternion10;
					num185 = num29;
					vector77 = vector13;
					quaternion68 = quaternion12;
					num187 = num31;
					num189 = num33;
					num191 = num35;
					num193 = num37;
					obj33 = obj3;
					obj35 = obj5;
					num195 = num39;
					num197 = num41;
					if (!continuationState.hasAccumulatedPositionDelta)
					{
						goto IL_0b3a;
					}
					num41 = num197;
					num39 = num195;
					obj5 = obj35;
					obj3 = obj33;
					num37 = num193;
					num35 = num191;
					num33 = num189;
					num31 = num187;
					quaternion12 = quaternion68;
					vector13 = vector77;
					num29 = num185;
					quaternion10 = quaternion66;
					vector11 = vector75;
					num27 = num183;
					num = 41;
					break;
				case 47:
					num89 = num90;
					vector34 = vector35;
					quaternion29 = quaternion30;
					num91 = num92;
					vector36 = vector37;
					quaternion31 = ((Transform)(transform)).rotation;
					goto IL_08ba;
				case 29:
					num222 = num223;
					vector91 = vector92;
					quaternion78 = quaternion79;
					num224 = num225;
					vector93 = ((Transform)(transform)).position;
					goto IL_0878;
				case 42:
					num127 = num128;
					vector50 = vector51;
					quaternion43 = quaternion44;
					num129 = num130;
					vector52 = vector53;
					quaternion45 = quaternion46;
					num131 = num132;
					num133 = num134;
					num135 = num136;
					num137 = num138;
					obj21 = obj22;
					obj23 = obj24;
					num139 = num140;
					num141 = num142;
					vector54 = vector55;
					quaternion47 = quaternion48;
					vector56 = vector57;
					quaternion49 = continuationState.facingRotation;
					goto IL_0d7c;
				case 9:
				{
					int num266 = num233;
					Vector3 vector110 = vector97;
					Quaternion quaternion95 = quaternion82;
					int num267 = num232;
					Vector3 vector111 = vector96;
					Quaternion quaternion96 = quaternion81;
					int num268 = num231;
					int num269 = num230;
					int num270 = num229;
					int num271 = num228;
					object obj47 = obj40;
					object obj48 = obj39;
					int num272 = num227;
					int num273 = num226;
					Vector3 vector112 = vector95;
					Quaternion quaternion97 = quaternion80;
					Vector3 vector113 = vector94;
					if (!_hasContinuationState)
					{
						vector57 = vector113;
						quaternion48 = quaternion97;
						vector55 = vector112;
						num142 = num273;
						num140 = num272;
						obj24 = obj48;
						obj22 = obj47;
						num138 = num271;
						num136 = num270;
						num134 = num269;
						num132 = num268;
						quaternion46 = quaternion96;
						vector53 = vector111;
						num130 = num267;
						quaternion44 = quaternion95;
						vector51 = vector110;
						num128 = num266;
						num = 8;
					}
					else
					{
						vector57 = vector113;
						quaternion48 = quaternion97;
						vector55 = vector112;
						num142 = num273;
						num140 = num272;
						obj24 = obj48;
						obj22 = obj47;
						num138 = num271;
						num136 = num270;
						num134 = num269;
						num132 = num268;
						quaternion46 = quaternion96;
						vector53 = vector111;
						num130 = num267;
						quaternion44 = quaternion95;
						vector51 = vector110;
						num128 = num266;
						num = 42;
					}
					break;
				}
				case 6:
				{
					int num258 = num247;
					Vector3 vector107 = vector102;
					Quaternion quaternion92 = quaternion87;
					int num259 = num246;
					Vector3 vector108 = vector101;
					Quaternion quaternion93 = quaternion86;
					int num260 = num245;
					int num261 = num244;
					int num262 = num243;
					int num263 = num242;
					object obj45 = obj44;
					object obj46 = obj43;
					int num264 = num241;
					int num265 = num240;
					Vector3 vector109 = vector100;
					Quaternion quaternion94 = quaternion85;
					if (!_hasContinuationState)
					{
						quaternion55 = quaternion94;
						vector63 = vector109;
						num158 = num265;
						num156 = num264;
						obj28 = obj46;
						obj26 = obj45;
						num154 = num263;
						num152 = num262;
						num150 = num261;
						num148 = num260;
						quaternion53 = quaternion93;
						vector61 = vector108;
						num146 = num259;
						quaternion51 = quaternion92;
						vector59 = vector107;
						num144 = num258;
						num = 7;
					}
					else
					{
						quaternion55 = quaternion94;
						vector63 = vector109;
						num158 = num265;
						num156 = num264;
						obj28 = obj46;
						obj26 = obj45;
						num154 = num263;
						num152 = num262;
						num150 = num261;
						num148 = num260;
						quaternion53 = quaternion93;
						vector61 = vector108;
						num146 = num259;
						quaternion51 = quaternion92;
						vector59 = vector107;
						num144 = num258;
						num = 33;
					}
					break;
				}
				case 23:
					num234 = num219;
					vector98 = vector88;
					quaternion83 = quaternion77;
					num235 = num218;
					vector99 = vector87;
					quaternion84 = quaternion76;
					num236 = num217;
					num237 = num216;
					num238 = num215;
					num239 = num214;
					obj41 = obj38;
					obj42 = null;
					goto IL_0a7a;
				case 28:
				{
					int num248 = num249;
					Vector3 vector103 = vector104;
					Quaternion quaternion88 = quaternion89;
					int num250 = num251;
					Vector3 vector105 = vector106;
					Quaternion quaternion90 = quaternion91;
					int num252 = num253;
					int num254 = num255;
					int num256 = num257;
					if (!_hasLastResolvedFrame)
					{
						num15 = num256;
						num13 = num254;
						num11 = num252;
						quaternion4 = quaternion90;
						vector4 = vector105;
						num9 = num250;
						quaternion2 = quaternion88;
						vector2 = vector103;
						num7 = num248;
						num = 17;
					}
					else
					{
						num15 = num256;
						num13 = num254;
						num11 = num252;
						quaternion4 = quaternion90;
						vector4 = vector105;
						num9 = num250;
						quaternion2 = quaternion88;
						vector2 = vector103;
						num7 = num248;
						num = 12;
					}
					break;
				}
				case 24:
					num112 = num84;
					vector44 = vector29;
					quaternion37 = quaternion24;
					num113 = num83;
					vector45 = vector28;
					quaternion38 = quaternion23;
					num114 = num82;
					num115 = num81;
					num116 = num80;
					num117 = num79;
					obj18 = obj12;
					obj19 = obj11;
					num118 = num78;
					num119 = num77;
					vector46 = vector27;
					quaternion39 = continuationState.accumulatedRotationDelta;
					goto IL_0c32;
				case 34:
					num234 = num219;
					vector98 = vector88;
					quaternion83 = quaternion77;
					num235 = num218;
					vector99 = vector87;
					quaternion84 = quaternion76;
					num236 = num217;
					num237 = num216;
					num238 = num215;
					num239 = num214;
					obj41 = obj38;
					obj42 = lastResolvedFrame.sourceInfo.ownerKey as UnityEngine.Object;
					goto IL_0a7a;
				case 33:
					num143 = num144;
					vector58 = vector59;
					quaternion50 = quaternion51;
					num145 = num146;
					vector60 = vector61;
					quaternion52 = quaternion53;
					num147 = num148;
					num149 = num150;
					num151 = num152;
					num153 = num154;
					obj25 = obj26;
					obj27 = obj28;
					num155 = num156;
					num157 = num158;
					vector62 = vector63;
					quaternion54 = quaternion55;
					vector64 = continuationState.velocity;
					goto IL_0cb6;
				case 18:
					num222 = num223;
					vector91 = vector92;
					quaternion78 = quaternion79;
					num224 = num225;
					vector93 = default;
					goto IL_0878;
				case 30:
					num199 = num170;
					vector79 = vector70;
					quaternion70 = quaternion61;
					num200 = num169;
					vector80 = vector69;
					quaternion71 = quaternion60;
					num201 = num168;
					num202 = num167;
					num203 = 0;
					goto IL_095a;
				case 11:
				{
					int num208 = num125;
					Vector3 vector85 = vector48;
					Quaternion quaternion74 = quaternion41;
					int num209 = num124;
					Vector3 vector86 = vector47;
					Quaternion quaternion75 = quaternion40;
					int num210 = num123;
					int num211 = num122;
					int num212 = num121;
					int num213 = num120;
					object obj37 = obj20;
					if (!_hasLastResolvedFrame)
					{
						obj38 = obj37;
						num214 = num213;
						num215 = num212;
						num216 = num211;
						num217 = num210;
						quaternion76 = quaternion75;
						vector87 = vector86;
						num218 = num209;
						quaternion77 = quaternion74;
						vector88 = vector85;
						num219 = num208;
						num = 23;
					}
					else
					{
						obj38 = obj37;
						num214 = num213;
						num215 = num212;
						num216 = num211;
						num217 = num210;
						quaternion76 = quaternion75;
						vector87 = vector86;
						num218 = num209;
						quaternion77 = quaternion74;
						vector88 = vector85;
						num219 = num208;
						num = 34;
					}
					break;
				}
				case 10:
					num93 = num94;
					obj13 = null;
					goto IL_07c6;
				case 13:
				{
					int num204 = num205;
					Vector3 vector81 = vector82;
					Quaternion quaternion72 = quaternion73;
					int num206 = num207;
					Vector3 vector83 = vector84;
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						vector37 = vector83;
						num92 = num206;
						quaternion30 = quaternion72;
						vector35 = vector81;
						num90 = num204;
						num = 19;
					}
					else
					{
						vector37 = vector83;
						num92 = num206;
						quaternion30 = quaternion72;
						vector35 = vector81;
						num90 = num204;
						num = 47;
					}
					break;
				}
				case 32:
					num97 = num98;
					vector40 = vector41;
					quaternion33 = quaternion34;
					num99 = num100;
					vector42 = vector43;
					quaternion35 = quaternion36;
					num101 = num102;
					num103 = num104;
					num105 = num106;
					num107 = num108;
					obj14 = obj15;
					obj16 = obj17;
					num109 = num110;
					num111 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0aea;
				default:
				{
					storyFlowTransformState = ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).currentOutput;
					bool flag = ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).hasProducedOutput;
					lastResolvedFrame = _lastResolvedFrame;
					continuationState = _continuationState;
					if (!(UnityEngine.Object)(_actor) != (UnityEngine.Object)(null))
					{
						num94 = (flag ? 1 : 0);
						num = 10;
					}
					else
					{
						num94 = (flag ? 1 : 0);
						num = 35;
					}
					break;
				}
				case 25:
					num183 = num184;
					vector75 = vector76;
					quaternion66 = quaternion67;
					num185 = num186;
					vector77 = vector78;
					quaternion68 = quaternion69;
					num187 = num188;
					num189 = num190;
					num191 = num192;
					num193 = num194;
					obj33 = obj34;
					obj35 = obj36;
					num195 = num196;
					num197 = num198;
					if (_hasContinuationState)
					{
						num41 = num197;
						num39 = num195;
						obj5 = obj35;
						obj3 = obj33;
						num37 = num193;
						num35 = num191;
						num33 = num189;
						num31 = num187;
						quaternion12 = quaternion68;
						vector13 = vector77;
						num29 = num185;
						quaternion10 = quaternion66;
						vector11 = vector75;
						num27 = num183;
						num = 3;
						break;
					}
					goto IL_0b3a;
				case 31:
				{
					int num159 = num160;
					Vector3 vector65 = vector66;
					Quaternion quaternion56 = quaternion57;
					int num161 = num162;
					Vector3 vector67 = vector68;
					Quaternion quaternion58 = quaternion59;
					int num163 = num164;
					int num165 = num166;
					if (!_hasLastResolvedFrame)
					{
						num167 = num165;
						num168 = num163;
						quaternion60 = quaternion58;
						vector69 = vector67;
						num169 = num161;
						quaternion61 = quaternion56;
						vector70 = vector65;
						num170 = num159;
						num = 30;
					}
					else
					{
						num167 = num165;
						num168 = num163;
						quaternion60 = quaternion58;
						vector69 = vector67;
						num169 = num161;
						quaternion61 = quaternion56;
						vector70 = vector65;
						num170 = num159;
						num = 39;
					}
					break;
				}
				case 7:
					num143 = num144;
					vector58 = vector59;
					quaternion50 = quaternion51;
					num145 = num146;
					vector60 = vector61;
					quaternion52 = quaternion53;
					num147 = num148;
					num149 = num150;
					num151 = num152;
					num153 = num154;
					obj25 = obj26;
					obj27 = obj28;
					num155 = num156;
					num157 = num158;
					vector62 = vector63;
					quaternion54 = quaternion55;
					vector64 = default;
					goto IL_0cb6;
				case 8:
					num127 = num128;
					vector50 = vector51;
					quaternion43 = quaternion44;
					num129 = num130;
					vector52 = vector53;
					quaternion45 = quaternion46;
					num131 = num132;
					num133 = num134;
					num135 = num136;
					num137 = num138;
					obj21 = obj22;
					obj23 = obj24;
					num139 = num140;
					num141 = num142;
					vector54 = vector55;
					quaternion47 = quaternion48;
					vector56 = vector57;
					quaternion49 = Quaternion.identity;
					goto IL_0d7c;
				case 0:
					num95 = num96;
					vector38 = vector39;
					quaternion32 = default;
					goto IL_083e;
				case 46:
					num42 = num43;
					vector15 = vector16;
					quaternion13 = quaternion14;
					num44 = num45;
					vector17 = vector18;
					quaternion15 = quaternion16;
					num46 = num47;
					num48 = num49;
					num50 = num51;
					num52 = num53;
					obj6 = null;
					goto IL_0a14;
				case 37:
					num112 = num84;
					vector44 = vector29;
					quaternion37 = quaternion24;
					num113 = num83;
					vector45 = vector28;
					quaternion38 = quaternion23;
					num114 = num82;
					num115 = num81;
					num116 = num80;
					num117 = num79;
					obj18 = obj12;
					obj19 = obj11;
					num118 = num78;
					num119 = num77;
					vector46 = vector27;
					quaternion39 = Quaternion.identity;
					goto IL_0c32;
				case 26:
					num97 = num98;
					vector40 = vector41;
					quaternion33 = quaternion34;
					num99 = num100;
					vector42 = vector43;
					quaternion35 = quaternion36;
					num101 = num102;
					num103 = num104;
					num105 = num106;
					num107 = num108;
					obj14 = obj15;
					obj16 = obj17;
					num109 = num110;
					num111 = continuationState.version;
					goto IL_0aea;
				case 5:
					num95 = num96;
					vector38 = vector39;
					quaternion32 = storyFlowTransformState.rotation;
					goto IL_083e;
				case 48:
				{
					int num85 = num86;
					Vector3 vector30 = vector31;
					Quaternion quaternion25 = quaternion26;
					int num87 = num88;
					Vector3 vector32 = vector33;
					Quaternion quaternion27 = quaternion28;
					bool hasLastResolvedFrame2 = _hasLastResolvedFrame;
					if (!_hasLastResolvedFrame)
					{
						num22 = (hasLastResolvedFrame2 ? 1 : 0);
						quaternion8 = quaternion27;
						vector8 = vector32;
						num20 = num87;
						quaternion6 = quaternion25;
						vector6 = vector30;
						num18 = num85;
						num = 44;
					}
					else
					{
						num22 = (hasLastResolvedFrame2 ? 1 : 0);
						quaternion8 = quaternion27;
						vector8 = vector32;
						num20 = num87;
						quaternion6 = quaternion25;
						vector6 = vector30;
						num18 = num85;
						num = 49;
					}
					break;
				}
				case 2:
				{
					int num54 = num4;
					if (!storyFlowTransformState.hasPosition)
					{
						num25 = num54;
						num = 27;
					}
					else
					{
						num25 = num54;
						num = 38;
					}
					break;
				}
				case 15:
					num42 = num43;
					vector15 = vector16;
					quaternion13 = quaternion14;
					num44 = num45;
					vector17 = vector18;
					quaternion15 = quaternion16;
					num46 = num47;
					num48 = num49;
					num50 = num51;
					num52 = num53;
					obj6 = lastResolvedFrame.sourceInfo.displayName;
					goto IL_0a14;
				case 21:
					num26 = num27;
					vector10 = vector11;
					quaternion9 = quaternion10;
					num28 = num29;
					vector12 = vector13;
					quaternion11 = quaternion12;
					num30 = num31;
					num32 = num33;
					num34 = num35;
					num36 = num37;
					obj2 = obj3;
					obj4 = obj5;
					num38 = num39;
					num40 = num41;
					vector14 = default;
					goto IL_0b8a;
				case 38:
					num24 = num25;
					vector9 = storyFlowTransformState.position;
					goto IL_080e;
				case 44:
					num17 = num18;
					vector5 = vector6;
					quaternion5 = quaternion6;
					num19 = num20;
					vector7 = vector8;
					quaternion7 = quaternion8;
					num21 = num22;
					num23 = 0;
					goto IL_0906;
				case 40:
					num3 = num5;
					transform = (Transform)obj;
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						num4 = num3;
						num = 20;
						break;
					}
					goto IL_07e4;
				case 20:
					num3 = num4;
					((UnityEngine.Component)(_animator)).transform;
					goto IL_07e4;
				case 45:
					{
						return new StoryFlowTransformRuntimeDebugSnapshot((byte)num2 != 0, currentPosition, currentRotation, (byte)hasOutputControl != 0, actorPosition, actorRotation, (byte)hasLastResolvedFrame != 0, lastSubmitOrder, (StoryFlowTransformLifecyclePolicy)lifecyclePolicy, (StoryFlowTransformSourceCategory)sourceCategory, (string)sourceDisplayName, (UnityEngine.Object)sourceOwnerObject, (byte)hasContinuationState != 0, continuationVersion, continuationAccumulatedPositionDelta, continuationAccumulatedRotationDelta, continuationVelocity, continuationFacingRotation);
					}
					IL_07e4:
					num4 = num3;
					num = 2;
					break;
					IL_09b4:
					num55 = num16;
					num56 = num14;
					num57 = num12;
					num58 = num10;
					quaternion17 = quaternion3;
					vector19 = vector3;
					num59 = num8;
					quaternion18 = quaternion;
					vector20 = vector;
					num60 = num6;
					num = 36;
					break;
					IL_0a14:
					obj20 = obj6;
					num120 = num52;
					num121 = num50;
					num122 = num48;
					num123 = num46;
					quaternion40 = quaternion15;
					vector47 = vector17;
					num124 = num44;
					quaternion41 = quaternion13;
					vector48 = vector15;
					num125 = num42;
					num = 11;
					break;
					IL_083e:
					quaternion42 = quaternion32;
					vector49 = vector38;
					num126 = num95;
					num = 4;
					break;
					IL_07c6:
					obj = obj13;
					num5 = num93;
					num = 40;
					break;
					IL_08ba:
					quaternion28 = quaternion31;
					vector33 = vector36;
					num88 = num91;
					quaternion26 = quaternion29;
					vector31 = vector34;
					num86 = num89;
					num = 48;
					break;
					IL_0aea:
					num198 = num111;
					num196 = num109;
					obj36 = obj16;
					obj34 = obj14;
					num194 = num107;
					num192 = num105;
					num190 = num103;
					num188 = num101;
					quaternion69 = quaternion35;
					vector78 = vector42;
					num186 = num99;
					quaternion67 = quaternion33;
					vector76 = vector40;
					num184 = num97;
					num = 25;
					break;
					IL_0b8a:
					vector26 = vector14;
					num76 = num40;
					num74 = num38;
					obj10 = obj4;
					obj8 = obj2;
					num72 = num36;
					num70 = num34;
					num68 = num32;
					num66 = num30;
					quaternion22 = quaternion11;
					vector24 = vector12;
					num64 = num28;
					quaternion20 = quaternion9;
					vector22 = vector10;
					num62 = num26;
					num = 1;
					break;
					IL_080e:
					vector89 = vector9;
					num220 = num24;
					num = 22;
					break;
					IL_0cb6:
					vector94 = vector64;
					quaternion80 = quaternion54;
					vector95 = vector62;
					num226 = num157;
					num227 = num155;
					obj39 = obj27;
					obj40 = obj25;
					num228 = num153;
					num229 = num151;
					num230 = num149;
					num231 = num147;
					quaternion81 = quaternion52;
					vector96 = vector60;
					num232 = num145;
					quaternion82 = quaternion50;
					vector97 = vector58;
					num233 = num143;
					num = 9;
					break;
					IL_0c32:
					quaternion85 = quaternion39;
					vector100 = vector46;
					num240 = num119;
					num241 = num118;
					obj43 = obj19;
					obj44 = obj18;
					num242 = num117;
					num243 = num116;
					num244 = num115;
					num245 = num114;
					quaternion86 = quaternion38;
					vector101 = vector45;
					num246 = num113;
					quaternion87 = quaternion37;
					vector102 = vector44;
					num247 = num112;
					num = 6;
					break;
					IL_095a:
					num257 = num203;
					num255 = num202;
					num253 = num201;
					quaternion91 = quaternion71;
					vector106 = vector80;
					num251 = num200;
					quaternion89 = quaternion70;
					vector104 = vector79;
					num249 = num199;
					num = 28;
					break;
					IL_0a7a:
					obj32 = obj42;
					obj30 = obj41;
					num182 = num239;
					num180 = num238;
					num178 = num237;
					num176 = num236;
					quaternion65 = quaternion84;
					vector74 = vector99;
					num174 = num235;
					quaternion63 = quaternion83;
					vector72 = vector98;
					num172 = num234;
					num = 16;
					break;
					IL_0bde:
					vector27 = vector25;
					num77 = num75;
					num78 = num73;
					obj11 = obj9;
					obj12 = obj7;
					num79 = num71;
					num80 = num69;
					num81 = num67;
					num82 = num65;
					quaternion23 = quaternion21;
					vector28 = vector23;
					num83 = num63;
					quaternion24 = quaternion19;
					vector29 = vector21;
					num84 = num61;
					num = 37;
					break;
					IL_0906:
					num166 = num23;
					num164 = num21;
					quaternion59 = quaternion7;
					vector68 = vector7;
					num162 = num19;
					quaternion57 = quaternion5;
					vector66 = vector5;
					num160 = num17;
					num = 31;
					break;
					IL_0d7c:
					continuationFacingRotation = quaternion49;
					continuationVelocity = vector56;
					continuationAccumulatedRotationDelta = quaternion47;
					continuationAccumulatedPositionDelta = vector54;
					continuationVersion = num141;
					hasContinuationState = num139;
					sourceOwnerObject = obj23;
					sourceDisplayName = obj21;
					sourceCategory = num137;
					lifecyclePolicy = num135;
					lastSubmitOrder = num133;
					hasLastResolvedFrame = num131;
					actorRotation = quaternion45;
					actorPosition = vector52;
					hasOutputControl = num129;
					currentRotation = quaternion43;
					currentPosition = vector50;
					num2 = num127;
					num = 45;
					break;
					IL_0878:
					vector84 = vector93;
					num207 = num224;
					quaternion73 = quaternion78;
					vector82 = vector91;
					num205 = num222;
					num = 13;
					break;
					IL_0b3a:
					num41 = num197;
					num39 = num195;
					obj5 = obj35;
					obj3 = obj33;
					num37 = num193;
					num35 = num191;
					num33 = num189;
					num31 = num187;
					quaternion12 = quaternion68;
					vector13 = vector77;
					num29 = num185;
					quaternion10 = quaternion66;
					vector11 = vector75;
					num27 = num183;
					num = 21;
					break;
				}
			}
		}

		public void ReleaseOutputControl(bool clearState)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_hasOutputControl = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((!clearState) ? 1 : 2);
					break;
				case 2:
					((StoryFlowTransformRuntime)(this)).ClearContinuation();
					((StoryFlowTransformTransition)(_transition)).Clear();
					return;
				case 1:
					((StoryFlowTransformRuntime)(this)).PrepareNextContinuationSegment((((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).currentOutput));
					return;
				}
			}
		}

		public void Clear()
		{
			_hasOutputControl = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((StoryFlowTransformRuntime)(this)).UnbindMotionOutputDriver();
			((StoryFlowTransformRuntime)(this)).ClearContinuation();
			((StoryFlowTransformTransition)(_transition)).Clear();
			_actor = null;
			_animator = null;
		}

		private void ApplyState(StoryFlowTransformState state)
		{
			Transform transform = default;
						goto __obf_state_124_default;
			__obf_state_124_0:
				if (state.hasRotation)
				{
					goto __obf_state_124_1;
				}
				return;
			__obf_state_124_default:
				transform = ((GameObject)(_actor)).transform;
				if (state.hasPosition)
				{
					goto __obf_state_124_3;
				}
				goto IL_001e;
			__obf_state_124_1:
				((Transform)(transform)).rotation = (state.rotation);
				return;
			__obf_state_124_3:
				{
					((Transform)(transform)).position = (state.position);
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_124_0;


		}

		internal void HandleAnimatorMove(Animator animator)
		{
						goto __obf_state_125_default;
			__obf_state_125_default:
				if ((UnityEngine.Object)(_actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_125_2;
			__obf_state_125_7:
				((StoryFlowTransformRuntime)(this)).ApplyState((((StoryFlowTransformRuntime)(this)).ResolveVisibleState()));
				return;
			__obf_state_125_0:
				if ((object)animator != _animator)
				{
					return;
				}
				goto __obf_state_125_6;
			__obf_state_125_6:
				if (_hasOutputControl)
				{
					goto __obf_state_125_5;
				}
				goto IL_0036;
			__obf_state_125_3:
				if (!_allowAnimatorRootMotion)
				{
					return;
				}
				goto __obf_state_125_1;
			__obf_state_125_2:
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_125_0;
			__obf_state_125_5:
				if (((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).hasProducedOutput)
				{
					goto __obf_state_125_7;
				}
				goto IL_0036;
			__obf_state_125_1:
				{
					Transform transform = ((GameObject)(_actor)).transform;
					((Transform)(transform)).position = ((((Transform)(transform)).position) + (((Animator)(animator)).deltaPosition));
					((Transform)(transform)).rotation = ((((Transform)(transform)).rotation) * (((Animator)(animator)).deltaRotation));
					return;
				}
			IL_0036:
				goto __obf_state_125_3;


		}

		private void ApplyContinuationFrame(StoryFlowResolvedTransformFrame frame)
		{
			int num = 0;
			bool flag = default;
			StoryFlowTransformRuntime storyFlowTransformRuntime2 = default;
			StoryFlowTransformState storyFlowTransformState2 = default;
			StoryFlowTransformState storyFlowTransformState = default;
			StoryFlowTransformRuntime storyFlowTransformRuntime3 = default;
			StoryFlowTransformState continuationOriginState = default;
			while (true)
			{
				StoryFlowTransformRuntime storyFlowTransformRuntime;
				StoryFlowTransformState storyFlowTransformState3;
				switch (num)
				{
				case 1:
					if (!flag)
					{
						storyFlowTransformRuntime2 = this;
						num = 4;
					}
					else
					{
						storyFlowTransformRuntime2 = this;
						num = 2;
					}
					break;
				default:
				{
					bool flag2 = ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).hasProducedOutput;
					storyFlowTransformState2 = ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).currentOutput;
					flag = flag2;
					storyFlowTransformState = storyFlowTransformState2;
					if (!_hasContinuationOriginState)
					{
						num = 1;
						break;
					}
					goto IL_009b;
				}
				case 4:
					storyFlowTransformRuntime = storyFlowTransformRuntime2;
					storyFlowTransformState3 = frame.targetState;
					goto IL_00c0;
				case 5:
					storyFlowTransformRuntime3._continuationOriginState = continuationOriginState;
					_hasContinuationOriginState = _continuationOriginState.isValid;
					goto IL_009b;
				case 2:
					storyFlowTransformRuntime = storyFlowTransformRuntime2;
					storyFlowTransformState3 = storyFlowTransformState;
					goto IL_00c0;
				case 3:
					{
						_lastResolvedFrame = frame;
						_hasLastResolvedFrame = (byte)(1) != 0;
						((StoryFlowTransformRuntime)(this)).UpdateContinuationState((frame), ((flag ? ((byte)1) : ((byte)0))) != 0, (storyFlowTransformState), (storyFlowTransformState2));
						return;
					}
					IL_00c0:
					continuationOriginState = storyFlowTransformState3;
					storyFlowTransformRuntime3 = storyFlowTransformRuntime;
					num = 5;
					break;
					IL_009b:
					num = 3;
					break;
				}
			}
		}

		private unsafe void UpdateContinuationState(StoryFlowResolvedTransformFrame frame, bool hadPreviousState, StoryFlowTransformState previousState, StoryFlowTransformState currentState)
		{
			int num = 16;
			bool flag = default;
			int num2 = default;
			bool flag2 = default;
			int num3 = default;
			Vector3 velocity = default;
			float num4 = default;
			Vector3 accumulatedPositionDelta = default;
			Vector3 vector2 = default;
			Quaternion quaternion3 = default;
			Quaternion quaternion6 = default;
			Quaternion quaternion2 = default;
			while (true)
			{
				Quaternion quaternion4;
				int num6;
				Vector3 vector;
				Quaternion quaternion5;
				int num5;
				switch (num)
				{
				case 11:
					flag = (byte)num2 != 0;
					num = ((!flag) ? 0 : 2);
					break;
				case 12:
					quaternion4 = previousState.rotation;
					goto IL_034f;
				case 18:
					if (currentState.hasPosition)
					{
						num = 21;
						break;
					}
					goto IL_02fd;
				case 9:
					if (previousState.hasPosition)
					{
						num = 18;
						break;
					}
					goto IL_02fd;
				case 15:
					num6 = (currentState.hasPosition ? 1 : 0);
					goto IL_0317;
				case 8:
					flag2 = (byte)num3 != 0;
					num = ((!flag2) ? 17 : 19);
					break;
				case 3:
					num = (_continuationOriginState.hasPosition ? 15 : 6);
					break;
				case 6:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0317;
				case 0:
					vector = default;
					goto IL_0325;
				case 21:
					velocity = ((currentState.position) - (previousState.position)) / (num4);
					goto IL_02fd;
				case 1:
					quaternion4 = Quaternion.identity;
					goto IL_034f;
				case 14:
					if (!previousState.hasRotation)
					{
						goto IL_00a3;
					}
					num = 12;
					break;
				default:
					if (currentState.isValid)
					{
						num = 3;
						break;
					}
					return;
				case 17:
					quaternion5 = Quaternion.identity;
					goto IL_0341;
				case 7:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0333;
				case 20:
					accumulatedPositionDelta = vector2;
					num = (_continuationOriginState.hasRotation ? 10 : 7);
					break;
				case 10:
					num5 = (currentState.hasRotation ? 1 : 0);
					goto IL_0333;
				case 2:
					vector = (currentState.position) - (_continuationOriginState.position);
					goto IL_0325;
				case 4:
					quaternion3 = quaternion6;
					velocity = Vector3.zero;
					num4 = ExprUtility.Subtract((frame.rootTime), (frame.previousRootTime));
					if (ExprUtility.And(((Mathf.Abs((num4)) > 240918158) ? 1 : 0), (hadPreviousState ? 1 : 0)) != 0)
					{
						num = 9;
						break;
					}
					goto IL_02fd;
				case 19:
					quaternion5 = (Quaternion.Inverse((_continuationOriginState.rotation))) * (currentState.rotation);
					goto IL_0341;
				case 13:
					if (!currentState.hasRotation)
					{
						if (hadPreviousState)
						{
							num = 14;
							break;
						}
						goto IL_00a3;
					}
					quaternion4 = currentState.rotation;
					goto IL_034f;
				case 5:
					{
						Quaternion quaternion = quaternion2;
						_continuationState = new StoryFlowTransformContinuationState(currentState, flag, accumulatedPositionDelta, flag2, ((Quaternion*)((nint)(&quaternion3)))->normalized, velocity, ((Quaternion*)((nint)(&quaternion)))->normalized, _continuationVersion = ExprUtility.Add((_continuationVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))), frame.sourceInfo, frame.sourceOriginState);
						_hasContinuationState = _continuationState.isValid;
						return;
					}
					IL_02fd:
					num = 13;
					break;
					IL_0317:
					num2 = num6;
					num = 11;
					break;
					IL_0333:
					num3 = num5;
					num = 8;
					break;
					IL_0341:
					quaternion6 = quaternion5;
					num = 4;
					break;
					IL_00a3:
					num = 1;
					break;
					IL_034f:
					quaternion2 = quaternion4;
					num = 5;
					break;
					IL_0325:
					vector2 = vector;
					num = 20;
					break;
				}
			}
		}

		private void PrepareNextContinuationSegment(StoryFlowTransformState currentState)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!currentState.isValid)
					{
						return;
					}
					break;
				case 1:
					_continuationOriginState = currentState;
					_hasContinuationOriginState = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		private void ClearContinuation()
		{
			_hasLastResolvedFrame = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_lastResolvedFrame = StoryFlowResolvedTransformFrame.Invalid;
			_hasContinuationState = (byte)(0) != 0;
			_continuationState = StoryFlowTransformContinuationState.Invalid;
			_hasContinuationOriginState = (byte)(0) != 0;
			_continuationOriginState = StoryFlowTransformState.Invalid;
			_continuationVersion = 0;
		}

		private void BindMotionOutputDriver()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					_motionOutputDriver = null;
					return;
				case 2:
					_motionOutputDriver = ((GameObject)(((UnityEngine.Component)(_animator)).gameObject)).AddComponent<StoryFlowMotionOutputDriver>();
					goto IL_009a;
				case 3:
					_motionOutputDriver = ((UnityEngine.Component)(_animator)).GetComponent<StoryFlowMotionOutputDriver>();
					if ((UnityEngine.Object)(_motionOutputDriver) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_009a;
				default:
					num = ((!(UnityEngine.Object)(_animator) == (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				case 0:
					{
						((StoryFlowMotionOutputDriver)(_motionOutputDriver)).Bind((StoryFlowTransformRuntime)(this), (Animator)(_animator));
						return;
					}
					IL_009a:
					num = 0;
					break;
				}
			}
		}

		private void UnbindMotionOutputDriver()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_motionOutputDriver) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((StoryFlowMotionOutputDriver)(_motionOutputDriver)).Unbind((StoryFlowTransformRuntime)(this));
					_motionOutputDriver = null;
					return;
				}
				num = 0;
			}
		}

		internal void ApplyTransformState(StoryFlowTransformState state)
		{
						goto __obf_state_126_default;
			__obf_state_126_default:
				if (!(UnityEngine.Object)(_actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_126_2;
				}
				return;
			__obf_state_126_2:
				if (state.isValid)
				{
					goto __obf_state_126_1;
				}
				return;
			__obf_state_126_1:
				((StoryFlowTransformRuntime)(this)).ApplyState((state));
				return;


		}
	}
}
