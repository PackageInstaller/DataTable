namespace StoryFlowSequencer
{
	internal sealed class StoryFlowStaticHangingsChannel
	{
		private readonly StoryFlowTransformTransition _transition = new StoryFlowTransformTransition(null);

		private GameObject _actor;

		public bool isTransitioning => ((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).isTransitioning;

		public void BindActor(GameObject actor)
		{
			int num = 4;
			StoryFlowTransformTransition storyFlowTransformTransition3 = default;
			object obj4 = default;
			StoryFlowTransformTransition storyFlowTransformTransition = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				StoryFlowTransformTransition storyFlowTransformTransition2;
				object obj3;
				string text;
				switch (num)
				{
				default:
					if ((object)_actor != actor)
					{
						num = 1;
						break;
					}
					goto IL_0042;
				case 2:
					storyFlowTransformTransition2 = storyFlowTransformTransition3;
					obj3 = obj4;
					text = "null";
					goto IL_00af;
				case 5:
				{
					_actor = actor;
					StoryFlowTransformTransition transition = _transition;
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						obj4 = "Transform.StaticHangings:";
						storyFlowTransformTransition3 = transition;
						num = 2;
					}
					else
					{
						obj4 = "Transform.StaticHangings:";
						storyFlowTransformTransition3 = transition;
						num = 0;
					}
					break;
				}
				case 0:
					storyFlowTransformTransition2 = storyFlowTransformTransition3;
					obj3 = obj4;
					text = ((UnityEngine.Object)(actor)).name;
					goto IL_00af;
				case 1:
					((StoryFlowTransformTransition)(_transition)).Clear();
					goto IL_0042;
				case 3:
					{
						((StoryFlowTransformTransition)(storyFlowTransformTransition)).SetActorDebugLabel((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)(obj2))));
						return;
					}
					IL_0042:
					num = 5;
					break;
					IL_00af:
					obj2 = text;
					obj = obj3;
					storyFlowTransformTransition = storyFlowTransformTransition2;
					num = 3;
					break;
				}
			}
		}

		public unsafe void ApplyPlacementOnlyState(StoryFlowPlacementContext placementContext)
		{
			if (placementContext == null)
			{
				return;
			}
			int num = 4;
			StoryFlowTransformState storyFlowTransformState = default;
			StoryFlowPlacementContext.StoredPlacementSubmission storedPlacementSubmission = default;
			StoryFlowTransformState storyFlowTransformState3 = default;
			GameObject gameObject2 = default;
			GameObject gameObject3 = default;
			StoryFlowTransformState storyFlowTransformState4 = default;
			while (true)
			{
				GameObject gameObject;
				StoryFlowTransformState storyFlowTransformState2;
				switch (num)
				{
				case 5:
				{
					((StoryFlowTransformTransition)(_transition)).SetTarget((storyFlowTransformState), (StoryFlowTransitionMode)((int)storedPlacementSubmission.submission.transitionMode), (storedPlacementSubmission.submission.transitionDuration), (AnimationCurve)(storedPlacementSubmission.submission.transitionCurve));
					((StoryFlowTransformTransition)(_transition)).Update();
					storyFlowTransformState3 = ((StoryFlowTransformTransition)(_transition)).visible;
					GameObject actor = _actor;
					if (!storyFlowTransformState3.isValid)
					{
						gameObject2 = actor;
						num = 1;
					}
					else
					{
						gameObject2 = actor;
						num = 3;
					}
					break;
				}
				case 1:
					gameObject = gameObject2;
					storyFlowTransformState2 = storyFlowTransformState;
					goto IL_0146;
				default:
					if (!((StoryFlowPlacementContext)(placementContext)).TrySelectWinner(out *(StoryFlowPlacementContext.StoredPlacementSubmission*)((UIntPtr)(&storedPlacementSubmission))))
					{
						return;
					}
					num = 0;
					break;
				case 2:
					StoryFlowCharacterSceneQueries.ApplyStaticHangingsPlacement((GameObject)(gameObject3), (storyFlowTransformState4));
					if (((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).isTransitioning)
					{
						StoryFlowRuntimeRefreshManager.RequestRefresh();
					}
					return;
				case 3:
					gameObject = gameObject2;
					storyFlowTransformState2 = storyFlowTransformState3;
					goto IL_0146;
				case 0:
					{
						storyFlowTransformState = StoryFlowTransformFrameResolver.BlendPlacementAnchors((storedPlacementSubmission.submission));
						if (!storyFlowTransformState.isValid)
						{
							return;
						}
						num = 5;
						break;
					}
					IL_0146:
					storyFlowTransformState4 = storyFlowTransformState2;
					gameObject3 = gameObject;
					num = 2;
					break;
				}
			}
		}

		public void AdvanceIfTransitioning()
		{
			StoryFlowTransformState storyFlowTransformState = default;
						goto __obf_state_117_default;
			__obf_state_117_0:
				((StoryFlowTransformTransition)(_transition)).Update();
				storyFlowTransformState = ((StoryFlowTransformTransition)(_transition)).visible;
				if (storyFlowTransformState.isValid)
				{
					goto __obf_state_117_1;
				}
				goto IL_0081;
			__obf_state_117_default:
				if (!((StoryFlowTransitionPipeline<StoryFlowTransformState>)(_transition)).isTransitioning)
				{
					return;
				}
				goto __obf_state_117_0;
			__obf_state_117_1:
				StoryFlowCharacterSceneQueries.ApplyStaticHangingsPlacement((GameObject)(_actor), (storyFlowTransformState));
				goto IL_0081;
			__obf_state_117_2:
				{
					StoryFlowRuntimeRefreshManager.RequestRefresh();
					return;
				}
			IL_0081:
				goto __obf_state_117_2;


		}

		public void Clear()
		{
			_actor = null;
			((StoryFlowTransformTransition)(_transition)).Clear();
		}
	}
}
