using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessMultiClipState : AnimancerState
{
	public interface ITransition : ITransition<DormProcessMultiClipState>, Lens.Framework.Animancer.ITransition, IHasKey, IPolymorphic
	{
	}

	private DormProcessMultiClipTransition m_Transition;

	public override Object MainObject
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override float Length => m_Transition.MaximumDuration;

	public override bool IsLooping => m_Transition.IsLooping;

	public override Vector3 AverageVelocity
	{
		get
		{
			IList<AnimationClip> list = m_Transition.clips;
			if (list == null || list.Count <= 0)
			{
				return Vector3.zero;
			}
			return m_Transition.clips.get_Item(0).averageSpeed;
		}
	}

	public IList<AnimationClip> clips => m_Transition?.clips;

	protected override float RawTime
	{
		get
		{
			return (float)_Playable.GetTime();
		}
		set
		{
			double value2 = value;
			int inputCount = _Playable.GetInputCount();
			for (int i = 0; i < inputCount; i++)
			{
				_Playable.GetInput(i).SetTime(value2);
			}
			_Playable.SetTime(value2);
		}
	}

	public DormProcessMultiClipState(DormProcessMultiClipTransition transition)
	{
		m_Transition = transition;
	}

	protected override void CreatePlayable(out Playable playable)
	{
		AnimationLayerMixerPlayable animationLayerMixerPlayable = AnimationLayerMixerPlayable.Create(Root.Graph, m_Transition.clips.Count);
		for (int i = 0; i < m_Transition.clips.Count; i++)
		{
			AnimationClipPlayable source = AnimationClipPlayable.Create(Root.Graph, m_Transition.clips.get_Item(i));
			Root.Graph.Connect(source, 0, animationLayerMixerPlayable, i);
			animationLayerMixerPlayable.SetLayerAdditive((uint)i, value: false);
			animationLayerMixerPlayable.SetInputWeight(i, 1f);
		}
		playable = animationLayerMixerPlayable;
	}

	public override void Destroy()
	{
		m_Transition = null;
		int inputCount = _Playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			Playable input = _Playable.GetInput(i);
			if (input.IsValid())
			{
				Root.Graph.DestroyPlayable(input);
			}
		}
		base.Destroy();
	}
}
