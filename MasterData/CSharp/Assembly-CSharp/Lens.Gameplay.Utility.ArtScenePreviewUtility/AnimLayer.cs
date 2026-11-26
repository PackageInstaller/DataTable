using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Utility.ArtScenePreviewUtility;

public class AnimLayer
{
	private PlayableGraph graph;

	private AnimationClipPlayable beforePlayable;

	private AnimationClipPlayable currentPlayable;

	private float timer;

	private float fadeTime;

	public bool IsAdditive { get; private set; }

	public string Name { get; private set; }

	public AnimationMixerPlayable MixerPlayable { get; private set; }

	public AnimLayer(string name, PlayableGraph graph, bool isAdditive = false)
	{
		Name = name;
		this.graph = graph;
		MixerPlayable = AnimationMixerPlayable.Create(this.graph);
		IsAdditive = isAdditive;
	}

	public void Update(float dt)
	{
		if (!currentPlayable.IsValid())
		{
			return;
		}
		double time = currentPlayable.GetTime();
		double duration = currentPlayable.GetDuration();
		if (time == duration)
		{
			time += (double)dt;
			time -= duration;
			currentPlayable.SetTime(time);
		}
		if (fadeTime > 0f && timer < fadeTime)
		{
			timer += dt;
			if (timer > fadeTime)
			{
				timer = fadeTime;
			}
			float num = timer / fadeTime;
			MixerPlayable.SetInputWeight(0, num);
			MixerPlayable.SetInputWeight(1, 1f - num);
		}
	}

	public void Play(AnimationClip clip, float time = 0f, float speed = 1f)
	{
		AnimationClipPlayable playable = AnimationClipPlayable.Create(graph, clip);
		if (clip.isLooping)
		{
			playable.SetDuration(clip.length);
		}
		playable.SetApplyFootIK(value: false);
		playable.SetApplyPlayableIK(value: false);
		playable.SetSpeed(speed);
		for (int i = 0; i < MixerPlayable.GetInputCount(); i++)
		{
			MixerPlayable.DisconnectInput(i);
		}
		if (beforePlayable.IsValid())
		{
			beforePlayable.Destroy();
		}
		beforePlayable = currentPlayable;
		currentPlayable = playable;
		int num = 0;
		if (currentPlayable.IsValid())
		{
			num++;
		}
		if (beforePlayable.IsValid())
		{
			num++;
		}
		MixerPlayable.SetInputCount(num);
		int num2 = 0;
		if (currentPlayable.IsValid())
		{
			MixerPlayable.ConnectInput(num2, currentPlayable, 0);
			MixerPlayable.SetInputWeight(num2, (time == 0f) ? 1 : 0);
			num2++;
		}
		if (beforePlayable.IsValid())
		{
			MixerPlayable.ConnectInput(num2, beforePlayable, 0);
			MixerPlayable.SetInputWeight(num2, (time != 0f) ? 1 : 0);
		}
		MixerPlayable.SetTime(0.0);
		timer = 0f;
		fadeTime = time;
	}
}
