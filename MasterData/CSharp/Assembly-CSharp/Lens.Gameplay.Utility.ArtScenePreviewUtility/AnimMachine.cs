using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Utility.ArtScenePreviewUtility;

public class AnimMachine
{
	private AnimationPlayableOutput output;

	private AnimationLayerMixerPlayable layerPlayable;

	private float timer;

	private float fadeTime;

	private List<AnimLayer> layers;

	public PlayableGraph graph { get; private set; }

	public AnimMachine(Animator animator)
	{
		graph = PlayableGraph.Create();
		graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
		layers = new List<AnimLayer>
		{
			new AnimLayer("Base", graph),
			new AnimLayer("Offset", graph, isAdditive: true)
		};
		layerPlayable = AnimationLayerMixerPlayable.Create(graph);
		layerPlayable.SetInputCount(layers.Count);
		for (int i = 0; i < layers.Count; i++)
		{
			layerPlayable.ConnectInput(i, layers.get_Item(i).MixerPlayable, 0);
			layerPlayable.SetLayerAdditive((uint)i, layers.get_Item(i).IsAdditive);
			layerPlayable.SetInputWeight(i, 1f);
		}
		output = AnimationPlayableOutput.Create(graph, "Animation", animator);
		output.SetSourcePlayable(layerPlayable);
		graph.Play();
	}

	public void Update(float dt)
	{
		graph.Evaluate(dt);
		for (int i = 0; i < layers.Count; i++)
		{
			layers.get_Item(i).Update(dt);
		}
	}

	public void Play(string layer, AnimationClip clip, float time = 0f, float speed = 1f)
	{
		for (int i = 0; i < layers.Count; i++)
		{
			if (layers.get_Item(i).Name == layer)
			{
				layers.get_Item(i).Play(clip, time, speed);
				break;
			}
		}
	}
}
