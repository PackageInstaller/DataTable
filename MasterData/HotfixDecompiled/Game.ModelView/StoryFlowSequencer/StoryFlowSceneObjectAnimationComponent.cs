namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	public sealed class StoryFlowSceneObjectAnimationComponent : StoryFlowRuntimeBehaviourBase, IStoryFlowPerformanceRuntime
	{
		private StoryFlowObjectAnimationGraphRuntime _graphRuntime;

		private StoryFlowObjectAnimationTransition _transition;

		private StoryFlowSceneObjectAnimationContext _context;

		private readonly HashSet<object> _performanceSessionOwners = new HashSet<object>();

		private readonly List<string> _debugOwnerNames = new List<string>();

		public bool isChannelInitialized => _context != null;

		public static StoryFlowSceneObjectAnimationComponent GetOrAdd(GameObject target)
		{
						goto __obf_state_187_default;
			__obf_state_187_0:
				{
					StoryFlowSceneObjectAnimationComponent storyFlowSceneObjectAnimationComponent = ((GameObject)(target)).GetComponent<StoryFlowSceneObjectAnimationComponent>();
					if (!(UnityEngine.Object)(storyFlowSceneObjectAnimationComponent) != (UnityEngine.Object)(null))
					{
						goto __obf_state_187_2;
					}
					return storyFlowSceneObjectAnimationComponent;
				}
			__obf_state_187_2:
				return ((GameObject)(target)).AddComponent<StoryFlowSceneObjectAnimationComponent>();
			__obf_state_187_default:
				if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_187_0;


		}

		public unsafe void SubmitSceneObjectAnimation(in StoryFlowSceneObjectAnimationSubmission submission, object owner)
		{
			int num = 1;
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((StoryFlowSceneObjectAnimationContext)(storyFlowSceneObjectAnimationContext)).SubmitSceneObjectAnimation(in *(StoryFlowSceneObjectAnimationSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (owner));
					return;
				}
				((StoryFlowSceneObjectAnimationComponent)(this)).EnsureChannel();
				StoryFlowSceneObjectAnimationContext context = _context;
				if (context == null)
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 0;
				}
				else
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 2;
				}
			}
		}

		public void ReleaseOwner(object owner)
		{
			int num = 2;
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(storyFlowSceneObjectAnimationContext)).ReleaseOwner((owner));
					return;
				}
				StoryFlowSceneObjectAnimationContext context = _context;
				if (context == null)
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 0;
				}
				else
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 1;
				}
			}
		}

		private void EnsureChannel()
		{
						goto __obf_state_188_default;
			__obf_state_188_default:
				if (_context != null)
				{
					return;
				}
				goto __obf_state_188_1;
			__obf_state_188_1:
				_graphRuntime = ((UnityEngine.Component)(this)).GetComponent<StoryFlowObjectAnimationGraphRuntime>();
				if ((UnityEngine.Object)(_graphRuntime) == (UnityEngine.Object)(null))
				{
					goto __obf_state_188_2;
				}
				goto IL_0041;
			__obf_state_188_2:
				_graphRuntime = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<StoryFlowObjectAnimationGraphRuntime>();
				goto IL_0041;
			__obf_state_188_3:
				{
					_transition = new StoryFlowObjectAnimationTransition(_graphRuntime, StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("SceneObjectAnim:"), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name)));
					_context = new StoryFlowSceneObjectAnimationContext(_transition);
					return;
				}
			IL_0041:
				goto __obf_state_188_3;


		}

		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			int num = 1;
			StoryFlowObjectAnimationGraphRuntime storyFlowObjectAnimationGraphRuntime = default;
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			StoryFlowObjectAnimationTransition storyFlowObjectAnimationTransition = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 7:
				{
					StoryFlowObjectAnimationGraphRuntime graphRuntime = _graphRuntime;
					if ((object)graphRuntime == null)
					{
						storyFlowObjectAnimationGraphRuntime = graphRuntime;
						num = 3;
					}
					else
					{
						storyFlowObjectAnimationGraphRuntime = graphRuntime;
						num = 2;
					}
					break;
				}
				case 4:
					num = 7;
					break;
				case 8:
					((StoryFlowSceneObjectAnimationContext)(storyFlowSceneObjectAnimationContext)).CommitPendingFrame();
					goto case 6;
				case 0:
				{
					StoryFlowObjectAnimationTransition transition = _transition;
					if (transition == null)
					{
						storyFlowObjectAnimationTransition = transition;
						num = 4;
					}
					else
					{
						storyFlowObjectAnimationTransition = transition;
						num = 5;
					}
					break;
				}
				case 6:
					num = 0;
					break;
				case 5:
					((StoryFlowObjectAnimationTransition)(storyFlowObjectAnimationTransition)).ApplyToGraph();
					goto case 4;
				default:
				{
					StoryFlowSceneObjectAnimationContext context = _context;
					if (context == null)
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 6;
					}
					else
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 8;
					}
					break;
				}
				case 2:
					((StoryFlowObjectAnimationGraphRuntime)(storyFlowObjectAnimationGraphRuntime)).EvaluateFrame();
					return;
				}
			}
		}

		public void CommitPendingFrame()
		{
			int num = 2;
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((StoryFlowSceneObjectAnimationContext)(storyFlowSceneObjectAnimationContext)).CommitPendingFrame();
					return;
				}
				StoryFlowSceneObjectAnimationContext context = _context;
				if (context == null)
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 0;
				}
				else
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 1;
				}
			}
		}

		public void BeginPerformanceSession(object sessionOwner, bool resetState = false)
		{
			int num;
			if (resetState)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			if (sessionOwner != null)
			{
				num = 0;
				goto IL_0008;
			}
			return;
			IL_0008:
			switch (num)
			{
			case 0:
				((HashSet<object>)(_performanceSessionOwners)).Add((sessionOwner));
				return;
			}
			((StoryFlowSceneObjectAnimationComponent)(this)).ClearPerformanceState();
			goto IL_0018;
		}

		public void EndPerformanceSession(object sessionOwner, bool clearState = false)
		{
			int num;
			if (sessionOwner != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			if (clearState)
			{
				num = 1;
				goto IL_0008;
			}
			return;
			IL_0008:
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowSceneObjectAnimationComponent)(this)).ClearPerformanceState();
					return;
				case 0:
					break;
				default:
				{
					((HashSet<object>)(_performanceSessionOwners)).Remove((sessionOwner));
					StoryFlowSceneObjectAnimationContext context = _context;
					if (context == null)
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 0;
					}
					else
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 3;
					}
					continue;
				}
				case 3:
					((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(storyFlowSceneObjectAnimationContext)).ReleaseOwner((sessionOwner));
					break;
				}
				break;
			}
			goto IL_002d;
		}

		public void ClearPerformanceState()
		{
			int num = 6;
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			StoryFlowObjectAnimationTransition storyFlowObjectAnimationTransition = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					StoryFlowSceneObjectAnimationContext context = _context;
					if (context == null)
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 4;
					}
					else
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 0;
					}
					break;
				}
				case 4:
					num = 3;
					break;
				case 3:
				{
					StoryFlowObjectAnimationTransition transition = _transition;
					if (transition == null)
					{
						storyFlowObjectAnimationTransition = transition;
						num = 2;
					}
					else
					{
						storyFlowObjectAnimationTransition = transition;
						num = 1;
					}
					break;
				}
				case 2:
					num = 5;
					break;
				case 1:
					((StoryFlowObjectAnimationTransition)(storyFlowObjectAnimationTransition)).Clear();
					goto case 2;
				case 0:
					((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(storyFlowSceneObjectAnimationContext)).Clear();
					goto case 4;
				case 5:
					((HashSet<object>)(_performanceSessionOwners)).Clear();
					return;
				}
			}
		}

		protected void OnDestroy()
		{
			int num = 1;
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((StoryFlowSceneObjectAnimationContext)(storyFlowSceneObjectAnimationContext)).Destroy();
					return;
				}
				StoryFlowSceneObjectAnimationContext context = _context;
				if (context == null)
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 2;
				}
				else
				{
					storyFlowSceneObjectAnimationContext = context;
					num = 0;
				}
			}
		}

		public StoryFlowSceneObjectAnimationDebugSnapshot GetSceneObjectAnimationDebugSnapshot()
		{
			int num = 7;
			int num61 = default;
			int num63 = default;
			object obj10 = default;
			int num85 = default;
			int num87 = default;
			object obj16 = default;
			int num89 = default;
			int num91 = default;
			string[] array11 = default;
			int num93 = default;
			int num36 = default;
			int num35 = default;
			object obj5 = default;
			int num34 = default;
			int num33 = default;
			string[] array5 = default;
			int num32 = default;
			int num31 = default;
			int num83 = default;
			int num82 = default;
			object obj14 = default;
			int num81 = default;
			int num80 = default;
			int num100 = default;
			int num102 = default;
			object obj18 = default;
			int num104 = default;
			int num106 = default;
			string[] array13 = default;
			int num108 = default;
			int num110 = default;
			int num112 = default;
			int num50 = default;
			int num48 = default;
			int num46 = default;
			string[] array7 = default;
			int num44 = default;
			int num42 = default;
			object obj7 = default;
			int num40 = default;
			int num38 = default;
			int num66 = default;
			int num68 = default;
			object obj12 = default;
			int num70 = default;
			int num125 = default;
			int num128 = default;
			int num127 = default;
			object obj21 = default;
			int num126 = default;
			StoryFlowSceneObjectAnimationContext storyFlowSceneObjectAnimationContext = default;
			int num96 = default;
			int num98 = default;
			int num59 = default;
			int num58 = default;
			object obj8 = default;
			int num57 = default;
			int num56 = default;
			string[] array8 = default;
			int num55 = default;
			int num54 = default;
			int num53 = default;
			int num52 = default;
			int num18 = default;
			int num16 = default;
			int num14 = default;
			int num12 = default;
			string[] array2 = default;
			int num10 = default;
			int num8 = default;
			object obj2 = default;
			int num6 = default;
			int num4 = default;
			int num20 = default;
			int num22 = default;
			object obj4 = default;
			int num24 = default;
			int num26 = default;
			string[] array4 = default;
			int num28 = default;
			int num30 = default;
			int num2 = default;
			int hasGraph = default;
			object targetName = default;
			int hasAnimator = default;
			int submissionCount = default;
			string[] ownerNames = default;
			int sessionOwnerCount = default;
			int isTransitioning = default;
			int transitionDepth = default;
			int activeClipCount = default;
			StoryFlowTransitionPipelineDebugSnapshot route = default;
			while (true)
			{
				int num60;
				int num62;
				object obj9;
				int num64;
				int num84;
				int num86;
				object obj15;
				int num88;
				int num90;
				string[] array10;
				int num92;
				int num94;
				int num118;
				int num119;
				object obj20;
				int num120;
				int num121;
				string[] array15;
				int num122;
				int num123;
				int num124;
				int num65;
				int num67;
				object obj11;
				int num69;
				int num71;
				int num37;
				int num39;
				object obj6;
				int num41;
				int num43;
				string[] array6;
				int num45;
				int num47;
				int num49;
				int num51;
				int num129;
				int num130;
				int num3;
				int num5;
				object obj;
				int num7;
				int num9;
				string[] array;
				int num11;
				int num13;
				int num15;
				int num17;
				StoryFlowTransitionPipelineDebugSnapshot storyFlowTransitionPipelineDebugSnapshot;
				switch (num)
				{
				case 4:
					num60 = num61;
					num62 = num63;
					obj9 = obj10;
					num64 = 0;
					goto IL_0410;
				case 22:
					num84 = num85;
					num86 = num87;
					obj15 = obj16;
					num88 = num89;
					num90 = num91;
					array10 = array11;
					num92 = num93;
					num94 = 0;
					goto IL_0490;
				case 24:
					num118 = num36;
					num119 = num35;
					obj20 = obj5;
					num120 = num34;
					num121 = num33;
					array15 = array5;
					num122 = num32;
					num123 = num31;
					num124 = ((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).transitionDepth;
					goto IL_04e1;
				case 0:
				{
					int num113 = num83;
					int num114 = num82;
					object obj19 = obj14;
					int num115 = num81;
					int num116 = num80;
					string[] array14 = _debugOwnerNames.ToArray();
					int num117 = ((HashSet<object>)(_performanceSessionOwners)).Count;
					if ((UnityEngine.Object)(_graphRuntime) != (UnityEngine.Object)(null))
					{
						num93 = num117;
						array11 = array14;
						num91 = num116;
						num89 = num115;
						obj16 = obj19;
						num87 = num114;
						num85 = num113;
						num = 6;
					}
					else
					{
						num93 = num117;
						array11 = array14;
						num91 = num116;
						num89 = num115;
						obj16 = obj19;
						num87 = num114;
						num85 = num113;
						num = 22;
					}
					break;
				}
				case 16:
				{
					int num99 = num100;
					int num101 = num102;
					object obj17 = obj18;
					int num103 = num104;
					int num105 = num106;
					string[] array12 = array13;
					int num107 = num108;
					int num109 = num110;
					int num111 = num112;
					if (!(UnityEngine.Object)(_graphRuntime) != (UnityEngine.Object)(null))
					{
						num50 = num111;
						num48 = num109;
						num46 = num107;
						array7 = array12;
						num44 = num105;
						num42 = num103;
						obj7 = obj17;
						num40 = num101;
						num38 = num99;
						num = 15;
					}
					else
					{
						num50 = num111;
						num48 = num109;
						num46 = num107;
						array7 = array12;
						num44 = num105;
						num42 = num103;
						obj7 = obj17;
						num40 = num101;
						num38 = num99;
						num = 18;
					}
					break;
				}
				case 3:
					num65 = num66;
					num67 = num68;
					obj11 = obj12;
					num69 = num70;
					num71 = ((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(_context)).submissionCount;
					goto IL_0449;
				case 18:
					num37 = num38;
					num39 = num40;
					obj6 = obj7;
					num41 = num42;
					num43 = num44;
					array6 = array7;
					num45 = num46;
					num47 = num48;
					num49 = num50;
					num51 = ((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).activeClipCount;
					goto IL_0538;
				case 8:
					num129 = num125;
					num130 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03df;
				case 17:
				{
					int num131 = num128;
					int num132 = num127;
					object obj22 = obj21;
					int num133 = num126;
					if (_context == null)
					{
						num70 = num133;
						obj12 = obj22;
						num68 = num132;
						num66 = num131;
						num = 21;
					}
					else
					{
						num70 = num133;
						obj12 = obj22;
						num68 = num132;
						num66 = num131;
						num = 3;
					}
					break;
				}
				case 15:
					num37 = num38;
					num39 = num40;
					obj6 = obj7;
					num41 = num42;
					num43 = num44;
					array6 = array7;
					num45 = num46;
					num47 = num48;
					num49 = num50;
					num51 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0538;
				case 1:
					num129 = num125;
					num130 = (((StoryFlowPlayableGraphRuntimeBase)(_graphRuntime)).hasGraph ? 1 : 0);
					goto IL_03df;
				case 23:
				{
					bool flag = _context != null;
					if ((UnityEngine.Object)(_graphRuntime) != (UnityEngine.Object)(null))
					{
						num125 = (flag ? 1 : 0);
						num = 1;
					}
					else
					{
						num125 = (flag ? 1 : 0);
						num = 8;
					}
					break;
				}
				case 19:
					num118 = num36;
					num119 = num35;
					obj20 = obj5;
					num120 = num34;
					num121 = num33;
					array15 = array5;
					num122 = num32;
					num123 = num31;
					num124 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04e1;
				default:
				{
					StoryFlowSceneObjectAnimationContext context = _context;
					if (context == null)
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 5;
					}
					else
					{
						storyFlowSceneObjectAnimationContext = context;
						num = 9;
					}
					break;
				}
				case 14:
				{
					int num95 = num96;
					int num97 = num98;
					string text = ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name;
					if ((UnityEngine.Object)(_graphRuntime) != (UnityEngine.Object)(null))
					{
						obj10 = text;
						num63 = num97;
						num61 = num95;
						num = 10;
					}
					else
					{
						obj10 = text;
						num63 = num97;
						num61 = num95;
						num = 4;
					}
					break;
				}
				case 9:
					((StoryFlowSceneObjectAnimationContext)(storyFlowSceneObjectAnimationContext)).GetDebugOwnerNames((List<string>)(_debugOwnerNames));
					goto case 5;
				case 6:
					num84 = num85;
					num86 = num87;
					obj15 = obj16;
					num88 = num89;
					num90 = num91;
					array10 = array11;
					num92 = num93;
					num94 = (((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).isTransitioning ? 1 : 0);
					goto IL_0490;
				case 5:
					num = 23;
					break;
				case 12:
				{
					int num72 = num59;
					int num73 = num58;
					object obj13 = obj8;
					int num74 = num57;
					int num75 = num56;
					string[] array9 = array8;
					int num76 = num55;
					int num77 = num54;
					int num78 = num53;
					int num79 = num52;
					if (_transition == null)
					{
						num18 = num79;
						num16 = num78;
						num14 = num77;
						num12 = num76;
						array2 = array9;
						num10 = num75;
						num8 = num74;
						obj2 = obj13;
						num6 = num73;
						num4 = num72;
						num = 2;
					}
					else
					{
						num18 = num79;
						num16 = num78;
						num14 = num77;
						num12 = num76;
						array2 = array9;
						num10 = num75;
						num8 = num74;
						obj2 = obj13;
						num6 = num73;
						num4 = num72;
						num = 13;
					}
					break;
				}
				case 21:
					num65 = num66;
					num67 = num68;
					obj11 = obj12;
					num69 = num70;
					num71 = 0;
					goto IL_0449;
				case 10:
					num60 = num61;
					num62 = num63;
					obj9 = obj10;
					num64 = ((UnityEngine.Object)(((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).boundAnimator) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0410;
				case 2:
					num3 = num4;
					num5 = num6;
					obj = obj2;
					num7 = num8;
					num9 = num10;
					array = array2;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					storyFlowTransitionPipelineDebugSnapshot = default;
					goto IL_0595;
				case 20:
				{
					int num19 = num20;
					int num21 = num22;
					object obj3 = obj4;
					int num23 = num24;
					int num25 = num26;
					string[] array3 = array4;
					int num27 = num28;
					int num29 = num30;
					if (!(UnityEngine.Object)(_graphRuntime) != (UnityEngine.Object)(null))
					{
						num31 = num29;
						num32 = num27;
						array5 = array3;
						num33 = num25;
						num34 = num23;
						obj5 = obj3;
						num35 = num21;
						num36 = num19;
						num = 19;
					}
					else
					{
						num31 = num29;
						num32 = num27;
						array5 = array3;
						num33 = num25;
						num34 = num23;
						obj5 = obj3;
						num35 = num21;
						num36 = num19;
						num = 24;
					}
					break;
				}
				case 13:
					num3 = num4;
					num5 = num6;
					obj = obj2;
					num7 = num8;
					num9 = num10;
					array = array2;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					storyFlowTransitionPipelineDebugSnapshot = ((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(_transition)).debugSnapshot;
					goto IL_0595;
				case 11:
					{
						return new StoryFlowSceneObjectAnimationDebugSnapshot((byte)num2 != 0, (byte)hasGraph != 0, (string)targetName, (byte)hasAnimator != 0, submissionCount, ownerNames, sessionOwnerCount, (byte)isTransitioning != 0, transitionDepth, activeClipCount, route);
					}
					IL_0538:
					num52 = num51;
					num53 = num49;
					num54 = num47;
					num55 = num45;
					array8 = array6;
					num56 = num43;
					num57 = num41;
					obj8 = obj6;
					num58 = num39;
					num59 = num37;
					num = 12;
					break;
					IL_0595:
					route = storyFlowTransitionPipelineDebugSnapshot;
					activeClipCount = num17;
					transitionDepth = num15;
					isTransitioning = num13;
					sessionOwnerCount = num11;
					ownerNames = array;
					submissionCount = num9;
					hasAnimator = num7;
					targetName = obj;
					hasGraph = num5;
					num2 = num3;
					num = 11;
					break;
					IL_0449:
					num80 = num71;
					num81 = num69;
					obj14 = obj11;
					num82 = num67;
					num83 = num65;
					num = 0;
					break;
					IL_0490:
					num30 = num94;
					num28 = num92;
					array4 = array10;
					num26 = num90;
					num24 = num88;
					obj4 = obj15;
					num22 = num86;
					num20 = num84;
					num = 20;
					break;
					IL_0410:
					num126 = num64;
					obj21 = obj9;
					num127 = num62;
					num128 = num60;
					num = 17;
					break;
					IL_04e1:
					num112 = num124;
					num110 = num123;
					num108 = num122;
					array13 = array15;
					num106 = num121;
					num104 = num120;
					obj18 = obj20;
					num102 = num119;
					num100 = num118;
					num = 16;
					break;
					IL_03df:
					num98 = num130;
					num96 = num129;
					num = 14;
					break;
				}
			}
		}

		public void GetSceneObjectAnimationGraphDebugSnapshots(List<StoryFlowAnimationClipDebugSnapshot> clipResults, List<StoryFlowAnimationTransitionDebugSnapshot> transitionResults)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_graphRuntime) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(clipResults));
					((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(transitionResults));
					return;
				}
				num = 0;
			}
		}
	}
}
