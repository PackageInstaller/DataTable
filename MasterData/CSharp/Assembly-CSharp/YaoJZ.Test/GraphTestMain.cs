using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace YaoJZ.Test;

public class GraphTestMain : MonoBehaviour
{
	public AnimationClip clip0;

	public AnimationClip clip1;

	public Animator animator;

	private void Awake()
	{
		PlayableGraph graph = PlayableGraph.Create("test_graph");
		AnimationPlayableOutput output = AnimationPlayableOutput.Create(graph, "myanim", animator);
		AnimationClipPlayable source = AnimationClipPlayable.Create(graph, clip0);
		AnimationClipPlayable source2 = AnimationClipPlayable.Create(graph, clip1);
		AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(graph, 2);
		output.SetSourcePlayable(animationMixerPlayable);
		graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
		graph.Connect(source, 0, animationMixerPlayable, 0);
		graph.Connect(source2, 0, animationMixerPlayable, 1);
		graph.Play();
	}
}
