namespace StoryFlowSequencer
{
	public abstract class StoryFlowPlayableGraphRuntimeBase : StoryFlowRuntimeBehaviourBase
	{
		private PlayableGraph _graph;

		public unsafe bool hasGraph => ((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid();

		protected PlayableGraph graph => _graph;

		protected unsafe bool EnsurePlayableGraph(string graphName)
		{
			int num = 7;
			string text2 = default;
			StoryFlowPlayableGraphRuntimeBase storyFlowPlayableGraphRuntimeBase3 = default;
			StoryFlowPlayableGraphRuntimeBase storyFlowPlayableGraphRuntimeBase = default;
			object obj = default;
			while (true)
			{
				StoryFlowPlayableGraphRuntimeBase storyFlowPlayableGraphRuntimeBase2;
				string text;
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					text2 = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(GetType().Name), (string)(" - "), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name));
					if (!string.IsNullOrEmpty(graphName))
					{
						storyFlowPlayableGraphRuntimeBase3 = this;
						num = 3;
					}
					else
					{
						storyFlowPlayableGraphRuntimeBase3 = this;
						num = 4;
					}
					break;
				case 6:
					StoryFlowSequencerAnimationApi.PlayGraph((_graph));
					goto IL_00d7;
				default:
					num = (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid() ? 0 : 1);
					break;
				case 4:
					storyFlowPlayableGraphRuntimeBase2 = storyFlowPlayableGraphRuntimeBase3;
					text = text2;
					goto IL_014d;
				case 3:
					storyFlowPlayableGraphRuntimeBase2 = storyFlowPlayableGraphRuntimeBase3;
					text = graphName;
					goto IL_014d;
				case 5:
					storyFlowPlayableGraphRuntimeBase._graph = StoryFlowSequencerAnimationApi.CreateGraph((string)(obj));
					StoryFlowSequencerAnimationApi.SetGraphTimeUpdateMode((_graph), (DirectorUpdateMode)(3));
					((StoryFlowPlayableGraphRuntimeBase)(this)).OnPlayableGraphCreated((_graph));
					if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
					{
						num = 6;
						break;
					}
					goto IL_00d7;
				case 2:
					{
						return ((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid();
					}
					IL_00d7:
					num = 2;
					break;
					IL_014d:
					obj = text;
					storyFlowPlayableGraphRuntimeBase = storyFlowPlayableGraphRuntimeBase2;
					num = 5;
					break;
				}
			}
		}

		protected unsafe void EvaluatePlayableGraph(float deltaTime = 0f)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
					{
						break;
					}
					return;
				case 0:
					StoryFlowSequencerAnimationApi.Evaluate((_graph), (deltaTime));
					return;
				}
				num = 0;
			}
		}

		protected unsafe void DestroyPlayableGraph()
		{
						goto __obf_state_190_default;
			__obf_state_190_default:
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
				{
					goto __obf_state_190_1;
				}
				goto IL_002e;
			__obf_state_190_1:
				StoryFlowSequencerAnimationApi.DestroyGraph((_graph));
				goto IL_002e;
			__obf_state_190_0:
				{
					_graph = default;
					((StoryFlowPlayableGraphRuntimeBase)(this)).OnPlayableGraphDestroyed();
					return;
				}
			IL_002e:
				goto __obf_state_190_0;


		}

		protected override void OnDisable()
		{
			((StoryFlowPlayableGraphRuntimeBase)(this)).DestroyPlayableGraph();
			((StoryFlowRuntimeBehaviourBase)(this)).OnDisable();
		}

		protected virtual void OnDestroy()
		{
			((StoryFlowPlayableGraphRuntimeBase)(this)).DestroyPlayableGraph();
		}

		protected abstract void OnPlayableGraphCreated(PlayableGraph playableGraph);

		protected virtual void OnPlayableGraphDestroyed()
		{
		}
	}
}
